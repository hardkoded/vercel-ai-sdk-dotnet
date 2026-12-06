// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using UsageConverter = Vercel.AI.OpenAICompatible.ConvertOpenAICompatibleChatUsage;

namespace Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertOpenAICompatibleChatUsage;

/// <summary>Port of <c>convert-openai-compatible-chat-usage.test.ts</c> &gt; <c>convertOpenAICompatibleChatUsage</c>.</summary>
public sealed class ConvertOpenAICompatibleChatUsageTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/convert-openai-compatible-chat-usage.test.ts::convertOpenAICompatibleChatUsage::";

    private static JsonElement Json(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static void AssertUsage(
        LanguageModelUsage usage,
        int inputTotal,
        int noCache,
        int cacheRead,
        int outputTotal,
        int text,
        int reasoning,
        JsonElement raw,
        int? cacheWrite = null
    )
    {
        Assert.Equal(inputTotal, usage.InputTokens);
        Assert.Equal(noCache, usage.NoCacheInputTokens);
        Assert.Equal(cacheRead, usage.CacheReadTokens);
        Assert.Equal(cacheWrite, usage.CacheWriteTokens);
        Assert.Equal(outputTotal, usage.OutputTokens);
        Assert.Equal(text, usage.TextTokens);
        Assert.Equal(reasoning, usage.ReasoningTokens);
        Assert.Equal(raw.GetRawText(), usage.Raw!.Value.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns null usage when usage is missing",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Returns_null_usage_when_usage_is_missing()
    {
        var usage = UsageConverter.Convert(null).Usage;

        Assert.Same(LanguageModelUsage.Null, usage);
        Assert.Null(usage.InputTokens);
        Assert.Null(usage.NoCacheInputTokens);
        Assert.Null(usage.CacheReadTokens);
        Assert.Null(usage.CacheWriteTokens);
        Assert.Null(usage.OutputTokens);
        Assert.Null(usage.TextTokens);
        Assert.Null(usage.ReasoningTokens);
        Assert.Null(usage.Raw);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "splits completion tokens into text and reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Splits_completion_tokens_into_text_and_reasoning()
    {
        var raw = Json(
            "{\"prompt_tokens\":10,\"completion_tokens\":20,\"completion_tokens_details\":{\"reasoning_tokens\":5}}"
        );

        AssertUsage(UsageConverter.Convert(raw).Usage, 10, 10, 0, 20, 15, 5, raw);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "clamps text tokens at 0 when reasoning exceeds completion",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Clamps_text_tokens_at_0_when_reasoning_exceeds_completion()
    {
        // Provider-inconsistent usage (Baseten Kimi-K3, finish_reason 'length'):
        // completion_tokens undercounts the actual generation, so
        // completion_tokens_details.reasoning_tokens > completion_tokens.
        var raw = Json(
            "{\"prompt_tokens\":951,\"completion_tokens\":6000,\"total_tokens\":6952,\"prompt_tokens_details\":{\"cached_tokens\":60},\"completion_tokens_details\":{\"reasoning_tokens\":6001}}"
        );

        AssertUsage(UsageConverter.Convert(raw).Usage, 951, 891, 60, 6000, 0, 6001, raw);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "maps cache_write_tokens and subtracts them from noCache",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4296b459cb2d41ad8b3b1fb29c1b0c76e3721171"
    )]
    public void Maps_cache_write_tokens_and_subtracts_them_from_noCache()
    {
        var raw = Json(
            "{\"prompt_tokens\":3680,\"completion_tokens\":5,\"prompt_tokens_details\":{\"cached_tokens\":0,\"cache_write_tokens\":3678}}"
        );

        AssertUsage(UsageConverter.Convert(raw).Usage, 3680, 2, 0, 5, 5, 0, raw, 3678);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "maps cached_tokens and cache_write_tokens together",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4296b459cb2d41ad8b3b1fb29c1b0c76e3721171"
    )]
    public void Maps_cached_tokens_and_cache_write_tokens_together()
    {
        var raw = Json(
            "{\"prompt_tokens\":1000,\"completion_tokens\":100,\"prompt_tokens_details\":{\"cached_tokens\":400,\"cache_write_tokens\":500}}"
        );

        AssertUsage(UsageConverter.Convert(raw).Usage, 1000, 100, 400, 100, 100, 0, raw, 500);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves cacheWrite as 0 when cache_write_tokens is 0",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4296b459cb2d41ad8b3b1fb29c1b0c76e3721171"
    )]
    public void Preserves_cacheWrite_as_0_when_cache_write_tokens_is_0()
    {
        var raw = Json(
            "{\"prompt_tokens\":100,\"completion_tokens\":20,\"prompt_tokens_details\":{\"cached_tokens\":10,\"cache_write_tokens\":0}}"
        );

        AssertUsage(UsageConverter.Convert(raw).Usage, 100, 90, 10, 20, 20, 0, raw, 0);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "maps null cache_write_tokens to undefined",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4296b459cb2d41ad8b3b1fb29c1b0c76e3721171"
    )]
    public void Maps_null_cache_write_tokens_to_undefined()
    {
        var raw = Json(
            "{\"prompt_tokens\":100,\"completion_tokens\":20,\"prompt_tokens_details\":{\"cached_tokens\":10,\"cache_write_tokens\":null}}"
        );

        AssertUsage(UsageConverter.Convert(raw).Usage, 100, 90, 10, 20, 20, 0, raw, null);
    }
}
