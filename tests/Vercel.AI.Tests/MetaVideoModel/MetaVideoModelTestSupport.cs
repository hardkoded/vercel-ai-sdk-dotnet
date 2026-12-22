// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Meta;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;
using MetaProviderType = Vercel.AI.Meta.MetaProvider;
using MetaVideoModelType = Vercel.AI.Meta.MetaVideoModel;

namespace Vercel.AI.Tests.MetaVideoModel;

/// <summary>Maps to the module-level fixtures and helpers of <c>meta-video-model.test.ts</c>.</summary>
internal static class MetaVideoModelTestSupport
{
    internal const string Commit = "78da9a2fb30eea0e4d3c01e783bc3500c6faca54";
    internal const string Prefix = "packages/meta/src/meta-video-model.test.ts::MetaVideoModel";
    internal const string VideosUrl = "https://api.meta.ai/v1/videos";
    internal const string StatusUrl = "https://api.meta.ai/v1/videos/video_abc123";
    internal const string ContentUrl = "https://api.meta.ai/v1/videos/video_abc123/content";
    internal const string CdnUrl = "https://cdn.example.com/videos/video_abc123.mp4";
    internal const string StorageUrl = "https://storage.example.net/blobs/video_abc123.mp4";
    internal const string PromptText = "A lighthouse keeper climbs the spiral stairs at dawn.";

    internal static readonly byte[] Mp4Bytes = [0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70];

    internal const string BaseOperation =
        "{\"videoId\":\"video_abc123\",\"referenceVideoCount\":0,\"hasPreviousVideo\":false}";

    internal static readonly JsonObject QueuedJob = (JsonObject)
        JsonNode.Parse(
            "{\"type\":\"video\",\"id\":\"video_abc123\",\"object\":\"video\",\"model\":\"muse-video-2.0\",\"status\":\"queued\",\"progress\":0,\"created_at\":1797465600,\"size\":\"1280x720\",\"seconds\":\"10\"}"
        )!;

    // Matches Meta's published docs example (no `usage` field).
    internal static JsonObject CompletedJobWithoutUsage() =>
        Merge(
            QueuedJob,
            "{\"status\":\"completed\",\"progress\":100,\"completed_at\":1797465655,\"prompt\":\""
                + PromptText
                + "\",\"seconds\":\"4\"}"
        );

    internal static JsonObject CompletedTextOnlyJob() =>
        Merge(
            CompletedJobWithoutUsage(),
            "{\"usage\":{\"output_video_seconds\":4,\"input_video_seconds\":0,\"input_images\":0}}"
        );

    internal static JsonObject CompletedMultiVideoInputJob() =>
        Merge(
            CompletedJobWithoutUsage(),
            "{\"usage\":{\"output_video_seconds\":4,\"input_video_seconds\":12,\"input_images\":1}}"
        );

    /// <summary>A copy of <paramref name="job"/> with the members of <paramref name="overrides"/> set, like an object spread.</summary>
    internal static JsonObject Merge(JsonObject job, string overrides)
    {
        var result = (JsonObject)job.DeepClone();
        foreach (var pair in (JsonObject)JsonNode.Parse(overrides)!)
        {
            result[pair.Key] = pair.Value?.DeepClone();
        }

        return result;
    }

