// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.ConvertOpenAIChatUsageTests;

/// <summary>Port of <c>convert-openai-chat-usage.test.ts</c> &gt; <c>convertOpenAIChatUsage</c>.</summary>
public sealed class ConvertOpenAIChatUsageTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/chat/convert-openai-chat-usage.test.ts::convertOpenAIChatUsage::clamps text tokens at 0 when reasoning exceeds completion",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ClampsTextTokensAt0WhenReasoningExceedsCompletion()
    {
        var usage = OpenAITestSupport.Json(
            "{\"prompt_tokens\":951,\"completion_tokens\":6000,\"total_tokens\":6952,\"prompt_tokens_details\":{\"cached_tokens\":60},\"completion_tokens_details\":{\"reasoning_tokens\":6001}}"
        );

        var result = Vercel.AI.OpenAI.ConvertOpenAIChatUsage.Convert(usage);

        Assert.Equal(951, result.InputTokens);
        Assert.Equal(891, result.NoCacheInputTokens);
        Assert.Equal(60, result.CacheReadTokens);
        Assert.Null(result.CacheWriteTokens);
        Assert.Equal(6000, result.OutputTokens);
        Assert.Equal(0, result.TextTokens);
        Assert.Equal(6001, result.ReasoningTokens);
        JsonAssert.Equal(result.Raw!.Value, usage.GetRawText());
    }
}
