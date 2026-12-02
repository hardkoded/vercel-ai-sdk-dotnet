// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.HuggingFace;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.HuggingFaceTestSupport;

namespace Vercel.AI.Tests.HuggingFaceResponsesLanguageModelTests;

/// <summary>Port of <c>huggingface-responses-language-model.test.ts</c> &gt; <c>HuggingFaceResponsesLanguageModel</c> &gt; <c>top-level-only media type resolution</c>.</summary>
public sealed class TopLevelOnlyMediaTypeResolutionTests
{
    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > top-level-only media type resolution::passes full image/png through unchanged for inline data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_full_png_media_type_is_unchanged()
    {
        await AssertImageUrl("image/png", "data:image/png;base64,iVBORw0KGgo=");
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > top-level-only media type resolution::detects image subtype from inline bytes for top-level \"image\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_top_level_image_type_is_detected_as_png()
    {
        await AssertImageUrl("image", "data:image/png;base64,iVBORw0KGgo=");
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > top-level-only media type resolution::passes through URL source for top-level-only image",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task An_image_url_is_passed_through()
    {
        var capture = new RequestCaptureHandler();
        await Responses(capture)
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[]
                    {
                        new UserModelMessage(
                            new UserContentPart[]
                            {
                                new FileContentPart(
                                    "image",
                                    "https://example.com/x.png",
                                    null,
                                    null
                                ),
                            }
                        ),
                    },
                },
                CancellationToken.None
            );
        Assert.Equal(
            "https://example.com/x.png",
            JsonNode.Parse(capture.Requests[0].Body)!["input"]![0]!["content"]![0]![
                "image_url"
            ]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > top-level-only media type resolution::normalizes image/* wildcard via detection",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task An_image_wildcard_is_detected_as_png()
    {
        await AssertImageUrl("image/*", "data:image/png;base64,iVBORw0KGgo=");
    }

    [Theory]
    [InlineData("provider-default", false)]
    [InlineData("high", true)]
    public async Task Sends_top_level_reasoning_as_effort_except_provider_default(
        string reasoning,
        bool sent
    )
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"output\":[]}" };
        await Responses(capture)
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                    Reasoning = reasoning,
                },
                CancellationToken.None
            );
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.Equal(sent, body["reasoning"] != null);
    }
}
