// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.ByteDance;

/// <summary>
/// ByteDance Seedance video model. <see cref="DoStartAsync"/> creates a task and <see cref="DoStatusAsync"/> reads it.
/// The operation is a JSON object with the <c>taskId</c> and the <c>resolvedInputs</c> that were sent.
/// </summary>
public sealed class ByteDanceVideoModel : IVideoModel
{
    private static readonly HashSet<string> HandledOptions = new(StringComparer.Ordinal)
    {
        "watermark",
        "generateAudio",
        "cameraFixed",
        "returnLastFrame",
        "serviceTier",
        "draft",
        "omniReferenceTaskType",
        "outputFormat",
        "lastFrameImage",
        "referenceImages",
        "referenceVideos",
        "referenceAudio",
        "pollIntervalMs",
        "pollTimeoutMs",
    };

    private static readonly Dictionary<string, string> Resolutions = new(StringComparer.Ordinal)
    {
        ["854x480"] = "480p",
        ["480x854"] = "480p",
        ["864x496"] = "480p",
        ["496x864"] = "480p",
        ["752x560"] = "480p",
        ["560x752"] = "480p",
        ["640x640"] = "480p",
        ["992x432"] = "480p",
        ["432x992"] = "480p",
        ["864x480"] = "480p",
        ["480x864"] = "480p",
        ["736x544"] = "480p",
        ["544x736"] = "480p",
        ["960x416"] = "480p",
        ["416x960"] = "480p",
        ["832x480"] = "480p",
        ["480x832"] = "480p",
        ["624x624"] = "480p",
        ["1280x720"] = "720p",
        ["720x1280"] = "720p",
        ["1112x834"] = "720p",
        ["834x1112"] = "720p",
        ["960x960"] = "720p",
        ["1470x630"] = "720p",
        ["630x1470"] = "720p",
        ["1248x704"] = "720p",
        ["704x1248"] = "720p",
        ["1120x832"] = "720p",
        ["832x1120"] = "720p",
        ["1504x640"] = "720p",
        ["640x1504"] = "720p",
        ["1920x1080"] = "1080p",
        ["1080x1920"] = "1080p",
        ["1664x1248"] = "1080p",
        ["1248x1664"] = "1080p",
        ["1440x1440"] = "1080p",
        ["2206x946"] = "1080p",
        ["946x2206"] = "1080p",
        ["1920x1088"] = "1080p",
        ["1088x1920"] = "1080p",
        ["2176x928"] = "1080p",
        ["928x2176"] = "1080p",
        ["3840x2160"] = "4k",
        ["2160x3840"] = "4k",
        ["3326x2494"] = "4k",
        ["2494x3326"] = "4k",
        ["2880x2880"] = "4k",
        ["4398x1886"] = "4k",
    };

    // Upstream's byteDanceTaskResponseSchema.
    private static readonly JsonNode TaskResponseSchema = JsonStrings.ParseLiteral(
        """{"type":"object","properties":{"id":{"type":["string","null"]}}}"""
    )!;

    // Upstream's byteDanceStatusResponseSchema.
    private static readonly JsonNode StatusResponseSchema = JsonStrings.ParseLiteral(
        """
        {
          "type": "object",
          "required": ["status"],
          "properties": {
            "id": { "type": ["string", "null"] },
            "model": { "type": ["string", "null"] },
            "status": { "type": "string" },
            "output_format": { "type": ["string", "null"] },
            "resolution": { "type": ["string", "null"] },
            "ratio": { "type": ["string", "null"] },
            "duration": { "type": ["number", "null"] },
            "content": {
              "type": ["object", "null"],
              "properties": {
                "video_url": { "type": ["string", "null"] },
                "last_frame_url": { "type": ["string", "null"] }
              }
            },
            "usage": {
              "type": ["object", "null"],
              "properties": { "completion_tokens": { "type": ["number", "null"] } }
            },
            "error": {
              "type": ["object", "null"],
              "properties": {
                "code": { "type": ["string", "null"] },
                "message": { "type": ["string", "null"] }
              }
            }
          }
        }
        """
    )!;

    private readonly ByteDanceProvider _provider;
    private readonly Func<DateTimeOffset> _clock;

    /// <summary>Creates a model. <paramref name="clock"/> sets the response timestamp.</summary>
    public ByteDanceVideoModel(
        ByteDanceProvider provider,
        string modelId,
        Func<DateTimeOffset>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _clock = clock ?? (() => DateTimeOffset.UtcNow);
    }

    /// <inheritdoc />
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public string Provider => "bytedance.video";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>ByteDance creates one video per task.</summary>
    public int? MaxVideosPerCall => 1;

    /// <inheritdoc />
    public bool CanGenerate => false;

