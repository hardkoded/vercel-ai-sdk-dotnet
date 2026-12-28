// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;
using EmbeddingModelCall = Vercel.AI.Operations.EmbeddingModelCall;
using EmbeddingModelResponse = Vercel.AI.Operations.EmbeddingModelResponse;
using IEmbeddingCaller = Vercel.AI.Operations.IEmbeddingCaller;
using ProviderResponse = Vercel.AI.Operations.ProviderResponse;

namespace Vercel.AI.Cohere;

/// <summary>Cohere settings. The default origin is <c>https://api.cohere.com/v2</c>.</summary>
public sealed class CohereOptions
{
    /// <summary>API origin.</summary>
    public string BaseUrl { get; set; } = "https://api.cohere.com/v2";

    /// <summary>Explicit key. A callback is resolved before each request.</summary>
    public Resolvable<string>? ApiKey { get; set; }

    /// <summary>Headers sent with every request. Call headers override them.</summary>
    public Dictionary<string, string?> Headers { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Creates the ids of citation sources. Maps to upstream <c>generateId</c>. Defaults to a random id.</summary>
    public Func<string>? GenerateId { get; set; }
}

/// <summary>Cohere provider for chat, embeddings, and rerank.</summary>
public sealed class CohereProvider : ProviderBase
{
    /// <summary>Provider id.</summary>
    public const string ProviderName = "cohere";

    internal readonly HttpClient _httpClient;

    /// <summary>Creates a provider.</summary>
    public CohereProvider(HttpClient httpClient, CohereOptions? options = null)
        : base(ProviderName)
    {
        Options = options ?? new CohereOptions();
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        Http = new ProviderHttp(_httpClient);
    }

    /// <summary>Options.</summary>
    public CohereOptions Options { get; }

    /// <summary>HTTP helper.</summary>
    public ProviderHttp Http { get; }

    /// <summary>Creates a provider.</summary>
    public static CohereProvider Create(
        CohereOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new CohereProvider(client, options);
    }

    /// <inheritdoc />
    public override ILanguageModel LanguageModel(string modelId) =>
        new CohereLanguageModel(this, modelId);

    /// <inheritdoc />
    public override IEmbeddingModel EmbeddingModel(string modelId) =>
        new CohereEmbeddingModel(this, modelId);

    /// <inheritdoc />
    public override IRerankingModel RerankingModel(string modelId) =>
        new CohereRerankingModel(this, modelId);

    /// <inheritdoc />
    public override ITranscriptionModel TranscriptionModel(string modelId) =>
        new CohereTranscriptionModel(this, modelId);

    internal async Task<Dictionary<string, string?>> HeadersAsync(
        IReadOnlyDictionary<string, string?>? callHeaders,
        CancellationToken cancellationToken
    )
    {
        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        {
            ["Authorization"] =
                "Bearer "
                + await ApiKeys
                    .RequireAsync(Options.ApiKey, "COHERE_API_KEY", null, cancellationToken)
                    .ConfigureAwait(false),
        };
        foreach (var pair in Options.Headers)
        {
            headers[pair.Key] = pair.Value;
        }

        if (callHeaders != null)
        {
            foreach (var pair in callHeaders)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        // withUserAgentSuffix applies to the combined headers.
        headers["User-Agent"] =
            headers.TryGetValue("User-Agent", out var userAgent) && !string.IsNullOrEmpty(userAgent)
                ? userAgent + " ai-sdk-cohere/" + Operations.AiSdkVersion.Version
                : "ai-sdk-cohere/" + Operations.AiSdkVersion.Version;
        return headers;
    }
}

/// <summary>Cohere embedding model.</summary>
public sealed class CohereEmbeddingModel : IEmbeddingModel, IEmbeddingCaller
{
    private readonly CohereProvider _provider;

    /// <summary>Creates an embedding model.</summary>
    public CohereEmbeddingModel(CohereProvider provider, string modelId)
    {
        _provider = provider;
        ModelId = modelId;
    }

    /// <inheritdoc />
    public string SpecificationVersion => "V4";

    /// <inheritdoc />
    public string Provider => CohereProvider.ProviderName;

    /// <inheritdoc />
    public string ModelId { get; }

