// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Xai;

/// <summary>Bytes, base64, or a stream uploaded to xAI.</summary>
public sealed class XaiFileUpload
{
    /// <summary>Inline file bytes.</summary>
    public byte[]? Bytes { get; set; }

    /// <summary>Base64 file contents. Decoded before they are sent.</summary>
    public string? Base64 { get; set; }

    /// <summary>
    /// Streamed file contents, sent as they are read and not buffered. Fields are written before these bytes.
    /// A failed request disposes the stream.
    /// </summary>
    public Stream? Stream { get; set; }

    /// <summary>Called when <see cref="ExpiresAfter"/> is rejected before any request.</summary>
    public Action<Exception>? CancelStream { get; set; }

    /// <summary>File media type.</summary>
    public string? MediaType { get; set; }

    /// <summary>File name. Omitted names are sent as <c>blob</c>.</summary>
    public string? FileName { get; set; }

    /// <summary><c>team_id</c>, when set.</summary>
    public string? TeamId { get; set; }

    /// <summary>TTL in seconds. Integers from 3600 through 2592000 are accepted.</summary>
    public double? ExpiresAfter { get; set; }

    /// <summary>Headers merged over the provider headers.</summary>
    public IDictionary<string, string>? Headers { get; set; }
}

/// <summary>Metadata stored under <c>providerMetadata.xai</c>. A field is null when the response did not return it.</summary>
public sealed class XaiFileMetadata
{
    /// <summary>Creates metadata from the fields the response returned.</summary>
    public XaiFileMetadata(
        string? fileName,
        string? purpose,
        double? bytes,
        double? createdAt,
        string? status,
        double? expiresAt
    )
    {
        FileName = fileName;
        Purpose = purpose;
        Bytes = bytes;
        CreatedAt = createdAt;
        Status = status;
        ExpiresAt = expiresAt;
    }

    /// <summary><c>filename</c> from the response.</summary>
    public string? FileName { get; }

    /// <summary><c>purpose</c> from the response.</summary>
    public string? Purpose { get; }

    /// <summary><c>bytes</c> from the response.</summary>
    public double? Bytes { get; }

    /// <summary><c>created_at</c> from the response, in unix seconds.</summary>
    public double? CreatedAt { get; }

    /// <summary><c>status</c> from the response.</summary>
    public string? Status { get; }

    /// <summary><c>expires_at</c> from the response, in unix seconds.</summary>
    public double? ExpiresAt { get; }
}

/// <summary>Result of an xAI file upload or metadata read.</summary>
public sealed class XaiFileResult
{
    /// <summary>Creates a file result.</summary>
    public XaiFileResult(
        IReadOnlyDictionary<string, string> providerReference,
        XaiFileMetadata metadata,
        string? fileName,
        string? mediaType,
        double? byteSize,
        DateTimeOffset? createdAt,
        DateTimeOffset? expiresAt
    )
    {
        ProviderReference = providerReference ?? new Dictionary<string, string>();
        Metadata = metadata ?? new XaiFileMetadata(null, null, null, null, null, null);
        FileName = fileName;
        MediaType = mediaType;
        ByteSize = byteSize;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
        Warnings = Array.Empty<ModelWarning>();
    }

    /// <summary>Always empty.</summary>
    public IReadOnlyList<ModelWarning> Warnings { get; }

    /// <summary>Reference containing the <c>xai</c> file id.</summary>
    public IReadOnlyDictionary<string, string> ProviderReference { get; }

    /// <summary>Response fields. Fields the response did not return are null.</summary>
    public XaiFileMetadata Metadata { get; }

    /// <summary>File name from the response, or the name that was uploaded.</summary>
    public string? FileName { get; }

    /// <summary>Media type supplied by the caller.</summary>
    public string? MediaType { get; }

    /// <summary>Size in bytes, when the response includes it.</summary>
    public double? ByteSize { get; }

    /// <summary>Creation time. Null when the response omits it or it is outside the <see cref="DateTimeOffset"/> range.</summary>
    public DateTimeOffset? CreatedAt { get; }

