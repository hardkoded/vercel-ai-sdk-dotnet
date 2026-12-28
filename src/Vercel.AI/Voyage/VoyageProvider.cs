// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Voyage;

/// <summary>Optional Voyage embedding fields.</summary>
public sealed class VoyageEmbeddingRequest
{
    /// <summary>Creates a request for <paramref name="values"/>.</summary>
    public VoyageEmbeddingRequest(IReadOnlyList<string> values)
    {
        Values = values ?? throw new ArgumentNullException(nameof(values));
    }

    /// <summary>Texts to embed.</summary>
    public IReadOnlyList<string> Values { get; }

    /// <summary><c>input_type</c>, when set.</summary>
    public string? InputType { get; set; }

    /// <summary><c>output_dimension</c>, when set.</summary>
    public int? OutputDimension { get; set; }

    /// <summary><c>truncation</c>, when set.</summary>
    public bool? Truncation { get; set; }

    /// <summary><c>output_dtype</c>, when set.</summary>
    public string? OutputDtype { get; set; }

    /// <summary>Headers merged over the provider headers.</summary>
    public IDictionary<string, string>? Headers { get; set; }
}

/// <summary>Voyage embedding result, including the raw response.</summary>
public sealed class VoyageEmbeddingResult
{
    /// <summary>Creates an embedding result.</summary>
    public VoyageEmbeddingResult(
        IReadOnlyList<float[]> embeddings,
        double tokens,
        IReadOnlyDictionary<string, string> headers,
        JsonElement body
    )
    {
        Embeddings = embeddings ?? Array.Empty<float[]>();
        Tokens = tokens;
        Headers = headers ?? new Dictionary<string, string>();
        Body = body;
    }

    /// <summary>Vectors in input order.</summary>
    public IReadOnlyList<float[]> Embeddings { get; }

    /// <summary>Token count. Zero when the provider omits usage.</summary>
    public double Tokens { get; }

    /// <summary>Response headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>Raw response body.</summary>
    public JsonElement Body { get; }
}

/// <summary>A compatibility warning from a Voyage rerank call.</summary>
public sealed class VoyageWarning
{
    /// <summary>Creates a warning.</summary>
    public VoyageWarning(string type, string feature, string details)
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

/// <summary>Voyage rerank request.</summary>
public sealed class VoyageRerankRequest
{
    /// <summary>Query text.</summary>
    public string Query { get; set; } = string.Empty;

    /// <summary>Plain-text documents.</summary>
    public IReadOnlyList<string>? TextDocuments { get; set; }

    /// <summary>JSON documents. They are stringified before they are sent.</summary>
    public IReadOnlyList<JsonObject>? ObjectDocuments { get; set; }

    /// <summary><c>top_k</c>, when set.</summary>
    public int? TopK { get; set; }

    /// <summary><c>return_documents</c> (upstream <c>returnDocuments</c>), when set.</summary>
    public bool? ReturnDocuments { get; set; }

    /// <summary><c>truncation</c>, when set.</summary>
    public bool? Truncation { get; set; }

    /// <summary>Headers merged over the provider headers.</summary>
    public IDictionary<string, string>? Headers { get; set; }
}

/// <summary>Voyage rerank result.</summary>
public sealed class VoyageRerankResult
{
    /// <summary>Creates a rerank result.</summary>
    public VoyageRerankResult(
        IReadOnlyList<RerankItem> ranking,
        IReadOnlyList<VoyageWarning> warnings,
        IReadOnlyDictionary<string, string> headers,
        JsonElement body
    )
    {
        Ranking = ranking ?? Array.Empty<RerankItem>();
        Warnings = warnings ?? Array.Empty<VoyageWarning>();
        Headers = headers ?? new Dictionary<string, string>();
        Body = body;
    }

    /// <summary>Documents in provider order.</summary>
    public IReadOnlyList<RerankItem> Ranking { get; }

    /// <summary>Warnings. Object documents produce one compatibility warning.</summary>
    public IReadOnlyList<VoyageWarning> Warnings { get; }