    /// <inheritdoc />
    public int? MaxEmbeddingsPerCall => CohereModelCatalog.MaxEmbeddingsPerCall;

    /// <inheritdoc />
    public double? MaxInputBytesPerCall => null;

    /// <inheritdoc />
    public bool SupportsParallelCalls => CohereModelCatalog.SupportsParallelCalls;

    /// <summary>
    /// Slices the per-value <c>cohere.content</c> option for one automatic batch of <c>embedMany</c>.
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
        // Leave schema validation to doEmbed, after middleware transforms options.
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } bag
            || !bag.TryGetProperty(CohereProvider.ProviderName, out var cohere)
            || cohere.ValueKind != JsonValueKind.Object
            || !cohere.TryGetProperty("content", out var content)
            || content.ValueKind != JsonValueKind.Array
        )
        {
            return Task.FromResult(providerOptions);
        }

        ValidateContentLength(content.GetArrayLength(), values.Count);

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

        var copy = new JsonObject();
        foreach (var property in bag.EnumerateObject())
        {
            if (property.Name != CohereProvider.ProviderName)
            {
                copy[property.Name] = property.Value.ToNode();
                continue;
            }

            var options = new JsonObject();
            foreach (var inner in property.Value.EnumerateObject())
            {
                options[inner.Name] = inner.Name == "content" ? sliced : inner.Value.ToNode();
            }

            copy[property.Name] = options;
        }

