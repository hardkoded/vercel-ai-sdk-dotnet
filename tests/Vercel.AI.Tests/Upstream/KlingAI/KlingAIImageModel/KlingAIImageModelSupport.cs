// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.KlingAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;

namespace Vercel.AI.Tests.Upstream.KlingAI.KlingAIImageModel;

/// <summary>Fixtures and helpers shared by the <c>klingai-image-model.test.ts</c> port.</summary>
internal static class KlingAIImageModelSupport
{
    internal const string TestBaseUrl = "https://api-singapore.klingai.com";
    internal const string TestImageUrl1 = "https://cdn.klingai.example/output/image-1.png";
    internal const string TestImageUrl2 = "https://cdn.klingai.example/output/image-2.png";

    internal static readonly byte[] TestImageBytes1 = [137, 80, 78, 71, 1, 2, 3];
    internal static readonly byte[] TestImageBytes2 = [137, 80, 78, 71, 4, 5, 6];

    /// <summary>The upstream <c>createTaskResponse</c>.</summary>
    internal const string CreateTaskResponse =
        "{\"code\":0,\"message\":\"SUCCEED\",\"request_id\":\"req-img-001\",\"data\":{\"id\":\"img-task-123\",\"status\":\"submitted\",\"create_time\":1790000000000,\"update_time\":1790000000000}}";

    /// <summary>The upstream <c>succeededTaskResponse</c>.</summary>
    internal const string SucceededTaskResponse =
        "{\"code\":0,\"message\":\"SUCCEED\",\"request_id\":\"req-img-002\",\"data\":[{\"id\":\"img-task-123\",\"status\":\"succeeded\",\"message\":\"\",\"create_time\":1790000000000,\"update_time\":1790000005000,\"outputs\":[{\"type\":\"image\",\"url\":\"https://cdn.klingai.example/output/image-1.png\",\"watermark_url\":\"https://cdn.klingai.example/output/image-1-wm.png\"}],\"billing\":[{\"charge_type\":\"unit\",\"amount\":\"16\",\"package_type\":\"image\"}]}]}";

    internal static string TasksResponse(string status, string? message = null) =>
        "{\"code\":0,\"message\":\"SUCCEED\",\"data\":[{\"id\":\"img-task-123\",\"status\":\""
        + status
        + "\""
        + (message == null ? string.Empty : ",\"message\":\"" + message + "\"")
        + "}]}";

    internal const string EmptyTasksResponse = "{\"code\":0,\"message\":\"SUCCEED\",\"data\":[]}";

    private static readonly DateTimeOffset s_testDate = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>The upstream <c>createTestServer</c> routes for the Kling Image tests.</summary>
    internal sealed class Server
    {
        internal Server()
        {
            Handler = new ParityHandler(call =>
            {
                var url = call.Uri.ToString();
                if (url == TestBaseUrl + "/image-generation/kling-4.0")
                {
                    return ParityHandler.Json(CreateTaskResponse);
                }

                if (call.Uri.AbsolutePath == "/tasks")
                {
                    return ParityHandler.Json(Tasks());
                }

                return url switch
                {
                    TestImageUrl1 => ParityHandler.TestServerBinary(
                        TestImageBytes1,
                        ("content-type", "image/png")
                    ),
                    TestImageUrl2 => ParityHandler.TestServerBinary(
                        TestImageBytes2,
                        ("content-type", "image/png")
                    ),
                    _ => throw new InvalidOperationException("Unexpected request " + url),
                };
            });
        }

        internal ParityHandler Handler { get; }

        internal List<ParityCall> Calls => Handler.Calls;

        /// <summary>The response of <c>GET /tasks</c>. Maps to <c>server.urls[`${TEST_BASE_URL}/tasks`].response</c>.</summary>
        internal Func<string> Tasks { get; set; } = () => SucceededTaskResponse;

        internal JsonNode RequestBody(int index = 0) => JsonNode.Parse(Calls[index].Text)!;
    }

    /// <summary>The upstream <c>createModel</c>.</summary>
    internal static Vercel.AI.KlingAI.KlingAIImageModel CreateModel(
        HttpMessageHandler handler,
        string modelId = "kling-image-4.0"
    )
    {
        var options = new KlingAIOptions { ApiKey = "test-api-key", BaseUrl = TestBaseUrl };
        var provider = Vercel.AI.KlingAI.KlingAIProvider.Create(options, handler);
        return new Vercel.AI.KlingAI.KlingAIImageModel(provider, modelId, () => s_testDate);
    }

    /// <summary>The upstream call options with overrides. Provider options are the <c>klingai</c> object.</summary>
    internal static ImageCallOptions Options(
        string prompt,
        int n = 1,
        string? size = null,
        string? aspectRatio = null,
        int? seed = null,
        IReadOnlyList<ImageModelFile>? files = null,
        ImageModelFile? mask = null,
        string? klingai = null
    )
    {
        return new ImageCallOptions(prompt)
        {
            Count = n,
            Size = size,
            AspectRatio = aspectRatio,
            Seed = seed,
            Files = files,
            Mask = mask,
            ProviderOptions =
                klingai == null
                    ? new Dictionary<string, JsonElement>()
                    : new Dictionary<string, JsonElement>
                    {
                        ["klingai"] = OperationJson.Parse(klingai),
                    },
        };
    }

    /// <summary>The upstream <c>toStrictEqual</c> on a JSON value: same shape and values.</summary>
    internal static void StrictEqual(JsonNode? actual, string expected)
    {
        Assert.True(
            JsonNode.DeepEquals(actual, JsonNode.Parse(expected)),
            "Expected " + expected + " but was " + (actual?.ToJsonString() ?? "null")
        );
    }

    internal static JsonNode Metadata(ImageGenerationResult result) =>
        JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())!["klingai"]!;

    internal static bool HasWarning(ImageGenerationResult result, string type, string feature) =>
        result.CallWarnings.Any(warning => warning.Type == type && warning.Feature == feature);

    internal static void SequenceEqual(byte[] expected, byte[] actual) =>
        Assert.True(expected.SequenceEqual(actual));
}
