// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.MapAnthropicUsageIteration;

/// <summary>Port of <c>map-anthropic-usage-iteration.test.ts</c> &gt; <c>mapAnthropicUsageIteration</c>.</summary>
public sealed class MapAnthropicUsageIterationTests
{
    private static JsonElement Advisor(string? cacheCreation)
    {
        var extra = cacheCreation is null ? "" : ",\"cache_creation\":" + cacheCreation;
        using var doc = JsonDocument.Parse(
            "{\"type\":\"advisor_message\",\"model\":\"claude-opus-4-8\",\"input_tokens\":100,\"output_tokens\":10,\"cache_creation_input_tokens\":20"
                + extra
                + "}"
        );
        return doc.RootElement.Clone();
    }

    [Theory]
    [InlineData(13, 7)]
    [InlineData(0, 20)]
    [UpstreamTest(
        "packages/anthropic/src/map-anthropic-usage-iteration.test.ts::mapAnthropicUsageIteration::maps a $fiveMinutes/$oneHour cache-write split",
        Coverage = UpstreamCoverage.Covered,
        Commit = "9415f5c0255005d8c2228e80c02d4b72ca004345"
    )]
    public void Maps_a_cache_write_split(int fiveMinutes, int oneHour)
    {
        var mapped = Vercel.AI.Anthropic.MapAnthropicUsageIteration.Map(
            Advisor(
                $$"""{"ephemeral_5m_input_tokens":{{fiveMinutes}},"ephemeral_1h_input_tokens":{{oneHour}}}"""
            )
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    $$$"""
                    {"type":"advisor_message","model":"claude-opus-4-8","inputTokens":100,"outputTokens":10,"cacheCreationInputTokens":20,"cacheCreation":{"ephemeral5mInputTokens":{{{fiveMinutes}}},"ephemeral1hInputTokens":{{{oneHour}}}}}
                    """
                ),
                mapped
            )
        );
    }

    [Theory]
    [InlineData("missing", null)]
    [InlineData("null", "null")]
    [InlineData("all zero", """{"ephemeral_5m_input_tokens":0,"ephemeral_1h_input_tokens":0}""")]
    [InlineData("malformed", """{"ephemeral_1h_input_tokens":"20"}""")]
    [InlineData("negative", """{"ephemeral_1h_input_tokens":-1}""")]
    [UpstreamTest(
        "packages/anthropic/src/map-anthropic-usage-iteration.test.ts::mapAnthropicUsageIteration::omits a $label breakdown",
        Coverage = UpstreamCoverage.Covered,
        Commit = "9415f5c0255005d8c2228e80c02d4b72ca004345"
    )]
    public void Omits_a_breakdown(string label, string? value)
    {
        Assert.NotNull(label);

        var iteration = Vercel.AI.Anthropic.MapAnthropicUsageIteration.Map(Advisor(value));

        Assert.Equal(20, (int)iteration["cacheCreationInputTokens"]!);
        Assert.False(iteration.ContainsKey("cacheCreation"));
    }
}