        return Task.FromResult<JsonElement?>(copy.ToElement());
    }

    /// <inheritdoc />
    public async Task<EmbeddingModelResponse> DoEmbedAsync(
        EmbeddingModelCall call,
        CancellationToken cancellationToken
    )
    {
        if (call is null)
        {
            throw new ArgumentNullException(nameof(call));
        }

        Dictionary<string, JsonElement>? providerOptions = null;
        if (call.ProviderOptionsElement is { ValueKind: JsonValueKind.Object } options)
        {
            providerOptions = [];
            foreach (var property in options.EnumerateObject())
            {
                providerOptions[property.Name] = property.Value.Clone();
            }
        }

        var headers = new Dictionary<string, string?>();
        foreach (var pair in call.Headers)
        {
            headers[pair.Key] = pair.Value;
        }

        var result = await DoEmbedAsync(
                call.Values,
                providerOptions,
                cancellationToken,
                call.Dimensions,
                headers
            )
            .ConfigureAwait(false);
        var vectors = new List<double[]>();
        foreach (var embedding in result.Embeddings)
        {
            vectors.Add(Array.ConvertAll(embedding, value => (double)value));
        }

        return new EmbeddingModelResponse(
            vectors,
            result.Tokens,
            response: result.Response is { Body: { } responseBody } info
                ? new ProviderResponse(info.Headers, SecureJson.Parse(responseBody))
                : null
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
        var embeddingType = EmbeddingType(providerOptions);
        var content = ContentOption(providerOptions);
        if (content is not null)
        {
            ValidateContentLength(content.Count, values.Count);
        }

        var body = new JsonObject { ["model"] = ModelId };
        body["embedding_types"] = new JsonArray(embeddingType);
        // Only one of texts and inputs can be sent.
        if (content is null)
        {
            var texts = new JsonArray();
            foreach (var value in values)
            {
                texts.Add(value);
            }

            body["texts"] = texts;
        }
        else
        {
            var inputs = new JsonArray();
            for (var index = 0; index < values.Count; index++)
            {
                var parts = content[index];
                var inputParts = new JsonArray();
                if (parts is null || values[index] != string.Empty)
                {
                    inputParts.Add(new JsonObject { ["type"] = "text", ["text"] = values[index] });
                }

                if (parts is not null)
                {
                    foreach (var part in parts)
                    {
                        inputParts.Add(part?.DeepClone());
                    }
                }

                inputs.Add(new JsonObject { ["content"] = inputParts });
            }

            body["inputs"] = inputs;
        }

        body["input_type"] = InputType(providerOptions);
        if (Option(providerOptions, "truncate") is { } truncate)
        {
            body["truncate"] = truncate.GetStringValue();
        }

        if (Option(providerOptions, "outputDimension") is { } outputDimension)
        {
            // The cohereEmbeddingModelOptions schema: 256, 512, 768, 1024, 1536, or 2048.
            if (
                outputDimension.ValueKind != JsonValueKind.Number
                || !outputDimension.TryGetInt32(out var width)
                || width is not (256 or 512 or 768 or 1024 or 1536 or 2048)
            )
            {
                throw new AiSdkException(
                    "invalid cohere provider options: outputDimension must be 256, 512, 768, 1024, 1536, or 2048."
                );
            }

            body["output_dimension"] = width;
        }
        else if (dimensions is { } width)
        {
            body["output_dimension"] = width;
        }

        var response = await PostToApi
            .PostJsonToApiAsync(
                ApiKeys.Combine(_provider.Options.BaseUrl, "embed").ToString(),
                body,
                ResponseHandlers.CreateJsonResponseHandler<bool>(_ => true),
                CohereError.CohereFailedResponseHandler,
                await _provider.HeadersAsync(headers, cancellationToken).ConfigureAwait(false),
                cancellationToken,
                _provider.Http.ToFetchFunction()
            )
            .ConfigureAwait(false);
        return RequestBodies.Read(
            () => body,
            () =>
            {
                var responseBody = response.RawValue.GetRawText();
                var schema = EmbeddingResponseSchema(embeddingType);
                var root = ResponseHandlers.ParseJsonResponse(
                    responseBody,
                    200,
                    ApiKeys.Combine(_provider.Options.BaseUrl, "embed").ToString(),
                    response.ResponseHeaders,
                    value => JsonResponseSchema.Validate(value, schema),
                    body
                );
                var vectorsElement = root.GetProperty("embeddings").GetProperty(embeddingType);

                // Integer and packed binary formats are returned as-is, not scaled or unpacked.
                var vectors = new List<float[]>();
                foreach (var embedding in vectorsElement.EnumerateArray())
                {
                    var vector = new float[embedding.GetArrayLength()];
                    var index = 0;
                    foreach (var number in embedding.EnumerateArray())
                    {
                        vector[index++] = number.GetSingle();
                    }

                    vectors.Add(vector);
                }

                // Image inputs are billed in image tokens. Embed v3.0 models bill images per image and
                // report no tokens for them.
                var billed = root.GetProperty("meta").GetProperty("billed_units");
                var tokens =
                    TokenCount(billed, "input_tokens") + TokenCount(billed, "image_tokens");
                return new EmbeddingResult(
                    vectors,
                    tokens,
                    response: new EmbeddingResponseInfo(response.ResponseHeaders, responseBody)
                );
            }
        );
    }

    // Maps to cohereTextEmbeddingResponseSchema.
    private static JsonObject EmbeddingResponseSchema(string embeddingType)
    {
        var vectors = JsonStrings.ParseLiteral(
            """{"type":"array","items":{"type":"array","items":{"type":"number"}}}"""
        );
        var schema = (JsonObject)
            JsonStrings.ParseLiteral(
                """{"type":"object","required":["embeddings","meta"],"properties":{"embeddings":{"type":"object","properties":{}},"meta":{"type":"object","required":["billed_units"],"properties":{"billed_units":{"type":"object","properties":{"input_tokens":{"type":["number","null"]},"image_tokens":{"type":["number","null"]}}}}}}}"""
            )!;
        var embeddings = schema["properties"]!["embeddings"]!;
        embeddings["required"] = new JsonArray(JsonValue.Create(embeddingType));
        embeddings["properties"]![embeddingType] = vectors;
        return schema;
    }

    private static double TokenCount(JsonElement billed, string name) =>
        billed.TryGetProperty(name, out var count) && count.ValueKind == JsonValueKind.Number
            ? count.GetDouble()
            : 0;

    private static void ValidateContentLength(int contentCount, int valueCount)
    {
        if (contentCount != valueCount)
        {
            throw new InvalidArgumentError(
                "providerOptions",
                null,
                "The number of providerOptions.cohere.content entries ("
                    + contentCount.ToString(CultureInfo.InvariantCulture)
                    + ") must match the number of values ("
                    + valueCount.ToString(CultureInfo.InvariantCulture)
                    + ")."
            );
        }
    }

    private static string InputType(IReadOnlyDictionary<string, JsonElement>? providerOptions)
    {
        var type = Option(providerOptions, "inputType")?.GetStringValue() ?? "search_query";
        return
            type
                is "search_document"
                    or "search_query"
                    or "classification"
                    or "clustering"
                    or "image"
            ? type
            : throw new AiSdkException(
                "invalid cohere provider options: inputType must be search_document, search_query, classification, clustering, or image."
            );
    }

    // The cohereEmbeddingContentPartSchema: an array per value of text and image_url parts, or null.
    private static List<JsonArray?>? ContentOption(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        if (Option(providerOptions, "content") is not { } content)
        {
            return null;
        }

        const string invalid =
            "invalid cohere provider options: content must be an array with one entry per value: null, or a non-empty array of { type: 'text', text } and { type: 'image_url', image_url: { url } } parts.";
        if (content.ValueKind != JsonValueKind.Array)
        {
            throw new AiSdkException(invalid);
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
                throw new AiSdkException(invalid);
            }

            var parts = new JsonArray();
            foreach (var part in entry.EnumerateArray())
            {
                if (!IsContentPart(part))
                {
                    throw new AiSdkException(invalid);
                }

                parts.Add(part.ToNode());
            }

            entries.Add(parts);
        }

        return entries;
    }

    private static bool IsContentPart(JsonElement part)
    {
        if (
            part.ValueKind != JsonValueKind.Object
            || !part.TryGetProperty("type", out var type)
            || type.ValueKind != JsonValueKind.String
        )
        {
            return false;
        }

        return type.GetStringValue() switch
        {
            "text" => part.TryGetProperty("text", out var text)
                && text.ValueKind == JsonValueKind.String,
            "image_url" => part.TryGetProperty("image_url", out var image)
                && image.ValueKind == JsonValueKind.Object
                && image.TryGetProperty("url", out var url)
                && url.ValueKind == JsonValueKind.String,
            _ => false,
        };
    }

    private static string EmbeddingType(IReadOnlyDictionary<string, JsonElement>? providerOptions)
    {
        if (
            providerOptions == null
            || !providerOptions.TryGetValue(CohereProvider.ProviderName, out var options)
            || options.ValueKind != JsonValueKind.Object
            || !options.TryGetProperty("embeddingType", out var value)
        )
        {
            return "float";
        }

        var type = value.ValueKind == JsonValueKind.String ? value.GetStringValue() : null;
        return type is "float" or "int8" or "uint8" or "binary" or "ubinary"
            ? type
            : throw new AiSdkException(
                "invalid cohere provider options: embeddingType must be float, int8, uint8, binary, or ubinary."
            );
    }

    private static JsonElement? Option(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string name
    )
    {
        return
            providerOptions != null
            && providerOptions.TryGetValue(CohereProvider.ProviderName, out var options)
            && options.ValueKind == JsonValueKind.Object
            && options.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null
            ? value
            : null;
    }
}

