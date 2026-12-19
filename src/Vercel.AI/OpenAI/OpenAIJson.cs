// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

internal static class OpenAIJson
{
    private static readonly JsonSerializerOptions ToolOutputOptions = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>
    /// The text OpenAI receives for a tool result. <c>error-text</c> and <c>error-json</c> are wrapped as <c>{"error": value}</c>.
    /// <c>execution-denied</c> stays the reason. Other types, and a null type, pass through.
    /// </summary>
    public static string ToolOutputText(string? outputType, string? output)
    {
        switch (outputType)
        {
            case "error-text":
                return new JsonObject { ["error"] = output ?? string.Empty }.ToJsonString(
                    ToolOutputOptions
                );
            case "error-json":
                return new JsonObject { ["error"] = JsonNode.Parse(output ?? "null") }.ToJsonString(
                    ToolOutputOptions
                );
            case "execution-denied":
                return output ?? "Tool call execution denied.";
            default:
                return output ?? string.Empty;
        }
    }

    /// <summary>
    /// Like <see cref="ToolOutputText(string?, string?)"/>. For a tool with an output schema, OpenAI parses the string as JSON,
    /// so <c>text</c> and <c>execution-denied</c> become JSON string literals.
    /// </summary>
    public static string ToolOutputText(string? outputType, string? output, bool hasOutputSchema)
    {
        var text = ToolOutputText(outputType, output);
        if (hasOutputSchema && (outputType == "text" || outputType == "execution-denied"))
        {
            return JsonSerializer.Serialize(text, ToolOutputOptions);
        }

        return text;
    }

    public static JsonElement Clone(JsonElement element)
    {
        return element.Clone();
    }

    public static JsonElement Element(JsonNode node)
    {
        using var document = JsonDocument.Parse(node.ToJsonString());
        return document.RootElement.Clone();
    }

    public static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    public static JsonElement? Provider(IReadOnlyDictionary<string, JsonElement>? providerOptions)
    {
        if (providerOptions != null && providerOptions.TryGetValue("openai", out var value))
        {
            return value;
        }

        return null;
    }

    /// <summary>
    /// Merges the options under <paramref name="namespaces"/>; later namespaces win key by key. Maps to
    /// <c>resolveProviderOptions</c> with the <c>merge</c> resolution.
    /// </summary>
    public static JsonElement? MergedProvider(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        params string[] namespaces
    )
    {
        var resolved = ProviderOptionsResolver.Resolve<JsonElement>(
            providerOptions,
            namespaces,
            ProviderOptionsResolution.Merge,
            element => element,
            (first, second) =>
            {
                if (
                    first.ValueKind != JsonValueKind.Object
                    || second.ValueKind != JsonValueKind.Object
                )
                {
                    return second;
                }

                var merged = new JsonObject();
                foreach (var property in first.EnumerateObject())
                {
                    merged[property.Name] = JsonNode.Parse(property.Value.GetRawText());
                }

                foreach (var property in second.EnumerateObject())
                {
                    merged[property.Name] = JsonNode.Parse(property.Value.GetRawText());
                }

                return Element(merged);
            }
        );
        return resolved.Namespaces.Count == 0 ? null : resolved.Options;
    }

