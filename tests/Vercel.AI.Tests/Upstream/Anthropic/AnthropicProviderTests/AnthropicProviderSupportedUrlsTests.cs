// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicProviderTests;

/// <summary>Port of <c>anthropic-provider.test.ts</c> &gt; <c>anthropic provider - supportedUrls</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicProviderSupportedUrlsTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - supportedUrls::should support image/* URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSupportImageURLs()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - supportedUrls::should support image/* URLs"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - supportedUrls::should support application/pdf URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSupportApplicationPdfURLs()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - supportedUrls::should support application/pdf URLs"
            )
            .ConfigureAwait(false);
    }
}
