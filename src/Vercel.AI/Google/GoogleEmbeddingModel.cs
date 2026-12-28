// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>Gemini embedding model. One value uses <c>:embedContent</c>; several values use <c>:batchEmbedContents</c>.</summary>
public sealed class GoogleEmbeddingModel : IEmbeddingModel
{
    /// <summary>Maximum values in one Generative Language batch.</summary>
    public const int MaxEmbeddingsPerCall = 100;

    private readonly GoogleProvider _provider;

    /// <summary>Creates an embedding model.</summary>
    public GoogleEmbeddingModel(GoogleProvider provider, string modelId)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
    }

    /// <inheritdoc />
    public string SpecificationVersion
    {
        get { return "V4"; }
    }

    /// <inheritdoc />
    public string Provider
    {
        get { return _provider.ModelProvider; }
    }

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>
    /// Slices per-value multimodal <c>google.content</c> for one automatic batch of <c>embedMany</c>.
    /// Maps to <c>EXPERIMENTAL_EMBEDDING_MODEL_PROVIDER_OPTIONS_TRANSFORMER</c>.
    /// </summary>
    public Task<JsonElement?> TransformProviderOptionsAsync(
        JsonElement? providerOptions,
        IReadOnlyList<string> values,
        int startIndex,
        int endIndex,
        CancellationToken cancellationToken
    )
    {
        return Task.FromResult(
            Operations.GoogleMultimodalEmbedding.SliceContent(
                providerOptions,
                values,
                startIndex,
                endIndex
            )
        );
    }

    /// <inheritdoc />
    public async Task<EmbeddingResult> DoEmbedAsync(
        IReadOnlyList<string> values,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        CancellationToken cancellationToken,
        int? dimensions = null,
        IReadOnlyDictionary<string, string?>? headers = null
    )
    {
        var inputs = values ?? Array.Empty<string>();
        if (inputs.Count > MaxEmbeddingsPerCall)
        {
            throw new TooManyEmbeddingValuesForCallException(
                Provider,
                ModelId,
                MaxEmbeddingsPerCall,
                inputs
            );
        }

        var callOptions = CallEmbeddingOptions(providerOptions)
            ?? DefaultEmbeddingOptions(_provider.Options);
        var multimodalContent = ReadMultimodalContent(callOptions);
        ValidateMultimodalContentLength(multimodalContent, inputs.Count);

        if (inputs.Count <= 1)
        {
            var value = inputs.Count == 0 ? string.Empty : inputs[0];
            var body = new JsonObject
            {
                ["model"] = "models/" + ModelId,
                ["content"] = new JsonObject
                {
                    ["parts"] = ContentParts(value, multimodalContent, 0),
                },
            };
            ApplyEmbeddingOptions(body, callOptions, dimensions);
            var single = await PostTextAsync(":embedContent", body, headers, cancellationToken)
                .ConfigureAwait(false);
            var response = ResponseHandlers.ParseJsonResponse(single, ValidateSingleResponse);
            return new EmbeddingResult(
                new[] { ReadVector(response.GetProperty("embedding").GetProperty("values")) },
                null,
                null,
                new EmbeddingResponseInfo(single.Headers, single.Body)
            );
        }

        var requests = new JsonArray();
        for (var index = 0; index < inputs.Count; index++)
        {
            var request = new JsonObject
            {
                ["model"] = "models/" + ModelId,
                ["content"] = new JsonObject
                {
                    ["role"] = "user",
                    ["parts"] = ContentParts(inputs[index], multimodalContent, index),
                },
            };
            ApplyEmbeddingOptions(request, callOptions, dimensions);
            requests.Add(request);
        }

        var batchResponse = await PostTextAsync(
                ":batchEmbedContents",
                new JsonObject { ["requests"] = requests },
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        var batch = ResponseHandlers.ParseJsonResponse(batchResponse, ValidateBatchResponse);
        var vectors = new List<float[]>();
        foreach (var embedding in batch.GetProperty("embeddings").EnumerateArray())
        {
            vectors.Add(ReadVector(embedding.GetProperty("values")));
        }

        return new EmbeddingResult(
            vectors,
            null,
            null,
            new EmbeddingResponseInfo(batchResponse.Headers, batchResponse.Body)
        );
    }

    // Maps to googleGenerativeAISingleEmbeddingResponseSchema.
    private static JsonElement ValidateSingleResponse(JsonElement value)
    {
        ZodFields.Object(value, "response");
        ValidateEmbedding(value.TryGetProperty("embedding", out var found) ? found : default);
        return value;
    }

    // Maps to googleGenerativeAITextEmbeddingResponseSchema.
    private static JsonElement ValidateBatchResponse(JsonElement value)
    {
        ZodFields.Object(value, "response");
        if (
            !value.TryGetProperty("embeddings", out var embeddings)
            || embeddings.ValueKind != JsonValueKind.Array
        )
        {
            throw ZodFields.Expected("embeddings", "array");
        }

        foreach (var embedding in embeddings.EnumerateArray())
        {
            ValidateEmbedding(embedding);
        }

        return value;
    }

    private static void ValidateEmbedding(JsonElement embedding)
    {
        ZodFields.Object(embedding, "embedding");
        if (
            !embedding.TryGetProperty("values", out var values)
            || values.ValueKind != JsonValueKind.Array
            || values.EnumerateArray().Any(item => item.ValueKind != JsonValueKind.Number)
        )
        {
            throw ZodFields.Expected("values", "array");
        }
    }

    private async Task<ProviderTextResponse> PostTextAsync(
        string method,
        JsonObject body,
        IReadOnlyDictionary<string, string?>? callHeaders,
        CancellationToken cancellationToken
    )
    {
        var headers = await _provider.HeadersAsync(cancellationToken).ConfigureAwait(false);
        if (callHeaders != null)
        {
            foreach (var pair in callHeaders)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        return await _provider
            .Http.SendJsonStringAsync(
                HttpMethod.Post,
                ApiKeys.Combine(_provider.Options.BaseUrl, GoogleModelPath.Get(ModelId) + method),
                GoogleJson.Write(body),
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    private static JsonElement? CallEmbeddingOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        return
            providerOptions != null
            && providerOptions.TryGetValue("google", out var bag)
            && bag.ValueKind == JsonValueKind.Object
            ? bag
            : null;
    }

    private static List<JsonNode?>? ReadMultimodalContent(JsonElement? options)
    {
        if (
            options is not { ValueKind: JsonValueKind.Object } bag
            || !bag.TryGetProperty("content", out var content)
            || content.ValueKind != JsonValueKind.Array
        )
        {
            return null;
        }

        var entries = new List<JsonNode?>();
        foreach (var entry in content.EnumerateArray())
        {
            entries.Add(entry.ValueKind == JsonValueKind.Null ? null : entry.ToNode());
        }

        return entries;
    }

    private static void ValidateMultimodalContentLength(List<JsonNode?>? content, int valueCount)
    {
        if (content != null && content.Count != valueCount)
        {
            throw new AiSdkException(
                "The number of multimodal content entries ("
                    + content.Count.ToString(CultureInfo.InvariantCulture)
                    + ") must match the number of values ("
                    + valueCount.ToString(CultureInfo.InvariantCulture)
                    + ")."
            );
        }
    }

    private static JsonArray ContentParts(string value, List<JsonNode?>? content, int index)
    {
        var valueParts =
            content != null && index < content.Count ? content[index] as JsonArray : null;
        var parts = new JsonArray();
        if (valueParts == null)
        {
            parts.Add(new JsonObject { ["text"] = value });
            return parts;
        }

        if (!string.IsNullOrEmpty(value))
        {
            parts.Add(new JsonObject { ["text"] = value });
        }

        foreach (var part in valueParts)
        {
            parts.Add(part?.DeepClone());
        }

        return parts;
    }

    private static void ApplyEmbeddingOptions(JsonObject body, JsonElement? google, int? dimensions)
    {
        if (
            google != null
            && google.Value.TryGetProperty("outputDimensionality", out var providerDimensions)
            && providerDimensions.TryGetInt32(out var count)
        )
        {
            body["outputDimensionality"] = count;
        }
        else if (dimensions is { } width)
        {
            body["outputDimensionality"] = width;
        }

        if (google == null)
        {
            return;
        }

        var task = GoogleJson.String(google.Value, "taskType");
        GoogleJson.Set(body, "taskType", task);
    }

    private static JsonElement? DefaultEmbeddingOptions(GoogleOptions options)
    {
        return options.EmbeddingProviderOptions?.ToProviderOptions()[GoogleProvider.ProviderName];
    }

    private static float[] ReadVector(JsonElement values)
    {
        var vector = new float[values.GetArrayLength()];
        var index = 0;
        foreach (var number in values.EnumerateArray())
        {
            vector[index++] = number.GetSingle();
        }

        return vector;
    }
}
