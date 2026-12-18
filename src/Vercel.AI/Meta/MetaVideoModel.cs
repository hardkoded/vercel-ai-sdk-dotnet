// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Meta;

/// <summary>Configuration of <see cref="MetaVideoModel"/>. Maps to <c>MetaVideoModelConfig</c>.</summary>
public sealed class MetaVideoModelConfig
{
    /// <summary>Creates a config. <paramref name="headers"/> maps <c>headers</c>.</summary>
    public MetaVideoModelConfig(
        string provider,
        string baseUrl,
        Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers,
        HttpClient httpClient
    )
    {
        Provider = provider ?? throw new ArgumentNullException(nameof(provider));
        BaseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
        Headers = headers ?? throw new ArgumentNullException(nameof(headers));
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    /// <summary>Provider id, for example <c>meta.video</c>.</summary>
    public string Provider { get; }

    /// <summary>API base URL.</summary>
    public string BaseUrl { get; }

    /// <summary>Resolves the request headers, including the credential.</summary>
    public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }

    /// <summary>Maps <c>fetch</c>: the HTTP client for API calls.</summary>
    public HttpClient HttpClient { get; }

    /// <summary>Client for redirect hops off the API origin. It must not follow redirects. Defaults to a client that does not.</summary>
    public HttpClient? DownloadHttpClient { get; set; }

    /// <summary>Sets the response timestamp and defaults to UTC now. Maps to <c>_internal.currentDate</c>.</summary>
    public Func<DateTime>? CurrentDate { get; set; }
}

