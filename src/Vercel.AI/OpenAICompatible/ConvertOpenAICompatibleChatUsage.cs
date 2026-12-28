// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAICompatible;

/// <summary>Converts Chat Completions usage. Maps to <c>convert-openai-compatible-chat-usage.ts</c>.</summary>
internal static class ConvertOpenAICompatibleChatUsage
{
    /// <summary>Maps a Chat Completions usage object. A missing object leaves token counts unset. Maps to <c>convertOpenAICompatibleChatUsage</c>.</summary>
    public static OpenAICompatibleUsage Convert(JsonElement? usage)
    {
        if (usage is not { ValueKind: JsonValueKind.Object } element)
        {
            return OpenAICompatibleUsage.Missing;
        }

        var prompt = ReadInt(element, "prompt_tokens") ?? 0;
        var completion = ReadInt(element, "completion_tokens") ?? 0;
        var total = ReadInt(element, "total_tokens");
        var cache = ReadNestedInt(element, "prompt_tokens_details", "cached_tokens") ?? 0;
        var cacheWrite = ReadNestedInt(element, "prompt_tokens_details", "cache_write_tokens");
        var reasoning = ReadNestedInt(element, "completion_tokens_details", "reasoning_tokens")
            ?? 0;
        var modelUsage = new LanguageModelUsage(
            prompt,
            completion,
            total,
            cacheReadTokens: cache,
            cacheWriteTokens: cacheWrite,
            reasoningTokens: reasoning,
            raw: element.Clone(),
            noCacheInputTokens: prompt - cache - (cacheWrite ?? 0),
            textTokens: Math.Max(0, completion - reasoning)
        );
        return new OpenAICompatibleUsage(
            modelUsage,
            ReadNestedInt(element, "completion_tokens_details", "accepted_prediction_tokens"),
            ReadNestedInt(element, "completion_tokens_details", "rejected_prediction_tokens")
        );
    }

    private static double? ReadInt(JsonElement element, string name)
    {
        if (
            !element.TryGetProperty(name, out var value)
            || value.ValueKind != JsonValueKind.Number
            || !value.TryGetDouble(out var number)
        )
        {
            return null;
        }

        return number;
    }

    private static double? ReadNestedInt(JsonElement element, string parent, string name)
    {
        if (
            !element.TryGetProperty(parent, out var child)
            || child.ValueKind != JsonValueKind.Object
        )
        {
            return null;
        }

        return ReadInt(child, name);
    }
}
