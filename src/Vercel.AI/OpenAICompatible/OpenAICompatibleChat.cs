// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAICompatible;

/// <summary>Shared OpenAI-compatible chat request and response helpers.</summary>
public static class OpenAICompatibleChat
{
    /// <summary>Provider id for a model kind, such as <c>groq.chat</c>.</summary>
    public static string Qualify(string? providerName, string kind)
    {
        if (string.IsNullOrEmpty(providerName))
        {
            return kind ?? string.Empty;
        }

        return providerName + "." + kind;
    }

    /// <summary>First segment of a provider id. <c>anthropic.beta</c> is <c>anthropic</c>.</summary>
    public static string BaseProviderName(string? providerId)
    {
        if (string.IsNullOrEmpty(providerId))
        {
            return string.Empty;
        }

        var dot = providerId!.IndexOf('.');
        return dot < 0 ? providerId : providerId.Substring(0, dot);
    }

    /// <summary>Converts <c>provider-name</c> and <c>provider_name</c> to <c>providerName</c>.</summary>
    public static string ToCamelCase(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(value.Length);
        var upper = false;
        for (var i = 0; i < value.Length; i++)
        {
            var ch = value[i];
            if (ch == '_' || ch == '-')
            {
                upper = true;
                continue;
            }

            if (upper)
            {
                if (ch >= 'a' && ch <= 'z')
                {
                    builder.Append(char.ToUpperInvariant(ch));
                }
                else
                {
                    builder.Append(ch);
                }

                upper = false;
                continue;
            }

            builder.Append(ch);
        }

        return builder.ToString();
    }

    /// <summary>
    /// Prefers the camelCase provider-options key when the caller supplied it.
    /// </summary>
    public static string ResolveProviderOptionsKey(
        string rawName,
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var camel = ToCamelCase(rawName);
        if (
            !string.Equals(camel, rawName, StringComparison.Ordinal)
            && HasOptions(providerOptions, camel)
        )
        {
            return camel;
        }

        return rawName ?? string.Empty;
    }

    /// <summary>
    /// Adds a deprecation warning when <paramref name="providerOptions"/> uses a non-camelCase key.
    /// </summary>
    public static void WarnIfDeprecated(
        string rawName,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IList<CallWarning> warnings
    )
    {
        var camel = ToCamelCase(rawName ?? string.Empty);
        if (
            !string.Equals(camel, rawName, StringComparison.Ordinal)
            && HasOptions(providerOptions, rawName ?? string.Empty)
        )
        {
            warnings.Add(
                CallWarning.Deprecated(
                    "providerOptions key \'" + rawName + "\'",
                    "Use \'" + camel + "\' instead."
                )
            );
        }
    }