    /// <inheritdoc />
    public bool CanStart => true;

    /// <inheritdoc />
    public bool CanStatus => true;

    /// <summary>False. Progress notifications need a protocol-aware receiver, so a webhook URL is only forwarded as <c>callback_url</c>.</summary>
    public bool CanWebhook => false;

    /// <inheritdoc />
    public Task<int?> ResolveMaxVideosPerCallAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(MaxVideosPerCall);
    }

    /// <summary>Starts a task and polls it until the video is ready.</summary>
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
    )
    {
        throw new NotSupportedException("ByteDance generates videos with doStart and doStatus.");
    }

    /// <inheritdoc />
    public async Task<VideoStartResult> DoStartAsync(
        VideoModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var timestamp = _clock();
        var warnings = new List<OperationWarning>();
        var (body, resolvedInputs) = Build(call, warnings);
        if (call.WebhookUrl != null)
        {
            body["callback_url"] = call.WebhookUrl;
        }

        var url = ApiKeys.Combine(_provider.Options.BaseUrl, "contents/generations/tasks");
        var response = await ProviderExchange
            .SendAsync(
                _provider._httpClient,
                HttpMethod.Post,
                url,
                ProviderExchange.Json(body.StringifyJson()),
                ProviderExchange.Merge(
                    await _provider.CreateHeadersAsync(cancellationToken).ConfigureAwait(false),
                    call.Headers
                ),
                cancellationToken,
                errorResponseHandler: ByteDanceError.FailedResponseHandler,
                requestBodyValues: body
            )
            .ConfigureAwait(false);
        var created = ParseResponse(response, url.AbsoluteUri, TaskResponseSchema, body);
        var taskId = String(created, "id");
        if (string.IsNullOrEmpty(taskId))
        {
            throw new AiSdkException("No task ID returned from API");
        }

        var operation = OperationJson.Parse(
            new JsonObject
            {
                ["taskId"] = taskId,
                ["resolvedInputs"] = resolvedInputs,
            }.StringifyJson()
        );
        return new VideoStartResult(operation, warnings, response: Response(response, timestamp));
    }

    /// <inheritdoc />
    public async Task<VideoStatusResult> DoStatusAsync(
        VideoModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var timestamp = _clock();
        var operation = call.Operation is JsonElement { ValueKind: JsonValueKind.Object } value
            ? value
            : default;
        var taskId = String(operation, "taskId");
        if (taskId == null)
        {
            throw new InvalidArgumentException(
                "operation",
                call.Operation,
                "ByteDance operations are objects with a taskId."
            );
        }

        var headers = ProviderExchange.Merge(
            await _provider.CreateHeadersAsync(cancellationToken).ConfigureAwait(false),
            call.Headers
        );
        var url = ApiKeys
            .Combine(
                _provider.Options.BaseUrl,
                "contents/generations/tasks/" + PathSegments.Encode(taskId)
            )
            .AbsoluteUri;
        var response = await ProviderExchange
            .GetResponseUrlAsync(
                _provider._httpClient,
                url,
                _provider.Options.BaseUrl,
                Download.ValidateDownloadUrl,
                headers,
                cancellationToken,
                ProviderExchange.DownloadClient(_provider.Options),
                ProviderExchange.UserAgentOnly(headers),
                errorResponseHandler: ByteDanceError.FailedResponseHandler
            )
            .ConfigureAwait(false);
        var root = ParseResponse(response, url, StatusResponseSchema);
        var status = String(root, "status");
        if (status == "succeeded")
        {
            var content = root.TryGetProperty("content", out var contentElement)
                ? contentElement
                : default;
            var videoUrl = String(content, "video_url");
            if (string.IsNullOrEmpty(videoUrl))
            {
                throw new AiSdkException("No video URL in response. Task ID: " + taskId);
            }

            var metadata = new JsonObject { ["taskId"] = taskId };
            if (root.TryGetProperty("usage", out var usage))
            {
                metadata["usage"] = usage.ToNode();
            }

            if (String(content, "last_frame_url") is { } lastFrameUrl)
            {
                metadata["lastFrameUrl"] = lastFrameUrl;
            }

            // Absent on operations started by versions that did not record it.
            if (
                operation.TryGetProperty("resolvedInputs", out var resolvedInputs)
                && resolvedInputs.ValueKind != JsonValueKind.Null
            )
            {
                metadata["resolvedInputs"] = resolvedInputs.ToNode();
            }

            if (String(root, "resolution") is { } resolution)
            {
                metadata["resolution"] = resolution;
            }

            if (String(root, "ratio") is { } ratio)
            {
                metadata["ratio"] = ratio;
            }

            if (
                root.TryGetProperty("duration", out var duration)
                && duration.ValueKind == JsonValueKind.Number
            )
            {
                metadata["duration"] = duration.ToNode();
            }

            return new VideoStatusResult(
                "completed",
                new[]
                {
                    new VideoOutput(
                        "url",
                        videoUrl,
                        mediaType: String(root, "output_format") == "mov"
                            ? "video/quicktime"
                            : "video/mp4"
                    ),
                },
                providerMetadata: OperationJson.Parse(
                    new JsonObject { ["bytedance"] = metadata }.StringifyJson()
                ),
                response: Response(response, timestamp)
            );
        }

        // ModelArk documents "cancelled"; "canceled" is accepted too.
        if (status is "failed" or "expired" or "cancelled" or "canceled")
        {
            var error = root.TryGetProperty("error", out var errorElement) ? errorElement : default;
            var details = String(error, "message")
                ?? String(error, "code")
                ?? JsonSchemas.Stringify(root.ToNode());
            return new VideoStatusResult(
                "error",
                error: "Video generation " + status + ". Task ID: " + taskId + ". " + details,
                response: Response(response, timestamp)
            );
        }

        return new VideoStatusResult("pending", response: Response(response, timestamp));
    }

    /// <inheritdoc />
    public Task<VideoWebhook> HandleWebhookAsync(
        Func<Task<VideoWebhook>> webhook,
        CancellationToken cancellationToken
    )
    {
        throw new NotSupportedException(
            "ByteDance forwards a webhook URL as callback_url but does not handle webhooks."
        );
    }

    private (JsonObject Body, JsonObject ResolvedInputs) Build(
        VideoModelCall call,
        List<OperationWarning> warnings
    )
    {
        // Undefined when there are none, so every lookup below finds nothing.
        var options = ByteDanceVideoModelOptions.Parse(call.ProviderOptionsElement) ?? default;

        // Polling runs through doStart and doStatus, so the old provider poll options do nothing.
        foreach (var setting in new[] { "pollIntervalMs", "pollTimeoutMs" })
        {
            if (Option(options, setting) != null)
            {
                warnings.Add(
                    new OperationWarning(
                        "deprecated",
                        message: "`"
                            + setting
                            + "` is ignored. Polling is orchestrated by the AI SDK: pass `poll: { intervalMs, timeoutMs }` to `generateVideo` instead.",
                        setting: setting
                    )
                );
            }
        }

        if (call.Fps != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "fps",
                    "ByteDance video models do not support custom FPS. Frame rate is fixed at 24 fps."
                )
            );
        }

        if (call.N > 1)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "n",
                    "ByteDance video models do not support generating multiple videos per call. Only 1 video will be generated."
                )
            );
        }

        var content = new JsonArray();
        if (call.Prompt != null)
        {
            content.Add(new JsonObject { ["type"] = "text", ["text"] = call.Prompt });
        }

        var startImage = Frame(call, "first_frame") ?? call.Image;
        var lastFrame = Frame(call, "last_frame") is { } frame
            ? DataUri(frame)
            : Option(options, "lastFrameImage")?.GetStringValue();
        var references = References(call, options, warnings);
        if (startImage != null)
        {
            var image = Part("image_url", DataUri(startImage), null);
            if (lastFrame != null)
            {
                image["role"] = "first_frame";
            }
            else if (references.Count > 0)
            {
                image["role"] = "reference_image";
            }

            content.Add(image);
        }

        if (lastFrame != null)
        {
            content.Add(Part("image_url", lastFrame, "last_frame"));
        }

        foreach (var reference in references)
        {
            content.Add(reference);
        }

        foreach (var audio in Strings(options, "referenceAudio"))
        {
            content.Add(Part("audio_url", audio, "reference_audio"));
        }

        var body = new JsonObject { ["model"] = ModelId, ["content"] = content };
        if (call.AspectRatio != null)
        {
            body["ratio"] = call.AspectRatio;
        }

        if (call.Duration != null)
        {
            body["duration"] = call.Duration;
        }

        if (call.Seed != null)
        {
            body["seed"] = call.Seed;
        }

        if (call.Resolution != null)
        {
            body["resolution"] = Resolutions.TryGetValue(call.Resolution, out var mapped)
                ? mapped
                : call.Resolution;
        }

        // The top-level setting wins over the older provider option.
        if (call.GenerateAudio is { } generateAudio)
        {
            body["generate_audio"] = generateAudio;
        }
        else if (Option(options, "generateAudio") is { } legacyAudio)
        {
            body["generate_audio"] = legacyAudio.ToNode();
        }

        if (options.ValueKind == JsonValueKind.Object)
        {
            Copy(options, "watermark", body, "watermark");
            Copy(options, "cameraFixed", body, "camera_fixed");
            Copy(options, "returnLastFrame", body, "return_last_frame");
            Copy(options, "serviceTier", body, "service_tier");
            Copy(options, "draft", body, "draft");
            Copy(options, "omniReferenceTaskType", body, "omni_reference_task_type");
            Copy(options, "outputFormat", body, "output_format");
            foreach (
                var option in options
                    .EnumerateObject()
                    .Where(option => !HandledOptions.Contains(option.Name))
            )
            {
                body[option.Name] = option.Value.ToNode();
            }
        }

        // Counted from the final body: frame images drop references, inputReferences replace the
        // legacy reference options, and a raw `content` provider option replaces the built content.
        var videoCount = body["content"] is JsonArray entries
            ? entries.Count(entry =>
                entry is JsonObject part
                && part["type"] is JsonValue type
                && type.TryGetValue(out string? name)
                && name == "video_url"
            )
            : 0;

        return (body, new JsonObject { ["videoCount"] = videoCount });
    }

    // Frames replace every reference. Input references replace the provider reference lists.
    private static List<JsonObject> References(
        VideoModelCall call,
        JsonElement options,
        List<OperationWarning> warnings
    )
    {
        var references = new List<JsonObject>();
        if (call.FrameImages is { Count: > 0 })
        {
            return references;
        }

        if (call.InputReferences is { Count: > 0 } inputs)
        {
            foreach (var input in inputs)
            {
                if (input.Type == "url" && input.MediaType == null)
                {
                    warnings.Add(
                        OperationWarning.Unsupported(
                            "inputReferences",
                            "ByteDance requires an explicit mediaType to route URL references as video, audio or image. Pass { data: url, mediaType: \"video/mp4\" } for video references. The reference was treated as an image."
                        )
                    );
                }

                var topLevel =
                    input.MediaType != null
                        ? MediaTypes.GetTopLevelMediaType(input.MediaType)
                        : null;
                references.Add(
                    topLevel switch
                    {
                        "video" => Part("video_url", DataUri(input), "reference_video"),
                        "audio" => Part("audio_url", DataUri(input), "reference_audio"),
                        _ => Part("image_url", DataUri(input), "reference_image"),
                    }
                );
            }

            return references;
        }

        references.AddRange(
            Strings(options, "referenceImages")
                .Select(url => Part("image_url", url, "reference_image"))
        );
        references.AddRange(
            Strings(options, "referenceVideos")
                .Select(url => Part("video_url", url, "reference_video"))
        );
        return references;
    }

    private static VideoModelFile? Frame(VideoModelCall call, string frameType)
    {
        return call.FrameImages?.FirstOrDefault(frame => frame.FrameType == frameType)?.Image;
    }

    private static JsonObject Part(string type, string url, string? role)
    {
        var part = new JsonObject
        {
            ["type"] = type,
            [type] = new JsonObject { ["url"] = url },
        };
        if (role != null)
        {
            part["role"] = role;
        }

        return part;
    }

    private static string DataUri(VideoModelFile file)
    {
        return file.Url
            ?? "data:"
                + file.MediaType
                + ";base64,"
                + Convert.ToBase64String(file.Data ?? Array.Empty<byte>());
    }

    private ProviderResponse Response(ProviderExchangeResult response, DateTimeOffset timestamp)
    {
        return new ProviderResponse(
            response.Headers,
            timestamp: timestamp.UtcDateTime,
            modelId: ModelId
        );
    }

    private static void Copy(JsonElement options, string name, JsonObject body, string field)
    {
        if (Option(options, name) is { } value)
        {
            body[field] = value.ToNode();
        }
    }

    private static JsonElement? Option(JsonElement options, string name)
    {
        return
            options.ValueKind == JsonValueKind.Object
            && options.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null
            ? value
            : null;
    }

    private static IEnumerable<string> Strings(JsonElement options, string name)
    {
        return Option(options, name) is { ValueKind: JsonValueKind.Array } values
            ? values
                .EnumerateArray()
                .Select(value => value.GetStringValue() ?? string.Empty)
                .ToList()
            : Enumerable.Empty<string>();
    }

    // Returns the documented fields only, as upstream's zod objects do.
    private static JsonElement ParseResponse(
        ProviderExchangeResult response,
        string url,
        JsonNode schema,
        JsonObject? requestBodyValues = null
    )
    {
        return ResponseHandlers.ParseJsonResponse(
            response.Body,
            response.StatusCode,
            url,
            response.Headers,
            value =>
                JsonSchemaValidator.TryApply(value, schema, out var projected, out var error)
                    ? projected
                    : throw new InvalidDataException(error),
            requestBodyValues
        );
    }

    private static string? String(JsonElement element, string name)
    {
        return
            element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
    }
}