/// <summary>Cohere rerank model.</summary>
public sealed class CohereRerankingModel : IRerankingModel, Operations.IRerankCaller
{
    // Maps to cohereRerankingResponseSchema.
    private static readonly JsonNode RerankingResponseSchema = JsonStrings.ParseLiteral(
        """{"type":"object","required":["results"],"properties":{"id":{"type":["string","null"]},"results":{"type":"array","items":{"type":"object","required":["index","relevance_score"],"properties":{"index":{"type":"number"},"relevance_score":{"type":"number"},"relevant_spans":{"type":["array","null"],"items":{"type":"object","required":["start","end","score"],"properties":{"start":{"type":"number"},"end":{"type":"number"},"score":{"type":"number"}}}}}}}}}"""
    )!;

    private readonly CohereProvider _provider;

    /// <summary>Creates a reranking model.</summary>
    public CohereRerankingModel(CohereProvider provider, string modelId)
    {
        _provider = provider;
        ModelId = modelId;
    }

    /// <inheritdoc />
    public string Provider => CohereProvider.ProviderName;

    /// <inheritdoc />
    public string ModelId { get; }

    /// <inheritdoc />
    public async Task<RerankResult> DoRerankAsync(
        string query,
        IReadOnlyList<string> documents,
        int? topN,
        CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string?>? headers = null,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null
    )
    {
        var (maxTokensPerDoc, priority, relevantSpans) = ParseRerankingOptions(providerOptions);
        var result = await RerankAsync(
                new CohereRerankRequest
                {
                    Query = query,
                    TextDocuments = documents,
                    TopN = topN,
                    MaxTokensPerDoc = maxTokensPerDoc,
                    Priority = priority,
                    RelevantSpans = relevantSpans,
                    Headers = ProviderExchange.ToRequestHeaders(headers),
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        return new RerankResult(result.Ranking, result.ProviderMetadata);
    }

    /// <summary>
    /// Reranks text or object documents through the full model call. Object documents are stringified and
    /// produce a compatibility warning. The response carries the raw body, headers, and id.
    /// </summary>
    public async Task<Operations.RerankModelResponse> DoRerankAsync(
        Operations.RerankModelCall call,
        CancellationToken cancellationToken
    )
    {
        if (call == null)
        {
            throw new ArgumentNullException(nameof(call));
        }

        IReadOnlyDictionary<string, JsonElement>? providerOptions = null;
        if (call.ProviderOptionsElement is { ValueKind: JsonValueKind.Object } optionsElement)
        {
            var map = new Dictionary<string, JsonElement>();
            foreach (var property in optionsElement.EnumerateObject())
            {
                map[property.Name] = property.Value.Clone();
            }

            providerOptions = map;
        }

        var (maxTokensPerDoc, priority, relevantSpans) = ParseRerankingOptions(providerOptions);
        var request = new CohereRerankRequest
        {
            Query = call.Query,
            TopN = call.TopN,
            MaxTokensPerDoc = maxTokensPerDoc,
            Priority = priority,
            RelevantSpans = relevantSpans,
            Headers = call.Headers?.ToDictionary(pair => pair.Key, pair => pair.Value),
        };
        if (call.Documents.Type == "object")
        {
            request.ObjectDocuments = call
                .Documents.Values.Select(value =>
                    JsonStrings.SerializeToNode(value) as JsonObject ?? new JsonObject()
                )
                .ToList();
        }
        else
        {
            request.TextDocuments = call
                .Documents.Values.Select(value => value?.ToString() ?? "")
                .ToList();
        }

        var result = await RerankAsync(request, cancellationToken).ConfigureAwait(false);
        return new Operations.RerankModelResponse(
            result
                .Ranking.Select(item => new Operations.RerankModelRank(item.Index, item.Score))
                .ToList(),
            result
                .Warnings.Select(warning => new Operations.OperationWarning(
                    warning.Type,
                    feature: warning.Feature,
                    details: warning.Details
                ))
                .ToList(),
            result.ProviderMetadata,
            new Operations.ProviderResponse(
                result.Response.Headers,
                result.Response.Body,
                result.Response.Id
            )
        );
    }

    // Maps to cohereRerankingModelOptionsSchema: { maxTokensPerDoc?, priority?, relevantSpans?: { threshold?, maxSpans? } }.
    private static (
        int? MaxTokensPerDoc,
        int? Priority,
        CohereRerankRelevantSpans? RelevantSpans
    ) ParseRerankingOptions(IReadOnlyDictionary<string, JsonElement>? providerOptions)
    {
        if (
            providerOptions is null
            || !providerOptions.TryGetValue("cohere", out var options)
            || options.ValueKind == JsonValueKind.Null
        )
        {
            return (null, null, null);
        }

        if (options.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidArgumentError(
                "providerOptions",
                options.GetRawText(),
                "Invalid cohere provider options: expected an object."
            );
        }

        return (
            ReadInteger(options, "maxTokensPerDoc"),
            ReadInteger(options, "priority"),
            ReadRelevantSpans(options)
        );
    }

    private static CohereRerankRelevantSpans? ReadRelevantSpans(JsonElement options)
    {
        if (
            !options.TryGetProperty("relevantSpans", out var spans)
            || spans.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        if (spans.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidArgumentError(
                "providerOptions",
                options.GetRawText(),
                "Invalid cohere provider options: relevantSpans must be an object."
            );
        }

        double? threshold = null;
        if (spans.TryGetProperty("threshold", out var thresholdValue))
        {
            if (thresholdValue.ValueKind != JsonValueKind.Number)
            {
                throw new InvalidArgumentError(
                    "providerOptions",
                    options.GetRawText(),
                    "Invalid cohere provider options: relevantSpans.threshold must be a number."
                );
            }

            threshold = thresholdValue.GetDouble();
        }

        return new CohereRerankRelevantSpans
        {
            Threshold = threshold,
            MaxSpans = ReadInteger(spans, "maxSpans"),
        };
    }

    private static int? ReadInteger(JsonElement options, string name)
    {
        if (!options.TryGetProperty(name, out var value))
        {
            return null;
        }

        if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number))
        {
            return number;
        }

        throw new InvalidArgumentError(
            "providerOptions",
            options.GetRawText(),
            $"Invalid cohere provider options: {name} must be an integer."
        );
    }

    /// <summary>Reranks text or JSON documents and returns the response body.</summary>
    public async Task<CohereRerankResult> RerankAsync(
        CohereRerankRequest request,
        CancellationToken cancellationToken
    )
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        var warnings = new List<CohereRerankWarning>();
        var documents = new JsonArray();
        if (request.ObjectDocuments != null)
        {
            warnings.Add(
                new CohereRerankWarning(
                    "compatibility",
                    "object documents",
                    "Object documents are converted to strings."
                )
            );
            foreach (var document in request.ObjectDocuments)
            {
                documents.Add(document.StringifyJson());
            }
        }
        else if (request.TextDocuments != null)
        {
            foreach (var document in request.TextDocuments)
            {
                documents.Add(document);
            }
        }

        var body = new JsonObject
        {
            ["model"] = ModelId,
            ["query"] = request.Query,
            ["documents"] = documents,
        };
        if (request.TopN is { } top)
        {
            body["top_n"] = top;
        }

        if (request.MaxTokensPerDoc is { } maxTokens)
        {
            body["max_tokens_per_doc"] = maxTokens;
        }

        if (request.Priority is { } priority)
        {
            body["priority"] = priority;
        }

        if (request.RelevantSpans is { } relevantSpans)
        {
            var spansBody = new JsonObject { ["mode"] = "enabled" };
            if (relevantSpans.Threshold is { } threshold)
            {
                spansBody["threshold"] = threshold;
            }

            if (relevantSpans.MaxSpans is { } maxSpans)
            {
                spansBody["max_spans"] = maxSpans;
            }

            body["relevant_spans"] = spansBody;
        }

        var headers = ProviderExchange.Merge(
            await _provider.HeadersAsync(null, cancellationToken).ConfigureAwait(false),
            request.Headers
        );
        var response = await PostToApi
            .PostJsonToApiAsync(
                ApiKeys.Combine(_provider.Options.BaseUrl, "rerank").ToString(),
                body,
                ResponseHandlers.CreateJsonResponseHandler<bool>(_ => true),
                CohereError.CohereFailedResponseHandler,
                headers,
                cancellationToken,
                _provider.Http.ToFetchFunction()
            )
            .ConfigureAwait(false);
        {
            var root = ResponseHandlers.ParseJsonResponse(
                response.RawValue.GetRawText(),
                200,
                ApiKeys.Combine(_provider.Options.BaseUrl, "rerank").ToString(),
                response.ResponseHeaders,
                value => JsonResponseSchema.Validate(value, RerankingResponseSchema),
                body
            );
            var ranking = new List<RerankItem>();
            var relevantSpansMetadata = new JsonArray();
            foreach (var item in root.GetProperty("results").EnumerateArray())
            {
                var index = (int)item.GetProperty("index").GetDouble();
                ranking.Add(new RerankItem(index, item.GetProperty("relevance_score").GetDouble()));

                // Only returned for documents with at least one relevant span.
                var spans = new JsonArray();
                if (
                    item.TryGetProperty("relevant_spans", out var itemSpans)
                    && itemSpans.ValueKind == JsonValueKind.Array
                )
                {
                    foreach (var span in itemSpans.EnumerateArray())
                    {
                        spans.Add(
                            new JsonObject
                            {
                                ["start"] = (int)span.GetProperty("start").GetDouble(),
                                ["end"] = (int)span.GetProperty("end").GetDouble(),
                                ["score"] = span.GetProperty("score").GetDouble(),
                            }
                        );
                    }
                }

                relevantSpansMetadata.Add(new JsonObject { ["index"] = index, ["spans"] = spans });
            }

            var id =
                root.TryGetProperty("id", out var idValue)
                && idValue.ValueKind == JsonValueKind.String
                    ? idValue.GetStringValue()
                    : null;
            JsonElement? providerMetadata = null;
            if (request.RelevantSpans is not null)
            {
                providerMetadata = JsonStrings.SerializeToElement(
                    new JsonObject
                    {
                        ["cohere"] = new JsonObject { ["relevantSpans"] = relevantSpansMetadata },
                    }
                );
            }

            return new CohereRerankResult(
                ranking,
                warnings,
                providerMetadata,
                new CohereRerankResponse(id, response.ResponseHeaders, root.Clone())
            );
        }
    }
}