/// <summary>
/// Meta Muse Video 2 model over <c>/videos</c>. <see cref="DoStartAsync"/> creates a job and <see cref="DoStatusAsync"/> reads it
/// and downloads the MP4 once it is completed. The operation is a JSON object with <c>videoId</c>, <c>referenceVideoCount</c> and
/// <c>hasPreviousVideo</c>. Maps to <c>MetaVideoModel</c>.
/// </summary>
public sealed class MetaVideoModel : IVideoModel, IVideoCaller
{
    // Positive whole-number decimal strings (rejects 0, negatives, fractions, hex, exponents).
    private static readonly Regex PositiveDecimalIntegerPattern = new(
        @"\A[1-9][0-9]*\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    // Documented 720p output sizes for Muse Video 2.
    private static readonly Dictionary<string, string> FrameSizeMap = new(StringComparer.Ordinal)
    {
        ["1280x720"] = "16:9",
        ["720x1280"] = "9:16",
        ["960x720"] = "4:3",
        ["720x960"] = "3:4",
        ["720x720"] = "1:1",
        ["1680x720"] = "21:9",
    };

    private static readonly TimeSpan BodyReadTimeout = TimeSpan.FromMinutes(5);

    private const long MaxSafeInteger = 9007199254740991;

    private readonly MetaVideoModelConfig _config;

    /// <summary>Creates a model.</summary>
    public MetaVideoModel(string modelId, MetaVideoModelConfig config)
    {
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _config = config ?? throw new ArgumentNullException(nameof(config));
    }

    /// <summary>
    /// Serializes the model id and config for a workflow boundary: the provider id, the base URL, and the resolved
    /// request headers, including the <c>Authorization</c> header with the API key. Maps to <c>[WORKFLOW_SERIALIZE]</c>.
    /// Store the result as a secret. A credential that resolves asynchronously cannot cross the boundary, so this throws.
    /// </summary>
    public SerializedModelOptions Serialize()
    {
        var resolved = _config.Headers(CancellationToken.None);
        if (!resolved.IsCompleted)
        {
            throw new AiSdkException(
                "An asynchronous API key cannot be serialized. Use a value or a synchronous callback."
            );
        }

        var headers = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in resolved.GetAwaiter().GetResult())
        {
            if (pair.Value != null)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        return ModelOptionsSerialization.SerializeModelOptions(
            ModelId,
            new Dictionary<string, object?>
            {
                ["provider"] = _config.Provider,
                ["baseURL"] = _config.BaseUrl,
                ["headers"] = headers,
            }
        );
    }

    /// <summary>Restores a model from <see cref="Serialize"/>. Maps to <c>[WORKFLOW_DESERIALIZE]</c>.</summary>
    /// <param name="serialized">The serialized model id and config.</param>
    /// <param name="apiKey">API key. It replaces the serialized <c>Authorization</c> header. Without it, the serialized key is used, or the <c>META_API_KEY</c> environment variable when the config has none.</param>
    /// <param name="handler">HTTP handler. Pass one from tests.</param>
    public static MetaVideoModel Deserialize(
        SerializedModelOptions serialized,
        string? apiKey = null,
        HttpMessageHandler? handler = null
    )
    {
        serialized = serialized ?? throw new ArgumentNullException(nameof(serialized));
        var options = new OpenAICompatibleOptions
        {
            ApiKey = apiKey,
            BaseUrl = MetaImageModel.BaseUrlOf(serialized) ?? MetaProvider.DefaultBaseUrl,
        };
        foreach (var header in MetaImageModel.HeadersOf(serialized))
        {
            var name = header.Key;
            var value = header.Value;
            if (name.Equals("authorization", StringComparison.OrdinalIgnoreCase))
            {
                const string bearer = "Bearer ";
                if (apiKey is null && value.StartsWith(bearer, StringComparison.OrdinalIgnoreCase))
                {
                    options.ApiKey = value.Substring(bearer.Length);
                }
            }
            else if (!name.Equals("user-agent", StringComparison.OrdinalIgnoreCase))
            {
                options.Headers[name] = value;
            }
        }

        return (MetaVideoModel)MetaProvider.Create(options, handler).VideoModel(serialized.ModelId);
    }

    /// <inheritdoc />
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public string Provider => _config.Provider;

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>Meta creates one video per job.</summary>
    public int? MaxVideosPerCall => 1;

    /// <inheritdoc />
    public bool CanGenerate => false;

    /// <inheritdoc />
    public bool CanStart => true;

    /// <inheritdoc />
    public bool CanStatus => true;

    /// <summary>False. Meta does not send webhooks to this model.</summary>
    public bool CanWebhook => false;

    /// <inheritdoc />
    public Task<int?> ResolveMaxVideosPerCallAsync(CancellationToken cancellationToken) =>
        Task.FromResult(MaxVideosPerCall);

    /// <summary>Starts a job and polls it until the video is ready.</summary>
    public async Task<VideoResult> DoGenerateAsync(
        VideoCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? throw new ArgumentNullException(nameof(options));
        var result = await GenerateVideo
            .GenerateVideoAsync(
                new GenerateVideoRequest
                {
                    Model = this,
                    Prompt = new VideoPrompt(options.Prompt),
                    Duration = options.DurationSeconds,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        return new VideoResult(null, result.Video.Data, result.Video.MediaType);
    }

    /// <inheritdoc />
    public Task<VideoModelResult> DoGenerateAsync(
        VideoModelCall call,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException("Meta generates videos with doStart and doStatus.");

    /// <inheritdoc />
    public Task<VideoWebhook> HandleWebhookAsync(
        Func<Task<VideoWebhook>> webhook,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException("Meta does not handle webhooks.");

    /// <inheritdoc />
    public async Task<VideoStartResult> DoStartAsync(
        VideoModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var currentDate = CurrentDate();
        var (body, warnings, referenceVideoCount, hasPreviousVideo) = BuildRequest(call);

        var response = await ProviderExchange
            .SendAsync(
                _config.HttpClient,
                HttpMethod.Post,
                ApiKeys.Combine(_config.BaseUrl, "/videos"),
                ProviderExchange.Json(body.ToJsonString()),
                ProviderExchange.Merge(
                    await _config.Headers(cancellationToken).ConfigureAwait(false),
                    call.Headers
                ),
                cancellationToken,
                MetaError.FailedResponseHandler
            )
            .ConfigureAwait(false);

        using var document = JsonDocument.Parse(response.Body);
        var job = document.RootElement;
        var videoId = String(job, "id");
        if (string.IsNullOrEmpty(videoId))
        {
            throw new InvalidResponseDataException(
                job.Clone(),
                "Meta video API did not return a video id."
            );
        }

        if (String(job, "status") == "failed")
        {
            throw new AiSdkException(
                FormatFailureMessage(videoId, ExtractErrorMetadata(Property(job, "error")))
            );
        }

        var metadata = BuildProviderMetadata(
            videoId,
            job,
            referenceVideoCount,
            hasPreviousVideo,
            null
        );
        return new VideoStartResult(
            Operation(videoId, referenceVideoCount, hasPreviousVideo),
            warnings,
            MetaMetadata(metadata),
            new ProviderResponse(response.Headers, timestamp: currentDate, modelId: ModelId)
        );
    }

    /// <inheritdoc />
    public async Task<VideoStatusResult> DoStatusAsync(
        VideoModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var (videoId, referenceVideoCount, hasPreviousVideo) = ReadOperation(call.Operation);

        var currentDate = CurrentDate();
        var headers = ProviderExchange.Merge(
            await _config.Headers(cancellationToken).ConfigureAwait(false),
            call.Headers
        );

        var statusUrl = ApiKeys.Combine(_config.BaseUrl, "/videos/" + PathSegments.Encode(videoId));
        var status = await GetAsync(statusUrl.AbsoluteUri, headers, cancellationToken)
            .ConfigureAwait(false);
        var providerResponse = new ProviderResponse(
            status.Headers,
            timestamp: currentDate,
            modelId: ModelId
        );

        using var document = JsonDocument.Parse(status.Body);
        var job = document.RootElement;
        var jobStatus = String(job, "status");

        if (jobStatus is "queued" or "in_progress")
        {
            return new VideoStatusResult(
                "pending",
                providerMetadata: MetaMetadata(
                    BuildProviderMetadata(videoId, job, referenceVideoCount, hasPreviousVideo, null)
                ),
                response: providerResponse
            );
        }

        if (jobStatus == "failed")
        {
            var errorMetadata = ExtractErrorMetadata(Property(job, "error"));
            return new VideoStatusResult(
                "error",
                error: FormatFailureMessage(videoId, errorMetadata),
                providerMetadata: MetaMetadata(
                    BuildProviderMetadata(
                        videoId,
                        job,
                        referenceVideoCount,
                        hasPreviousVideo,
                        errorMetadata
                    )
                ),
                response: providerResponse
            );
        }

        if (jobStatus != "completed")
        {
            throw new InvalidResponseDataException(
                job.Clone(),
                "Meta returned an unexpected video job status: "
                    + (
                        Property(job, "status").ValueKind == JsonValueKind.Undefined
                            ? "undefined"
                            : Property(job, "status").GetRawText()
                    )
                    + "."
            );
        }

        // Validate completed job metadata before downloading the MP4.
        var jobMetadata = BuildProviderMetadata(
            videoId,
            job,
            referenceVideoCount,
            hasPreviousVideo,
            null
        );

        // Download the MP4 through the authenticated /content endpoint. Because this runs inside doStatus, a retryable
        // 429/5xx download failure is retried as a status check without creating the job again, and
        // MetaVideoContentDeliveryError keeps the completed job metadata if delivery fails for good.
        var contentUrl = statusUrl.AbsoluteUri + "/content";
        ProviderExchangeResult content;
        try
        {
            content = await GetAsync(contentUrl, headers, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // A caller cancel surfaces as cancellation, not as a delivery error.
            throw;
        }
        catch (Exception error) when (!cancellationToken.IsCancellationRequested)
        {
            var apiError = error as ApiException;
            throw new MetaVideoContentDeliveryError(
                videoId,
                jobMetadata,
                "Meta video content download failed after completion for video "
                    + videoId
                    + ": "
                    + error.Message,
                apiError?.Url ?? contentUrl,
                apiError?.StatusCode,
                apiError?.ResponseHeaders,
                apiError?.ResponseBody,
                apiError?.IsRetryable ?? false,
                apiError?.ErrorData,
                error
            );
        }

        var contentType = content
            .Headers.FirstOrDefault(header =>
                string.Equals(header.Key, "content-type", StringComparison.OrdinalIgnoreCase)
            )
            .Value?.Split(';')[0]
            .Trim();
        var mediaType =
            contentType != null && contentType.StartsWith("video/", StringComparison.Ordinal)
                ? contentType
                : "video/mp4";

        // Keep top-level fields for single-clip callers and `videos` so the SDK concatenates per-video metadata when
        // generating multiple clips (n > 1).
        return new VideoStatusResult(
            "completed",
            [new VideoOutput("binary", data: content.Bytes, mediaType: mediaType)],
            warnings: [],
            providerMetadata: MetaMetadata(
                new MetaVideoProviderMetadata
                {
                    Id = jobMetadata.Id,
                    Status = jobMetadata.Status,
                    Seconds = jobMetadata.Seconds,
                    Size = jobMetadata.Size,
                    CreatedAt = jobMetadata.CreatedAt,
                    CompletedAt = jobMetadata.CompletedAt,
                    ReferenceVideoCount = jobMetadata.ReferenceVideoCount,
                    HasPreviousVideo = jobMetadata.HasPreviousVideo,
                    Usage = jobMetadata.Usage,
                    Error = jobMetadata.Error,
                    Videos = [jobMetadata],
                }
            ),
            response: providerResponse
        );
    }

    private async Task<ProviderExchangeResult> GetAsync(
        string url,
        IReadOnlyDictionary<string, string?> headers,
        CancellationToken cancellationToken
    )
    {
        // Headers arrive under the request timeout; the body read gets its own bound so a stalled body ends.
        using var bodyBound = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        bodyBound.CancelAfter(BodyReadTimeout);
        return await ProviderExchange
            .GetResponseUrlAsync(
                _config.HttpClient,
                url,
                _config.BaseUrl,
                Download.ValidateDownloadUrl,
                headers,
                cancellationToken,
                ProviderExchange.DownloadClient(_config.DownloadHttpClient),
                ProviderExchange.UserAgentOnly(headers),
                failedResponseHandler: MetaError.FailedResponseHandler,
                bodyCancellationToken: bodyBound.Token
            )
            .ConfigureAwait(false);
    }

    private static JsonElement Operation(
        string videoId,
        int referenceVideoCount,
        bool hasPreviousVideo
    ) =>
        OperationJson.Parse(
            new JsonObject
            {
                ["videoId"] = videoId,
                ["referenceVideoCount"] = referenceVideoCount,
                ["hasPreviousVideo"] = hasPreviousVideo,
            }.ToJsonString()
        );

    // Maps to validateTypes with metaVideoOperationSchema.
    private static (string VideoId, int ReferenceVideoCount, bool HasPreviousVideo) ReadOperation(
        object? operation
    )
    {
        if (
            operation is JsonElement { ValueKind: JsonValueKind.Object } value
            && String(value, "videoId") is { Length: > 0 } videoId
            && Property(value, "referenceVideoCount") is { ValueKind: JsonValueKind.Number } count
            && count.TryGetInt32(out var referenceVideoCount)
            && referenceVideoCount >= 0
            && Property(value, "hasPreviousVideo")
                is { ValueKind: JsonValueKind.True or JsonValueKind.False } previous
        )
        {
            return (videoId, referenceVideoCount, previous.GetBoolean());
        }

        throw new InvalidArgumentException(
            "operation",
            operation,
            "Meta operations are objects with a videoId, a referenceVideoCount and a hasPreviousVideo."
        );
    }

    private static JsonElement MetaMetadata(MetaVideoJobMetadata metadata) =>
        OperationJson.Parse(new JsonObject { ["meta"] = metadata.ToJsonObject() }.ToJsonString());

    private (
        JsonObject Body,
        List<OperationWarning> Warnings,
        int ReferenceVideoCount,
        bool HasPreviousVideo
    ) BuildRequest(VideoModelCall options)
    {
        var warnings = new List<OperationWarning>();
        var metaOptions = MetaVideoModelOptions.Parse(options.ProviderOptions);

        if (options.N > 1)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "n",
                    "Meta video models generate one video per call. Only 1 video will be generated."
                )
            );
        }

        if (options.Fps is { } fps && fps != 24)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "fps",
                    "Meta video models generate video at a fixed 24 fps."
                )
            );
        }

        if (options.Seed != null)
        {
            warnings.Add(
                OperationWarning.Unsupported("seed", "Meta video models do not support seed.")
            );
        }

        if (options.GenerateAudio == false)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "generateAudio",
                    "Meta video models always generate audio alongside the video."
                )
            );
        }

        // Resolution and ratio mapping: provider options take precedence over standard call options. Documented 720p
        // frame sizes imply a ratio when no explicit ratio or aspectRatio is given.
        string? frameSizeRatio = null;
        var hasFrameSize =
            options.Resolution != null
            && FrameSizeMap.TryGetValue(options.Resolution, out frameSizeRatio);

        var resolution = metaOptions?.Resolution;
        if (options.Resolution != null)
        {
            var isNamed720p = string.Equals(
                options.Resolution,
                "720p",
                StringComparison.OrdinalIgnoreCase
            );
            if (resolution != null)
            {
                if (!hasFrameSize && !isNamed720p)
                {
                    warnings.Add(
                        OperationWarning.Unsupported(
                            "resolution",
                            "Unsupported resolution \""
                                + options.Resolution
                                + "\". Meta Muse Video 2 only supports 720p; providerOptions.meta.resolution (\""
                                + resolution
                                + "\") was used instead."
                        )
                    );
                }
            }
            else if (hasFrameSize || isNamed720p)
            {
                resolution = "720p";
            }
            else
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "resolution",
                        "Unsupported resolution \""
                            + options.Resolution
                            + "\". Meta Muse Video 2 only supports 720p "
                            + "(1280x720, 720x1280, 960x720, 720x960, 720x720, 1680x720)."
                    )
                );
            }
        }

        var ratio = metaOptions?.Ratio;
        if (ratio == null && options.AspectRatio != null)
        {
            if (MetaVideoModelOptions.Ratios.Contains(options.AspectRatio))
            {
                ratio = options.AspectRatio;
            }
            else
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "aspectRatio",
                        "Unsupported aspect ratio \""
                            + options.AspectRatio
                            + "\". Meta Muse Video 2 supports "
                            + string.Join(", ", MetaVideoModelOptions.Ratios)
                            + "."
                    )
                );
            }
        }

        if (ratio == null && hasFrameSize)
        {
            ratio = frameSizeRatio;
        }

        var referenceImages = new JsonArray();
        var referenceVideos = new JsonArray();
        var referenceAudios = new JsonArray();

        // Standard start/first-frame image maps to the first entry in reference_images.
        var firstFrameImage = options
            .FrameImages?.FirstOrDefault(frame => frame.FrameType == "first_frame")
            ?.Image;
        if (options.FrameImages?.Any(frame => frame.FrameType == "last_frame") == true)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "frameImages",
                    "Meta video models do not support last_frame conditioning. The last_frame was ignored."
                )
            );
        }

        var startImage = firstFrameImage ?? options.Image;
        if (startImage != null)
        {
            if (NonImageFrameMediaType(startImage) != null)
            {
                var feature = firstFrameImage != null ? "frameImages" : "image";
                warnings.Add(
                    OperationWarning.Unsupported(
                        feature,
                        "Meta video models only accept an image for "
                            + (firstFrameImage != null ? "first_frame" : "image")
                            + "; the \""
                            + startImage.MediaType
                            + "\" input was ignored. Pass video or audio clips via inputReferences or providerOptions.meta."
                    )
                );
            }
            else
            {
                referenceImages.Add(
                    new JsonObject
                    {
                        ["image_url"] = FileDataConversions.ConvertImageModelFileToDataUri(
                            startImage
                        ),
                    }
                );
            }
        }

        // Standard inputReferences are routed by top-level media type.
        foreach (var file in options.InputReferences ?? [])
        {
            var topLevelMediaType = TopLevelMediaType(file.MediaType);
            var uri = FileDataConversions.ConvertImageModelFileToDataUri(file);
            switch (topLevelMediaType)
            {
                case "image":
                    referenceImages.Add(new JsonObject { ["image_url"] = uri });
                    break;
                case "video":
                    referenceVideos.Add(new JsonObject { ["video_url"] = uri });
                    break;
                case "audio":
                    referenceAudios.Add(new JsonObject { ["audio_url"] = uri });
                    break;
                case null:
                    warnings.Add(
                        new OperationWarning(
                            "compatibility",
                            feature: "inputReferences",
                            details: "Meta routes inputReferences by mediaType; the reference without a mediaType was sent as an image. "
                                + "Pass { data, mediaType } to send a video or audio reference."
                        )
                    );
                    referenceImages.Add(new JsonObject { ["image_url"] = uri });
                    break;
                default:
                    warnings.Add(
                        OperationWarning.Unsupported(
                            "inputReferences",
                            "Meta video models only accept image, video, and audio references; the \""
                                + file.MediaType
                                + "\" reference was ignored."
                        )
                    );
                    break;
            }
        }

        foreach (var reference in metaOptions?.ReferenceImages ?? [])
        {
            referenceImages.Add(new JsonObject { [reference.Key] = reference.Value });
        }

        foreach (var reference in metaOptions?.ReferenceVideos ?? [])
        {
            referenceVideos.Add(new JsonObject { [reference.Key] = reference.Value });
        }

        foreach (var reference in metaOptions?.ReferenceAudios ?? [])
        {
            referenceAudios.Add(new JsonObject { [reference.Key] = reference.Value });
        }

        var previousVideo = metaOptions?.PreviousVideo;

        var body = new JsonObject { ["model"] = ModelId };
        if (options.Prompt != null)
        {
            body["prompt"] = options.Prompt;
        }

        if (referenceImages.Count > 0)
        {
            body["reference_images"] = referenceImages;
        }

        if (referenceVideos.Count > 0)
        {
            body["reference_videos"] = referenceVideos;
        }

        if (referenceAudios.Count > 0)
        {
            body["reference_audios"] = referenceAudios;
        }

        if (previousVideo != null)
        {
            body["previous_video"] = new JsonObject { [previousVideo.Key] = previousVideo.Value };
        }

        if (options.Duration is { } duration)
        {
            body["duration"] = duration;
        }

        if (ratio != null)
        {
            body["ratio"] = ratio;
        }

        if (resolution != null)
        {
            body["resolution"] = resolution;
        }

        if (metaOptions?.SafetyIdentifierValue != null)
        {
            body["safety_identifier"] = metaOptions.SafetyIdentifierValue;
        }

        return (body, warnings, referenceVideos.Count, previousVideo != null);
    }

    private static string? TopLevelMediaType(string? mediaType)
    {
        if (mediaType == null)
        {
            return null;
        }

        var slash = mediaType.IndexOf('/');
        return (slash >= 0 ? mediaType.Substring(0, slash) : mediaType).ToLowerInvariant();
    }

    private static string? NonImageFrameMediaType(VideoModelFile file)
    {
        var topLevel = TopLevelMediaType(file.MediaType);
        return topLevel is null or "image" ? null : topLevel;
    }

    // Maps to buildProviderMetadata.
    private static MetaVideoJobMetadata BuildProviderMetadata(
        string videoId,
        JsonElement job,
        int referenceVideoCount,
        bool hasPreviousVideo,
        MetaVideoErrorMetadata? errorMetadata
    ) =>
        new()
        {
            Id = videoId,
            Status = String(job, "status"),
            Seconds = ParseSeconds(Property(job, "seconds"), job),
            Size = String(job, "size"),
            CreatedAt = Number(job, "created_at"),
            CompletedAt = Number(job, "completed_at"),
            ReferenceVideoCount = referenceVideoCount,
            HasPreviousVideo = hasPreviousVideo,
            Usage = ExtractUsageMetadata(Property(job, "usage")),
            Error = errorMetadata,
        };

    private static long? ParseSeconds(JsonElement value, JsonElement job)
    {
        if (value.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind == JsonValueKind.Number)
        {
            if (value.TryGetInt64(out var number) && number > 0 && number <= MaxSafeInteger)
            {
                return number;
            }
        }
        else if (
            value.ValueKind == JsonValueKind.String
            && PositiveDecimalIntegerPattern.IsMatch(value.GetString()!)
            && long.TryParse(
                value.GetString(),
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var parsed
            )
            && parsed <= MaxSafeInteger
        )
        {
            return parsed;
        }

        throw new InvalidResponseDataException(
            job.Clone(),
            "Meta returned an invalid video duration (\"seconds\"): " + value.GetRawText() + "."
        );
    }

    private static MetaVideoErrorMetadata? ExtractErrorMetadata(JsonElement jobError)
    {
        if (jobError.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        List<MetaVideoBlockReason>? blockReasons = null;
        if (Property(jobError, "block_reasons") is { ValueKind: JsonValueKind.Array } reasons)
        {
            blockReasons =
            [
                .. reasons
                    .EnumerateArray()
                    .Select(reason => new MetaVideoBlockReason
                    {
                        Rule = String(reason, "rule"),
                        ContentType = String(reason, "content_type"),
                    }),
            ];
        }

        var metadata = new MetaVideoErrorMetadata
        {
            Code = String(jobError, "code"),
            Message = String(jobError, "message"),
            Retryable = Property(jobError, "retryable")
                is { ValueKind: JsonValueKind.True or JsonValueKind.False } retryable
                ? retryable.GetBoolean()
                : null,
            BlockReasons = blockReasons,
        };

        return
            metadata.Code == null
            && metadata.Message == null
            && metadata.Retryable == null
            && metadata.BlockReasons == null
            ? null
            : metadata;
    }

    private static string FormatFailureMessage(string videoId, MetaVideoErrorMetadata? error)
    {
        var qualifiers = new List<string>();
        if (error?.Code != null)
        {
            qualifiers.Add("code: " + error.Code);
        }

        if (error?.Retryable is { } retryable)
        {
            qualifiers.Add("retryable: " + (retryable ? "true" : "false"));
        }

        var qualifierSuffix =
            qualifiers.Count > 0 ? " (" + string.Join(", ", qualifiers) + ")" : "";

        var blockReasonSummary = error?.BlockReasons is { Count: > 0 } reasons
            ? string.Join(
                ", ",
                reasons
                    .Select(reason =>
                        string.Join(
                            "/",
                            new[] { reason.Rule, reason.ContentType }.Where(part =>
                                !string.IsNullOrEmpty(part)
                            )
                        )
                    )
                    .Where(summary => summary.Length > 0)
            )
            : "";
        var blockReasonSuffix =
            blockReasonSummary.Length > 0 ? " [block reasons: " + blockReasonSummary + "]" : "";

        if (!string.IsNullOrEmpty(error?.Message))
        {
            return "Meta video generation failed"
                + qualifierSuffix
                + ": "
                + error!.Message
                + blockReasonSuffix;
        }

        return "Meta video generation failed for video "
            + videoId
            + qualifierSuffix
            + blockReasonSuffix;
    }

    // Tolerant: anything but an object of non-negative finite numbers is dropped, so an unexpected shape does not
    // discard a completed clip.
    private static MetaVideoUsageMetadata? ExtractUsageMetadata(JsonElement rawUsage)
    {
        if (rawUsage.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (
            !ReadNonNegativeNumber(rawUsage, "output_video_seconds", out var outputVideoSeconds)
            || !ReadNonNegativeNumber(rawUsage, "input_video_seconds", out var inputVideoSeconds)
            || !ReadNonNegativeNumber(rawUsage, "input_images", out var inputImages)
        )
        {
            return null;
        }

        return outputVideoSeconds == null && inputVideoSeconds == null && inputImages == null
            ? null
            : new MetaVideoUsageMetadata
            {
                OutputVideoSeconds = outputVideoSeconds,
                InputVideoSeconds = inputVideoSeconds,
                InputImages = inputImages,
            };
    }

    private static bool ReadNonNegativeNumber(JsonElement record, string name, out double? value)
    {
        value = null;
        var element = Property(record, name);
        if (element.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
        {
            return true;
        }

        if (element.ValueKind == JsonValueKind.Number && element.TryGetDouble(out var number))
        {
            if (number >= 0 && !double.IsInfinity(number))
            {
                value = number;
                return true;
            }
        }

        return false;
    }

    private DateTime CurrentDate() => _config.CurrentDate?.Invoke() ?? DateTime.UtcNow;

    private static JsonElement Property(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value)
            ? value
            : default;

    private static string? String(JsonElement element, string name) =>
        Property(element, name) is { ValueKind: JsonValueKind.String } value
            ? value.GetString()
            : null;

    private static double? Number(JsonElement element, string name) =>
        Property(element, name) is { ValueKind: JsonValueKind.Number } value
        && value.TryGetDouble(out var number)
            ? number
            : null;
}
