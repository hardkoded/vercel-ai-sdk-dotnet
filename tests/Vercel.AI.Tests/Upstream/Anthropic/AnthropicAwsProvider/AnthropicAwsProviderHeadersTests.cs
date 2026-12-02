// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicAwsProvider;

/// <summary>Port of <c>anthropic-aws-provider.test.ts</c> &gt; <c>anthropicAws provider - headers</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicAwsProviderHeadersTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - headers::merges custom headers with the workspace-id header",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task MergesCustomHeadersWithTheWorkspaceIdHeader()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - headers::merges custom headers with the workspace-id header"
            )
            .ConfigureAwait(false);
    }
}
