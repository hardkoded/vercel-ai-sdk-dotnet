// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>
/// Gemini Files API. Uploads a file with the resumable protocol and waits until it is <c>ACTIVE</c>.
/// Maps to <c>GoogleFiles</c> in <c>google-files.ts</c>.
/// </summary>
public sealed class GoogleFiles : Operations.IFileStore, Provider.IFileStore
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(1);

    private readonly GoogleProvider _provider;

    internal GoogleFiles(GoogleProvider provider)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
    }

    /// <summary>Specification version.</summary>
    public string SpecificationVersion => "v4";

    /// <summary>Provider id.</summary>
    public string Provider => _provider.ModelProvider;

    /// <inheritdoc />
    public async Task<UploadedFile> UploadFileAsync(
        string fileName,
        byte[] data,
        string mediaType,
        CancellationToken cancellationToken
    )
    {
        var result = await UploadFileAsync(
                new UploadFileCall(
                    new UploadData("data", data),
                    mediaType,
                    fileName,
                    cancellationToken,
                    null,
                    null
                ),
                cancellationToken
            )
            .ConfigureAwait(false);
        return new UploadedFile(result.ProviderReference.Id, fileName);
    }

    /// <summary>
    /// Uploads a file. Stream data is rejected with <see cref="UnsupportedFunctionalityException"/> and the stream is cancelled.
    /// Maps to <c>uploadFile</c>.
    /// </summary>
    public async Task<UploadFileModelResult> UploadFileAsync(
        UploadFileCall call,
        CancellationToken cancellationToken
    )
    {
        if (call == null)
        {
            throw new ArgumentNullException(nameof(call));
        }

        var options = ParseUploadOptions(call.ProviderOptionsElement);
        var warnings = new List<OperationWarning>();
        if (call.Filename != null)
        {
            warnings.Add(new OperationWarning("unsupported", feature: "filename"));
        }

        var fileBytes = ConvertInlineFileDataToBytes(call.Data);

        // Upstream calls its configured fetch directly: one attempt and no status mapping.
        var http = _provider.Http.WithoutRetriesKeepingHooks();
        http.ParseErrorData = GoogleError.ParseErrorData;
        async Task<Dictionary<string, string?>> GetHeaders()
        {
            var headers = await _provider.HeadersAsync(cancellationToken).ConfigureAwait(false);
            foreach (var header in call.Headers ?? new Dictionary<string, string>())
            {
                headers[header.Key] = header.Value;
            }

            return headers;
        }

        var baseUrl = _provider.Options.BaseUrl;
        var baseOrigin = Regex.Replace(
            baseUrl,
            "/v1beta\\z",
            string.Empty,
            RegexOptions.None,
            RegexTimeout
        );

        var initHeaders = await GetHeaders().ConfigureAwait(false);
        initHeaders["X-Goog-Upload-Protocol"] = "resumable";
        initHeaders["X-Goog-Upload-Command"] = "start";
        initHeaders["X-Goog-Upload-Header-Content-Length"] = fileBytes.Length.ToString(
            CultureInfo.InvariantCulture
        );
        initHeaders["X-Goog-Upload-Header-Content-Type"] = call.MediaType;

        var file = new JsonObject();
        if (options.DisplayName != null)
        {
            file["display_name"] = options.DisplayName;
        }

        var uploadEndpoint = baseOrigin + "/upload/v1beta/files";
        using var initContent = new ByteArrayContent(
            Encoding.UTF8.GetBytes(new JsonObject { ["file"] = file }.ToJsonString())
        );
        initContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        string uploadUrl;
        using (
            var initResponse = await http.SendUncheckedAsync(
                    HttpMethod.Post,
                    new Uri(uploadEndpoint),
                    initContent,
                    initHeaders,
                    cancellationToken
                )
                .ConfigureAwait(false)
        )
        {
            if (!initResponse.IsSuccessStatusCode)
            {
                var errorBody = await CancellableReads
                    .ReadAsStringAsync(initResponse.Content, cancellationToken)
                    .ConfigureAwait(false);
                throw new AiSdkException(
                    "Failed to initiate resumable upload: "
                        + (int)initResponse.StatusCode
                        + " "
                        + errorBody
                );
            }

            uploadUrl = HeaderValue(initResponse, "x-goog-upload-url") ?? string.Empty;
        }

        if (uploadUrl.Length == 0)
        {
            throw new AiSdkException("No upload URL returned from initiation request");
        }

        using var uploadContent = new ByteArrayContent(fileBytes);
        string uploadBody;
        IReadOnlyDictionary<string, string> uploadHeaders;
        int uploadStatus;
        using (
            var uploadResponse = await http.SendUncheckedAsync(
                    HttpMethod.Post,
                    new Uri(uploadUrl),
                    uploadContent,
                    new Dictionary<string, string?>
                    {
                        ["X-Goog-Upload-Offset"] = "0",
                        ["X-Goog-Upload-Command"] = "upload, finalize",
                    },
                    cancellationToken
                )
                .ConfigureAwait(false)
        )
        {
            uploadBody = await CancellableReads
                .ReadAsStringAsync(uploadResponse.Content, cancellationToken)
                .ConfigureAwait(false);
            if (!uploadResponse.IsSuccessStatusCode)
            {
                throw new AiSdkException(
                    "Failed to upload file data: "
                        + (int)uploadResponse.StatusCode
                        + " "
                        + uploadBody
                );
            }

            uploadHeaders = JsonStreams.ExtractResponseHeaders(uploadResponse);
            uploadStatus = (int)uploadResponse.StatusCode;
        }

        // The upload URL grants access to the upload session, so errors report the endpoint instead.
        var current = ResponseHandlers.ParseJsonResponse(
            uploadBody,
            uploadStatus,
            uploadEndpoint,
            uploadHeaders,
            ParseUploadResponse
        );

        var pollIntervalMs = options.PollIntervalMs ?? 2000;
        var pollTimeoutMs = options.PollTimeoutMs ?? 300000;
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        while (current.State == "PROCESSING")
        {
            if (stopwatch.Elapsed.TotalMilliseconds > pollTimeoutMs)
            {
                throw new AiSdkException(
                    "File processing timed out after "
                        + pollTimeoutMs.ToString(CultureInfo.InvariantCulture)
                        + "ms"
                );
            }

            await Task.Delay((int)Math.Min(pollIntervalMs, int.MaxValue), cancellationToken)
                .ConfigureAwait(false);

            var fileNameMatch = Regex.Match(
                current.Name,
                "^files/([^/]+)\\z",
                RegexOptions.None,
                RegexTimeout
            );
            var filePath = fileNameMatch.Success
                ? "files/" + PathSegments.Encode(fileNameMatch.Groups[1].Value)
                : PathSegments.Encode(current.Name);

            using var status = await http.SendJsonAsync(
                    HttpMethod.Get,
                    new Uri(baseUrl + "/" + filePath),
                    null,
                    await GetHeaders().ConfigureAwait(false),
                    cancellationToken
                )
                .ConfigureAwait(false);
            current = GoogleFileResource.From(status.RootElement);
        }

        if (current.State == "FAILED")
        {
            throw new AiSdkException("File processing failed for " + current.Name);
        }

        var google = new JsonObject
        {
            ["name"] = current.Name,
            ["mimeType"] = current.MimeType,
            ["state"] = current.State,
            ["uri"] = current.Uri,
        };

        // Upstream leaves displayName and sizeBytes undefined when absent, and JSON drops undefined.
        if (current.DisplayName != null)
        {
            google["displayName"] = current.DisplayName;
        }

        if (current.SizeBytes != null)
        {
            google["sizeBytes"] = current.SizeBytes;
        }

        if (current.CreateTime != null)
        {
            google["createTime"] = current.CreateTime;
        }

        if (current.UpdateTime != null)
        {
            google["updateTime"] = current.UpdateTime;
        }

        if (current.ExpirationTime != null)
        {
            google["expirationTime"] = current.ExpirationTime;
        }

        if (current.Sha256Hash != null)
        {
            google["sha256Hash"] = current.Sha256Hash;
        }

        return new UploadFileModelResult(
            new ProviderFileReference(current.Uri, "google"),
            current.MimeType ?? call.MediaType,
            providerMetadata: JsonSerializer.SerializeToElement(
                new JsonObject { ["google"] = google }
            ),
            warnings: warnings
        );
    }

    // Maps to googleFileUploadResponseSchema.
    private static GoogleFileResource ParseUploadResponse(JsonElement response)
    {
        if (
            response.ValueKind != JsonValueKind.Object
            || !response.TryGetProperty("file", out var file)
            || file.ValueKind != JsonValueKind.Object
        )
        {
            throw new InvalidDataException("The response has no file.");
        }

        foreach (var name in new[] { "name", "uri", "state" })
        {
            if (
                !file.TryGetProperty(name, out var value)
                || value.ValueKind != JsonValueKind.String
                || value.GetStringValue()!.Length == 0
            )
            {
                throw new InvalidDataException("The file has no " + name + ".");
            }
        }

        foreach (
            var name in new[]
            {
                "displayName",
                "mimeType",
                "sizeBytes",
                "createTime",
                "updateTime",
                "expirationTime",
                "sha256Hash",
            }
        )
        {
            if (
                file.TryGetProperty(name, out var value)
                && value.ValueKind is not (JsonValueKind.String or JsonValueKind.Null)
            )
            {
                throw new InvalidDataException("The file " + name + " is not a string.");
            }
        }

        return GoogleFileResource.From(file);
    }

    private static string? HeaderValue(HttpResponseMessage response, string name) =>
        response.Headers.TryGetValues(name, out var values) ? values.FirstOrDefault() : null;

    // Maps to convertInlineFileDataToUint8Array. A stream is not inline data: it is cancelled and rejected.
    private static byte[] ConvertInlineFileDataToBytes(UploadData data)
    {
        switch (data.Type)
        {
            case "data":
                return data.Data as byte[]
                    ?? ByteEncoding.FromBase64(data.Data as string ?? string.Empty);
            case "text":
                return Encoding.UTF8.GetBytes(data.Data as string ?? string.Empty);
            default:
                var error = new UnsupportedFunctionalityException(
                    "streaming file upload",
                    "'streaming file upload' functionality not supported."
                );
                (data.Data as UploadStream)?.Cancel(error);
                throw error;
        }
    }

    // Maps to googleFilesUploadOptionsSchema: a loose object. Unknown properties are accepted.
    private static GoogleFilesUploadOptions ParseUploadOptions(JsonElement? providerOptions)
    {
        var options = new GoogleFilesUploadOptions();
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } root
            || !root.TryGetProperty("google", out var google)
            || google.ValueKind == JsonValueKind.Null
        )
        {
            return options;
        }

        if (google.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                null,
                "google provider options must be an object."
            );
        }

        if (google.TryGetProperty("displayName", out var displayName))
        {
            if (displayName.ValueKind == JsonValueKind.String)
            {
                options.DisplayName = displayName.GetStringValue();
            }
            else if (displayName.ValueKind != JsonValueKind.Null)
            {
                throw new InvalidArgumentException(
                    "providerOptions",
                    null,
                    "displayName must be a string."
                );
            }
        }

        options.PollIntervalMs = ReadPositive(google, "pollIntervalMs");
        options.PollTimeoutMs = ReadPositive(google, "pollTimeoutMs");
        return options;
    }

    private static double? ReadPositive(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Number || value.GetDouble() <= 0)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                null,
                name + " must be a positive number."
            );
        }

        return value.GetDouble();
    }

    // Maps to GoogleFileResource and googleFileResponseSchema.
    private sealed class GoogleFileResource
    {
        public string Name { get; private init; } = string.Empty;

        public string? DisplayName { get; private init; }

        public string? MimeType { get; private init; }

        public string? SizeBytes { get; private init; }

        public string? CreateTime { get; private init; }

        public string? UpdateTime { get; private init; }

        public string? ExpirationTime { get; private init; }

        public string? Sha256Hash { get; private init; }

        public string Uri { get; private init; } = string.Empty;

        public string State { get; private init; } = string.Empty;

        public static GoogleFileResource From(JsonElement element)
        {
            string? Text(string name) =>
                element.TryGetProperty(name, out var value)
                && value.ValueKind == JsonValueKind.String
                    ? value.GetStringValue()
                    : null;

            return new GoogleFileResource
            {
                Name = Text("name") ?? string.Empty,
                DisplayName = Text("displayName"),
                MimeType = Text("mimeType"),
                SizeBytes = Text("sizeBytes"),
                CreateTime = Text("createTime"),
                UpdateTime = Text("updateTime"),
                ExpirationTime = Text("expirationTime"),
                Sha256Hash = Text("sha256Hash"),
                Uri = Text("uri") ?? string.Empty,
                State = Text("state") ?? string.Empty,
            };
        }
    }
}
