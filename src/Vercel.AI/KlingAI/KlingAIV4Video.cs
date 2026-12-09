// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.KlingAI;

/// <summary>Kling 4.0+ video request and result mapping. Maps to <c>klingai-v4-video.ts</c>.</summary>
internal static class KlingAIV4Video
{
    private static readonly IReadOnlyDictionary<int, string> s_klingV4ResolutionTiers =
        new Dictionary<int, string>
        {
            [720] = "720p",
            [1080] = "1080p",
            [2160] = "4k",
        };

    private static readonly IReadOnlyDictionary<int, string> s_klingV4FlashResolutionTiers =
        new Dictionary<int, string> { [720] = "720p" };

    private static readonly HashSet<string> s_supportedVideoAspectRatios = new(
        StringComparer.Ordinal
    )
    {
        "21:9",
        "16:9",
        "9:16",
        "1:1",
        "4:3",
        "3:4",
        "adaptive",
    };

    private static readonly HashSet<string> s_omniOnlyContentTypes = new(StringComparer.Ordinal)
    {
        "refer_image",
        "feature_video",
        "base_video",
        "element",
    };

    private static readonly string[] s_legacyOnlyVideoOptions =
    [
        "mode",
        "negativePrompt",
        "sound",
        "cfgScale",
        "cameraControl",
        "staticMask",
        "dynamicMasks",
        "multiShot",
        "shotType",
        "multiPrompt",
        "elementList",
        "voiceList",
        "videoUrl",
        "characterOrientation",
        "keepOriginalSound",
    ];