    /// <summary>Response headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>Raw response body.</summary>
    public JsonElement Body { get; }
}

/// <summary>Voyage embeddings and reranking.</summary>
public sealed class VoyageProvider : OpenAICompatibleProvider
{
    /// <summary>Provider id.</summary>
    public const string ProviderId = "voyage";

    /// <summary>Default API origin.</summary>
    public const string DefaultBaseUrl = "https://api.voyageai.com/v1";

    private readonly ProviderHttp _http;

    /// <summary>Creates a provider.</summary>
    public VoyageProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
        : base(Prepare(options), httpClient)
    {
        _http = new ProviderHttp(httpClient ?? throw new ArgumentNullException(nameof(httpClient)));
    }

    /// <summary>Creates a provider.</summary>
    public static new VoyageProvider Create(
        OpenAICompatibleOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new VoyageProvider(client, options);
    }

    /// <inheritdoc />
    public override ILanguageModel LanguageModel(string modelId)
    {
        throw new AiSdkException(
            "Provider 'voyage' does not support language model '" + modelId + "'."
        );
    }

    /// <inheritdoc />
    public override IImageModel ImageModel(string modelId)
    {
        throw new AiSdkException(
            "Provider 'voyage' does not support image model '" + modelId + "'."
        );
    }

    /// <inheritdoc />
    public override IEmbeddingModel EmbeddingModel(string modelId)
    {
        return new VoyageEmbeddingModel(this, modelId);
    }

    /// <inheritdoc />
    public override IRerankingModel RerankingModel(string modelId)
    {
        return new VoyageRerankingModel(this, modelId);
    }

    private static OpenAICompatibleOptions Prepare(OpenAICompatibleOptions? options)
    {
        options = options?.Copy() ?? new OpenAICompatibleOptions();
        options.ProviderName = ProviderId;
        options.BaseUrl =
            string.IsNullOrEmpty(options.BaseUrl) || options.BaseUrl == "https://api.openai.com/v1"
                ? DefaultBaseUrl
                : options.BaseUrl;
        options.ApiKeyEnvironmentVariable = "VOYAGE_API_KEY";
        options.SupportsEmbeddings = false;
        options.SupportsImages = false;
        options.ApiKeyStyle = ApiKeyStyle.Bearer;
        options.UserAgent = ProviderExchange.UserAgent("voyage");
        return options;
    }

    /// <summary>Voyage embedding model.</summary>
    public sealed class VoyageEmbeddingModel : IEmbeddingModel
    {
        private readonly VoyageProvider _provider;

        /// <summary>Creates an embedding model.</summary>
        public VoyageEmbeddingModel(VoyageProvider provider, string modelId)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            ModelId = modelId ?? string.Empty;
        }

        /// <summary>Maximum values in one call.</summary>
        public int MaxEmbeddingsPerCall
        {
            get { return 128; }
        }

        /// <inheritdoc />
        public string SpecificationVersion
        {
            get { return "V4"; }
        }

        /// <inheritdoc />
        public string Provider
        {
            get { return "voyage.embedding"; }
        }

        /// <inheritdoc />
        public string ModelId { get; }

        /// <inheritdoc />
        public async Task<EmbeddingResult> DoEmbedAsync(
            IReadOnlyList<string> values,
            IReadOnlyDictionary<string, JsonElement>? providerOptions,
            CancellationToken cancellationToken,
            int? dimensions = null,
            IReadOnlyDictionary<string, string?>? headers = null
        )
        {
            var request = new VoyageEmbeddingRequest(values)
            {
                OutputDimension = dimensions,
                Headers = ProviderExchange.ToRequestHeaders(headers),
            };
            ApplyEmbeddingOptions(request, providerOptions);
            var result = await EmbedAsync(request, cancellationToken).ConfigureAwait(false);
            return new EmbeddingResult(result.Embeddings, result.Tokens);
        }

