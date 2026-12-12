// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Meta;
using Vercel.AI.Provider;
using Subject = Vercel.AI.Meta.PrepareMetaResponsesCallOptions;

namespace Vercel.AI.Tests.PrepareMetaResponsesCallOptions;

internal static class Support
{
    public const string Commit = "d3ac4a7ada6e3f30ba7f3305a05507e2b12914c1";

    public const string Prefix =
        "packages/meta/src/prepare-meta-responses-call-options.test.ts::prepareMetaResponsesCallOptions";

    public static readonly UserModelMessage UserMessage = new("Fix the bug");

    public static GeneratedToolCall ToolCall(string id = "call_1") =>
        new(id, "read", "{\"path\":\"a.ts\"}");

    public static PreparedMetaResponsesCallOptions Prepare(
        LanguageModelCallOptions? options = null,
        string modelId = "muse-spark-1.3"
    )
    {
        options ??= new LanguageModelCallOptions();
        if (options.Prompt.Count == 0)
        {
            options.Prompt = [UserMessage];
        }

        return Subject.Prepare(modelId, options);
    }

    public static JsonElement Json(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    public static IReadOnlyDictionary<string, JsonElement> Options(string json)
    {
        var result = new Dictionary<string, JsonElement>();
        foreach (var property in Json(json).EnumerateObject())
        {
            result[property.Name] = property.Value.Clone();
        }

        return result;
    }

    public static void AssertJson(string expected, IReadOnlyDictionary<string, JsonElement>? actual)
    {
        var actualNode = new JsonObject();
        foreach (var pair in actual ?? new Dictionary<string, JsonElement>())
        {
            actualNode[pair.Key] = JsonNode.Parse(pair.Value.GetRawText());
        }

        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expected), actualNode),
            "Expected " + expected + " but was " + actualNode.ToJsonString()
        );
    }

    public static AssistantModelMessage Assistant(params AssistantContentPart[] parts) =>
        new(parts);

    public static IReadOnlyList<AssistantContentPart> PartsOf(ModelMessage message) =>
        ((AssistantModelMessage)message).Parts;

    public static string? Phase(AssistantContentPart part) =>
        part.ProviderOptions != null
        && part.ProviderOptions.TryGetValue("meta", out var meta)
        && meta.ValueKind == JsonValueKind.Object
        && meta.TryGetProperty("phase", out var phase)
            ? phase.GetString()
            : null;
}
