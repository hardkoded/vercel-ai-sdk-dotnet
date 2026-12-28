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

/// <summary>
/// Vertex AI embedding model. Most models use <c>:predict</c>. <c>gemini-embedding-2</c> and
/// <c>gemini-embedding-2-preview</c> use <c>:embedContent</c>, one value per call.
/// Maps to <c>GoogleVertexEmbeddingModel</c>.
/// </summary>
public sealed class GoogleVertexEmbeddingModel : IEmbeddingModel, IEmbeddingCaller
{
    private static readonly string[] OptionNamespaces = { "googleVertex", "vertex", "google" };

    private static readonly string[] MetadataNamespaces = { "googleVertex", "vertex" };

    private const string ContentWarningDetails =
        "Multimodal content is only supported by embedding models that use the embedContent endpoint, such as gemini-embedding-2.";

    private readonly GoogleVertexProvider _provider;

    /// <summary>Creates a Vertex embedding model.</summary>
    public GoogleVertexEmbeddingModel(GoogleVertexProvider provider, string modelId)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
    }

    /// <inheritdoc />
    public string SpecificationVersion
    {
        get { return "v4"; }
    }

    /// <inheritdoc />
    public string Provider
    {
        get { return "google.vertex.embedding"; }
    }

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>One value for the <c>embedContent</c> models, 250 for the <c>predict</c> models.</summary>
    public int? MaxEmbeddingsPerCall
    {
        get
        {
            return GoogleVertexModelMatrix
                .GetGoogleVertexRequestConfig(ModelId)
                .Embedding!.MaxEmbeddingsPerCall;
        }
    }

    /// <inheritdoc />
    public double? MaxInputBytesPerCall
    {
        get { return null; }
    }

    /// <inheritdoc />
    public bool SupportsParallelCalls
    {
        get { return true; }
    }

    /// <summary>
    /// Slices the per-value <c>content</c> option of the <c>googleVertex</c>, <c>vertex</c> and <c>google</c>
    /// keys for one automatic batch of <c>embedMany</c>.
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
        if (providerOptions is not { ValueKind: JsonValueKind.Object } bag)
        {
            return Task.FromResult(providerOptions);
        }

        // Copy each property without parsing the unsliced content arrays.
        var copy = new JsonObject();
        var changed = false;
        foreach (var property in bag.EnumerateObject())
        {
            if (
                Array.IndexOf(OptionNamespaces, property.Name) < 0
                || property.Value.ValueKind != JsonValueKind.Object
                || !property.Value.TryGetProperty("content", out var content)
                || content.ValueKind != JsonValueKind.Array
            )
            {
                copy[property.Name] = property.Value.ToNode();
                continue;
            }

            // Leave schema validation to DoEmbedAsync, after middleware transforms options.
            ValidateMultimodalContentLength(content.GetArrayLength(), values.Count);
            var section = new JsonObject();
            foreach (var inner in property.Value.EnumerateObject())
            {
                if (inner.Name == "content")
                {
                    var sliced = new JsonArray();
                    var index = 0;
                    foreach (var entry in content.EnumerateArray())
                    {
                        if (index >= startIndex && index < endIndex)
                        {
                            sliced.Add(entry.ToNode());
                        }

                        index++;
                    }

                    section["content"] = sliced;
                }
                else
                {
                    section[inner.Name] = inner.Value.ToNode();
                }
            }

            copy[property.Name] = section;
            changed = true;
        }

        return Task.FromResult<JsonElement?>(changed ? copy.ToElement() : providerOptions);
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
        var response = await DoEmbedAsync(
                new EmbeddingModelCall(
                    values,
                    (headers ?? new Dictionary<string, string?>())
                        .Where(pair => pair.Value is not null)
                        .ToDictionary(pair => pair.Key, pair => pair.Value!),
                    OperationJson.ToDictionary(
                        providerOptions is null
                            ? null
                            : JsonStrings.SerializeToElement(providerOptions)
                    ),
                    cancellationToken,
                    dimensions
                ),
                cancellationToken
            )
            .ConfigureAwait(false);
        return new EmbeddingResult(
            response.Embeddings.Select(vector => Array.ConvertAll(vector, v => (float)v)).ToList(),
            double.IsNaN(response.Tokens) ? null : (double?)response.Tokens,
            response.Warnings.Select(warning => warning.ToCallWarning()).ToList(),
            new EmbeddingResponseInfo(
                response.Response?.Headers,
                response.Response?.Body?.GetRawText()
            ),
            response.ProviderMetadata
        );
    }

    /// <inheritdoc />
    public async Task<EmbeddingModelResponse> DoEmbedAsync(
        EmbeddingModelCall call,
        CancellationToken cancellationToken
    )
    {
        if (call == null)
        {
            throw new ArgumentNullException(nameof(call));
        }

        var options = ReadOptions(call.ProviderOptionsElement);
        var limit = MaxEmbeddingsPerCall!.Value;
        if (call.Values.Count > limit)
        {
            throw new TooManyEmbeddingValuesForCallException(Provider, ModelId, limit, call.Values);
        }

        var headers = await _provider.HeadersAsync(cancellationToken).ConfigureAwait(false);
        foreach (var header in call.Headers)
        {
            headers[header.Key] = header.Value;
        }

        var multimodalContent = options.Content;
        ValidateMultimodalContentLength(multimodalContent?.Count, call.Values.Count);

        var outputDimensionality = options.OutputDimensionality ?? call.Dimensions;
        var embedContent = UsesEmbedContentEndpoint(ModelId);
        var warnings = new List<OperationWarning>();
        JsonObject body;
        if (embedContent)
        {
            var config = new JsonObject();
            Set(config, "outputDimensionality", outputDimensionality);
            Set(config, "taskType", options.TaskType);
            Set(config, "title", options.Title);
            Set(config, "autoTruncate", options.AutoTruncate);
            body = new JsonObject
            {
                ["content"] = new JsonObject
                {
                    ["parts"] = ContentParts(
                        call.Values.Count == 0 ? null : call.Values[0],
                        multimodalContent is { Count: > 0 } ? multimodalContent[0] : null
                    ),
                },
                ["embedContentConfig"] = config,
            };
        }
        else
        {
            var instances = new JsonArray();
            foreach (var value in call.Values)
            {
                var instance = new JsonObject { ["content"] = value };
                Set(instance, "task_type", options.TaskType);
                Set(instance, "title", options.Title);
                instances.Add(instance);
            }

            var parameters = new JsonObject();
            Set(parameters, "outputDimensionality", outputDimensionality);
            Set(parameters, "autoTruncate", options.AutoTruncate);
            body = new JsonObject { ["instances"] = instances, ["parameters"] = parameters };
            if (multimodalContent is not null)
            {
                warnings.Add(
                    new OperationWarning(
                        "unsupported",
                        feature: "content",
                        details: ContentWarningDetails
                    )
                );
            }
        }

        var response = await _provider
            .Http.SendJsonStringAsync(
                HttpMethod.Post,
                new Uri(
                    _provider.Options.BaseUrl
                        + "/models/"
                        + ModelId
                        + (embedContent ? ":embedContent" : ":predict")
                ),
                GoogleJson.Write(body),
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        return ResponseHandlers.ParseJsonResponse(response, root =>
            ReadResponse(root, response.Headers, embedContent, warnings)
        );
    }

    // Reads the body, as upstream's googleVertexEmbedContentResponseSchema and
    // googleVertexTextEmbeddingResponseSchema do: a value they reject throws InvalidDataException.
    private static EmbeddingModelResponse ReadResponse(
        JsonElement root,
        IReadOnlyDictionary<string, string> responseHeaders,
        bool embedContent,
        IReadOnlyList<OperationWarning> warnings
    )
    {
        var providerResponse = new ProviderResponse(responseHeaders, root.Clone());
        if (embedContent)
        {
            var vector = ReadVector(Require(root, "embedding"));
            double? tokens = null;
            JsonElement? providerMetadata = null;
            if (
                root.TryGetProperty("usageMetadata", out var usage)
                && usage.ValueKind == JsonValueKind.Object
            )
            {
                if (
                    usage.TryGetProperty("promptTokenCount", out var count)
                    && count.ValueKind == JsonValueKind.Number
                )
                {
                    tokens = count.GetDouble();
                }

                providerMetadata = UsageProviderMetadata(usage);
            }

            return new EmbeddingModelResponse(
                new[] { vector },
                tokens,
                warnings,
                providerMetadata,
                providerResponse,
                usageOmitted: tokens is null
            );
        }

        var embeddings = new List<double[]>();
        double tokenCount = 0;
        if (
            !root.TryGetProperty("predictions", out var predictions)
            || predictions.ValueKind != JsonValueKind.Array
        )
        {
            throw new InvalidDataException(
                "Invalid Vertex embedding response: predictions are missing."
            );
        }

        foreach (var prediction in predictions.EnumerateArray())
        {
            var item = Require(prediction, "embeddings");
            embeddings.Add(ReadVector(item));
            var count = Require(Require(item, "statistics"), "token_count");
            if (count.ValueKind != JsonValueKind.Number)
            {
                throw new InvalidDataException(
                    "Invalid Vertex embedding response: 'token_count' is not a number."
                );
            }

            tokenCount += count.GetDouble();
        }

        return new EmbeddingModelResponse(
            embeddings,
            tokenCount,
            warnings,
            response: providerResponse
        );
    }

    private static void ValidateMultimodalContentLength(int? contentCount, int valueCount)
    {
        if (contentCount is not null && contentCount != valueCount)
        {
            throw new AiSdkException(
                "The number of multimodal content entries ("
                    + contentCount.Value.ToString(CultureInfo.InvariantCulture)
                    + ") must match the number of values ("
                    + valueCount.ToString(CultureInfo.InvariantCulture)
                    + ")."
            );
        }
    }

    private static JsonArray ContentParts(string? value, JsonArray? valueParts)
    {
        var parts = new JsonArray();
        if (valueParts is null)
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

    // Per-modality token counts (promptTokensDetails) are not part of the usage spec,
    // so they are exposed as provider metadata under the keys the Vertex language and image models use.
    private static JsonElement UsageProviderMetadata(JsonElement usage)
    {
        var usageMetadata = new JsonObject();
        foreach (var name in new[] { "promptTokenCount", "promptTokensDetails" })
        {
            if (usage.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null)
            {
                usageMetadata[name] = value.ToNode();
            }
        }

        var metadata = new JsonObject();
        foreach (var name in MetadataNamespaces)
        {
            metadata[name] = new JsonObject { ["usageMetadata"] = usageMetadata.DeepClone() };
        }

        return metadata.ToElement();
    }

    private static List<JsonArray?>? ReadContent(JsonElement section)
    {
        if (
            !section.TryGetProperty("content", out var content)
            || content.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        if (content.ValueKind != JsonValueKind.Array)
        {
            throw InvalidContent(section);
        }

        var entries = new List<JsonArray?>();
        foreach (var entry in content.EnumerateArray())
        {
            if (entry.ValueKind == JsonValueKind.Null)
            {
                entries.Add(null);
                continue;
            }

            if (entry.ValueKind != JsonValueKind.Array || entry.GetArrayLength() == 0)
            {
                throw InvalidContent(section);
            }

            var parts = new JsonArray();
            foreach (var part in entry.EnumerateArray())
            {
                parts.Add(NormalizePart(part) ?? throw InvalidContent(section));
            }

            entries.Add(parts);
        }

        return entries;
    }

    // Upstream's content schema is a non-strict zod union: the first matching branch wins
    // (text, inlineData, fileData) and unknown properties are removed.
    private static JsonNode? NormalizePart(JsonElement part)
    {
        if (part.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (part.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
        {
            return new JsonObject { ["text"] = text.GetStringValue() };
        }

        if (
            part.TryGetProperty("inlineData", out var inline)
            && inline.ValueKind == JsonValueKind.Object
        )
        {
            var mimeType = GoogleJson.String(inline, "mimeType");
            var data = GoogleJson.String(inline, "data");
            if (mimeType is not null && data is not null)
            {
                return new JsonObject
                {
                    ["inlineData"] = new JsonObject { ["mimeType"] = mimeType, ["data"] = data },
                };
            }
        }

        if (part.TryGetProperty("fileData", out var file) && file.ValueKind == JsonValueKind.Object)
        {
            var fileUri = GoogleJson.String(file, "fileUri");
            var mimeType = GoogleJson.String(file, "mimeType");
            if (fileUri is not null && mimeType is not null)
            {
                return new JsonObject
                {
                    ["fileData"] = new JsonObject
                    {
                        ["fileUri"] = fileUri,
                        ["mimeType"] = mimeType,
                    },
                };
            }
        }

        return null;
    }

    private static InvalidArgumentException InvalidContent(JsonElement section)
    {
        return new InvalidArgumentException(
            "providerOptions",
            section,
            "invalid googleVertex provider options"
        );
    }

    private static bool UsesEmbedContentEndpoint(string modelId)
    {
        return GoogleVertexModelMatrix.GetGoogleVertexRequestConfig(modelId).Embedding!.Endpoint
            == GoogleVertexEmbeddingEndpoint.EmbedContent;
    }

    private static JsonElement Require(JsonElement element, string name)
    {
        if (
            element.ValueKind != JsonValueKind.Object
            || !element.TryGetProperty(name, out var value)
        )
        {
            throw new InvalidDataException(
                "Invalid Vertex embedding response: '" + name + "' is missing."
            );
        }

        return value;
    }

    private static double[] ReadVector(JsonElement container)
    {
        var values = Require(container, "values");
        if (
            values.ValueKind != JsonValueKind.Array
            || values.EnumerateArray().Any(number => number.ValueKind != JsonValueKind.Number)
        )
        {
            throw new InvalidDataException(
                "Invalid Vertex embedding response: 'values' is not an array of numbers."
            );
        }

        return values.EnumerateArray().Select(number => number.GetDouble()).ToArray();
    }

    private static void Set(JsonObject target, string name, object? value)
    {
        if (value is null)
        {
            return;
        }

        target[name] = value switch
        {
            int number => number,
            bool flag => flag,
            string text => text,
            _ => throw new ArgumentOutOfRangeException(nameof(value)),
        };
    }

    private static VertexEmbeddingOptions ReadOptions(JsonElement? providerOptions)
    {
        if (providerOptions is not { ValueKind: JsonValueKind.Object } bag)
        {
            return new VertexEmbeddingOptions();
        }

        foreach (var name in OptionNamespaces)
        {
            if (
                bag.TryGetProperty(name, out var section)
                && section.ValueKind == JsonValueKind.Object
            )
            {
                return new VertexEmbeddingOptions
                {
                    OutputDimensionality =
                        section.TryGetProperty("outputDimensionality", out var width)
                        && width.TryGetInt32(out var count)
                            ? count
                            : null,
                    TaskType = GoogleJson.String(section, "taskType"),
                    Title = GoogleJson.String(section, "title"),
                    AutoTruncate =
                        section.TryGetProperty("autoTruncate", out var truncate)
                        && (
                            truncate.ValueKind == JsonValueKind.True
                            || truncate.ValueKind == JsonValueKind.False
                        )
                            ? truncate.GetBoolean()
                            : null,
                    Content = ReadContent(section),
                };
            }
        }

        return new VertexEmbeddingOptions();
    }

    private sealed class VertexEmbeddingOptions
    {
        public int? OutputDimensionality { get; init; }

        public string? TaskType { get; init; }

        public string? Title { get; init; }

        public bool? AutoTruncate { get; init; }

        public List<JsonArray?>? Content { get; init; }
    }
}
