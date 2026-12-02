// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.ConvertAnthropicUsageTests;

/// <summary>Port of <c>convert-anthropic-usage.test.ts</c> &gt; <c>convertAnthropicUsage</c> &gt; <c>edge cases</c>.</summary>
[Collection("AnthropicParity")]
public sealed class EdgeCasesTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should use top-level values when iterations is null",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseTopLevelValuesWhenIterationsIsNull()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should use top-level values when iterations is null"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should use top-level values when iterations is undefined",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseTopLevelValuesWhenIterationsIsUndefined()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should use top-level values when iterations is undefined"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should use top-level values when iterations array is empty",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseTopLevelValuesWhenIterationsArrayIsEmpty()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should use top-level values when iterations array is empty"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should handle zero tokens in iterations",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleZeroTokensInIterations()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should handle zero tokens in iterations"
            )
            .ConfigureAwait(false);
    }
}