    internal static JsonElement Json(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    internal static void AssertJson(string expected, JsonElement actual) =>
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual.GetRawText())),
            "Expected " + expected + " but was " + actual.GetRawText()
        );

    internal static void AssertJson(string expected, string actual) =>
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual)),
            "Expected " + expected + " but was " + actual
        );

    /// <summary>Maps to <c>createTestServer</c>: answers by URL, records every request.</summary>
    internal sealed class Server
    {
        internal Server()
        {
            Handler = new ParityHandler(call =>
                Urls.TryGetValue(call.Uri.AbsoluteUri, out var respond)
                    ? respond()
                    : new HttpResponseMessage(HttpStatusCode.NotFound)
            );
        }

        internal ParityHandler Handler { get; }

        internal Dictionary<string, Func<HttpResponseMessage>> Urls { get; } =
            new(StringComparer.Ordinal);

        internal List<ParityCall> Calls => Handler.Calls;

        internal void Json(
            string url,
            JsonObject body,
            params (string Name, string Value)[] headers
        ) => Json(url, body.ToJsonString(), headers);

        internal void Json(string url, string body, params (string Name, string Value)[] headers) =>
            Urls[url] = () => ParityHandler.Json(body, headers);

        internal void Error(
            string url,
            int status,
            string body,
            params (string Name, string Value)[] headers
        ) =>
            Urls[url] = () =>
            {
                var response = new HttpResponseMessage((HttpStatusCode)status)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json"),
                };
                foreach (var header in headers)
                {
                    response.Headers.TryAddWithoutValidation(header.Name, header.Value);
                }

                return response;
            };

        internal void Binary(string url, byte[] body, string contentType) =>
            Urls[url] = () => ParityHandler.Bytes(body, contentType);

        internal void RespondWithQueuedJob() => Json(VideosUrl, QueuedJob);

        internal void RespondWithCompletedJob(JsonObject job)
        {
            Json(StatusUrl, job);
            Binary(ContentUrl, Mp4Bytes, "video/mp4");
        }
    }

    /// <summary>Maps to the shared <c>model</c>: a model made by <c>createMeta({ apiKey })</c>.</summary>
    internal static MetaVideoModelType CreateModel(ParityHandler handler)
    {
        var provider = MetaProviderType.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "test-api-key",
                // Hops off the API origin go through the same scripted handler and never follow a redirect.
                DownloadHttpClient = new HttpClient(handler, disposeHandler: false),
            },
            handler
        );
        return provider.Video("muse-video-2.0");
    }

    /// <summary>Maps to <c>createTimedModel</c>.</summary>
    internal static MetaVideoModelType CreateTimedModel(ParityHandler handler, DateTime testDate) =>
        new(
            "muse-video-2.0",
            new MetaVideoModelConfig(
                "meta.video",
                "https://api.meta.ai/v1",
                _ =>
                    Task.FromResult<IReadOnlyDictionary<string, string?>>(
                        new Dictionary<string, string?>
                        {
                            ["Authorization"] = "Bearer test-api-key",
                            ["user-agent"] = "ai-sdk-meta/0.0.0-test",
                        }
                    ),
                new HttpClient(handler, disposeHandler: false)
            )
            {
                CurrentDate = () => testDate,
            }
        );

    /// <summary>Maps to <c>defaultOptions</c> with overrides. <paramref name="meta"/> is the JSON of <c>providerOptions.meta</c>.</summary>
    internal static VideoModelCall Call(
        int n = 1,
        string? aspectRatio = null,
        string? resolution = null,
        double? duration = null,
        int? fps = null,
        double? seed = null,
        VideoModelFile? image = null,
        IReadOnlyList<VideoFrameFile>? frameImages = null,
        IReadOnlyList<VideoModelFile>? inputReferences = null,
        bool? generateAudio = null,
        string? meta = null,
        IReadOnlyDictionary<string, string>? headers = null,
        string? operation = null,
        CancellationToken cancellationToken = default
    ) =>
        new(
            PromptText,
            n,
            aspectRatio,
            resolution,
            duration,
            fps,
            seed,
            image,
            frameImages,
            inputReferences,
            generateAudio,
            OperationJson.ToDictionary(Json(meta == null ? "{}" : "{\"meta\":" + meta + "}")),
            headers ?? new Dictionary<string, string>(),
            cancellationToken,
            operation: operation == null ? null : Json(operation)
        );

    /// <summary>A <c>doStatus</c> call for <paramref name="operation"/>, the JSON of the operation.</summary>
    internal static VideoModelCall StatusCall(
        string? operation,
        IReadOnlyDictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    ) =>
        new(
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
            OperationJson.ToDictionary(Json("{}")),
            headers ?? new Dictionary<string, string>(),
            cancellationToken,
            operation: operation == null ? null : Json(operation)
        );

    internal static IReadOnlyDictionary<string, string> Headers(string name, string value) =>
        new Dictionary<string, string> { [name] = value };

    internal static string Features(IEnumerable<OperationWarning> warnings, string type) =>
        string.Join(
            ",",
            warnings.Where(warning => warning.Type == type).Select(warning => warning.Feature)
        );
}
