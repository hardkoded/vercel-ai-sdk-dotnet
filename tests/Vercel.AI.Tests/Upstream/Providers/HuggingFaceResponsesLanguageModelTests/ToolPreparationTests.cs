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

/// <summary>Port of <c>huggingface-responses-language-model.test.ts</c> &gt; <c>HuggingFaceResponsesLanguageModel</c> &gt; <c>tool preparation</c>.</summary>
public sealed class ToolPreparationTests
{
    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > tool preparation::should prepare tools correctly",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Tools_and_a_named_choice_are_sent()
    {
        var capture = new RequestCaptureHandler();
        await Responses(capture)
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                    Tools = new[]
                    {
                        new LanguageModelTool(
                            "getWeather",
                            "Get weather information",
                            ChatTestSupport.Json(
                                "{\"type\":\"object\",\"properties\":{\"location\":{\"type\":\"string\"}},\"required\":[\"location\"]}"
                            )
                        ),
                    },
                    ToolChoice = ToolChoice.Tool("getWeather"),
                },
                CancellationToken.None
            );
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.Equal("function", body["tools"]![0]!["type"]!.GetValue<string>());
        Assert.Equal("getWeather", body["tools"]![0]!["name"]!.GetValue<string>());
        Assert.Equal(
            "Get weather information",
            body["tools"]![0]!["description"]!.GetValue<string>()
        );
        Assert.Equal(
            "location",
            body["tools"]![0]!["parameters"]!["required"]![0]!.GetValue<string>()
        );
        Assert.Equal("function", body["tool_choice"]!["type"]!.GetValue<string>());
        Assert.Equal("getWeather", body["tool_choice"]!["function"]!["name"]!.GetValue<string>());
    }

    [Theory]
    [InlineData("auto")]
    [InlineData("required")]
    [InlineData("none")]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > tool preparation::should forward tool choice %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_tool_choice(string toolChoice)
    {
        var capture = new RequestCaptureHandler();
        var model = Responses(capture);
        var tools = new[]
        {
            new LanguageModelTool("test", null, ChatTestSupport.Json("{\"type\":\"object\"}")),
        };
        var choice = toolChoice switch
        {
            "auto" => ToolChoice.Auto,
            "required" => ToolChoice.Required,
            _ => ToolChoice.None,
        };
        await model.DoGenerateAsync(
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                Tools = tools,
                ToolChoice = choice,
            },
            CancellationToken.None
        );
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.Equal(toolChoice, body["tool_choice"]!.GetValue<string>());
        var tool = Assert.Single(body["tools"]!.AsArray());
        Assert.Equal("function", tool!["type"]!.GetValue<string>());
        Assert.Equal("test", tool["name"]!.GetValue<string>());
        Assert.Equal("object", tool["parameters"]!["type"]!.GetValue<string>());
    }
}