        // Maps to voyageEmbeddingModelOptions.
        private static void ApplyEmbeddingOptions(
            VoyageEmbeddingRequest request,
            IReadOnlyDictionary<string, JsonElement>? providerOptions
        )
        {
            if (
                providerOptions is null
                || !providerOptions.TryGetValue("voyage", out var options)
                || options.ValueKind == JsonValueKind.Null
            )
            {
                return;
            }

            if (options.ValueKind != JsonValueKind.Object)
            {
                throw InvalidOptions(options, "expected an object");
            }

            if (
                options.TryGetProperty("inputType", out var inputType)
                && inputType.ValueKind != JsonValueKind.Null
            )
            {
                request.InputType = ReadOneOf(options, inputType, "inputType", "query", "document");
            }

            if (options.TryGetProperty("truncation", out var truncation))
            {
                request.Truncation = truncation.ValueKind
                    is JsonValueKind.True
                        or JsonValueKind.False
                    ? truncation.GetBoolean()
                    : throw InvalidOptions(options, "truncation must be a boolean");
            }

            if (options.TryGetProperty("outputDimension", out var width))
            {
                request.OutputDimension =
                    width.ValueKind == JsonValueKind.Number && width.TryGetInt32(out var parsed)
                        ? parsed
                        : throw InvalidOptions(options, "outputDimension must be an integer");
            }

            if (options.TryGetProperty("outputDtype", out var dtype))
            {
                request.OutputDtype = ReadOneOf(
                    options,
                    dtype,
                    "outputDtype",
                    "float",
                    "int8",
                    "uint8",
                    "binary",
                    "ubinary"
                );
            }
        }

        private static string ReadOneOf(
            JsonElement options,
            JsonElement value,
            string name,
            params string[] allowed
        ) =>
            value.ValueKind == JsonValueKind.String && allowed.Contains(value.GetStringValue())
                ? value.GetStringValue()!
                : throw InvalidOptions(options, name + " has an unsupported value");

        private static InvalidArgumentError InvalidOptions(JsonElement options, string detail) =>
            new(
                "providerOptions",
                options.GetRawText(),
                "Invalid voyage provider options: " + detail + "."
            );

        /// <summary>Embeds values and returns usage plus the raw response.</summary>
        public async Task<VoyageEmbeddingResult> EmbedAsync(
            VoyageEmbeddingRequest request,
            CancellationToken cancellationToken
        )
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (request.Values.Count > MaxEmbeddingsPerCall)
            {
                throw new AiSdkException(
                    "Too many embedding values for one Voyage call. The maximum is "
                        + MaxEmbeddingsPerCall.ToString()
                        + "."
                );
            }

            var input = new JsonArray();
            foreach (var value in request.Values)
            {
                input.Add(value);
            }

            var body = new JsonObject { ["input"] = input, ["model"] = ModelId };
            if (request.InputType != null)
            {
                body["input_type"] = request.InputType;
            }

            if (request.OutputDimension is { } dimension)
            {
                body["output_dimension"] = dimension;
            }

            if (request.Truncation is { } truncation)
            {
                body["truncation"] = truncation;
            }

            if (request.OutputDtype != null)
            {
                body["output_dtype"] = request.OutputDtype;
            }

