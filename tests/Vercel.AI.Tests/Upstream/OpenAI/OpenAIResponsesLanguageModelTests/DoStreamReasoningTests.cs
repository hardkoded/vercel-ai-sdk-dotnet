// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; reasoning</c>.</summary>
public sealed class DoStreamReasoningTests
{
    private const string Prefix =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > reasoning::";
    private const string Rs = "rs_6808709f6fcc8191ad2e2fdd784017b3";

    [Fact]
    [UpstreamTest(
        Prefix + "should handle reasoning with summary",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_reasoning_with_summary()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("reasoning-summary"),
            "o3-mini",
            OpenAIResponsesStreamSupport.Options(
                openai: """{"reasoningEffort":"low","reasoningSummary":"auto"}"""
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.reasoning-summary"
        );
        OpenAIResponsesStreamSupport.AssertMatchObject(
            """{"model":"o3-mini","reasoning":{"effort":"low","summary":"auto"},"stream":true}""",
            JsonNode.Parse(run.Capture.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle reasoning with empty summary",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_reasoning_with_empty_summary()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("reasoning-empty-summary"),
            "o3-mini",
            OpenAIResponsesStreamSupport.Options(
                openai: """{"reasoningEffort":"low","reasoningSummary":null}"""
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.reasoning-empty-summary"
        );
        OpenAIResponsesStreamSupport.AssertMatchObject(
            """{"model":"o3-mini","reasoning":{"effort":"low"},"stream":true}""",
            JsonNode.Parse(run.Capture.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle encrypted content with summary",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_encrypted_content_with_summary()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("reasoning-enc-summary"),
            "o3-mini",
            OpenAIResponsesStreamSupport.Options(
                openai: """{"reasoningEffort":"low","reasoningSummary":"auto","include":["reasoning.encrypted_content"]}"""
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.reasoning-enc-summary"
        );
        OpenAIResponsesStreamSupport.AssertMatchObject(
            """{"model":"o3-mini","reasoning":{"effort":"low","summary":"auto"},"include":["reasoning.encrypted_content"],"stream":true}""",
            JsonNode.Parse(run.Capture.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle encrypted content with empty summary",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_encrypted_content_with_empty_summary()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("reasoning-enc-empty"),
            "o3-mini",
            OpenAIResponsesStreamSupport.Options(
                openai: """{"reasoningEffort":"low","reasoningSummary":null,"include":["reasoning.encrypted_content"]}"""
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.reasoning-enc-empty"
        );
        OpenAIResponsesStreamSupport.AssertMatchObject(
            """{"model":"o3-mini","reasoning":{"effort":"low"},"include":["reasoning.encrypted_content"],"stream":true}""",
            JsonNode.Parse(run.Capture.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle multiple reasoning blocks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_multiple_reasoning_blocks()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("reasoning-multiple"),
            "o3-mini",
            OpenAIResponsesStreamSupport.Options(
                openai: """{"reasoningEffort":"medium","reasoningSummary":"auto"}"""
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.reasoning-multiple"
        );
        OpenAIResponsesStreamSupport.AssertMatchObject(
            """{"model":"o3-mini","reasoning":{"effort":"medium","summary":"auto"},"stream":true}""",
            JsonNode.Parse(run.Capture.Body)
        );
    }

    [Fact]
    public async Task Ends_a_summary_part_when_it_is_done_for_stored_responses()
    {
        var parts = await Run(
            "{\"store\":true}",
            Added(0, Rs, "encrypted"),
            SummaryAdded(Rs, 0),
            SummaryDelta(Rs, 0, "x"),
            SummaryDone(Rs, 0),
            Done(0, Rs, "encrypted")
        );

        Assert.Equal(
            new[]
            {
                $"reasoning-start {Rs}:0 item={Rs} enc=encrypted",
                $"reasoning-delta {Rs}:0 item={Rs} x",
                $"reasoning-end {Rs}:0 item={Rs}",
            },
            parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should correlate rotated item ids by output index",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_correlate_rotated_item_ids_by_output_index()
    {
        // Captured from GitHub Copilot's Responses API with gpt-5.3-codex on 2026-08-06.
        var handler = new SseStreamHandler(
            SseStreamHandler.FixtureChunks("github-copilot-id-rotation.1", done: false)
        );
        var options = OpenAITestSupport.Hello();
        options.ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
            """{"reasoningEffort":"low","reasoningSummary":"detailed","store":false}"""
        );
        var model = OpenAIProvider
            .Create(new OpenAIOptions { ApiKey = "test-api-key" }, handler)
            .ResponsesModel("gpt-5.3-codex");

        var streamParts = await OpenAITestSupport.Read(
            await model.DoStreamAsync(options, CancellationToken.None)
        );

        Assert.Empty(streamParts.OfType<ErrorStreamPart>());
        var reasoningPartIds = streamParts.SelectMany(part =>
            part switch
            {
                ReasoningStartStreamPart start => new[] { start.Id },
                ReasoningDeltaStreamPart delta => new[] { delta.Id },
                ReasoningEndStreamPart end => new[] { end.Id },
                _ => Array.Empty<string>(),
            }
        );
        var textPartIds = streamParts.SelectMany(part =>
            part switch
            {
                TextStartStreamPart start => new[] { start.Id },
                TextDeltaStreamPart delta => new[] { delta.Id },
                TextEndStreamPart end => new[] { end.Id },
                _ => Array.Empty<string>(),
            }
        );

        Assert.Equal(
            new HashSet<string> { "capture-id-3:0" },
            new HashSet<string>(reasoningPartIds)
        );
        Assert.Equal(new HashSet<string> { "capture-id-9" }, new HashSet<string>(textPartIds));
        Assert.Equal(
            "There are **3** letter **“r”**s in **“strawberry.”**\n\n"
                + "Breakdown: **s t r a w b e r r y**  \n"
                + "You can see **r** at positions **3, 8, and 9**.",
            string.Concat(streamParts.OfType<TextDeltaStreamPart>().Select(part => part.Delta))
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream with encrypted content include reasoning-delta part",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_with_encrypted_content_include_reasoning_delta_part()
    {
        var handler = new SseStreamHandler(
            SseStreamHandler.FixtureChunks("openai-reasoning-encrypted-content.1", done: false)
        );
        var options = OpenAITestSupport.Hello();
        options.Tools = new[]
        {
            OpenAITestSupport.Tool(
                "calculator",
                null,
                null,
                """{"type":"object","properties":{"a":{"type":"number"},"b":{"type":"number"},"op":{"type":"string"}},"required":["a","b"],"additionalProperties":false}"""
            ),
        };
        options.ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
            """{"reasoningEffort":"high","maxCompletionTokens":32000,"store":false,"include":["reasoning.encrypted_content"],"reasoningSummary":"auto","forceReasoning":true}"""
        );
        var model = OpenAIProvider
            .Create(new OpenAIOptions { ApiKey = "test-api-key" }, handler)
            .ResponsesModel("gpt-5.1-codex-max");

        var parts = await OpenAITestSupport.Read(
            await model.DoStreamAsync(options, CancellationToken.None)
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(parts, "openai-reasoning-encrypted-content.1");
    }

    private static JsonObject Added(int index, string id, string? encrypted = null) =>
        Item("response.output_item.added", index, id, encrypted);

    private static JsonObject Done(int index, string id, string? encrypted = null) =>
        Item("response.output_item.done", index, id, encrypted);

    private static JsonObject Item(string type, int index, string id, string? encrypted)
    {
        var item = new JsonObject { ["id"] = id, ["type"] = "reasoning" };
        if (encrypted != null)
        {
            item["encrypted_content"] = encrypted;
        }

        return new JsonObject
        {
            ["type"] = type,
            ["output_index"] = index,
            ["item"] = item,
        };
    }

    private static JsonObject SummaryAdded(string id, int summaryIndex, int? outputIndex = null) =>
        Summary("response.reasoning_summary_part.added", id, summaryIndex, outputIndex);

    private static JsonObject SummaryDone(string id, int summaryIndex, int? outputIndex = null) =>
        Summary("response.reasoning_summary_part.done", id, summaryIndex, outputIndex);

    private static JsonObject SummaryDelta(
        string id,
        int summaryIndex,
        string delta,
        int? outputIndex = null
    )
    {
        var node = Summary("response.reasoning_summary_text.delta", id, summaryIndex, outputIndex);
        node["delta"] = delta;
        return node;
    }

    private static JsonObject Summary(string type, string id, int summaryIndex, int? outputIndex)
    {
        var node = new JsonObject
        {
            ["type"] = type,
            ["item_id"] = id,
            ["summary_index"] = summaryIndex,
        };
        if (outputIndex != null)
        {
            node["output_index"] = outputIndex;
        }

        return node;
    }

    // Streams the events and describes the reasoning parts, one line per part.
    private static async Task<List<string>> Run(string openaiOptions, params JsonObject[] events)
    {
        var all = new List<JsonNode>
        {
            new JsonObject
            {
                ["type"] = "response.created",
                ["response"] = new JsonObject
                {
                    ["id"] = "resp_1",
                    ["model"] = "o3-mini",
                    ["created_at"] = 1,
                },
            },
        };
        all.AddRange(events);
        all.Add(
            new JsonObject
            {
                ["type"] = "response.completed",
                ["response"] = new JsonObject
                {
                    ["id"] = "resp_1",
                    ["output"] = new JsonArray(),
                    ["usage"] = new JsonObject { ["input_tokens"] = 1, ["output_tokens"] = 1 },
                },
            }
        );

        var capture = new OpenAICapture { ServerSentEvents = OpenAIResponsesSupport.Sse(all) };
        var options = OpenAITestSupport.Hello();
        options.ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(openaiOptions);
        var result = await OpenAITestSupport
            .Provider(capture)
            .ResponsesModel("o3-mini")
            .DoStreamAsync(options, CancellationToken.None);
        var parts = await OpenAITestSupport.Read(result);

        static string Describe(string type, string id, JsonElement? metadata, string? delta)
        {
            var openai = metadata!.Value.GetProperty("openai");
            var text = $"{type} {id} item={openai.GetProperty("itemId").GetString()}";
            if (delta != null)
            {
                return text + " " + delta;
            }

            return openai.TryGetProperty("reasoningEncryptedContent", out var encrypted)
                ? text
                    + " enc="
                    + (encrypted.ValueKind == JsonValueKind.Null ? "null" : encrypted.GetString())
                : text;
        }

        return parts
            .Select(part =>
                part switch
                {
                    ReasoningStartStreamPart start => Describe(
                        "reasoning-start",
                        start.Id,
                        start.ProviderMetadata,
                        null
                    ),
                    ReasoningDeltaStreamPart delta => Describe(
                        "reasoning-delta",
                        delta.Id,
                        delta.ProviderMetadata,
                        delta.Delta
                    ),
                    ReasoningEndStreamPart end => Describe(
                        "reasoning-end",
                        end.Id,
                        end.ProviderMetadata,
                        null
                    ),
                    _ => null,
                }
            )
            .OfType<string>()
            .ToList();
    }
}
