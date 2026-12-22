// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Model = Vercel.AI.Topaz.TopazImageModel;

namespace Vercel.AI.Tests.TopazImageModel;

/// <summary>One multipart form field sent to <see cref="TopazServer"/>.</summary>
internal sealed class TopazFormField
{
    public TopazFormField(string value, string? fileName)
    {
        Value = value;
        FileName = fileName;
    }

    /// <summary>Field text. A file part keeps its bytes decoded as text.</summary>
    public string Value { get; }

    /// <summary>File name when the part is a file upload, else null.</summary>
    public string? FileName { get; }
}

/// <summary>One request seen by <see cref="TopazServer"/>.</summary>
internal sealed class TopazCall
{
    public TopazCall(
        HttpMethod method,
        string url,
        string body,
        IReadOnlyDictionary<string, string> headers
    )
    {
        Method = method;
        Url = url;
        Body = body;
        Headers = headers;
    }

    public HttpMethod Method { get; }

    public string Url { get; }

    public string Body { get; }

    /// <summary>Request and content headers with lower-case names.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>The multipart fields of the request body, keyed by field name.</summary>
    public Dictionary<string, TopazFormField> FormFields()
    {
        var fields = new Dictionary<string, TopazFormField>();
        var lines = Body.Split(new[] { "\r\n" }, StringSplitOptions.None);
        if (lines.Length == 0 || !lines[0].StartsWith("--", StringComparison.Ordinal))
        {
            return fields;
        }

        var boundary = lines[0].Trim().TrimStart('-');
        if (boundary.EndsWith("--", StringComparison.Ordinal))
        {
            boundary = boundary.Substring(0, boundary.Length - 2);
        }

        foreach (var segment in Body.Split(new[] { "--" + boundary }, StringSplitOptions.None))
        {
            var part = segment.TrimStart('\r', '\n');
            if (part.Length == 0 || part.StartsWith("--", StringComparison.Ordinal))
            {
                continue;
            }

            var split = part.IndexOf("\r\n\r\n", StringComparison.Ordinal);
            if (split < 0)
            {
                continue;
            }

            var headers = part.Substring(0, split);
            var value = part.Substring(split + 4);
            if (value.EndsWith("\r\n", StringComparison.Ordinal))
            {
                value = value.Substring(0, value.Length - 2);
            }

            var name = DispositionValue(headers, "name=");
            if (name != null)
            {
                fields[name] = new TopazFormField(value, DispositionValue(headers, "filename="));
            }
        }

        return fields;
    }

    private static string? DispositionValue(string headers, string key)
    {
        foreach (var piece in headers.Split(';'))
        {
            var trimmed = piece.Trim();
            if (trimmed.StartsWith(key, StringComparison.Ordinal))
            {
                return trimmed.Substring(key.Length).Trim().Trim('"');
            }
        }

        return null;
    }
}

/// <summary>Test server that answers by URL, like <c>createTestServer</c>.</summary>
internal sealed class TopazServer : HttpMessageHandler
{
    public TopazServer()
    {
        Json(
            TopazImageModelFixture.SubmitUrl,
            "{\"process_id\":\"proc-123\",\"source_id\":\"src-1\",\"eta\":5}"
        );
        Json(
            TopazImageModelFixture.StatusUrl,
            "{\"status\":\"Completed\",\"progress\":100,\"credits\":2,\"output_width\":4000,\"output_height\":3000,\"output_format\":\"png\"}"
        );
        Json(
            TopazImageModelFixture.DownloadInfoUrl,
            "{\"download_url\":\"" + TopazImageModelFixture.DownloadUrl + "\",\"expiry\":3600}"
        );
        Binary(TopazImageModelFixture.DownloadUrl, TopazImageModelFixture.OutputBytes);
        Respond(TopazImageModelFixture.CancelUrl, 204, string.Empty);
    }

    public List<TopazCall> Calls { get; } = new List<TopazCall>();

    public Dictionary<string, Func<CancellationToken, Task<HttpResponseMessage>>> Urls { get; } =
        new Dictionary<string, Func<CancellationToken, Task<HttpResponseMessage>>>();

    public void Json(string url, string body)
    {
        Respond(url, 200, body);
    }

