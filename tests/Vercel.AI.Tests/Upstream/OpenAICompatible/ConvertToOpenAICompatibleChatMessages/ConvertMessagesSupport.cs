// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Converter = Vercel.AI.OpenAICompatible.ConvertToOpenAICompatibleChatMessages;

namespace Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertToOpenAICompatibleChatMessages;

/// <summary>Helpers shared by the <c>convert-to-openai-compatible-chat-messages.test.ts</c> ports.</summary>
internal static class ConvertMessagesSupport
{
    internal const string Prefix =
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::";

    internal static readonly byte[] Bytes0123 = { 0, 1, 2, 3 };

    /// <summary>Parses a JSON object of provider options, keyed by provider.</summary>
    internal static IReadOnlyDictionary<string, JsonElement> Options(string json)
    {
        using var document = JsonDocument.Parse(json);
        var options = new Dictionary<string, JsonElement>();
        foreach (var property in document.RootElement.EnumerateObject())
        {
            options[property.Name] = property.Value.Clone();
        }

        return options;
    }

    /// <summary>Upstream's <c>convertToOpenAICompatibleChatMessages</c>, with its default options.</summary>
    internal static JsonArray Convert(
        IReadOnlyList<ModelMessage> prompt,
        string provider = "openaiCompatible",
        string providerOptionsKey = "google",
        bool supportsMultiPartToolContent = false
    ) => Converter.Convert(prompt, provider, providerOptionsKey, supportsMultiPartToolContent);

    internal static UserModelMessage User(params UserContentPart[] parts) => new(parts);

    internal static FileContentPart DataFile(
        string mediaType,
        byte[]? data = null,
        string? fileName = null,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    ) => new(mediaType, null, data ?? Bytes0123, fileName) { ProviderOptions = providerOptions };

    internal static FileContentPart UrlFile(
        string mediaType,
        string url,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    ) => new(mediaType, url, null, null) { ProviderOptions = providerOptions };

    internal static AssistantToolCallPart ToolCall(
        string id,
        string name,
        string input,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    ) => new(new GeneratedToolCall(id, name, input), providerOptions);

    internal static AssistantModelMessage Assistant(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        params AssistantContentPart[] parts
    ) => new(parts) { ProviderOptions = providerOptions };

    internal static AssistantModelMessage Assistant(params AssistantContentPart[] parts) =>
        new(parts);

    internal static ToolModelMessage JsonResult(
        string id,
        string name,
        string json,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    ) => new(id, name, json, false) { ProviderOptions = providerOptions };

    internal static void Equal(JsonNode? actual, string expected) =>
        JsonAssert.Equal(actual, expected);
}
