// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;
using ImageModelFile = Vercel.AI.Operations.ImageModelFile;

namespace Vercel.AI.OpenAICompatible;

/// <summary>Provider that speaks the OpenAI Chat Completions, embeddings, and images APIs.</summary>
public class OpenAICompatibleProvider : ProviderBase
{
    private readonly HttpClient _httpClient;

    /// <summary>Creates a provider. The caller owns <paramref name="httpClient"/>.</summary>
    public OpenAICompatibleProvider(OpenAICompatibleOptions options, HttpClient httpClient)
        : base(options?.ProviderName ?? throw new ArgumentNullException(nameof(options)))
    {
        Options = options;
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        Http = new ProviderHttp(httpClient);
    }

    /// <summary>Options used to build requests.</summary>
    public OpenAICompatibleOptions Options { get; }

    /// <summary>HTTP helper used by the models.</summary>
    public ProviderHttp Http { get; }

    internal HttpClient SharedHttpClient => _httpClient;

    /// <inheritdoc />
    public override ILanguageModel LanguageModel(string modelId)
    {
        return CreateChatModel(modelId);
    }

    /// <summary>Creates a chat model. Providers override this when support differs by model id.</summary>
    public virtual OpenAICompatibleLanguageModel CreateChatModel(string modelId)
    {
        return new OpenAICompatibleLanguageModel(this, modelId);
    }

    /// <summary>Creates a legacy Completions model.</summary>
    public virtual OpenAICompatibleCompletionLanguageModel CompletionModel(string modelId)
    {
        return new OpenAICompatibleCompletionLanguageModel(this, modelId);
    }

    /// <inheritdoc />
    public override IEmbeddingModel EmbeddingModel(string modelId)
    {
        if (!Options.SupportsEmbeddings)
        {
            return base.EmbeddingModel(modelId);
        }

        return new OpenAICompatibleEmbeddingModel(this, modelId);
    }

    /// <inheritdoc />
    public override IImageModel ImageModel(string modelId)
    {
        if (!Options.SupportsImages)
        {
            return base.ImageModel(modelId);
        }

        return new OpenAICompatibleImageModel(this, modelId);
    }

    /// <summary>Creates a provider with an <see cref="HttpClient"/> that uses <paramref name="handler"/>.</summary>
    public static OpenAICompatibleProvider Create(
        OpenAICompatibleOptions options,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        if (handler is not null)
        {
            // The configured transport also serves untrusted downloads: upstream uses `downloadFetch ?? config.fetch`.
            options = options.Copy();
            options.DownloadHttpClient ??= client;
        }

        return new OpenAICompatibleProvider(options, client);
    }

    /// <summary>Resolves the API key and builds request headers.</summary>
    public Task<Dictionary<string, string?>> CreateHeadersAsync(
        CancellationToken cancellationToken = default
    )
    {
        return CreateHeadersAsync(null, cancellationToken);
    }

    /// <summary>
    /// Resolves the API key for this request and builds headers. <paramref name="callHeaders"/> override them.
    /// </summary>
    public async Task<Dictionary<string, string?>> CreateHeadersAsync(
        IReadOnlyDictionary<string, string?>? callHeaders,
        CancellationToken cancellationToken = default
    )
    {
        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        var key = await ResolveApiKeyAsync(cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrEmpty(key))
        {
            switch (Options.ApiKeyStyle)
            {
                case ApiKeyStyle.Bearer:
                    headers["Authorization"] = "Bearer " + key;
                    break;
                case ApiKeyStyle.Token:
                    headers["Authorization"] = "Token " + key;
                    break;
                case ApiKeyStyle.Key:
                    headers["Authorization"] = "Key " + key;
                    break;
                case ApiKeyStyle.RawAuthorization:
                    headers["Authorization"] = key;
                    break;
                case ApiKeyStyle.ApiKeyHeader:
                case ApiKeyStyle.CustomHeader:
                    headers[Options.ApiKeyHeaderName] = key;
                    break;
            }
        }

        foreach (var pair in Options.Headers)
        {
            headers[pair.Key] = pair.Value;
        }

        var suffix = string.IsNullOrEmpty(Options.UserAgent)
            ? "ai-sdk-openai-compatible/" + Operations.AiSdkVersion.Version
            : Options.UserAgent!;
        headers.TryGetValue("User-Agent", out var current);
        if (string.IsNullOrEmpty(current))
        {
            headers["User-Agent"] = suffix;
        }
        else if (current!.IndexOf(suffix, StringComparison.Ordinal) < 0)
        {
            headers["User-Agent"] = current + " " + suffix;
        }

        if (callHeaders != null)
        {
            foreach (var pair in callHeaders)
            {
                if (pair.Value != null)
                {
                    headers[pair.Key] = pair.Value;
                }
            }
        }

        return headers;
    }

    /// <summary>
    /// Builds the headers for a workflow boundary (<c>[WORKFLOW_SERIALIZE]</c>). Upstream resolves with
    /// <c>resolveWith</c>, which keeps a synchronous credential synchronous. A credential that resolves
    /// asynchronously cannot cross the boundary, so this throws for it.
    /// </summary>
    public Dictionary<string, string?> CreateHeadersForSerialization()
    {
        var task = CreateHeadersAsync(CancellationToken.None);
        if (!task.IsCompleted)
        {
            throw new AiSdkException(
                "An asynchronous API key cannot be serialized. Use a value or a synchronous callback."
            );
        }

        return task.GetAwaiter().GetResult();
    }

