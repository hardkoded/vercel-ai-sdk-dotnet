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

/// <summary>Port of <c>huggingface-responses-language-model.test.ts</c> &gt; <c>HuggingFaceResponsesLanguageModel</c> &gt; <c>structured output</c>.</summary>
public sealed class StructuredOutputTests
{
    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > structured output::should send text.format for structured output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Structured_output_uses_text_format()
    {
        var capture = new RequestCaptureHandler();
        await Responses(capture, "moonshotai/Kimi-K2-Instruct")
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                    JsonSchema = ChatTestSupport.Json(
                        "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"},\"age\":{\"type\":\"number\"}},\"required\":[\"name\",\"age\"]}"
                    ),
                },
                CancellationToken.None
            );
        var format = JsonNode.Parse(capture.Requests[0].Body)!["text"]!["format"]!;
        Assert.Equal("json_schema", format["type"]!.GetValue<string>());
        Assert.False(format["strict"]!.GetValue<bool>());
        Assert.Equal("response", format["name"]!.GetValue<string>());
        Assert.Equal("object", format["schema"]!["type"]!.GetValue<string>());
        Assert.Equal(
            "string",
            format["schema"]!["properties"]!["name"]!["type"]!.GetValue<string>()
        );
        Assert.Equal("age", format["schema"]!["required"]![1]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Model
            + "structured output::should handle structured output with custom name and description",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Structured_output_sends_name_and_description()
    {
        var capture = new RequestCaptureHandler();
        await Responses(capture, "moonshotai/Kimi-K2-Instruct")
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                    JsonSchema = ChatTestSupport.Json(
                        "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"}}}"
                    ),
                    JsonSchemaName = "person_profile",
                    ProviderOptions = ChatTestSupport.Bag(
                        "huggingface",
                        "{\"responseFormatDescription\":\"A person profile with basic information\"}"
                    ),
                },
                CancellationToken.None
            );
        var format = JsonNode.Parse(capture.Requests[0].Body)!["text"]!["format"]!;
        Assert.Equal("person_profile", format["name"]!.GetValue<string>());
        Assert.Equal(
            "A person profile with basic information",
            format["description"]!.GetValue<string>()
        );
    }
}
