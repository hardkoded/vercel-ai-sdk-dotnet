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
}
