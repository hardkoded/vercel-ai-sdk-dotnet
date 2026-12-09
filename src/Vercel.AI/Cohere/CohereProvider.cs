// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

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
public sealed class CohereEmbeddingModel : IEmbeddingModel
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
    public async Task<EmbeddingResult> DoEmbedAsync(
        IReadOnlyList<string> values,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        CancellationToken cancellationToken,
        int? dimensions = null,
        IReadOnlyDictionary<string, string?>? headers = null
    )
    {
        var embeddingType = EmbeddingType(providerOptions);
        var texts = new JsonArray();
        foreach (var value in values)
        {
            texts.Add(value);
        }

        var body = new JsonObject
        {
            ["model"] = ModelId,
            ["texts"] = texts,
            ["embedding_types"] = new JsonArray(embeddingType),
            ["input_type"] = Option(providerOptions, "inputType")?.GetString() ?? "search_query",
        };
        if (Option(providerOptions, "truncate") is { } truncate)
        {
            body["truncate"] = truncate.GetString();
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
        var responseBody = response.RawValue.GetRawText();
        var root = response.RawValue;
        if (
            !root.TryGetProperty("embeddings", out var embeddings)
            || embeddings.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array)
        )
        {
            throw new ApiException("Invalid JSON response", 200, responseBody);
        }

        var vectorsElement = embeddings;
        var found =
            embeddings.ValueKind == JsonValueKind.Object
                ? embeddings.TryGetProperty(embeddingType, out vectorsElement)
                : embeddingType == "float";
        if (!found)
        {
            throw new ApiException("Invalid JSON response", 200, responseBody);
        }

        // Integer and packed binary formats are returned as-is, not scaled or unpacked.
        var vectors = new List<float[]>();
        foreach (var embedding in vectorsElement.EnumerateArray())
        {
            var vector = new float[embedding.GetArrayLength()];
            var index = 0;
            foreach (var number in embedding.EnumerateArray())
            {
                if (number.ValueKind != JsonValueKind.Number)
                {
                    throw new ApiException("Invalid JSON response", 200, responseBody);
                }

                vector[index++] = number.GetSingle();
            }

            vectors.Add(vector);
        }

        int? tokens =
            root.TryGetProperty("meta", out var meta)
            && meta.TryGetProperty("billed_units", out var billed)
            && billed.TryGetProperty("input_tokens", out var inputTokens)
                ? inputTokens.GetInt32()
                : null;
        return new EmbeddingResult(
            vectors,
            tokens,
            response: new EmbeddingResponseInfo(response.ResponseHeaders, responseBody)
        );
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

        var type = value.ValueKind == JsonValueKind.String ? value.GetString() : null;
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
public sealed class CohereRerankingModel : IRerankingModel
{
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
        return new RerankResult(result.Ranking);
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
                documents.Add(document.ToJsonString());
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
            var root = response.RawValue;
            var ranking = new List<RerankItem>();
            var relevantSpansMetadata = new JsonArray();
            if (
                root.TryGetProperty("results", out var results)
                && results.ValueKind == JsonValueKind.Array
            )
            {
                foreach (var item in results.EnumerateArray())
                {
                    var score = item.TryGetProperty("relevance_score", out var relevance)
                        ? relevance.GetDouble()
                        : 0;
                    var index = item.GetProperty("index").GetInt32();
                    ranking.Add(new RerankItem(index, score));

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
                                    ["start"] = span.GetProperty("start").GetInt32(),
                                    ["end"] = span.GetProperty("end").GetInt32(),
                                    ["score"] = span.GetProperty("score").GetDouble(),
                                }
                            );
                        }
                    }

                    relevantSpansMetadata.Add(
                        new JsonObject { ["index"] = index, ["spans"] = spans }
                    );
                }
            }

            var id =
                root.TryGetProperty("id", out var idValue)
                && idValue.ValueKind == JsonValueKind.String
                    ? idValue.GetString()
                    : null;
            JsonElement? providerMetadata = null;
            if (request.RelevantSpans is not null)
            {
                providerMetadata = JsonSerializer.SerializeToElement(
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

    /// <summary>Always null. The raw payload is <see cref="CohereRerankResponse.Body"/>.</summary>
    public JsonElement? ProviderMetadata { get; }

    /// <summary>Response id, headers, and body.</summary>
    public CohereRerankResponse Response { get; }
}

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