/// <summary>A compatibility warning from a Cohere rerank call.</summary>
public sealed class CohereRerankWarning
{
    /// <summary>Creates a warning.</summary>
    public CohereRerankWarning(string type, string feature, string details)
    {
        Type = type ?? string.Empty;
        Feature = feature ?? string.Empty;
        Details = details ?? string.Empty;
    }

    /// <summary>Warning type.</summary>
    public string Type { get; }

    /// <summary>Feature name.</summary>
    public string Feature { get; }

    /// <summary>Explanation.</summary>
    public string Details { get; }
}

/// <summary>Cohere rerank request.</summary>
public sealed class CohereRerankRequest
{
    /// <summary>Query text.</summary>
    public string Query { get; set; } = string.Empty;

    /// <summary>Plain-text documents.</summary>
    public IReadOnlyList<string>? TextDocuments { get; set; }

    /// <summary>JSON documents. They are stringified before they are sent.</summary>
    public IReadOnlyList<JsonObject>? ObjectDocuments { get; set; }

    /// <summary><c>top_n</c>, when set.</summary>
    public int? TopN { get; set; }

    /// <summary><c>max_tokens_per_doc</c>, when set.</summary>
    public int? MaxTokensPerDoc { get; set; }

    /// <summary><c>priority</c>, when set.</summary>
    public int? Priority { get; set; }

