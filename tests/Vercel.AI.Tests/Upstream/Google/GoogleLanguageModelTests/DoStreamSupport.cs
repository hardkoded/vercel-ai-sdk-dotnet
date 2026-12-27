// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Helpers for the <c>doStream</c> suites of <c>google-language-model.test.ts</c>. Port of <c>prepareStreamResponse</c> and the shared constants.</summary>
internal static class DoStreamSupport
{
    /// <summary>Port of <c>SAFETY_RATINGS</c>.</summary>
    public const string SafetyRatings =
        """[{"category":"HARM_CATEGORY_SEXUALLY_EXPLICIT","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_HATE_SPEECH","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_HARASSMENT","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_DANGEROUS_CONTENT","probability":"NEGLIGIBLE"}]""";

    /// <summary>Port of <c>COMPLETE_USAGE_METADATA</c>.</summary>
    public const string CompleteUsageMetadata =
        """{"promptTokenCount":12,"cachedContentTokenCount":4,"candidatesTokenCount":71,"toolUsePromptTokenCount":65,"thoughtsTokenCount":89,"totalTokenCount":237,"promptTokensDetails":[{"modality":"TEXT","tokenCount":12,"nestedSentinel":"prompt"}],"cacheTokensDetails":[{"modality":"TEXT","tokenCount":4,"nestedSentinel":"cache"}],"candidatesTokensDetails":[{"modality":"TEXT","tokenCount":71,"nestedSentinel":"candidate"}],"toolUsePromptTokensDetails":[{"modality":"TEXT","tokenCount":65,"nestedSentinel":"tool"}],"serviceTier":"standard","topLevelSentinel":"preserve-me"}""";

    /// <summary>Port of <c>FILE_SEARCH_GROUNDING_METADATA</c>.</summary>
    public const string FileSearchGroundingMetadata =
        """{"groundingChunks":[{"retrievedContext":{"title":"I, Claudius","text":"A historical novel about the Roman emperor Claudius.","fileSearchStore":"fileSearchStores/test-store","customMetadata":[{"key":"author","stringValue":"Robert Graves"},{"key":"year","numericValue":1934},{"key":"genres","stringListValue":{"values":["historical fiction","novel"]}},{"key":"page","numericValue":0},{"key":"description","stringValue":""},{"key":"tags","stringListValue":{"values":[]}}]}}]}""";

    public static string Sse(string json) => "data: " + json + "\n\n";

    /// <summary>A handler that streams the given JSON chunks as server-sent events.</summary>
    public static RecordingHandler Chunks(params string[] jsonChunks) =>
        new()
        {
            MediaType = "text/event-stream",
            ResponseText = string.Concat(jsonChunks.Select(Sse)),
        };

    /// <summary>Port of <c>prepareStreamResponse</c>.</summary>
    public static RecordingHandler PrepareStreamResponse(
        string[] content,
        Dictionary<string, string>? headers = null,
        string? groundingMetadata = null,
        string? urlContextMetadata = null
    )
    {
        var chunks = content.Select(
            (text, index) =>
            {
                var candidate = new JsonObject
                {
                    ["content"] = new JsonObject
                    {
                        ["parts"] = new JsonArray(new JsonObject { ["text"] = text }),
                        ["role"] = "model",
                    },
                    ["finishReason"] = "STOP",
                    ["index"] = 0,
                    ["safetyRatings"] = JsonNode.Parse(SafetyRatings),
                };
                if (groundingMetadata != null)
                {
                    candidate["groundingMetadata"] = JsonNode.Parse(groundingMetadata);
                }

                if (urlContextMetadata != null)
                {
                    candidate["urlContextMetadata"] = JsonNode.Parse(urlContextMetadata);
                }

                var chunk = new JsonObject { ["candidates"] = new JsonArray(candidate) };
                if (index == content.Length - 1)
                {
                    chunk["usageMetadata"] = new JsonObject
                    {
                        ["promptTokenCount"] = 294,
                        ["candidatesTokenCount"] = 233,
                        ["totalTokenCount"] = 527,
                    };
                }

                return chunk.ToJsonString();
            }
        );
        var handler = Chunks(chunks.ToArray());
        if (headers != null)
        {
            foreach (var header in headers)
            {
                handler.ResponseHeaders[header.Key] = header.Value;
            }
        }

        return handler;
    }

    /// <summary>Streams <paramref name="handler"/> through a model and collects every part.</summary>
    public static async Task<List<LanguageModelStreamPart>> StreamAsync(
        RecordingHandler handler,
        string modelId = "gemini-pro",
        LanguageModelCallOptions? options = null,
        Func<string>? generateId = null
    )
    {
        var provider = GoogleTestSupport.Client(
            handler,
            new GoogleOptions
            {
                ApiKey = "test-api-key",
                GenerateId = generateId ?? (() => "test-id"),
            }
        );
        var result = await provider
            .LanguageModel(modelId)
            .DoStreamAsync(options ?? GoogleTestSupport.Hello(), CancellationToken.None);
        return await GoogleTestSupport.Collect(result.Stream);
    }

    /// <summary>The <c>finish</c> part, like <c>events.find(event =&gt; event.type === 'finish')</c>.</summary>
    public static FinishStreamPart Finish(IEnumerable<LanguageModelStreamPart> parts) =>
        parts.OfType<FinishStreamPart>().First();

    /// <summary>The provider metadata entry of the finish part, under <paramref name="key"/>.</summary>
    public static JsonElement FinishMetadata(
        IEnumerable<LanguageModelStreamPart> parts,
        string property,
        string key = "google"
    ) => Finish(parts).ProviderMetadata!.Value.GetProperty(key).GetProperty(property);
}
