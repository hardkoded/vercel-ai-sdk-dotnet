// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>The outcome of one <c>doStream</c> call of the <c>openai-responses-language-model.test.ts</c> ports.</summary>
internal sealed record StreamRun(OpenAICapture Capture, List<LanguageModelStreamPart> Parts);

/// <summary>Stream helpers shared by the <c>doStream</c> ports of <c>openai-responses-language-model.test.ts</c>.</summary>
internal static class OpenAIResponsesStreamSupport
{
    // The TEST_PROMPT-only call options of the upstream test file.
    internal static LanguageModelCallOptions Options(
        IReadOnlyList<LanguageModelTool>? tools = null,
        string? openai = null,
        IReadOnlyList<ModelMessage>? prompt = null,
        bool includeRawChunks = false
    )
    {
        var options = OpenAITestSupport.Hello();
        if (prompt != null)
        {
            options.Prompt = prompt;
        }

        options.Tools = tools;
        options.IncludeRawChunks = includeRawChunks;
        if (openai != null)
        {
            options.ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(openai);
        }

        return options;
    }

    // `prepareChunksFixtureResponse`: one data line per fixture line, then [DONE].
    internal static string FixtureSse(string fixture) =>
        string.Concat(
            OpenAIResponsesSupport
                .Fixture(fixture + ".chunks.txt")
                .Split('\n')
                .Where(line => line.Trim().Length > 0)
                .Select(line => "data: " + line + "\n\n")
        ) + "data: [DONE]\n\n";

    // The `stream-chunks` of an `it` that lists its chunks inline. They live in `Fixtures`, one payload per line.
    internal static string InlineSse(string slug) =>
        string.Concat(
            OpenAIResponsesSupport
                .Fixture("openai-responses-do-stream." + slug + ".chunks.txt")
                .Split('\n')
                .Where(line => line.Trim().Length > 0)
                .Select(line => "data: " + line + "\n\n")
        );

    internal static string Sse(IEnumerable<JsonNode> events) => OpenAIResponsesSupport.Sse(events);

    internal static OpenAIResponsesLanguageModel Model(OpenAICapture capture, string modelId) =>
        OpenAITestSupport.Provider(capture).ResponsesModel(modelId);

    internal static async Task<StreamRun> Run(
        string serverSentEvents,
        string modelId,
        LanguageModelCallOptions? options = null
    )
    {
        var capture = new OpenAICapture { ServerSentEvents = serverSentEvents };
        var result = await Model(capture, modelId)
            .DoStreamAsync(options ?? Options(), CancellationToken.None);
        return new StreamRun(capture, await OpenAITestSupport.Read(result));
    }

    internal static LanguageModelTool ProviderTool(string id, string name, string args = "{}") =>
        LanguageModelTool.ProviderDefined(id, name, OpenAITestSupport.Json(args));

    internal static Func<string, string> SequentialIds()
    {
        var ids = new Dictionary<string, string>();
        return id =>
        {
            if (!ids.TryGetValue(id, out var mapped))
            {
                mapped = "id-" + ids.Count;
                ids[id] = mapped;
            }

            return mapped;
        };
    }

    // The snapshot of a tool-call whose input the test parsed with `JSON.parse`.
    internal static void ParseToolCallInput(JsonObject node)
    {
        if (node["type"]?.GetValue<string>() == "tool-call")
        {
            node["input"] = JsonNode.Parse(node["input"]!.GetValue<string>());
        }
    }

    // `toMatchObject`: every property of the expected value is in the actual value.
    internal static void AssertMatchObject(string expected, JsonNode? actual) =>
        Assert.True(
            IsSubset(JsonNode.Parse(expected), actual),
            "Expected a match of " + expected + " but got " + actual?.ToJsonString()
        );

    private static bool IsSubset(JsonNode? expected, JsonNode? actual)
    {
        switch (expected)
        {
            case JsonObject expectedObject:
                return actual is JsonObject actualObject
                    && expectedObject.All(pair =>
                        actualObject.TryGetPropertyValue(pair.Key, out var value)
                        && IsSubset(pair.Value, value)
                    );
            case JsonArray expectedArray:
                return actual is JsonArray actualArray
                    && expectedArray.Count == actualArray.Count
                    && expectedArray
                        .Select((item, index) => IsSubset(item, actualArray[index]))
                        .All(ok => ok);
            default:
                return JsonNode.DeepEquals(expected, actual);
        }
    }

    // HOSTED_TOOL_SEARCH_TOOLS of the upstream test file.
    internal static IReadOnlyList<LanguageModelTool> HostedToolSearchTools() =>
        new[]
        {
            ProviderTool("openai.tool_search", "toolSearch"),
            DeferredFunction(
                "get_weather",
                "Get the current weather at a specific location",
                """{"type":"object","properties":{"location":{"type":"string"},"unit":{"type":"string","enum":["celsius","fahrenheit"]}},"required":["location","unit"],"additionalProperties":false}"""
            ),
            DeferredFunction(
                "search_files",
                "Search through files in the workspace",
                """{"type":"object","properties":{"query":{"type":"string"},"file_types":{"type":"array","items":{"type":"string"}}},"required":["query","file_types"],"additionalProperties":false}"""
            ),
            DeferredFunction(
                "send_email",
                "Send an email to a recipient",
                """{"type":"object","properties":{"to":{"type":"string"},"subject":{"type":"string"},"body":{"type":"string"}},"required":["to","subject","body"],"additionalProperties":false}"""
            ),
        };

    // CLIENT_TOOL_SEARCH_TOOLS of the upstream test file.
    internal static IReadOnlyList<LanguageModelTool> ClientToolSearchTools() =>
        new[]
        {
            ProviderTool(
                "openai.tool_search",
                "toolSearch",
                """{"execution":"client","description":"Search for available tools based on what the user needs.","parameters":{"type":"object","properties":{"goal":{"type":"string","description":"What the user is trying to accomplish"}},"required":["goal"],"additionalProperties":false}}"""
            ),
            DeferredFunction(
                "get_weather",
                "Get the current weather at a specific location",
                """{"type":"object","properties":{"location":{"type":"string"},"unit":{"type":"string","enum":["celsius","fahrenheit"]}},"required":["location","unit"],"additionalProperties":false}"""
            ),
            DeferredFunction(
                "search_files",
                "Search through files in the workspace",
                """{"type":"object","properties":{"query":{"type":"string"},"file_types":{"type":"array","items":{"type":"string"}}},"required":["query","file_types"],"additionalProperties":false}"""
            ),
        };

    internal static LanguageModelTool DeferredFunction(
        string name,
        string description,
        string schema
    ) =>
        new(name, description, OpenAITestSupport.Json(schema), true)
        {
            ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                OpenAITestSupport.Json("""{"openai":{"deferLoading":true}}""")
            ),
        };
}
