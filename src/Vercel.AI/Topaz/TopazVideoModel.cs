// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.GenerateText;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Topaz.TopazApi;

namespace Vercel.AI.Topaz;

/// <summary>
/// Topaz video model. <see cref="DoStartAsync"/> creates an express request: Topaz fetches URL inputs itself, and
/// file inputs are uploaded to the returned URL. <see cref="DoStatusAsync"/> polls the request and reports the
/// download URL Topaz returns. The operation is a JSON object with the <c>requestId</c> and the
/// <c>outputContainer</c>.
/// </summary>
public sealed class TopazVideoModel : IVideoModel
{
    private const int DefaultPollIntervalMillis = 2000;
    private const int DefaultPollTimeoutMillis = 600000;

    private static readonly Dictionary<string, string> MediaTypeContainers = new Dictionary<
        string,
        string
    >(StringComparer.Ordinal)
    {
        { "video/mp4", "mp4" },
        { "video/quicktime", "mov" },
        { "video/mov", "mov" },
        { "video/x-matroska", "mkv" },
        { "video/matroska", "mkv" },
        { "video/webm", "webm" },
        { "video/x-msvideo", "avi" },
        { "video/avi", "avi" },
        { "video/mpeg", "mpeg" },
        { "video/mp2t", "ts" },
        { "video/x-ms-wmv", "wmv" },
        { "video/x-flv", "flv" },
        { "video/3gpp", "3gp" },
        { "video/x-m4v", "m4v" },
        { "application/mxf", "mxf" },
    };

    private static readonly Dictionary<string, string> ExtensionContainers = new Dictionary<
        string,
        string
    >(StringComparer.Ordinal)
    {
        { "3gp", "3gp" },
        { "avi", "avi" },
        { "dv", "dv" },
        { "flv", "flv" },
        { "m1v", "m1v" },
        { "m2t", "m2t" },
        { "m2ts", "m2ts" },
        { "m2v", "m2v" },
        { "m4v", "m4v" },
        { "mkv", "mkv" },
        { "mov", "mov" },
        { "mp4", "mp4" },
        { "mpeg", "mpeg" },
        { "mpg", "mpg" },
        { "mts", "mts" },
        { "mxf", "mxf" },
        { "ser", "ser" },
        { "ts", "ts" },
        { "vob", "vob" },
        { "webm", "webm" },
        { "wmv", "wmv" },
        { "qt", "mov" },
    };

    private static readonly Dictionary<string, string> ContainerMediaTypes = new Dictionary<
        string,
        string
    >(StringComparer.Ordinal)
    {
        { "mp4", "video/mp4" },
        { "m4v", "video/mp4" },
        { "mov", "video/quicktime" },
        { "mkv", "video/x-matroska" },
        { "webm", "video/webm" },
        { "avi", "video/x-msvideo" },
        { "mpeg", "video/mpeg" },
        { "mpg", "video/mpeg" },
        { "ts", "video/mp2t" },
        { "wmv", "video/x-ms-wmv" },
        { "flv", "video/x-flv" },
        { "3gp", "video/3gpp" },
        { "mxf", "application/mxf" },
    };

    private readonly TopazProvider _provider;
    private readonly Func<DateTimeOffset> _clock;

    /// <summary>Creates a model. <paramref name="clock"/> sets the response timestamp.</summary>
    public TopazVideoModel(
        TopazProvider provider,
        string modelId,
        Func<DateTimeOffset>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _clock = clock ?? (() => DateTimeOffset.UtcNow);
    }

    /// <summary>
    /// Maps an AI SDK video model id onto the Topaz API model name used in the <c>filters[].model</c> field.
    /// Unknown ids are forwarded unchanged, so a raw Topaz name such as <c>slp-2.6</c> also works.
    /// </summary>
    /// <param name="modelId">The AI SDK model id.</param>
    public static string ResolveTopazVideoApiModelId(string modelId)
    {
        return ResolveApiModelId(modelId);
    }

    /// <summary>
    /// Serializes the model id and config for a workflow boundary. Maps to <c>[WORKFLOW_SERIALIZE]</c>.
    /// Like upstream, the config carries the resolved request headers, including the <c>X-API-Key</c> API key.
    /// An asynchronous API key cannot cross the boundary and throws.
    /// </summary>
    public SerializedModelOptions Serialize()
    {
        var headers = new Dictionary<string, object?>();
        foreach (var pair in _provider.CreateHeadersForSerialization())
        {
            // The provider adds the user agent to every request, so it is not part of the config.
            if (
                pair.Value != null
                && !pair.Key.Equals("User-Agent", StringComparison.OrdinalIgnoreCase)
            )
            {
                headers[pair.Key] = pair.Value;
            }
        }

        var config = new Dictionary<string, object?>
        {
            ["provider"] = Provider,
            ["baseURL"] = _provider.Options.BaseUrl,
            ["headers"] = headers,
        };
        if (_provider.PollIntervalMillis is { } interval)
        {
            config["pollIntervalMillis"] = interval;
        }

        if (_provider.PollTimeoutMillis is { } timeout)
        {
            config["pollTimeoutMillis"] = timeout;
        }

        return ModelOptionsSerialization.SerializeModelOptions(ModelId, config);
    }

