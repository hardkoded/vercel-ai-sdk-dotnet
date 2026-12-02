// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.ConvertAnthropicUsageTests;

/// <summary>Port of <c>convert-anthropic-usage.test.ts</c> &gt; <c>convertAnthropicUsage</c> &gt; <c>real-world scenarios from documentation</c>.</summary>
[Collection("AnthropicParity")]
public sealed class RealWorldScenariosFromDocumentationTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > real-world scenarios from documentation::should match documentation example exactly",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldMatchDocumentationExampleExactly()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > real-world scenarios from documentation::should match documentation example exactly"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > real-world scenarios from documentation::should handle re-applying previous compaction block (no new compaction)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleReApplyingPreviousCompactionBlockNoNewCompaction()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > real-world scenarios from documentation::should handle re-applying previous compaction block (no new compaction)"
            )
            .ConfigureAwait(false);
    }
}
