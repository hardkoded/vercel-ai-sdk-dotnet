// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicPrepareTools;

/// <summary>Port of <c>anthropic-prepare-tools.test.ts</c> &gt; <c>prepareTools</c> &gt; <c>provider-defined tools</c>.</summary>
[Collection("AnthropicParity")]
public sealed class PrepareToolsProviderDefinedToolsTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools > provider-defined tools::should reject advisor_20260301 maxTokens below 1024",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldRejectAdvisor20260301MaxTokensBelow1024()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools > provider-defined tools::should reject advisor_20260301 maxTokens below 1024"
            )
            .ConfigureAwait(false);
    }
}
