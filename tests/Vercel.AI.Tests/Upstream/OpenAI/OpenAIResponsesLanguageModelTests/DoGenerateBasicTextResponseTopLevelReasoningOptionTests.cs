// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; basic text response &gt; top-level reasoning option</c>.</summary>
public sealed class DoGenerateBasicTextResponseTopLevelReasoningOptionTests
{
    private const string P =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response > top-level reasoning option::";

    private const string HelloInput =
        """[{ "role": "user", "content": [{ "type": "input_text", "text": "Hello" }] }]""";

    private static OpenAIResponsesPreparedRequest Request(
        string modelId,
        Action<LanguageModelCallOptions> configure
    )
    {
        var options = new LanguageModelCallOptions { Prompt = OpenAITestSupport.Hello().Prompt };
        configure(options);
        return OpenAIResponsesLanguageModel.Prepare(modelId, options, false);
    }

    [Fact]
    [UpstreamTest(
        P + "should not set reasoning config when reasoning is \"provider-default\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_set_reasoning_config_when_reasoning_is_provider_default()
    {
        var prepared = Request("o3-mini", options => options.Reasoning = "provider-default");

        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"o3-mini\",\"input\":" + HelloInput + "}"
        );
    }

    [Theory]
    [InlineData("none", "low")]
    [InlineData("minimal", "low")]
    [InlineData("low", "low")]
    [InlineData("medium", "medium")]
    [InlineData("high", "high")]
    [InlineData("xhigh", "high")]
    [UpstreamTest(
        P + "should map top-level reasoning=%s to reasoning effort %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_map_top_level_reasoning_to_reasoning_effort(
        string reasoningValue,
        string expectedEffort
    )
    {
        var prepared = Request("o3-mini", options => options.Reasoning = reasoningValue);

        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"o3-mini\",\"input\":"
                + HelloInput
                + ",\"reasoning\":{\"effort\":\""
                + expectedEffort
                + "\",\"summary\":\"detailed\"}}"
        );
        if (reasoningValue == expectedEffort)
        {
            Assert.Empty(prepared.Warnings);
        }
        else
        {
            var warning = Assert.Single(prepared.Warnings);
            Assert.Equal("compatibility", warning.Type);
            Assert.Equal("reasoning", warning.Feature);
            Assert.Equal(
                $"reasoning \"{reasoningValue}\" is not directly supported by this model. mapped to effort \"{expectedEffort}\".",
                warning.Details
            );
        }
    }

    [Fact]
    [UpstreamTest(
        P + "should pass top-level max reasoning to models that support it",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_top_level_max_reasoning_to_models_that_support_it()
    {
        var prepared = Request("gpt-5.6", options => options.Reasoning = "max");

        Assert.Equal("gpt-5.6", prepared.Body["model"]!.GetValue<string>());
        OpenAITestSupport.Equal(
            prepared.Body["reasoning"],
            """{ "effort": "max", "summary": "detailed" }"""
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P
            + "should let providerOptions.openai.reasoningEffort take precedence over top-level reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_let_providerOptions_openai_reasoningEffort_take_precedence_over_top_level_reasoning()
    {
        var prepared = Request("o3-mini", options =>
        {
            options.Reasoning = "low";
            options.ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                """{"reasoningEffort":"high"}"""
            );
        });

        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"o3-mini\",\"input\":"
                + HelloInput
                + ",\"reasoning\":{\"effort\":\"high\",\"summary\":\"detailed\"}}"
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P
            + "should strip temperature/topP when top-level reasoning is set to non-none value on reasoning model",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_strip_temperature_topP_when_top_level_reasoning_is_set_to_non_none_value_on_reasoning_model()
    {
        var prepared = Request("o3-mini", options =>
        {
            options.Reasoning = "medium";
            options.Temperature = 0.5;
            options.TopP = 0.7;
        });

        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"o3-mini\",\"input\":"
                + HelloInput
                + ",\"reasoning\":{\"effort\":\"medium\",\"summary\":\"detailed\"}}"
        );
        Assert.Equal(2, prepared.Warnings.Count);
        Assert.Equal("unsupported", prepared.Warnings[0].Type);
        Assert.Equal("temperature", prepared.Warnings[0].Feature);
        Assert.Equal(
            "temperature is not supported for reasoning models",
            prepared.Warnings[0].Details
        );
        Assert.Equal("unsupported", prepared.Warnings[1].Type);
        Assert.Equal("topP", prepared.Warnings[1].Feature);
        Assert.Equal("topP is not supported for reasoning models", prepared.Warnings[1].Details);
    }

    [Fact]
    [UpstreamTest(
        P + "should not strip parameters when top-level reasoning is none",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_strip_parameters_when_top_level_reasoning_is_none()
    {
        var prepared = Request("gpt-4o", options =>
        {
            options.Reasoning = "none";
            options.Temperature = 0.5;
            options.TopP = 0.7;
        });

        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"gpt-4o\",\"input\":" + HelloInput + ",\"temperature\":0.5,\"top_p\":0.7}"
        );
        Assert.Empty(prepared.Warnings);
    }
}
