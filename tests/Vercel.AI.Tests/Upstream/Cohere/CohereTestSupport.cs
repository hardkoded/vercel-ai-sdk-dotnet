// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Cohere;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;

namespace Vercel.AI.Tests.Upstream.Cohere;

/// <summary>Helpers shared by the ported Cohere chat tests: the upstream <c>TEST_PROMPT</c>, a model, and mocked responses.</summary>
internal static class CohereTestSupport
{
    public static LanguageModelCallOptions TestPrompt()
    {
        return new LanguageModelCallOptions
        {
            Prompt = new ModelMessage[]
            {
                new SystemModelMessage("you are a friendly bot!"),
                new UserModelMessage("Hello"),
            },
        };
    }

    public static ILanguageModel Model(
        ParityHandler handler,
        string modelId = "command-r-plus-08-2024",
        Func<string>? generateId = null
    )
    {
        var options = new CohereOptions { ApiKey = "test-api-key", GenerateId = generateId };
        return CohereProvider.Create(options, handler).LanguageModel(modelId);
    }

    public static ParityHandler JsonBody(string json)
    {
        return new ParityHandler(_ => ParityHandler.Json(json));
    }

    public static string Fixture(string name)
    {
        return File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", name));
    }

    // Each line becomes one SSE event named after its type, like the Cohere API sends them.
    public static ParityHandler ChunkLines(params string[] lines)
    {
        var sse = new StringBuilder();
        foreach (var line in lines)
        {
            sse.Append("event: ")
                .Append(JsonNode.Parse(line)!["type"]!.GetValue<string>())
                .Append("\ndata: ")
                .Append(line)
                .Append("\n\n");
        }

        var bytes = Encoding.UTF8.GetBytes(sse.ToString());
        return new ParityHandler(_ => ParityHandler.Bytes(bytes, "text/event-stream"));
    }

    public static async Task<List<LanguageModelStreamPart>> Stream(
        ILanguageModel model,
        LanguageModelCallOptions options
    )
    {
        return await ChatTestSupport.Read(
            await model.DoStreamAsync(options, CancellationToken.None)
        );
    }

    public static Func<string> Ids(params string[] ids)
    {
        var next = 0;
        return () => ids[Math.Min(next++, ids.Length - 1)];
    }

    public static JsonElement Json(string json)
    {
        return JsonSerializer.Deserialize<JsonElement>(json);
    }

    public static void AssertSource(
        LanguageModelStreamPart part,
        string id,
        string title,
        string metadataJson
    )
    {
        var source = Assert.IsType<DocumentSourceStreamPart>(part);
        Assert.Equal(id, source.Id);
        Assert.Equal("text/plain", source.MediaType);
        Assert.Equal(title, source.Title);
        JsonAssert.Equal(source.ProviderMetadata!.Value, metadataJson);
    }

    public static void AssertSource(
        GeneratedContent part,
        string id,
        string title,
        string metadataJson
    )
    {
        var source = Assert.IsType<GeneratedDocumentSource>(part);
        Assert.Equal(id, source.Id);
        Assert.Equal("text/plain", source.MediaType);
        Assert.Equal(title, source.Title);
        JsonAssert.Equal(source.ProviderMetadata!.Value, metadataJson);
    }

    public static ParityHandler JsonFixture(
        string name,
        params (string Name, string Value)[] headers
    )
    {
        return new ParityHandler(_ => ParityHandler.Json(Fixture(name + ".json"), headers));
    }

    public static ParityHandler ChunksFixture(
        string name,
        params (string Name, string Value)[] headers
    )
    {
        var sse = new StringBuilder();
        foreach (
            var line in File.ReadAllLines(
                    Path.Combine(AppContext.BaseDirectory, "Fixtures", name + ".chunks.txt")
                )
                .Where(line => line.Trim().Length > 0)
        )
        {
            sse.Append("event: ")
                .Append(JsonNode.Parse(line)!["type"]!.GetValue<string>())
                .Append("\ndata: ")
                .Append(line)
                .Append("\n\n");
        }

        var bytes = Encoding.UTF8.GetBytes(sse.ToString());
        return new ParityHandler(_ => ParityHandler.Bytes(bytes, "text/event-stream", headers));
    }

    public static ParityHandler Sse(string raw)
    {
        var bytes = Encoding.UTF8.GetBytes(raw);
        return new ParityHandler(_ => ParityHandler.Bytes(bytes, "text/event-stream"));
    }