    /// <summary>Upstream <c>relevantSpans</c> provider option. Setting it sends <c>relevant_spans</c> with <c>mode: "enabled"</c>.</summary>
    public CohereRerankRelevantSpans? RelevantSpans { get; set; }

    /// <summary>Headers merged over the provider headers.</summary>
    public IDictionary<string, string>? Headers { get; set; }
}

/// <summary>Upstream <c>CohereRerankingModelOptions.relevantSpans</c>. An empty instance uses Cohere's defaults.</summary>
public sealed class CohereRerankRelevantSpans
{
    /// <summary>Only spans with a relevance score above the threshold are returned. Cohere's default is 0.1.</summary>
    public double? Threshold { get; set; }

    /// <summary>The maximum number of spans per document. All relevant spans are returned when it is not set.</summary>
    public int? MaxSpans { get; set; }
}

/// <summary>Cohere rerank HTTP response.</summary>
public sealed class CohereRerankResponse
{
    /// <summary>Creates response metadata.</summary>
    public CohereRerankResponse(
        string? id,
        IReadOnlyDictionary<string, string> headers,
        JsonElement body
    )
    {
        Id = id;
        Headers = headers ?? new Dictionary<string, string>();
        Body = body;
    }

    /// <summary>Response id, when the body includes one.</summary>
    public string? Id { get; }

