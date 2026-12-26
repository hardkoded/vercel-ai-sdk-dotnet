// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenResponses;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.OpenResponsesLanguageModelTests;

/// <summary>Fixtures and helpers shared by the <c>open-responses-language-model.test.ts</c> ports.</summary>
internal static class OpenResponsesLanguageModelSupport
{
    /// <summary>A model named <c>lmstudio</c>, like the upstream <c>createModel</c>.</summary>
    internal static OpenResponsesLanguageModel Model(
        RequestCaptureHandler capture,
        string modelId = "gemma-7b-it",
        Func<string>? generateId = null,
        Action<OpenResponsesOptions>? configure = null
    )
    {
        var options = new OpenResponsesOptions
        {
            ApiKey = "test-key",
            BaseUrl = "https://localhost:1234/v1",
            Name = "lmstudio",
            GenerateId = generateId,
        };
        configure?.Invoke(options);
        return (OpenResponsesLanguageModel)
            OpenResponsesProvider.Create(options, capture).LanguageModel(modelId);
    }

    /// <summary>Ids <c>id-0</c>, <c>id-1</c>, and so on, like the upstream <c>mockId</c>.</summary>
    internal static Func<string> MockId()
    {
        var next = 0;
        return () => "id-" + next++.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Replays a recorded JSON response, like the upstream <c>prepareJsonFixtureResponse</c>.</summary>
    internal static RequestCaptureHandler JsonFixture(string name)
    {
        return new RequestCaptureHandler
        {
            ResponseBody = File.ReadAllText(Fixture(name + ".json")),
        };
    }

    /// <summary>Replays a recorded <c>.chunks.txt</c> fixture, like the upstream <c>prepareChunksFixtureResponse</c>.</summary>
    internal static RequestCaptureHandler ChunksFixture(string name)
    {
        var lines = File.ReadAllLines(Fixture(name + ".chunks.txt"))
            .Where(line => line.Trim().Length > 0);
        return StreamResponse(lines.ToArray());
    }

    /// <summary>A server-sent-event response. Each argument is the JSON of one event.</summary>
    internal static RequestCaptureHandler StreamResponse(params string[] events)
    {
        return new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(events),
        };
    }

    internal static async Task<List<LanguageModelStreamPart>> Collect(
        OpenResponsesLanguageModel model,
        LanguageModelCallOptions options
    )
    {
        return await ChatTestSupport.Read(
            (await model.DoStreamAsync(options, CancellationToken.None))
        );
    }

    /// <summary>The expected stream parts of an upstream snapshot, stored as JSON next to the fixtures.</summary>
    internal static JsonNode ExpectedParts(string name)
    {
        return JsonNode.Parse(File.ReadAllText(Fixture(name + ".stream.json")))!;
    }

    /// <summary>Stream parts in the upstream shape. Unset fields are left out, like <c>undefined</c> in a snapshot.</summary>
    internal static JsonArray ToJson(IEnumerable<LanguageModelStreamPart> parts)
    {
        var array = new JsonArray();
        foreach (var part in parts)
        {
            array.Add(ToJson(part));
        }

        return array;
    }

