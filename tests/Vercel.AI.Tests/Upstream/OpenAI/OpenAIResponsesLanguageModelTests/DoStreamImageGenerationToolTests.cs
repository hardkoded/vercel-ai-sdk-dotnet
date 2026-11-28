// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; image generation tool</c>.</summary>
public sealed class DoStreamImageGenerationToolTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > image generation tool::";

    [Fact]
    [UpstreamTest(
        Id + "should stream code image generation results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_code_image_generation_results()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("openai-image-generation-tool.1"),
            "gpt-5-nano",
            OpenAIResponsesStreamSupport.Options(
                tools: new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool(
                        "openai.image_generation",
                        "generateImage",
                        """{}"""
                    ),
                }
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.image-generation"
        );
    }
}
