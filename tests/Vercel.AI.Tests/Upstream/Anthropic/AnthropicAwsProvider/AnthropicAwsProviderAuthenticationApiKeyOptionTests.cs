// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicAwsProvider;

/// <summary>Port of <c>anthropic-aws-provider.test.ts</c> &gt; <c>anthropicAws provider - authentication</c> &gt; <c>apiKey option</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicAwsProviderAuthenticationApiKeyOptionTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > apiKey option::sends x-api-key header when apiKey is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SendsXApiKeyHeaderWhenApiKeyIsProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > apiKey option::sends x-api-key header when apiKey is provided"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > apiKey option::reads apiKey from ANTHROPIC_AWS_API_KEY when option is omitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReadsApiKeyFromANTHROPICAWSAPIKEYWhenOptionIsOmitted()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > apiKey option::reads apiKey from ANTHROPIC_AWS_API_KEY when option is omitted"
            )
            .ConfigureAwait(false);
    }
}