    /// <summary>Response headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>Raw response body.</summary>
    public JsonElement Body { get; }
}

/// <summary>
/// Cohere rerank result. <see cref="ProviderMetadata"/> is set only when the <c>relevantSpans</c> option is set:
/// <c>{ "cohere": { "relevantSpans": [{ "index", "spans": [{ "start", "end", "score" }] }] } }</c>, one entry per ranked
/// document in ranking order, with positions counted in Unicode code points (upstream <c>CohereRerankingProviderMetadata</c>).
/// </summary>
public sealed class CohereRerankResult
{
    /// <summary>Creates a rerank result.</summary>
    public CohereRerankResult(
        IReadOnlyList<RerankItem> ranking,
        IReadOnlyList<CohereRerankWarning> warnings,
        JsonElement? providerMetadata,
        CohereRerankResponse response
    )
    {
        Ranking = ranking ?? Array.Empty<RerankItem>();
        Warnings = warnings ?? Array.Empty<CohereRerankWarning>();
        ProviderMetadata = providerMetadata;
        Response = response ?? throw new ArgumentNullException(nameof(response));
    }

    /// <summary>Documents in provider order.</summary>
    public IReadOnlyList<RerankItem> Ranking { get; }

    /// <summary>Warnings. Object documents produce one compatibility warning.</summary>
    public IReadOnlyList<CohereRerankWarning> Warnings { get; }