    /// <summary>Restores a model from <see cref="Serialize"/>. Maps to <c>[WORKFLOW_DESERIALIZE]</c>.</summary>
    /// <param name="serialized">The serialized model id and config.</param>
    /// <param name="apiKey">API key. Overrides the serialized <c>X-API-Key</c> header. Defaults to the header, then the <c>TOPAZ_API_KEY</c> environment variable.</param>
    /// <param name="handler">HTTP handler. Pass one from tests.</param>
    public static TopazVideoModel Deserialize(
        SerializedModelOptions serialized,
        string? apiKey = null,
        HttpMessageHandler? handler = null
    )
    {
        if (serialized is null)
        {
            throw new ArgumentNullException(nameof(serialized));
        }

        var options = new OpenAICompatibleOptions
        {
            ApiKey = apiKey is null ? null : Resolvable<string>.From(apiKey),
        };
        var baseUrl = ConfigString(serialized.Config, "baseURL");
        if (!string.IsNullOrEmpty(baseUrl))
        {
            options.BaseUrl = baseUrl;
        }

        if (serialized.Config.TryGetValue("headers", out var headers))
        {
            if (headers is JsonElement { ValueKind: JsonValueKind.Object } json)
            {
                foreach (var property in json.EnumerateObject())
                {
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        RestoreHeader(options, property.Name, property.Value.GetStringValue()!);
                    }
                }
            }
            else if (headers is System.Collections.IDictionary map)
            {
                foreach (System.Collections.DictionaryEntry entry in map)
                {
                    if (entry.Value is string value)
                    {
                        RestoreHeader(options, (string)entry.Key, value);
                    }
                }
            }
        }

        if (apiKey is not null)
        {
            options.ApiKey = Resolvable<string>.From(apiKey);
        }

