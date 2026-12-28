// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>Token usage converted from Gemini <c>usageMetadata</c>.</summary>
public sealed class GoogleTokenUsage
{
    /// <summary>Creates converted usage. <see cref="CacheWrite"/> stays null because Gemini does not report cache writes.</summary>
    public GoogleTokenUsage(
        double inputTotal,
        double noCache,
        double cacheRead,
        double outputTotal,
        double text,
        double reasoning,
        JsonElement? raw
    )
    {
        InputTotal = inputTotal;
        NoCache = noCache;
        CacheRead = cacheRead;
        OutputTotal = outputTotal;
        Text = text;
        Reasoning = reasoning;
        Raw = raw;
    }

    /// <summary>Prompt tokens plus tool-use prompt tokens.</summary>
    public double InputTotal { get; }

    /// <summary>Input tokens that were not served from cache.</summary>
    public double NoCache { get; }

    /// <summary>Cached content tokens.</summary>
    public double CacheRead { get; }

    /// <summary>Always null. Gemini does not report cache writes.</summary>
    public double? CacheWrite
    {
        get { return null; }
    }

    /// <summary>Candidate tokens plus thought tokens.</summary>
    public double OutputTotal { get; }

    /// <summary>Candidate tokens.</summary>
    public double Text { get; }

    /// <summary>Thought tokens.</summary>
    public double Reasoning { get; }

    /// <summary>The original usage object.</summary>
    public JsonElement? Raw { get; }

    /// <summary>Maps onto the shared usage type. Cache writes stay unset.</summary>
    public LanguageModelUsage ToLanguageModelUsage()
    {
        return new LanguageModelUsage(
            InputTotal,
            OutputTotal,
            InputTotal + OutputTotal,
            CacheRead,
            null,
            Reasoning,
            Raw,
            NoCache,
            Text
        );
    }
}

/// <summary>Converts Gemini <c>usageMetadata</c>.</summary>
public static class GoogleUsage
{
    /// <summary>
    /// Adds tool-use prompt tokens to the input total and thought tokens to the output total.
    /// Returns null when <paramref name="usage"/> is missing.
    /// </summary>
    public static GoogleTokenUsage? Convert(JsonElement? usage)
    {
        if (
            usage is not { } element
            || element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        )
        {
            return null;
        }

        Validate(element);
        var prompt = Count(element, "promptTokenCount");
        var candidates = Count(element, "candidatesTokenCount");
        var toolUse = Count(element, "toolUsePromptTokenCount");
        var cached = Count(element, "cachedContentTokenCount");
        var thoughts = Count(element, "thoughtsTokenCount");
        var input = prompt + toolUse;
        return new GoogleTokenUsage(
            input,
            input - cached,
            cached,
            candidates + thoughts,
            candidates,
            thoughts,
            element.Clone()
        );
    }

    /// <summary>
    /// Sums the usage metadata of two requests, such as the hops of a long decode response that was continued automatically.
    /// Numeric counts add, a missing count is the other side, and other fields come from <paramref name="b"/>.
    /// </summary>
    public static JsonElement? Add(JsonElement? a, JsonElement? b)
    {
        var left = IsObject(a) ? a!.Value : (JsonElement?)null;
        var right = IsObject(b) ? b!.Value : (JsonElement?)null;
        if (left == null || right == null)
        {
            return right ?? left;
        }

        var sum = new JsonObject();
        foreach (var property in left.Value.EnumerateObject())
        {
            sum[property.Name] = property.Value.ToNode();
        }

        foreach (var property in right.Value.EnumerateObject())
        {
            sum[property.Name] = property.Value.ToNode();
        }

        foreach (var name in CountFields)
        {
            var total = AddCounts(left.Value, right.Value, name);
            if (total != null)
            {
                sum[name] = total;
            }
        }

        foreach (var name in DetailFields)
        {
            var total = AddDetails(left.Value, right.Value, name);
            if (total != null)
            {
                sum[name] = total;
            }
        }

        return JsonStrings.SerializeToElement(sum);
    }