    internal static JsonObject ToJson(LanguageModelStreamPart part)
    {
        var json = new JsonObject { ["type"] = part.Type };
        switch (part)
        {
            case StreamStartStreamPart start:
                var warnings = new JsonArray();
                foreach (var warning in start.Warnings)
                {
                    warnings.Add(
                        new JsonObject { ["type"] = warning.Type, ["message"] = warning.Message }
                    );
                }

                json["warnings"] = warnings;
                break;
            case ResponseMetadataStreamPart metadata:
                json["id"] = metadata.Id;
                json["modelId"] = metadata.ModelId;
                json["timestamp"] = metadata.Timestamp?.UtcDateTime.ToString(
                    "yyyy-MM-dd'T'HH:mm:ss.fff'Z'",
                    CultureInfo.InvariantCulture
                );
                break;
            case TextStartStreamPart text:
                Add(json, text.Id, null, text.ProviderMetadata);
                break;
            case TextDeltaStreamPart text:
                Add(json, text.Id, text.Delta, text.ProviderMetadata);
                break;
            case TextEndStreamPart text:
                Add(json, text.Id, null, text.ProviderMetadata);
                if (text.Citations is { } citations)
                {
                    json["citations"] = Citations(citations);
                }

                break;
            case ToolInputStartStreamPart input:
                Add(json, input.Id, null, input.ProviderMetadata);
                Set(json, "toolName", input.ToolName);
                break;
            case ToolInputDeltaStreamPart input:
                Add(json, input.Id, input.Delta, null);
                break;
            case ToolInputEndStreamPart input:
                Add(json, input.Id, null, null);
                break;
            case SourceStreamPart source:
                Source(json, source.Id, source.Url, source.Title);
                break;
            case ReasoningStartStreamPart reasoning:
                Add(json, reasoning.Id, null, reasoning.ProviderMetadata);
                break;
            case ReasoningDeltaStreamPart reasoning:
                Add(json, reasoning.Id, reasoning.Delta, null);
                break;
            case ReasoningEndStreamPart reasoning:
                Add(json, reasoning.Id, null, reasoning.ProviderMetadata);
                break;
            case ToolCallStreamPart call:
                json["toolCallId"] = call.ToolCallId;
                json["toolName"] = call.ToolName;
                json["input"] = call.ArgumentsJson;
                Add(json, null, null, call.ProviderMetadata);
                break;
            case ErrorStreamPart error:
                json["error"] = error.Message;
                break;
            case FinishStreamPart finish:
                var finishReason = new JsonObject { ["unified"] = Unified(finish.FinishReason) };
                Set(finishReason, "raw", finish.RawFinishReason);
                json["finishReason"] = finishReason;
                json["usage"] = Usage(finish.Usage);
                Add(json, null, null, finish.ProviderMetadata);
                break;
        }

        return json;
    }

    /// <summary>Generated content in the upstream shape.</summary>
    internal static JsonArray ToJson(IEnumerable<GeneratedContent> content)
    {
        var array = new JsonArray();
        foreach (var part in content)
        {
            var json = new JsonObject { ["type"] = part.Type };
            switch (part)
            {
                case GeneratedText text:
                    json["text"] = text.Text;
                    if (text.Citations is { } citations)
                    {
                        json["citations"] = Citations(citations);
                    }

                    Add(json, null, null, text.ProviderMetadata);
                    break;
                case GeneratedSource source:
                    Source(json, source.Id, source.Url, source.Title);
                    break;
                case GeneratedReasoning reasoning:
                    json["text"] = reasoning.Text;
                    Add(json, null, null, reasoning.ProviderMetadata);
                    break;
                case GeneratedToolCall call:
                    json["toolCallId"] = call.ToolCallId;
                    json["toolName"] = call.ToolName;
                    json["input"] = call.ArgumentsJson;
                    Add(json, null, null, call.ProviderMetadata);
                    break;
            }

            array.Add(json);
        }

        return array;
    }

    /// <summary>A completed response whose <c>output</c> is <paramref name="outputJson"/>.</summary>
    internal static RequestCaptureHandler OutputResponse(string outputJson)
    {
        return new RequestCaptureHandler
        {
            ResponseBody =
                """{"id":"resp_1","object":"response","created_at":0,"model":"test-model","status":"completed","output":"""
                + outputJson
                + ""","usage":{"input_tokens":0,"output_tokens":0,"total_tokens":0}}""",
        };
    }

