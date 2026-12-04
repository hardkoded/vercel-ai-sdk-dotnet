// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Anthropic;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.AnthropicLanguageModelTests;

/// <summary>Port of <c>anthropic-language-model.test.ts</c> &gt; <c>AnthropicLanguageModel &gt; %s budget thinking</c>.</summary>
public sealed class BudgetThinkingTests
{
    public static TheoryData<string, string> Cases()
    {
        var data = new TheoryData<string, string>();
        foreach (
            var model in new[]
            {
                "claude-opus-4-7",
                "claude-opus-4-8",
                "claude-opus-5",
                "claude-sonnet-5",
            }
        )
        {
            data.Add(model, "generate");
            data.Add(model, "stream");
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    [UpstreamTest(
        AnthropicLanguageModelTestSupport.Prefix
            + "%s budget thinking::converts rejected budget thinking to adaptive thinking for %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "13b242c3dec7b92a78fd7b29fb4d1b9461338dd3"
    )]
    public async Task Converts_rejected_budget_thinking_to_adaptive_thinking(
        string modelId,
        string mode
    )
    {
        var options = AnthropicParity.WithProvider(
            "{\"thinking\":{\"type\":\"enabled\",\"budgetTokens\":1024},\"effort\":\"high\"}"
        );
        var warnings = default(IReadOnlyList<CallWarning>);
        CaptureHandler handler;
        if (mode == "generate")
        {
            handler = LanguageModelTestSupport.JsonFixture("anthropic-text");
            var result = await AnthropicParity
                .Client(handler)
                .LanguageModel(modelId)
                .DoGenerateAsync(options, CancellationToken.None);
            warnings = result.Warnings;
        }
        else
        {
            handler = LanguageModelTestSupport.ChunksFixture("anthropic-text");
            var parts = new List<LanguageModelStreamPart>();
            await foreach (
                var part in await AnthropicParity
                    .Client(handler)
                    .LanguageModel(modelId)
                    .DoStreamAsync(options, CancellationToken.None)
            )
            {
                parts.Add(part);
            }

            warnings = parts.OfType<StreamStartStreamPart>().First().Warnings;
        }

        var body = JsonNode.Parse(handler.Body)!;
        Assert.Equal("{\"type\":\"adaptive\"}", body["thinking"]!.ToJsonString());
        Assert.Equal("{\"effort\":\"high\"}", body["output_config"]!.ToJsonString());
        var warning = Assert.Single(warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("providerOptions.anthropic.thinking", warning.Feature);
        Assert.Equal(
            $"budget-based thinking is not supported by {modelId}. Using adaptive thinking instead. Use 'effort' to control how much the model thinks.",
            warning.Message
        );
    }
}