    public static JsonElement? Child(JsonElement? element, string name)
    {
        if (
            element == null
            || element.Value.ValueKind != JsonValueKind.Object
            || !element.Value.TryGetProperty(name, out var value)
        )
        {
            return null;
        }

        if (value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return value;
    }

    public static string? String(JsonElement? element, string name)
    {
        var child = Child(element, name);
        if (child == null)
        {
            return null;
        }

        return child.Value.ValueKind == JsonValueKind.String ? child.Value.GetString() : null;
    }

    public static bool? Bool(JsonElement? element, string name)
    {
        var child = Child(element, name);
        if (
            child == null
            || child.Value.ValueKind != JsonValueKind.True
                && child.Value.ValueKind != JsonValueKind.False
        )
        {
            return null;
        }

        return child.Value.GetBoolean();
    }

    public static int? Int(JsonElement? element, string name)
    {
        var child = Child(element, name);
        if (
            child == null
            || child.Value.ValueKind != JsonValueKind.Number
            || !child.Value.TryGetInt32(out var number)
        )
        {
            return null;
        }

        return number;
    }

    public static double? Double(JsonElement? element, string name)
    {
        var child = Child(element, name);
        if (
            child == null
            || child.Value.ValueKind != JsonValueKind.Number
            || !child.Value.TryGetDouble(out var number)
        )
        {
            return null;
        }

        return number;
    }

    public static int? NestedInt(JsonElement element, string objectName, string name)
    {
        if (
            !element.TryGetProperty(objectName, out var child)
            || child.ValueKind != JsonValueKind.Object
        )
        {
            return null;
        }

        if (
            !child.TryGetProperty(name, out var value)
            || value.ValueKind != JsonValueKind.Number
            || !value.TryGetInt32(out var number)
        )
        {
            return null;
        }

        return number;
    }

    public static bool HasProperty(JsonElement element, string objectName, string name)
    {
        return element.TryGetProperty(objectName, out var child)
            && child.ValueKind == JsonValueKind.Object
            && child.TryGetProperty(name, out _);
    }

    public static void Set(JsonObject body, string name, JsonNode? value)
    {
        if (value != null)
        {
            body[name] = value;
        }
    }

    public static JsonNode? Node(JsonElement? element)
    {
        if (
            element == null
            || element.Value.ValueKind == JsonValueKind.Null
            || element.Value.ValueKind == JsonValueKind.Undefined
        )
        {
            return null;
        }

        return JsonNode.Parse(element.Value.GetRawText());
    }

    public static JsonElement? OpenAIObject(JsonElement? providerOptions)
    {
        if (providerOptions == null || providerOptions.Value.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (
            providerOptions.Value.TryGetProperty("openai", out var openai)
            && openai.ValueKind == JsonValueKind.Object
        )
        {
            return openai;
        }

        return providerOptions;
    }

    public static JsonObject? PromptCacheBreakpoint(JsonElement? providerOptions)
    {
        var breakpoint = Child(OpenAIObject(providerOptions), "promptCacheBreakpoint");
        if (breakpoint == null)
        {
            return null;
        }

        return JsonNode.Parse(breakpoint.Value.GetRawText()) as JsonObject;
    }

    /// <summary>
    /// Reads <c>promptCacheBreakpoint</c> under each of <paramref name="namespaces"/> of <paramref name="providerOptions"/>. Later
    /// namespaces win, like the request options that are merged in the same order. Maps to <c>getPromptCacheBreakpoint</c>.
    /// </summary>
    public static JsonObject? PromptCacheBreakpoint(
        JsonElement? providerOptions,
        IReadOnlyList<string> namespaces
    )
    {
        JsonElement? found = null;
        if (providerOptions is { ValueKind: JsonValueKind.Object } options)
        {
            foreach (var name in namespaces)
            {
                if (
                    options.TryGetProperty(name, out var named)
                    && named.ValueKind == JsonValueKind.Object
                    && named.TryGetProperty("promptCacheBreakpoint", out var breakpoint)
                    && breakpoint.ValueKind != JsonValueKind.Null
                )
                {
                    found = breakpoint;
                }
            }
        }

        return found == null ? null : JsonNode.Parse(found.Value.GetRawText()) as JsonObject;
    }

    public static string? ImageDetail(JsonElement? providerOptions)
    {
        return String(OpenAIObject(providerOptions), "imageDetail");
    }

    /// <summary>
    /// Reads the string option <paramref name="key"/> under each of <paramref name="namespaces"/>. Later namespaces win. Maps to <c>getProviderOption</c>.
    /// </summary>
    public static string? GetProviderOption(
        JsonElement? providerOptions,
        IReadOnlyList<string> namespaces,
        string key
    )
    {
        string? found = null;
        if (providerOptions is { ValueKind: JsonValueKind.Object } options)
        {
            foreach (var name in namespaces)
            {
                if (
                    options.TryGetProperty(name, out var named)
                    && named.ValueKind == JsonValueKind.Object
                    && named.TryGetProperty(key, out var detail)
                    && detail.ValueKind == JsonValueKind.String
                )
                {
                    found = detail.GetString();
                }
            }
        }

        return found;
    }

    public static LanguageModelUsage ChatUsage(JsonElement? usage)
    {
        return ConvertOpenAIChatUsage.Convert(usage);
    }

    // Upstream parses the usage with the chat usage schema, which drops unknown fields. The raw usage is that parsed value.
    internal static JsonElement ChatUsageRaw(JsonElement usage)
    {
        var projected = new JsonObject();
        foreach (var property in usage.EnumerateObject())
        {
            switch (property.Name)
            {
                case "prompt_tokens":
                case "completion_tokens":
                case "total_tokens":
                    projected[property.Name] = JsonNode.Parse(property.Value.GetRawText());
                    break;
                case "prompt_tokens_details":
                    projected[property.Name] = ProjectDetails(
                        property.Value,
                        "cached_tokens",
                        "cache_write_tokens"
                    );
                    break;
                case "completion_tokens_details":
                    projected[property.Name] = ProjectDetails(
                        property.Value,
                        "reasoning_tokens",
                        "accepted_prediction_tokens",
                        "rejected_prediction_tokens"
                    );
                    break;
            }
        }

        using var document = JsonDocument.Parse(projected.ToJsonString());
        return document.RootElement.Clone();
    }

    private static JsonNode? ProjectDetails(JsonElement details, params string[] names)
    {
        if (details.ValueKind != JsonValueKind.Object)
        {
            return JsonNode.Parse(details.GetRawText());
        }

        var projected = new JsonObject();
        foreach (var property in details.EnumerateObject())
        {
            if (Array.IndexOf(names, property.Name) >= 0)
            {
                projected[property.Name] = JsonNode.Parse(property.Value.GetRawText());
            }
        }

        return projected;
    }

    public static LanguageModelUsage ResponsesUsage(JsonElement? usage)
    {
        if (usage == null || usage.Value.ValueKind != JsonValueKind.Object)
        {
            return new LanguageModelUsage(null, null, null);
        }

        var element = usage.Value;
        var input = Int(element, "input_tokens") ?? 0;
        var output = Int(element, "output_tokens") ?? 0;
        var total = Int(element, "total_tokens");
        var cacheRead = NestedInt(element, "input_tokens_details", "cached_tokens") ?? 0;
        int? cacheWrite = HasProperty(element, "input_tokens_details", "cache_write_tokens")
            ? NestedInt(element, "input_tokens_details", "cache_write_tokens")
            : null;
        var reasoning = NestedInt(element, "output_tokens_details", "reasoning_tokens") ?? 0;
        return new LanguageModelUsage(
            input,
            output,
            total,
            cacheRead,
            cacheWrite,
            reasoning,
            element.Clone(),
            input - cacheRead - (cacheWrite ?? 0),
            output - reasoning
        );
    }

    public static LanguageModelUsage ResponsesUsage(OpenAIResponsesApi.Usage? usage)
    {
        if (usage is null)
        {
            return new LanguageModelUsage(null, null, null);
        }

        var input = (int)usage.InputTokens;
        var output = (int)usage.OutputTokens;
        var cacheRead = (int)(usage.InputTokensDetails?.CachedTokens ?? 0);
        int? cacheWrite = usage.InputTokensDetails?.CacheWriteTokens is { } written
            ? (int)written
            : null;
        var reasoning = (int)(usage.OutputTokensDetails?.ReasoningTokens ?? 0);
        return new LanguageModelUsage(
            input,
            output,
            usage.TotalTokens is { } total ? (int)total : null,
            cacheRead,
            cacheWrite,
            reasoning,
            usage.Raw,
            input - cacheRead - (cacheWrite ?? 0),
            output - reasoning
        );
    }

    public static LanguageModelUsage CompletionUsage(JsonElement? usage)
    {
        if (usage == null || usage.Value.ValueKind != JsonValueKind.Object)
        {
            return new LanguageModelUsage(null, null, null);
        }

        var element = usage.Value;
        var prompt = Int(element, "prompt_tokens");
        var completion = Int(element, "completion_tokens");
        return new LanguageModelUsage(
            prompt,
            completion,
            Int(element, "total_tokens"),
            raw: element.Clone(),
            noCacheInputTokens: prompt ?? 0,
            textTokens: completion ?? 0
        );
    }

    public static JsonElement ProviderMetadata(JsonObject metadata, string providerName = "openai")
    {
        var root = new JsonObject { [providerName] = metadata };
        return Element(root);
    }

    public static void ApplyHeaders(
        HttpRequestMessage request,
        IReadOnlyDictionary<string, string?>? headers
    )
    {
        if (headers == null)
        {
            return;
        }

        foreach (var pair in headers)
        {
            if (string.IsNullOrEmpty(pair.Value))
            {
                continue;
            }

            if (pair.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (pair.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
            {
                var value = pair.Value!;
                var space = value.IndexOf(' ');
                if (space > 0)
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue(
                        value.Substring(0, space),
                        value.Substring(space + 1)
                    );
                }
                else
                {
                    request.Headers.TryAddWithoutValidation("Authorization", value);
                }

                continue;
            }

            request.Headers.TryAddWithoutValidation(pair.Key, pair.Value);
        }
    }

    /// <summary>Parses a response body. Invalid JSON throws <see cref="JsonParseException"/>.</summary>
    public static JsonDocument ParseResponse(string body)
    {
        try
        {
            return JsonDocument.Parse(body);
        }
        catch (JsonException exception)
        {
            throw new JsonParseException(body, exception);
        }
    }

    public static Dictionary<string, string> CopyHeaders(HttpResponseMessage response)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in response.Headers)
        {
            headers[header.Key] = string.Join(",", header.Value);
        }

        if (response.Content != null)
        {
            foreach (var header in response.Content.Headers)
            {
                headers[header.Key] = string.Join(",", header.Value);
            }
        }

        return headers;
    }

    public static string TopLevel(string mediaType)
    {
        var slash = mediaType.IndexOf('/');
        return slash < 0 ? mediaType : mediaType.Substring(0, slash);
    }

    public static string ResolveFullMediaType(string mediaType, byte[]? data, bool inline)
    {
        return MediaTypes.ResolveFullMediaType(mediaType, inline ? data : null);
    }

    public static string Extension(string mediaType)
    {
        switch (mediaType)
        {
            case "audio/wav":
            case "audio/x-wav":
                return "wav";
            case "audio/mpeg":
            case "audio/mp3":
                return "mp3";
            case "audio/mp4":
            case "audio/m4a":
                return "m4a";
            case "audio/webm":
                return "webm";
            case "audio/flac":
                return "flac";
            case "audio/ogg":
                return "ogg";
            default:
                var slash = mediaType.IndexOf('/');
                return slash >= 0 && slash < mediaType.Length - 1
                    ? mediaType.Substring(slash + 1)
                    : "bin";
        }
    }

    public static DateTimeOffset? UnixSeconds(long? seconds)
    {
        if (seconds == null || seconds.Value == 0)
        {
            return null;
        }

        return DateTimeOffset.FromUnixTimeSeconds(seconds.Value);
    }

    public static long? Unix(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Number)
        {
            return null;
        }

        return value.TryGetInt64(out var seconds) ? seconds : null;
    }
}

internal static class OpenAIClock
{
    public static DateTimeOffset Now(Func<DateTimeOffset>? clock)
    {
        return clock != null ? clock() : DateTimeOffset.UtcNow;
    }
}

internal static class OpenAIForm
{
    public static string Describe(double value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }
}
