// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Perplexity;

namespace Vercel.AI.Tests.Upstream.Perplexity.ConvertPerplexityUsage;

/// <summary>Port of <c>convert-perplexity-usage.test.ts</c>.</summary>
public sealed class ConvertPerplexityUsageTests
{
    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/convert-perplexity-usage.test.ts::convertPerplexityUsage::treats reasoning tokens as separate from completion tokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Treats_reasoning_tokens_as_separate_from_completion_tokens()
    {
        var usage =
            "{\"input_tokens\":33,\"output_tokens\":205342,\"output_tokens_details\":{\"reasoning_tokens\":193947}}";
        using var document = JsonDocument.Parse(usage);

        var result = PerplexityAgent.ConvertPerplexityUsage(document.RootElement);

        Assert.Equal(33, result.InputTokens);
        Assert.Equal(0, result.CacheReadTokens);
        Assert.Equal(0, result.CacheWriteTokens);
        Assert.Equal(33, result.NoCacheInputTokens);
        Assert.Equal(205342, result.OutputTokens);
        Assert.Equal(193947, result.ReasoningTokens);
        Assert.Equal(11395, result.TextTokens);
        Assert.Equal(document.RootElement.GetRawText(), result.Raw!.Value.GetRawText());
    }
}
