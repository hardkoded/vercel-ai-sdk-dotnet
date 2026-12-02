// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicAwsProvider;

/// <summary>Port of <c>anthropic-aws-provider.test.ts</c> &gt; <c>anthropicAws provider - supportedUrls</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicAwsProviderSupportedUrlsTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - supportedUrls::should support image/* URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSupportImageURLs()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - supportedUrls::should support image/* URLs"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - supportedUrls::should support application/pdf URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSupportApplicationPdfURLs()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - supportedUrls::should support application/pdf URLs"
            )
            .ConfigureAwait(false);
    }
}
