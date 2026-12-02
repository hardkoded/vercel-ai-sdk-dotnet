// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicProviderTests;

/// <summary>Port of <c>anthropic-provider.test.ts</c> &gt; <c>anthropic provider - custom provider name</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicProviderCustomProviderNameTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - custom provider name::should use custom provider name when specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseCustomProviderNameWhenSpecified()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - custom provider name::should use custom provider name when specified"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - custom provider name::should default to anthropic.messages when name not specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldDefaultToAnthropicMessagesWhenNameNotSpecified()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - custom provider name::should default to anthropic.messages when name not specified"
            )
            .ConfigureAwait(false);
    }
}
