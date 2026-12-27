// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Google;

/// <summary>Gemini language model. Posts to <c>models/{id}:generateContent</c>.</summary>
public sealed partial class GoogleLanguageModel : ILanguageModel
{
    /// <summary>The most requests that follow a CONTINUATION response. A model that never stops continuing would loop forever.</summary>
    internal const int MaxContinuationHops = 64;

    private static readonly string ContinuationLimitMessage =
        "The Gemini model kept answering with CONTINUATION after "
        + MaxContinuationHops
        + " continuation requests. Giving up.";

    private readonly GoogleProvider _provider;
    private readonly GoogleLanguageModelConfig? _config;

    /// <summary>Creates a model.</summary>
    public GoogleLanguageModel(GoogleProvider provider, string modelId)
        : this(provider, modelId, null) { }

    /// <summary>
    /// Creates a model with a per-model config (the upstream <c>GoogleLanguageModel</c> config argument). The config's
    /// <see cref="GoogleLanguageModelConfig.Headers"/> replace the provider's headers.
    /// </summary>
    public GoogleLanguageModel(
        GoogleProvider provider,
        string modelId,
        GoogleLanguageModelConfig? config
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _config = config;
    }

    /// <summary>The tool-result download settings: the per-model config wins over the provider's.</summary>
    internal GoogleToolResultDownloadSettings? ToolResultDownloadSettings =>
        _config?.DownloadToolResultFiles is { } files
            ? new GoogleToolResultDownloadSettings(
                files.MaxBytes,
                files.SupportsGoogleCloudStorageUrls,
                files.Fetch
            )
            : _provider.ToolResultDownloadSettings;

    /// <summary>
    /// Serializes the model id and its config (provider id, endpoint, resolved request headers and
    /// <c>downloadToolResultFiles</c>) for a workflow boundary. Maps to <c>[WORKFLOW_SERIALIZE]</c>. The HTTP client
    /// and <see cref="DownloadToolResultFilesConfig.Fetch"/> are not serialized. Headers that need asynchronous work throw
    /// <see cref="SerializationError"/>.
    /// </summary>
    public SerializedModelOptions Serialize()
    {
        var pending = _config is null
            ? _provider.HeadersAsync(CancellationToken.None)
            : ResolveConfigHeadersAsync(_config);
        if (!pending.IsCompleted)
        {
            throw new SerializationError("Cannot serialize asynchronous model options.");
        }

        var headers = new Dictionary<string, string>();
        foreach (var pair in pending.GetAwaiter().GetResult())
        {
            if (pair.Value != null)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        var config = new Dictionary<string, object?>
        {
            ["provider"] = Provider,
            ["baseURL"] = _config?.BaseUrl ?? _provider.Options.BaseUrl,
            ["headers"] = headers,
        };
        if (ToolResultDownloadSettings is { } files)
        {
            config["downloadToolResultFiles"] = new Dictionary<string, object?>
            {
                ["maxBytes"] = files.MaxBytes,
                ["supportsGoogleCloudStorageUrls"] = files.SupportsGoogleCloudStorageUrls,
            };
        }

        return ModelOptionsSerialization.SerializeModelOptions(ModelId, config);
    }

    /// <summary>
    /// Restores a model from <see cref="Serialize"/>. Maps to <c>[WORKFLOW_DESERIALIZE]</c>. Pass <paramref name="httpClient"/> to
    /// send the requests through a custom handler.
    /// </summary>
    public static GoogleLanguageModel Deserialize(
        SerializedModelOptions options,
        HttpClient? httpClient = null
    )
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        if (options.Config.TryGetValue("headers", out var rawHeaders))
        {
            foreach (var pair in AsObject(rawHeaders))
            {
                if (AsString(pair.Value) is { } value)
                {
                    headers[pair.Key] = value;
                }
            }
        }

        var baseUrl =
            options.Config.TryGetValue("baseURL", out var url) && AsString(url) is { } text
                ? text
                : new GoogleOptions().BaseUrl ?? string.Empty;
        var providerId =
            options.Config.TryGetValue("provider", out var id) && AsString(id) is { } name
                ? name
                : "google.generative-ai";
        var config = new GoogleLanguageModelConfig(providerId, baseUrl, _ =>
            Task.FromResult<IReadOnlyDictionary<string, string?>>(headers)
        );
        if (
            options.Config.TryGetValue("downloadToolResultFiles", out var raw)
            && AsObject(raw) is { Count: > 0 } files
        )
        {
            config.DownloadToolResultFiles = new DownloadToolResultFilesConfig(
                files.TryGetValue("maxBytes", out var max) ? AsLong(max) : 0,
                files.TryGetValue("supportsGoogleCloudStorageUrls", out var gs) && AsBool(gs)
            );
        }

        var providerOptions = new GoogleOptions { BaseUrl = baseUrl };
        if (
            headers.TryGetValue("x-goog-api-key", out var apiKey)
            && !string.IsNullOrWhiteSpace(apiKey)
        )
        {
            providerOptions.ApiKey = apiKey;
        }

        var provider = new GoogleProvider(httpClient ?? new HttpClient(), providerOptions);
        return new GoogleLanguageModel(provider, options.ModelId, config);
    }

    private static Task<Dictionary<string, string?>> ResolveConfigHeadersAsync(
        GoogleLanguageModelConfig config
    )
    {
        var pending = config.Headers(CancellationToken.None);
        if (!pending.IsCompleted)
        {
            throw new SerializationError("Cannot serialize asynchronous model options.");
        }

        return Task.FromResult(
            (pending.GetAwaiter().GetResult() ?? new Dictionary<string, string?>()).ToDictionary(
                pair => pair.Key,
                pair => pair.Value
            )
        );
    }

    private static string? AsString(object? value) =>
        value switch
        {
            string text => text,
            JsonElement { ValueKind: JsonValueKind.String } element => element.GetStringValue(),
            _ => null,
        };

    private static long AsLong(object? value) =>
        value switch
        {
            long number => number,
            int number => number,
            JsonElement { ValueKind: JsonValueKind.Number } element => element.GetInt64(),
            _ => 0,
        };

