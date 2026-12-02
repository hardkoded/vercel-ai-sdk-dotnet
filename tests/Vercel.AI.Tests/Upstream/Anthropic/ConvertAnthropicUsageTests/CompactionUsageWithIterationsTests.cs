// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.ConvertAnthropicUsageTests;

/// <summary>Port of <c>convert-anthropic-usage.test.ts</c> &gt; <c>convertAnthropicUsage</c> &gt; <c>compaction usage with iterations</c>.</summary>
[Collection("AnthropicParity")]
public sealed class CompactionUsageWithIterationsTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should sum across all iterations when iterations array is present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSumAcrossAllIterationsWhenIterationsArrayIsPresent()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should sum across all iterations when iterations array is present"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should handle single iteration (message only, no compaction triggered)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleSingleIterationMessageOnlyNoCompactionTriggered()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should handle single iteration (message only, no compaction triggered)"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should handle multiple compaction iterations (long-running task)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleMultipleCompactionIterationsLongRunningTask()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should handle multiple compaction iterations (long-running task)"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should combine iterations with cache tokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldCombineIterationsWithCacheTokens()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should combine iterations with cache tokens"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should use rawUsage as raw even when iterations are present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseRawUsageAsRawEvenWhenIterationsArePresent()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should use rawUsage as raw even when iterations are present"
            )
            .ConfigureAwait(false);
    }
}