    /// <summary>Expiration time. Null when the response omits it or it is outside the <see cref="DateTimeOffset"/> range.</summary>
    public DateTimeOffset? ExpiresAt { get; }
}

/// <summary>A downloaded xAI file.</summary>
public sealed class XaiFileDownload
{
    /// <summary>Creates a download.</summary>
    public XaiFileDownload(Stream content, string? mediaType)
    {
        Content = content ?? Stream.Null;
        MediaType = mediaType;
        Warnings = Array.Empty<ModelWarning>();
    }

    /// <summary>Always empty.</summary>
    public IReadOnlyList<ModelWarning> Warnings { get; }

    /// <summary>File contents. Dispose the stream to release the response.</summary>
    public Stream Content { get; }

    /// <summary>Content type with parameters removed. Null when the response has none.</summary>
    public string? MediaType { get; }
}

/// <summary>Result of deleting an xAI file.</summary>
public sealed class XaiFileDeleteResult
{
    /// <summary>Creates a delete result.</summary>
    public XaiFileDeleteResult(IReadOnlyDictionary<string, string> providerReference, bool deleted)
    {
        ProviderReference = providerReference ?? new Dictionary<string, string>();
        Deleted = deleted;
        Warnings = Array.Empty<ModelWarning>();
    }

    /// <summary>Always empty.</summary>
    public IReadOnlyList<ModelWarning> Warnings { get; }

    /// <summary>Reference containing the deleted <c>xai</c> file id.</summary>
    public IReadOnlyDictionary<string, string> ProviderReference { get; }

    /// <summary>Whether the provider deleted the file.</summary>
    public bool Deleted { get; }
}

/// <summary>xAI Files API at <c>{base}/files</c>.</summary>
public sealed class XaiFiles : Provider.IFileStore, Operations.IFileStore
{
    /// <summary>Shortest accepted <c>expires_after</c>, in seconds.</summary>
    public const int MinimumExpiresAfter = 3600;

    /// <summary>Longest accepted <c>expires_after</c>, in seconds.</summary>
    public const int MaximumExpiresAfter = 2592000;

    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> _headers;

