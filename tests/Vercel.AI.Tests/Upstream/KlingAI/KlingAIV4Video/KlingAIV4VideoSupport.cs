// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.KlingAI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;
using KlingAIVideoModelType = Vercel.AI.KlingAI.KlingAIVideoModel;

namespace Vercel.AI.Tests.Upstream.KlingAI.KlingAIV4Video;

/// <summary>Fixtures and helpers shared by the <c>klingai-v4-video.test.ts</c> port.</summary>
internal static class KlingAIV4VideoSupport
{
    internal const string TestBaseUrl = "https://api-singapore.klingai.com";
    internal const string TestPrompt = "A golden retriever running through sunlit tall grass";

    /// <summary>The upstream <c>createV4TaskResponse</c>.</summary>
    internal const string CreateV4TaskResponse =
        "{\"code\":0,\"message\":\"SUCCEED\",\"request_id\":\"req-v4-001\",\"data\":{\"id\":\"v4-task-987\",\"status\":\"submitted\",\"create_time\":1790000000000,\"update_time\":1790000000000}}";

    /// <summary>The upstream <c>succeededV4TaskResponse</c>.</summary>
    internal const string SucceededV4TaskResponse =
        "{\"code\":0,\"message\":\"SUCCEED\",\"request_id\":\"req-v4-002\",\"data\":[{\"id\":\"v4-task-987\",\"status\":\"succeeded\",\"message\":\"\",\"create_time\":1790000000000,\"update_time\":1790000015000,\"outputs\":[{\"type\":\"video\",\"id\":\"vid-001\",\"url\":\"https://cdn.klingai.example/output/video-4.0.mp4\",\"watermark_url\":\"https://cdn.klingai.example/output/video-4.0-wm.mp4\",\"duration\":\"5.04\"}],\"usage\":{\"input_duration\":\"6.25\",\"output_duration\":\"5\"},\"billing\":[{\"charge_type\":\"unit\",\"amount\":\"10.125\",\"package_type\":\"video\"}]}]}";

    internal static string TasksResponse(
        string status,
        string? message = null,
        string id = "v4-task-987"
    ) =>
        "{\"code\":0,\"message\":\"SUCCEED\",\"data\":[{\"id\":\""
        + id
        + "\",\"status\":\""
        + status
        + "\""
        + (message == null ? string.Empty : ",\"message\":\"" + message + "\"")
        + "}]}";

    internal const string EmptyTasksResponse = "{\"code\":0,\"message\":\"SUCCEED\",\"data\":[]}";

    private static readonly DateTimeOffset s_testDate = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>The upstream <c>createTestServer</c> routes for the Kling 4.0+ video tests. POST creates a task and GET <c>/tasks</c> reads it.</summary>
    internal sealed class Server
    {
        private readonly Dictionary<string, string> _post = new(StringComparer.Ordinal);

        internal Server()
        {
            foreach (
                var path in new[]
                {
                    "/text-to-video/kling-4.0",
                    "/image-to-video/kling-4.0",
                    "/omni-video/kling-4.0",
                    "/text-to-video/kling-4.0-flash",
                    "/image-to-video/kling-4.0-flash",
                    "/omni-video/kling-4.0-flash",
                    "/text-to-video/kling-4.5",
                    "/text-to-video/kling-4.5-preview",
                    "/image-to-video/kling-4.5-preview",
                    "/draft-to-video/kling-4.5-preview",
                }
            )
            {
                _post[path] = CreateV4TaskResponse;
            }

            _post["/v1/videos/text2video"] =
                "{\"code\":0,\"message\":\"SUCCEED\",\"data\":{\"task_id\":\"legacy-123\"}}";
            Handler = new ParityHandler(call =>
                call.Method == HttpMethod.Post
                    ? ParityHandler.Json(_post[call.Uri.AbsolutePath])
                    : ParityHandler.Json(Tasks)
            );
        }

        internal ParityHandler Handler { get; }

        internal void AddPost(string path) => _post[path] = CreateV4TaskResponse;

        internal List<ParityCall> Calls => Handler.Calls;

        /// <summary>The response of <c>GET /tasks</c>. Maps to <c>server.urls[`${TEST_BASE_URL}/tasks`].response</c>.</summary>
        internal string Tasks { get; set; } = SucceededV4TaskResponse;

        internal JsonNode RequestBody(int index = 0) => JsonNode.Parse(Calls[index].Text)!;
    }

    /// <summary>The upstream <c>createModel</c>.</summary>
    internal static KlingAIVideoModelType CreateModel(
        HttpMessageHandler handler,
        string modelId = "kling-4.0",
        string baseUrl = TestBaseUrl
    )
    {
        var options = new KlingAIOptions { ApiKey = "test-api-key", BaseUrl = baseUrl };
        var provider = Vercel.AI.KlingAI.KlingAIProvider.Create(options, handler);
        return new KlingAIVideoModelType(provider, modelId, () => s_testDate);
    }

    /// <summary>The upstream <c>baseOptions</c> with overrides.</summary>
    internal static VideoModelCall Start(
        string? prompt = TestPrompt,
        string? aspectRatio = null,
        string? resolution = null,
        double? duration = null,
        VideoModelFile? image = null,
        IReadOnlyList<VideoFrameFile>? frameImages = null,
        IReadOnlyList<VideoModelFile>? inputReferences = null,
        bool? generateAudio = null,
        string providerOptions = "{}",
        string? webhookUrl = null
    )
    {
        return new VideoModelCall(
            prompt,
            1,
            aspectRatio,
            resolution,
            duration,
            null,
            null,
            image,
            frameImages,
            inputReferences,
            generateAudio,
            OperationJson.ToDictionary(OperationJson.Parse(providerOptions)),
            new Dictionary<string, string>(),
            CancellationToken.None,
            webhookUrl
        );
    }

    /// <summary>A status call for a Kling 4.0+ operation.</summary>
    internal static VideoModelCall Status(string endpointPath = "/text-to-video/kling-4.0")
    {
        var operation =
            "{\"taskId\":\"v4-task-987\",\"endpointPath\":\""
            + endpointPath
            + "\",\"apiVersion\":\"v4\"}";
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
            new Dictionary<string, string>(),
            CancellationToken.None,
            operation: OperationJson.Parse(operation)
        );
    }

    /// <summary>The upstream <c>toStrictEqual</c> on a JSON value: same shape and values.</summary>
    internal static void StrictEqual(JsonNode? actual, string expected)
    {
        Assert.True(
            JsonNode.DeepEquals(actual, JsonNode.Parse(expected)),
            "Expected " + expected + " but was " + (actual?.ToJsonString() ?? "null")
        );
    }

    internal static JsonNode Node(JsonElement? element) =>
        JsonNode.Parse(element!.Value.GetRawText())!;

    internal static bool HasWarning(
        IReadOnlyList<OperationWarning> warnings,
        string type,
        string feature
    ) => warnings.Any(warning => warning.Type == type && warning.Feature == feature);
}
