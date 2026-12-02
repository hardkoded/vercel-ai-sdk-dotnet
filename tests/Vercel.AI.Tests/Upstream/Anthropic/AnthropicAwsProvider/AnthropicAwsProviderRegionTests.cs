// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicAwsProvider;

/// <summary>Port of <c>anthropic-aws-provider.test.ts</c> &gt; <c>anthropicAws provider - region</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicAwsProviderRegionTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - region::throws when region is not resolvable at model creation time",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsWhenRegionIsNotResolvableAtModelCreationTime()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - region::throws when region is not resolvable at model creation time"
            )
            .ConfigureAwait(false);
    }
}