            var headers = ProviderExchange.Merge(
                await _provider.CreateHeadersAsync(cancellationToken).ConfigureAwait(false),
                request.Headers
            );
            ProviderExchange.AddUserAgent(headers, "voyage");
            var response = await PostToApi
                .PostJsonToApiAsync(
                    ApiKeys.Combine(_provider.Options.BaseUrl, "/embeddings").ToString(),
                    body,
                    ResponseHandlers.CreateSchemaResponseHandler(ParseEmbeddingResponse),
                    VoyageError.VoyageFailedResponseHandler,
                    headers,
                    cancellationToken,
                    _provider._http.ToFetchFunction()
                )
                .ConfigureAwait(false);
            {
                var root = response.RawValue;
                var vectors = new List<float[]>();
                var indexed = new List<KeyValuePair<int, float[]>>();
                if (
                    root.TryGetProperty("data", out var data)
                    && data.ValueKind == JsonValueKind.Array
                )
                {
                    var position = 0;
                    foreach (var item in data.EnumerateArray())
                    {
                        var index =
                            item.TryGetProperty("index", out var indexValue)
                            && indexValue.TryGetInt32(out var parsed)
                                ? parsed
                                : position;
                        indexed.Add(
                            new KeyValuePair<int, float[]>(
                                index,
                                ReadVector(item.GetProperty("embedding"))
                            )
                        );
                        position++;
                    }

                    indexed.Sort(
                        delegate(KeyValuePair<int, float[]> left, KeyValuePair<int, float[]> right)
                        {
                            return left.Key.CompareTo(right.Key);
                        }
                    );
                    foreach (var pair in indexed)
                    {
                        vectors.Add(pair.Value);
                    }
                }

                var tokens = 0d;
                if (
                    root.TryGetProperty("usage", out var usage)
                    && usage.ValueKind == JsonValueKind.Object
                    && usage.TryGetProperty("total_tokens", out var total)
                    && total.TryGetDouble(out var count)
                )
                {
                    tokens = count;
                }

                return new VoyageEmbeddingResult(
                    vectors,
                    tokens,
                    response.ResponseHeaders,
                    root.Clone()
                );
            }
        }

        // Maps to voyageEmbeddingResponseSchema.
        private static bool ParseEmbeddingResponse(JsonElement value)
        {
            ZodFields.Object(value, "response");
            ZodFields.Array(value, "data", static (item, name) =>
            {
                ZodFields.Object(item, name);
                ZodFields.Array(item, "embedding", ZodFields.NumberItem);
                ZodFields.Number(item, "index");
            });
            ZodFields.String(value, "model");
            if (ZodFields.NullishObject(value, "usage") is { } usage)
            {
                ZodFields.Number(usage, "total_tokens");
            }

            return true;
        }

