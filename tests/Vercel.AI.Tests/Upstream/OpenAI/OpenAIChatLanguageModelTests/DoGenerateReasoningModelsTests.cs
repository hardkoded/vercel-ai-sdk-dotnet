// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAIChatSettingsTestSupport;

namespace Vercel.AI.Tests.OpenAIChatLanguageModelTests;

/// <summary>Port of <c>openai-chat-language-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>reasoning models</c>.</summary>
public sealed class DoGenerateReasoningModelsTests
{
    [Fact]
    [UpstreamTest(
        Reasoning
            + "should clear out temperature, top_p, frequency_penalty, presence_penalty and return warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ClearsSamplingForReasoningModels()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "o4-mini",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                Temperature = 0.5,
                TopP = 0.7,
                FrequencyPenalty = 0.2,
                PresencePenalty = 0.3,
            }
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"o4-mini\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}]}"
        );
        Assert.Equal(4, prepared.Warnings.Count);
        Assert.Equal(
            "temperature is not supported for reasoning models",
            prepared.Warnings[0].Details
        );
        Assert.Equal("topP is not supported for reasoning models", prepared.Warnings[1].Details);
        Assert.Equal(
            "frequencyPenalty is not supported for reasoning models",
            prepared.Warnings[2].Details
        );
        Assert.Equal(
            "presencePenalty is not supported for reasoning models",
            prepared.Warnings[3].Details
        );
    }

    [Fact]
    [UpstreamTest(
        Reasoning + "should preserve disabled reasoning for %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PreservesDisabledReasoningForSolAndLuna()
    {
        foreach (var modelId in new[] { "gpt-6-sol", "gpt-6-luna" })
        {
            var prepared = OpenAIChatLanguageModel.Prepare(
                modelId,
                new LanguageModelCallOptions
                {
                    Prompt = OpenAITestSupport.Hello().Prompt,
                    Temperature = 0,
                    TopP = 0.9,
                    ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                        "{\"reasoningEffort\":\"none\"}"
                    ),
                }
            );
            Assert.Equal("none", prepared.Body["reasoning_effort"]!.GetValue<string>());
            Assert.Equal(0, prepared.Body["temperature"]!.GetValue<double>());
            Assert.Equal(0.9, prepared.Body["top_p"]!.GetValue<double>());
            Assert.Equal(modelId, prepared.Body["model"]!.GetValue<string>());
            Assert.Empty(prepared.Warnings);
        }
    }

    [Theory]
    [InlineData("none")]
    [InlineData("minimal")]
    [UpstreamTest(
        Reasoning + "should send provider reasoning effort %s unchanged for GPT-6 models",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public void SendsProviderReasoningEffortUnchangedForGpt6(string effort)
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-6-astra",
            Call("{\"reasoningEffort\":\"" + effort + "\"}")
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"gpt-6-astra\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}],\"reasoning_effort\":\""
                + effort
                + "\"}"
        );
        Assert.Empty(prepared.Warnings);
    }

    [Theory]
    [InlineData("none")]
    [InlineData("minimal")]
    [UpstreamTest(
        Reasoning + "should map unsupported GPT-6 reasoning %s to the lowest supported effort",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public void MapsUnsupportedGpt6ReasoningToTheLowestSupportedEffort(string reasoning)
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-6-astra",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                Reasoning = reasoning,
            }
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"gpt-6-astra\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}],\"reasoning_effort\":\"low\"}"
        );
        var warning = Assert.Single(prepared.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(
            "reasoning \""
                + reasoning
                + "\" is not directly supported by this model. mapped to effort \"low\".",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        Reasoning + "should strip sampling and logprob settings for GPT-6 models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void StripsGpt6Sampling()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-6-astra",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                Temperature = 0.5,
                TopP = 0.7,
                ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                    "{\"reasoningEffort\":\"low\",\"logprobs\":5}"
                ),
            }
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"gpt-6-astra\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}],\"reasoning_effort\":\"low\"}"
        );
        Assert.Equal("temperature", prepared.Warnings[0].Feature);
        Assert.Equal("topP", prepared.Warnings[1].Feature);
        Assert.Equal(
            "logprobs is not supported for reasoning models",
            prepared.Warnings[2].Message
        );
        Assert.Equal(
            "topLogprobs is not supported for reasoning models",
            prepared.Warnings[3].Message
        );
    }
}