    /// <summary>A prompt with one assistant message that replays <paramref name="content"/> in order, like passing the result content back.</summary>
    internal static LanguageModelCallOptions Replay(IEnumerable<GeneratedContent> content)
    {
        var parts = new List<AssistantContentPart>();
        foreach (var part in content)
        {
            switch (part)
            {
                case GeneratedReasoning reasoning:
                    parts.Add(
                        new AssistantReasoningPart(
                            reasoning.Text,
                            Options(reasoning.ProviderMetadata)
                        )
                    );
                    break;
                case GeneratedText text:
                    parts.Add(new AssistantTextPart(text.Text, Options(text.ProviderMetadata)));
                    break;
                case GeneratedSource:
                    break;
                case GeneratedToolCall call:
                    parts.Add(new AssistantToolCallPart(call));
                    break;
            }
        }

        return new LanguageModelCallOptions
        {
            Prompt = new ModelMessage[] { new AssistantModelMessage(parts) },
        };
    }

    /// <summary>A function tool with a JSON schema.</summary>
    internal static LanguageModelTool Tool(
        string name,
        string description,
        string schema,
        bool? strict = null
    )
    {
        return new LanguageModelTool(name, description, ChatTestSupport.Json(schema), strict);
    }

    internal static string Unified(FinishReason finishReason)
    {
        return finishReason switch
        {
            FinishReason.Stop => "stop",
            FinishReason.Length => "length",
            FinishReason.ContentFilter => "content-filter",
            FinishReason.ToolCalls => "tool-calls",
            FinishReason.Error => "error",
            _ => "other",
        };
    }

    /// <summary>Usage in the upstream shape.</summary>
    internal static JsonObject Usage(LanguageModelUsage usage)
    {
        var input = new JsonObject();
        Set(input, "total", usage.InputTokens);
        Set(input, "noCache", usage.NoCacheInputTokens);
        Set(input, "cacheRead", usage.CacheReadTokens);
        Set(input, "cacheWrite", usage.CacheWriteTokens);
        var output = new JsonObject();
        Set(output, "total", usage.OutputTokens);
        Set(output, "text", usage.TextTokens);
        Set(output, "reasoning", usage.ReasoningTokens);
        var json = new JsonObject { ["inputTokens"] = input, ["outputTokens"] = output };
        if (usage.Raw is { } raw)
        {
            json["raw"] = JsonNode.Parse(raw.GetRawText());
        }

        return json;
    }

    private static void Source(JsonObject json, string id, string url, string? title)
    {
        json["sourceType"] = "url";
        json["id"] = id;
        json["url"] = url;
        Set(json, "title", title);
    }

    private static JsonArray Citations(IReadOnlyList<Citation> citations)
    {
        var array = new JsonArray();
        foreach (var citation in citations)
        {
            var source = (GeneratedSource)citation.Source;
            var json = new JsonObject { ["type"] = "source" };
            Source(json, source.Id, source.Url, source.Title);
            var item = new JsonObject { ["source"] = json };
            Set(item, "startIndex", citation.StartIndex);
            Set(item, "endIndex", citation.EndIndex);
            array.Add(item);
        }

        return array;
    }

    private static void Add(
        JsonObject json,
        string? id,
        string? delta,
        JsonElement? providerMetadata
    )
    {
        Set(json, "id", id);
        Set(json, "delta", delta);
        if (providerMetadata is { } metadata)
        {
            json["providerMetadata"] = JsonNode.Parse(metadata.GetRawText());
        }
    }

    private static Dictionary<string, JsonElement>? Options(JsonElement? metadata)
    {
        if (metadata is not { ValueKind: JsonValueKind.Object } root)
        {
            return null;
        }

        var options = new Dictionary<string, JsonElement>();
        foreach (var provider in root.EnumerateObject())
        {
            options[provider.Name] = provider.Value.Clone();
        }

        return options;
    }

    private static void Set(JsonObject json, string name, JsonNode? value)
    {
        if (value != null)
        {
            json[name] = value;
        }
    }

    private static string Fixture(string name)
    {
        return Path.Combine(AppContext.BaseDirectory, "Fixtures", "open-responses-" + name);
    }
}
