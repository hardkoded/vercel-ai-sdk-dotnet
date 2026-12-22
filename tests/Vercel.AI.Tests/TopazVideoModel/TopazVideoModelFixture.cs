// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Model = Vercel.AI.Topaz.TopazVideoModel;

namespace Vercel.AI.Tests.TopazVideoModel;

/// <summary>One request seen by <see cref="TopazServer"/>.</summary>
internal sealed class TopazCall
{
    public TopazCall(
        HttpMethod method,
        string url,
        string body,
        byte[] bytes,
        IReadOnlyDictionary<string, string> headers
    )
    {
        Method = method;
        Url = url;
        Body = body;
        Bytes = bytes;
        Headers = headers;
    }

    public HttpMethod Method { get; }

    public string Url { get; }

    public string Body { get; }

    /// <summary>Raw request bytes. The test server does not expose raw upload bodies upstream, so the port captures them here.</summary>
    public byte[] Bytes { get; }

    /// <summary>Request and content headers with lower-case names.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    public JsonNode? BodyJson => JsonNode.Parse(Body);
}

/// <summary>Test server that answers by URL, like <c>createTestServer</c>.</summary>
internal sealed class TopazServer : HttpMessageHandler
{
    public List<TopazCall> Calls { get; } = new List<TopazCall>();

    public Dictionary<string, Func<CancellationToken, Task<HttpResponseMessage>>> Urls { get; } =
        new Dictionary<string, Func<CancellationToken, Task<HttpResponseMessage>>>();

    public void Json(string url, string body)
    {
        Respond(url, HttpStatusCode.OK, body);
    }

    public void Respond(string url, int status, string body)
    {
        Respond(url, (HttpStatusCode)status, body);
    }

    public void Respond(string url, HttpStatusCode status, string body, string? location = null)
    {
        Urls[url] = _ =>
        {
            var response = new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json"),
            };
            if (location != null)
            {
                response.Headers.Location = new Uri(location);
            }

            return Task.FromResult(response);
        };
    }

    public void Empty(string url, HttpStatusCode status)
    {
        Respond(url, status, string.Empty);
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        var bytes =
            request.Content == null
                ? Array.Empty<byte>()
                : await request.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
        var body = Encoding.UTF8.GetString(bytes);
        var headers = new Dictionary<string, string>();
        foreach (var header in request.Headers)
        {
            headers[header.Key.ToLowerInvariant()] = string.Join(",", header.Value);
        }

        if (request.Content != null)
        {
            foreach (var header in request.Content.Headers)
            {
                headers[header.Key.ToLowerInvariant()] = string.Join(",", header.Value);
            }
        }

        var url = request.RequestUri!.AbsoluteUri;
        lock (Calls)
        {
            Calls.Add(new TopazCall(request.Method, url, body, bytes, headers));
        }

        var key = request.RequestUri.GetLeftPart(UriPartial.Path);
        if (!Urls.TryGetValue(key, out var respond))
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }

        return await respond(cancellationToken).ConfigureAwait(false);
    }
}

internal static class TopazVideoModelFixture
{
    public const string TestBaseUrl = "https://api.topazlabs.com";
    public const string RequestId = "req-abc-123";
    public const string UploadUrl = "https://uploads.topazlabs.example.com/part-1";
    public const string RedirectedUploadUrl = "https://uploads.topazlabs.example.com/redirected";
    public const string DownloadUrl = "https://cdn.topazlabs.example.com/out.mp4";
    public const string SourceUrl = "https://media.example.com/clips/input.mov";
    public const string DefaultModelId = "starlight-precise-2.6";

    public const string ExpressUrl = TestBaseUrl + "/video/express";
    public const string CancelUrl = TestBaseUrl + "/video/" + RequestId;
    public const string StatusUrl = CancelUrl + "/status";

    public const string ExpressResponse =
        "{\"requestId\":\""
        + RequestId
        + "\",\"uploadId\":\"upload-express\",\"uploadUrls\":[\""
        + UploadUrl
        + "\"]}";

    public const string CompleteStatusResponse =
        "{\"status\":\"complete\",\"progress\":100,\"outputSize\":\"12345\",\"estimates\":{\"cost\":[14,18],\"time\":[60,90]},\"download\":{\"url\":\""
        + DownloadUrl
        + "\",\"expiresIn\":3600,\"expiresAt\":1767229200000}}";

    /// <summary>
    /// The pieces of <c>sourceOptions</c> that cannot be derived from the request: Topaz needs source metadata up
    /// front.
    /// </summary>
    public const string SourceOptions =
        "{\"source\":{\"width\":1920,\"height\":1080,\"duration\":10,\"frameRate\":30,\"frameCount\":300}}";

    public static readonly DateTimeOffset FixedNow = new DateTimeOffset(
        2026,
        1,
        1,
        0,
        0,
        0,
        TimeSpan.Zero
    );

    public static readonly byte[] InputVideoBytes = { 1, 2, 3, 4, 5, 6, 7, 8 };

    public static readonly VideoModelFile InputVideo = VideoModelFile.FromFile(
        InputVideoBytes,
        "video/mp4"
    );