    public static LanguageModelTool FunctionTool(
        string name,
        string schema,
        string? description = null
    )
    {
        return new LanguageModelTool(name, description, Json(schema));
    }

    public static LanguageModelCallOptions UserPrompt(string text)
    {
        return new LanguageModelCallOptions
        {
            Prompt = new ModelMessage[] { new UserModelMessage(text) },
        };
    }

    public static ILanguageModel ModelWithHeaders(ParityHandler handler)
    {
        var options = new CohereOptions { ApiKey = "test-api-key" };
        options.Headers["Custom-Provider-Header"] = "provider-header-value";
        return CohereProvider.Create(options, handler).LanguageModel("command-r-plus-08-2024");
    }

    public static void AssertTestHeaders(ParityCall call)
    {
        Assert.Equal("Bearer test-api-key", call.Header("authorization"));
        Assert.StartsWith("application/json", call.Header("content-type"));
        Assert.Equal("provider-header-value", call.Header("custom-provider-header"));
        Assert.Equal("request-header-value", call.Header("custom-request-header"));
        Assert.Contains("ai-sdk-cohere/", call.Header("user-agent"));
    }

    public static IReadOnlyDictionary<string, string?> RequestHeaders()
    {
        return new Dictionary<string, string?>
        {
            ["Custom-Request-Header"] = "request-header-value",
        };
    }

    /// <summary>Asserts a result against an upstream <c>toMatchSnapshot()</c> entry, which the port keeps as JSON in <c>Fixtures</c>. An undefined upstream field is an absent one.</summary>
    public static void AssertGenerateSnapshot(
        LanguageModelGenerateResult result,
        string name,
        bool contentOnly = false
    )
    {
        var content = new JsonArray();
        foreach (var part in result.Content)
        {
            content.Add(SnapshotOf(part));
        }

        JsonNode actual = content;
        if (!contentOnly)
        {
            var headers = new JsonObject();
            foreach (var header in result.ResponseHeaders)
            {
                headers[header.Key.ToLowerInvariant()] = header.Value;
            }

            // The upstream value is the byte length of its compact fixture. The port's fixture file is pretty-printed, so
            // content-length is checked against the bytes the mock sent instead of the snapshot value.
            // RawResponse is the parsed body, as upstream's is, so it has lost the fixture's trailing newline.
            var sent = int.Parse(headers["content-length"]!.GetValue<string>());
            var parsedBytes = Encoding.UTF8.GetByteCount(result.RawResponse!);
            Assert.InRange(sent, parsedBytes, parsedBytes + 2);
            headers.Remove("content-length");

            actual = new JsonObject
            {
                ["content"] = content,
                ["finishReason"] = FinishReasonSnapshot(
                    result.FinishReason,
                    result.RawFinishReason
                ),
                ["providerMetadata"] = Meta(result.ProviderMetadata),
                ["request"] = new JsonObject
                {
                    ["body"] = JsonNode.Parse(result.Request!.Body!.Value.GetRawText()),
                },
                ["response"] = new JsonObject
                {
                    ["body"] = JsonNode.Parse(result.RawResponse!),
                    ["headers"] = headers,
                    ["id"] = result.ResponseId,
                },
                ["usage"] = UsageSnapshot(result.Usage),
                ["warnings"] = new JsonArray(
                    result
                        .Warnings.Select(warning => (JsonNode?)JsonValue.Create(warning.Message))
                        .ToArray()
                ),
            };
        }

        AssertSnapshot(actual, "cohere-snapshot-" + name + ".json");
    }

    public static void AssertStreamSnapshot(
        IReadOnlyList<LanguageModelStreamPart> parts,
        string name
    )
    {
        var actual = new JsonArray();
        foreach (var part in parts)
        {
            actual.Add(SnapshotOf(part));
        }

        AssertSnapshot(actual, "cohere-snapshot-" + name + ".json");
    }

