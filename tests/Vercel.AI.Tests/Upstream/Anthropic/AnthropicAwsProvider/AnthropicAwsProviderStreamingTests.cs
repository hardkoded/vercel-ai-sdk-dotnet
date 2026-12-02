// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicAwsProvider;

/// <summary>Port of <c>anthropic-aws-provider.test.ts</c> &gt; <c>anthropicAws provider - streaming</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicAwsProviderStreamingTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - streaming::forwards doStream through the SigV4 / api-key fetch wrapper and yields stream events",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ForwardsDoStreamThroughTheSigV4ApiKeyFetchWrapperAndYieldsStreamEvents()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - streaming::forwards doStream through the SigV4 / api-key fetch wrapper and yields stream events"
            )
            .ConfigureAwait(false);
    }
}
