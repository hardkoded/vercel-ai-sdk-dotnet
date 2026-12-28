// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicProviderTests;

/// <summary>Port of <c>anthropic-provider.test.ts</c> &gt; <c>anthropic provider - authentication</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicProviderAuthenticationTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication::keeps API key authentication without enabling the OAuth beta",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task KeepsApiKeyAuthenticationWithoutEnablingTheOAuthBeta()
    {
        var handler = AnthropicParity.Ok();
        var provider = AnthropicProvider.Create(
            new AnthropicOptions { ApiKey = "test-api-key" },
            handler
        );

        await AnthropicParity.Generate(provider, "claude-3-haiku-20240307").ConfigureAwait(false);

        Assert.Equal("test-api-key", handler.Headers["x-api-key"]);
        Assert.False(handler.Headers.ContainsKey("Authorization"));
        Assert.False(handler.Headers.ContainsKey("anthropic-beta"));
    }
}