    private static void AssertSnapshot(JsonNode actual, string fixture)
    {
        var expected = JsonNode.Parse(Fixture(fixture))!;
        if (expected is JsonObject)
        {
            expected["response"]?["headers"]?.AsObject().Remove("content-length");
        }

        var normalized = JsonNode.Parse(Strip(actual)!.ToJsonString())!;
        if (expected is JsonArray expectedItems && normalized is JsonArray actualItems)
        {
            for (var index = 0; index < Math.Min(expectedItems.Count, actualItems.Count); index++)
            {
                Assert.True(
                    JsonNode.DeepEquals(expectedItems[index], actualItems[index]),
                    "Item "
                        + index
                        + ": expected "
                        + expectedItems[index]?.ToJsonString()
                        + " but got "
                        + actualItems[index]?.ToJsonString()
                );
            }

            Assert.Equal(expectedItems.Count, actualItems.Count);
            return;
        }

        foreach (var key in expected.AsObject().Select(pair => pair.Key))
        {
            Assert.True(
                JsonNode.DeepEquals(expected[key], normalized[key]),
                key
                    + ": expected "
                    + expected[key]?.ToJsonString()
                    + " but got "
                    + normalized[key]?.ToJsonString()
            );
        }

        Assert.Equal(expected.AsObject().Count, normalized.AsObject().Count);
    }

    // Upstream snapshots print an undefined field, which the port leaves out, so null fields are dropped.
    private static JsonNode? Strip(JsonNode? node)
    {
        switch (node)
        {
            case JsonObject obj:
                var result = new JsonObject();
                foreach (var pair in obj.ToList())
                {
                    var value = Strip(pair.Value);
                    if (value != null)
                    {
                        result[pair.Key] = value;
                    }
                }

                return result;
            case JsonArray array:
                return new JsonArray(array.Select(item => Strip(item)).ToArray());
            default:
                return node?.DeepClone();
        }
    }

    private static JsonObject FinishReasonSnapshot(FinishReason reason, string? raw)
    {
        return new JsonObject
        {
            ["raw"] = raw,
            ["unified"] =
                reason == FinishReason.ToolCalls
                    ? "tool-calls"
                    : reason.ToString().ToLowerInvariant(),
        };
    }

    private static JsonObject UsageSnapshot(LanguageModelUsage usage)
    {
        return new JsonObject
        {
            ["inputTokens"] = new JsonObject
            {
                ["cacheRead"] = usage.CacheReadTokens,
                ["cacheWrite"] = usage.CacheWriteTokens,
                ["noCache"] = usage.NoCacheInputTokens,
                ["total"] = usage.InputTokens,
            },
            ["outputTokens"] = new JsonObject
            {
                ["reasoning"] = usage.ReasoningTokens,
                ["text"] = usage.TextTokens,
                ["total"] = usage.OutputTokens,
            },
            ["raw"] = usage.Raw == null ? null : JsonNode.Parse(usage.Raw.Value.GetRawText()),
        };
    }

    private static JsonNode? Meta(JsonElement? metadata)
    {
        return metadata == null ? null : JsonNode.Parse(metadata.Value.GetRawText());
    }

    public static JsonNode SnapshotOf(GeneratedContent part)
    {
        switch (part)
        {
            case GeneratedText text:
                return new JsonObject
                {
                    ["text"] = text.Text,
                    ["type"] = "text",
                    ["providerMetadata"] = Meta(text.ProviderMetadata),
                };
            case GeneratedReasoning reasoning:
                return new JsonObject
                {
                    ["text"] = reasoning.Text,
                    ["type"] = "reasoning",
                    ["providerMetadata"] = Meta(reasoning.ProviderMetadata),
                };
            case GeneratedToolCall call:
                return new JsonObject
                {
                    ["input"] = call.ArgumentsJson,
                    ["toolCallId"] = call.ToolCallId,
                    ["toolName"] = call.ToolName,
                    ["type"] = "tool-call",
                };
            case GeneratedDocumentSource source:
                return new JsonObject
                {
                    ["id"] = source.Id,
                    ["mediaType"] = source.MediaType,
                    ["providerMetadata"] = Meta(source.ProviderMetadata),
                    ["sourceType"] = "document",
                    ["title"] = source.Title,
                    ["type"] = "source",
                };
            default:
                throw new InvalidOperationException("Unexpected content " + part.GetType().Name);
        }
    }