    /// <summary>Creates a file client.</summary>
    public XaiFiles(
        HttpClient httpClient,
        string baseUrl,
        Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>>? headers,
        string? provider = null
    )
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _baseUrl = string.IsNullOrEmpty(baseUrl) ? XaiProvider.DefaultBaseUrl : baseUrl;
        _headers = headers
            ?? (
                _ =>
                    Task.FromResult<IReadOnlyDictionary<string, string?>>(
                        new Dictionary<string, string?>()
                    )
            );
        Provider = string.IsNullOrEmpty(provider) ? "xai.files" : provider!;
    }

    /// <summary>Specification version.</summary>
    public string SpecificationVersion
    {
        get { return "v4"; }
    }

    /// <summary>Provider id.</summary>
    public string Provider { get; }

    /// <inheritdoc />
    public async Task<UploadedFile> UploadFileAsync(
        string fileName,
        byte[] data,
        string mediaType,
        CancellationToken cancellationToken
    )
    {
        var result = await UploadAsync(
                new XaiFileUpload
                {
                    Bytes = data,
                    FileName = fileName,
                    MediaType = mediaType,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        string? id = null;
        result.ProviderReference.TryGetValue("xai", out id);
        return new UploadedFile(id ?? string.Empty, result.FileName);
    }

    /// <summary>
    /// Uploads tagged data with <c>providerOptions.xai</c> (see <see cref="XaiFilesOptions"/>). Maps to
    /// <c>uploadFile</c>. Stream data must be a <see cref="System.IO.Stream"/>, which the upload disposes.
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

        // the upload owns the caller's stream, also when it is rejected before any request
        using var stream = call.Data.Data as Stream;
        XaiFileUpload upload;
        try
        {
            upload = ParseOptions(call.ProviderOptionsElement);
            switch (call.Data.Type)
            {
                case "data":
                    upload.Bytes = call.Data.Data as byte[];
                    upload.Base64 = call.Data.Data as string;
                    break;
                case "text":
                    upload.Bytes = Encoding.UTF8.GetBytes(call.Data.Data as string ?? string.Empty);
                    break;
                case "stream" when stream != null:
                    upload.Stream = stream;
                    break;
                default:
                    throw new UnsupportedFunctionalityException(
                        "stream file data",
                        "Stream data must be a System.IO.Stream."
                    );
            }
        }
        catch (Exception error)
        {
            (call.Data.Data as UploadStream)?.Cancel(error);
            throw;
        }

        upload.FileName = call.Filename;
        upload.MediaType = call.MediaType;
        upload.Headers = call.Headers?.ToDictionary(pair => pair.Key, pair => pair.Value);
        var result = await UploadAsync(upload, cancellationToken).ConfigureAwait(false);
        var metadata = result.Metadata;
        var xai = new JsonObject();
        ProviderOptionsJson.Set(xai, "filename", metadata.FileName);
        ProviderOptionsJson.Set(xai, "purpose", metadata.Purpose);
        ProviderOptionsJson.Set(
            xai,
            "bytes",
            metadata.Bytes is { } bytes ? ProviderOptionsJson.Number(bytes) : null
        );
        ProviderOptionsJson.Set(
            xai,
            "createdAt",
            metadata.CreatedAt is { } createdAt ? ProviderOptionsJson.Number(createdAt) : null
        );
        ProviderOptionsJson.Set(xai, "status", metadata.Status);
        ProviderOptionsJson.Set(
            xai,
            "expiresAt",
            metadata.ExpiresAt is { } expiresAt ? ProviderOptionsJson.Number(expiresAt) : null
        );
        var fileName = metadata.FileName ?? call.Filename;
        return new UploadFileModelResult(
            new ProviderFileReference(result.ProviderReference["xai"], "xai"),
            call.MediaType,
            string.IsNullOrEmpty(fileName) ? null : fileName,
            result.ByteSize,
            result.CreatedAt?.UtcDateTime,
            result.ExpiresAt?.UtcDateTime,
            JsonStrings.SerializeToElement(new JsonObject { ["xai"] = xai })
        );
    }

    /// <summary>Posts multipart file contents to <c>/files</c>.</summary>
    public async Task<XaiFileResult> UploadAsync(
        XaiFileUpload upload,
        CancellationToken cancellationToken
    )
    {
        if (upload == null)
        {
            throw new ArgumentNullException(nameof(upload));
        }

        try
        {
            ValidateExpiresAfter(upload.ExpiresAfter);
        }
        catch (Exception exception)
        {
            if (upload.Stream != null && upload.CancelStream != null)
            {
                upload.CancelStream(exception);
            }

            throw;
        }

        // an unnamed Blob is sent as "blob"; an empty name is sent as it is
        var fileName = upload.FileName ?? "blob";
        var fields = new List<MultipartStreamFieldPart>();
        if (upload.ExpiresAfter is { } expires)
        {
            fields.Add(
                new MultipartStreamFieldPart(
                    "expires_after",
                    ((long)expires).ToString(CultureInfo.InvariantCulture)
                )
            );
        }

        if (upload.TeamId != null)
        {
            fields.Add(new MultipartStreamFieldPart("team_id", upload.TeamId));
        }

        var headers = await GetHeadersAsync(
                upload.Headers?.ToDictionary(pair => pair.Key, pair => (string?)pair.Value),
                cancellationToken
            )
            .ConfigureAwait(false);
        var url = ApiKeys.Combine(_baseUrl, "/files");
        if (upload.Stream != null)
        {
            var json = ResponseHandlers.CreateJsonResponseHandler<bool>(_ => true);
            var streamed = await PostMultipartStreamToApi
                .PostMultipartStreamToApiAsync(
                    url.AbsoluteUri,
                    [
                        .. fields,
                        new MultipartStreamFilePart(
                            "file",
                            upload.Stream,
                            fileName,
                            upload.MediaType
                        ),
                    ],
                    async (response, requestUrl, requestBodyValues, token) =>
                    {
                        // validate the parsed element: a converted value would replace lone surrogates
                        var parsed = await json(response, requestUrl, requestBodyValues, token)
                            .ConfigureAwait(false);
                        return ResponseHandlers.ParseJsonResponse(
                            parsed.RawValue.SourceText(),
                            (int)response.StatusCode,
                            requestUrl,
                            parsed.ResponseHeaders,
                            XaiFilesApi.XaiFilesResponseSchema,
                            requestBodyValues
                        );
                    },
                    XaiError.FailedResponseHandlerAsync,
                    headers,
                    cancellationToken,
                    new ProviderHttp(_httpClient).ToFetchFunction()
                )
                .ConfigureAwait(false);
            return ReadFile(streamed, upload.FileName, upload.MediaType);
        }

        var parts = fields.Select(field => MultipartPart.Field(field.Name, field.Value)).ToList();
        parts.Add(
            MultipartPart.File(
                "file",
                fileName,
                upload.MediaType ?? "application/octet-stream",
                upload.Base64 != null
                    ? ByteEncoding.FromBase64(upload.Base64)
                    : upload.Bytes ?? Array.Empty<byte>()
            )
        );
        var body = MultipartPart.Encode(parts);
        var response = await ProviderExchange
            .SendAsync(
                _httpClient,
                HttpMethod.Post,
                url,
                body,
                headers,
                cancellationToken,
                XaiError.FailedResponseHandler
            )
            .ConfigureAwait(false);
        return ReadFile(
            Validate(response, url, XaiFilesApi.XaiFilesResponseSchema),
            upload.FileName,
            upload.MediaType
        );
    }

    /// <summary>Reads file metadata.</summary>
    /// <param name="file">Reference containing the <c>xai</c> file id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <param name="callHeaders">Headers merged over the provider headers for this call.</param>
    /// <exception cref="InvalidArgumentException">The reference has no <c>xai</c> file id.</exception>
    public async Task<XaiFileResult> GetMetadataAsync(
        IReadOnlyDictionary<string, string?> file,
        CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string?>? callHeaders = null
    )
    {
        var id = GetFileId(file);
        var url = ApiKeys.Combine(_baseUrl, "/files/" + PathSegments.Encode(id));
        var response = await ProviderExchange
            .SendAsync(
                _httpClient,
                HttpMethod.Get,
                url,
                null,
                await GetHeadersAsync(callHeaders, cancellationToken).ConfigureAwait(false),
                cancellationToken,
                XaiError.FailedResponseHandler
            )
            .ConfigureAwait(false);
        return ReadFile(Validate(response, url, XaiFilesApi.XaiFilesResponseSchema), null, null);
    }

    /// <summary>
    /// Downloads file content as a stream. Maps to <c>downloadFile</c>. The body is read as you consume
    /// <see cref="XaiFileDownload.Content"/>; dispose it to release the response. The token also cancels its async reads.
    /// <see cref="HttpClient.Timeout"/> does not cover reading the content.
    /// </summary>
    /// <param name="file">Reference containing the <c>xai</c> file id.</param>
    /// <param name="cancellationToken">Cancels the request and the reads of the content.</param>
    /// <param name="callHeaders">Headers merged over the provider headers for this call.</param>
    /// <exception cref="InvalidArgumentException">The reference has no <c>xai</c> file id.</exception>
    public async Task<XaiFileDownload> DownloadAsync(
        IReadOnlyDictionary<string, string?> file,
        CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string?>? callHeaders = null
    )
    {
        var id = GetFileId(file);
        var response = await GetFromApi
            .GetFromApiAsync(
                ApiKeys
                    .Combine(_baseUrl, "/files/" + PathSegments.Encode(id) + "/content")
                    .AbsoluteUri,
                ResponseHandlers.CreateBinaryStreamResponseHandler(),
                DownloadFailedResponseHandlerAsync,
                await GetHeadersAsync(callHeaders, cancellationToken).ConfigureAwait(false),
                cancellationToken,
                new ProviderHttp(_httpClient).ToFetchFunction(
                    HttpCompletionOption.ResponseHeadersRead
                ),
                validateUrl: false
            )
            .ConfigureAwait(false);
        string? mediaType = null;
        if (
            response.ResponseHeaders.TryGetValue("content-type", out var contentType)
            && !string.IsNullOrWhiteSpace(contentType)
        )
        {
            var separator = contentType.IndexOf(';');
            mediaType = (separator >= 0 ? contentType.Substring(0, separator) : contentType).Trim();
            if (mediaType.Length == 0)
            {
                mediaType = null;
            }
        }

        return new XaiFileDownload(response.Value, mediaType);
    }

    /// <summary>Deletes a file.</summary>
    /// <param name="file">Reference containing the <c>xai</c> file id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <param name="callHeaders">Headers merged over the provider headers for this call.</param>
    /// <exception cref="InvalidArgumentException">The reference has no <c>xai</c> file id.</exception>
    public async Task<XaiFileDeleteResult> DeleteAsync(
        IReadOnlyDictionary<string, string?> file,
        CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string?>? callHeaders = null
    )
    {
        var id = GetFileId(file);
        var url = ApiKeys.Combine(_baseUrl, "/files/" + PathSegments.Encode(id));
        var response = await ProviderExchange
            .SendAsync(
                _httpClient,
                HttpMethod.Delete,
                url,
                null,
                await GetHeadersAsync(callHeaders, cancellationToken).ConfigureAwait(false),
                cancellationToken,
                XaiError.FailedResponseHandler
            )
            .ConfigureAwait(false);
        var deleted = Validate(response, url, XaiFilesApi.XaiFileDeleteResponseSchema);
        return new XaiFileDeleteResult(
            new Dictionary<string, string> { ["xai"] = deleted.Id },
            deleted.Deleted
        );
    }

    // A streamed request skips HttpClient.Timeout and MaxResponseContentBufferSize for the body, so the
    // error body gets both here.
    private async Task<Exception> DownloadFailedResponseHandlerAsync(
        HttpResponseMessage response,
        string url,
        object? requestBodyValues,
        CancellationToken cancellationToken
    )
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_httpClient.Timeout);
        try
        {
            return await XaiError
                .FailedResponseHandlerAsync(
                    response,
                    url,
                    requestBodyValues,
                    _httpClient.MaxResponseContentBufferSize,
                    timeout.Token
                )
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            // returned, not thrown: ProcessResponseAsync would wrap a thrown one
            return new ApiTimeoutException("The provider call timed out.", exception);
        }
    }

    // Upstream parses a loose object: unknown keys are ignored, and a null field is rejected.
    private static XaiFileUpload ParseOptions(JsonElement? providerOptions)
    {
        var upload = new XaiFileUpload();
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } options
            || !options.TryGetProperty("xai", out var xai)
            || xai.ValueKind == JsonValueKind.Null
        )
        {
            return upload;
        }

        if (xai.ValueKind != JsonValueKind.Object)
        {
            throw InvalidOptions(xai);
        }

        upload.TeamId = OptionString(xai, "teamId");
        // upstream checks filePath and never sends it
        _ = OptionString(xai, "filePath");
        if (xai.TryGetProperty("expiresAfter", out var value))
        {
            upload.ExpiresAfter =
                value.ValueKind == JsonValueKind.Number
                && value.TryGetDouble(out var seconds)
                && IsValidExpiresAfter(seconds)
                    ? seconds
                    : throw InvalidOptions(xai);
        }

        return upload;
    }

    private static string? OptionString(JsonElement options, string name)
    {
        if (!options.TryGetProperty(name, out var value))
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : throw InvalidOptions(options);
    }

    private static InvalidArgumentException InvalidOptions(JsonElement values) =>
        new("providerOptions", values, "invalid xai provider options");

    private static bool IsValidExpiresAfter(double value) =>
        value == Math.Truncate(value)
        && value >= MinimumExpiresAfter
        && value <= MaximumExpiresAfter;

    private static void ValidateExpiresAfter(double? expiresAfter)
    {
        if (expiresAfter == null)
        {
            return;
        }

        if (!IsValidExpiresAfter(expiresAfter.Value))
        {
            throw new ArgumentException(
                "expiresAfter must be an integer number of seconds from "
                    + MinimumExpiresAfter.ToString(CultureInfo.InvariantCulture)
                    + " through "
                    + MaximumExpiresAfter.ToString(CultureInfo.InvariantCulture)
                    + "."
            );
        }
    }

    private static string GetFileId(IReadOnlyDictionary<string, string?> file)
    {
        if (file == null || !file.TryGetValue("xai", out var id) || string.IsNullOrWhiteSpace(id))
        {
            throw new InvalidArgumentException(
                "file",
                file,
                "file reference is missing an 'xai' file id."
            );
        }

        return id!;
    }

    // Provider headers, then the per-call headers, as upstream's combineHeaders does.
    private async Task<Dictionary<string, string?>> GetHeadersAsync(
        IReadOnlyDictionary<string, string?>? callHeaders,
        CancellationToken cancellationToken
    )
    {
        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in await _headers(cancellationToken).ConfigureAwait(false))
        {
            headers[pair.Key] = pair.Value;
        }

        if (callHeaders != null)
        {
            foreach (var pair in callHeaders)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        return headers;
    }

    private static T Validate<T>(
        ProviderExchangeResult response,
        Uri url,
        Func<JsonElement, T> schema
    ) =>
        ResponseHandlers.ParseJsonResponse(
            response.Body,
            response.StatusCode,
            url.AbsoluteUri,
            response.Headers,
            schema,
            response.RequestBodyValues?.Invoke()
        );

    private static XaiFileResult ReadFile(
        XaiFilesResponse response,
        string? uploadedName,
        string? mediaType
    ) =>
        new(
            new Dictionary<string, string> { ["xai"] = response.Id },
            new XaiFileMetadata(
                response.FileName,
                response.Purpose,
                response.Bytes,
                response.CreatedAt,
                response.Status,
                response.ExpiresAt
            ),
            response.FileName ?? (string.IsNullOrEmpty(uploadedName) ? null : uploadedName),
            mediaType,
            response.Bytes,
            UnixTime.FromSeconds(response.CreatedAt),
            UnixTime.FromSeconds(response.ExpiresAt)
        );

    private sealed class MultipartPart
    {
        private MultipartPart(string name, string? fileName, string? mediaType, byte[] bytes)
        {
            Name = name;
            FileName = fileName;
            MediaType = mediaType;
            Bytes = bytes;
        }

        public string Name { get; }

        public string? FileName { get; }

        public string? MediaType { get; }

        public byte[] Bytes { get; }

        public static MultipartPart Field(string name, string value)
        {
            return new MultipartPart(
                name,
                null,
                null,
                Encoding.UTF8.GetBytes(value ?? string.Empty)
            );
        }

        public static MultipartPart File(
            string name,
            string fileName,
            string mediaType,
            byte[] bytes
        )
        {
            return new MultipartPart(name, fileName, mediaType, bytes ?? Array.Empty<byte>());
        }

        public static ByteArrayContent Encode(IReadOnlyList<MultipartPart> parts)
        {
            var boundary = "ai-sdk-multipart-" + Guid.NewGuid().ToString("N");
            using (var stream = new MemoryStream())
            {
                foreach (var part in parts)
                {
                    WriteAscii(
                        stream,
                        "--"
                            + boundary
                            + "\r\nContent-Disposition: form-data; name="
                            + MultipartForm.Quote(part.Name)
                    );
                    if (part.FileName != null)
                    {
                        WriteAscii(stream, "; filename=" + MultipartForm.Quote(part.FileName));
                    }

                    WriteAscii(stream, "\r\n");
                    if (part.MediaType != null)
                    {
                        WriteAscii(stream, "Content-Type: " + part.MediaType + "\r\n");
                    }

                    WriteAscii(stream, "\r\n");
                    stream.Write(part.Bytes, 0, part.Bytes.Length);
                    WriteAscii(stream, "\r\n");
                }

                WriteAscii(stream, "--" + boundary + "--\r\n");
                var content = new ByteArrayContent(stream.ToArray());
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(
                    "multipart/form-data"
                );
                content.Headers.ContentType.Parameters.Add(
                    new System.Net.Http.Headers.NameValueHeaderValue("boundary", boundary)
                );
                return content;
            }
        }

        private static void WriteAscii(Stream stream, string text)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            stream.Write(bytes, 0, bytes.Length);
        }
    }
}
