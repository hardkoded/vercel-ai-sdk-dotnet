// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;

namespace Vercel.AI.Tests.Upstream.Google.GoogleFiles;

/// <summary>One request seen by the mock, standing in for a <c>fetchFn</c> call of upstream's <c>createMockFiles</c>.</summary>
internal sealed record GoogleFilesCall(
    string Method,
    string Url,
    Dictionary<string, string> Headers,
    byte[] Body
);

/// <summary>Stand-in for upstream's <c>createMockFiles</c>: a mock <c>fetch</c> for the resumable upload and the polling.</summary>
internal sealed class GoogleFilesMock : HttpMessageHandler
{
    internal const string DefaultUploadUrl = "https://upload.example.com/resume";
    internal const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta";

    internal static readonly JsonObject DefaultFileResource = new()
    {
        ["name"] = "files/abc123",
        ["displayName"] = "test-file",
        ["mimeType"] = "application/pdf",
        ["sizeBytes"] = "1024",
        ["createTime"] = "2025-01-01T00:00:00Z",
        ["updateTime"] = "2025-01-01T00:00:00Z",
        ["expirationTime"] = "2025-01-02T00:00:00Z",
        ["sha256Hash"] = "abc123hash",
        ["uri"] = "https://generativelanguage.googleapis.com/v1beta/files/abc123",
        ["state"] = "ACTIVE",
    };

    private readonly JsonObject _fileResource;
    private readonly string _uploadUrl;
    private readonly int _initStatus;
    private readonly int _uploadStatus;
    private readonly string[] _pollResponses;
    private int _pollIndex;

    private GoogleFilesMock(
        JsonObject? fileResource,
        string uploadUrl,
        int initStatus,
        int uploadStatus,
        string[] pollResponses
    )
    {
        _fileResource = fileResource ?? (JsonObject)DefaultFileResource.DeepClone();
        _uploadUrl = uploadUrl;
        _initStatus = initStatus;
        _uploadStatus = uploadStatus;
        _pollResponses = pollResponses;
    }

    internal List<GoogleFilesCall> Calls { get; } = [];

    internal static (GoogleFilesMock Mock, GoogleProvider Provider) Create(
        JsonObject? fileResource = null,
        string uploadUrl = DefaultUploadUrl,
        int initStatus = 200,
        int uploadStatus = 200,
        string[]? pollResponses = null
    )
    {
        var mock = new GoogleFilesMock(
            fileResource,
            uploadUrl,
            initStatus,
            uploadStatus,
            pollResponses ?? []
        );
        return (mock, ProviderFor(mock));
    }

    internal static GoogleProvider ProviderFor(HttpMessageHandler handler) =>
        GoogleProvider.Create(new GoogleOptions { ApiKey = "test-api-key" }, handler);

    internal static UploadFileCall Call(
        object data,
        string mediaType,
        string? filename = null,
        string? providerOptions = null,
        CancellationToken cancellationToken = default,
        Dictionary<string, string>? headers = null,
        string dataType = "data"
    ) =>
        new(
            new UploadData(dataType, data),
            mediaType,
            filename,
            cancellationToken,
            headers,
            OperationJson.ToDictionary(
                providerOptions == null
                    ? null
                    : JsonDocument.Parse(providerOptions).RootElement.Clone()
            )
        );

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        var url = request.RequestUri!.AbsoluteUri;
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in request.Headers)
        {
            headers[header.Key] = string.Join(",", header.Value);
        }

        if (request.Content != null)
        {
            foreach (var header in request.Content.Headers)
            {
                headers[header.Key] = string.Join(",", header.Value);
            }
        }

        var body =
            request.Content == null
                ? []
                : await request.Content.ReadAsByteArrayAsync(cancellationToken);
        Calls.Add(new GoogleFilesCall(request.Method.Method, url, headers, body));

        if (
            url.Contains("/upload/v1beta/files", StringComparison.Ordinal)
            && request.Method == HttpMethod.Post
            && headers.TryGetValue("X-Goog-Upload-Command", out var command)
            && command == "start"
        )
        {
            if (_initStatus != 200)
            {
                return Text("Init error", _initStatus);
            }

            var started = new HttpResponseMessage(HttpStatusCode.OK);
            started.Headers.TryAddWithoutValidation("x-goog-upload-url", _uploadUrl);
            return started;
        }

        if (url == _uploadUrl)
        {
            if (_uploadStatus != 200)
            {
                return Text("Upload error", _uploadStatus);
            }

            var state = _pollResponses.Length > 0 ? _pollResponses[0] : State(_fileResource);
            var resource = (JsonObject)_fileResource.DeepClone();
            resource["state"] = state;
            return Json(new JsonObject { ["file"] = resource });
        }

        if (url.StartsWith(BaseUrl + "/", StringComparison.Ordinal))
        {
            _pollIndex++;
            var pollState =
                _pollIndex < _pollResponses.Length
                    ? _pollResponses[_pollIndex]
                    : State(_fileResource);
            var resource = (JsonObject)_fileResource.DeepClone();
            resource["state"] = pollState;
            return Json(resource);
        }

        return Text("Not found", 404);
    }

    internal static HttpResponseMessage Json(JsonNode body) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json"),
        };

    internal static HttpResponseMessage Text(string body, int status) =>
        new((HttpStatusCode)status) { Content = new StringContent(body) };

    private static string State(JsonObject resource) => resource["state"]!.GetValue<string>();
}