    public static JsonNode SnapshotOf(LanguageModelStreamPart part)
    {
        var node = new JsonObject { ["type"] = part.Type };
        switch (part)
        {
            case StreamStartStreamPart start:
                node["warnings"] = new JsonArray(
                    start
                        .Warnings.Select(warning => (JsonNode?)JsonValue.Create(warning.Message))
                        .ToArray()
                );
                break;
            case ResponseMetadataStreamPart metadata:
                node["id"] = metadata.Id;
                node["modelId"] = metadata.ModelId;
                node["timestamp"] = metadata.Timestamp?.UtcDateTime.ToString(
                    "yyyy-MM-dd'T'HH:mm:ss.fff'Z'",
                    System.Globalization.CultureInfo.InvariantCulture
                );
                break;
            case TextStartStreamPart textStart:
                node["id"] = textStart.Id;
                break;
            case TextDeltaStreamPart textDelta:
                node["id"] = textDelta.Id;
                node["delta"] = textDelta.Delta;
                break;
            case TextEndStreamPart textEnd:
                node["id"] = textEnd.Id;
                break;
            case ReasoningStartStreamPart reasoningStart:
                node["id"] = reasoningStart.Id;
                break;
            case ReasoningDeltaStreamPart reasoningDelta:
                node["id"] = reasoningDelta.Id;
                node["delta"] = reasoningDelta.Delta;
                break;
            case ReasoningEndStreamPart reasoningEnd:
                node["id"] = reasoningEnd.Id;
                break;
            case ToolInputStartStreamPart inputStart:
                node["id"] = inputStart.Id;
                node["toolName"] = inputStart.ToolName;
                break;
            case ToolInputDeltaStreamPart inputDelta:
                node["id"] = inputDelta.Id;
                node["delta"] = inputDelta.Delta;
                break;
            case ToolInputEndStreamPart inputEnd:
                node["id"] = inputEnd.Id;
                break;
            case ToolCallStreamPart call:
                node["input"] = call.ArgumentsJson;
                node["toolCallId"] = call.ToolCallId;
                node["toolName"] = call.ToolName;
                break;
            case RawStreamPart raw:
                node["rawValue"] = JsonNode.Parse(raw.RawJson);
                break;
            case ErrorStreamPart:
                break;
            case FinishStreamPart finish:
                node["finishReason"] = FinishReasonSnapshot(
                    finish.FinishReason,
                    finish.RawFinishReason
                );
                node["providerMetadata"] = Meta(finish.ProviderMetadata);
                node["usage"] = UsageSnapshot(finish.Usage);
                break;
            default:
                throw new InvalidOperationException("Unexpected stream part " + part.Type);
        }

        return node;
    }

    /// <summary>One part of a multipart request body, in the order it was sent.</summary>
    public sealed record MultipartPart(
        string Name,
        string? FileName,
        string? ContentType,
        byte[] Body
    )
    {
        public string Text => Encoding.UTF8.GetString(Body);
    }

    // Splits a multipart/form-data body on its boundary. The upstream test server's requestBodyMultipart.
    public static List<MultipartPart> Multipart(ParityCall call)
    {
        var contentType = call.Header("Content-Type")!;
        var boundary = "--" + contentType.Split("boundary=")[1].Trim('"', ' ');
        var text = Encoding.Latin1.GetString(call.Body);
        var parts = new List<MultipartPart>();
        foreach (var chunk in text.Split(new[] { boundary }, StringSplitOptions.None).Skip(1))
        {
            if (chunk.StartsWith("--", StringComparison.Ordinal))
            {
                break;
            }

            var headerEnd = chunk.IndexOf("\r\n\r\n", StringComparison.Ordinal);
            var headers = chunk[..headerEnd].Trim('\r', '\n');
            var body = chunk[(headerEnd + 4)..^2];
            string? Header(string name) =>
                headers
                    .Split("\r\n")
                    .FirstOrDefault(line =>
                        line.StartsWith(name + ":", StringComparison.OrdinalIgnoreCase)
                    );
            var disposition = Header("Content-Disposition")!;
            // HttpClient writes a parameter value with quotes only when it needs them.
            string? Attribute(string name)
            {
                var match = System.Text.RegularExpressions.Regex.Match(
                    disposition,
                    "(?:;|\\s)" + name + "=(?:\"([^\"]*)\"|([^;\\s]*))",
                    System.Text.RegularExpressions.RegexOptions.None,
                    TimeSpan.FromSeconds(1)
                );
                return match.Success
                    ? (match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value)
                    : null;
            }

            parts.Add(
                new MultipartPart(
                    Attribute("name")!,
                    Attribute("filename"),
                    Header("Content-Type")?.Split(':', 2)[1].Trim(),
                    Encoding.Latin1.GetBytes(body)
                )
            );
        }

        return parts;
    }

    // The fields of a multipart request without the file part, keyed by name.
    public static Dictionary<string, string> Fields(ParityCall call) =>
        Multipart(call)
            .Where(part => part.Name != "file")
            .ToDictionary(part => part.Name, part => part.Text);
}