    /// <summary>Resolves the API key. A missing key is omitted unless <see cref="OpenAICompatibleOptions.RequireApiKey"/> is set.</summary>
    protected virtual async Task<string?> ResolveApiKeyAsync(CancellationToken cancellationToken)
    {
        var apiKey = Options.ApiKey is null
            ? null
            : await Options.ApiKey.ResolveAsync(cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            return apiKey;
        }

        var fromEnvironment = Environment.GetEnvironmentVariable(Options.ApiKeyEnvironmentVariable);
        if (!string.IsNullOrWhiteSpace(fromEnvironment))
        {
            return fromEnvironment;
        }

        if (Options.AdditionalApiKeyEnvironmentVariables != null)
        {
            foreach (var name in Options.AdditionalApiKeyEnvironmentVariables)
            {
                var value = Environment.GetEnvironmentVariable(name);
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }
        }

        if (Options.RequireApiKey)
        {
            throw new LoadAPIKeyError(
                Options.ApiKeyDescription is { } description
                    ? description
                        + " API key is missing. Pass it using the 'apiKey' parameter or the "
                        + Options.ApiKeyEnvironmentVariable
                        + " environment variable."
                    : "API key is required. Pass it explicitly or set the "
                        + Options.ApiKeyEnvironmentVariable
                        + " environment variable."
            );
        }

        return null;
    }