    // Maps usageSchema: the counts are numbers, the tier fields are strings, and the details are arrays of
    // { modality: string, tokenCount: number }. Each may be null or absent.
    internal static void Validate(JsonElement usage)
    {
        if (usage.ValueKind != JsonValueKind.Object)
        {
            throw Invalid(usage, "usageMetadata must be an object.");
        }

        foreach (var name in CountFields)
        {
            if (
                usage.TryGetProperty(name, out var count)
                && count.ValueKind is not (JsonValueKind.Number or JsonValueKind.Null)
            )
            {
                throw Invalid(usage, name + " must be a number.");
            }
        }

        foreach (var name in new[] { "trafficType", "serviceTier" })
        {
            if (
                usage.TryGetProperty(name, out var text)
                && text.ValueKind is not (JsonValueKind.String or JsonValueKind.Null)
            )
            {
                throw Invalid(usage, name + " must be a string.");
            }
        }

        foreach (var name in DetailFields)
        {
            if (
                !usage.TryGetProperty(name, out var details)
                || details.ValueKind == JsonValueKind.Null
            )
            {
                continue;
            }

            if (details.ValueKind != JsonValueKind.Array)
            {
                throw Invalid(usage, name + " must be an array.");
            }

            foreach (var item in details.EnumerateArray())
            {
                if (
                    item.ValueKind != JsonValueKind.Object
                    || !item.TryGetProperty("modality", out var modality)
                    || modality.ValueKind != JsonValueKind.String
                    || !item.TryGetProperty("tokenCount", out var tokenCount)
                    || tokenCount.ValueKind != JsonValueKind.Number
                )
                {
                    throw Invalid(
                        usage,
                        name + " items need a string modality and a number tokenCount."
                    );
                }
            }
        }
    }

    private static InvalidResponseDataException Invalid(JsonElement usage, string message)
    {
        return new InvalidResponseDataException(
            usage.GetRawText(),
            "Invalid Google response: " + message
        );
    }

    private static readonly string[] CountFields =
    {
        "promptTokenCount",
        "candidatesTokenCount",
        "toolUsePromptTokenCount",
        "totalTokenCount",
        "cachedContentTokenCount",
        "thoughtsTokenCount",
    };

    private static readonly string[] DetailFields =
    {
        "promptTokensDetails",
        "cacheTokensDetails",
        "candidatesTokensDetails",
        "toolUsePromptTokensDetails",
    };

    private static bool IsObject(JsonElement? element)
    {
        return element is { ValueKind: JsonValueKind.Object };
    }

    private static double? Number(JsonElement element, string name)
    {
        return
            element.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.Number
            && value.TryGetDouble(out var count)
            ? count
            : null;
    }

    private static JsonNode? AddCounts(JsonElement a, JsonElement b, string name)
    {
        var left = Number(a, name);
        var right = Number(b, name);
        if (left == null && right == null)
        {
            return null;
        }

        return JsonValue.Create((left ?? 0) + (right ?? 0));
    }

    private static JsonNode? AddDetails(JsonElement a, JsonElement b, string name)
    {
        var hasLeft = a.TryGetProperty(name, out var left) && left.ValueKind == JsonValueKind.Array;
        var hasRight =
            b.TryGetProperty(name, out var right) && right.ValueKind == JsonValueKind.Array;
        if (!hasLeft || !hasRight)
        {
            return null;
        }

        var totals = new List<KeyValuePair<string, double>>();
        foreach (var item in left.EnumerateArray().Concat(right.EnumerateArray()))
        {
            var modality =
                item.TryGetProperty("modality", out var m) && m.ValueKind == JsonValueKind.String
                    ? m.GetStringValue() ?? string.Empty
                    : string.Empty;
            var count = Number(item, "tokenCount") ?? 0;
            var index = totals.FindIndex(entry => entry.Key == modality);
            if (index < 0)
            {
                totals.Add(new KeyValuePair<string, double>(modality, count));
            }
            else
            {
                totals[index] = new KeyValuePair<string, double>(
                    modality,
                    totals[index].Value + count
                );
            }
        }

        var result = new JsonArray();
        foreach (var entry in totals)
        {
            result.Add(new JsonObject { ["modality"] = entry.Key, ["tokenCount"] = entry.Value });
        }

        return result;
    }

    private static double Count(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Number)
        {
            return 0;
        }

        return value.TryGetDouble(out var count) ? count : 0;
    }
}
