// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.ConvertAnthropicUsageTests;

/// <summary>Port of <c>convert-anthropic-usage.test.ts</c> &gt; <c>convertAnthropicUsage</c>.</summary>
[Collection("AnthropicParity")]
public sealed class ConvertAnthropicUsageTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should use usage as raw when rawUsage is not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseUsageAsRawWhenRawUsageIsNotProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should use usage as raw when rawUsage is not provided"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should use rawUsage as raw when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseRawUsageAsRawWhenProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should use rawUsage as raw when provided"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should compute token totals correctly with cache tokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldComputeTokenTotalsCorrectlyWithCacheTokens()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should compute token totals correctly with cache tokens"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should handle null cache tokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleNullCacheTokens()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should handle null cache tokens"
            )
            .ConfigureAwait(false);
    }
}
