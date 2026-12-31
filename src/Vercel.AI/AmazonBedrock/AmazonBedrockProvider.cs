// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.Anthropic;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.AmazonBedrock;

/// <summary>Amazon Bedrock settings.</summary>
public sealed class AmazonBedrockOptions
{
    /// <summary>
    /// AWS region. Falls back to <c>AWS_REGION</c>. A call that needs a region throws <see cref="Util.LoadSettingError"/>
    /// when neither is set.
    /// </summary>
    public string? Region { get; set; }

    /// <summary>
    /// Bedrock Runtime origin. Falls back to <c>AWS_ENDPOINT_URL_BEDROCK_RUNTIME</c>, then <c>AWS_ENDPOINT_URL</c>.
    /// When none is set, the host is <c>https://bedrock-runtime.{region}.{suffix}</c>.
    /// </summary>
    public string? BaseUrl { get; set; }

    /// <summary>
    /// Agent Runtime origin for rerank. Falls back to <c>AWS_ENDPOINT_URL_BEDROCK_AGENT_RUNTIME</c>, then
    /// <c>AWS_ENDPOINT_URL</c>. When none is set, the host is <c>https://bedrock-agent-runtime.{region}.{suffix}</c>.
    /// </summary>
    public string? AgentRuntimeBaseUrl { get; set; }

    /// <summary>
    /// Bedrock API key sent as a bearer token. A callback or task is resolved before each request and must resolve
    /// to a non-empty key. Falls back to <c>AWS_BEARER_TOKEN_BEDROCK</c>. When set, it takes precedence over SigV4.
    /// </summary>
    public Resolvable<string>? ApiKey { get; set; }

    /// <summary>Access key. Falls back to <c>AWS_ACCESS_KEY_ID</c>.</summary>
    public string? AccessKeyId { get; set; }

    /// <summary>Secret key. Falls back to <c>AWS_SECRET_ACCESS_KEY</c>.</summary>
    public string? SecretAccessKey { get; set; }

    /// <summary>Session token. Falls back to <c>AWS_SESSION_TOKEN</c>.</summary>
    public string? SessionToken { get; set; }

    /// <summary>
    /// Resolves AWS credentials before each request, like upstream's <c>credentialProvider</c>. Its keys are used instead
    /// of <see cref="AccessKeyId"/>, <see cref="SecretAccessKey"/> and <see cref="SessionToken"/>. The region still comes
    /// from <see cref="Region"/>. An <see cref="ApiKey"/> takes precedence.
    /// </summary>
    public Func<CancellationToken, Task<AmazonBedrockCredentials>>? CredentialProvider { get; set; }

    /// <summary>Generates ids when a response has none. Maps to upstream's <c>generateId</c> setting.</summary>
    public Func<string>? GenerateId { get; set; }

    /// <summary>Clock used for signing. Tests can pin this.</summary>
    public Func<DateTimeOffset>? UtcNow { get; set; }

    /// <summary>
    /// Headers sent with every request. Call headers override them.
    /// </summary>
    public Dictionary<string, string?> Headers { get; set; } = new();

    /// <summary>
    /// Resolves extra headers on every call, like upstream's resolvable <c>headers</c>. Its values win over
    /// <see cref="Headers"/>, and a null value drops a header. Call headers still win over both.
    /// </summary>
    public Func<
        CancellationToken,
        Task<IReadOnlyDictionary<string, string?>>
    >? HeadersProvider { get; set; }
}

/// <summary>Amazon Bedrock Converse provider.</summary>
public sealed class AmazonBedrockProvider : ProviderBase
{
    /// <summary>Provider id.</summary>
    public const string ProviderName = "amazon-bedrock";

    /// <summary>The Anthropic provider tool factories, usable on Anthropic models. Maps to <c>provider.tools</c>.</summary>
    public IReadOnlyDictionary<string, Func<Tool>> Tools => Anthropic.AnthropicTools.Factories;

    /// <summary>Creates a provider.</summary>
    public AmazonBedrockProvider(HttpClient httpClient, AmazonBedrockOptions? options = null)
        : base(ProviderName)
    {
        Options = options ?? new AmazonBedrockOptions();
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        Http = new ProviderHttp(HttpClient);
    }

    /// <summary>Options.</summary>
    public AmazonBedrockOptions Options { get; }

    /// <summary>Generates an id when the response has none, such as an empty <c>toolUseId</c>.</summary>
    internal string GenerateId() =>
        Options.GenerateId is { } generateId ? generateId() : IdGenerator.Generate();

    /// <summary>HTTP client that receives the signed request.</summary>
    public HttpClient HttpClient { get; }

    /// <summary>HTTP helper.</summary>
    public ProviderHttp Http { get; }

    // Stops waiting when the token is cancelled, even if the provider ignores it. A later failure is still observed.
    internal static async Task<T> WaitAsync<T>(Task<T> task, CancellationToken cancellationToken)
    {
        if (!cancellationToken.CanBeCanceled)
        {
            return await task.ConfigureAwait(false);
        }

        var cancelled = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        using (cancellationToken.Register(() => cancelled.TrySetResult(true)))
        {
            if (await Task.WhenAny(task, cancelled.Task).ConfigureAwait(false) != task)
            {
                _ = task.ContinueWith(
                    failed =>
                    {
                        _ = failed.Exception;
                    },
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnFaulted
                        | TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default
                );
                throw new OperationCanceledException(cancellationToken);
            }
        }

        return await task.ConfigureAwait(false);
    }

