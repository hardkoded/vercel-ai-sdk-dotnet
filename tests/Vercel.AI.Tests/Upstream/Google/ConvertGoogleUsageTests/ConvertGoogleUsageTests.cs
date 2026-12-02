// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.ConvertGoogleUsageTests;

/// <summary>Port of <c>convert-google-usage.test.ts</c> &gt; <c>convertGoogleUsage</c>.</summary>
public sealed class ConvertGoogleUsageTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/convert-google-usage.test.ts::convertGoogleUsage::includes tool-use prompt tokens in input usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Includes_tool_use_prompt_tokens_in_input_usage()
    {
        var usage = GoogleUsage.Convert(
            GoogleTestSupport.Element(
                "{\"promptTokenCount\":55,\"toolUsePromptTokenCount\":89,\"candidatesTokenCount\":51,\"thoughtsTokenCount\":56,\"totalTokenCount\":251}"
            )
        );
        Assert.NotNull(usage);
        Assert.Equal(144, usage!.InputTotal);
        Assert.Equal(144, usage.NoCache);
        Assert.Equal(0, usage.CacheRead);
        Assert.Null(usage.CacheWrite);
        Assert.Equal(107, usage.OutputTotal);
        Assert.Equal(51, usage.Text);
        Assert.Equal(56, usage.Reasoning);
        GoogleTestSupport.JsonEqual(
            usage.Raw!.Value,
            "{\"promptTokenCount\":55,\"toolUsePromptTokenCount\":89,\"candidatesTokenCount\":51,\"thoughtsTokenCount\":56,\"totalTokenCount\":251}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/convert-google-usage.test.ts::convertGoogleUsage::includes tool-use prompt tokens when calculating uncached input",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Subtracts_cached_tokens_after_adding_tool_use_tokens()
    {
        var usage = GoogleUsage.Convert(
            GoogleTestSupport.Element(
                "{\"promptTokenCount\":55,\"toolUsePromptTokenCount\":89,\"cachedContentTokenCount\":100}"
            )
        );
        Assert.NotNull(usage);
        Assert.Equal(144, usage!.InputTotal);
        Assert.Equal(44, usage.NoCache);
        Assert.Equal(100, usage.CacheRead);
        Assert.Null(usage.CacheWrite);
    }
}
