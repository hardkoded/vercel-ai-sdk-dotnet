// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicLanguageModelTests;

/// <summary>Port of <c>anthropic-language-model.test.ts</c> &gt; <c>AnthropicLanguageModel</c> &gt; <c>doGenerate</c> &gt; <c>reasoning (thinking enabled)</c>.</summary>
[Collection("AnthropicParity")]
public sealed class DoGenerateReasoningThinkingEnabledTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should pass thinking config; add budget tokens; clear out temperature, top_p, top_k; and return warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPassThinkingConfigAddBudgetTokensClearOutTemperatureTopPTopKAndReturnWarnings()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should pass thinking config; add budget tokens; clear out temperature, top_p, top_k; and return warnings"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should extract reasoning response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldExtractReasoningResponse()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should extract reasoning response"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should preserve container upload response blocks as custom content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreserveContainerUploadResponseBlocksAsCustomContent()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should preserve container upload response blocks as custom content"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should use default budget when thinking type is enabled without budgetTokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseDefaultBudgetWhenThinkingTypeIsEnabledWithoutBudgetTokens()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should use default budget when thinking type is enabled without budgetTokens"
            )
            .ConfigureAwait(false);
    }
}
