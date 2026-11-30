// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; image generation tool</c>.</summary>
public sealed class DoGenerateImageGenerationToolTests
{
    private const string Id = DoGenerate + " > image generation tool::";

    private static Task<(LanguageModelGenerateResult Result, OpenAICapture Capture)> Run() =>
        RunFixture(
            "gpt-5-nano",
            "openai-image-generation-tool.1",
            [
                ProviderTool(
                    "openai.image_generation",
                    "generateImage",
                    """{"outputFormat":"webp","quality":"low","size":"1024x1024","partialImages":2}"""
                ),
            ]
        );

    [Fact]
    [UpstreamTest(
        Id + "should send request body with include and tool",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_request_body_with_include_and_tool()
    {
        var (_, capture) = await Run();

        AssertRequestBody(
            capture,
            "{\"input\":"
                + HelloInput
                + ",\"model\":\"gpt-5-nano\",\"tools\":[{\"output_format\":\"webp\",\"partial_images\":2,\"quality\":\"low\",\"size\":\"1024x1024\",\"type\":\"image_generation\"}]}"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should include generate image tool call and result in content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_generate_image_tool_call_and_result_in_content()
    {
        var (result, _) = await Run();

        OpenAIResponsesSupport.AssertContentSnapshot(
            result.Content,
            "openai-image-generation-tool.1",
            includeCitations: true
        );
    }
}