    /// <summary>The <c>cohere.relevantSpans</c> metadata, or null. See <see cref="CohereRerankingProviderMetadata.From"/>.</summary>
    public JsonElement? ProviderMetadata { get; }

    /// <summary>Response id, headers, and body.</summary>
    public CohereRerankResponse Response { get; }
}

/// <summary>
/// Typed view of <c>providerMetadata.cohere</c> of a rerank result (upstream <c>CohereRerankingProviderMetadata</c>).
/// </summary>
public sealed class CohereRerankingProviderMetadata
{
    /// <summary>Relevant spans per ranked document, in ranking order. Set only when the <c>relevantSpans</c> option is set.</summary>
    public IReadOnlyList<CohereRelevantSpansEntry> RelevantSpans { get; init; } = [];

    /// <summary>
    /// Reads the Cohere entry of a rerank <paramref name="providerMetadata"/>. Returns null when there is none.
    /// </summary>
    public static CohereRerankingProviderMetadata? From(JsonElement? providerMetadata)
    {
        if (
            providerMetadata is not { ValueKind: JsonValueKind.Object } root
            || !root.TryGetProperty("cohere", out var cohere)
            || cohere.ValueKind != JsonValueKind.Object
            || !cohere.TryGetProperty("relevantSpans", out var entries)
            || entries.ValueKind != JsonValueKind.Array
        )
        {
            return null;
        }

        var result = new List<CohereRelevantSpansEntry>();
        foreach (var entry in entries.EnumerateArray())
        {
            var spans = new List<CohereRelevantSpan>();
            foreach (var span in entry.GetProperty("spans").EnumerateArray())
            {
                spans.Add(
                    new CohereRelevantSpan(
                        (int)span.GetProperty("start").GetDouble(),
                        (int)span.GetProperty("end").GetDouble(),
                        span.GetProperty("score").GetDouble()
                    )
                );
            }

            result.Add(
                new CohereRelevantSpansEntry((int)entry.GetProperty("index").GetDouble(), spans)
            );
        }

        return new CohereRerankingProviderMetadata { RelevantSpans = result };
    }
}

/// <summary>Relevant spans of one reranked document.</summary>
public sealed record CohereRelevantSpansEntry(int Index, IReadOnlyList<CohereRelevantSpan> Spans);

/// <summary>A relevant span. Positions count Unicode code points.</summary>
public sealed record CohereRelevantSpan(int Start, int End, double Score);

/// <summary>Registers Cohere.</summary>
public static class CohereServiceCollectionExtensions
{
    /// <summary>Adds <see cref="CohereProvider"/>.</summary>
    public static IServiceCollection AddCohere(
        this IServiceCollection services,
        Action<CohereOptions>? configure = null
    )
    {
        services.AddHttpClient(CohereProvider.ProviderName);
        services.AddSingleton(sp =>
        {
            var options = new CohereOptions();
            configure?.Invoke(options);
            return new CohereProvider(
                sp.GetRequiredService<IHttpClientFactory>()
                    .CreateClient(CohereProvider.ProviderName),
                options
            );
        });
        return services;
    }
}