    /// <summary>True when <paramref name="key"/> is present and not JSON null.</summary>
    public static bool HasOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string key
    )
    {
        if (
            providerOptions == null
            || string.IsNullOrEmpty(key)
            || !providerOptions.TryGetValue(key, out var value)
        )
        {
            return false;
        }

        return value.ValueKind != JsonValueKind.Null && value.ValueKind != JsonValueKind.Undefined;
    }

    /// <summary>Maps a Chat Completions usage object. A missing object leaves token counts unset.</summary>
    public static OpenAICompatibleUsage ConvertUsage(JsonElement? usage)
    {
        if (usage is not { } element || element.ValueKind != JsonValueKind.Object)
        {
            return OpenAICompatibleUsage.Missing;
        }

        var prompt = ReadInt(element, "prompt_tokens") ?? 0;
        var completion = ReadInt(element, "completion_tokens") ?? 0;
        var total = ReadInt(element, "total_tokens");
        var cache = ReadNestedInt(element, "prompt_tokens_details", "cached_tokens") ?? 0;
        var reasoning = ReadNestedInt(element, "completion_tokens_details", "reasoning_tokens")
            ?? 0;
        var modelUsage = new LanguageModelUsage(
            prompt,
            completion,
            total,
            cacheReadTokens: cache,
            reasoningTokens: reasoning,
            raw: element.Clone(),
            noCacheInputTokens: prompt - cache,
            textTokens: Math.Max(0, completion - reasoning)
        );
        return new OpenAICompatibleUsage(
            modelUsage,
            ReadNestedInt(element, "completion_tokens_details", "accepted_prediction_tokens"),
            ReadNestedInt(element, "completion_tokens_details", "rejected_prediction_tokens")
        );
    }

    /// <summary>Maps a Completions usage object. A missing object leaves token counts unset.</summary>
    public static LanguageModelUsage ConvertCompletionUsage(JsonElement? usage)
    {
        if (usage is not { } element || element.ValueKind != JsonValueKind.Object)
        {
            return new LanguageModelUsage(null, null, null);
        }

        var prompt = ReadInt(element, "prompt_tokens") ?? 0;
        var completion = ReadInt(element, "completion_tokens") ?? 0;
        return new LanguageModelUsage(
            prompt,
            completion,
            ReadInt(element, "total_tokens"),
            raw: element.Clone(),
            noCacheInputTokens: prompt,
            textTokens: completion
        );
    }

    /// <summary>Reads <c>error.message</c> or a string <c>error</c> without appending <c>param</c>.</summary>
    public static string? ReadErrorMessage(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(body!);
            var root = document.RootElement;
            if (
                root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("error", out var error)
            )
            {
                return null;
            }

            if (error.ValueKind == JsonValueKind.String)
            {
                return error.GetString();
            }

            if (
                error.ValueKind == JsonValueKind.Object
                && error.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.String
            )
            {
                return message.GetString();
            }
        }
        catch (JsonException) { }

        return null;
    }

    /// <summary>Copies an API exception onto the same status type with a new message.</summary>
    public static ApiException WithMessage(ApiException exception, string message)
    {
        return WithErrorData(
            ProviderHttp.MapStatusWithHeaders(
                exception.StatusCode,
                message,
                exception.ResponseBody,
                exception.ResponseHeaders
            ),
            exception.ResponseBody
        );
    }

    /// <summary>Keeps the parsed JSON error body as <see cref="ApiException.ErrorData"/>, like <c>APICallError.data</c>.</summary>
    public static ApiException WithErrorData(ApiException exception, string? body)
    {
        if (exception.ErrorData != null || string.IsNullOrWhiteSpace(body))
        {
            return exception;
        }

        try
        {
            using var document = JsonDocument.Parse(body!);
            if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                exception.SetErrorData(document.RootElement.Clone());
            }
        }
        catch (JsonException) { }

        return exception;
    }

    /// <summary>Top-level reasoning values other than <c>provider-default</c> are sent as <c>reasoning_effort</c>.</summary>
    public static bool IsCustomReasoning(string? reasoning)
    {
        return reasoning != null
            && !string.Equals(reasoning, "provider-default", StringComparison.Ordinal);
    }

    /// <summary>Converts text and thinking content. Unknown parts are ignored.</summary>
    public static List<OpenAICompatibleContentPart> ConvertContent(JsonElement content)
    {
        var parts = new List<OpenAICompatibleContentPart>();
        if (content.ValueKind == JsonValueKind.String)
        {
            var text = content.GetString();
            if (!string.IsNullOrEmpty(text))
            {
                parts.Add(new OpenAICompatibleContentPart(false, text!));
            }

            return parts;
        }

        if (content.ValueKind != JsonValueKind.Array)
        {
            return parts;
        }

        foreach (var part in content.EnumerateArray())
        {
            if (
                part.ValueKind != JsonValueKind.Object
                || !part.TryGetProperty("type", out var typeElement)
            )
            {
                continue;
            }

            var type = typeElement.GetString();
            if (
                type == "text"
                && part.TryGetProperty("text", out var textElement)
                && textElement.ValueKind == JsonValueKind.String
            )
            {
                var text = textElement.GetString();
                if (!string.IsNullOrEmpty(text))
                {
                    parts.Add(new OpenAICompatibleContentPart(false, text!));
                }
            }
            else if (
                type == "thinking"
                && part.TryGetProperty("thinking", out var thinking)
                && thinking.ValueKind == JsonValueKind.Array
            )
            {
                var builder = new StringBuilder();
                foreach (var chunk in thinking.EnumerateArray())
                {
                    if (
                        chunk.ValueKind == JsonValueKind.Object
                        && chunk.TryGetProperty("type", out var chunkType)
                        && chunkType.GetString() == "text"
                        && chunk.TryGetProperty("text", out var chunkText)
                        && chunkText.ValueKind == JsonValueKind.String
                    )
                    {
                        builder.Append(chunkText.GetString());
                    }
                }

                if (builder.Length > 0)
                {
                    parts.Add(new OpenAICompatibleContentPart(true, builder.ToString()));
                }
            }
        }

        return parts;
    }

    /// <summary>
    /// Builds provider metadata for accepted and rejected prediction tokens, on top of what a metadata extractor returned.
    /// An extractor entry replaces the default entry of the same key.
    /// </summary>
    public static JsonElement ProviderMetadata(
        string metadataKey,
        JsonObject? extracted,
        int? acceptedPredictionTokens,
        int? rejectedPredictionTokens,
        JsonObject? responseHeaderMetadata = null
    )
    {
        var key = metadataKey ?? string.Empty;
        var root = new JsonObject { [key] = new JsonObject() };
        if (extracted != null)
        {
            foreach (var pair in extracted)
            {
                root[pair.Key] = pair.Value?.DeepClone();
            }
        }

        if (root[key] is JsonObject inner)
        {
            if (responseHeaderMetadata != null)
            {
                foreach (var pair in responseHeaderMetadata)
                {
                    inner[pair.Key] = pair.Value?.DeepClone();
                }
            }

            if (acceptedPredictionTokens is { } accepted)
            {
                inner["acceptedPredictionTokens"] = accepted;
            }

            if (rejectedPredictionTokens is { } rejected)
            {
                inner["rejectedPredictionTokens"] = rejected;
            }
        }

        return ToElement(root);
    }

    /// <summary>Builds provider metadata for accepted and rejected prediction tokens.</summary>
    public static JsonElement ProviderMetadata(
        string metadataKey,
        int? acceptedPredictionTokens,
        int? rejectedPredictionTokens
    )
    {
        return ProviderMetadata(
            metadataKey,
            null,
            acceptedPredictionTokens,
            rejectedPredictionTokens
        );
    }

    /// <summary>Builds tool-call metadata that carries a Google thought signature.</summary>
    public static JsonElement ThoughtSignatureMetadata(string metadataKey, string thoughtSignature)
    {
        var inner = new JsonObject { ["thoughtSignature"] = thoughtSignature };
        return ToElement(new JsonObject { [metadataKey ?? string.Empty] = inner });
    }

    /// <summary>Throws when a file part cannot be represented on this API.</summary>
    public static AiSdkException Unsupported(string functionality)
    {
        return new AiSdkException("'" + functionality + "' functionality not supported.");
    }

    private static JsonElement ToElement(JsonObject obj)
    {
        using var document = JsonDocument.Parse(obj.ToJsonString());
        return document.RootElement.Clone();
    }

    private static int? ReadInt(JsonElement element, string name)
    {
        if (
            !element.TryGetProperty(name, out var value)
            || value.ValueKind != JsonValueKind.Number
            || !value.TryGetInt32(out var number)
        )
        {
            return null;
        }

        return number;
    }

    private static int? ReadNestedInt(JsonElement element, string parent, string name)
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