    /// <summary>The server of the upstream <c>createTestServer</c> call.</summary>
    public static TopazServer CreateServer()
    {
        var server = new TopazServer();
        server.Json(ExpressUrl, ExpressResponse);
        server.Empty(CancelUrl, HttpStatusCode.NoContent);
        server.Json(UploadUrl, "{}");
        server.Empty(RedirectedUploadUrl, HttpStatusCode.NoContent);
        server.Json(StatusUrl, CompleteStatusResponse);
        return server;
    }

    /// <summary>Port of <c>createModel</c>.</summary>
    public static Model CreateModel(
        TopazServer server,
        string modelId = DefaultModelId,
        Func<DateTimeOffset>? currentDate = null,
        string baseUrl = TestBaseUrl
    )
    {
        var options = new OpenAICompatibleOptions { BaseUrl = baseUrl, ApiKey = "test-key" };
        var provider = Vercel.AI.Topaz.TopazProvider.Create(options, server);
        return new Model(provider, modelId, currentDate ?? (() => FixedNow));
    }

    /// <summary>
    /// The <c>defaultOptions</c> with overrides. <paramref name="topaz"/> is the JSON of
    /// <c>providerOptions.topaz</c>; <paramref name="inputReferences"/> defaults to the input video, so pass an
    /// empty list for no references.
    /// </summary>
    public static VideoModelCall Call(
        string? prompt = null,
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
        string? topaz = SourceOptions
    )
    {
        var providerOptions =
            topaz == null
                ? JsonDocument.Parse("{}").RootElement.Clone()
                : JsonDocument.Parse("{\"topaz\":" + topaz + "}").RootElement.Clone();
        return new VideoModelCall(
            prompt,
            n,
            aspectRatio,
            resolution,
            duration,
            fps,
            seed,
            image,
            frameImages,
            inputReferences ?? new[] { InputVideo },
            generateAudio,
            OperationJson.ToDictionary(providerOptions),
            new Dictionary<string, string>(),
            CancellationToken.None
        );
    }

    /// <summary>The options of a <c>doStatus</c> call. <paramref name="operationJson"/> is the operation.</summary>
    public static VideoModelCall StatusCall(string operationJson)
    {
        return new VideoModelCall(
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
            OperationJson.ToDictionary(JsonDocument.Parse("{}").RootElement.Clone()),
            new Dictionary<string, string>(),
            CancellationToken.None,
            operation: JsonDocument.Parse(operationJson).RootElement.Clone()
        );
    }

    public const string DefaultOperation =
        "{\"requestId\":\"" + RequestId + "\",\"outputContainer\":\"mp4\"}";

    /// <summary>The JSON body of the first request, like <c>server.calls[0].requestBodyJson</c>.</summary>
    public static JsonNode RequestBody(TopazServer server)
    {
        return JsonNode.Parse(server.Calls[0].Body)!;
    }

    /// <summary><c>[method, url]</c> pairs, like <c>server.calls.map(...)</c> upstream.</summary>
    public static string[] CallPairs(TopazServer server)
    {
        return server.Calls.Select(call => call.Method.Method + " " + call.Url).ToArray();
    }

    /// <summary><c>toStrictEqual</c> for JSON.</summary>
    public static void AssertJson(string expected, JsonNode? actual)
    {
        var expectedNode = JsonNode.Parse(expected);
        Assert.True(
            JsonNode.DeepEquals(expectedNode, actual),
            "Expected " + expectedNode?.ToJsonString() + " but was " + actual?.ToJsonString()
        );
    }

    /// <summary><c>toMatchObject</c> for JSON: objects match by subset, other values must be equal.</summary>
    public static void AssertMatches(string expected, JsonNode? actual)
    {
        Assert.True(
            Matches(JsonNode.Parse(expected), actual),
            "Expected a match of " + expected + " but was " + actual?.ToJsonString()
        );
    }

    public static void AssertNoProperty(string name, JsonNode? actual)
    {
        Assert.False(
            actual!.AsObject().ContainsKey(name),
            "Unexpected property " + name + " in " + actual.ToJsonString()
        );
    }

    public static JsonNode? Operation(VideoStartResult result)
    {
        return JsonNode.Parse(((JsonElement)result.Operation!).GetRawText());
    }

    public static JsonNode? TopazMetadata(VideoStartResult result)
    {
        return JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())!["topaz"];
    }

    public static JsonNode? TopazMetadata(VideoStatusResult result)
    {
        return JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())!["topaz"];
    }

    public static (string Type, string? Feature, string? Details) Warning(OperationWarning warning)
    {
        return (warning.Type, warning.Feature, warning.Details);
    }

    private static bool Matches(JsonNode? expected, JsonNode? actual)
    {
        if (expected is JsonObject expectedObject)
        {
            return actual is JsonObject actualObject
                && expectedObject.All(pair =>
                    actualObject.TryGetPropertyValue(pair.Key, out var value)
                    && Matches(pair.Value, value)
                );
        }

        return JsonNode.DeepEquals(expected, actual);
    }
}
