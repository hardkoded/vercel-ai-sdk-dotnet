// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.AmazonBedrock;

/// <summary>
/// Converts a Converse <c>usage</c> object. Bedrock <c>inputTokens</c> excludes cache tokens;
/// the V4 input total adds cache read and cache write.
/// </summary>
public static class AmazonBedrockUsage
{
    /// <summary>Converts <paramref name="usage"/>. A missing object leaves the token counts unset.</summary>
    public static LanguageModelUsage Convert(JsonElement? usage)
    {
        if (
            usage is not { } element
            || element.ValueKind == JsonValueKind.Null
            || element.ValueKind == JsonValueKind.Undefined
        )
        {
            return new LanguageModelUsage(null, null, null);
        }

        if (element.ValueKind != JsonValueKind.Object)
        {
            return new LanguageModelUsage(null, null, null);
        }

        var input = ReadInt(element, "inputTokens") ?? 0;
        var output = ReadInt(element, "outputTokens") ?? 0;
        var cacheRead = ReadCache(element, "cacheReadInputTokens");
        var cacheWrite = ReadCache(element, "cacheWriteInputTokens");
        double? total =
            element.TryGetProperty("totalTokens", out var totalElement)
            && totalElement.ValueKind == JsonValueKind.Number
                ? totalElement.GetDouble()
                : null;
        return new LanguageModelUsage(
            input + cacheRead + cacheWrite,
            output,
            total,
            cacheRead,
            cacheWrite,
            raw: element.Clone(),
            noCacheInputTokens: input,
            textTokens: output
        );
    }

    /// <summary>
    /// Checks the fields of a Converse <c>usage</c> object that upstream's response and stream schemas
    /// validate. Returns the offending field, or <c>null</c> when the object is valid.
    /// </summary>
    internal static string? Validate(JsonElement usage, bool requireTotalTokens)
    {
        if (usage.ValueKind != JsonValueKind.Object)
        {
            return "usage";
        }

        foreach (var name in new[] { "inputTokens", "outputTokens" })
        {
            if (!IsNumber(usage, name, false))
            {
                return name;
            }
        }

        if (!IsNumber(usage, "totalTokens", !requireTotalTokens))
        {
            return "totalTokens";
        }

        foreach (var name in new[] { "cacheReadInputTokens", "cacheWriteInputTokens" })
        {
            if (!IsNumber(usage, name, true))
            {
                return name;
            }
        }

        if (
            usage.TryGetProperty("cacheDetails", out var details)
            && details.ValueKind != JsonValueKind.Null
        )
        {
            if (details.ValueKind != JsonValueKind.Array)
            {
                return "cacheDetails";
            }

            foreach (var detail in details.EnumerateArray())
            {
                if (detail.ValueKind != JsonValueKind.Object)
                {
                    return "cacheDetails";
                }

                if (!IsNumber(detail, "inputTokens", false))
                {
                    return "inputTokens";
                }

                if (
                    !detail.TryGetProperty("ttl", out var ttl)
                    || ttl.ValueKind != JsonValueKind.String
                )
                {
                    return "ttl";
                }
            }
        }

        return null;
    }

    private static bool IsNumber(JsonElement element, string name, bool optional)
    {
        if (
            !element.TryGetProperty(name, out var value)
            || value.ValueKind == JsonValueKind.Undefined
            || (optional && value.ValueKind == JsonValueKind.Null)
        )
        {
            return optional;
        }

        return value.ValueKind == JsonValueKind.Number;
    }

    private static double ReadCache(JsonElement usage, string name)
    {
        if (
            !usage.TryGetProperty(name, out var value)
            || value.ValueKind == JsonValueKind.Null
            || value.ValueKind == JsonValueKind.Undefined
        )
        {
            return 0;
        }

        return value.ValueKind == JsonValueKind.Number ? value.GetDouble() : 0;
    }

    private static double? ReadInt(JsonElement usage, string name)
    {
        if (!usage.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Number)
        {
            return null;
        }

        return value.GetDouble();
    }
}
