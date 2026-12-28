// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAI;

/// <summary>Port of <c>convert-openai-chat-usage.ts</c>.</summary>
internal static class ConvertOpenAIChatUsage
{
    /// <summary>Converts a Chat Completions <c>usage</c> object.</summary>
    public static LanguageModelUsage Convert(JsonElement? usage)
    {
        if (usage == null || usage.Value.ValueKind != JsonValueKind.Object)
        {
            return new LanguageModelUsage(null, null, null);
        }

        var element = usage.Value;
        var prompt = OpenAIJson.Double(element, "prompt_tokens") ?? 0;
        var completion = OpenAIJson.Double(element, "completion_tokens") ?? 0;
        var total = OpenAIJson.Double(element, "total_tokens");
        var cacheRead = OpenAIJson.NestedDouble(element, "prompt_tokens_details", "cached_tokens")
            ?? 0;
        double? cacheWrite = OpenAIJson.HasProperty(
            element,
            "prompt_tokens_details",
            "cache_write_tokens"
        )
            ? OpenAIJson.NestedDouble(element, "prompt_tokens_details", "cache_write_tokens")
            : null;
        var reasoning = OpenAIJson.NestedDouble(
            element,
            "completion_tokens_details",
            "reasoning_tokens"
        ) ?? 0;
        return new LanguageModelUsage(
            prompt,
            completion,
            total,
            cacheRead,
            cacheWrite,
            reasoning,
            OpenAIJson.ChatUsageRaw(element),
            prompt - cacheRead - (cacheWrite ?? 0),
            Math.Max(0, completion - reasoning)
        );
    }
}
