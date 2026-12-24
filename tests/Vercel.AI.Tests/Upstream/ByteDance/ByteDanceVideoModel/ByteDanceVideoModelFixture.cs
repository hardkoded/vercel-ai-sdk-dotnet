// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ByteDance;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceFixture;
using ByteDanceVideoModelType = Vercel.AI.ByteDance.ByteDanceVideoModel;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel;

/// <summary>Shared model, handler and call helpers for the ByteDanceVideoModel upstream tests.</summary>
internal static class ByteDanceVideoModelFixture
{
    internal const string VideoPrompt = "A futuristic city with flying cars";
    internal const string VideoModelId = "seedance-1-0-pro-250528";
    internal const string TasksUrl =
        "https://ark.ap-southeast.bytepluses.com/api/v3/contents/generations/tasks";
    internal const string TaskId = "test-task-id-123";
    internal const string TextPart = "{\"type\":\"text\",\"text\":\"" + VideoPrompt + "\"}";
    internal const string Succeeded =
        "{\"id\":\"test-task-id-123\",\"model\":\"seedance-1-0-pro-250528\",\"status\":\"succeeded\",\"content\":{\"video_url\":\"https://bytedance.cdn/files/video-output.mp4\",\"last_frame_url\":\"https://bytedance.cdn/files/video-output-last-frame.png\"},\"usage\":{\"completion_tokens\":100},\"resolution\":\"720p\",\"ratio\":\"16:9\",\"duration\":5}";
    internal const string DeprecatedPollMessage = "poll: { intervalMs, timeoutMs }";

    internal static ByteDanceVideoModelType VideoModel(
        ParityHandler handler,
        string modelId = VideoModelId,
        Func<DateTimeOffset>? clock = null,
        Action<OpenAICompatibleOptions>? configure = null
    )
    {
        var options = new OpenAICompatibleOptions { ApiKey = "test-key" };
        configure?.Invoke(options);
        return new ByteDanceVideoModelType(
            ByteDanceProvider.Create(options, handler),
            modelId,
            clock
        );
    }

    internal static ParityHandler VideoHandler(
        string start = "{\"id\":\"test-task-id-123\"}",
        string status = Succeeded
    )
    {
        return new ParityHandler(call =>
            ParityHandler.Json(call.Method == HttpMethod.Post ? start : status)
        );
    }

    internal static VideoModelCall Start(
        int n = 1,
        string? aspectRatio = null,
        string? resolution = null,
        double? duration = null,
        int? fps = null,
        int? seed = null,
        VideoModelFile? image = null,
        IReadOnlyList<VideoFrameFile>? frames = null,
        IReadOnlyList<VideoModelFile>? references = null,
        bool? generateAudio = null,
        string options = "{}",
        Dictionary<string, string>? headers = null,
        string? webhookUrl = null
    )
    {
        return new VideoModelCall(
            VideoPrompt,
            n,
            aspectRatio,
            resolution,
            duration,
            fps,
            seed,
            image,
            frames,
            references,
            generateAudio,
            OperationJson.ToDictionary(OperationJson.Parse("{\"bytedance\":" + options + "}")),
            headers ?? new Dictionary<string, string>(),
            CancellationToken.None,
            webhookUrl
        );
    }

    internal static VideoModelCall Status(
        Dictionary<string, string>? headers = null,
        string operation = "{\"taskId\":\"test-task-id-123\"}"
    )
    {
        return new VideoModelCall(
            null,
            0,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            OperationJson.ToDictionary(OperationJson.Parse("{}")),
            headers ?? new Dictionary<string, string>(),
            CancellationToken.None,
            operation: OperationJson.Parse(operation)
        );
    }

    internal static IReadOnlyList<VideoFrameFile> Frames(
        params (string Url, string FrameType)[] frames
    )
    {
        return frames
            .Select(frame => new VideoFrameFile(VideoModelFile.FromUrl(frame.Url), frame.FrameType))
            .ToList();
    }

    internal static async Task<JsonNode> StartContent(
        VideoModelCall call,
        string modelId = "seedance-1-5-pro-251215"
    )
    {
        var handler = VideoHandler();
        await VideoModel(handler, modelId)
            .DoStartAsync(call, CancellationToken.None)
            .ConfigureAwait(false);
        return Body(handler)["content"]!;
    }

    internal static string StartBody(string fields, string modelId = VideoModelId)
    {
        return "{\"model\":\"" + modelId + "\",\"content\":[" + TextPart + "]" + fields + "}";
    }

    internal static string Part(string type, string url, string? role)
    {
        return "{\"type\":\""
            + type
            + "\",\""
            + type
            + "\":{\"url\":\""
            + url
            + "\"}"
            + (role == null ? string.Empty : ",\"role\":\"" + role + "\"")
            + "}";
    }

    internal static void AssertResponse(ProviderResponse response)
    {
        Assert.Equal(TestDate.UtcDateTime, response.Timestamp);
        Assert.Equal(VideoModelId, response.ModelId);
        Assert.NotNull(response.Headers);
    }

    internal static void AssertDeprecated(OperationWarning warning, string setting)
    {
        Assert.Equal("deprecated", warning.Type);
        Assert.Equal(setting, warning.Setting);
        Assert.Contains(DeprecatedPollMessage, warning.Message, StringComparison.Ordinal);
    }
}