/// <summary>Chat usage plus prediction-token counts stored as provider metadata.</summary>
public sealed class OpenAICompatibleUsage
{
    /// <summary>Usage when the provider omitted the object.</summary>
    public static OpenAICompatibleUsage Missing { get; } =
        new(new LanguageModelUsage(null, null, null), null, null);

    /// <summary>Creates converted usage.</summary>
    public OpenAICompatibleUsage(
        LanguageModelUsage usage,
        int? acceptedPredictionTokens,
        int? rejectedPredictionTokens
    )
    {
        Usage = usage;
        AcceptedPredictionTokens = acceptedPredictionTokens;
        RejectedPredictionTokens = rejectedPredictionTokens;
    }

    /// <summary>Token counts.</summary>
    public LanguageModelUsage Usage { get; }

    /// <summary>Accepted prediction tokens, when reported.</summary>
    public int? AcceptedPredictionTokens { get; }

    /// <summary>Rejected prediction tokens, when reported.</summary>
    public int? RejectedPredictionTokens { get; }
}

/// <summary>One text or reasoning fragment from a Chat Completions content field.</summary>
public sealed class OpenAICompatibleContentPart
{
    /// <summary>Creates a fragment.</summary>
    public OpenAICompatibleContentPart(bool reasoning, string text)
    {
        Reasoning = reasoning;
        Text = text ?? string.Empty;
    }

    /// <summary>True when the fragment is reasoning.</summary>
    public bool Reasoning { get; }

    /// <summary>Fragment text.</summary>
    public string Text { get; }
}
