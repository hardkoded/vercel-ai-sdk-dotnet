// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;
using MetaProviderType = Vercel.AI.Meta.MetaProvider;

namespace Vercel.AI.Tests.MetaResponsesLanguageModel;

/// <summary>Fixtures and helpers shared by the <c>meta-responses-language-model.test.ts</c> ports.</summary>
internal static class Support
{
    public const string Commit = "d3ac4a7ada6e3f30ba7f3305a05507e2b12914c1";

    public const string Prefix =
        "packages/meta/src/meta-responses-language-model.test.ts::MetaResponsesLanguageModel";

    public const string ResponsesUrl = "https://api.meta.ai/v1/responses";

    // The TEST_PROMPT of the upstream test file.
    public static IReadOnlyList<ModelMessage> TestPrompt => [new UserModelMessage("Hello")];

    public static string Fixture(string name) => OpenAIResponsesSupport.Fixture("Meta/" + name);

    // The `createTestServer` and `createMeta` of the upstream test file.
    public static MetaProviderType Provider(OpenAICapture capture) =>
        MetaProviderType.Create(new OpenAICompatibleOptions { ApiKey = "test-api-key" }, capture);

    public static ILanguageModel Model(OpenAICapture capture, string modelId = "muse-spark-1.3") =>
        Provider(capture).LanguageModel(modelId);

    // The `prepareJsonFixtureResponse` of the upstream test file.
    public static OpenAICapture JsonFixture(string name) =>
        new() { ResponseJson = Fixture(name + ".json") };

    // The `prepareChunksFixtureResponse` of the upstream test file.
    public static OpenAICapture ChunksFixture(string name) =>
        new()
        {
            ServerSentEvents =
                string.Concat(
                    Fixture(name + ".chunks.txt")
                        .Split('\n')
                        .Where(line => line.Trim().Length > 0)
                        .Select(line => "data: " + line + "\n\n")
                ) + "data: [DONE]\n\n",
        };

    public static LanguageModelCallOptions Call(
        Action<LanguageModelCallOptions>? configure = null,
        IReadOnlyList<ModelMessage>? prompt = null
    )
    {
        var options = new LanguageModelCallOptions { Prompt = prompt ?? TestPrompt };
        configure?.Invoke(options);
        return options;
    }

    // The `generateRequestBody` of the upstream test file.
    public static async Task<(
        JsonObject Body,
        LanguageModelGenerateResult Result,
        OpenAICapture Capture
    )> GenerateRequestBody(Action<LanguageModelCallOptions>? configure = null)
    {
        var capture = JsonFixture("meta-text.1");
        var result = await Model(capture)
            .DoGenerateAsync(Call(configure), CancellationToken.None)
            .ConfigureAwait(false);
        return (BodyOf(capture), result, capture);
    }

    public static JsonObject BodyOf(OpenAICapture capture) =>
        JsonNode.Parse(capture.Body)!.AsObject();

    public static async Task<List<LanguageModelStreamPart>> StreamParts(
        OpenAICapture capture,
        LanguageModelCallOptions options,
        string modelId = "muse-spark-1.3"
    )
    {
        var stream = await Model(capture, modelId)
            .DoStreamAsync(options, CancellationToken.None)
            .ConfigureAwait(false);
        return await OpenAITestSupport.Read(stream.Stream).ConfigureAwait(false);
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

    public static AssistantModelMessage Assistant(params AssistantContentPart[] parts) =>
        new(parts);

    public static LanguageModelTool FunctionTool(string name, string schema) =>
        new(name, null, Json(schema));

    public static LanguageModelTool WebSearchTool(string args) =>
        LanguageModelTool.ProviderDefined("openai.web_search", "web_search", Json(args));

    public static void AssertJson(string expected, JsonNode? actual) =>
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expected), actual),
            "Expected " + expected + " but was " + (actual?.ToJsonString() ?? "null")
        );

    public static void AssertJson(string expected, JsonElement? actual) =>
        AssertJson(expected, actual is null ? null : JsonNode.Parse(actual.Value.GetRawText()));

    // The `input.slice(from, to)` of the upstream test file.
    public static JsonArray Slice(JsonNode? input, int from, int? to = null)
    {
        var array = input!.AsArray();
        var end = to ?? array.Count;
        return new JsonArray(
            array.Skip(from).Take(end - from).Select(item => item?.DeepClone()).ToArray()
        );
    }

    // The text of the Responses model carries its metadata on a subclass.
    public static JsonElement? MetadataOf(GeneratedText text) =>
        (text as OpenAIText)?.ProviderMetadata ?? text.ProviderMetadata;

    public static void AssertNoWarnings(LanguageModelGenerateResult result) =>
        Assert.Empty(result.Warnings);

    public static void AssertWarning(
        CallWarning warning,
        string type,
        string feature,
        string? details = null
    )
    {
        Assert.Equal(type, warning.Type);
        Assert.Equal(feature, warning.Feature);
        Assert.Equal(details ?? feature, warning.Message);
    }
}
