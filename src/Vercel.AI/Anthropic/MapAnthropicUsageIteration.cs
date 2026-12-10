// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.Anthropic;

/// <summary>Maps a wire <c>usage.iterations</c> row onto the <c>providerMetadata.anthropic.iterations</c> shape.</summary>
public static class MapAnthropicUsageIteration
{
    /// <summary>Maps one wire iteration row. Maps to <c>mapAnthropicUsageIteration</c>.</summary>
    public static JsonObject Map(JsonElement iteration)
    {
        var item = new JsonObject { ["type"] = AnthropicJson.String(iteration, "type") };
        if (AnthropicJson.String(iteration, "model") is { } model)
        {
            item["model"] = model;
        }

        item["inputTokens"] = iteration.TryGetProperty("input_tokens", out var input)
            ? AnthropicJson.Node(input)
            : null;
        item["outputTokens"] = iteration.TryGetProperty("output_tokens", out var output)
            ? AnthropicJson.Node(output)
            : null;
        CopyTruthyNumber(
            iteration,
            "cache_creation_input_tokens",
            item,
            "cacheCreationInputTokens"
        );
        CopyTruthyNumber(iteration, "cache_read_input_tokens", item, "cacheReadInputTokens");

        if (
            iteration.TryGetProperty("cache_creation", out var cacheCreation)
            && MapCacheCreation(cacheCreation) is { } mapped
        )
        {
            item["cacheCreation"] = mapped;
        }

        return item;
    }

    private static JsonObject? MapCacheCreation(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (
            !TryTokenCount(value, "ephemeral_5m_input_tokens", out var tokens5m)
            || !TryTokenCount(value, "ephemeral_1h_input_tokens", out var tokens1h)
        )
        {
            return null;
        }

        if ((tokens5m ?? 0) == 0 && (tokens1h ?? 0) == 0)
        {
            return null;
        }

        var result = new JsonObject();
        if (tokens5m is { } five)
        {
            result["ephemeral5mInputTokens"] = five;
        }

        if (tokens1h is { } hour)
        {
            result["ephemeral1hInputTokens"] = hour;
        }

        return result;
    }

    // isOptionalTokenCount: null/undefined, or a non-negative safe integer.
    private static bool TryTokenCount(JsonElement source, string name, out long? count)
    {
        count = null;
        if (!source.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return true;
        }

        // Number.isSafeInteger: finite, integral and within +/-(2^53 - 1), whatever the JSON spelling.
        if (
            value.ValueKind == JsonValueKind.Number
            && value.TryGetDouble(out var parsed)
            && !double.IsInfinity(parsed)
            && parsed >= 0
            && parsed <= 9007199254740991d
            && Math.Floor(parsed) == parsed
        )
        {
            count = (long)parsed;
            return true;
        }

        return false;
    }

    private static void CopyTruthyNumber(
        JsonElement source,
        string from,
        JsonObject target,
        string to
    )
    {
        if (
            source.TryGetProperty(from, out var value)
            && value.ValueKind == JsonValueKind.Number
            && value.GetDouble() != 0
        )
        {
            target[to] = AnthropicJson.Node(value);
        }
    }
}