    private static bool AsBool(object? value) =>
        value switch
        {
            bool flag => flag,
            JsonElement { ValueKind: JsonValueKind.True } => true,
            _ => false,
        };

    private static Dictionary<string, object?> AsObject(object? value)
    {
        var result = new Dictionary<string, object?>();
        switch (value)
        {
            case JsonElement { ValueKind: JsonValueKind.Object } element:
                foreach (var property in element.EnumerateObject())
                {
                    result[property.Name] = property.Value;
                }

                break;
            case IEnumerable<KeyValuePair<string, string>> strings:
                foreach (var pair in strings)
                {
                    result[pair.Key] = pair.Value;
                }

                break;
            case IEnumerable<KeyValuePair<string, object?>> objects:
                foreach (var pair in objects)
                {
                    result[pair.Key] = pair.Value;
                }

                break;
        }

        return result;
    }

    /// <inheritdoc />
    public string SpecificationVersion
    {
        get { return "V4"; }
    }

    /// <inheritdoc />
    public string Provider
    {
        get { return _config?.Provider ?? _provider.ModelProvider; }
    }

    /// <inheritdoc />
    public string ModelId { get; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls => _provider.GetSupportedUrls(ModelId);

    /// <summary>Builds the generateContent body without sending it.</summary>
    public GooglePreparedRequest Prepare(LanguageModelCallOptions options, bool streaming)
    {
        return GoogleRequest.Prepare(
            ModelId,
            Provider,
            options,
            streaming,
            ToolResultDownloadSettings?.SupportsGoogleCloudStorageUrls ?? false
        );
    }

    private async Task<LanguageModelCallOptions> DownloadToolResultFilesAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var settings = ToolResultDownloadSettings;
        if (settings is null)
        {
            return options;
        }

        var supported =
            settings.SupportsGoogleCloudStorageUrls
            && GoogleModelCatalog
                .GetGoogleLanguageModelEntry(ModelId)
                .Capabilities.Tools.FunctionResponseParts
                ? GoogleMessages.GoogleCloudStorageFunctionResponseUrls
                : null;
        var prompt = await DownloadToolResultFiles
            .DownloadToolResultFilesAsync(
                options.Prompt,
                cancellationToken,
                settings.MaxBytes,
                settings.Fetch,
                supported
            )
            .ConfigureAwait(false);
        if (ReferenceEquals(prompt, options.Prompt))
        {
            return options;
        }

        var copy = options.Copy();
        copy.Prompt = prompt;
        return copy;
    }

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = await DownloadToolResultFilesAsync(
                options ?? new LanguageModelCallOptions(),
                cancellationToken
            )
            .ConfigureAwait(false);
        var prepared = Prepare(options, false);
        var headers = await HeadersAsync(options, prepared, cancellationToken)
            .ConfigureAwait(false);
        var context = Context(prepared);
        var response = await PostAsync(prepared.Body, headers, cancellationToken)
            .ConfigureAwait(false);

        // Gemini 4 long decode: a request that reaches the per-request cap while maxOutputTokens budget remains finishes
        // with CONTINUATION. Resend the same request with the continuation token and combine the content of all requests.
        // Usage is summed across requests. The first request's prompt token count is kept for context window checks.
        var content = new List<GeneratedContent>();
        var groundingPerRequest = new List<JsonElement?>();
        JsonElement? usage = null;
        int? firstPromptTokenCount = null;
        var isContinued = false;
        var hops = 0;
        string? candidateToken;
        JsonNode? last;
        while (true)
        {
            using (var parsed = ResponseHandlers.ParseJsonResponseDocument(response))
            {
                last = parsed.RootElement.ToNode();
            }

#pragma warning disable RS0030 // JSON the SDK wrote.
            using var document = JsonStrings.ParseDocument(last?.StringifyJson() ?? "{}");
#pragma warning restore RS0030
            var root = document.RootElement;
            var candidate = FirstCandidate(root);
            groundingPerRequest.Add(
                candidate is { } grounded
                && grounded.TryGetProperty("groundingMetadata", out var groundingValue)
                && groundingValue.ValueKind != JsonValueKind.Null
                    ? groundingValue.Clone()
                    : null
            );
            candidateToken = candidate is { } found
                ? GoogleJson.String(found, "continuationToken")
                : null;
            var hopUsage =
                root.ValueKind == JsonValueKind.Object
                && root.TryGetProperty("usageMetadata", out var usageValue)
                    ? usageValue.Clone()
                    : (JsonElement?)null;
            if (
                !isContinued
                && hopUsage is { ValueKind: JsonValueKind.Object } first
                && first.TryGetProperty("promptTokenCount", out var promptCount)
                && promptCount.TryGetInt32(out var promptTokens)
            )
            {
                firstPromptTokenCount = promptTokens;
            }

            usage = GoogleUsage.Add(usage, hopUsage);
            var next =
                candidate is { } hop && GoogleJson.String(hop, "finishReason") == "CONTINUATION"
                    ? candidateToken
                    : null;
            if (next == null)
            {
                break;
            }

            if (hops == MaxContinuationHops)
            {
                throw new AiSdkException(ContinuationLimitMessage);
            }

            hops++;
            content.AddRange(GoogleResponse.Parse(root, context).Content);
            isContinued = true;
            var body = (JsonObject)prepared.Body.DeepClone();
            body["continuationToken"] = next;
            response = await PostAsync(body, headers, cancellationToken).ConfigureAwait(false);
        }

