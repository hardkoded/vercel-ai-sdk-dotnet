// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Groq;

/// <summary>Groq finish reason mapping. Maps to <c>map-groq-finish-reason.ts</c>.</summary>
internal static class MapGroqFinishReason
{
    /// <summary>Maps a Groq finish reason. Maps to <c>mapGroqFinishReason</c>.</summary>
    public static FinishReason Map(string? finishReason)
    {
        return finishReason switch
        {
            "stop" => FinishReason.Stop,
            "length" => FinishReason.Length,
            "content_filter" => FinishReason.ContentFilter,
            "function_call" or "tool_calls" => FinishReason.ToolCalls,
            _ => FinishReason.Other,
        };
    }
}