        private static float[] ReadVector(JsonElement embedding)
        {
            var vector = new float[embedding.GetArrayLength()];
            var index = 0;
            foreach (var number in embedding.EnumerateArray())
            {
                vector[index++] = number.GetSingle();
            }

            return vector;
        }
    }

    /// <summary>Voyage reranking model.</summary>
    public sealed class VoyageRerankingModel : IRerankingModel, Operations.IRerankCaller
    {
        private readonly VoyageProvider _provider;

        /// <summary>Creates a reranking model.</summary>
        public VoyageRerankingModel(VoyageProvider provider, string modelId)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            ModelId = modelId ?? string.Empty;
        }

        /// <inheritdoc />
        public string Provider
        {
            get { return "voyage.reranking"; }
        }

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
            var (returnDocuments, truncation) = ParseRerankingOptions(providerOptions);
            var result = await RerankAsync(
                    new VoyageRerankRequest
                    {
                        Query = query,
                        TextDocuments = documents,
                        TopK = topN,
                        ReturnDocuments = returnDocuments,
                        Truncation = truncation,
                        Headers = ProviderExchange.ToRequestHeaders(headers),
                    },
                    cancellationToken
                )
                .ConfigureAwait(false);
            return new RerankResult(result.Ranking);
        }

        /// <summary>
        /// Reranks text or object documents through the full model call. Object documents are stringified and
        /// produce a compatibility warning. The response carries the raw body and headers.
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

            var (returnDocuments, truncation) = ParseRerankingOptions(providerOptions);
            var request = new VoyageRerankRequest
            {
                Query = call.Query,
                TopK = call.TopN,
                ReturnDocuments = returnDocuments,
                Truncation = truncation,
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
                response: new Operations.ProviderResponse(result.Headers, result.Body)
            );
        }

        // Maps to voyageRerankingResponseSchema.
        private static bool ParseRerankingResponse(JsonElement value)
        {
            ZodFields.Object(value, "response");
            ZodFields.Array(value, "data", static (item, name) =>
            {
                ZodFields.Object(item, name);
                ZodFields.Number(item, "index");
                ZodFields.Number(item, "relevance_score");
            });
            return true;
        }

        // Maps to voyageRerankingModelOptionsSchema: { returnDocuments?: boolean, truncation?: boolean }.
        private static (bool? ReturnDocuments, bool? Truncation) ParseRerankingOptions(
            IReadOnlyDictionary<string, JsonElement>? providerOptions
        )
        {
            if (
                providerOptions is null
                || !providerOptions.TryGetValue("voyage", out var options)
                || options.ValueKind == JsonValueKind.Null
            )
            {
                return (null, null);
            }

            if (options.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidArgumentError(
                    "providerOptions",
                    options.GetRawText(),
                    "Invalid voyage provider options: expected an object."
                );
            }

            return (ReadBoolean(options, "returnDocuments"), ReadBoolean(options, "truncation"));
        }

        private static bool? ReadBoolean(JsonElement options, string name)
        {
            if (!options.TryGetProperty(name, out var value))
            {
                return null;
            }

            if (value.ValueKind is JsonValueKind.True or JsonValueKind.False)
            {
                return value.GetBoolean();
            }

            throw new InvalidArgumentError(
                "providerOptions",
                options.GetRawText(),
                $"Invalid voyage provider options: {name} must be a boolean."
            );
        }

        /// <summary>Reranks text or JSON documents.</summary>
        public async Task<VoyageRerankResult> RerankAsync(
            VoyageRerankRequest request,
            CancellationToken cancellationToken
        )
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var warnings = new List<VoyageWarning>();
            var documents = new JsonArray();
            if (request.ObjectDocuments != null)
            {
                warnings.Add(
                    new VoyageWarning(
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
                ["query"] = request.Query,
                ["documents"] = documents,
                ["model"] = ModelId,
            };
            if (request.TopK is { } top)
            {
                body["top_k"] = top;
            }

            if (request.ReturnDocuments is { } returnDocuments)
            {
                body["return_documents"] = returnDocuments;
            }

            if (request.Truncation is { } truncation)
            {
                body["truncation"] = truncation;
            }

            var headers = ProviderExchange.Merge(
                await _provider.CreateHeadersAsync(cancellationToken).ConfigureAwait(false),
                request.Headers
            );
            ProviderExchange.AddUserAgent(headers, "voyage");
            var response = await PostToApi
                .PostJsonToApiAsync(
                    ApiKeys.Combine(_provider.Options.BaseUrl, "/rerank").ToString(),
                    body,
                    ResponseHandlers.CreateSchemaResponseHandler(ParseRerankingResponse),
                    VoyageError.VoyageFailedResponseHandler,
                    headers,
                    cancellationToken,
                    _provider._http.ToFetchFunction()
                )
                .ConfigureAwait(false);
            {
                var root = response.RawValue;
                var ranking = new List<RerankItem>();
                if (
                    root.TryGetProperty("data", out var data)
                    && data.ValueKind == JsonValueKind.Array
                )
                {
                    foreach (var item in data.EnumerateArray())
                    {
                        var score = item.TryGetProperty("relevance_score", out var relevance)
                            ? relevance.GetDouble()
                            : 0;
                        ranking.Add(new RerankItem(item.GetProperty("index").GetInt32(), score));
                    }
                }

                return new VoyageRerankResult(
                    ranking,
                    warnings,
                    response.ResponseHeaders,
                    root.Clone()
                );
            }
        }
    }
}

/// <summary>Registers Voyage.</summary>
public static class VoyageServiceCollectionExtensions
{
    /// <summary>Adds the provider.</summary>
    public static IServiceCollection AddVoyage(
        this IServiceCollection services,
        Action<OpenAICompatibleOptions>? configure = null
    )
    {
        services.AddHttpClient(VoyageProvider.ProviderId);
        services.AddSingleton(sp =>
        {
            var options = new OpenAICompatibleOptions();
            configure?.Invoke(options);
            return new VoyageProvider(
                sp.GetRequiredService<IHttpClientFactory>().CreateClient(VoyageProvider.ProviderId),
                options
            );
        });
        return services;
    }
}