    /// <summary>
    /// Adds the provider headers, then <see cref="AmazonBedrockOptions.HeadersProvider"/>, then the call headers
    /// (which win; a null value drops the header), then the <c>ai-sdk-amazon-bedrock</c> user agent. Call before signing.
    /// </summary>
    public async Task AddHeadersAsync(
        HttpRequestMessage request,
        IEnumerable<KeyValuePair<string, string?>>? callHeaders,
        CancellationToken cancellationToken
    )
    {
        var resolved = Options.HeadersProvider is { } headersProvider
            ? await WaitAsync(headersProvider(cancellationToken), cancellationToken)
                .ConfigureAwait(false)
            : null;
        var merged = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (
            var source in new IEnumerable<KeyValuePair<string, string?>>?[]
            {
                Options.Headers,
                resolved,
                callHeaders,
            }
        )
        {
            if (source == null)
            {
                continue;
            }

            foreach (var header in source)
            {
                if (header.Value != null)
                {
                    merged[header.Key] = header.Value;
                }
                else
                {
                    merged.Remove(header.Key);
                }
            }
        }

        merged["user-agent"] = merged.TryGetValue("user-agent", out var existing)
            ? existing + " " + AmazonBedrockFetch.UserAgent
            : AmazonBedrockFetch.UserAgent;
        foreach (var header in merged)
        {
            request.Headers.Remove(header.Key);
            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
    }

    /// <summary>
    /// Authenticates a request: a bearer token when an API key is set, otherwise SigV4. Call after
    /// <see cref="AddHeadersAsync"/>. Maps to the <c>apiKey</c> branch of <c>createAmazonBedrock</c>.
    /// </summary>
    internal async Task AuthorizeAsync(
        HttpRequestMessage request,
        byte[] payload,
        CancellationToken cancellationToken
    )
    {
        var apiKey = await AmazonBedrockSigningHandler
            .ResolveApiKeyAsync(
                AmazonBedrockSigningHandler.LoadApiKeySetting(Options.ApiKey),
                cancellationToken
            )
            .ConfigureAwait(false);
        var accessKeyId = Options.AccessKeyId;
        var secretAccessKey = Options.SecretAccessKey;
        var sessionToken = Options.SessionToken;

        // Only SigV4 needs a region. It is loaded before the credentials, as upstream does.
        var region =
            apiKey == null ? AmazonBedrockEndpoints.LoadRegion(Options.Region) : string.Empty;
        if (Options.CredentialProvider is { } credentialProvider && apiKey == null)
        {
            AmazonBedrockCredentials credentials;
            try
            {
                credentials = await WaitAsync(
                        credentialProvider(cancellationToken),
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }
            catch (Exception exception) when (!(exception is OperationCanceledException))
            {
                throw new AiSdkException(
                    "AWS credential provider failed: "
                        + exception.Message
                        + ". Please ensure your credential provider returns valid AWS credentials with accessKeyId and secretAccessKey properties.",
                    exception
                );
            }

            accessKeyId = credentials.AccessKeyId;
            secretAccessKey = credentials.SecretAccessKey;
            sessionToken = credentials.SessionToken;
        }

        AmazonBedrockSigner.Apply(
            request,
            payload,
            region,
            "bedrock",
            apiKey,
            accessKeyId,
            secretAccessKey,
            sessionToken,
            Options.UtcNow?.Invoke() ?? DateTimeOffset.UtcNow
        );
    }

    /// <summary>Creates a provider.</summary>
    public static AmazonBedrockProvider Create(
        AmazonBedrockOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new AmazonBedrockProvider(client, options);
    }

    /// <inheritdoc />
    public override ILanguageModel LanguageModel(string modelId) =>
        new AmazonBedrockLanguageModel(this, modelId);

    /// <inheritdoc />
    public override IRerankingModel RerankingModel(string modelId) =>
        new AmazonBedrockRerankingModel(this, modelId);

    /// <inheritdoc />
    public override IEmbeddingModel EmbeddingModel(string modelId) =>
        new AmazonBedrockEmbeddingModel(this, modelId);

    /// <inheritdoc />
    public override IImageModel ImageModel(string modelId) =>
        new AmazonBedrockImageModel(this, modelId);

    /// <summary>Creates an image model. Same as <see cref="ImageModel(string)"/>.</summary>
    public AmazonBedrockImageModel Image(string modelId) =>
        new AmazonBedrockImageModel(this, modelId);

    /// <summary>Creates a language model with <paramref name="settings"/>.</summary>
    public AmazonBedrockLanguageModel LanguageModel(
        string modelId,
        AmazonBedrockChatModelSettings? settings
    ) => new AmazonBedrockLanguageModel(this, modelId, settings);

    /// <summary>Creates an embedding model with <paramref name="settings"/>.</summary>
    public AmazonBedrockEmbeddingModel EmbeddingModel(
        string modelId,
        AmazonBedrockEmbeddingModelSettings? settings
    ) => new AmazonBedrockEmbeddingModel(this, modelId, settings);

    internal Uri ConverseUri(string modelId, string operation = "converse")
    {
        return new Uri(
            AmazonBedrockEndpoints.Resolve(
                Options.BaseUrl,
                () => AmazonBedrockEndpoints.LoadRegion(Options.Region),
                "bedrock-runtime"
            )
                + "/model/"
                + Uri.EscapeDataString(modelId)
                + "/"
                + operation
        );
    }
}

/// <summary>Bedrock Converse language model.</summary>
public sealed class AmazonBedrockLanguageModel : ILanguageModel
{
    private const string JsonToolName = "json";

    private readonly AmazonBedrockProvider _provider;
    private readonly AmazonBedrockChatModelFamily? _modelFamily;

    /// <summary>Creates a model.</summary>
    public AmazonBedrockLanguageModel(
        AmazonBedrockProvider provider,
        string modelId,
        AmazonBedrockChatModelSettings? settings = null
    )
    {
        _provider = provider;
        ModelId = modelId;
        _modelFamily = settings?.ModelFamily;
    }

    /// <summary>The model family passed in the settings, if any.</summary>
    internal AmazonBedrockChatModelFamily? ModelFamily => _modelFamily;

    /// <inheritdoc />
    public string SpecificationVersion => "V4";

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls { get; } =
        new Dictionary<string, string> { ["image/*"] = "^s3://", ["video/*"] = "^s3://" };

    /// <inheritdoc />
    public string Provider => AmazonBedrockProvider.ProviderName;

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>Turns a <c>/converse-stream</c> response into chunks. Tests replace it, as upstream mocks the response handler.</summary>
    internal Func<
        HttpResponseMessage,
        Func<JsonElement, string?>,
        CancellationToken,
        Task<(
            IReadOnlyDictionary<string, string> Headers,
            IAsyncEnumerable<AmazonBedrockStreamChunk> Stream
        )>
    > StreamResponseHandler { get; set; } = AmazonBedrockEventStreamResponseHandler.HandleAsync;

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var bodyObject = Build(
            options,
            out var warnings,
            out var usesJsonTool,
            out var usesJsonInstruction,
            out _
        );
        using var request = await CreateRequestAsync(
                _provider.ConverseUri(ModelId),
                bodyObject,
                options,
                cancellationToken
            )
            .ConfigureAwait(false);
        using var response = await _provider
            .HttpClient.SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
        var text = await CancellableReads
            .ReadAsStringAsync(response.Content, cancellationToken)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw AmazonBedrockErrors.Create(
                response,
                text,
                request.RequestUri!.AbsoluteUri,
                RequestBodies.FromJson(bodyObject.StringifyJson())
            );
        }

        var headers = CopyHeaders(response);
        using var document = ResponseHandlers.ParseJsonResponseDocument(
            text,
            (int)response.StatusCode,
            _provider.ConverseUri(ModelId).ToString(),
            headers,
            () => RequestBodies.FromJson(bodyObject.StringifyJson())
        );
        var invalid = AmazonBedrockResponseSchema.Validate(document.RootElement);
        if (invalid != null)
        {
            throw new ApiException(
                "Invalid JSON response",
                (int)response.StatusCode,
                text,
                new TypeValidationException(invalid, document.RootElement.Clone())
            )
            {
                RequestBodyValues = RequestBodies.FromJson(bodyObject.StringifyJson()),
            };
        }

        return Parse(document.RootElement, warnings, headers, usesJsonTool, usesJsonInstruction);
    }

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var bodyObject = Build(
            options,
            out var warnings,
            out var usesJsonTool,
            out var usesJsonInstruction,
            out var deferToolCalls
        );
        using var request = await CreateRequestAsync(
                _provider.ConverseUri(ModelId, "converse-stream"),
                bodyObject,
                options,
                cancellationToken
            )
            .ConfigureAwait(false);
        var requestBody = bodyObject.StringifyJson();
        var response = await _provider
            .HttpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken
            )
            .ConfigureAwait(false);
        try
        {
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await CancellableReads
                    .ReadAsStringAsync(response.Content, cancellationToken)
                    .ConfigureAwait(false);
                throw AmazonBedrockErrors.Create(
                    response,
                    errorText,
                    request.RequestUri!.AbsoluteUri,
                    RequestBodies.FromJson(requestBody)
                );
            }

            IReadOnlyDictionary<string, string> headers;
            IAsyncEnumerable<AmazonBedrockStreamChunk> chunks;
            try
            {
                (headers, chunks) = await StreamResponseHandler(
                        response,
                        AmazonBedrockStreamSchema.Validate,
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }
            catch (Exception error)
                when (error is not ApiException && !AbortErrors.IsAbortError(error))
            {
                // Upstream's postToApi wraps an error of the successful response handler.
                throw new ApiException(
                    "Failed to process successful response",
                    (int)response.StatusCode,
                    null,
                    error
                )
                {
                    Url = request.RequestUri!.AbsoluteUri,
                    ResponseHeaders = JsonStreams.ExtractResponseHeaders(response),
                    RequestBodyValues = RequestBodies.FromJson(requestBody),
                };
            }
            return new LanguageModelStreamResult(
                new ReleasingAsyncEnumerable<LanguageModelStreamPart>(
                    StreamAsync(
                        response,
                        headers,
                        chunks,
                        options,
                        warnings,
                        usesJsonTool,
                        usesJsonInstruction,
                        deferToolCalls,
                        cancellationToken
                    ),
                    response
                ),
                LanguageModelStreamRequest.FromJson(requestBody),
                new LanguageModelStreamResponse(headers),
                response
            );
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }

    private async IAsyncEnumerable<LanguageModelStreamPart> StreamAsync(
        HttpResponseMessage response,
        IReadOnlyDictionary<string, string> headers,
        IAsyncEnumerable<AmazonBedrockStreamChunk> chunks,
        LanguageModelCallOptions options,
        IReadOnlyList<CallWarning> warnings,
        bool usesJsonTool,
        bool usesJsonInstruction,
        bool deferToolCalls,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        using var disposable = response;

        var isMistral = AmazonBedrockToolIds.IsMistralModel(ModelId);
        var finishReason = FinishReason.Interrupted;
        string? rawFinishReason = null;
        JsonElement? usage = null;
        JsonObject? metadataPayload = null;
        var isJsonResponseFromTool = false;
        string? stopSequence = null;
        var extractor = usesJsonInstruction ? new JsonObjectTextExtractor() : null;
        var blocks = new Dictionary<int, StreamBlock>();
        var pendingToolCalls = new List<ToolCallStreamPart>();

        yield return new StreamStartStreamPart(warnings);
        DateTimeOffset? timestamp = null;
        if (
            headers.TryGetValue("date", out var date)
            && DateTimeOffset.TryParse(
                date,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AssumeUniversal,
                out var parsedDate
            )
        )
        {
            timestamp = parsedDate;
        }

        headers.TryGetValue("x-amzn-requestid", out var requestId);
        yield return new ResponseMetadataStreamPart(requestId, ModelId, timestamp);

        await foreach (
            var chunk in chunks.WithCancellation(cancellationToken).ConfigureAwait(false)
        )
        {
            if (options.IncludeRawChunks && chunk.Success)
            {
                yield return new RawStreamPart(chunk.RawValue.SourceText());
            }

            if (!chunk.Success)
            {
                finishReason = FinishReason.Error;
                rawFinishReason = null;
                yield return new ErrorStreamPart(
                    chunk.Error ?? "Amazon Bedrock stream chunk could not be parsed."
                );
                continue;
            }

            var value = chunk.Value;
            var errorType = StreamErrorTypes.FirstOrDefault(type => Present(value, type));
            if (errorType is not null)
            {
                finishReason = FinishReason.Error;
                rawFinishReason = null;
                yield return new ErrorStreamPart(
                    CreateStreamError(errorType, value.GetProperty(errorType), chunk.RawValue)
                );
                continue;
            }

            if (Present(value, "messageStop"))
            {
                var stop = value.GetProperty("messageStop");
                rawFinishReason = ReadString(stop, "stopReason");
                finishReason = MapFinishReason(rawFinishReason, isJsonResponseFromTool);
                if (finishReason == FinishReason.ToolCalls)
                {
                    foreach (var call in pendingToolCalls)
                    {
                        yield return call;
                    }
                }

                pendingToolCalls.Clear();
                stopSequence = null;
                if (
                    stop.TryGetProperty("additionalModelResponseFields", out var extra)
                    && extra.ValueKind == JsonValueKind.Object
                    && extra.TryGetProperty("delta", out var delta)
                    && delta.ValueKind == JsonValueKind.Object
                )
                {
                    stopSequence = ReadString(delta, "stop_sequence");
                }
            }

            if (Present(value, "metadata"))
            {
                var metadata = value.GetProperty("metadata");
                if (Present(metadata, "usage"))
                {
                    usage = metadata.GetProperty("usage");
                }

                var payload = new JsonObject();
                if (Present(metadata, "usage"))
                {
                    var usageObject = new JsonObject();
                    var usageElement = metadata.GetProperty("usage");
                    if (Present(usageElement, "cacheWriteInputTokens"))
                    {
                        usageObject["cacheWriteInputTokens"] = usageElement
                            .GetProperty("cacheWriteInputTokens")
                            .ToNode();
                    }

                    if (Present(usageElement, "cacheDetails"))
                    {
                        usageObject["cacheDetails"] = usageElement
                            .GetProperty("cacheDetails")
                            .ToNode();
                    }

                    if (usageObject.Count > 0)
                    {
                        payload["usage"] = usageObject;
                    }
                }

                foreach (var name in new[] { "trace", "performanceConfig", "serviceTier" })
                {
                    if (Present(metadata, name))
                    {
                        payload[name] = metadata.GetProperty(name).ToNode();
                    }
                }

                if (payload.Count > 0)
                {
                    metadataPayload = payload;
                }
            }

            if (Present(value, "contentBlockStart"))
            {
                var start = value.GetProperty("contentBlockStart");
                var hasToolUse =
                    start.TryGetProperty("start", out var startBody)
                    && startBody.ValueKind == JsonValueKind.Object
                    && Present(startBody, "toolUse");
                if (!hasToolUse)
                {
                    var index = start.GetProperty("contentBlockIndex").GetInt32();
                    blocks[index] = new StreamBlock(StreamBlockKind.Text);
                    yield return new TextStartStreamPart(
                        index.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    );
                }
            }

            JsonElement? deltaBody = null;
            var deltaIndex = 0;
            if (Present(value, "contentBlockDelta"))
            {
                var blockDelta = value.GetProperty("contentBlockDelta");
                deltaIndex = blockDelta.GetProperty("contentBlockIndex").GetInt32();
                if (Present(blockDelta, "delta"))
                {
                    deltaBody = blockDelta.GetProperty("delta");
                }
            }

            var deltaId = deltaIndex.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (
                deltaBody is { } textBody
                && textBody.TryGetProperty("text", out var textValue)
                && textValue.ValueKind == JsonValueKind.String
                && textValue.GetStringValue()!.Length > 0
            )
            {
                if (!blocks.ContainsKey(deltaIndex))
                {
                    blocks[deltaIndex] = new StreamBlock(StreamBlockKind.Text);
                    yield return new TextStartStreamPart(deltaId);
                }

                var incoming = textValue.GetStringValue()!;
                var textDelta = extractor is null ? incoming : extractor.Process(incoming);
                if (textDelta.Length > 0)
                {
                    yield return new TextDeltaStreamPart(deltaId, textDelta);
                }
            }

            if (Present(value, "contentBlockStop"))
            {
                var index = value
                    .GetProperty("contentBlockStop")
                    .GetProperty("contentBlockIndex")
                    .GetInt32();
                var id = index.ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (blocks.TryGetValue(index, out var block))
                {
                    if (block.Kind == StreamBlockKind.Reasoning)
                    {
                        yield return new ReasoningEndStreamPart(
                            id,
                            block.RedactedContent is null
                                ? null
                                : ReasoningMetadata("redactedContent", block.RedactedContent)
                        );
                    }
                    else if (block.Kind == StreamBlockKind.Text)
                    {
                        yield return new TextEndStreamPart(id);
                    }
                    else if (block.IsJsonResponseTool)
                    {
                        isJsonResponseFromTool = true;
                        yield return new TextStartStreamPart(id);
                        yield return new TextDeltaStreamPart(id, block.JsonText.ToString());
                        yield return new TextEndStreamPart(id);
                    }
                    else
                    {
                        yield return new ToolInputEndStreamPart(block.ToolCallId!);
                        var input = block.JsonText.Length == 0 ? "{}" : block.JsonText.ToString();
                        var call = new ToolCallStreamPart(
                            block.ToolCallId!,
                            block.ToolName!,
                            input
                        );
                        if (deferToolCalls)
                        {
                            pendingToolCalls.Add(call);
                        }
                        else
                        {
                            yield return call;
                        }
                    }

                    blocks.Remove(index);
                }
            }

            if (
                deltaBody is { } reasoningBody
                && reasoningBody.TryGetProperty("reasoningContent", out var reasoningContent)
                && reasoningContent.ValueKind == JsonValueKind.Object
            )
            {
                var reasoningText = ReadString(reasoningContent, "text");
                var signature = ReadString(reasoningContent, "signature");
                var data = ReadString(reasoningContent, "data");
                var redacted = ReadString(reasoningContent, "redactedContent");
                if (!string.IsNullOrEmpty(reasoningText))
                {
                    if (!blocks.ContainsKey(deltaIndex))
                    {
                        blocks[deltaIndex] = new StreamBlock(StreamBlockKind.Reasoning);
                        yield return new ReasoningStartStreamPart(deltaId);
                    }

                    yield return new ReasoningDeltaStreamPart(deltaId, reasoningText!);
                }
                else if (!string.IsNullOrEmpty(signature) || !string.IsNullOrEmpty(data))
                {
                    if (!blocks.ContainsKey(deltaIndex))
                    {
                        blocks[deltaIndex] = new StreamBlock(StreamBlockKind.Reasoning);
                        yield return new ReasoningStartStreamPart(deltaId);
                    }

                    yield return string.IsNullOrEmpty(signature)
                        ? new ReasoningDeltaStreamPart(
                            deltaId,
                            string.Empty,
                            ReasoningMetadata("redactedData", data!)
                        )
                        : new ReasoningDeltaStreamPart(
                            deltaId,
                            string.Empty,
                            ReasoningMetadata("signature", signature!)
                        );
                }
                else if (!string.IsNullOrEmpty(redacted))
                {
                    if (!blocks.TryGetValue(deltaIndex, out var existing))
                    {
                        existing = new StreamBlock(StreamBlockKind.Reasoning);
                        blocks[deltaIndex] = existing;
                        yield return new ReasoningStartStreamPart(deltaId);
                    }

                    // Accumulated and attached once on reasoning-end: the merged provider metadata of a
                    // reasoning part is last-write-wins, so per-delta metadata would drop earlier chunks.
                    if (existing.Kind == StreamBlockKind.Reasoning)
                    {
                        existing.RedactedContent =
                            (existing.RedactedContent ?? string.Empty) + redacted;
                    }
                }
            }

            if (Present(value, "contentBlockStart"))
            {
                var start = value.GetProperty("contentBlockStart");
                if (
                    start.TryGetProperty("start", out var startBody)
                    && startBody.ValueKind == JsonValueKind.Object
                    && Present(startBody, "toolUse")
                )
                {
                    var toolUse = startBody.GetProperty("toolUse");
                    var index = start.GetProperty("contentBlockIndex").GetInt32();
                    var name = ReadString(toolUse, "name")!;
                    var isJsonResponseTool =
                        usesJsonTool && string.Equals(name, JsonToolName, StringComparison.Ordinal);
                    var toolCallId = AmazonBedrockToolIds.Normalize(
                        ReadString(toolUse, "toolUseId")!,
                        isMistral
                    );
                    blocks[index] = new StreamBlock(StreamBlockKind.ToolCall)
                    {
                        ToolCallId = toolCallId,
                        ToolName = name,
                        IsJsonResponseTool = isJsonResponseTool,
                    };

                    // The json response tool is emitted as text, so it has no tool events.
                    if (!isJsonResponseTool)
                    {
                        yield return new ToolInputStartStreamPart(toolCallId, name);
                    }
                }
            }

            if (
                deltaBody is { } toolBody
                && toolBody.TryGetProperty("toolUse", out var toolDelta)
                && toolDelta.ValueKind == JsonValueKind.Object
                && blocks.TryGetValue(deltaIndex, out var toolBlock)
                && toolBlock.Kind == StreamBlockKind.ToolCall
            )
            {
                var input = ReadString(toolDelta, "input") ?? string.Empty;
                if (!toolBlock.IsJsonResponseTool)
                {
                    yield return new ToolInputDeltaStreamPart(toolBlock.ToolCallId!, input);
                }

                toolBlock.JsonText.Append(input);
            }
        }

        if (isJsonResponseFromTool || stopSequence is not null)
        {
            metadataPayload ??= new JsonObject();
            if (isJsonResponseFromTool)
            {
                metadataPayload["isJsonResponseFromTool"] = true;
            }

            metadataPayload["stopSequence"] = stopSequence;
        }

        JsonElement? providerMetadata = null;
        if (metadataPayload is not null)
        {
            var wrapper = new JsonObject
            {
                ["amazonBedrock"] = metadataPayload,
                ["bedrock"] = metadataPayload.DeepClone(),
            };
            var metadataDocument = wrapper.ToElement();
            providerMetadata = metadataDocument;
        }

        yield return new FinishStreamPart(
            finishReason,
            AmazonBedrockUsage.Convert(usage),
            rawFinishReason,
            providerMetadata
        );
    }

    private static readonly string[] StreamErrorTypes =
    {
        "internalServerException",
        "modelStreamErrorException",
        "serviceUnavailableException",
        "throttlingException",
        "validationException",
    };

    private enum StreamBlockKind
    {
        Text,
        Reasoning,
        ToolCall,
    }

    private sealed class StreamBlock
    {
        public StreamBlock(StreamBlockKind kind)
        {
            Kind = kind;
        }

        public StreamBlockKind Kind { get; }

        public string? ToolCallId { get; init; }

        public string? ToolName { get; init; }

        public bool IsJsonResponseTool { get; init; }

        public StringBuilder JsonText { get; } = new StringBuilder();

        public string? RedactedContent { get; set; }
    }

    private static bool Present(JsonElement element, string name)
    {
        return element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null
            && value.ValueKind != JsonValueKind.Undefined;
    }

    private static string? ReadString(JsonElement element, string name)
    {
        return
            element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
    }

    private static JsonElement ReasoningMetadata(string key, string value)
    {
        var payload = new JsonObject { [key] = value };
        var wrapper = new JsonObject
        {
            ["amazonBedrock"] = payload,
            ["bedrock"] = payload.DeepClone(),
        };
        var document = wrapper.ToElement();
        return document;
    }

    private static Vercel.AI.Prompt.ProviderStreamError CreateStreamError(
        string type,
        JsonElement error,
        JsonElement data
    )
    {
        var message = ReadString(error, "message") ?? "Amazon Bedrock stream failed with " + type;
        var (status, retryable) = AmazonBedrockStreamError.Metadata(type);
        return new Vercel.AI.Prompt.ProviderStreamError(
            message,
            data,
            type,
            null,
            status,
            retryable
        );
    }

    private static FinishReason MapFinishReason(string? raw, bool isJsonResponseFromTool)
    {
        if (isJsonResponseFromTool && string.Equals(raw, "tool_use", StringComparison.Ordinal))
        {
            return FinishReason.Stop;
        }

        if (string.Equals(raw, "schema_enforcement_failed", StringComparison.Ordinal))
        {
            return FinishReason.Error;
        }

        return string.Equals(raw, "guardrail_intervened", StringComparison.Ordinal)
            ? FinishReason.ContentFilter
            : FinishReasons.Parse(raw);
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(
        Uri uri,
        JsonObject bodyObject,
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var body = bodyObject.StringifyJson();
        var request = new HttpRequestMessage(HttpMethod.Post, uri)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        try
        {
            await _provider
                .AddHeadersAsync(request, options.Headers, cancellationToken)
                .ConfigureAwait(false);
            await _provider
                .AuthorizeAsync(request, Encoding.UTF8.GetBytes(body), cancellationToken)
                .ConfigureAwait(false);
        }
        catch
        {
            request.Dispose();
            throw;
        }

        return request;
    }

    private static bool HasToolContent(IReadOnlyList<ModelMessage> prompt) =>
        prompt.Any(message =>
            message is ToolModelMessage { Results.Count: > 0 }
            || (
                message is AssistantModelMessage assistant
                && assistant.Parts.Any(part =>
                    part is AssistantToolCallPart or AssistantToolResultPart
                )
            )
        );

    private static IReadOnlyList<ModelMessage> RemoveToolContent(IReadOnlyList<ModelMessage> prompt)
    {
        var result = new List<ModelMessage>();
        foreach (var message in prompt)
        {
            if (message is ToolModelMessage)
            {
                continue;
            }

            if (message is AssistantModelMessage assistant)
            {
                var parts = assistant
                    .Parts.Where(part =>
                        part is not (AssistantToolCallPart or AssistantToolResultPart)
                    )
                    .ToList();
                if (parts.Count > 0)
                {
                    result.Add(new AssistantModelMessage(parts));
                }

                continue;
            }

            result.Add(message);
        }

        return result;
    }

    private JsonObject Build(
        LanguageModelCallOptions options,
        out List<CallWarning> warnings,
        out bool usesJsonTool,
        out bool usesJsonInstruction,
        out bool deferToolCalls
    )
    {
        warnings = new List<CallWarning>();
        var bedrock = ReadBedrockOptions(options.ProviderOptions);
        var reasoningConfig = BedrockReasoningConfig.Read(bedrock);
        var additional = ReadAdditionalModelRequestFields(bedrock);
        var modelRequestConfig = AmazonBedrockModelCatalog
            .GetAmazonBedrockLanguageModelEntry(ModelId)
            .RequestConfig;
        var capabilities = AnthropicModelCapabilities.Get(modelRequestConfig.AnthropicModelId);
        var isAnthropicModel = AmazonBedrockModelSupport.IsAnthropicModel(
            ModelId,
            _modelFamily,
            reasoningConfig?.BudgetTokens
        );
        var temperature = options.Temperature;
        var topP = options.TopP;
        var topK = options.TopK;
        var stopSequences = options.StopSequences;

        if (options.FrequencyPenalty != null)
        {
            warnings.Add(new CallWarning("unsupported", "frequencyPenalty", null));
        }

        if (options.PresencePenalty != null)
        {
            warnings.Add(new CallWarning("unsupported", "presencePenalty", null));
        }

        if (options.Seed != null)
        {
            warnings.Add(new CallWarning("unsupported", "seed", null));
        }

        if (capabilities.RejectsSamplingParameters)
        {
            if (temperature != null)
            {
                temperature = null;
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "temperature",
                        "temperature is not supported by " + ModelId + " and will be ignored"
                    )
                );
            }

            if (topK != null)
            {
                topK = null;
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "topK",
                        "topK is not supported by " + ModelId + " and will be ignored"
                    )
                );
            }

            if (topP != null)
            {
                topP = null;
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "topP",
                        "topP is not supported by " + ModelId + " and will be ignored"
                    )
                );
            }
        }

        var reasoningEffortField = modelRequestConfig.ReasoningEffort;
        var rejectedSettings = modelRequestConfig.RejectedSettings;
        // A rejected temperature is removed below, so it is not clamped.
        var shouldNormalizeTemperature = !rejectedSettings.HasFlag(
            AmazonBedrockRejectedSetting.Temperature
        );

        if (shouldNormalizeTemperature)
        {
            if (temperature > 1)
            {
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "temperature",
                        FormatNumber(temperature.Value)
                            + " exceeds bedrock maximum of 1.0. clamped to 1.0"
                    )
                );
                temperature = 1;
            }
            else if (temperature < 0)
            {
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "temperature",
                        FormatNumber(temperature.Value)
                            + " is below bedrock minimum of 0. clamped to 0"
                    )
                );
                temperature = 0;
            }
        }

        var hasExplicitDisabledThinking = reasoningConfig?.Type == "disabled";
        var explicitReasoningEffort = reasoningConfig?.MaxReasoningEffort;

        reasoningConfig = ResolveReasoningConfig(
            options.Reasoning,
            reasoningConfig,
            warnings,
            isAnthropicModel,
            reasoningEffortField,
            capabilities
        );
        var thinkingType = reasoningConfig?.Type;
        var maxReasoningEffort = reasoningConfig?.MaxReasoningEffort;

        if (isAnthropicModel && thinkingType == "disabled")
        {
            if (!modelRequestConfig.ThinkingField)
            {
                // Claude 3.5 and earlier do not accept a thinking field, even disabled.
                thinkingType = null;
            }
            else if (capabilities.RejectsThinkingDisabled)
            {
                thinkingType = capabilities.SupportsBetweenToolsThinking
                    ? "between_tools"
                    : "adaptive";

                if (!hasExplicitDisabledThinking && thinkingType == "adaptive")
                {
                    maxReasoningEffort ??= explicitReasoningEffort;

                    if (
                        maxReasoningEffort == null
                        && ReadAdditionalOutputConfigEffort(additional) == null
                    )
                    {
                        maxReasoningEffort = "low";
                    }
                }

                warnings.Add(
                    new CallWarning(
                        hasExplicitDisabledThinking ? "unsupported" : "compatibility",
                        hasExplicitDisabledThinking
                            ? "providerOptions.amazonBedrock.reasoningConfig"
                            : "reasoning",
                        "thinking cannot be disabled for "
                            + ModelId
                            + ". Using '"
                            + thinkingType
                            + "' thinking instead."
                    )
                );
            }

            var effort = maxReasoningEffort ?? ReadAdditionalOutputConfigEffort(additional);

            if (
                (
                    (
                        thinkingType == "disabled"
                        && capabilities.RejectsThinkingDisabledAboveHighEffort
                    )
                    || thinkingType == "between_tools"
                ) && (effort == "xhigh" || effort == "max")
            )
            {
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        maxReasoningEffort != null
                            ? "providerOptions.amazonBedrock.reasoningConfig.maxReasoningEffort"
                            : "providerOptions.amazonBedrock.additionalModelRequestFields.output_config.effort",
                        "effort '"
                            + effort
                            + "' is not supported by "
                            + ModelId
                            + " with '"
                            + thinkingType
                            + "' thinking. The effort has been lowered to 'high'."
                    )
                );
                maxReasoningEffort = "high";
            }
        }

        if (isAnthropicModel && capabilities.RejectsBudgetThinking && thinkingType == "enabled")
        {
            warnings.Add(
                new CallWarning(
                    "unsupported",
                    "providerOptions.amazonBedrock.reasoningConfig",
                    "Budget-based thinking is not supported by "
                        + ModelId
                        + ". Using adaptive thinking instead."
                )
            );
            thinkingType = "adaptive";
        }

        var defaultPrefixMismatch = isAnthropicModel
            ? capabilities.DefaultPrefixMismatchBehavior
            : null;
        if (defaultPrefixMismatch != null)
        {
            thinkingType ??= "adaptive";
        }

        var isThinkingEnabled =
            thinkingType == "enabled"
            || thinkingType == "adaptive"
            || thinkingType == "between_tools";

        var structuredOutputMode = ReadStructuredOutputMode(
            bedrock,
            ReadProviderOptions(options.ProviderOptions, "anthropic")
        );

        if (
            structuredOutputMode == "jsonTool"
            && additional?["output_config"] is JsonObject existingOutputConfig
        )
        {
            existingOutputConfig.Remove("format");
            if (existingOutputConfig.Count == 0)
            {
                additional.Remove("output_config");
            }
        }

        var hasSchema =
            options.JsonSchema is { } schema
            && schema.ValueKind != JsonValueKind.Null
            && schema.ValueKind != JsonValueKind.Undefined;
        var supportsNative =
            AmazonBedrockModelSupport.SupportsNativeStructuredOutput(ModelId)
            && (
                capabilities.SupportsStructuredOutput
                || isThinkingEnabled
                || _modelFamily == AmazonBedrockChatModelFamily.Anthropic
            );
        var useNativeStructuredOutput =
            isAnthropicModel
            && hasSchema
            && (
                structuredOutputMode == "outputFormat"
                || (
                    structuredOutputMode == "auto"
                    && supportsNative
                    && SupportsNativeStructuredOutputSchemaChecker.SupportsNativeStructuredOutputSchema(
                        options.JsonSchema!.Value
                    )
                )
            );
        usesJsonInstruction =
            !useNativeStructuredOutput
            && isAnthropicModel
            && hasSchema
            && (
                capabilities.RejectsForcedToolUse
                || (
                    ModelId.IndexOf("claude-", StringComparison.Ordinal) >= 0
                    && (!capabilities.IsKnownModel || !capabilities.SupportsStructuredOutput)
                    && !AmazonBedrockModelSupport.SupportsNativeStructuredOutput(ModelId)
                    && structuredOutputMode != "jsonTool"
                )
                || (
                    structuredOutputMode != "jsonTool"
                    && !AmazonBedrockModelSupport.SupportsStrictTools(ModelId)
                    && options.Tools is { Count: > 0 }
                )
            );
        usesJsonTool = hasSchema && !useNativeStructuredOutput && !usesJsonInstruction;
        // A strict schema can fail at the end of the message, so tool calls wait for the stop reason.
        deferToolCalls =
            capabilities.StrictSchemaEnforcement
            && (
                useNativeStructuredOutput
                || options.Tools?.Any(tool => !tool.IsProviderDefined && tool.Strict == true)
                    == true
            );

        var tools = options.Tools;
        var toolChoice = options.ToolChoice;
        if (usesJsonTool)
        {
            // The JSON-tool fallback limits which application tools are available:
            // `none` sends only the JSON response tool, a named choice only that application tool.
            var list = new List<LanguageModelTool>(
                (tools ?? Array.Empty<LanguageModelTool>()).Where(tool =>
                    options.ToolChoice?.Type != "none"
                    && (
                        options.ToolChoice is not ToolChoice.NamedChoice named
                        || tool.Name == named.ToolName
                    )
                )
            )
            {
                new LanguageModelTool(
                    JsonToolName,
                    "Respond with a JSON object.",
                    options.JsonSchema!.Value
                ),
            };
            tools = list;
            toolChoice = ToolChoice.Required;
        }

        var toolConfig = AmazonBedrockTools.Prepare(
            ModelId,
            tools,
            toolChoice,
            _modelFamily,
            reasoningConfig?.BudgetTokens,
            ReadBool(
                ReadProviderOptions(options.ProviderOptions, "anthropic"),
                "disableParallelToolUse"
            ),
            capabilities.RejectsForcedToolUse,
            capabilities.StrictSchemaEnforcement,
            out var toolWarnings,
            out var additionalTools,
            out var betas
        );
        warnings.AddRange(toolWarnings);
        if (additionalTools != null)
        {
            additional ??= new JsonObject();
            foreach (var entry in additionalTools)
            {
                additional[entry.Key] = entry.Value?.DeepClone();
            }
        }

        if (defaultPrefixMismatch != null)
        {
            betas.Add("thinking-binding-controls-2026-08-01");
        }

        var hasUserBetas =
            bedrock is { ValueKind: JsonValueKind.Object } bedrockOptions
            && bedrockOptions.TryGetProperty("anthropicBeta", out var existingBetas)
            && existingBetas.ValueKind == JsonValueKind.Array;
        if (betas.Count > 0 || hasUserBetas)
        {
            var requestedBetas = hasUserBetas
                ? (JsonArray?)bedrock!.Value.GetProperty("anthropicBeta").ToNode()
                : additional?["anthropic_beta"] as JsonArray;
            var mergedBetas = new JsonArray();
            var seenBetas = new HashSet<string>(StringComparer.Ordinal);
            foreach (
                var beta in (requestedBetas ?? [])
                    .Select(node => node?.DeepClone())
                    .Concat(betas.Select(beta => (JsonNode?)JsonValue.Create(beta)))
            )
            {
                if (seenBetas.Add(beta?.StringifyJson() ?? "null"))
                {
                    mergedBetas.Add(beta);
                }
            }

            additional ??= new JsonObject();
            additional["anthropic_beta"] = mergedBetas;
        }

        var thinkingBudget = thinkingType == "enabled" ? reasoningConfig?.BudgetTokens : null;
        var isAnthropicThinkingEnabled = isAnthropicModel && isThinkingEnabled;
        var maxTokens = options.MaxOutputTokens;

        if (isAnthropicThinkingEnabled)
        {
            if (thinkingBudget is { } budget)
            {
                maxTokens = maxTokens is { } current ? current + budget : budget + 4096;
                additional ??= new JsonObject();
                additional["thinking"] = new JsonObject
                {
                    ["type"] = "enabled",
                    ["budget_tokens"] = budget,
                };
            }
            else if (thinkingType == "adaptive")
            {
                var thinking = new JsonObject { ["type"] = "adaptive" };
                if (defaultPrefixMismatch is { } behavior)
                {
                    var requested = additional?["thinking"] as JsonObject;
                    thinking["block_binding"] = requested?["block_binding"]?.DeepClone()
                        ?? new JsonObject
                        {
                            ["prefix_mismatch_behavior"] = ProviderOptionsJson.Lower(behavior),
                        };
                    if (requested?["display"] is { } requestedDisplay)
                    {
                        thinking["display"] = requestedDisplay.DeepClone();
                    }
                }

                if (reasoningConfig?.Display != null)
                {
                    thinking["display"] = reasoningConfig.Display;
                }

                additional ??= new JsonObject();
                additional["thinking"] = thinking;
            }
            else if (thinkingType == "between_tools")
            {
                additional ??= new JsonObject();
                additional["thinking"] = new JsonObject { ["type"] = thinkingType };
            }
        }
        else if (isAnthropicModel && thinkingType == "disabled")
        {
            additional ??= new JsonObject();
            additional["thinking"] = new JsonObject { ["type"] = thinkingType };
        }
        else if (!isAnthropicModel)
        {
            if (reasoningConfig?.BudgetTokens != null)
            {
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "budgetTokens",
                        "budgetTokens applies only to Anthropic models on Bedrock and will be ignored for this model."
                    )
                );
            }

            if (thinkingType == "adaptive")
            {
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "adaptive thinking",
                        "adaptive thinking type applies only to Anthropic models on Bedrock."
                    )
                );
            }
        }

        if (maxReasoningEffort != null)
        {
            additional ??= new JsonObject();
            if (isAnthropicModel)
            {
                var outputConfig = additional["output_config"] as JsonObject ?? new JsonObject();
                outputConfig["effort"] = maxReasoningEffort;
                additional["output_config"] = outputConfig;
            }
            else if (
                reasoningEffortField
                is AmazonBedrockReasoningEffortField.ReasoningEffortFlat
                    or AmazonBedrockReasoningEffortField.ReasoningEffort
                    or AmazonBedrockReasoningEffortField.ReasoningEffortLowMax
            )
            {
                // gpt-oss models expect a flat `reasoning_effort`; GPT-5.x models expect a nested `reasoning.effort`.
                if (reasoningEffortField == AmazonBedrockReasoningEffortField.ReasoningEffortFlat)
                {
                    additional["reasoning_effort"] = maxReasoningEffort;
                }
                else
                {
                    var reasoning = additional["reasoning"] as JsonObject ?? new JsonObject();
                    reasoning["effort"] = maxReasoningEffort;
                    additional["reasoning"] = reasoning;
                }
            }
            else
            {
                // Other models, such as Nova 2, use the reasoningConfig format.
                var novaConfig = new JsonObject();
                if (thinkingType != null && thinkingType != "adaptive")
                {
                    novaConfig["type"] = thinkingType;
                }

                if (thinkingBudget is { } novaBudget)
                {
                    novaConfig["budgetTokens"] = novaBudget;
                }

                novaConfig["maxReasoningEffort"] = maxReasoningEffort;
                additional["reasoningConfig"] = novaConfig;

                if (
                    thinkingType == "enabled"
                    && maxReasoningEffort is "high" or "xhigh" or "max"
                    && maxTokens != null
                )
                {
                    maxTokens = null;
                    warnings.Add(
                        new CallWarning(
                            "unsupported",
                            "maxOutputTokens",
                            "maxOutputTokens is not supported by "
                                + ModelId
                                + " when high reasoning is enabled and will be ignored"
                        )
                    );
                }
            }
        }

        if (useNativeStructuredOutput)
        {
            additional ??= new JsonObject();
            var outputConfig = additional["output_config"] as JsonObject ?? new JsonObject();
            outputConfig["format"] = new JsonObject
            {
                ["type"] = "json_schema",
                ["schema"] = AnthropicJsonSchema.Sanitize(options.JsonSchema!.Value),
            };
            additional["output_config"] = outputConfig;
        }

        if (isAnthropicThinkingEnabled)
        {
            if (temperature != null)
            {
                temperature = null;
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "temperature",
                        "temperature is not supported when thinking is enabled"
                    )
                );
            }

            if (topP != null)
            {
                topP = null;
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "topP",
                        "topP is not supported when thinking is enabled"
                    )
                );
            }

            if (topK != null)
            {
                topK = null;
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "topK",
                        "topK is not supported when thinking is enabled"
                    )
                );
            }
        }

        if (
            rejectedSettings.HasFlag(AmazonBedrockRejectedSetting.Temperature)
            && temperature != null
        )
        {
            temperature = null;
            warnings.Add(RejectedSettingWarning("temperature"));
        }

        if (rejectedSettings.HasFlag(AmazonBedrockRejectedSetting.TopP) && topP != null)
        {
            topP = null;
            warnings.Add(RejectedSettingWarning("topP"));
        }

        if (
            rejectedSettings.HasFlag(AmazonBedrockRejectedSetting.StopSequences)
            && stopSequences != null
        )
        {
            stopSequences = null;
            warnings.Add(RejectedSettingWarning("stopSequences"));
        }

        var prompt = options.Prompt;
        var hasAnyTools =
            toolConfig["tools"] is JsonArray { Count: > 0 } || additionalTools != null;
        if (!hasAnyTools && HasToolContent(prompt))
        {
            prompt = RemoveToolContent(prompt);
            warnings.Add(
                new CallWarning(
                    "unsupported",
                    "toolContent",
                    "Tool calls and results removed from conversation because Bedrock does not support tool content without active tools."
                )
            );
        }

        if (usesJsonInstruction)
        {
            prompt = InjectJsonInstructionIntoMessages(prompt, options.JsonSchema!.Value);
        }

        AmazonBedrockMessages.Convert(ModelId, prompt, out var system, out var messages, warnings);
        var body = new JsonObject { ["messages"] = messages };
        if (system != null)
        {
            body["system"] = system;
        }

        if (additional != null)
        {
            body["additionalModelRequestFields"] = additional;
        }

        if (isAnthropicModel)
        {
            body["additionalModelResponseFieldPaths"] = new JsonArray("/delta/stop_sequence");
        }

        var inference = new JsonObject();
        if (maxTokens is { } max)
        {
            inference["maxTokens"] = max;
        }

        if (temperature is { } temperatureValue)
        {
            inference["temperature"] = temperatureValue;
        }

        if (topP is { } topPValue)
        {
            inference["topP"] = topPValue;
        }

        if (topK is { } topKValue)
        {
            inference["topK"] = topKValue;
        }

        if (stopSequences != null)
        {
            var stop = new JsonArray();
            foreach (var sequence in stopSequences)
            {
                stop.Add(sequence);
            }

            inference["stopSequences"] = stop;
        }

        if (inference.Count > 0)
        {
            body["inferenceConfig"] = inference;
        }

        if (ReadServiceTier(bedrock) is { } serviceTier)
        {
            body["serviceTier"] = new JsonObject { ["type"] = serviceTier };
        }

        var requestMetadata = ReadRequestMetadata(options);
        if (requestMetadata != null)
        {
            body["requestMetadata"] = requestMetadata;
        }

        // Every other provider option, such as guardrailConfig, goes to the request as is.
        if (bedrock is { ValueKind: JsonValueKind.Object } bedrockObject)
        {
            foreach (var property in bedrockObject.EnumerateObject())
            {
                if (!NonPassthroughOptions.Contains(property.Name))
                {
                    body[property.Name] = property.Value.ToNode();
                }
            }
        }

        if (toolConfig.Count > 0)
        {
            body.Remove("toolConfig");
            body["toolConfig"] = toolConfig;
        }

        return body;
    }

    private static readonly HashSet<string> NonPassthroughOptions = new HashSet<string>(
        StringComparer.Ordinal
    )
    {
        "reasoningConfig",
        "additionalModelRequestFields",
        "serviceTier",
        "structuredOutputMode",
        "requestMetadata",
    };

    private static IReadOnlyList<ModelMessage> InjectJsonInstructionIntoMessages(
        IReadOnlyList<ModelMessage> messages,
        JsonElement schema
    )
    {
        var first = messages.Count > 0 ? messages[0] as SystemModelMessage : null;
        var instruction = Vercel.AI.GenerateText.JsonInstructions.InjectJsonInstruction(
            first?.Content,
            schema,
            schemaSuffix: Vercel.AI.GenerateText.JsonInstructionText.From(
                "You MUST answer with only a JSON object that matches the JSON schema above. Do not wrap it in markdown fences or include any other text."
            )
        );
        var result = new List<ModelMessage>
        {
            new SystemModelMessage(instruction, first?.ProviderOptions),
        };
        for (var i = first != null ? 1 : 0; i < messages.Count; i++)
        {
            result.Add(messages[i]);
        }

        return result;
    }

    private static string? ReadAdditionalOutputConfigEffort(JsonObject? additional)
    {
        return
            additional?["output_config"] is JsonObject outputConfig
            && outputConfig["effort"] is JsonValue effort
            && effort.TryGetValue<string>(out var value)
            ? value
            : null;
    }

    private static CallWarning RejectedSettingWarning(string feature) =>
        new(
            "unsupported",
            feature,
            feature + " is not supported by this model on the Converse API"
        );

    private static BedrockReasoningConfig? ResolveReasoningConfig(
        string? reasoning,
        BedrockReasoningConfig? user,
        List<CallWarning> warnings,
        bool isAnthropicModel,
        AmazonBedrockReasoningEffortField reasoningEffortField,
        AnthropicModelCapabilities capabilities
    )
    {
        if (!ReasoningMap.IsCustomReasoning(reasoning))
        {
            return user;
        }

        // Preserve disabled thinking without deriving settings or warnings that will not be sent.
        if (user?.Type == "disabled")
        {
            return new BedrockReasoningConfig { Type = "disabled", Display = user.Display };
        }

        var modelWarnings = new List<ModelWarning>();
        BedrockReasoningConfig? result = user;
        // Reasoning in the `reasoningConfig` field is off unless an effort is sent.
        var isOffWithoutEffort =
            reasoningEffortField == AmazonBedrockReasoningEffortField.ReasoningConfig;
        var sendsPortableReasoning =
            reasoningEffortField != AmazonBedrockReasoningEffortField.Unknown || user != null;
        if (isAnthropicModel)
        {
            if (reasoning == "none")
            {
                result = new BedrockReasoningConfig { Type = "disabled" };
            }
            else if (capabilities.SupportsAdaptiveThinking)
            {
                var effortMap = ReasoningEffortMap.ToDictionary(
                    pair => pair.Key,
                    pair => pair.Value
                );
                if (capabilities.SupportsXhighEffort)
                {
                    effortMap["xhigh"] = "xhigh";
                }

                var effort = user?.MaxReasoningEffort
                    ?? ReasoningMap.MapReasoningToProviderEffort(
                        reasoning!,
                        effortMap,
                        modelWarnings
                    );
                result = new BedrockReasoningConfig
                {
                    Type = "adaptive",
                    MaxReasoningEffort = effort,
                }.MergeUser(user);
            }
            else
            {
                var budget = user?.BudgetTokens
                    ?? ReasoningMap.MapReasoningToProviderBudget(
                        reasoning!,
                        capabilities.MaxOutputTokens,
                        capabilities.MaxOutputTokens,
                        modelWarnings
                    );
                result = new BedrockReasoningConfig
                {
                    Type = "enabled",
                    BudgetTokens = budget,
                }.MergeUser(user);
            }
        }
        else if (reasoning == "none" && isOffWithoutEffort)
        {
            // Nova 2 reasoning is disabled unless a reasoning effort is sent, so there is nothing to add.
        }
        else
        {
            if (sendsPortableReasoning)
            {
                // OpenAI efforts such as "none" are sent as reasoning_effort even though they are not accepted
                // in the reasoningConfig provider option.
                var effort = user?.MaxReasoningEffort
                    ?? ReasoningMap.MapReasoningToProviderEffort(
                        reasoning,
                        ReasoningEffortMaps[reasoningEffortField],
                        modelWarnings
                    );
                result = new BedrockReasoningConfig
                {
                    Type = isOffWithoutEffort ? "enabled" : null,
                    MaxReasoningEffort = effort,
                }.MergeUser(user);
            }
            else
            {
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "reasoning",
                        "Portable reasoning is not supported for this model and will be ignored. If the model supports a provider-specific reasoning configuration, use providerOptions.amazonBedrock.reasoningConfig."
                    )
                );
            }
        }

        foreach (var warning in modelWarnings)
        {
            switch (warning)
            {
                case UnsupportedWarning unsupported:
                    warnings.Add(
                        new CallWarning("unsupported", unsupported.Feature, unsupported.Details)
                    );
                    break;
                case CompatibilityWarning compatibility:
                    warnings.Add(
                        new CallWarning(
                            "compatibility",
                            compatibility.Feature,
                            compatibility.Details
                        )
                    );
                    break;
            }
        }

        return result;
    }

    // Effort maps only list the supported levels. Other levels are mapped to the closest supported level by
    // ReasoningMap.MapReasoningToProviderEffort.
    private static readonly IReadOnlyDictionary<string, string> ReasoningEffortMap = new Dictionary<
        string,
        string
    >
    {
        { "low", "low" },
        { "medium", "medium" },
        { "high", "high" },
        { "max", "max" },
    };

    private static readonly IReadOnlyDictionary<string, string> NovaReasoningEffortMap =
        new Dictionary<string, string>
        {
            { "low", "low" },
            { "medium", "medium" },
            { "high", "high" },
        };

    private static readonly IReadOnlyDictionary<string, string> OpenAIGptOssReasoningEffortMap =
        new Dictionary<string, string>
        {
            { "low", "low" },
            { "medium", "medium" },
            { "high", "high" },
        };

    // Amazon Ergo always reasons, so it has no 'none' or 'minimal' effort.
    private static readonly IReadOnlyDictionary<string, string> AmazonErgoReasoningEffortMap =
        new Dictionary<string, string>
        {
            { "low", "low" },
            { "medium", "medium" },
            { "high", "high" },
            { "xhigh", "xhigh" },
            { "max", "max" },
        };

    // The reasoning efforts of other OpenAI models are not known, so reasoning values are sent directly.
    private static readonly IReadOnlyDictionary<string, string> OpenAIReasoningEffortMap =
        new Dictionary<string, string>
        {
            { "none", "none" },
            { "minimal", "minimal" },
            { "low", "low" },
            { "medium", "medium" },
            { "high", "high" },
            { "xhigh", "xhigh" },
            { "max", "max" },
        };

    /// <summary>The efforts accepted by each request field that carries the effort. Maps to <c>reasoningEffortMaps</c>.</summary>
    private static readonly IReadOnlyDictionary<
        AmazonBedrockReasoningEffortField,
        IReadOnlyDictionary<string, string>
    > ReasoningEffortMaps = new Dictionary<
        AmazonBedrockReasoningEffortField,
        IReadOnlyDictionary<string, string>
    >
    {
        [AmazonBedrockReasoningEffortField.ReasoningEffort] = OpenAIReasoningEffortMap,
        [AmazonBedrockReasoningEffortField.ReasoningEffortLowMax] = AmazonErgoReasoningEffortMap,
        [AmazonBedrockReasoningEffortField.ReasoningEffortFlat] = OpenAIGptOssReasoningEffortMap,
        [AmazonBedrockReasoningEffortField.ReasoningConfig] = NovaReasoningEffortMap,
        [AmazonBedrockReasoningEffortField.Unknown] = ReasoningEffortMap,
    };

    /// <summary>Reads provider options from <c>amazonBedrock</c>, then <c>bedrock</c>, then <c>amazon-bedrock</c>.</summary>
    private static JsonElement? ReadBedrockOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        // The keys are aliases: the first present one wins as a whole.
        var resolved = ProviderOptionsResolver.Resolve<JsonElement>(
            providerOptions
                ?.Where(pair => pair.Value.ValueKind == JsonValueKind.Object)
                .ToDictionary(pair => pair.Key, pair => pair.Value),
            new[] { "amazonBedrock", "bedrock", "amazon-bedrock" },
            ProviderOptionsResolution.First,
            element => element
        );
        return resolved.Namespaces.Count == 0 ? null : resolved.Options;
    }

    private static JsonElement? ReadProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string key
    )
    {
        if (
            providerOptions != null
            && providerOptions.TryGetValue(key, out var value)
            && value.ValueKind == JsonValueKind.Object
        )
        {
            return value;
        }

        return null;
    }

    private static bool? ReadBool(JsonElement? element, string name)
    {
        if (
            element is { } value
            && value.TryGetProperty(name, out var property)
            && property.ValueKind is JsonValueKind.True or JsonValueKind.False
        )
        {
            return property.GetBoolean();
        }

        return null;
    }

    private static string? ReadString(JsonElement? element, string name)
    {
        if (
            element is { } value
            && value.TryGetProperty(name, out var property)
            && property.ValueKind == JsonValueKind.String
        )
        {
            return property.GetStringValue();
        }

        return null;
    }

    private static string ReadStructuredOutputMode(JsonElement? bedrock, JsonElement? anthropic)
    {
        string? selected = null;
        foreach (var source in new[] { bedrock, anthropic })
        {
            if (
                source is not { ValueKind: JsonValueKind.Object } value
                || !value.TryGetProperty("structuredOutputMode", out var mode)
            )
            {
                continue;
            }

            if (
                mode.ValueKind != JsonValueKind.String
                || mode.GetStringValue() is not ("outputFormat" or "jsonTool" or "auto")
            )
            {
                throw new ArgumentException(
                    "Bedrock structuredOutputMode must be one of outputFormat, jsonTool, or auto."
                );
            }

            selected ??= mode.GetStringValue();
        }

        return selected ?? "auto";
    }

    private static string? ReadServiceTier(JsonElement? bedrock)
    {
        if (
            bedrock is not { } value
            || !value.TryGetProperty("serviceTier", out var tier)
            || tier.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        var name = tier.ValueKind == JsonValueKind.String ? tier.GetStringValue() : null;
        if (name is not ("reserved" or "priority" or "default" or "flex"))
        {
            throw new ArgumentException(
                "Bedrock serviceTier must be one of reserved, priority, default, or flex."
            );
        }

        return name;
    }

    private static string FormatNumber(double value) =>
        value.ToString(CultureInfo.InvariantCulture);

    private static JsonObject? ReadAdditionalModelRequestFields(JsonElement? bedrock)
    {
        if (
            bedrock is { } value
            && value.TryGetProperty("additionalModelRequestFields", out var fields)
            && fields.ValueKind == JsonValueKind.Object
        )
        {
            return fields.ToNode() as JsonObject;
        }

        return null;
    }

    private sealed class BedrockReasoningConfig
    {
        public string? Type { get; set; }

        public int? BudgetTokens { get; set; }

        public string? MaxReasoningEffort { get; set; }

        public string? Display { get; set; }

        public static BedrockReasoningConfig? Read(JsonElement? bedrock)
        {
            if (
                bedrock is not { } value
                || !value.TryGetProperty("reasoningConfig", out var config)
                || config.ValueKind != JsonValueKind.Object
            )
            {
                return null;
            }

            var result = new BedrockReasoningConfig
            {
                Type = ReadString(config, "type"),
                MaxReasoningEffort = ReadString(config, "maxReasoningEffort"),
                Display = ReadString(config, "display"),
            };
            if (
                config.TryGetProperty("budgetTokens", out var budget)
                && budget.ValueKind == JsonValueKind.Number
                && budget.TryGetInt32(out var tokens)
            )
            {
                result.BudgetTokens = tokens;
            }

            return result;
        }

        /// <summary>Returns a copy of this derived config with every field the user set laid over it.</summary>
        public BedrockReasoningConfig MergeUser(BedrockReasoningConfig? user)
        {
            return new BedrockReasoningConfig
            {
                Type = user?.Type ?? Type,
                BudgetTokens = user?.BudgetTokens ?? BudgetTokens,
                MaxReasoningEffort = user?.MaxReasoningEffort ?? MaxReasoningEffort,
                Display = user?.Display ?? Display,
            };
        }
    }

    /// <summary>Reads <c>requestMetadata</c> from <c>amazon-bedrock</c>, then <c>amazonBedrock</c>, then <c>bedrock</c>.</summary>
    private static JsonObject? ReadRequestMetadata(LanguageModelCallOptions options)
    {
        var providerOptions = options.ProviderOptions;
        if (providerOptions == null)
        {
            return null;
        }

        JsonElement provider;
        if (
            !providerOptions.TryGetValue("amazon-bedrock", out provider)
            && !providerOptions.TryGetValue("amazonBedrock", out provider)
            && !providerOptions.TryGetValue("bedrock", out provider)
        )
        {
            return null;
        }

        if (
            provider.ValueKind != JsonValueKind.Object
            || !provider.TryGetProperty("requestMetadata", out var metadata)
        )
        {
            return null;
        }

        if (metadata.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException(
                "Bedrock requestMetadata must be a JSON object whose values are strings."
            );
        }

        var result = new JsonObject();
        foreach (var property in metadata.EnumerateObject())
        {
            if (property.Value.ValueKind != JsonValueKind.String)
            {
                throw new ArgumentException(
                    "Bedrock requestMetadata must be a JSON object whose values are strings."
                );
            }

            var value = property.Value.GetStringValue();
            if (value == null)
            {
                throw new ArgumentException(
                    "Bedrock requestMetadata must be a JSON object whose values are strings."
                );
            }

            result[property.Name] = value;
        }

        return result;
    }

    private LanguageModelGenerateResult Parse(
        JsonElement root,
        IReadOnlyList<CallWarning> warnings,
        IReadOnlyDictionary<string, string> headers,
        bool usesJsonTool,
        bool usesJsonInstruction
    )
    {
        var extractor = usesJsonInstruction ? new JsonObjectTextExtractor() : null;
        var isMistral = AmazonBedrockToolIds.IsMistralModel(ModelId);
        var content = new List<GeneratedContent>();
        var jsonTool = false;
        if (
            root.TryGetProperty("output", out var output)
            && output.TryGetProperty("message", out var message)
            && message.TryGetProperty("content", out var parts)
        )
        {
            var schemaFailed = ReadString(root, "stopReason") == "schema_enforcement_failed";
            foreach (var part in parts.EnumerateArray())
            {
                // Only the reasoning of a response that failed schema enforcement is usable.
                if (schemaFailed && !Present(part, "reasoningContent"))
                {
                    continue;
                }

                if (
                    part.TryGetProperty("text", out var text)
                    && text.ValueKind == JsonValueKind.String
                )
                {
                    content.Add(
                        new GeneratedText(Extract(extractor, text.GetStringValue() ?? string.Empty))
                    );
                }
                else if (
                    part.TryGetProperty("citationsContent", out var citations)
                    && citations.TryGetProperty("content", out var cited)
                    && cited.ValueKind == JsonValueKind.Array
                )
                {
                    foreach (var citedPart in cited.EnumerateArray())
                    {
                        if (
                            citedPart.TryGetProperty("text", out var citedText)
                            && citedText.ValueKind == JsonValueKind.String
                        )
                        {
                            content.Add(
                                new GeneratedText(
                                    Extract(extractor, citedText.GetStringValue() ?? string.Empty)
                                )
                            );
                        }
                    }
                }

                if (
                    part.TryGetProperty("reasoningContent", out var reasoning)
                    && reasoning.ValueKind == JsonValueKind.Object
                )
                {
                    if (
                        reasoning.TryGetProperty("reasoningText", out var reasoningText)
                        && reasoningText.ValueKind == JsonValueKind.Object
                        && reasoningText.TryGetProperty("text", out var reasoningValue)
                    )
                    {
                        var signature = ReadString(reasoningText, "signature");
                        content.Add(
                            new GeneratedReasoning(
                                reasoningValue.GetStringValue() ?? string.Empty,
                                string.IsNullOrEmpty(signature)
                                    ? null
                                    : ReasoningMetadata("signature", signature!)
                            )
                        );
                    }
                    else if (
                        reasoning.TryGetProperty("redactedReasoning", out var redactedReasoning)
                        && redactedReasoning.ValueKind == JsonValueKind.Object
                    )
                    {
                        content.Add(
                            new GeneratedReasoning(
                                string.Empty,
                                ReasoningMetadata(
                                    "redactedData",
                                    ReadString(redactedReasoning, "data") ?? string.Empty
                                )
                            )
                        );
                    }
                    else if (ReadString(reasoning, "redactedContent") is { } redactedContent)
                    {
                        content.Add(
                            new GeneratedReasoning(
                                string.Empty,
                                ReasoningMetadata("redactedContent", redactedContent)
                            )
                        );
                    }
                }

                if (
                    part.TryGetProperty("toolUse", out var toolUse)
                    && toolUse.ValueKind == JsonValueKind.Object
                )
                {
                    var name = toolUse.TryGetProperty("name", out var nameElement)
                        ? nameElement.GetStringValue() ?? "tool"
                        : "tool";
                    if (usesJsonTool && string.Equals(name, JsonToolName, StringComparison.Ordinal))
                    {
                        jsonTool = true;
                        var json = toolUse.TryGetProperty("input", out var jsonInput)
                            ? jsonInput.StringifyJson()
                            : "{}";
                        content.Add(new GeneratedText(json));
                        continue;
                    }

                    var id = toolUse.TryGetProperty("toolUseId", out var idElement)
                        ? idElement.GetStringValue()
                        : null;
                    if (string.IsNullOrEmpty(id))
                    {
                        id = _provider.GenerateId();
                    }

                    var input = toolUse.TryGetProperty("input", out var inputElement)
                        ? inputElement.StringifyJson()
                        : "{}";
                    content.Add(
                        new GeneratedToolCall(
                            AmazonBedrockToolIds.Normalize(id, isMistral),
                            name,
                            input
                        )
                    );
                }
            }
        }

        var raw = root.TryGetProperty("stopReason", out var stop)
            ? stop.GetStringValue()
            : "end_turn";

        JsonElement? usageElement = root.TryGetProperty("usage", out var usageProperty)
            ? usageProperty
            : null;
        var usage = AmazonBedrockUsage.Convert(usageElement);
        string? responseId = null;
        if (headers.TryGetValue("x-amzn-requestid", out var requestId))
        {
            responseId = requestId;
        }

        string? stopSequence = null;
        if (
            root.TryGetProperty("additionalModelResponseFields", out var extra)
            && extra.ValueKind == JsonValueKind.Object
            && extra.TryGetProperty("delta", out var delta)
            && delta.ValueKind == JsonValueKind.Object
            && delta.TryGetProperty("stop_sequence", out var stopValue)
            && stopValue.ValueKind == JsonValueKind.String
        )
        {
            stopSequence = stopValue.GetStringValue();
        }

        var payload = new JsonObject();
        foreach (var name in new[] { "trace", "performanceConfig", "serviceTier" })
        {
            if (
                root.TryGetProperty(name, out var field)
                && field.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined)
                && (name != "trace" || field.ValueKind == JsonValueKind.Object)
            )
            {
                payload[name] = field.ToNode();
            }
        }

        if (usageElement is { ValueKind: JsonValueKind.Object } usageObject)
        {
            var cacheUsage = new JsonObject();
            foreach (var name in new[] { "cacheWriteInputTokens", "cacheDetails" })
            {
                if (
                    usageObject.TryGetProperty(name, out var field)
                    && field.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined)
                )
                {
                    cacheUsage[name] = field.ToNode();
                }
            }

            if (cacheUsage.Count > 0)
            {
                payload["usage"] = cacheUsage;
            }
        }

        if (jsonTool)
        {
            payload["isJsonResponseFromTool"] = true;
        }

        payload["stopSequence"] = stopSequence;
        var metadata = new JsonObject
        {
            ["amazonBedrock"] = payload,
            ["bedrock"] = payload.DeepClone(),
        };
        var document = metadata.ToElement();
        JsonElement? providerMetadata = document;

        return new LanguageModelGenerateResult(
            content,
            MapFinishReason(raw, jsonTool),
            usage,
            raw,
            warnings,
            responseId,
            providerMetadata,
            responseHeaders: headers
        );
    }

    private static string Extract(JsonObjectTextExtractor? extractor, string text) =>
        extractor?.Process(text) ?? text;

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

/// <summary>Registers Bedrock.</summary>
public static class AmazonBedrockServiceCollectionExtensions
{
    /// <summary>Adds <see cref="AmazonBedrockProvider"/>.</summary>
    public static IServiceCollection AddAmazonBedrock(
        this IServiceCollection services,
        Action<AmazonBedrockOptions>? configure = null
    )
    {
        services.AddHttpClient(AmazonBedrockProvider.ProviderName);
        services.AddSingleton(sp =>
        {
            var options = new AmazonBedrockOptions();
            configure?.Invoke(options);
            return new AmazonBedrockProvider(
                sp.GetRequiredService<IHttpClientFactory>()
                    .CreateClient(AmazonBedrockProvider.ProviderName),
                options
            );
        });
        return services;
    }
}
