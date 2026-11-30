// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; errors</c>.</summary>
public sealed class DoGenerateErrorsTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > errors::should throw an error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_an_error()
    {
        var exception = await Assert.ThrowsAnyAsync<Exception>(() =>
            OpenAIResponsesGenerateSupport.RunFixture("gpt-4o", "openai-error.1")
        );

        Assert.Contains(
            "You exceeded your current quota, please check your plan and billing details. For more information on this error, read the docs: https://platform.openai.com/docs/guides/error-codes/api-errors.",
            exception.Message
        );
    }
}