    /// <summary>Posts JSON and rewrites the provider error message when one is available.</summary>
    public async Task<ProviderTextResponse> PostJsonAsync(
        Uri uri,
        string json,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await Http.SendJsonStringAsync(
                    HttpMethod.Post,
                    uri,
                    json,
                    headers,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        catch (ApiException exception)
        {
            var message = Options.SelectErrorMessage?.Invoke(exception.ResponseBody)
                ?? OpenAICompatibleChat.ReadErrorMessage(exception.ResponseBody);
            if (string.IsNullOrEmpty(message) || message == exception.Message)
            {
                throw OpenAICompatibleChat.WithErrorData(exception, exception.ResponseBody);
            }

            throw OpenAICompatibleChat.WithMessage(exception, message!);
        }
    }

    /// <summary>
    /// <see cref="PostJsonAsync(Uri, string, IReadOnlyDictionary{string, string?}?, CancellationToken)"/> for a model whose
    /// upstream class passes its own <c>failedResponseHandler</c> to <c>postJsonToApi</c>.
    /// </summary>
    internal async Task<ProviderTextResponse> PostJsonAsync(
        Uri uri,
        string json,
        IReadOnlyDictionary<string, string?>? headers,
        ResponseHandler<Exception> failedResponseHandler,
        CancellationToken cancellationToken
    )
    {
        return await Http.WithFailedResponseHandler(failedResponseHandler)
            .SendJsonStringAsync(HttpMethod.Post, uri, json, headers, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>Posts JSON and opens an SSE response. The caller disposes the result.</summary>
    public Task<OpenAICompatibleSseResponse> PostSseAsync(
        Uri uri,
        string json,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    )
    {
        return PostSseAsync(uri, json, headers, null, cancellationToken);
    }

    internal async Task<OpenAICompatibleSseResponse> PostSseAsync(
        Uri uri,
        string json,
        IReadOnlyDictionary<string, string?>? headers,
        ResponseHandler<Exception>? failedResponseHandler,
        CancellationToken cancellationToken
    )
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, uri)
        {
            Content = ProviderHttp.CreateStringContent(json ?? string.Empty),
        };
        ApplyHeaders(request, headers);
        HttpResponseMessage response;
        try
        {
            response = await _httpClient
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException exception)
            when (cancellationToken.IsCancellationRequested)
        {
            throw new ApiUserAbortException(exception, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            throw new ApiConnectionException("The connection to the provider failed.", exception);
        }

        if (!response.IsSuccessStatusCode && failedResponseHandler is not null)
        {
            using (response)
            {
                throw await failedResponseHandler(
                        response,
                        uri.ToString(),
                        RequestBodies.FromJson(json),
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }
        }

        if (!response.IsSuccessStatusCode)
        {
            string body;
            try
            {
                body = await CancellableReads
                    .ReadAsStringAsync(response.Content, cancellationToken)
                    .ConfigureAwait(false);
            }
            finally
            {
                response.Dispose();
            }

            var error = ProviderHttp.MapStatus((int)response.StatusCode, body);
            error.SetRequestBodyValues(RequestBodies.FromJson(json));
            var message = Options.SelectErrorMessage?.Invoke(body)
                ?? OpenAICompatibleChat.ReadErrorMessage(body);
            if (!string.IsNullOrEmpty(message) && message != error.Message)
            {
                throw OpenAICompatibleChat.WithMessage(error, message!);
            }

            throw OpenAICompatibleChat.WithErrorData(error, body);
        }

        try
        {
            ProviderHttp.ThrowIfNullBody(response, uri.ToString(), () =>
                RequestBodies.FromJson(json)
            );
        }
        catch
        {
            response.Dispose();
            throw;
        }

        return new OpenAICompatibleSseResponse(response);
    }

    /// <summary>Posts multipart form data and rewrites the provider error message when one is available.</summary>
    public async Task<ProviderTextResponse> PostMultipartAsync(
        Uri uri,
        MultipartFormDataContent content,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    )
    {
        var bodyValues = await RequestBodies.CaptureAsync(content).ConfigureAwait(false);
        using var request = new HttpRequestMessage(HttpMethod.Post, uri) { Content = content };
        ApplyHeaders(request, headers);
        return await ReadTextAsync(request, bodyValues, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads raw bytes.</summary>
    public Task<OpenAICompatibleBinaryResponse> GetBinaryAsync(
        Uri uri,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    )
    {
        var request = new HttpRequestMessage(HttpMethod.Get, uri);
        ApplyHeaders(request, headers);
        return ReadBinaryAsync(
            request,
            static () => RequestBodies.FromJson(null),
            cancellationToken
        );
    }

    /// <summary>Posts JSON and returns the raw response bytes.</summary>
    public async Task<OpenAICompatibleBinaryResponse> PostBinaryAsync(
        Uri uri,
        string json,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    )
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, uri)
        {
            Content = ProviderHttp.CreateStringContent(json ?? string.Empty),
        };
        ApplyHeaders(request, headers);
        return await ReadBinaryAsync(request, () => RequestBodies.FromJson(json), cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task<OpenAICompatibleBinaryResponse> ReadBinaryAsync(
        HttpRequestMessage request,
        Func<object?> bodyValues,
        CancellationToken cancellationToken
    )
    {
        using var ownedRequest = request;
        HttpResponseMessage response;
        try
        {
            response = await _httpClient
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException exception)
            when (cancellationToken.IsCancellationRequested)
        {
            throw new ApiUserAbortException(exception, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            throw new ApiConnectionException("The connection to the provider failed.", exception);
        }

        byte[] bytes;
        IReadOnlyDictionary<string, string> copied;
        int status;
        bool success;
        bool hasNullBody;
        try
        {
            hasNullBody = ResponseHandlers.HasNullBody(response);
            bytes = await CancellableReads
                .ReadAsByteArrayAsync(response.Content, cancellationToken)
                .ConfigureAwait(false);
            copied = CopyHeaders(response);
            status = (int)response.StatusCode;
            success = response.IsSuccessStatusCode;
        }
        finally
        {
            response.Dispose();
        }

        if (!success)
        {
            var body = Encoding.UTF8.GetString(bytes);
            var error = ProviderHttp.MapStatus(status, body);
            error.SetRequestBodyValues(bodyValues());
            var message = Options.SelectErrorMessage?.Invoke(body)
                ?? OpenAICompatibleChat.ReadErrorMessage(body);
            if (!string.IsNullOrEmpty(message) && message != error.Message)
            {
                throw OpenAICompatibleChat.WithMessage(error, message!);
            }

            throw error;
        }

        return new OpenAICompatibleBinaryResponse(bytes, copied, status)
        {
            HasNullBody = hasNullBody,
            RequestBodyValues = bodyValues,
        };
    }

    private async Task<ProviderTextResponse> ReadTextAsync(
        HttpRequestMessage request,
        Func<object?> bodyValues,
        CancellationToken cancellationToken
    )
    {
        using var ownedRequest = request;
        HttpResponseMessage response;
        try
        {
            response = await _httpClient
                .SendAsync(request, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException exception)
            when (cancellationToken.IsCancellationRequested)
        {
            throw new ApiUserAbortException(exception, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            throw new ApiConnectionException("The connection to the provider failed.", exception);
        }

        string body;
        IReadOnlyDictionary<string, string> copied;
        int status;
        bool success;
        try
        {
            body = await CancellableReads
                .ReadAsStringAsync(response.Content, cancellationToken)
                .ConfigureAwait(false);
            copied = CopyHeaders(response);
            status = (int)response.StatusCode;
            success = response.IsSuccessStatusCode;
        }
        finally
        {
            response.Dispose();
        }

        if (!success)
        {
            var error = ProviderHttp.MapStatus(status, body);
            error.SetRequestBodyValues(bodyValues());
            var message = Options.SelectErrorMessage?.Invoke(body)
                ?? OpenAICompatibleChat.ReadErrorMessage(body);
            if (!string.IsNullOrEmpty(message) && message != error.Message)
            {
                throw OpenAICompatibleChat.WithMessage(error, message!);
            }

            throw error;
        }

        return new ProviderTextResponse(body, copied)
        {
            StatusCode = status,
            Url = ownedRequest.RequestUri?.ToString() ?? string.Empty,
            RequestBodyValues = bodyValues,
        };
    }

    /// <summary>
    /// Azure URL for <paramref name="path"/>. Uses <c>{baseUrl}/deployments/{modelId}{path}</c> when
    /// <see cref="OpenAICompatibleOptions.AzureUseDeploymentBasedUrls"/> is set. A custom gateway or a complete
    /// <c>/openai/v1</c> URL is used as is, and any other URL gets <c>/v1{path}</c>. Maps to <c>url</c> in <c>createAzure</c>.
    /// </summary>
    internal Uri AzureUri(string path, string modelId)
    {
        var info = Azure.AzureOpenAIProvider.GetAzureOpenAIBaseURLInfo(Options.BaseUrl);
        var prefix = Options.BaseUrl.TrimEnd('/');
        string full;
        if (Options.AzureUseDeploymentBasedUrls)
        {
            full = prefix + "/deployments/" + Uri.EscapeDataString(modelId) + "/" + path;
        }
        else if (!info.IsAzureOpenAI || info.IsVersioned)
        {
            full = prefix + "/" + path;
        }
        else
        {
            full = prefix + "/v1/" + path;
        }

        if (
            Options.AzureUseDeploymentBasedUrls
            || (info.IsAzureOpenAI && !info.IsVersioned && !info.IsFoundryProject)
        )
        {
            full += "?api-version=" + Uri.EscapeDataString(Options.AzureApiVersion!);
        }

        return WithQuery(new Uri(full, UriKind.Absolute));
    }

    /// <summary>Chat Completions URL for a model. Azure deployment routes include the model id.</summary>
    public Uri ChatUri(string modelId)
    {
        if (Options.AzureApiVersion is not null)
        {
            return AzureUri("chat/completions", modelId);
        }

        return WithQuery(ApiKeys.Combine(Options.BaseUrl, Options.ChatCompletionsPath));
    }

    /// <summary>Completions URL.</summary>
    public Uri CompletionsUri(string modelId)
    {
        if (Options.AzureApiVersion is not null)
        {
            return AzureUri("completions", modelId);
        }

        return WithQuery(ApiKeys.Combine(Options.BaseUrl, Options.CompletionsPath));
    }

    /// <summary>Embeddings URL.</summary>
    public Uri EmbeddingsUri(string modelId)
    {
        if (Options.AzureApiVersion is not null)
        {
            return AzureUri("embeddings", modelId);
        }

        return WithQuery(ApiKeys.Combine(Options.BaseUrl, Options.EmbeddingsPath));
    }

    /// <summary>Images URL.</summary>
    public Uri ImagesUri()
    {
        var origin = string.IsNullOrEmpty(Options.ImageBaseUrl)
            ? Options.BaseUrl
            : Options.ImageBaseUrl!;
        return WithQuery(ApiKeys.Combine(origin, Options.ImagesPath));
    }

    /// <summary>Image edits URL.</summary>
    public Uri ImagesEditsUri()
    {
        var origin = string.IsNullOrEmpty(Options.ImageBaseUrl)
            ? Options.BaseUrl
            : Options.ImageBaseUrl!;
        return WithQuery(ApiKeys.Combine(origin, "images/edits"));
    }

    /// <summary>Rerank URL.</summary>
    public Uri RerankUri()
    {
        return WithQuery(ApiKeys.Combine(Options.BaseUrl, Options.RerankPath));
    }

    internal Uri WithQuery(Uri uri)
    {
        if (Options.QueryParameters.Count == 0)
        {
            return uri;
        }

        var builder = new UriBuilder(uri);
        var query = builder.Query;
        if (query.StartsWith("?", StringComparison.Ordinal))
        {
            query = query.Substring(1);
        }

        var parts = new List<string>();
        if (query.Length > 0)
        {
            parts.Add(query);
        }

        foreach (var pair in Options.QueryParameters)
        {
            parts.Add(Uri.EscapeDataString(pair.Key) + "=" + Uri.EscapeDataString(pair.Value));
        }

        builder.Query = string.Join("&", parts);
        return builder.Uri;
    }

    private static void ApplyHeaders(
        HttpRequestMessage request,
        IReadOnlyDictionary<string, string?>? headers
    )
    {
        if (headers == null)
        {
            return;
        }

        foreach (var pair in headers)
        {
            if (
                string.IsNullOrEmpty(pair.Value)
                || pair.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)
            )
            {
                continue;
            }

            if (pair.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
            {
                var value = pair.Value!;
                var space = value.IndexOf(' ');
                if (space > 0)
                {
                    request.Headers.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue(
                            value.Substring(0, space),
                            value.Substring(space + 1)
                        );
                }
                else
                {
                    request.Headers.TryAddWithoutValidation("Authorization", value);
                }

                continue;
            }

            request.Headers.TryAddWithoutValidation(pair.Key, pair.Value);
        }
    }

    private static Dictionary<string, string> CopyHeaders(HttpResponseMessage response)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in response.Headers)
        {
            headers[header.Key] = string.Join(",", header.Value);
        }

        if (response.Content != null)
        {
            foreach (var header in response.Content.Headers)
            {
                headers[header.Key] = string.Join(",", header.Value);
            }
        }

        return headers;
    }
}

/// <summary>OpenAI-compatible embeddings model.</summary>
public sealed class OpenAICompatibleEmbeddingModel : IEmbeddingModel
{
    private readonly OpenAICompatibleProvider _provider;

    /// <summary>Creates an embedding model.</summary>
    public OpenAICompatibleEmbeddingModel(OpenAICompatibleProvider provider, string modelId)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        MaxEmbeddingsPerCall = provider.Options.MaxEmbeddingsPerCall;
    }

    /// <inheritdoc />
    public string SpecificationVersion => "V4";

    /// <inheritdoc />
    public string Provider =>
        OpenAICompatibleChat.Qualify(_provider.Options.ProviderName, "embedding");

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>Maximum inputs accepted by one request.</summary>
    public int MaxEmbeddingsPerCall { get; set; }

    /// <summary>Maximum combined UTF-8 input bytes of one request. Null means the provider sets no limit.</summary>
    public int? MaxInputBytesPerCall { get; set; }

    /// <summary>When set, the embedding call uses this URL instead of the provider embeddings route.</summary>
    public Uri? Endpoint { get; set; }

    /// <inheritdoc />
    public Task<EmbeddingResult> DoEmbedAsync(
        IReadOnlyList<string> values,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        CancellationToken cancellationToken,
        int? dimensions = null,
        IReadOnlyDictionary<string, string?>? headers = null
    )
    {
        return EmbedAsync(
            new EmbeddingCallOptions(values)
            {
                ProviderOptions = providerOptions,
                Dimensions = dimensions,
                Headers = headers,
            },
            cancellationToken
        );
    }

    /// <summary>Embeds values with per-call options. Nothing is kept on the model, so concurrent calls do not see each other.</summary>
    public Task<EmbeddingResult> DoEmbedAsync(
        EmbeddingCallOptions options,
        CancellationToken cancellationToken
    )
    {
        return EmbedAsync(
            options ?? throw new ArgumentNullException(nameof(options)),
            cancellationToken
        );
    }

    /// <summary>Embeds values, sending <paramref name="dimensions"/> and <paramref name="user"/> when they are set. A <c>dimensions</c> provider option wins over <paramref name="dimensions"/>.</summary>
    public Task<EmbeddingResult> DoEmbedAsync(
        IReadOnlyList<string> values,
        int? dimensions,
        string? user,
        CancellationToken cancellationToken
    )
    {
        return EmbedAsync(
            new EmbeddingCallOptions(values ?? Array.Empty<string>())
            {
                Dimensions = dimensions,
                User = user,
            },
            cancellationToken
        );
    }

    private async Task<EmbeddingResult> EmbedAsync(
        EmbeddingCallOptions call,
        CancellationToken cancellationToken
    )
    {
        var values = call.Values ?? Array.Empty<string>();
        var providerOptions = call.ProviderOptions;
        var dimensions = call.Dimensions;
        var user = call.User;

        var limit =
            MaxEmbeddingsPerCall > 0
                ? MaxEmbeddingsPerCall
                : _provider.Options.MaxEmbeddingsPerCall;
        if (limit > 0 && values.Count > limit)
        {
            throw new AiSdkException(
                "Too many embedding values for a single call to '"
                    + Provider
                    + "'. The maximum is "
                    + limit.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + "."
            );
        }

        var input = new JsonArray();
        foreach (var value in values)
        {
            input.Add(value);
        }

        var warnings = new List<CallWarning>();
        var fromOptions = ReadEmbeddingOptions(providerOptions, warnings);
        var body = new JsonObject
        {
            ["model"] = ModelId,
            ["input"] = input,
            ["encoding_format"] = "float",
        };
        var width = fromOptions.Dimensions ?? dimensions;
        if (width != null)
        {
            body["dimensions"] = width.Value;
        }

        var endUser = user ?? fromOptions.User;
        if (!string.IsNullOrEmpty(endUser))
        {
            body["user"] = endUser;
        }

        var response = await _provider
            .PostJsonAsync(
                Endpoint ?? _provider.EmbeddingsUri(ModelId),
                body.StringifyJson(),
                (
                    await _provider
                        .CreateHeadersAsync(call.Headers, cancellationToken)
                        .ConfigureAwait(false)
                ),
                cancellationToken
            )
            .ConfigureAwait(false);
        using var parsed = ResponseHandlers.ParseJsonResponseDocument(response);
        var vectors = new List<float[]>();
        if (
            parsed.RootElement.TryGetProperty("data", out var data)
            && data.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var item in data.EnumerateArray())
            {
                var embedding = item.GetProperty("embedding");
                var vector = new float[embedding.GetArrayLength()];
                var index = 0;
                foreach (var number in embedding.EnumerateArray())
                {
                    vector[index++] = number.GetSingle();
                }

                vectors.Add(vector);
            }
        }

        double? tokens = null;
        if (
            parsed.RootElement.TryGetProperty("usage", out var usage)
            && usage.ValueKind == JsonValueKind.Object
        )
        {
            if (
                usage.TryGetProperty("prompt_tokens", out var prompt)
                && prompt.ValueKind == JsonValueKind.Number
                && prompt.TryGetDouble(out var promptTokens)
            )
            {
                tokens = promptTokens;
            }
            else if (
                usage.TryGetProperty("total_tokens", out var total)
                && total.ValueKind == JsonValueKind.Number
                && total.TryGetDouble(out var totalTokens)
            )
            {
                tokens = totalTokens;
            }
        }

        return new EmbeddingResult(
            vectors,
            tokens,
            warnings,
            new EmbeddingResponseInfo(response.Headers, response.Body)
        );
    }

    private ProviderEmbeddingOptions ReadEmbeddingOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        List<CallWarning> warnings
    )
    {
        var rawName = OpenAICompatibleChat.BaseProviderName(Provider);
        if (OpenAICompatibleChat.HasOptions(providerOptions, "openai-compatible"))
        {
            warnings.Add(
                CallWarning.Deprecated(
                    "providerOptions key \'openai-compatible\'",
                    "Use \'openaiCompatible\' instead."
                )
            );
        }

        var camel = OpenAICompatibleChat.ToCamelCase(rawName);
        OpenAICompatibleChat.WarnIfDeprecated(rawName, providerOptions, warnings);
        int? width = null;
        string? endUser = null;
        ApplyEmbeddingOptions(providerOptions, "openai-compatible", ref width, ref endUser);
        ApplyEmbeddingOptions(providerOptions, "openaiCompatible", ref width, ref endUser);
        ApplyEmbeddingOptions(providerOptions, rawName, ref width, ref endUser);
        if (!string.Equals(camel, rawName, StringComparison.Ordinal))
        {
            ApplyEmbeddingOptions(providerOptions, camel, ref width, ref endUser);
        }

        return new ProviderEmbeddingOptions(width, endUser);
    }

    private static void ApplyEmbeddingOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string key,
        ref int? dimensions,
        ref string? user
    )
    {
        if (!OpenAICompatibleChat.HasOptions(providerOptions, key))
        {
            return;
        }

        var bag = providerOptions![key];
        if (bag.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        if (
            bag.TryGetProperty("dimensions", out var width)
            && width.ValueKind == JsonValueKind.Number
            && width.TryGetInt32(out var parsed)
        )
        {
            dimensions = parsed;
        }

        if (
            bag.TryGetProperty("user", out var endUser)
            && endUser.ValueKind == JsonValueKind.String
        )
        {
            user = endUser.GetStringValue();
        }
    }

    private readonly struct ProviderEmbeddingOptions
    {
        public ProviderEmbeddingOptions(int? dimensions, string? user)
        {
            Dimensions = dimensions;
            User = user;
        }

        public int? Dimensions { get; }

        public string? User { get; }
    }
}

/// <summary>OpenAI-compatible image model.</summary>
public sealed class OpenAICompatibleImageModel : IImageModel, IImageCallOptionsModel
{
    private readonly OpenAICompatibleProvider _provider;
    private readonly Func<DateTimeOffset>? _clock;

    /// <summary>Creates an image model.</summary>
    public OpenAICompatibleImageModel(
        OpenAICompatibleProvider provider,
        string modelId,
        Func<DateTimeOffset>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _clock = clock;
    }

    /// <inheritdoc />
    public string Provider => OpenAICompatibleChat.Qualify(_provider.Options.ProviderName, "image");

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>Maximum images in one call. Maps to <c>maxImagesPerCall</c>.</summary>
    public int? MaxImagesPerCall => OpenAICompatibleRequestDefaults.MaxImagesPerCall;

    /// <summary>Unknown for OpenAI-compatible models. Maps to <c>supportsFileInputs</c>.</summary>
    public bool? SupportsFileInputs => null;

    /// <summary>Unknown for OpenAI-compatible models. Maps to <c>supportsMaskInputs</c>.</summary>
    public bool? SupportsMaskInputs => null;

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsFileInputsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<bool?>(SupportsFileInputs);

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsMaskInputsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<bool?>(SupportsMaskInputs);

    /// <inheritdoc />
    public Task<int?> ResolveMaxImagesPerCallAsync(CancellationToken cancellationToken) =>
        Task.FromResult<int?>(MaxImagesPerCall);

    /// <inheritdoc />
    public Task<global::Vercel.AI.Operations.ImageModelResult> DoGenerateAsync(
        global::Vercel.AI.Operations.ImageModelCall call,
        CancellationToken cancellationToken
    ) => ImageModelBridge.GenerateAsync(this, call, cancellationToken);

    /// <inheritdoc />
    public async Task<ImageGenerationResult> DoGenerateAsync(
        ImageCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? throw new ArgumentNullException(nameof(options));
        var timestamp = _clock?.Invoke() ?? DateTimeOffset.UtcNow;
        var warnings = new List<CallWarning>();
        if (!string.IsNullOrEmpty(options.AspectRatio))
        {
            warnings.Add(
                new CallWarning(
                    "unsupported",
                    "aspectRatio",
                    "This model does not support aspect ratio. Use `size` instead."
                )
            );
        }

        if (options.Seed != null)
        {
            warnings.Add(new CallWarning("unsupported", "seed", null));
        }

        var headers = (
            await _provider
                .CreateHeadersAsync(options.Headers, cancellationToken)
                .ConfigureAwait(false)
        );
        ProviderTextResponse response;
        Uri requestUri;
        if (options.Files != null && options.Files.Count > 0)
        {
            requestUri = _provider.ImagesEditsUri();
            response = await _provider
                .PostMultipartAsync(
                    requestUri,
                    await BuildEditFormAsync(options, warnings, headers, cancellationToken)
                        .ConfigureAwait(false),
                    headers,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        else
        {
            var body = BuildGenerationBody(options, warnings);
            requestUri = _provider.ImagesUri();
            response = await _provider
                .PostJsonAsync(requestUri, body.StringifyJson(), headers, cancellationToken)
                .ConfigureAwait(false);
        }

        return await ReadImagesAsync(
                response,
                warnings,
                new ImageResponseInfo(timestamp, ModelId, response.Headers),
                requestUri,
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    private JsonObject BuildGenerationBody(ImageCallOptions options, List<CallWarning> warnings)
    {
        var body = new JsonObject
        {
            ["model"] = ModelId,
            ["prompt"] = options.Prompt,
            ["n"] = options.Count,
        };
        if (!string.IsNullOrEmpty(options.Size))
        {
            body["size"] = options.Size;
        }

        OpenAICompatibleImages.MergeOptions(body, Provider, options.ProviderOptions, warnings);
        return body;
    }

    // Maps to the `convertToFormData` call for `/images/edits` in openai-compatible-image-model.ts. Provider
    // options come last, so they can replace a field, and a null one removes it.
    private async Task<MultipartFormDataContent> BuildEditFormAsync(
        ImageCallOptions options,
        List<CallWarning> warnings,
        IReadOnlyDictionary<string, string?> headers,
        CancellationToken cancellationToken
    )
    {
        var args = new JsonObject();
        OpenAICompatibleImages.MergeOptions(args, Provider, options.ProviderOptions, warnings);

        var images = new List<MultipartFile>();
        foreach (var file in options.Files!)
        {
            images.Add(
                await FileToBlobAsync(file, headers, cancellationToken).ConfigureAwait(false)
            );
        }

        var input = new Dictionary<string, object?>
        {
            ["model"] = ModelId,
            ["prompt"] = options.Prompt,
            ["image"] = images,
            ["mask"] =
                options.Mask == null
                    ? null
                    : await FileToBlobAsync(options.Mask, headers, cancellationToken)
                        .ConfigureAwait(false),
            ["n"] = options.Count,
            ["size"] = string.IsNullOrEmpty(options.Size) ? null : options.Size,
        };
        foreach (var pair in args)
        {
            input[pair.Key] = pair.Value is JsonObject nested ? nested.StringifyJson() : pair.Value;
        }

        return MultipartForm.ConvertToFormData(input);
    }

    // Maps to `fileToBlob`.
    private async Task<MultipartFile> FileToBlobAsync(
        ImageModelFile file,
        IReadOnlyDictionary<string, string?> headers,
        CancellationToken cancellationToken
    )
    {
        if (file.Type == "url")
        {
            var (data, mediaType) = await ImageFileDownload
                .DownloadBlobAsync(
                    _provider,
                    headers,
                    file.Url!,
                    cancellationToken,
                    ImageFileDownload.ConfigFetch(_provider.Options)
                )
                .ConfigureAwait(false);
            return new MultipartFile(
                OpenAICompatibleImages.FileContent(ImageModelFile.FromFile(data, mediaType))
            );
        }

        return new MultipartFile(OpenAICompatibleImages.FileContent(file), file.FileName ?? "blob");
    }

    // Maps to the `refine` of `openaiCompatibleImageResponseSchema`.
    private static JsonElement ValidateImages(JsonElement root)
    {
        if (
            root.ValueKind == JsonValueKind.Object
            && root.TryGetProperty("data", out var data)
            && data.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var item in data.EnumerateArray())
            {
                if (
                    item.ValueKind != JsonValueKind.Object
                    || !(IsString(item, "b64_json") || IsString(item, "url"))
                )
                {
                    throw new InvalidDataException(
                        "Expected b64_json or url in the image response"
                    );
                }
            }
        }

        return root;

        static bool IsString(JsonElement item, string name) =>
            item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String;
    }

    private async Task<ImageGenerationResult> ReadImagesAsync(
        ProviderTextResponse response,
        IReadOnlyList<CallWarning> warnings,
        ImageResponseInfo responseInfo,
        Uri requestUri,
        IReadOnlyDictionary<string, string?> headers,
        CancellationToken cancellationToken
    )
    {
        var root = ResponseHandlers.ParseJsonResponse(response, ValidateImages);
        ImageModelUsage? imageUsage = null;
        if (root.TryGetProperty("usage", out var usage) && usage.ValueKind == JsonValueKind.Object)
        {
            imageUsage = new ImageModelUsage(
                JsonValues.GetNumber(usage, "input_tokens"),
                JsonValues.GetNumber(usage, "output_tokens"),
                JsonValues.GetNumber(usage, "total_tokens")
            );
        }

        var items = new List<(byte[]? Bytes, string? Url)>();
        if (root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in data.EnumerateArray())
            {
                var url =
                    item.TryGetProperty("url", out var urlElement)
                    && urlElement.ValueKind == JsonValueKind.String
                        ? urlElement.GetStringValue()
                        : null;
                byte[]? bytes = null;
                if (
                    item.TryGetProperty("b64_json", out var b64)
                    && b64.ValueKind == JsonValueKind.String
                )
                {
                    bytes = ByteEncoding.FromBase64(b64.GetStringValue() ?? string.Empty);
                }

                items.Add((bytes, url));
            }
        }

        // Base64 wins over a URL. A URL-only image is downloaded, and the images keep their order.
        var origin = requestUri.AbsoluteUri;
        var images = await Task.WhenAll(
                items.Select(async item =>
                {
                    if (item.Bytes != null)
                    {
                        return new GeneratedImage("image/png", item.Bytes, item.Url);
                    }

                    var download = await ProviderExchange
                        .GetResponseUrlAsync(
                            _provider.SharedHttpClient,
                            item.Url!,
                            origin,
                            Vercel.AI.GenerateText.DownloadUrls.ValidateDownloadUrl,
                            headers,
                            cancellationToken,
                            ProviderExchange.DownloadClient(_provider.Options),
                            ProviderExchange.UserAgentOnly(headers),
                            ImageFileDownload.ConfigFetch(_provider.Options)
                        )
                        .ConfigureAwait(false);
                    var mediaType = MediaTypes.DetectMediaType(download.Bytes, "image")
                        ?? "image/png";
                    return new GeneratedImage(mediaType, download.Bytes, item.Url);
                })
            )
            .ConfigureAwait(false);

        return new ImageGenerationResult(images, warnings, responseInfo, imageUsage);
    }
}

/// <summary>Shared image request helpers.</summary>
public static class OpenAICompatibleImages
{
    /// <summary>Merges provider options into an image body. Camel-case keys win.</summary>
    public static void MergeOptions(
        JsonObject body,
        string providerId,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IList<CallWarning> warnings
    )
    {
        var raw = OpenAICompatibleChat.BaseProviderName(providerId);
        var camel = OpenAICompatibleChat.ToCamelCase(raw);
        if (
            !string.Equals(camel, raw, StringComparison.Ordinal)
            && OpenAICompatibleChat.HasOptions(providerOptions, raw)
        )
        {
            warnings.Add(
                CallWarning.Deprecated(
                    "providerOptions key \'" + raw + "\'",
                    "Use \'" + camel + "\' instead."
                )
            );
        }

        Copy(body, providerOptions, raw);
        if (!string.Equals(camel, raw, StringComparison.Ordinal))
        {
            Copy(body, providerOptions, camel);
        }
    }

    /// <summary>Multipart content for one image file.</summary>
    public static ByteArrayContent FileContent(ImageModelFile file)
    {
        var bytes = file.Data ?? Array.Empty<byte>();
        var content = new ByteArrayContent(bytes);
        content.Headers.ContentType = MediaTypeHeaderValue.TryParse(file.MediaType, out var type)
            ? type
            : new MediaTypeHeaderValue("application/octet-stream");
        return content;
    }

    private static void Copy(
        JsonObject body,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string key
    )
    {
        if (!OpenAICompatibleChat.HasOptions(providerOptions, key))
        {
            return;
        }

        var bag = providerOptions![key];
        if (bag.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        foreach (var property in bag.EnumerateObject())
        {
            body[property.Name] = property.Value.ToNode();
        }
    }
}

/// <summary>Raw bytes returned by a provider.</summary>
public sealed class OpenAICompatibleBinaryResponse
{
    /// <summary>Creates a binary response.</summary>
    public OpenAICompatibleBinaryResponse(
        byte[] body,
        IReadOnlyDictionary<string, string> headers,
        int statusCode
    )
    {
        Body = body ?? Array.Empty<byte>();
        Headers = headers ?? new Dictionary<string, string>();
        StatusCode = statusCode;
    }

    /// <summary>Response bytes.</summary>
    public byte[] Body { get; }

    /// <summary>Response headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>HTTP status code.</summary>
    public int StatusCode { get; }

    /// <summary>Request body values of the call, for an error about the bytes. Read only when that error is built.</summary>
    internal Func<object?>? RequestBodyValues { get; init; }

    /// <summary>The response had no body, unlike one with an empty body.</summary>
    internal bool HasNullBody { get; init; }
}

/// <summary>An open SSE response. The caller disposes it.</summary>
public sealed class OpenAICompatibleSseResponse : IDisposable
{
    private readonly HttpResponseMessage _response;

    /// <summary>Creates a response wrapper.</summary>
    public OpenAICompatibleSseResponse(HttpResponseMessage response)
    {
        _response = response ?? throw new ArgumentNullException(nameof(response));
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in response.Headers)
        {
            headers[header.Key] = string.Join(",", header.Value);
        }

        if (response.Content != null)
        {
            foreach (var header in response.Content.Headers)
            {
                headers[header.Key] = string.Join(",", header.Value);
            }
        }

        Headers = headers;
    }

    /// <summary>Response headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>Reads SSE <c>data</c> payloads to the end of the stream. <c>[DONE]</c> is ignored.</summary>
    public async IAsyncEnumerable<string> ReadAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        var stream = await _response.Content.ReadAsStreamAsync().ConfigureAwait(false);
        await foreach (
            var data in SseParser.ReadDataAsync(stream, cancellationToken).ConfigureAwait(false)
        )
        {
            yield return data;
        }
    }

    /// <summary>Disposes the HTTP response.</summary>
    public void Dispose()
    {
        _response.Dispose();
    }
}
