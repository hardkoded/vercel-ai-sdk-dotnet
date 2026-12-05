// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicProviderTests;

/// <summary>Port of <c>anthropic-provider.test.ts</c> &gt; <c>anthropic provider - authentication</c> &gt; <c>authToken option</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicProviderAuthenticationAuthTokenOptionTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::preserves static bearer authentication without enabling OAuth betas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesStaticBearerAuthenticationWithoutEnablingOAuthBetas()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::preserves static bearer authentication without enabling OAuth betas"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::accepts a %s token supplier without an API key",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AcceptsATokenSupplierWithoutAnApiKey()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::accepts a %s token supplier without an API key"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::accepts a token promise",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AcceptsATokenPromise()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::accepts a token promise"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::gets a fresh token for each generation with the same model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task GetsAFreshTokenForEachGenerationWithTheSameModel()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::gets a fresh token for each generation with the same model"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::gets a fresh token for each stream with the same model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task GetsAFreshTokenForEachStreamWithTheSameModel()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::gets a fresh token for each stream with the same model"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::propagates token supplier errors without sending an API request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PropagatesTokenSupplierErrorsWithoutSendingAnApiRequest()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::propagates token supplier errors without sending an API request"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::merges the OAuth beta with provider, request, and feature betas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task MergesTheOAuthBetaWithProviderRequestAndFeatureBetas()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::merges the OAuth beta with provider, request, and feature betas"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::prefers the auth token over an API key from the environment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PrefersTheAuthTokenOverAnApiKeyFromTheEnvironment()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::prefers the auth token over an API key from the environment"
            )
            .ConfigureAwait(false);
    }
}
