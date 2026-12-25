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
        long? bytes,
        long? createdAt,
        string? status,
        long? expiresAt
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
    public long? Bytes { get; }

    /// <summary><c>created_at</c> from the response, in unix seconds.</summary>
    public long? CreatedAt { get; }

    /// <summary><c>status</c> from the response.</summary>
    public string? Status { get; }

    /// <summary><c>expires_at</c> from the response, in unix seconds.</summary>
    public long? ExpiresAt { get; }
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
        long? byteSize,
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
    public long? ByteSize { get; }

    /// <summary>Creation time.</summary>
    public DateTimeOffset? CreatedAt { get; }

    /// <summary>Expiration time.</summary>
    public DateTimeOffset? ExpiresAt { get; }
}

/// <summary>Downloaded xAI file bytes.</summary>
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

    /// <summary>File contents.</summary>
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
        ProviderOptionsJson.Set(xai, "bytes", metadata.Bytes);
        ProviderOptionsJson.Set(xai, "createdAt", metadata.CreatedAt);
        ProviderOptionsJson.Set(xai, "status", metadata.Status);
        ProviderOptionsJson.Set(xai, "expiresAt", metadata.ExpiresAt);
        var fileName = metadata.FileName ?? call.Filename;
        return new UploadFileModelResult(
            new ProviderFileReference(result.ProviderReference["xai"], "xai"),
            call.MediaType,
            string.IsNullOrEmpty(fileName) ? null : fileName,
            result.ByteSize,
            result.CreatedAt?.UtcDateTime,
            result.ExpiresAt?.UtcDateTime,
            JsonSerializer.SerializeToElement(new JsonObject { ["xai"] = xai })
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

        var fileName = string.IsNullOrEmpty(upload.FileName) ? "blob" : upload.FileName!;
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

        var headers = ProviderExchange.Merge(
            await _headers(cancellationToken).ConfigureAwait(false),
            upload.Headers
        );
        var url = ApiKeys.Combine(_baseUrl, "/files");
        if (upload.Stream != null)
        {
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
                    ResponseHandlers.CreateJsonResponseHandler<bool>(_ => true),
                    XaiError.FailedResponseHandlerAsync,
                    headers,
                    cancellationToken,
                    new ProviderHttp(_httpClient).ToFetchFunction()
                )
                .ConfigureAwait(false);
            return ReadFile(streamed.RawValue.GetRawText(), fileName, upload.MediaType);
        }

        var parts = fields.Select(field => MultipartPart.Field(field.Name, field.Value)).ToList();
        parts.Add(
            MultipartPart.File(
                "file",
                fileName,
                upload.MediaType ?? "application/octet-stream",
                upload.Base64 != null
                    ? Convert.FromBase64String(upload.Base64)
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
        return ReadFile(response.Body, fileName, upload.MediaType);
    }

    /// <summary>Reads file metadata.</summary>
    public async Task<XaiFileResult> GetMetadataAsync(
        IReadOnlyDictionary<string, string?> file,
        CancellationToken cancellationToken
    )
    {
        var id = RequireId(file);
        var response = await ProviderExchange
            .SendAsync(
                _httpClient,
                HttpMethod.Get,
                ApiKeys.Combine(_baseUrl, "/files/" + PathSegments.Encode(id)),
                null,
                await _headers(cancellationToken).ConfigureAwait(false),
                cancellationToken,
                XaiError.FailedResponseHandler
            )
            .ConfigureAwait(false);
        return ReadFile(response.Body, null, null);
    }

    /// <summary>Downloads file bytes.</summary>
    public async Task<XaiFileDownload> DownloadAsync(
        IReadOnlyDictionary<string, string?> file,
        CancellationToken cancellationToken
    )
    {
        var id = RequireId(file);
        var response = await ProviderExchange
            .SendAsync(
                _httpClient,
                HttpMethod.Get,
                ApiKeys.Combine(_baseUrl, "/files/" + PathSegments.Encode(id) + "/content"),
                null,
                await _headers(cancellationToken).ConfigureAwait(false),
                cancellationToken,
                XaiError.FailedResponseHandler
            )
            .ConfigureAwait(false);
        string? contentType = null;
        string? mediaType = null;
        if (
            response.Headers.TryGetValue("Content-Type", out contentType)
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

        return new XaiFileDownload(new MemoryStream(response.Bytes, writable: false), mediaType);
    }

    /// <summary>Deletes a file.</summary>
    public async Task<XaiFileDeleteResult> DeleteAsync(
        IReadOnlyDictionary<string, string?> file,
        CancellationToken cancellationToken
    )
    {
        var id = RequireId(file);
        var response = await ProviderExchange
            .SendAsync(
                _httpClient,
                HttpMethod.Delete,
                ApiKeys.Combine(_baseUrl, "/files/" + PathSegments.Encode(id)),
                null,
                await _headers(cancellationToken).ConfigureAwait(false),
                cancellationToken,
                XaiError.FailedResponseHandler
            )
            .ConfigureAwait(false);
        using (
            var document = JsonDocument.Parse(
                string.IsNullOrWhiteSpace(response.Body) ? "{}" : response.Body
            )
        )
        {
            var deletedId = ReadString(document.RootElement, "id") ?? id;
            var deleted =
                document.RootElement.TryGetProperty("deleted", out var flag)
                && flag.ValueKind == JsonValueKind.True;
            return new XaiFileDeleteResult(
                new Dictionary<string, string> { ["xai"] = deletedId },
                deleted
            );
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

    private static string RequireId(IReadOnlyDictionary<string, string?> file)
    {
        if (file == null)
        {
            throw new ArgumentException("file reference is missing an 'xai' file id.");
        }

        string? id;
        if (!file.TryGetValue("xai", out id) || string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("file reference is missing an 'xai' file id.");
        }

        return id!;
    }

    private static XaiFileResult ReadFile(string json, string? uploadedName, string? mediaType)
    {
        using (var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json))
        {
            var root = document.RootElement;
            var fileName = ReadString(root, "filename");
            var purpose = ReadString(root, "purpose");

            long? bytes = null;
            if (
                root.TryGetProperty("bytes", out var bytesValue)
                && bytesValue.ValueKind == JsonValueKind.Number
            )
            {
                bytes = bytesValue.GetInt64();
            }

            long? created = null;
            if (
                root.TryGetProperty("created_at", out var createdValue)
                && createdValue.ValueKind == JsonValueKind.Number
            )
            {
                created = createdValue.GetInt64();
            }

            var status = ReadString(root, "status");

            long? expires = null;
            if (
                root.TryGetProperty("expires_at", out var expiresValue)
                && expiresValue.ValueKind == JsonValueKind.Number
            )
            {
                expires = expiresValue.GetInt64();
            }

            var id = ReadString(root, "id") ?? string.Empty;
            return new XaiFileResult(
                new Dictionary<string, string> { ["xai"] = id },
                new XaiFileMetadata(fileName, purpose, bytes, created, status, expires),
                fileName ?? uploadedName,
                mediaType,
                bytes,
                created == null
                    ? (DateTimeOffset?)null
                    : DateTimeOffset.FromUnixTimeSeconds(created.Value),
                expires == null
                    ? (DateTimeOffset?)null
                    : DateTimeOffset.FromUnixTimeSeconds(expires.Value)
            );
        }
    }

    private static string? ReadString(JsonElement element, string name)
    {
        if (
            element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.String
        )
        {
            return value.GetStringValue();
        }

        return null;
    }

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