    /// <summary>
    /// Builds the endpoint path and the body of a Kling 4.0+ video request, and adds the warnings for what it
    /// leaves out. Maps to <c>buildKlingV4VideoRequest</c>.
    /// </summary>
    internal static (string EndpointPath, JsonObject Body) BuildKlingV4VideoRequest(
        string modelId,
        VideoModelCall options,
        KlingAIVideoModelOptions klingaiOptions,
        List<OperationWarning> warnings
    )
    {
        if (options.Seed != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "seed",
                    "KlingAI video models do not support seed for deterministic generation."
                )
            );
        }

        if (options.Fps != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "fps",
                    "KlingAI video models do not support custom FPS."
                )
            );
        }

        if (options.N > 1)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "n",
                    "KlingAI video models do not support generating multiple videos per call. Only 1 video will be generated."
                )
            );
        }

        if (options.GenerateAudio == false)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "generateAudio",
                    "KlingAI 4.0 video models always generate audio and do not support disabling audio."
                )
            );
        }

        foreach (var key in s_legacyOnlyVideoOptions)
        {
            if (klingaiOptions.Get(key) != null)
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "providerOptions.klingai." + key,
                        "providerOptions.klingai." + key + " is not supported by " + modelId + "."
                    )
                );
            }
        }

        var isFlash = modelId.EndsWith("-flash", StringComparison.Ordinal);
        var contentItems = new List<JsonObject>();
        var frameImages = options.FrameImages;
        var inputReferences = options.InputReferences;
        var elements = klingaiOptions.Get("elements");

        if (klingaiOptions.Get("contents") is { } contents)
        {
            if (
                options.Image != null
                || frameImages is { Count: > 0 }
                || inputReferences is { Count: > 0 }
                || elements is { ValueKind: JsonValueKind.Array } list && list.GetArrayLength() > 0
            )
            {
                warnings.Add(
                    new OperationWarning(
                        "compatibility",
                        feature: "providerOptions.klingai.contents",
                        details: "providerOptions.klingai.contents overrides top-level image, frameImages, inputReferences, and elements."
                    )
                );
            }

            var hasPrompt = false;
            foreach (var item in contents.EnumerateArray())
            {
                var type = Str(item, "type")!;
                if (type == "prompt")
                {
                    hasPrompt = true;
                    contentItems.Add(
                        new JsonObject { ["type"] = "prompt", ["text"] = Str(item, "text") }
                    );
                }
                else if (isFlash && (type == "middle_frame" || type == "last_frame"))
                {
                    warnings.Add(
                        OperationWarning.Unsupported(
                            "providerOptions.klingai.contents." + type,
                            modelId + " does not support " + type + "; it was ignored."
                        )
                    );
                }
                else if (type == "element")
                {
                    contentItems.Add(
                        new JsonObject
                        {
                            ["type"] = "element",
                            ["element_id"] = Str(item, "elementId"),
                            ["id"] = Str(item, "id"),
                        }
                    );
                }
                else
                {
                    var entry = new JsonObject { ["type"] = type, ["url"] = Str(item, "url") };
                    if (Str(item, "id") is { } id)
                    {
                        entry["id"] = id;
                    }

                    contentItems.Add(entry);
                }
            }

            if (!hasPrompt && options.Prompt != null)
            {
                contentItems.Insert(
                    0,
                    new JsonObject { ["type"] = "prompt", ["text"] = options.Prompt }
                );
            }
        }
        else
        {
            if (options.Prompt != null)
            {
                contentItems.Add(new JsonObject { ["type"] = "prompt", ["text"] = options.Prompt });
            }

            var firstFrame = frameImages
                ?.FirstOrDefault(frame => frame.FrameType == "first_frame")
                ?.Image
                ?? options.Image;
            if (firstFrame != null)
            {
                if (IsVideoFile(firstFrame))
                {
                    warnings.Add(
                        OperationWarning.Unsupported(
                            "frameImages",
                            "KlingAI does not accept video as a frame image; it was ignored."
                        )
                    );
                }
                else
                {
                    contentItems.Add(
                        new JsonObject
                        {
                            ["type"] = "first_frame",
                            ["url"] = KlingAIV4Tasks.FileToKlingBase64OrUrl(firstFrame),
                            ["id"] = "frame_1",
                        }
                    );
                }
            }

            var imageIndex = 1;
            var videoIndex = 1;
            var usedBaseVideo = false;
            foreach (var reference in inputReferences ?? [])
            {
                if (IsAudioFile(reference))
                {
                    warnings.Add(
                        OperationWarning.Unsupported(
                            "inputReferences",
                            "KlingAI 4.0 does not accept audio files in inputReferences."
                        )
                    );
                    continue;
                }

                if (IsVideoFile(reference))
                {
                    if (reference.Type != "url")
                    {
                        warnings.Add(
                            OperationWarning.Unsupported(
                                "inputReferences",
                                "KlingAI 4.0 video references require a URL; binary/base64 video input was ignored."
                            )
                        );
                        continue;
                    }

                    var videoType = "feature_video";
                    if (klingaiOptions.String("referenceVideoType") == "base")
                    {
                        if (!usedBaseVideo)
                        {
                            videoType = "base_video";
                            usedBaseVideo = true;
                        }
                        else
                        {
                            warnings.Add(
                                new OperationWarning(
                                    "compatibility",
                                    feature: "providerOptions.klingai.referenceVideoType",
                                    details: "KlingAI 4.0 supports at most one base_video; additional reference videos were sent as feature_video."
                                )
                            );
                        }
                    }

                    contentItems.Add(
                        new JsonObject
                        {
                            ["type"] = videoType,
                            ["url"] = reference.Url,
                            ["id"] =
                                "video_" + (videoIndex++).ToString(CultureInfo.InvariantCulture),
                        }
                    );
                }
                else
                {
                    contentItems.Add(
                        new JsonObject
                        {
                            ["type"] = "refer_image",
                            ["url"] = KlingAIV4Tasks.FileToKlingBase64OrUrl(reference),
                            ["id"] =
                                "image_" + (imageIndex++).ToString(CultureInfo.InvariantCulture),
                        }
                    );
                }
            }

            if (elements is { ValueKind: JsonValueKind.Array } elementList)
            {
                foreach (var element in elementList.EnumerateArray())
                {
                    contentItems.Add(
                        new JsonObject
                        {
                            ["type"] = "element",
                            ["element_id"] = Str(element, "elementId"),
                            ["id"] = Str(element, "id"),
                        }
                    );
                }
            }

            var lastFrame = frameImages
                ?.FirstOrDefault(frame => frame.FrameType == "last_frame")
                ?.Image;
            if (lastFrame != null)
            {
                if (isFlash)
                {
                    warnings.Add(
                        OperationWarning.Unsupported(
                            "frameImages",
                            modelId + " does not support last_frame; it was ignored."
                        )
                    );
                }
                else if (IsVideoFile(lastFrame))
                {
                    warnings.Add(
                        OperationWarning.Unsupported(
                            "frameImages",
                            "KlingAI does not accept video as a frame image; it was ignored."
                        )
                    );
                }
                else
                {
                    contentItems.Add(
                        new JsonObject
                        {
                            ["type"] = "last_frame",
                            ["url"] = KlingAIV4Tasks.FileToKlingBase64OrUrl(lastFrame),
                            ["id"] = "last_frame",
                        }
                    );
                }
            }
            else if (klingaiOptions.String("imageTail") is { } imageTail)
            {
                if (isFlash)
                {
                    warnings.Add(
                        OperationWarning.Unsupported(
                            "providerOptions.klingai.imageTail",
                            modelId + " does not support imageTail (last_frame); it was ignored."
                        )
                    );
                }
                else
                {
                    contentItems.Add(
                        new JsonObject
                        {
                            ["type"] = "last_frame",
                            ["url"] = imageTail,
                            ["id"] = "last_frame",
                        }
                    );
                }
            }
        }

        var nonPromptItems = contentItems.Where(item => Type(item) != "prompt").ToList();
        var hasOmniOnlyContent = nonPromptItems.Any(item =>
            s_omniOnlyContentTypes.Contains(Type(item) ?? string.Empty)
        );
        var hasKeyframes = nonPromptItems.Any(item =>
            Type(item) is "first_frame" or "middle_frame" or "last_frame"
        );

        var resolution = ResolveV4Resolution(modelId, options, klingaiOptions, warnings);
        var aspectRatio = klingaiOptions.String("aspectRatio");
        if (aspectRatio == null && options.AspectRatio != null)
        {
            var normalized = options.AspectRatio == "7:3" ? "21:9" : options.AspectRatio;
            if (s_supportedVideoAspectRatios.Contains(normalized))
            {
                aspectRatio = normalized;
            }
            else
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "aspectRatio",
                        "KlingAI video generation does not support aspect ratio "
                            + options.AspectRatio
                            + "; it was ignored."
                    )
                );
            }
        }

        var audio = klingaiOptions.String("audio");

        string endpoint;
        if (klingaiOptions.String("endpoint") is { } explicitEndpoint)
        {
            endpoint = explicitEndpoint;
        }
        else if (hasOmniOnlyContent || audio != null || aspectRatio == "adaptive")
        {
            endpoint = "omni-video";
        }
        else if (hasKeyframes)
        {
            // /image-to-video does not accept settings.aspect_ratio, whereas /omni-video
            // supports both keyframes and explicit aspect ratios.
            endpoint = aspectRatio != null ? "omni-video" : "image-to-video";
        }
        else
        {
            endpoint = "text-to-video";
        }

        // Kling 4.0 Flash image-to-video defines first_frame as { type, url } only.
        if (isFlash && endpoint == "image-to-video")
        {
            foreach (var item in contentItems.Where(item => Type(item) == "first_frame"))
            {
                item.Remove("id");
            }
        }

        var settings = new JsonObject();
        if (resolution != null)
        {
            settings["resolution"] = resolution;
        }

        if (options.Duration != null)
        {
            settings["duration"] = options.Duration;
        }

        if (endpoint == "omni-video")
        {
            if (audio != null)
            {
                settings["audio"] = audio;
            }

            if (aspectRatio != null)
            {
                settings["aspect_ratio"] = aspectRatio;
            }
        }
        else if (endpoint == "text-to-video")
        {
            if (audio != null)
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "providerOptions.klingai.audio",
                        "providerOptions.klingai.audio is only supported on the omni-video endpoint."
                    )
                );
            }

            if (aspectRatio == "adaptive")
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "aspectRatio",
                        "aspectRatio \"adaptive\" is only supported on the omni-video endpoint."
                    )
                );
            }
            else if (aspectRatio != null)
            {
                settings["aspect_ratio"] = aspectRatio;
            }

            if (nonPromptItems.Count > 0)
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "image",
                        "KlingAI text-to-video does not accept image, video, or element inputs; they were ignored."
                    )
                );
            }
        }
        else
        {
            // image-to-video
            if (audio != null)
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "providerOptions.klingai.audio",
                        "providerOptions.klingai.audio is only supported on the omni-video endpoint."
                    )
                );
            }

            if (aspectRatio != null)
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "aspectRatio",
                        "KlingAI image-to-video does not support aspectRatio. The output dimensions are determined by the input image."
                    )
                );
            }
        }

        var requestOptions = new JsonObject();
        var callbackUrl = klingaiOptions.String("callbackUrl") ?? options.WebhookUrl;
        if (callbackUrl != null)
        {
            requestOptions["callback_url"] = callbackUrl;
        }

        if (klingaiOptions.String("externalTaskId") is { } externalTaskId)
        {
            requestOptions["external_task_id"] = externalTaskId;
        }

        if (klingaiOptions.Get("watermarkEnabled") is { } watermarkEnabled)
        {
            requestOptions["watermark_info"] = new JsonObject
            {
                ["enabled"] = JsonNode.Parse(watermarkEnabled.GetRawText()),
            };
        }

        var body = new JsonObject();
        if (endpoint == "text-to-video")
        {
            var promptItem = contentItems.FirstOrDefault(item => Type(item) == "prompt");
            body["prompt"] = (
                promptItem?["text"] is JsonValue text && text.TryGetValue<string>(out var value)
                    ? value
                    : null
            )
                ?? options.Prompt
                ?? string.Empty;
        }
        else
        {
            var array = new JsonArray();
            foreach (var item in contentItems)
            {
                array.Add(item);
            }

            body["contents"] = array;
        }

        if (settings.Count > 0)
        {
            body["settings"] = settings;
        }

        if (requestOptions.Count > 0)
        {
            body["options"] = requestOptions;
        }

        return ("/" + endpoint + "/" + PathSegments.Encode(modelId), body);
    }

    /// <summary>
    /// Builds the completed status of a Kling 4.0+ video task. Throws when the task has no video output.
    /// Maps to <c>buildKlingV4VideoCompletedResult</c>.
    /// </summary>
    internal static VideoStatusResult BuildKlingV4VideoCompletedResult(
        KlingAIV4TaskItem task,
        string taskId,
        ProviderResponse response
    )
    {
        var videoOutputs = (task.Outputs ?? [])
            .Where(output => output.Type == "video" && !string.IsNullOrEmpty(output.Url))
            .ToList();
        if (videoOutputs.Count == 0)
        {
            throw new AiSdkException("No videos in response. Response: " + task.Raw);
        }

        var videos = videoOutputs
            .Select(output => new VideoOutput("url", output.Url, mediaType: "video/mp4"))
            .ToList();
        var videoMetadata = new JsonArray();
        foreach (var output in videoOutputs)
        {
            var entry = new JsonObject { ["id"] = output.Id ?? string.Empty, ["url"] = output.Url };
            if (!string.IsNullOrEmpty(output.WatermarkUrl))
            {
                entry["watermarkUrl"] = output.WatermarkUrl;
            }

            if (!string.IsNullOrEmpty(output.Duration))
            {
                entry["duration"] = output.Duration;
            }

            videoMetadata.Add(entry);
        }

        var klingai = new JsonObject { ["taskId"] = taskId, ["videos"] = videoMetadata };
        if (KlingAIV4Tasks.FormatKlingV4UsageMetadata(task.Usage) is { } usage)
        {
            klingai["usage"] = usage;
        }

        if (KlingAIV4Tasks.FormatKlingV4BillingMetadata(task.Billing) is { } billing)
        {
            klingai["billing"] = billing;
        }

        return new VideoStatusResult(
            "completed",
            videos,
            providerMetadata: OperationJson.Parse(
                new JsonObject { ["klingai"] = klingai }.ToJsonString()
            ),
            response: response
        );
    }

    private static string? ResolveV4Resolution(
        string modelId,
        VideoModelCall options,
        KlingAIVideoModelOptions klingaiOptions,
        List<OperationWarning> warnings
    )
    {
        if (klingaiOptions.String("resolution") is { } explicitResolution)
        {
            return explicitResolution;
        }

        if (options.Resolution == null)
        {
            return null;
        }

        var tiers = modelId.EndsWith("-flash", StringComparison.Ordinal)
            ? s_klingV4FlashResolutionTiers
            : s_klingV4ResolutionTiers;
        var tier = MapResolutionToTier(options.Resolution, tiers);
        if (tier == null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "resolution",
                    "Resolution "
                        + options.Resolution
                        + " does not map to a supported tier ("
                        + string.Join(", ", tiers.Values)
                        + "); the default resolution was used."
                )
            );
        }

        return tier;
    }

    private static string? MapResolutionToTier(
        string resolution,
        IReadOnlyDictionary<int, string> tiers
    )
    {
        var parts = resolution.Split('x');
        if (
            parts.Length == 2
            && int.TryParse(
                parts[0],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var width
            )
            && int.TryParse(
                parts[1],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var height
            )
            && tiers.TryGetValue(Math.Min(width, height), out var tier)
        )
        {
            return tier;
        }

        return null;
    }

    private static bool IsVideoFile(VideoModelFile file) =>
        file.MediaType != null && MediaTypes.GetTopLevelMediaType(file.MediaType) == "video";

    private static bool IsAudioFile(VideoModelFile file) =>
        file.MediaType != null && MediaTypes.GetTopLevelMediaType(file.MediaType) == "audio";

    private static string? Type(JsonObject item) =>
        item["type"] is JsonValue value && value.TryGetValue<string>(out var type) ? type : null;

    private static string? Str(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}
