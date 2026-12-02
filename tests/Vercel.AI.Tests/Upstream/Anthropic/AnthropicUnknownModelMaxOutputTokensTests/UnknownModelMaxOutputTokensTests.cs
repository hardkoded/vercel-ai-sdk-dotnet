// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicUnknownModelMaxOutputTokensTests;

/// <summary>Port of <c>anthropic-unknown-model-max-output-tokens.test.ts</c> &gt; <c>unknown model max output tokens</c>.</summary>
[Collection("AnthropicParity")]
public sealed class UnknownModelMaxOutputTokensTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-unknown-model-max-output-tokens.test.ts::unknown model max output tokens::should warn when using the default max output token limit",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldWarnWhenUsingTheDefaultMaxOutputTokenLimit()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-unknown-model-max-output-tokens.test.ts::unknown model max output tokens::should warn when using the default max output token limit"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-unknown-model-max-output-tokens.test.ts::unknown model max output tokens::should not warn when max output tokens are provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotWarnWhenMaxOutputTokensAreProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-unknown-model-max-output-tokens.test.ts::unknown model max output tokens::should not warn when max output tokens are provided"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-unknown-model-max-output-tokens.test.ts::unknown model max output tokens::should use the current-generation default and warn for an unknown Claude model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseTheCurrentGenerationDefaultAndWarnForAnUnknownClaudeModel()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-unknown-model-max-output-tokens.test.ts::unknown model max output tokens::should use the current-generation default and warn for an unknown Claude model"
            )
            .ConfigureAwait(false);
    }
}
