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

/// <summary>Port of <c>cerebras-chat-language-model.test.ts</c> &gt; <c>doStream</c> &gt; <c>finish reason normalization</c>.</summary>
public sealed class DoStreamFinishReasonNormalizationTests
{
    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-chat-language-model.test.ts::doStream > finish reason normalization::normalizes captured streamed structured output with tool calls finish reason",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_json_mode_stream_with_text_finishes_with_stop()
    {
        var parts = await ChatTestSupport.Read(
            (await Chat(StreamFixtureCapture()).DoStreamAsync(JsonMode(), CancellationToken.None))
        );
        var finish = Assert.IsType<FinishStreamPart>(parts[parts.Count - 1]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal("tool_calls", finish.RawFinishReason);
        JsonAssert.Equal(
            finish.ProviderMetadata!.Value,
            "{\"cerebras\":{\"acceptedPredictionTokens\":0,\"rejectedPredictionTokens\":0}}"
        );
        Assert.Equal(433, finish.Usage.InputTokens);
        Assert.Equal(177, finish.Usage.NoCacheInputTokens);
        Assert.Equal(256, finish.Usage.CacheReadTokens);
        Assert.Null(finish.Usage.CacheWriteTokens);
        Assert.Equal(122, finish.Usage.OutputTokens);
        Assert.Equal(108, finish.Usage.ReasoningTokens);
        Assert.Equal(14, finish.Usage.TextTokens);
        JsonAssert.Equal(
            finish.Usage.Raw!.Value,
            "{\"completion_tokens\":122,\"completion_tokens_details\":{\"accepted_prediction_tokens\":0,\"reasoning_tokens\":108,\"rejected_prediction_tokens\":0},\"prompt_tokens\":433,\"prompt_tokens_details\":{\"cached_tokens\":256},\"total_tokens\":555}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-chat-language-model.test.ts::doStream > finish reason normalization::drops the spurious tool calls from a mixed structured-output stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_json_mode_stream_with_text_drops_tool_calls()
    {
        var parts = await ChatTestSupport.Read(
            (await Chat(StreamFixtureCapture()).DoStreamAsync(JsonMode(), CancellationToken.None))
        );
        Assert.Empty(parts.OfType<ToolCallStreamPart>());
    }
}
