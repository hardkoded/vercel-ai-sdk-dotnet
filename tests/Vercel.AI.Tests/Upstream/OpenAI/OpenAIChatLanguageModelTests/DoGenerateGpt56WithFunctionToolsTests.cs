// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.OpenAIChatLanguageModelTests;

/// <summary>Port of <c>openai-chat-language-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>GPT-5.6 with function tools</c>.</summary>
public sealed class DoGenerateGpt56WithFunctionToolsTests
{
    private const string Prefix =
        "packages/openai/src/chat/openai-chat-language-model.test.ts::doGenerate > GPT-5.6 with function tools::";

    private const string ToolsWarning =
        "gpt-5.6-luna does not support function tools with reasoning in the Chat Completions API. reasoning effort set to \"none\". Use the Responses API to combine reasoning with function tools.";

    private static OpenAIChatPreparedRequest Prepare(
        string? reasoning,
        bool withTools = true,
        string? openai = null
    )
    {
        return OpenAIChatLanguageModel.Prepare(
            "gpt-5.6-luna",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                Reasoning = reasoning,
                Tools = withTools ? [OpenAITestSupport.Tool("test-tool", null)] : null,
                ProviderOptions =
                    openai == null ? null : OpenAITestSupport.OpenAIOptionsJson(openai),
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send reasoning effort none with a warning when reasoning is requested",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsReasoningEffortNoneWithAWarningWhenReasoningIsRequested()
    {
        var prepared = Prepare("low");

        Assert.Equal("none", prepared.Body["reasoning_effort"]!.GetValue<string>());
        var warning = Assert.Single(prepared.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(ToolsWarning, warning.Details);
    }

    [Theory]
    [InlineData("none")]
    [InlineData("provider-default")]
    [InlineData(null)]
    [UpstreamTest(
        Prefix + "should send reasoning effort none without a warning when reasoning is %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsReasoningEffortNoneWithoutAWarning(string? reasoning)
    {
        var prepared = Prepare(reasoning);

        Assert.Equal("none", prepared.Body["reasoning_effort"]!.GetValue<string>());
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send providerOptions reasoningEffort unchanged",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsProviderOptionsReasoningEffortUnchanged()
    {
        var prepared = Prepare("medium", openai: "{\"reasoningEffort\":\"low\"}");

        Assert.Equal("low", prepared.Body["reasoning_effort"]!.GetValue<string>());
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not change reasoning without tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public void DoesNotChangeReasoningWithoutTools()
    {
        var prepared = Prepare("low", withTools: false);

        Assert.Equal("low", prepared.Body["reasoning_effort"]!.GetValue<string>());
    }
}
