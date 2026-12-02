// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicAwsProvider;

/// <summary>Port of <c>anthropic-aws-provider.test.ts</c> &gt; <c>anthropicAws provider - auth precedence</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicAwsProviderAuthPrecedenceTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - auth precedence::prefers the API-key path when both apiKey and AWS SigV4 creds are present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PrefersTheAPIKeyPathWhenBothApiKeyAndAWSSigV4CredsArePresent()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - auth precedence::prefers the API-key path when both apiKey and AWS SigV4 creds are present"
            )
            .ConfigureAwait(false);
    }
}
