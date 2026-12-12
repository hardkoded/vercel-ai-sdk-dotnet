// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;
using static Vercel.AI.Tests.MetaResponsesLanguageModel.Support;

namespace Vercel.AI.Tests.MetaResponsesLanguageModel;

/// <summary>Port of <c>meta-responses-language-model.test.ts</c> &gt; <c>MetaResponsesLanguageModel &gt; doStream</c>.</summary>
public sealed class DoStreamTests
{
    private const string Id = Prefix + " > doStream::";

    [Fact]
    [UpstreamTest(
        Id + "streams tool calls with the commentary phase and meta provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Streams_tool_calls_with_the_commentary_phase_and_meta_provider_metadata()
    {
        var capture = ChunksFixture("meta-tool-call.1");

        var parts = await StreamParts(
            capture,
            Call(options =>
                options.Tools = [
                    FunctionTool(
                        "weather",
                        """
                        {
                          "type": "object",
                          "properties": { "location": { "type": "string" } },
                          "required": ["location"]
                        }
                        """
                    ),
                ]
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(parts, "Meta/meta-tool-call.1");
        var textStart = Assert.Single(parts.OfType<TextStartStreamPart>(), part =>
            part.Id == "rs_01a2615600c57168a4de760e5243e68a"
        );
        AssertJson(
            """{"meta":{"itemId":"rs_01a2615600c57168a4de760e5243e68a","phase":"commentary"}}""",
            textStart.ProviderMetadata
        );
        var toolCalls = parts.OfType<ToolCallStreamPart>().ToList();
        Assert.Equal(2, toolCalls.Count);
        Assert.All(toolCalls, call => Assert.False(string.IsNullOrEmpty(call.ToolCallId)));
        Assert.All(toolCalls, call => Assert.Equal("weather", call.ToolName));
        Assert.Equal("""{"location":"San Francisco"}""", toolCalls[0].ArgumentsJson);
        AssertJson(
            """{"meta":{"itemId":"fc_01a2615600f77544b65872cd84927ddf"}}""",
            toolCalls[0].ProviderMetadata
        );
        Assert.Equal("""{"location":"New York"}""", toolCalls[1].ArgumentsJson);
        AssertJson(
            """{"meta":{"itemId":"fc_01a26156016376a69e07e3fad5674069"}}""",
            toolCalls[1].ProviderMetadata
        );
        var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
        Assert.Equal(FinishReason.ToolCalls, finish.FinishReason);
    }

    [Fact]
    [UpstreamTest(
        Id + "streams a reasoning item with several summary parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Streams_a_reasoning_item_with_several_summary_parts()
    {
        var capture = ChunksFixture("meta-reasoning-summary-parts.1");

        var parts = await StreamParts(capture, Call());
        const string itemId = "rs_6b1afc3ee48f2937d17842e2:rs_01a26169556e70038a08aea7ed661174";

        OpenAIResponsesSupport.AssertStreamSnapshot(parts, "Meta/meta-reasoning-summary-parts.1");
        // the encrypted reasoning is on the last summary part only:
        var actual = new JsonArray();
        foreach (var part in parts)
        {
            switch (part)
            {
                case ReasoningStartStreamPart start:
                    actual.Add(Reasoning("reasoning-start", start.Id, start.ProviderMetadata));
                    break;
                case ReasoningEndStreamPart end:
                    actual.Add(Reasoning("reasoning-end", end.Id, end.ProviderMetadata));
                    break;
            }
        }

        // expect.stringMatching(/^Q-PaDg/)
        var lastMeta = actual[^1]!["providerMetadata"]!["meta"]!.AsObject();
        Assert.StartsWith(
            "Q-PaDg",
            lastMeta["reasoningEncryptedContent"]!.GetValue<string>(),
            StringComparison.Ordinal
        );
        lastMeta["reasoningEncryptedContent"] = "<Q-PaDg>";
        AssertJson(
            $$"""
            [
              {
                "type": "reasoning-start",
                "id": "{{itemId}}:0",
                "providerMetadata": { "meta": { "itemId": "{{itemId}}", "reasoningEncryptedContent": null } }
              },
              {
                "type": "reasoning-end",
                "id": "{{itemId}}:0",
                "providerMetadata": { "meta": { "itemId": "{{itemId}}" } }
              },
              {
                "type": "reasoning-start",
                "id": "{{itemId}}:1",
                "providerMetadata": { "meta": { "itemId": "{{itemId}}", "reasoningEncryptedContent": null } }
              },
              {
                "type": "reasoning-end",
                "id": "{{itemId}}:1",
                "providerMetadata": {
                  "meta": { "itemId": "{{itemId}}", "reasoningEncryptedContent": "<Q-PaDg>" }
                }
              }
            ]
            """,
            actual
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "streams the reasoning summary and text with meta provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Streams_the_reasoning_summary_and_text_with_meta_provider_metadata()
    {
        var capture = ChunksFixture("meta-text.1");

        var parts = await StreamParts(capture, Call());

        var body = BodyOf(capture);
        Assert.Equal("muse-spark-1.3", body["model"]!.GetValue<string>());
        Assert.True(body["stream"]!.GetValue<bool>());
        AssertJson("""{"summary":"detailed"}""", body["reasoning"]);
        Assert.False(body["store"]!.GetValue<bool>());
        AssertJson("""["reasoning.encrypted_content"]""", body["include"]);
        OpenAIResponsesSupport.AssertStreamSnapshot(parts, "Meta/meta-text.1");
        var start = Assert.IsType<StreamStartStreamPart>(parts[0]);
        Assert.Empty(start.Warnings);
        Assert.Contains(parts.OfType<ReasoningDeltaStreamPart>(), part =>
            part.Delta == "Counting primes in a numeric range under abstract output constraints."
        );
        var reasoningEnd = Assert.Single(parts.OfType<ReasoningEndStreamPart>(), part =>
            part.ProviderMetadata is { } metadata
            && JsonNode.Parse(metadata.GetRawText())!["meta"]!["itemId"]!.GetValue<string>()
                == "rs_6b19cb5f847b9d9ab5f140f4:rs_01a25cc26de47614a54ebad4c9ac9e3c"
        );
        var meta = JsonNode.Parse(reasoningEnd.ProviderMetadata!.Value.GetRawText())![
            "meta"
        ]!.AsObject();
        // expect.stringMatching(/^Q-PaDg/)
        Assert.StartsWith(
            "Q-PaDg",
            meta["reasoningEncryptedContent"]!.GetValue<string>(),
            StringComparison.Ordinal
        );
        meta.Remove("reasoningEncryptedContent");
        AssertJson(
            """{"itemId":"rs_6b19cb5f847b9d9ab5f140f4:rs_01a25cc26de47614a54ebad4c9ac9e3c"}""",
            meta
        );
        var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        AssertJson(
            """{"meta":{"responseId":"resp_6b19cb5f847b9d9ab5f140f4","serviceTier":"default"}}""",
            finish.ProviderMetadata
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "adds the Meta warnings to the stream start",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Adds_the_Meta_warnings_to_the_stream_start()
    {
        var capture = ChunksFixture("meta-text.1");

        var parts = await StreamParts(
            capture,
            Call(options =>
            {
                options.Reasoning = "none";
                options.Seed = 1;
            })
        );

        AssertJson("""{"effort":"minimal","summary":"detailed"}""", BodyOf(capture)["reasoning"]);
        var start = Assert.IsType<StreamStartStreamPart>(parts[0]);
        Assert.Equal(2, start.Warnings.Count);
        AssertWarning(
            start.Warnings[0],
            "compatibility",
            "reasoning",
            "reasoning \"none\" is not directly supported by this model. mapped to effort \"minimal\"."
        );
        AssertWarning(start.Warnings[1], "unsupported", "seed");
    }

    private static JsonObject Reasoning(
        string type,
        string id,
        System.Text.Json.JsonElement? providerMetadata
    ) =>
        new()
        {
            ["type"] = type,
            ["id"] = id,
            ["providerMetadata"] = JsonNode.Parse(providerMetadata!.Value.GetRawText()),
        };
}
