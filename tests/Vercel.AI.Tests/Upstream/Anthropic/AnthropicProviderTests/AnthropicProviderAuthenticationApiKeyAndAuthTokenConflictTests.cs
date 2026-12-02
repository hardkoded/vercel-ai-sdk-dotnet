// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicProviderTests;

/// <summary>Port of <c>anthropic-provider.test.ts</c> &gt; <c>anthropic provider - authentication</c> &gt; <c>apiKey and authToken conflict</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicProviderAuthenticationApiKeyAndAuthTokenConflictTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > apiKey and authToken conflict::throws error when both apiKey and authToken options are provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsErrorWhenBothApiKeyAndAuthTokenOptionsAreProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > apiKey and authToken conflict::throws error when both apiKey and authToken options are provided"
            )
            .ConfigureAwait(false);
    }
}