    public void Respond(string url, int status, string body)
    {
        Urls[url] = _ =>
            Task.FromResult(
                new HttpResponseMessage((HttpStatusCode)status)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json"),
                }
            );
    }

    public void Binary(string url, byte[] bytes)
    {
        Urls[url] = _ =>
            Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) }
            );
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        var body =
            request.Content == null
                ? string.Empty
                : await request.Content.ReadAsStringAsync().ConfigureAwait(false);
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
            Calls.Add(new TopazCall(request.Method, url, body, headers));
        }

        var key = request.RequestUri.GetLeftPart(UriPartial.Path);
        if (!Urls.TryGetValue(key, out var respond))
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }

        return await respond(cancellationToken).ConfigureAwait(false);
    }
}

internal static class TopazImageModelFixture
{
    public const string TestBaseUrl = "https://api.topazlabs.com";
    public const string ProcessId = "proc-123";
    public const string SubmitUrl = TestBaseUrl + "/image/v1/enhance-gen/async";
    public const string StatusUrl = TestBaseUrl + "/image/v1/status/" + ProcessId;
    public const string DownloadInfoUrl = TestBaseUrl + "/image/v1/download/" + ProcessId;
    public const string CancelUrl = TestBaseUrl + "/image/v1/cancel/" + ProcessId;
    public const string DownloadUrl = "https://cdn.topazlabs.example.com/out.png";

    /// <summary>The <c>outputBytes</c> the upstream test server returns for the download.</summary>
    public static readonly byte[] OutputBytes = { 0x89, 0x50, 0x4E, 0x47, 0x01, 0x02 };

    /// <summary>The fixed date the upstream <c>createModel</c> injects as <c>currentDate</c>.</summary>
    public static readonly DateTimeOffset FixedDate = new DateTimeOffset(
        2026,
        1,
        1,
        0,
        0,
        0,
        TimeSpan.Zero
    );

    /// <summary>Port of <c>createModel</c>.</summary>
    public static Model CreateBasicModel(
        TopazServer server,
        string modelId = "wonder-3.5",
        IReadOnlyDictionary<string, string>? headers = null,
        Func<DateTimeOffset>? currentDate = null
    )
    {
        var options = new OpenAICompatibleOptions { BaseUrl = TestBaseUrl, ApiKey = "test-key" };
        if (headers != null)
        {
            foreach (var pair in headers)
            {
                options.Headers[pair.Key] = pair.Value;
            }
        }

        var provider = Vercel.AI.Topaz.TopazProvider.Create(options, server);
        return new Model(provider, modelId, currentDate ?? (() => FixedDate));
    }

    /// <summary>
    /// The <c>doGenerate</c> options. <paramref name="topaz"/> is the JSON of <c>providerOptions.topaz</c> and defaults
    /// to the upstream <c>defaultOptions</c> (<c>{ "pollIntervalMillis": 1 }</c>). <paramref name="files"/> null keeps
    /// the default input image; pass an empty list for no input.
    /// </summary>
    public static ImageModelCall Call(
        string? prompt = null,
        string? topaz = null,
        IReadOnlyList<ImageModelFile>? files = null,
        ImageModelFile? mask = null,
        string? size = null,
        string? aspectRatio = null,
        int? seed = null,
        int n = 1,
        IReadOnlyDictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    )
    {
        var providerOptions = JsonDocument
            .Parse("{\"topaz\":" + (topaz ?? "{\"pollIntervalMillis\":1}") + "}")
            .RootElement.Clone();
        return new ImageModelCall(
            prompt,
            files ?? new[] { InputImage() },
            mask,
            n,
            size,
            aspectRatio,
            seed,
            OperationJson.ToDictionary(providerOptions),
            headers ?? new Dictionary<string, string>(),
            cancellationToken
        );
    }

    /// <summary>The upstream <c>inputImage</c> file part.</summary>
    public static ImageModelFile InputImage()
    {
        return ImageModelFile.FromFile(new byte[] { 1, 2, 3, 4 }, "image/png");
    }

    public static JsonNode? Metadata(ImageModelResult result)
    {
        return JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())!["topaz"]!["images"]![0];
    }

    public static (string Type, string? Feature, string? Details) Warning(OperationWarning warning)
    {
        return (warning.Type, warning.Feature, warning.Details);
    }
}
