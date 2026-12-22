// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Anthropic;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Anthropic.AnthropicClaude56.Claude56Support;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicClaude56;

[Collection("AnthropicParity")]
public sealed class Claude56ModelTests
{
    private const string Suite = TestFile + "%s::";

    public static TheoryData<string> Models => new() { "claude-opus-5-6", "claude-sonnet-5-6" };

    public static TheoryData<string, string> ConvertedThinking
    {
        get
        {
            var data = new TheoryData<string, string>();
            foreach (var model in new[] { "claude-opus-5-6", "claude-sonnet-5-6" })
            {
                data.Add(model, """{"type":"disabled"}""");
                data.Add(model, """{"type":"enabled","budgetTokens":3000}""");
                data.Add(model, """{"type":"between_tools"}""");
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Models))]
    [UpstreamTest(
        Suite + "exposes adaptive-only thinking and defaults to prefix recovery",
        Coverage = UpstreamCoverage.Partial,
        Commit = Claude56Support.Commit,
        Note = "tools.async is not ported; see issue #2909"
    )]
    public async Task Exposes_adaptive_only_thinking_without_async_tools_and_defaults_to_prefix_recovery(
        string modelId
    )
    {
        var capabilities = AnthropicModelCatalog
            .GetAnthropicLanguageModelEntry(modelId)
            .Capabilities;
        Assert.True(capabilities.Reasoning.Adaptive);
        Assert.False(capabilities.Reasoning.Budget);
        Assert.False(capabilities.Reasoning.BetweenTools);
        Assert.False(capabilities.Reasoning.CanDisable);
        Assert.Equal(["low", "medium", "high", "xhigh", "max"], capabilities.Reasoning.Efforts!);
        Assert.False(capabilities.Tools.ForcedChoice);
        Assert.True(capabilities.NativeStructuredOutput);
        // Upstream also reports `tools.async`, which the port's capabilities do not have (issue #2909).

        var handler = Respond();
        var result = await Generate(handler, modelId);
        var body = Body(handler);

        AssertJson($$"""{"type":"adaptive","block_binding":{{Binding}}}""", body["thinking"]);
        Assert.Equal(128000, body["max_tokens"]!.GetValue<int>());
        Assert.Null(body["output_config"]);
        Assert.Contains("thinking-binding-controls-2026-08-01", handler.Headers["anthropic-beta"]);
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [MemberData(nameof(ConvertedThinking))]
    [UpstreamTest(
        Suite + "converts $type to adaptive without lowering explicit effort",
        Coverage = UpstreamCoverage.Covered,
        Commit = Claude56Support.Commit
    )]
    public async Task Converts_type_to_adaptive_without_lowering_explicit_effort(
        string modelId,
        string thinking
    )
    {
        var options = AnthropicParity.WithProvider(
            $$"""{"thinking":{{thinking}},"effort":"max"}"""
        );
        options.MaxOutputTokens = 4096;
        var handler = Respond();
        var result = await Generate(handler, modelId, options);
        var body = Body(handler);

        AssertJson($$"""{"type":"adaptive","block_binding":{{Binding}}}""", body["thinking"]);
        Assert.Equal(4096, body["max_tokens"]!.GetValue<int>());
        AssertJson("""{"effort":"max"}""", body["output_config"]);
        Assert.Single(result.Warnings);
        var prepared = AnthropicParity.Prepare(modelId, options);
        Assert.Equal(
            "providerOptions.anthropic.thinking",
            Assert.Single(prepared.Warnings).Feature
        );
    }

    [Theory]
    [MemberData(nameof(Models))]
    [UpstreamTest(
        Suite + "uses low effort for reasoning none on prefixed model IDs",
        Coverage = UpstreamCoverage.Covered,
        Commit = Claude56Support.Commit
    )]
    public async Task Uses_low_effort_for_reasoning_none_on_prefixed_model_IDs(string modelId)
    {
        var options = AnthropicParity.Hello();
        options.Reasoning = "none";
        var handler = Respond();
        await Generate(handler, "us.anthropic." + modelId, options);
        var body = Body(handler);

        AssertJson($$"""{"type":"adaptive","block_binding":{{Binding}}}""", body["thinking"]);
        AssertJson("""{"effort":"low"}""", body["output_config"]);
    }

    [Theory]
    [MemberData(nameof(Models))]
    [UpstreamTest(
        Suite + "keeps explicit prefix errors and progress updates",
        Coverage = UpstreamCoverage.Covered,
        Commit = Claude56Support.Commit
    )]
    public async Task Keeps_explicit_prefix_errors_and_progress_updates(string modelId)
    {
        var handler = Respond();
        await Generate(
            handler,
            modelId,
            AnthropicParity.WithProvider(
                """{"thinking":{"type":"adaptive","display":"updates","blockBinding":{"prefixMismatchBehavior":"error"}}}"""
            )
        );

        AssertJson(
            """{"type":"adaptive","display":"updates","block_binding":{"prefix_mismatch_behavior":"error"}}""",
            Body(handler)["thinking"]
        );
        Assert.Contains("thinking-display-updates-2026-08-18", handler.Headers["anthropic-beta"]);
    }

    [Theory]
    [MemberData(nameof(Models))]
    [UpstreamTest(
        Suite + "streams titles, estimated token increments, and the signature separately",
        Coverage = UpstreamCoverage.Covered,
        Commit = Claude56Support.Commit
    )]
    public async Task Streams_titles_estimated_token_increments_and_the_signature_separately(
        string modelId
    )
    {
        var handler = StreamBlock(
            """{"type":"thinking","thinking":""}""",
            [
                """{"type":"thinking_delta","thinking":"Checking\n","estimated_tokens":null}""",
                """{"type":"thinking_delta","thinking":"","estimated_tokens":128}""",
                """{"type":"signature_delta","signature":"sig"}""",
            ],
            "end_turn"
        );
        var parts = await Stream(
            handler,
            modelId,
            AnthropicParity.WithProvider("""{"thinking":{"type":"adaptive","display":"titles"}}""")
        );

        AssertJson(
            $$"""{"type":"adaptive","display":"titles","block_binding":{{Binding}}}""",
            Body(handler)["thinking"]
        );
        var betas = handler.Headers["anthropic-beta"].Split(',');
        Assert.Contains("thinking-display-titles-2026-12-01", betas);
        Assert.Contains("thinking-token-count-2026-05-13", betas);
        Assert.Contains("thinking-binding-controls-2026-08-01", betas);
        Assert.Equal(
            new (string, string, string?)[]
            {
                ("0", "Checking\n", null),
                ("0", "", """{"anthropic":{"estimatedTokens":128}}"""),
                ("0", "", """{"anthropic":{"signature":"sig"}}"""),
            },
            parts
                .OfType<ReasoningDeltaStreamPart>()
                .Select(part =>
                    (
                        part.Id,
                        part.Delta,
                        part.ProviderMetadata is JsonElement metadata
                            ? JsonSerializer.Serialize(metadata)
                            : null
                    )
                )
        );
    }
}
