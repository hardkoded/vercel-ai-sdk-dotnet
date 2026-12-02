// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicLanguageModelTests;

/// <summary>Port of <c>anthropic-language-model.test.ts</c> &gt; <c>AnthropicLanguageModel</c> &gt; <c>doGenerate</c> &gt; <c>reasoning (thinking disabled)</c>.</summary>
[Collection("AnthropicParity")]
public sealed class DoGenerateReasoningThinkingDisabledTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking disabled)::should forward thinking { type: \"disabled\" } to the API instead of stripping it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldForwardThinkingTypeDisabledToTheAPIInsteadOfStrippingIt()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking disabled)::should forward thinking { type: \"disabled\" } to the API instead of stripping it"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking disabled)::should not strip temperature / topP / topK when thinking is disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotStripTemperatureTopPTopKWhenThinkingIsDisabled()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking disabled)::should not strip temperature / topP / topK when thinking is disabled"
            )
            .ConfigureAwait(false);
    }
}
