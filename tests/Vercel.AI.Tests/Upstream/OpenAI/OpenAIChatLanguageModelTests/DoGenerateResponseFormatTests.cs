// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAIChatSettingsTestSupport;

namespace Vercel.AI.Tests.OpenAIChatLanguageModelTests;

/// <summary>Port of <c>openai-chat-language-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>response format</c>.</summary>
public sealed class DoGenerateResponseFormatTests
{
    [Fact]
    [UpstreamTest(
        Format + "should remove string propertyNames from response schemas and warn",
        Coverage = UpstreamCoverage.Covered
    )]
    public void RemovesPropertyNamesFromResponseSchema()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-4o-2024-08-06",
            Call(
                "{\"responseFormat\":{\"type\":\"json\",\"schema\":{\"type\":\"object\",\"properties\":{\"variables\":{\"type\":\"object\",\"propertyNames\":{\"type\":\"string\",\"format\":\"uuid\"},\"additionalProperties\":{\"type\":\"string\"}}},\"required\":[\"variables\"],\"additionalProperties\":false}}}"
            )
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"gpt-4o-2024-08-06\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}],\"response_format\":{\"type\":\"json_schema\",\"json_schema\":{\"schema\":{\"type\":\"object\",\"properties\":{\"variables\":{\"type\":\"object\",\"additionalProperties\":{\"type\":\"string\"}}},\"required\":[\"variables\"],\"additionalProperties\":false},\"strict\":true,\"name\":\"response\"}}}"
        );
        Assert.Equal("compatibility", prepared.Warnings[0].Type);
        Assert.Equal("JSON Schema propertyNames", prepared.Warnings[0].Feature);
        Assert.Equal(OpenAIJsonSchema.PropertyNamesDetails, prepared.Warnings[0].Details);
    }

    [Fact]
    [UpstreamTest(
        Format + "should use json_schema & strict with responseFormat json",
        Coverage = UpstreamCoverage.Covered
    )]
    public void UsesJsonSchemaStrict()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-4o-2024-08-06",
            Call("{\"responseFormat\":{\"type\":\"json\",\"schema\":" + ToolSchema + "}}")
        );
        Assert.Equal("json_schema", prepared.Body["response_format"]!["type"]!.GetValue<string>());
        Assert.True(prepared.Body["response_format"]!["json_schema"]!["strict"]!.GetValue<bool>());
        Assert.Equal(
            "response",
            prepared.Body["response_format"]!["json_schema"]!["name"]!.GetValue<string>()
        );
        Assert.Equal(
            "http://json-schema.org/draft-07/schema#",
            prepared.Body["response_format"]!["json_schema"]!["schema"]![
                "$schema"
            ]!.GetValue<string>()
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(Format + "should set strict with tool call", Coverage = UpstreamCoverage.Covered)]
    public async Task SetsToolChoiceRequired()
    {
        var options = new LanguageModelCallOptions
        {
            Prompt = OpenAITestSupport.Hello().Prompt,
            Tools = new[]
            {
                OpenAITestSupport.Tool("test-tool", "test description", schema: ToolSchema),
            },
            ToolChoice = ToolChoice.Required,
        };
        var prepared = OpenAIChatLanguageModel.Prepare("gpt-4o-2024-08-06", options);
        Assert.Equal("required", prepared.Body["tool_choice"]!.GetValue<string>());
        Assert.Equal(
            "test description",
            prepared.Body["tools"]![0]!["function"]!["description"]!.GetValue<string>()
        );
        Assert.Null(prepared.Body["tools"]![0]!["function"]!["strict"]);
        var result = await GenerateWithTool("gpt-4o-2024-08-06", options);
        Assert.Equal(
            "test-tool",
            Assert.IsType<GeneratedToolCall>(Assert.Single(result.Content)).ToolName
        );
    }
}