        if (isContinued && usage is { } summed && last is JsonObject lastObject)
        {
            lastObject["usageMetadata"] = summed.ToNode();
        }

#pragma warning disable RS0030 // JSON the SDK wrote.
        using var lastDocument = JsonStrings.ParseDocument(last?.StringifyJson() ?? "{}");
#pragma warning restore RS0030
        context.ResponseHeaders = response.Headers;
        var result = GoogleResponse.Parse(lastDocument.RootElement, context);
        content.AddRange(result.Content);
        var metadata = GoogleResponse.WithLongDecode(
            result.ProviderMetadata,
            candidateToken,
            isContinued ? firstPromptTokenCount : null,
            null,
            isContinued ? groundingPerRequest : null
        );
        return new LanguageModelGenerateResult(
            content,
            result.FinishReason,
            result.Usage,
            result.RawFinishReason,
            result.Warnings,
            result.ResponseId,
            metadata,
            response.Body,
            null,
            null,
            response.Headers
        );
    }

    private async Task<ProviderTextResponse> PostAsync(
        JsonObject body,
        Dictionary<string, string?> headers,
        CancellationToken cancellationToken
    )
    {
        return await _provider
            .Http.SendJsonStringAsync(
                HttpMethod.Post,
                Url(":generateContent"),
                GoogleJson.Write(body),
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    private static JsonElement? FirstCandidate(JsonElement root)
    {
        return
            root.ValueKind == JsonValueKind.Object
            && root.TryGetProperty("candidates", out var candidates)
            && candidates.ValueKind == JsonValueKind.Array
            && candidates.GetArrayLength() > 0
            ? candidates[0]
            : null;
    }

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = await DownloadToolResultFilesAsync(
                options ?? new LanguageModelCallOptions(),
                cancellationToken
            )
            .ConfigureAwait(false);
        var prepared = Prepare(options, true);
        var headers = await HeadersAsync(options, prepared, cancellationToken)
            .ConfigureAwait(false);
        var json = GoogleJson.Write(prepared.Body);
        var sse = await _provider
            .Http.OpenSseResponseAsync(
                Url(":streamGenerateContent?alt=sse"),
                json,
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        var stream = StreamAsync(
            options,
            prepared,
            headers,
            sse.Events,
            sse.Headers,
            cancellationToken
        );
        if (prepared.JsonResponseToolName != null)
        {
            stream = JsonResponseTools.ConvertJsonResponseToolStream(
                stream,
                prepared.JsonResponseToolName,
                cancellationToken
            );
        }

        return sse.ToStreamResult(stream, json);
    }

    private async IAsyncEnumerable<LanguageModelStreamPart> StreamAsync(
        LanguageModelCallOptions options,
        GooglePreparedRequest prepared,
        Dictionary<string, string?> headers,
        IAsyncEnumerable<string> firstEvents,
        IReadOnlyDictionary<string, string> responseHeaders,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        yield return new StreamStartStreamPart(Warnings(prepared));
        string? responseId = null;
        var emittedMetadata = false;
        var textId = (string?)null;
        var reasoningId = (string?)null;
        var block = 0;
        // A clean end without the provider's completion signal is interrupted.
        FinishReason finish = FinishReason.Interrupted;
        string? rawFinish = null;
        JsonElement? usageRaw = null;
        // Usage of the completed requests of an automatically continued response.
        JsonElement? continuedUsage = null;
        // Prompt token count of the first request, for context window checks.
        int? initialPromptTokenCount = null;
        string? pendingToken = null;
        string? lastToken = null;
        JsonElement? metadata = null;
        var clientTool = false;
        string? confirmedBlock = null;
        JsonElement? promptFeedback = null;
        // Upstream keeps the last non-null value of these across chunks (lastGroundingMetadata and friends).
        JsonElement? lastGroundingMetadata = null;
        JsonElement? lastUrlContextMetadata = null;
        JsonElement? lastSafetyRatings = null;
        string? lastFinishMessage = null;
        var seenSources = new HashSet<string>(StringComparer.Ordinal);
        // Grounding metadata of each request of an automatically continued response (null when a request had none).
        var groundingPerRequest = new List<JsonElement?>();
        JsonElement? requestGrounding = null;
        var callContext = StreamContext(prepared);
        var activeCalls = new List<StreamingCall>();

        var hop = 0;
        while (true)
        {
            var requestBody = prepared.Body;
            if (pendingToken != null)
            {
                // Resend the same request with the continuation token. The new stream carries only newly generated content.
                requestBody = (JsonObject)prepared.Body.DeepClone();
                requestBody["continuationToken"] = pendingToken;
                pendingToken = null;
            }

            Exception? failure = null;
            // The first request is already open. A continuation sends a new request.
            var enumerator = (
                hop == 0
                    ? firstEvents
                    : _provider.Http.SendSseAsync(
                        Url(":streamGenerateContent?alt=sse"),
                        GoogleJson.Write(requestBody),
                        headers,
                        cancellationToken
                    )
            ).GetAsyncEnumerator(cancellationToken);
            var awaitingFirstEvent = hop > 0;
            try
            {
                while (true)
                {
                    bool moved;
                    try
                    {
                        moved = await enumerator.MoveNextAsync().ConfigureAwait(false);
                    }
                    catch (Exception error)
                        when (hop > 0 && error is not OperationCanceledException)
                    {
                        if (!awaitingFirstEvent)
                        {
                            // The continuation had started, so it did not just end early.
                            finish = FinishReason.Error;
                        }

                        failure = error;
                        break;
                    }

                    if (awaitingFirstEvent)
                    {
                        // The continuation request succeeded (even if its stream is empty). Reset the per-response state in stream order.
                        awaitingFirstEvent = false;
                        finish = FinishReason.Interrupted;
                        rawFinish = null;
                        groundingPerRequest.Add(requestGrounding);
                        requestGrounding = null;
                    }

                    if (!moved)
                    {
                        break;
                    }

                    var data = enumerator.Current;
                    if (options.IncludeRawChunks)
                    {
                        yield return new RawStreamPart(data);
                    }

                    JsonDocument? document = null;
                    var invalidJson = false;
                    try
                    {
                        document = SecureJson.ParseDocument(data);
                    }
                    catch (JsonException)
                    {
                        invalidJson = true;
                    }

                    if (invalidJson || document == null)
                    {
                        if (finish == FinishReason.Interrupted)
                        {
                            finish = FinishReason.Error;
                        }

                        yield return new ErrorStreamPart(
                            "The Gemini stream chunk was not valid JSON."
                        );
                        continue;
                    }

                    using (document)
                    {
                        var root = document.RootElement;
                        if (
                            root.TryGetProperty("error", out var streamError)
                            && streamError.ValueKind == JsonValueKind.Object
                        )
                        {
                            finish = FinishReason.Error;
                            rawFinish = null;
                            yield return new ErrorStreamPart(CreateStreamError(streamError));
                            continue;
                        }

                        InvalidResponseDataException? invalidChunk = null;
                        try
                        {
                            GoogleResponse.ValidateCandidateMetadata(root);
                            // Upstream parses usageMetadata with usageSchema as part of each chunk.
                            if (
                                root.TryGetProperty("usageMetadata", out var chunkUsage)
                                && chunkUsage.ValueKind != JsonValueKind.Null
                            )
                            {
                                GoogleUsage.Validate(chunkUsage);
                            }
                        }
                        catch (InvalidResponseDataException ex)
                        {
                            invalidChunk = ex;
                        }

                        if (invalidChunk != null)
                        {
                            // Upstream only turns an interrupted finish into an error on a failed chunk parse.
                            if (finish == FinishReason.Interrupted)
                            {
                                finish = FinishReason.Error;
                                rawFinish = null;
                            }

                            yield return new ErrorStreamPart(invalidChunk);
                            continue;
                        }

                        if (
                            !emittedMetadata
                            && root.TryGetProperty("responseId", out var id)
                            && id.ValueKind == JsonValueKind.String
                        )
                        {
                            responseId = id.GetStringValue();
                            emittedMetadata = true;
                            yield return new ResponseMetadataStreamPart(
                                responseId,
                                ModelId,
                                _provider.Clock()
                            );
                        }

                        if (
                            root.TryGetProperty("usageMetadata", out var usageElement)
                            && usageElement.ValueKind == JsonValueKind.Object
                        )
                        {
                            usageRaw = usageElement.Clone();
                        }

                        if (
                            root.TryGetProperty("promptFeedback", out var feedback)
                            && confirmedBlock == null
                        )
                        {
                            if (feedback.ValueKind == JsonValueKind.Object)
                            {
                                promptFeedback = feedback.Clone();
                            }

                            var reason = GoogleJson.String(feedback, "blockReason");
                            if (GoogleFinishReason.IsConfirmedPromptBlock(reason))
                            {
                                confirmedBlock = reason;
                                finish = FinishReason.ContentFilter;
                                rawFinish = reason;
                            }
                        }

                        if (
                            confirmedBlock != null
                            || !root.TryGetProperty("candidates", out var candidates)
                            || candidates.GetArrayLength() == 0
                        )
                        {
                            metadata = GoogleResponse
                                .Parse(root, StreamContext(prepared))
                                .ProviderMetadata
                                ?? metadata;
                            continue;
                        }

                        var parsed = GoogleResponse.Parse(root, StreamContext(prepared));
                        metadata = parsed.ProviderMetadata ?? metadata;
                        if (!string.IsNullOrEmpty(parsed.RawFinishReason))
                        {
                            rawFinish = parsed.RawFinishReason;
                            finish = parsed.FinishReason;
                        }

                        TrackLastCandidateMetadata(
                            candidates[0],
                            ref lastGroundingMetadata,
                            ref lastUrlContextMetadata,
                            ref lastSafetyRatings,
                            ref lastFinishMessage
                        );

                        var chunkToken = GoogleJson.String(candidates[0], "continuationToken");
                        if (chunkToken != null)
                        {
                            lastToken = chunkToken;
                        }

                        if (GoogleJson.String(candidates[0], "finishReason") == "CONTINUATION")
                        {
                            // Usage metadata is per request. The next request reports its own usage, so bank the usage of this one.
                            if (
                                continuedUsage == null
                                && usageRaw is { ValueKind: JsonValueKind.Object } firstUsage
                                && firstUsage.TryGetProperty(
                                    "promptTokenCount",
                                    out var promptCount
                                )
                                && promptCount.TryGetInt32(out var promptTokens)
                            )
                            {
                                initialPromptTokenCount = promptTokens;
                            }

                            continuedUsage = GoogleUsage.Add(continuedUsage, usageRaw);
                            usageRaw = null;
                            pendingToken = chunkToken;
                        }

                        if (candidates[0].TryGetProperty("groundingMetadata", out var grounding))
                        {
                            if (grounding.ValueKind == JsonValueKind.Object)
                            {
                                requestGrounding = grounding.Clone();
                            }

                            foreach (
                                var source in GoogleResponse.Sources(
                                    grounding,
                                    StreamContext(prepared),
                                    seenSources
                                )
                            )
                            {
                                yield return source switch
                                {
                                    GeneratedDocumentSource documentSource =>
                                        new DocumentSourceStreamPart(
                                            documentSource.Id,
                                            documentSource.MediaType,
                                            documentSource.Title,
                                            documentSource.Filename,
                                            documentSource.ProviderMetadata
                                        ),
                                    GeneratedSource url => new SourceStreamPart(
                                        url.Id,
                                        url.Url,
                                        url.Title,
                                        url.ProviderMetadata
                                    ),
                                    _ => throw new InvalidOperationException(),
                                };
                            }
                        }

                        // The parts stream in order, so a function call closes the open text or reasoning block and the text that follows it starts a new one.
                        foreach (var item in OrderedParts(candidates[0], callContext))
                        {
                            if (item is JsonElement functionCallPart)
                            {
                                if (IsCompleteFunctionCall(functionCallPart))
                                {
                                    if (textId != null)
                                    {
                                        yield return new TextEndStreamPart(textId);
                                        textId = null;
                                    }

                                    if (reasoningId != null)
                                    {
                                        yield return new ReasoningEndStreamPart(reasoningId);
                                        reasoningId = null;
                                    }
                                }

                                foreach (
                                    var toolPart in FunctionCallParts(
                                        functionCallPart,
                                        callContext,
                                        activeCalls
                                    )
                                )
                                {
                                    if (toolPart is CloseBlocksPart)
                                    {
                                        // A finalized partial-argument call also separates the surrounding blocks.
                                        if (textId != null)
                                        {
                                            yield return new TextEndStreamPart(textId);
                                            textId = null;
                                        }

                                        if (reasoningId != null)
                                        {
                                            yield return new ReasoningEndStreamPart(reasoningId);
                                            reasoningId = null;
                                        }

                                        continue;
                                    }

                                    clientTool |= toolPart is ToolCallStreamPart;
                                    yield return toolPart;
                                }

                                continue;
                            }

                            if (item is EmptySignedPart signed)
                            {
                                if (textId != null)
                                {
                                    yield return new TextDeltaStreamPart(
                                        textId,
                                        string.Empty,
                                        signed.Metadata
                                    );
                                    continue;
                                }

                                if (reasoningId != null)
                                {
                                    yield return new ReasoningEndStreamPart(reasoningId);
                                    reasoningId = null;
                                }

                                // Keep the signature in position without merging later content.
                                var signedId = (block++).ToString(CultureInfo.InvariantCulture);
                                if (signed.Thought)
                                {
                                    yield return new ReasoningStartStreamPart(
                                        signedId,
                                        signed.Metadata
                                    );
                                    yield return new ReasoningDeltaStreamPart(
                                        signedId,
                                        string.Empty,
                                        signed.Metadata
                                    );
                                    yield return new ReasoningEndStreamPart(signedId);
                                }
                                else
                                {
                                    yield return new TextStartStreamPart(signedId, signed.Metadata);
                                    yield return new TextDeltaStreamPart(
                                        signedId,
                                        string.Empty,
                                        signed.Metadata
                                    );
                                    yield return new TextEndStreamPart(signedId);
                                }

                                continue;
                            }

                            var generated = (GeneratedContent)item;
                            if (generated is GoogleReasoning reasoning)
                            {
                                if (textId != null)
                                {
                                    yield return new TextEndStreamPart(textId);
                                    textId = null;
                                }

                                if (reasoningId == null)
                                {
                                    reasoningId = (block++).ToString(CultureInfo.InvariantCulture);
                                    yield return new ReasoningStartStreamPart(
                                        reasoningId,
                                        reasoning.ProviderMetadata
                                    );
                                }

                                yield return new ReasoningDeltaStreamPart(
                                    reasoningId,
                                    reasoning.Text,
                                    reasoning.ProviderMetadata
                                );
                            }
                            else if (generated is GeneratedText text)
                            {
                                if (reasoningId != null)
                                {
                                    yield return new ReasoningEndStreamPart(reasoningId);
                                    reasoningId = null;
                                }

                                if (textId == null)
                                {
                                    textId = (block++).ToString(CultureInfo.InvariantCulture);
                                    yield return new TextStartStreamPart(
                                        textId,
                                        text.ProviderMetadata
                                    );
                                }

                                yield return new TextDeltaStreamPart(
                                    textId,
                                    text.Text,
                                    text.ProviderMetadata
                                );
                            }
                            else if (generated is GoogleToolCall tool)
                            {
                                // Provider-executed calls. Client function calls stream below, after the rest of the chunk.
                                yield return new ToolCallStreamPart(
                                    tool.ToolCallId,
                                    tool.ToolName,
                                    tool.ArgumentsJson,
                                    tool.ProviderMetadata
                                )
                                {
                                    ProviderExecuted = tool.ProviderExecuted,
                                    Dynamic = tool.Dynamic,
                                };
                            }
                            else if (
                                generated is GoogleToolResult serverResult
                                && serverResult.ToolName.StartsWith(
                                    "server:",
                                    StringComparison.Ordinal
                                )
                            )
                            {
                                // The response of a server-side call carries the id of its own call.
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
                                using var response = JsonStrings.ParseDocument(serverResult.Output);
#pragma warning restore RS0030
                                yield return new ToolResultStreamPart(
                                    serverResult.ToolCallId,
                                    serverResult.ToolName,
                                    response.RootElement.Clone()
                                )
                                {
                                    ProviderMetadata = serverResult.ProviderMetadata,
                                };
                            }
                            else if (
                                generated is GoogleToolResult codeResult
                                && !codeResult.ToolName.StartsWith(
                                    "server:",
                                    StringComparison.Ordinal
                                )
                            )
                            {
                                // Code execution results correspond to the most recent executable code part.
                                var resultJson = new JsonObject
                                {
                                    ["outcome"] = codeResult.Outcome,
                                    ["output"] = codeResult.Output,
                                };
                                yield return new ToolResultStreamPart(
                                    codeResult.ToolCallId,
                                    codeResult.ToolName,
                                    JsonStrings.SerializeToElement(resultJson)
                                );
                            }
                            else if (generated is GoogleGeneratedFile file)
                            {
                                // End any active text or reasoning block before starting file output.
                                if (textId != null)
                                {
                                    yield return new TextEndStreamPart(textId);
                                    textId = null;
                                }

                                if (reasoningId != null)
                                {
                                    yield return new ReasoningEndStreamPart(reasoningId);
                                    reasoningId = null;
                                }

                                yield return new FileStreamPart(
                                    file.Data,
                                    file.MediaType,
                                    file.ProviderMetadata
                                );
                            }
                            else if (generated is GeneratedReasoningFile reasoningFile)
                            {
                                if (textId != null)
                                {
                                    yield return new TextEndStreamPart(textId);
                                    textId = null;
                                }

                                if (reasoningId != null)
                                {
                                    yield return new ReasoningEndStreamPart(reasoningId);
                                    reasoningId = null;
                                }

                                yield return new ReasoningFileStreamPart(
                                    reasoningFile.Data,
                                    reasoningFile.MediaType,
                                    reasoningFile.ProviderMetadata
                                );
                            }
                        }
                    }
                }
            }
            finally
            {
                await enumerator.DisposeAsync().ConfigureAwait(false);
            }

            if (failure != null)
            {
                // Surfaced as an error part, followed by the finish part with the last continuation token so the caller can resume.
                yield return new ErrorStreamPart(failure.Message);
                break;
            }

            if (pendingToken == null)
            {
                break;
            }

            if (hop == MaxContinuationHops)
            {
                // Same shape as a failed continuation: an error part, then the finish part with the last token so the caller can resume.
                finish = FinishReason.Error;
                yield return new ErrorStreamPart(ContinuationLimitMessage);
                break;
            }

            hop++;
        }

        if (textId != null)
        {
            yield return new TextEndStreamPart(textId);
        }

        if (reasoningId != null)
        {
            yield return new ReasoningEndStreamPart(reasoningId);
        }

        if (clientTool && finish == FinishReason.Stop)
        {
            finish = FinishReason.ToolCalls;
        }

        var totalUsage = GoogleUsage.Add(continuedUsage, usageRaw);
        var usage = GoogleUsage.Convert(totalUsage)?.ToLanguageModelUsage()
            ?? LanguageModelUsage.Null;
        // Only surface the token when the response stopped early (budget used up, or continuing failed), not for the
        // checkpoint tokens of a stream that finished normally.
        var exposeToken =
            lastToken != null && (rawFinish == "MAX_TOKENS" || rawFinish == "CONTINUATION");
        if (groundingPerRequest.Count > 0)
        {
            groundingPerRequest.Add(requestGrounding);
        }

        metadata = WithPromptFeedback(metadata, promptFeedback);
        metadata = WithLastCandidateMetadata(
            metadata,
            lastGroundingMetadata,
            lastUrlContextMetadata,
            lastSafetyRatings,
            lastFinishMessage,
            responseHeaders
        );
        metadata = GoogleResponse.WithLongDecode(
            metadata,
            exposeToken ? lastToken : null,
            initialPromptTokenCount,
            continuedUsage != null ? totalUsage : null,
            groundingPerRequest.Count > 0 ? groundingPerRequest : null
        );
        yield return new FinishStreamPart(finish, usage, rawFinish, metadata);
    }

    private static void TrackLastCandidateMetadata(
        JsonElement candidate,
        ref JsonElement? grounding,
        ref JsonElement? urlContext,
        ref JsonElement? safetyRatings,
        ref string? finishMessage
    )
    {
        if (
            candidate.TryGetProperty("groundingMetadata", out var groundingValue)
            && groundingValue.ValueKind == JsonValueKind.Object
        )
        {
            grounding = groundingValue.Clone();
        }

        if (
            candidate.TryGetProperty("urlContextMetadata", out var urlContextValue)
            && urlContextValue.ValueKind == JsonValueKind.Object
        )
        {
            urlContext = urlContextValue.Clone();
        }

        if (
            candidate.TryGetProperty("safetyRatings", out var safetyValue)
            && safetyValue.ValueKind == JsonValueKind.Array
        )
        {
            safetyRatings = safetyValue.Clone();
        }

        finishMessage = GoogleJson.String(candidate, "finishMessage") ?? finishMessage;
    }

    private static JsonElement? WithLastCandidateMetadata(
        JsonElement? metadata,
        JsonElement? grounding,
        JsonElement? urlContext,
        JsonElement? safetyRatings,
        string? finishMessage,
        IReadOnlyDictionary<string, string> responseHeaders
    )
    {
        // Upstream builds the finish metadata from the last non-null value of each field, and falls back to
        // the x-gemini-service-tier response header when the usage metadata has no serviceTier.
        if (metadata is not { ValueKind: JsonValueKind.Object } element)
        {
            return metadata;
        }

        string? headerServiceTier = null;
        foreach (var header in responseHeaders)
        {
            if (
                string.Equals(
                    header.Key,
                    "x-gemini-service-tier",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                headerServiceTier = header.Value;
            }
        }

        var root = new JsonObject();
        foreach (var property in element.EnumerateObject())
        {
            var payload = property.Value.ToNode() as JsonObject ?? new JsonObject();
            if (grounding is { } groundingValue)
            {
                payload["groundingMetadata"] = groundingValue.ToNode();
            }

            if (urlContext is { } urlContextValue)
            {
                payload["urlContextMetadata"] = urlContextValue.ToNode();
            }

            if (safetyRatings is { } safetyValue)
            {
                payload["safetyRatings"] = safetyValue.ToNode();
            }

            if (finishMessage != null)
            {
                payload["finishMessage"] = finishMessage;
            }

            if (payload["serviceTier"] is null && headerServiceTier != null)
            {
                payload["serviceTier"] = headerServiceTier;
            }

            root[property.Name] = payload;
        }

        return JsonStrings.SerializeToElement(root);
    }

    private static JsonElement? WithPromptFeedback(
        JsonElement? metadata,
        JsonElement? promptFeedback
    )
    {
        // Upstream reports the prompt feedback tracked across the stream: the first one, or the one of the
        // confirmed block. A later chunk without it, or with another one, does not replace it.
        if (promptFeedback is not { } feedback)
        {
            return metadata;
        }

        var root = new JsonObject();
        if (metadata is { ValueKind: JsonValueKind.Object } element)
        {
            foreach (var property in element.EnumerateObject())
            {
                var payload = property.Value.ToNode() as JsonObject ?? new JsonObject();
                payload["promptFeedback"] = feedback.ToNode();
                root[property.Name] = payload;
            }
        }

        if (root.Count == 0)
        {
            root["google"] = new JsonObject { ["promptFeedback"] = feedback.ToNode() };
        }

        return JsonStrings.SerializeToElement(root);
    }

    private static ProviderStreamError CreateStreamError(JsonElement error)
    {
        int? code =
            error.TryGetProperty("code", out var codeElement)
            && codeElement.ValueKind == JsonValueKind.Number
            && codeElement.TryGetInt32(out var number)
                ? number
                : null;
        var status = GoogleJson.String(error, "status");
        var statusCode = code ?? GoogleError.MapGoogleErrorStatusToHttpStatusCode(status);
        var retryable = statusCode is 408 or 409 or 429 or >= 500;
        return new ProviderStreamError(
            GoogleJson.String(error, "message") ?? string.Empty,
            error.Clone(),
            status,
            code,
            statusCode,
            retryable
        );
    }

    private Uri Url(string method)
    {
        var baseUrl = _config?.BaseUrl ?? _provider.Options.BaseUrl ?? string.Empty;
        if (
            GoogleVertexEndpoints.IsEndpointModel(ModelId)
            && baseUrl.EndsWith("/publishers/google", StringComparison.Ordinal)
        )
        {
            baseUrl = baseUrl.Substring(0, baseUrl.Length - "/publishers/google".Length);
        }

        return ApiKeys.Combine(baseUrl, GoogleModelPath.Get(ModelId) + method);
    }

    private async Task<Dictionary<string, string?>> HeadersAsync(
        LanguageModelCallOptions? options,
        GooglePreparedRequest prepared,
        CancellationToken cancellationToken
    )
    {
        Dictionary<string, string?> headers;
        if (_config is null)
        {
            headers = await _provider.HeadersAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            var configHeaders = await _config.Headers(cancellationToken).ConfigureAwait(false);
            foreach (var pair in configHeaders ?? new Dictionary<string, string?>())
            {
                headers[pair.Key] = pair.Value;
            }
        }

        if (options?.Headers != null)
        {
            foreach (var pair in options.Headers)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        foreach (var pair in prepared.ExtraHeaders)
        {
            headers[pair.Key] = pair.Value;
        }

        return headers;
    }

    private GoogleParseContext Context(GooglePreparedRequest prepared)
    {
        return new GoogleParseContext(
            Provider,
            _provider.Options.GenerateId,
            prepared.Tools,
            prepared.Warnings,
            prepared.JsonResponseToolName
        );
    }

    // The stream rewrites the response tool once, from its tool input parts. Parsing chunks with the tool name would also
    // turn the call into text parts here and close an open reasoning block early.
    private GoogleParseContext StreamContext(GooglePreparedRequest prepared)
    {
        return new GoogleParseContext(
            Provider,
            _provider.Options.GenerateId,
            prepared.Tools,
            prepared.Warnings
        );
    }

    private static IReadOnlyList<CallWarning> Warnings(GooglePreparedRequest prepared)
    {
        var warnings = new List<CallWarning>(prepared.Warnings.Count);
        foreach (var warning in prepared.Warnings)
        {
            warnings.Add(warning.ToCallWarning());
        }

        return warnings;
    }

    // The parts of a chunk in order: a function call stays a raw part, the others are parsed to content.
    private static List<object> OrderedParts(JsonElement candidate, GoogleParseContext context)
    {
        var ordered = new List<object>();
        if (
            !candidate.TryGetProperty("content", out var body)
            || !body.TryGetProperty("parts", out var parts)
            || parts.ValueKind != JsonValueKind.Array
        )
        {
            return ordered;
        }

        string? codeId = null;
        foreach (var part in parts.EnumerateArray())
        {
            if (
                part.TryGetProperty("text", out var textValue)
                && textValue.ValueKind == JsonValueKind.String
                && textValue.GetStringValue()?.Length == 0
            )
            {
                var thought =
                    part.TryGetProperty("thought", out var thoughtValue)
                    && thoughtValue.ValueKind == JsonValueKind.True;
                var signature = GoogleResponse.SignatureMetadata(part, context);
                if (signature != null && (context.JsonResponseToolName == null || thought))
                {
                    ordered.Add(new EmptySignedPart(thought, signature));
                }

                continue;
            }

            var content = new List<GeneratedContent>();
            GoogleResponse.AppendPart(content, part, context, ref codeId);
            ordered.AddRange(content);
            if (
                part.TryGetProperty("functionCall", out var call)
                && call.ValueKind == JsonValueKind.Object
            )
            {
                ordered.Add(part);
            }
        }

        return ordered;
    }

    // A call that arrives whole, with or without arguments, as opposed to a streamed one.
    private static bool IsCompleteFunctionCall(JsonElement part)
    {
        var call = part.GetProperty("functionCall");
        if (
            call.TryGetProperty("partialArgs", out var partial)
            && partial.ValueKind != JsonValueKind.Null
        )
        {
            return false;
        }

        var name = GoogleJson.String(call, "name");
        if (name == null)
        {
            return false;
        }

        var willContinue =
            call.TryGetProperty("willContinue", out var cont)
            && cont.ValueKind == JsonValueKind.True;
        // A named call that continues streams its arguments and completes later.
        return !willContinue;
    }

    // Gemini sends a function call whole, without arguments, or streamed: a named
    // chunk with willContinue, then partialArgs chunks, then an empty terminal chunk.
    private static IEnumerable<LanguageModelStreamPart> FunctionCallParts(
        JsonElement part,
        GoogleParseContext context,
        List<StreamingCall> active
    )
    {
        {
            if (
                !part.TryGetProperty("functionCall", out var call)
                || call.ValueKind != JsonValueKind.Object
            )
            {
                yield break;
            }

            var metadata = GoogleResponse.SignatureMetadata(part, context);
            var name = GoogleJson.String(call, "name");
            var hasArgs =
                call.TryGetProperty("args", out var args) && args.ValueKind != JsonValueKind.Null;
            var hasPartial =
                call.TryGetProperty("partialArgs", out var partial)
                && partial.ValueKind == JsonValueKind.Array;
            bool? willContinue =
                call.TryGetProperty("willContinue", out var cont)
                && (cont.ValueKind == JsonValueKind.True || cont.ValueKind == JsonValueKind.False)
                    ? cont.GetBoolean()
                    : null;

            if (hasPartial || (name != null && willContinue == true))
            {
                StreamingCall? current = null;
                if (name != null)
                {
                    current = new StreamingCall(CallId(call, context), name, metadata);
                    active.Add(current);
                    yield return new ToolInputStartStreamPart(current.Id, name, metadata);
                }
                else if (active.Count > 0)
                {
                    current = active[active.Count - 1];
                }

                if (hasPartial && current != null)
                {
                    var updates = new List<GooglePartialArgument>();
                    foreach (var item in partial.EnumerateArray())
                    {
                        updates.Add(ReadPartial(item));
                    }

                    var update = current.Accumulator.Process(updates);
                    if (update.TextDelta.Length > 0)
                    {
                        yield return new ToolInputDeltaStreamPart(
                            current.Id,
                            update.TextDelta,
                            metadata
                        );
                    }

                    if (
                        willContinue != true
                        && updates.All(argument => argument.WillContinue != true)
                    )
                    {
                        foreach (var finished in FinishCall(active))
                        {
                            yield return finished;
                        }
                    }
                }
            }
            else if (name == null && !hasArgs && willContinue == null && active.Count > 0)
            {
                foreach (var finished in FinishCall(active))
                {
                    yield return finished;
                }
            }
            else if (name != null && hasArgs)
            {
                var id = CallId(call, context);
                var input =
                    args.ValueKind == JsonValueKind.String
                        ? args.GetStringValue() ?? string.Empty
                        : args.GetRawText();
                yield return new ToolInputStartStreamPart(id, name, metadata);
                yield return new ToolInputDeltaStreamPart(id, input, metadata);
                yield return new ToolInputEndStreamPart(id, metadata);
                yield return new ToolCallStreamPart(id, name, input, metadata);
            }
            else if (name != null && willContinue != true)
            {
                var id = CallId(call, context);
                yield return new ToolInputStartStreamPart(id, name, metadata);
                yield return new ToolInputEndStreamPart(id, metadata);
                yield return new ToolCallStreamPart(id, name, "{}", metadata);
            }
        }
    }

    private static IEnumerable<LanguageModelStreamPart> FinishCall(List<StreamingCall> active)
    {
        var call = active[active.Count - 1];
        active.RemoveAt(active.Count - 1);
        yield return new CloseBlocksPart();
        var final = call.Accumulator.Finalize();
        if (final.ClosingDelta.Length > 0)
        {
            yield return new ToolInputDeltaStreamPart(call.Id, final.ClosingDelta, call.Metadata);
        }

        yield return new ToolInputEndStreamPart(call.Id, call.Metadata);
        yield return new ToolCallStreamPart(call.Id, call.Name, final.FinalJson, call.Metadata);
    }

    private static string CallId(JsonElement call, GoogleParseContext context)
    {
        var id = GoogleJson.String(call, "id");
        return string.IsNullOrEmpty(id) ? context.NextId() : id!;
    }

    private static GooglePartialArgument ReadPartial(JsonElement item)
    {
        var argument = new GooglePartialArgument
        {
            JsonPath = GoogleJson.String(item, "jsonPath") ?? string.Empty,
        };
        if (
            item.TryGetProperty("stringValue", out var text)
            && text.ValueKind == JsonValueKind.String
        )
        {
            argument.HasString = true;
            argument.StringValue = text.GetStringValue();
        }

        if (
            item.TryGetProperty("numberValue", out var number) && number.TryGetDouble(out var value)
        )
        {
            argument.NumberValue = value;
        }

        if (
            item.TryGetProperty("boolValue", out var flag)
            && (flag.ValueKind == JsonValueKind.True || flag.ValueKind == JsonValueKind.False)
        )
        {
            argument.BoolValue = flag.GetBoolean();
        }

        if (item.TryGetProperty("nullValue", out _))
        {
            argument.HasNull = true;
        }

        if (
            item.TryGetProperty("willContinue", out var cont)
            && (cont.ValueKind == JsonValueKind.True || cont.ValueKind == JsonValueKind.False)
        )
        {
            argument.WillContinue = cont.GetBoolean();
        }

        return argument;
    }

    // Ends the open text and reasoning blocks. The stream loop consumes it, so it never reaches the caller.
    private sealed class CloseBlocksPart : LanguageModelStreamPart
    {
        public CloseBlocksPart()
            : base("close-blocks") { }
    }

    // A text or reasoning part without text that carries a thought signature.
    private sealed record EmptySignedPart(bool Thought, JsonElement? Metadata);

    private sealed class StreamingCall
    {
        public StreamingCall(string id, string name, JsonElement? metadata)
        {
            Id = id;
            Name = name;
            Metadata = metadata;
        }

        public string Id { get; }

        public string Name { get; }

        public JsonElement? Metadata { get; }

        public GoogleJsonAccumulator Accumulator { get; } = new();
    }
}

/// <summary>
/// Per-model config of <see cref="GoogleLanguageModel"/>. Maps the upstream <c>GoogleLanguageModelConfig</c>.
/// <see cref="Headers"/> maps the upstream <c>Resolvable</c>: an object, a promise, a callback or an async callback
/// are all a function that returns a task. Only <c>provider</c>, <c>baseURL</c> and <c>headers</c> are mapped;
/// the id generator and the supported URLs come from the <see cref="GoogleProvider"/>.
/// </summary>
public sealed class GoogleLanguageModelConfig
{
    /// <summary>Creates a config.</summary>
    public GoogleLanguageModelConfig(
        string provider,
        string baseUrl,
        Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers
    )
    {
        Provider = provider ?? throw new ArgumentNullException(nameof(provider));
        BaseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
        Headers = headers ?? throw new ArgumentNullException(nameof(headers));
    }

    /// <summary>Provider id, for example <c>google.generative-ai</c>.</summary>
    public string Provider { get; }

    /// <summary>API base URL.</summary>
    public string BaseUrl { get; }

    /// <summary>Resolves the request headers, including the credential.</summary>
    public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }

    /// <summary>Settings for downloading remote files in tool results before conversion. Maps to <c>downloadToolResultFiles</c>.</summary>
    public DownloadToolResultFilesConfig? DownloadToolResultFiles { get; set; }
}

/// <summary>The <c>downloadToolResultFiles</c> config of <see cref="GoogleLanguageModelConfig"/>.</summary>
public sealed class DownloadToolResultFilesConfig
{
    /// <summary>Creates the settings.</summary>
    public DownloadToolResultFilesConfig(long maxBytes, bool supportsGoogleCloudStorageUrls = false)
    {
        MaxBytes = maxBytes;
        SupportsGoogleCloudStorageUrls = supportsGoogleCloudStorageUrls;
    }

    /// <summary>Maximum size of each downloaded file in bytes.</summary>
    public long MaxBytes { get; }

    /// <summary>Whether <c>gs://</c> URLs reach the model without a download.</summary>
    public bool SupportsGoogleCloudStorageUrls { get; }

    /// <summary>Transport for untrusted file URLs, without provider authentication. Not serialized.</summary>
    public DownloadFetch? Fetch { get; set; }
}
