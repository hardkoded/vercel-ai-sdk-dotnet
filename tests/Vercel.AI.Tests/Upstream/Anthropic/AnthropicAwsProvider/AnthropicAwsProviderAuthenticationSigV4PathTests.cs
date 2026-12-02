// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicAwsProvider;

/// <summary>Port of <c>anthropic-aws-provider.test.ts</c> &gt; <c>anthropicAws provider - authentication</c> &gt; <c>SigV4 path</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicAwsProviderAuthenticationSigV4PathTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::signs requests with SigV4 when apiKey is not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SignsRequestsWithSigV4WhenApiKeyIsNotProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::signs requests with SigV4 when apiKey is not provided"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::honors a credentialProvider for dynamic SigV4 credentials",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task HonorsACredentialProviderForDynamicSigV4Credentials()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::honors a credentialProvider for dynamic SigV4 credentials"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::throws a guided error when SigV4 credentials are missing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsAGuidedErrorWhenSigV4CredentialsAreMissing()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::throws a guided error when SigV4 credentials are missing"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::wraps credentialProvider rejections with a guided message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task WrapsCredentialProviderRejectionsWithAGuidedMessage()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::wraps credentialProvider rejections with a guided message"
            )
            .ConfigureAwait(false);
    }
}
