// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Anthropic;

/// <summary>Anthropic Files API upload.</summary>
public sealed class AnthropicFiles : Provider.IFileStore, Operations.IFileStore
{
    private readonly ProviderHttp _http;
    private readonly Func<string> _baseUrl;
    private readonly Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> _headers;

    /// <summary>Creates a files client.</summary>
    public AnthropicFiles(
        ProviderHttp http,
        Func<string> baseUrl,
        Func<IReadOnlyDictionary<string, string?>> headers,
        string provider
    )
        : this(http, baseUrl, WrapHeaders(headers), provider) { }

    /// <summary>Creates a files client whose provider headers resolve asynchronously on every call.</summary>
    public AnthropicFiles(
        ProviderHttp http,
        Func<string> baseUrl,
        Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers,
        string provider
    )
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _baseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
        _headers = headers ?? throw new ArgumentNullException(nameof(headers));
        Provider = provider ?? "anthropic.messages";
    }

    /// <summary>Specification version.</summary>
    public string SpecificationVersion => "v4";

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
        var result = await UploadAsync(fileName, data, mediaType, null, cancellationToken)
            .ConfigureAwait(false);
        return new UploadedFile(result.Id, result.FileName);
    }

    /// <summary>
    /// Uploads tagged inline data. Stream data is rejected with <see cref="UnsupportedFunctionalityException"/> and the stream is cancelled.
    /// Maps to <c>uploadFile</c> with <c>convertInlineFileDataToUint8Array</c>.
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

        byte[] bytes;
        switch (call.Data.Type)
        {
            case "data":
                bytes =
                    call.Data.Data as byte[]
                    ?? ByteEncoding.FromBase64(call.Data.Data as string ?? string.Empty);
                break;
            case "text":
                bytes = Encoding.UTF8.GetBytes(call.Data.Data as string ?? string.Empty);
                break;
            default:
                var error = new UnsupportedFunctionalityException(
                    "streaming file upload",
                    "'streaming file upload' functionality not supported."
                );
                (call.Data.Data as UploadStream)?.Cancel(error);
                throw error;
        }

        Dictionary<string, string?>? callHeaders = null;
        if (call.Headers != null)
        {
            callHeaders = new Dictionary<string, string?>();
            foreach (var header in call.Headers)
            {
                callHeaders[header.Key] = header.Value;
            }
        }

        var result = await UploadAsync(
                // UploadAsync names an unnamed multipart part "blob"; the result keeps the call's name.
                call.Filename!,
                bytes,
                call.MediaType,
                null,
                cancellationToken,
                callHeaders
            )
            .ConfigureAwait(false);
        return new UploadFileModelResult(
            new ProviderFileReference(result.Id, "anthropic"),
            result.MediaType,
            result.FileName,
            result.ByteSize,
            result.CreatedAt?.UtcDateTime,
            result.ExpiresAt?.UtcDateTime,
            JsonStrings.SerializeToElement(result.ProviderMetadata)
        );
    }

    /// <summary>Uploads a file and returns the parsed Files API body.</summary>
    public async Task<AnthropicUploadedFile> UploadAsync(
        string fileName,
        byte[] data,
        string mediaType,
        bool? downloadable,
        CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string?>? callHeaders = null
    )
    {
        using var form = new MultipartFormDataContent();
        MultipartForm.UseUtf8Headers(form);
        var content = new ByteArrayContent(data ?? Array.Empty<byte>());
        content.Headers.ContentType = new MediaTypeHeaderValue(
            string.IsNullOrEmpty(mediaType) ? "application/octet-stream" : mediaType
        );
        // an unnamed Blob is sent as "blob"; an empty name is sent as it is
        MultipartForm.AddFile(
            form,
            content,
            "file",
            MultipartForm.Utf8HeaderValue(fileName ?? "blob")
        );
        if (downloadable != null)
        {
            form.Add(new StringContent(downloadable.Value ? "true" : "false"), "downloadable");
        }

        var response = await _http
            .SendBinaryAsync(
                HttpMethod.Post,
                ApiKeys.Combine(_baseUrl(), "files"),
                form,
                await GetHeadersAsync(callHeaders, cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        return Parse(response, ApiKeys.Combine(_baseUrl(), "files"), fileName, mediaType);
    }

    /// <summary>Reads file metadata from <c>GET /files/{id}</c>.</summary>
    /// <exception cref="InvalidArgumentException">The reference has no <c>anthropic</c> file id.</exception>
    public async Task<AnthropicUploadedFile> GetFileMetadataAsync(
        IReadOnlyDictionary<string, string?> file,
        CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string?>? callHeaders = null
    )
    {
        var id = GetFileId(file);
        var response = await _http
            .SendBinaryAsync(
                HttpMethod.Get,
                ApiKeys.Combine(_baseUrl(), "files/" + PathSegments.Encode(id)),
                null,
                await GetHeadersAsync(callHeaders, cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        return Parse(
            response,
            ApiKeys.Combine(_baseUrl(), "files/" + PathSegments.Encode(id)),
            null,
            null
        );
    }

    /// <summary>Downloads file bytes from <c>GET /files/{id}/content</c>.</summary>
    /// <exception cref="InvalidArgumentException">The reference has no <c>anthropic</c> file id.</exception>
    public async Task<AnthropicFileDownload> DownloadFileAsync(
        IReadOnlyDictionary<string, string?> file,
        CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string?>? callHeaders = null
    )
    {
        var id = GetFileId(file);
        var response = await _http
            .OpenBinaryStreamAsync(
                HttpMethod.Get,
                ApiKeys.Combine(_baseUrl(), "files/" + PathSegments.Encode(id) + "/content"),
                await GetHeadersAsync(callHeaders, cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        string? mediaType = null;
        if (
            response.Headers.TryGetValue("Content-Type", out var contentType)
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

        return new AnthropicFileDownload(response.Body, mediaType);
    }

    /// <summary>Deletes a file with <c>DELETE /files/{id}</c>.</summary>
    /// <exception cref="InvalidArgumentException">The reference has no <c>anthropic</c> file id.</exception>
    public async Task<AnthropicFileDeleteResult> DeleteFileAsync(
        IReadOnlyDictionary<string, string?> file,
        CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string?>? callHeaders = null
    )
    {
        var id = GetFileId(file);
        var response = await _http
            .SendBinaryAsync(
                HttpMethod.Delete,
                ApiKeys.Combine(_baseUrl(), "files/" + PathSegments.Encode(id)),
                null,
                await GetHeadersAsync(callHeaders, cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        var root = ParseResponse(
            response,
            ApiKeys.Combine(_baseUrl(), "files/" + PathSegments.Encode(id)),
            AnthropicFilesApi.DeleteFileResponseSchema
        );
        return new AnthropicFileDeleteResult(
            new Dictionary<string, string> { ["anthropic"] = ZodFields.String(root, "id") },
            true
        );
    }

    private static Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> WrapHeaders(
        Func<IReadOnlyDictionary<string, string?>> headers
    )
    {
        if (headers == null)
        {
            throw new ArgumentNullException(nameof(headers));
        }

        return _ => Task.FromResult(headers());
    }

    private static string GetFileId(IReadOnlyDictionary<string, string?> file)
    {
        if (
            file == null
            || !file.TryGetValue("anthropic", out var id)
            || string.IsNullOrWhiteSpace(id)
        )
        {
            throw new InvalidArgumentException(
                "file",
                file,
                "file reference is missing an 'anthropic' file id."
            );
        }

        return id!;
    }

    private static AnthropicUploadedFile Parse(
        ProviderBinaryResponse response,
        Uri uri,
        string? uploadedName,
        string? uploadedMediaType
    )
    {
        var root = ParseResponse(response, uri, AnthropicFilesApi.UploadFileResponseSchema);
        return new AnthropicUploadedFile(
            ZodFields.String(root, "id"),
            AnthropicJson.String(root, "filename") ?? uploadedName,
            root,
            uploadedMediaType
        );
    }

    private static JsonElement ParseResponse(
        ProviderBinaryResponse response,
        Uri uri,
        Func<JsonElement, JsonElement> schema
    ) =>
        response.Read(() =>
            ResponseHandlers.ParseJsonResponse(
                Encoding.UTF8.GetString(response.Body),
                200,
                uri.ToString(),
                response.Headers,
                schema
            )
        );

    // Provider headers, then the beta default, then the per-call headers, as upstream's combineHeaders does.
    private async Task<Dictionary<string, string?>> GetHeadersAsync(
        IReadOnlyDictionary<string, string?>? callHeaders,
        CancellationToken cancellationToken
    )
    {
        var headers = new Dictionary<string, string?>();
        foreach (var pair in await _headers(cancellationToken).ConfigureAwait(false))
        {
            headers[pair.Key] = pair.Value;
        }

        headers["anthropic-beta"] = "files-api-2025-04-14";
        if (callHeaders != null)
        {
            foreach (var pair in callHeaders)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        return headers;
    }
}

/// <summary>Files API upload or metadata result.</summary>
public sealed class AnthropicUploadedFile
{
    private readonly string? _uploadedMediaType;

    /// <summary>Creates a result.</summary>
    public AnthropicUploadedFile(string id, string? fileName, JsonElement raw)
        : this(id, fileName, raw, null) { }

    /// <summary>Creates a result. The uploaded media type is the fallback for an upload response.</summary>
    public AnthropicUploadedFile(
        string id,
        string? fileName,
        JsonElement raw,
        string? uploadedMediaType
    )
    {
        Id = id;
        FileName = fileName;
        Raw = raw;
        _uploadedMediaType = uploadedMediaType;
    }

    /// <summary>File id.</summary>
    public string Id { get; }

    /// <summary>File name.</summary>
    public string? FileName { get; }

    /// <summary>Raw response.</summary>
    public JsonElement Raw { get; }

    /// <summary>Reference containing the <c>anthropic</c> file id.</summary>
    public IReadOnlyDictionary<string, string> ProviderReference =>
        new Dictionary<string, string> { ["anthropic"] = Id };

    /// <summary><c>mime_type</c>, or the uploaded media type.</summary>
    public string? MediaType => AnthropicJson.String(Raw, "mime_type") ?? _uploadedMediaType;

    /// <summary><c>size_bytes</c>.</summary>
    public double? ByteSize =>
        Raw.ValueKind == JsonValueKind.Object
        && Raw.TryGetProperty("size_bytes", out var value)
        && value.ValueKind == JsonValueKind.Number
            ? value.GetDouble()
            : null;

    /// <summary><c>created_at</c>.</summary>
    public DateTimeOffset? CreatedAt => ParseDate("created_at");

    /// <summary><c>expires_at</c>.</summary>
    public DateTimeOffset? ExpiresAt => ParseDate("expires_at");

    /// <summary>Always empty.</summary>
    public IReadOnlyList<ModelWarning> Warnings => Array.Empty<ModelWarning>();

    /// <summary>Metadata stored under <c>providerMetadata.anthropic</c>. Fields the response left out or set to null are omitted.</summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> ProviderMetadata
    {
        get
        {
            var metadata = new Dictionary<string, object>();
            Add(metadata, "filename", "filename");
            Add(metadata, "mimeType", "mime_type");
            Add(metadata, "sizeBytes", "size_bytes");
            Add(metadata, "createdAt", "created_at");
            Add(metadata, "downloadable", "downloadable");
            Add(metadata, "expiresAt", "expires_at");
            return new Dictionary<string, IReadOnlyDictionary<string, object>>
            {
                ["anthropic"] = metadata,
            };
        }
    }

    private void Add(Dictionary<string, object> metadata, string key, string property)
    {
        if (Raw.ValueKind != JsonValueKind.Object || !Raw.TryGetProperty(property, out var value))
        {
            return;
        }

        switch (value.ValueKind)
        {
            case JsonValueKind.String:
                metadata[key] = value.GetStringValue()!;
                break;
            case JsonValueKind.Number:
                metadata[key] = value.TryGetInt64(out var whole)
                    ? whole
                    : (object)value.GetDouble();
                break;
            case JsonValueKind.True:
                metadata[key] = true;
                break;
            case JsonValueKind.False:
                metadata[key] = false;
                break;
        }
    }

    private DateTimeOffset? ParseDate(string property)
    {
        var text = AnthropicJson.String(Raw, property);
        return
            text != null
            && DateTimeOffset.TryParse(
                text,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AssumeUniversal,
                out var date
            )
            ? date
            : null;
    }
}

/// <summary>Downloaded Anthropic file bytes.</summary>
public sealed class AnthropicFileDownload
{
    /// <summary>Creates a download.</summary>
    public AnthropicFileDownload(Stream content, string? mediaType)
    {
        Content = content ?? Stream.Null;
        MediaType = mediaType;
    }

    /// <summary>Always empty.</summary>
    public IReadOnlyList<ModelWarning> Warnings => Array.Empty<ModelWarning>();

    /// <summary>File contents.</summary>
    public Stream Content { get; }

    /// <summary>Content type with parameters removed. Null when the response has none.</summary>
    public string? MediaType { get; }
}

/// <summary>Result of deleting an Anthropic file.</summary>
public sealed class AnthropicFileDeleteResult
{
    /// <summary>Creates a delete result.</summary>
    public AnthropicFileDeleteResult(
        IReadOnlyDictionary<string, string> providerReference,
        bool deleted
    )
    {
        ProviderReference = providerReference;
        Deleted = deleted;
    }

    /// <summary>Always empty.</summary>
    public IReadOnlyList<ModelWarning> Warnings => Array.Empty<ModelWarning>();

    /// <summary>Reference containing the deleted <c>anthropic</c> file id.</summary>
    public IReadOnlyDictionary<string, string> ProviderReference { get; }

    /// <summary>Always true after a successful delete.</summary>
    public bool Deleted { get; }
}