        var provider = TopazProvider.Create(
            options,
            handler,
            ConfigInt(serialized.Config, "pollIntervalMillis"),
            ConfigInt(serialized.Config, "pollTimeoutMillis")
        );
        return new TopazVideoModel(provider, serialized.ModelId);
    }

    private static void RestoreHeader(OpenAICompatibleOptions options, string name, string value)
    {
        if (name.Equals("X-API-Key", StringComparison.OrdinalIgnoreCase))
        {
            options.ApiKey = Resolvable<string>.From(value);
        }
        else
        {
            options.Headers[name] = value;
        }
    }

    private static string? ConfigString(IReadOnlyDictionary<string, object?> config, string key)
    {
        return config.TryGetValue(key, out var value)
            ? value is JsonElement { ValueKind: JsonValueKind.String } element
                ? element.GetStringValue()
                : value as string
            : null;
    }

    private static int? ConfigInt(IReadOnlyDictionary<string, object?> config, string key)
    {
        if (!config.TryGetValue(key, out var value))
        {
            return null;
        }

        return value switch
        {
            JsonElement { ValueKind: JsonValueKind.Number } element => element.GetInt32(),
            int number => number,
            long number => checked((int)number),
            _ => null,
        };
    }

    /// <inheritdoc />
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public string Provider => "topaz.video";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>Topaz enhances one video per call.</summary>
    public int? MaxVideosPerCall => 1;

    /// <inheritdoc />
    public bool CanGenerate => true;

    /// <inheritdoc />
    public bool CanStart => true;

    /// <inheritdoc />
    public bool CanStatus => true;

    /// <inheritdoc />
    public bool CanWebhook => false;

    /// <inheritdoc />
    public Task<int?> ResolveMaxVideosPerCallAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(MaxVideosPerCall);
    }

    private string ApiModelId => ResolveApiModelId(ModelId);

    private static string ResolveApiModelId(string modelId)
    {
        return TopazModelCatalog.GetTopazVideoModelEntry(modelId).RequestConfig!.Video!.ApiModelId;
    }

    /// <inheritdoc />
    public async Task<VideoResult> DoGenerateAsync(
        VideoCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? throw new ArgumentNullException(nameof(options));
        var call = new VideoModelCall(
            options.Prompt,
            1,
            null,
            null,
            options.DurationSeconds,
            null,
            null,
            null,
            null,
            null,
            null,
            OperationJson.ToDictionary(JsonValues.EmptyObject()),
            new Dictionary<string, string>(),
            cancellationToken
        );
        var video = (await DoGenerateAsync(call, cancellationToken).ConfigureAwait(false)).Videos[
            0
        ];
        return new VideoResult(video.Url, null, video.MediaType!);
    }

    /// <summary>Starts a request and polls it until the enhanced video is ready.</summary>
    public async Task<VideoModelResult> DoGenerateAsync(
        VideoModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var topazOptions = TopazVideoModelOptions.Parse(call.ProviderOptionsElement);
        var started = await DoStartWithOptionsAsync(call, topazOptions, cancellationToken)
            .ConfigureAwait(false);
        var operation = (JsonElement)started.Operation!;
        var requestId = operation.GetProperty("requestId").GetStringValue();
        var pollIntervalMillis = topazOptions.PollIntervalMillis
            ?? _provider.PollIntervalMillis
            ?? DefaultPollIntervalMillis;
        var pollTimeoutMillis = topazOptions.PollTimeoutMillis
            ?? _provider.PollTimeoutMillis
            ?? DefaultPollTimeoutMillis;
        var statusCall = new VideoModelCall(
            null,
            1,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            OperationJson.ToDictionary(JsonValues.EmptyObject()),
            call.Headers,
            cancellationToken,
            operation: operation
        );
        var stopwatch = Stopwatch.StartNew();

        while (true)
        {
            await Task.Delay(pollIntervalMillis, cancellationToken).ConfigureAwait(false);

            if (stopwatch.ElapsedMilliseconds > pollTimeoutMillis)
            {
                throw new AiSdkException(
                    "Topaz video generation timed out after "
                        + pollTimeoutMillis.ToString(CultureInfo.InvariantCulture)
                        + "ms. Request id: "
                        + requestId
                );
            }

            var status = await DoStatusAsync(statusCall, cancellationToken).ConfigureAwait(false);
            if (status.Status == "pending")
            {
                continue;
            }

            if (status.Status == "error")
            {
                throw new AiSdkException(status.Error!);
            }

            return new VideoModelResult(
                status.Videos,
                started.Warnings.Concat(status.Warnings).ToList(),
                status.ProviderMetadata,
                status.Response
            );
        }
    }

    /// <inheritdoc />
    public Task<VideoStartResult> DoStartAsync(
        VideoModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        return DoStartWithOptionsAsync(
            call,
            TopazVideoModelOptions.Parse(call.ProviderOptionsElement),
            cancellationToken
        );
    }

    private async Task<VideoStartResult> DoStartWithOptionsAsync(
        VideoModelCall call,
        TopazVideoModelOptions topazOptions,
        CancellationToken cancellationToken
    )
    {
        var timestamp = _clock();
        var warnings = new List<OperationWarning>();
        AddUnsupportedWarnings(call, warnings);

        var headers = (
            await _provider
                .CreateHeadersAsync(
                    call.Headers.ToDictionary(pair => pair.Key, pair => (string?)pair.Value),
                    cancellationToken
                )
                .ConfigureAwait(false)
        );
        var baseUrl = _provider.Options.BaseUrl.TrimEnd('/');

        var input = SelectInputVideo(call, warnings);
        var container = ResolveContainer(input, topazOptions.Source?.Container);
        var source = ResolveSource(topazOptions, container);
        var (output, outputContainer) = BuildOutput(call, topazOptions, source);
        var filters = BuildFilters(topazOptions);
        var contentType = ContainerMediaTypes.TryGetValue(source.Container, out var mediaType)
            ? mediaType
            : "application/octet-stream";

        var bytes = input.Type == "file" ? input.Data : null;
        string? requestId = null;

        try
        {
            var sourceJson = new JsonObject { ["container"] = source.Container };
            if (source.Metadata != null)
            {
                sourceJson["duration"] = JsonValue.Create(source.Metadata.Duration);
                sourceJson["frameCount"] = JsonValue.Create(source.Metadata.FrameCount);
                sourceJson["frameRate"] = JsonValue.Create(source.Metadata.FrameRate);
                sourceJson["resolution"] = new JsonObject
                {
                    ["width"] = JsonValue.Create(source.Metadata.Width),
                    ["height"] = JsonValue.Create(source.Metadata.Height),
                };
            }

            if (input.Type == "url")
            {
                // Topaz fetches URL inputs itself, so, like other providers, the SDK never downloads them.
                sourceJson["external"] = new JsonObject
                {
                    ["provider"] = "s3",
                    ["presignedUrl"] = input.Url,
                };
            }
            else
            {
                sourceJson["size"] = JsonValue.Create(bytes?.Length ?? 0);
            }

            var body = new JsonObject
            {
                ["source"] = sourceJson,
                ["output"] = output,
                ["filters"] = filters,
            };
            var expressUrl = baseUrl + "/video/express";
            ProviderExchangeResult created;
            try
            {
                created = await ProviderExchange
                    .SendAsync(
                        _provider.HttpClient,
                        HttpMethod.Post,
                        new Uri(expressUrl),
                        ProviderExchange.Json(body.StringifyJson()),
                        headers,
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }
            catch (ApiException exception)
            {
                throw Failed(exception, expressUrl);
            }

            var express = ParseExpress(created);
            requestId = RequireRequestId(express.RequestId, created.Body);

            if (bytes != null)
            {
                await UploadVideoAsync(
                        requestId,
                        bytes,
                        express.UploadUrls,
                        contentType,
                        baseUrl,
                        headers,
                        created.Body,
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }

            var metadata = new JsonObject { ["requestId"] = requestId };
            AddNode(metadata, "estimatedCredits", express.EstimatesCost);
            var providerMetadata = new JsonObject { ["topaz"] = metadata };
            var operation = new JsonObject
            {
                ["requestId"] = requestId,
                ["outputContainer"] = outputContainer,
            };
            return new VideoStartResult(
                operation.ToElement(),
                warnings,
                providerMetadata: providerMetadata.ToElement(),
                response: new ProviderResponse(
                    created.Headers,
                    timestamp: timestamp.UtcDateTime,
                    modelId: ModelId
                )
            );
        }
        catch
        {
            // Canceling before processing starts refunds any reserved credits.
            if (requestId != null)
            {
                await CancelQuietlyAsync(requestId, baseUrl, headers).ConfigureAwait(false);
            }

            throw;
        }
    }

    /// <inheritdoc />
    public async Task<VideoStatusResult> DoStatusAsync(
        VideoModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var timestamp = _clock();
        var operation = ReadOperation(call.Operation);
        var baseUrl = _provider.Options.BaseUrl.TrimEnd('/');
        var statusUrl = baseUrl + "/video/" + PathSegments.Encode(operation.RequestId) + "/status";
        var headers = (
            await _provider
                .CreateHeadersAsync(
                    call.Headers.ToDictionary(pair => pair.Key, pair => (string?)pair.Value),
                    cancellationToken
                )
                .ConfigureAwait(false)
        );

        ProviderExchangeResult response;
        try
        {
            response = await ProviderExchange
                .SendAsync(
                    _provider.HttpClient,
                    HttpMethod.Get,
                    new Uri(statusUrl),
                    null,
                    headers,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        catch (ApiException exception)
        {
            throw Failed(exception, statusUrl);
        }

        var root = ResponseHandlers.ParseJsonResponse(response, ValidateStatus);

        var providerResponse = new ProviderResponse(
            response.Headers,
            timestamp: timestamp.UtcDateTime,
            modelId: ModelId
        );
        var status = StringProperty(root, "status");
        var estimatesCost = EstimatesCost(root);

        if (status == "complete")
        {
            // Topaz confirmed it invoices the lower bound of `estimates.cost`, which
            // it recomputes once the source upload has been received.
            var download =
                root.TryGetProperty("download", out var downloadElement)
                && downloadElement.ValueKind == JsonValueKind.Object
                    ? downloadElement
                    : default;
            var url =
                download.ValueKind == JsonValueKind.Object ? StringProperty(download, "url") : null;
            if (url == null)
            {
                throw new InvalidResponseDataException(
                    response.Body,
                    "Topaz reported request "
                        + operation.RequestId
                        + " complete but returned no download URL."
                );
            }

            var mediaType =
                operation.OutputContainer != null
                && ContainerMediaTypes.TryGetValue(operation.OutputContainer, out var found)
                    ? found
                    : "video/mp4";
            var metadata = new JsonObject { ["requestId"] = operation.RequestId };
            var credits = LowerBoundCredits(estimatesCost);
            if (credits != null)
            {
                metadata["credits"] = JsonValue.Create(credits.Value);
            }

            AddRaw(metadata, "estimatedCredits", estimatesCost);
            AddRawProperty(metadata, "outputSize", root, "outputSize");
            if (download.ValueKind == JsonValueKind.Object)
            {
                AddRawProperty(metadata, "expiresAt", download, "expiresAt");
            }

            return new VideoStatusResult(
                "completed",
                new[] { new VideoOutput("url", url, mediaType: mediaType) },
                providerMetadata: new JsonObject { ["topaz"] = metadata }.ToElement(),
                response: providerResponse
            );
        }

        if (status == "failed" || status == "canceled")
        {
            var errorCode = StringProperty(root, "errorCode");
            var message = StringProperty(root, "message");
            var metadata = new JsonObject { ["requestId"] = operation.RequestId };
            if (errorCode != null)
            {
                metadata["errorCode"] = errorCode;
            }

            return new VideoStatusResult(
                "error",
                error: "Topaz video request "
                    + operation.RequestId
                    + " "
                    + status
                    + (errorCode != null ? " (" + errorCode + ")" : string.Empty)
                    + (message != null ? ": " + message : "."),
                providerMetadata: new JsonObject { ["topaz"] = metadata }.ToElement(),
                response: providerResponse
            );
        }

        // Documented in-progress values are requested, accepted, initializing,
        // preprocessing, processing, postprocessing and canceling. Anything else
        // keeps polling too, so a newly added state cannot break running jobs.
        return new VideoStatusResult("pending", response: providerResponse);
    }

    /// <inheritdoc />
    public Task<VideoWebhook> HandleWebhookAsync(
        Func<Task<VideoWebhook>> webhook,
        CancellationToken cancellationToken
    )
    {
        throw new NotSupportedException("Topaz does not support video webhooks.");
    }

    private async Task UploadVideoAsync(
        string requestId,
        byte[] bytes,
        IReadOnlyList<string>? urls,
        string contentType,
        string baseUrl,
        IReadOnlyDictionary<string, string?> headers,
        string responseBody,
        CancellationToken cancellationToken
    )
    {
        var url = urls != null && urls.Count > 0 ? urls[0] : null;
        if (url == null)
        {
            throw new InvalidResponseDataException(
                responseBody,
                "Topaz returned no upload URL for request " + requestId + "."
            );
        }

        // Validate response-supplied upload URLs and reject redirects before the
        // video body can be replayed to another destination. Presigned URLs carry
        // their own credentials, so never attach the API key.
        if (!ProviderValues.IsSameOrigin(url, baseUrl))
        {
            DownloadUrls.ValidateDownloadUrl(url);
        }

        using var request = new HttpRequestMessage(HttpMethod.Put, url);
        var userAgentSuffix = "ai-sdk-topaz/" + AiSdkVersion.Version;
        var userAgent =
            headers.TryGetValue("User-Agent", out var configuredUserAgent)
            && configuredUserAgent != null
                ? configuredUserAgent.IndexOf(userAgentSuffix, StringComparison.Ordinal) >= 0
                    ? configuredUserAgent
                    : configuredUserAgent + " " + userAgentSuffix
                : userAgentSuffix;
        request.Headers.TryAddWithoutValidation("User-Agent", userAgent);
        var content = new ByteArrayContent(bytes);
        content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        request.Content = content;

        HttpResponseMessage response;
        try
        {
            response = await _provider
                .HttpClient.SendAsync(request, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException exception)
            when (cancellationToken.IsCancellationRequested)
        {
            throw new ApiUserAbortException(exception, cancellationToken);
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var body =
                    response.Content == null
                        ? string.Empty
                        : await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                throw new ApiException(
                    "Uploading the input video failed with status "
                        + ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture)
                        + ".",
                    (int)response.StatusCode,
                    body
                )
                {
                    Url = url,
                    // Upstream passes {} rather than the video bytes.
                    RequestBodyValues = RequestBodies.NoBody(),
                };
            }
        }
    }

    private async Task CancelQuietlyAsync(
        string requestId,
        string baseUrl,
        IReadOnlyDictionary<string, string?> headers
    )
    {
        try
        {
            // Deliberately not tied to the caller's cancellation token, which may be the
            // reason the start failed.
            await ProviderExchange
                .SendAsync(
                    _provider.HttpClient,
                    HttpMethod.Delete,
                    new Uri(baseUrl + "/video/" + PathSegments.Encode(requestId)),
                    null,
                    headers,
                    CancellationToken.None
                )
                .ConfigureAwait(false);
        }
        catch (Exception)
        {
            // Best effort: the original error is more useful to the caller.
        }
    }

    private static void AddUnsupportedWarnings(VideoModelCall call, List<OperationWarning> warnings)
    {
        // `generateVideo` requires a prompt, so an empty one is the expected way
        // to call an enhancement model and does not warrant a warning.
        if (!string.IsNullOrWhiteSpace(call.Prompt))
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "prompt",
                    "Topaz video models enhance an existing video and do not take a text prompt. "
                        + "The prompt was ignored."
                )
            );
        }

        if (call.AspectRatio != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "aspectRatio",
                    "Topaz video models do not support aspectRatio. Use `resolution`, or the "
                        + "`output` provider option, to set the output dimensions."
                )
            );
        }

        if (call.Seed != null)
        {
            warnings.Add(
                OperationWarning.Unsupported("seed", "Topaz video models do not support seed.")
            );
        }

        if (call.Duration != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "duration",
                    "Topaz video models enhance the whole input video, so duration was ignored. "
                        + "Pass the input duration via the `source.duration` provider option instead."
                )
            );
        }

        if (call.GenerateAudio != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "generateAudio",
                    "Topaz video models do not generate audio. Use the `output.audioTransfer` "
                        + "provider option to control how the input audio track is carried over."
                )
            );
        }

        if (call.FrameImages != null && call.FrameImages.Count > 0)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "frameImages",
                    "Topaz video models do not support first/last frame generation. The frame "
                        + "images were ignored."
                )
            );
        }

        if (call.N > 1)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "n",
                    "Topaz video models enhance one video per call. Only 1 video will be produced."
                )
            );
        }
    }

    private static VideoModelFile SelectInputVideo(
        VideoModelCall call,
        List<OperationWarning> warnings
    )
    {
        var references = call.InputReferences ?? Array.Empty<VideoModelFile>();
        var videos = references.Where(IsVideoReference).ToList();

        if (videos.Count == 0)
        {
            if (call.Image != null)
            {
                throw new InvalidArgumentException(
                    "image",
                    call.Image,
                    "Topaz video models enhance an existing video, not a still image. Pass the "
                        + "input video via `inputReferences`."
                );
            }

            throw new InvalidArgumentException(
                "inputReferences",
                null,
                "Topaz video models require an input video. Pass it via `inputReferences`, "
                    + "e.g. `inputReferences: [{ type: \"file\", mediaType: \"video/mp4\", data: bytes }]`. "
                    + "For URL references, include `mediaType` so the reference is recognized as a video."
            );
        }

        if (references.Count > 1)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "inputReferences",
                    "Topaz video models enhance a single video. Only the first video reference was used."
                )
            );
        }

        return videos[0];
    }

    private static bool IsVideoReference(VideoModelFile reference)
    {
        if (reference.Type == "file")
        {
            return (reference.MediaType ?? string.Empty)
                .ToLowerInvariant()
                .StartsWith("video/", StringComparison.Ordinal);
        }

        if (reference.MediaType != null)
        {
            return reference
                .MediaType.ToLowerInvariant()
                .StartsWith("video/", StringComparison.Ordinal);
        }

        return ContainerFromUrl(reference.Url ?? string.Empty) != null;
    }

    private static string ResolveContainer(VideoModelFile input, string? declaredContainer)
    {
        if (declaredContainer != null)
        {
            return declaredContainer;
        }

        if (input.Type == "file")
        {
            var mediaType = input.MediaType ?? string.Empty;
            if (!MediaTypeContainers.TryGetValue(mediaType.ToLowerInvariant(), out var container))
            {
                throw new InvalidArgumentException(
                    "inputReferences",
                    mediaType,
                    "Could not map the media type \""
                        + mediaType
                        + "\" onto a Topaz container. "
                        + "Set the `source.container` provider option explicitly."
                );
            }

            return container;
        }

        var url = input.Url ?? string.Empty;
        string? urlContainer = null;
        if (
            input.MediaType != null
            && MediaTypeContainers.TryGetValue(
                input.MediaType.ToLowerInvariant(),
                out var byMediaType
            )
        )
        {
            urlContainer = byMediaType;
        }
        else
        {
            urlContainer = ContainerFromUrl(url);
        }

        if (urlContainer == null)
        {
            throw new InvalidArgumentException(
                "inputReferences",
                url,
                "Could not determine the container of the input video at \""
                    + url
                    + "\". Set "
                    + "the `source.container` provider option, or pass `mediaType` on the reference."
            );
        }

        return urlContainer;
    }

    private static string? ContainerFromUrl(string url)
    {
        var withoutQuery = url.Split('?', '#')[0];
        var dot = withoutQuery.LastIndexOf('.');
        if (dot < 0 || dot == withoutQuery.Length - 1)
        {
            return null;
        }

        var extension = withoutQuery.Substring(dot + 1).ToLowerInvariant();
        return ExtensionContainers.TryGetValue(extension, out var container) ? container : null;
    }

    private static ResolvedSource ResolveSource(
        TopazVideoModelOptions topazOptions,
        string container
    )
    {
        var source = topazOptions.Source;
        var width = source?.Width;
        var height = source?.Height;
        var duration = source?.Duration;
        var frameRate = source?.FrameRate;

        if (
            width == null
            && height == null
            && duration == null
            && frameRate == null
            && source?.FrameCount == null
        )
        {
            return new ResolvedSource(container, null);
        }

        var frameCount = source?.FrameCount
            ?? (
                duration != null && frameRate != null
                    ? (int)Math.Round(duration.Value * frameRate.Value)
                    : null
            );

        var missing = new List<string>();
        if (width == null)
        {
            missing.Add("source.width");
        }

        if (height == null)
        {
            missing.Add("source.height");
        }

        if (duration == null)
        {
            missing.Add("source.duration");
        }

        if (frameRate == null)
        {
            missing.Add("source.frameRate");
        }

        if (
            width == null
            || height == null
            || duration == null
            || frameRate == null
            || frameCount == null
        )
        {
            throw new InvalidArgumentException(
                "providerOptions.topaz.source",
                null,
                "Source metadata must be complete. Missing: " + string.Join(", ", missing) + "."
            );
        }

        return new ResolvedSource(
            container,
            new SourceMetadata(
                duration.Value,
                frameRate.Value,
                frameCount.Value,
                width.Value,
                height.Value
            )
        );
    }

    private static (int? Width, int? Height) ParseResolution(string? resolution)
    {
        if (string.IsNullOrEmpty(resolution))
        {
            return (null, null);
        }

        var parts = resolution!.Split('x');
        int? width = null;
        int? height = null;
        if (
            parts.Length == 2
            && int.TryParse(
                parts[0],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var parsedWidth
            )
        )
        {
            width = parsedWidth;
        }

        if (
            parts.Length == 2
            && int.TryParse(
                parts[1],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var parsedHeight
            )
        )
        {
            height = parsedHeight;
        }

        return (width, height);
    }

    private static (JsonObject Output, string Container) BuildOutput(
        VideoModelCall call,
        TopazVideoModelOptions topazOptions,
        ResolvedSource source
    )
    {
        var output = topazOptions.Output;
        var resolution = ParseResolution(call.Resolution);

        var width = output?.Width ?? resolution.Width ?? source.Metadata?.Width;
        var height = output?.Height ?? resolution.Height ?? source.Metadata?.Height;

        if (width == null || height == null)
        {
            throw new InvalidArgumentException(
                "resolution",
                call.Resolution,
                "Topaz needs the output resolution. Set the `resolution` call option or the "
                    + "`output.width` / `output.height` provider options."
            );
        }

        var frameRate = output?.FrameRate ?? call.Fps ?? source.Metadata?.FrameRate;
        var audioTransfer = output?.AudioTransfer ?? "Copy";
        var container = ResolveOutputContainer(output, source.Container);

        var json = new JsonObject
        {
            ["resolution"] = new JsonObject
            {
                ["width"] = JsonValue.Create(width.Value),
                ["height"] = JsonValue.Create(height.Value),
            },
        };
        if (frameRate != null)
        {
            json["frameRate"] = JsonValue.Create(frameRate.Value);
        }

        json["audioTransfer"] = audioTransfer;
        if (audioTransfer != "None")
        {
            json["audioCodec"] = output?.AudioCodec ?? "AAC";
        }
        else if (output?.AudioCodec != null)
        {
            json["audioCodec"] = output.AudioCodec;
        }

        if (output?.AudioBitrate != null)
        {
            json["audioBitrate"] = output.AudioBitrate;
        }

        if (output?.VideoEncoder != null)
        {
            json["videoEncoder"] = output.VideoEncoder;
        }

        if (output?.VideoProfile != null)
        {
            json["videoProfile"] = output.VideoProfile;
        }

        if (output?.VideoBitrate != null)
        {
            json["videoBitrate"] = output.VideoBitrate;
        }

        if (output?.DynamicCompressionLevel != null)
        {
            json["dynamicCompressionLevel"] = output.DynamicCompressionLevel;
        }

        if (output?.CropToFit != null)
        {
            json["cropToFit"] = JsonValue.Create(output.CropToFit.Value);
        }

        json["container"] = container;
        return (json, container);
    }

    /// <summary>
    /// Mirrors Topaz's container rules so <see cref="DoStatusAsync"/> can report the media type of the file Topaz
    /// will actually produce.
    /// </summary>
    private static string ResolveOutputContainer(
        TopazVideoOutputOptions? output,
        string sourceContainer
    )
    {
        switch (output?.VideoEncoder)
        {
            case "ProRes":
                return "mov";
            case "AV1":
            case "VP9":
                return "mp4";
        }

        if (output?.Container != null)
        {
            return output.Container;
        }

        // The default H265 encoder only writes mp4, mov and mkv.
        return sourceContainer == "mov" || sourceContainer == "mkv" ? sourceContainer : "mp4";
    }

    private JsonArray BuildFilters(TopazVideoModelOptions topazOptions)
    {
        var filter = new JsonObject { ["model"] = ApiModelId };

        SetString(filter, "videoType", topazOptions.VideoType);
        SetString(filter, "auto", topazOptions.Auto);
        SetString(filter, "fieldOrder", topazOptions.FieldOrder);
        SetString(filter, "focusFixLevel", topazOptions.FocusFixLevel);
        SetNumber(filter, "compression", topazOptions.Compression);
        SetNumber(filter, "details", topazOptions.Details);
        SetNumber(filter, "prenoise", topazOptions.Prenoise);
        SetNumber(filter, "noise", topazOptions.Noise);
        SetNumber(filter, "halo", topazOptions.Halo);
        SetNumber(filter, "preblur", topazOptions.Preblur);
        SetNumber(filter, "blur", topazOptions.Blur);
        SetNumber(filter, "grain", topazOptions.Grain);
        SetNumber(filter, "grainSigma", topazOptions.GrainSigma);
        SetNumber(filter, "grainSize", topazOptions.GrainSize);
        SetString(filter, "grainType", topazOptions.GrainType);
        SetNumber(filter, "recoverOriginalDetailValue", topazOptions.RecoverOriginalDetailValue);
        SetNumber(filter, "sharpness", topazOptions.Sharpness);
        if (topazOptions.VideoBitDepth != null)
        {
            filter["videoBitDepth"] = JsonValue.Create(topazOptions.VideoBitDepth.Value);
        }

        SetString(filter, "videoCodec", topazOptions.VideoCodec);
        SetString(filter, "videoProfile", topazOptions.VideoProfile);
        if (topazOptions.Watermark != null)
        {
            filter["watermark"] = JsonValue.Create(topazOptions.Watermark.Value);
        }

        if (topazOptions.Filter is { } escapeHatch && escapeHatch.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in escapeHatch.EnumerateObject())
            {
                filter[property.Name] = property.Value.ToNode();
            }
        }

        var filters = new JsonArray { filter };
        if (topazOptions.AdditionalFilters != null)
        {
            foreach (var additional in topazOptions.AdditionalFilters)
            {
                filters.Add(additional.ToNode());
            }
        }

        return filters;
    }

    private static void SetString(JsonObject target, string name, string? value)
    {
        if (value != null)
        {
            target[name] = value;
        }
    }

    private static void SetNumber(JsonObject target, string name, double? value)
    {
        if (value != null)
        {
            target[name] = JsonValue.Create(value.Value);
        }
    }

    private static string RequireRequestId(string? requestId, string responseBody)
    {
        if (requestId == null)
        {
            throw new InvalidResponseDataException(
                responseBody,
                "Topaz did not return a requestId for the video request."
            );
        }

        return requestId;
    }

    // Maps to topazVideoStatusResponseSchema.
    private static JsonElement ValidateStatus(JsonElement root) =>
        root.ValueKind == JsonValueKind.Object
        && NullableString(root, "status")
        && NullableString(root, "message")
        && NullableString(root, "errorCode")
        && NullableStringOrNumber(root, "outputSize")
        && ValidEstimates(root)
        && (
            !root.TryGetProperty("download", out var download)
            || download.ValueKind == JsonValueKind.Null
            || (
                download.ValueKind == JsonValueKind.Object
                && NullableString(download, "url")
                && NullableStringOrNumber(download, "expiresAt")
            )
        )
            ? root
            : throw new InvalidDataException("Invalid Topaz video status response");

    // Maps to topazVideoExpressResponseSchema.
    private static JsonElement ValidateExpress(JsonElement root) =>
        root.ValueKind == JsonValueKind.Object
        && NullableString(root, "requestId")
        && NullableArray(root, "uploadUrls", JsonValueKind.String)
        && ValidEstimates(root)
            ? root
            : throw new InvalidDataException("Invalid Topaz video express response");

    // Maps to topazVideoEstimatesSchema.
    private static bool ValidEstimates(JsonElement root) =>
        !root.TryGetProperty("estimates", out var estimates)
        || estimates.ValueKind == JsonValueKind.Null
        || (
            estimates.ValueKind == JsonValueKind.Object
            && NullableArray(estimates, "cost", JsonValueKind.Number)
            && NullableArray(estimates, "time", JsonValueKind.Number)
        );

    private static bool NullableStringOrNumber(JsonElement root, string name) =>
        NullableString(root, name) || NullableNumber(root, name);

    private static bool NullableArray(JsonElement root, string name, JsonValueKind item) =>
        !root.TryGetProperty(name, out var value)
        || value.ValueKind == JsonValueKind.Null
        || (
            value.ValueKind == JsonValueKind.Array
            && value.EnumerateArray().All(entry => entry.ValueKind == item)
        );

    private static ExpressResponse ParseExpress(ProviderExchangeResult response)
    {
        var root = ResponseHandlers.ParseJsonResponse(response, ValidateExpress);

        List<string>? uploadUrls = null;
        if (
            root.TryGetProperty("uploadUrls", out var urls)
            && urls.ValueKind == JsonValueKind.Array
        )
        {
            uploadUrls = new List<string>();
            foreach (var entry in urls.EnumerateArray())
            {
                if (entry.ValueKind == JsonValueKind.String)
                {
                    uploadUrls.Add(entry.GetStringValue()!);
                }
            }
        }

        return new ExpressResponse(
            StringProperty(root, "requestId"),
            uploadUrls,
            EstimatesCost(root)
        );
    }

    private static JsonElement? EstimatesCost(JsonElement root)
    {
        if (
            root.TryGetProperty("estimates", out var estimates)
            && estimates.ValueKind == JsonValueKind.Object
            && estimates.TryGetProperty("cost", out var cost)
            && cost.ValueKind == JsonValueKind.Array
        )
        {
            return cost.Clone();
        }

        return null;
    }

    private static double? LowerBoundCredits(JsonElement? cost)
    {
        if (cost == null || cost.Value.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        double? minimum = null;
        foreach (var entry in cost.Value.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.Number)
            {
                continue;
            }

            var value = entry.GetDouble();
            minimum = minimum == null || value < minimum.Value ? value : minimum;
        }

        return minimum;
    }

    private static VideoOperation ReadOperation(object? operation)
    {
        JsonElement? element = null;
        if (operation is JsonElement json)
        {
            element = json;
        }
        else if (operation is JsonNode node)
        {
            var document = node.ToElement();
            element = document;
        }

        if (
            element is { ValueKind: JsonValueKind.Object } operationElement
            && StringProperty(operationElement, "requestId") is { } requestId
        )
        {
            return new VideoOperation(
                requestId,
                StringProperty(operationElement, "outputContainer")
            );
        }

        throw new InvalidArgumentException(
            "operation",
            operation,
            "Topaz operations are objects with a requestId and an optional outputContainer."
        );
    }

    private static void AddNode(JsonObject target, string name, JsonElement? value)
    {
        if (value != null)
        {
            target[name] = value.Value.ToNode();
        }
    }

    private static void AddRaw(JsonObject target, string name, JsonElement? value)
    {
        AddNode(target, name, value);
    }

    private static void AddRawProperty(
        JsonObject target,
        string name,
        JsonElement root,
        string property
    )
    {
        if (root.TryGetProperty(property, out var value) && value.ValueKind != JsonValueKind.Null)
        {
            target[name] = value.ToNode();
        }
    }

    private sealed class ExpressResponse
    {
        public ExpressResponse(
            string? requestId,
            IReadOnlyList<string>? uploadUrls,
            JsonElement? estimatesCost
        )
        {
            RequestId = requestId;
            UploadUrls = uploadUrls;
            EstimatesCost = estimatesCost;
        }

        public string? RequestId { get; }

        public IReadOnlyList<string>? UploadUrls { get; }

        public JsonElement? EstimatesCost { get; }
    }

    private sealed class VideoOperation
    {
        public VideoOperation(string requestId, string? outputContainer)
        {
            RequestId = requestId;
            OutputContainer = outputContainer;
        }

        public string RequestId { get; }

        public string? OutputContainer { get; }
    }

    private sealed class SourceMetadata
    {
        public SourceMetadata(
            double duration,
            double frameRate,
            int frameCount,
            int width,
            int height
        )
        {
            Duration = duration;
            FrameRate = frameRate;
            FrameCount = frameCount;
            Width = width;
            Height = height;
        }

        public double Duration { get; }

        public double FrameRate { get; }

        public int FrameCount { get; }

        public int Width { get; }

        public int Height { get; }
    }

    private sealed class ResolvedSource
    {
        public ResolvedSource(string container, SourceMetadata? metadata)
        {
            Container = container;
            Metadata = metadata;
        }

        public string Container { get; }

        public SourceMetadata? Metadata { get; }
    }
}
