// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Cerebras;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.CerebrasTestSupport;

namespace Vercel.AI.Tests.CerebrasChatLanguageModelTests;

/// <summary>Port of <c>cerebras-chat-language-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>finish reason normalization</c>.</summary>
public sealed class DoGenerateFinishReasonNormalizationTests
{
    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-chat-language-model.test.ts::doGenerate > finish reason normalization::preserves the captured first tool-call step",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_json_mode_tool_call_without_text_is_kept()
    {
        var result = await Chat(FixtureCapture("cerebras-structured-output-tools.1.json"))
            .DoGenerateAsync(JsonMode(), CancellationToken.None);
        Assert.Collection(
            result.Content,
            part =>
                Assert.Equal(
                    "The user is asking about a \"magic number\". I see that I have access to a function called \"nonUsefulTool\" which \"returns a magic number\". This seems like exactly what the user is asking for. Let me call this function to get the magic number for them.",
                    Assert.IsType<GeneratedReasoning>(part).Text
                ),
            part => AssertToolCall(part, "85e4fd267")
        );
        Assert.Equal(FinishReason.ToolCalls, result.FinishReason);
        Assert.Equal("tool_calls", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-chat-language-model.test.ts::doGenerate > finish reason normalization::drops the captured repeated tool call when structured output text is present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_json_mode_tool_call_after_text_is_dropped()
    {
        var result = await Chat(FixtureCapture("cerebras-structured-output-tools.2.json"))
            .DoGenerateAsync(JsonMode(), CancellationToken.None);
        Assert.Collection(
            result.Content,
            part => Assert.Equal(SecondStepReasoning, Assert.IsType<GeneratedReasoning>(part).Text),
            part => Assert.Equal("{\"result\":\"2026\"}", Assert.IsType<GeneratedText>(part).Text)
        );
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("tool_calls", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-chat-language-model.test.ts::doGenerate > finish reason normalization::preserves the captured mixed response without structured output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_tool_call_after_text_is_kept_without_json_mode()
    {
        var result = await Chat(FixtureCapture("cerebras-structured-output-tools.2.json"))
            .DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
        Assert.Collection(
            result.Content,
            part => Assert.Equal(SecondStepReasoning, Assert.IsType<GeneratedReasoning>(part).Text),
            part => Assert.Equal("{\"result\":\"2026\"}", Assert.IsType<GeneratedText>(part).Text),
            part => AssertToolCall(part, "0babb4517")
        );
        Assert.Equal(FinishReason.ToolCalls, result.FinishReason);
        Assert.Equal("tool_calls", result.RawFinishReason);
    }
}
