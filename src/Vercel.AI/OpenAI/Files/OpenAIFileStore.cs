// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>A file reference that carries an OpenAI file id.</summary>
public sealed class OpenAIFileReference
{
    /// <summary>Creates a reference.</summary>
    public OpenAIFileReference(string? openAI)
    {
        OpenAI = openAI;
    }

    /// <summary>OpenAI file id.</summary>
    public string? OpenAI { get; }
}

/// <summary>Metadata returned by the OpenAI Files API.</summary>
public sealed class OpenAIFileMetadata
{
    internal OpenAIFileMetadata(
        string id,
        string? filename,
        string? purpose,
        int? bytes,
        DateTimeOffset? createdAt,
        string? status,
        DateTimeOffset? expiresAt
    )
    {
        Id = id;
        Filename = filename;
        Purpose = purpose;
        Bytes = bytes;
        CreatedAt = createdAt;
        Status = status;
        ExpiresAt = expiresAt;
    }

    /// <summary>File id.</summary>
    public string Id { get; }

    /// <summary>File name.</summary>
    public string? Filename { get; }

    /// <summary>Upload purpose.</summary>
    public string? Purpose { get; }

    /// <summary>Size in bytes.</summary>
    public int? Bytes { get; }

    /// <summary>Creation time.</summary>
    public DateTimeOffset? CreatedAt { get; }

    /// <summary>Provider status.</summary>
    public string? Status { get; }

    /// <summary>Expiry time. Null when the upload has none.</summary>
    public DateTimeOffset? ExpiresAt { get; }

    /// <summary>Provider reference, <c>{ openai: id }</c>.</summary>
    public IReadOnlyDictionary<string, string> ProviderReference =>
        new Dictionary<string, string> { ["openai"] = Id };

    /// <summary>
    /// Upstream's <c>toFileMetadata</c> under the <c>openai</c> key. Absent fields are omitted.
    /// </summary>
    public JsonElement ProviderMetadata
    {
        get
        {
            var inner = new System.Text.Json.Nodes.JsonObject();
            if (Filename != null)
            {
                inner["filename"] = Filename;
            }

            if (Purpose != null)
            {
                inner["purpose"] = Purpose;
            }

            if (Bytes != null)
            {
                inner["bytes"] = Bytes;
            }

            if (CreatedAt != null)
            {
                inner["createdAt"] = CreatedAt.Value.ToUnixTimeSeconds();
            }

            if (Status != null)
            {
                inner["status"] = Status;
            }

            if (ExpiresAt != null)
            {
                inner["expiresAt"] = ExpiresAt.Value.ToUnixTimeSeconds();
            }

            return JsonStrings.SerializeToElement(
                new System.Text.Json.Nodes.JsonObject { ["openai"] = inner }
            );
        }
    }
}

/// <summary>Result of <see cref="OpenAIFileStore.DownloadAsync"/>.</summary>
public sealed class OpenAIFileDownload
{
    internal OpenAIFileDownload(Stream content, string? mediaType)
    {
        Content = content;
        MediaType = mediaType;
    }

    /// <summary>File contents. Dispose it to release the response.</summary>
    public Stream Content { get; }

    /// <summary>Content type with parameters removed. Null when the response has none.</summary>
    public string? MediaType { get; }
}

/// <summary>Result of <see cref="OpenAIFileStore.DeleteAsync"/>.</summary>
public sealed class OpenAIFileDeleteResult
{
    internal OpenAIFileDeleteResult(
        IReadOnlyDictionary<string, string> providerReference,
        bool deleted
    )
    {
        ProviderReference = providerReference;
        Deleted = deleted;
    }

    /// <summary>Provider reference, <c>{ openai: id }</c>.</summary>
    public IReadOnlyDictionary<string, string> ProviderReference { get; }

    /// <summary>True when the file was deleted.</summary>
    public bool Deleted { get; }
}

/// <summary>OpenAI file store.</summary>
public sealed class OpenAIFileStore : Provider.IFileStore, Operations.IFileStore
{
    private readonly OpenAIProvider _provider;

    /// <summary>Creates a file store.</summary>
    public OpenAIFileStore(OpenAIProvider provider)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
    }

    /// <summary>Provider id.</summary>
    public string Provider => _provider.Name + ".files";

    /// <summary>Specification version.</summary>
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public async Task<UploadedFile> UploadFileAsync(
        string fileName,
        byte[] data,
        string mediaType,
        CancellationToken cancellationToken
    )
    {
        var metadata = await UploadAsync(
                fileName,
                data,
                mediaType,
                "assistants",
                null,
                cancellationToken
            )
            .ConfigureAwait(false);
        return new UploadedFile(metadata.Id, metadata.Filename ?? fileName);
    }

    /// <summary>
    /// Uploads tagged inline data with <c>providerOptions.openai</c> (<c>purpose</c>, <c>expiresAfter</c>).
    /// Maps to <c>uploadFile</c>. Invalid options cancel an <see cref="UploadStream"/> before any request.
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

        string? purpose;
        double? expiresAfter;
        try
        {
            (purpose, expiresAfter) = ParseOptions(call.ProviderOptionsElement);
        }
        catch (ArgumentException error)
        {
            // rejected before any request: release the caller's stream
            (call.Data.Data as UploadStream)?.Cancel(error);
            (call.Data.Data as Stream)?.Dispose();
            throw;
        }

        using var content = NewMultipartContent();
        var fileName = string.IsNullOrEmpty(call.Filename) ? "blob" : call.Filename!;
        switch (call.Data.Type)
        {
            case "data":
                AddFile(
                    content,
                    new ByteArrayContent(
                        call.Data.Data as byte[]
                            ?? ByteEncoding.FromBase64(call.Data.Data as string ?? string.Empty)
                    ),
                    call.MediaType,
                    fileName
                );
                AddFields(content, purpose, expiresAfter);
                break;
            case "text":
                AddFile(
                    content,
                    new ByteArrayContent(
                        Encoding.UTF8.GetBytes(call.Data.Data as string ?? string.Empty)
                    ),
                    call.MediaType,
                    fileName
                );
                AddFields(content, purpose, expiresAfter);
                break;
            case "stream" when call.Data.Data is Stream stream:
                // fields precede the file part, as upstream does
                AddFields(content, purpose, expiresAfter);
                AddFile(content, new StreamContent(stream), call.MediaType, fileName);
                break;
            default:
                var unsupported = new UnsupportedFunctionalityException(
                    "stream file data",
                    "Stream data must be a System.IO.Stream."
                );
                (call.Data.Data as UploadStream)?.Cancel(unsupported);
                throw unsupported;
        }

        var headers = await _provider
            .CreateOpenAIHeadersAsync(null, cancellationToken)
            .ConfigureAwait(false);
        if (call.Headers != null)
        {
            foreach (var header in call.Headers)
            {
                headers[header.Key] = header.Value;
            }
        }

        var metadata = await SendUploadAsync(
                content,
                headers,
                cancellationToken,
                replayableBody: call.Data.Type != "stream"
            )
            .ConfigureAwait(false);
        return new UploadFileModelResult(
            new ProviderFileReference(metadata.Id, "openai"),
            call.MediaType,
            metadata.Filename ?? call.Filename,
            metadata.Bytes,
            metadata.CreatedAt?.UtcDateTime,
            metadata.ExpiresAt?.UtcDateTime,
            metadata.ProviderMetadata
        );
    }

    private static (string? Purpose, double? ExpiresAfter) ParseOptions(
        JsonElement? providerOptions
    )
    {
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } options
            || !options.TryGetProperty("openai", out var openAI)
            || openAI.ValueKind == JsonValueKind.Null
        )
        {
            return (null, null);
        }

        if (openAI.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException("providerOptions.openai must be an object.");
        }

        string? purpose = null;
        if (
            openAI.TryGetProperty("purpose", out var purposeElement)
            && purposeElement.ValueKind != JsonValueKind.Null
        )
        {
            purpose =
                purposeElement.ValueKind == JsonValueKind.String
                    ? purposeElement.GetStringValue()
                    : throw new ArgumentException("openai.purpose must be a string.");
        }

        double? expiresAfter = null;
        if (
            openAI.TryGetProperty("expiresAfter", out var expiresElement)
            && expiresElement.ValueKind != JsonValueKind.Null
        )
        {
            expiresAfter =
                expiresElement.ValueKind == JsonValueKind.Number
                && expiresElement.TryGetDouble(out var seconds)
                && !double.IsNaN(seconds)
                && !double.IsInfinity(seconds)
                    ? seconds
                    : throw new ArgumentException("openai.expiresAfter must be a number.");
        }

        return (purpose, expiresAfter);
    }

    /// <summary>Uploads a file. <paramref name="expiresAfterSeconds"/> sends <c>expires_after</c>.</summary>
    public async Task<OpenAIFileMetadata> UploadAsync(
        string fileName,
        byte[] data,
        string mediaType,
        string? purpose,
        int? expiresAfterSeconds,
        CancellationToken cancellationToken
    )
    {
        using var content = new MultipartFormDataContent();
        AddFile(content, new ByteArrayContent(data), mediaType, fileName);
        AddFields(content, purpose, expiresAfterSeconds);
        return await SendUploadAsync(content, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Uploads a file from a stream and disposes the stream.
    /// The fields precede the file part, and the file name defaults to <c>blob</c>.
    /// The body is streamed to the request and not buffered, so a failed attempt is not retried.
    /// </summary>
    public async Task<OpenAIFileMetadata> UploadAsync(
        Stream data,
        string? fileName,
        string mediaType,
        string? purpose,
        int? expiresAfterSeconds,
        CancellationToken cancellationToken
    )
    {
        using var content = NewMultipartContent();
        AddFields(content, purpose, expiresAfterSeconds);
        AddFile(
            content,
            new StreamContent(data),
            mediaType,
            string.IsNullOrEmpty(fileName) ? "blob" : fileName!
        );
        return await SendUploadAsync(content, cancellationToken, replayableBody: false)
            .ConfigureAwait(false);
    }

    // Upstream sends the boundary unquoted (`boundary=ai-sdk-multipart-...`).
    private static MultipartFormDataContent NewMultipartContent()
    {
        var boundary = "ai-sdk-multipart-" + Guid.NewGuid().ToString("N");
        var content = new MultipartFormDataContent(boundary);
        content.Headers.ContentType = MediaTypeHeaderValue.Parse(
            "multipart/form-data; boundary=" + boundary
        );
        return content;
    }

    private static HttpContent FileContent(HttpContent file, string mediaType)
    {
        try
        {
            file.Headers.ContentType = new MediaTypeHeaderValue(
                string.IsNullOrEmpty(mediaType) ? "application/octet-stream" : mediaType
            );
            return file;
        }
        catch
        {
            // the content is not attached to the multipart yet, so nothing else disposes it
            file.Dispose();
            throw;
        }
    }

    // Disposes the file content when it cannot be configured or attached, so the caller's stream is released.
    private static void AddFile(
        MultipartFormDataContent content,
        HttpContent file,
        string mediaType,
        string fileName
    )
    {
        var configured = FileContent(file, mediaType);
        try
        {
            content.Add(configured, "file", fileName);
        }
        catch
        {
            configured.Dispose();
            throw;
        }
    }

    private static void AddFields(
        MultipartFormDataContent content,
        string? purpose,
        double? expiresAfterSeconds
    )
    {
        content.Add(
            new StringContent(string.IsNullOrEmpty(purpose) ? "assistants" : purpose!),
            "purpose"
        );
        if (expiresAfterSeconds != null)
        {
            content.Add(new StringContent("created_at"), "expires_after[anchor]");
            content.Add(
                new StringContent(
                    expiresAfterSeconds.Value.ToString(
                        System.Globalization.CultureInfo.InvariantCulture
                    )
                ),
                "expires_after[seconds]"
            );
        }
    }

    private async Task<OpenAIFileMetadata> SendUploadAsync(
        MultipartFormDataContent content,
        CancellationToken cancellationToken,
        bool replayableBody = true
    ) =>
        await SendUploadAsync(
                content,
                await _provider
                    .CreateOpenAIHeadersAsync(null, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken,
                replayableBody
            )
            .ConfigureAwait(false);

    private async Task<OpenAIFileMetadata> SendUploadAsync(
        MultipartFormDataContent content,
        Dictionary<string, string?> headers,
        CancellationToken cancellationToken,
        bool replayableBody = true
    )
    {
        var bytes = await _provider
            .Http.SendBytesAsync(
                HttpMethod.Post,
                ApiKeys.Combine(_provider.Options.BaseUrl, "files"),
                content,
                headers,
                cancellationToken,
                replayableBody
            )
            .ConfigureAwait(false);
        using var document = ResponseHandlers.ParseJsonResponseDocument(
            Encoding.UTF8.GetString(bytes),
            200,
            ApiKeys.Combine(_provider.Options.BaseUrl, "files").ToString()
        );
        return Read(document.RootElement);
    }

    /// <summary>Reads file metadata.</summary>
    public async Task<OpenAIFileMetadata> GetMetadataAsync(
        OpenAIFileReference file,
        CancellationToken cancellationToken
    )
    {
        var id = RequireId(file);
        using var document = await _provider
            .Http.SendJsonAsync(
                HttpMethod.Get,
                ApiKeys.Combine(_provider.Options.BaseUrl, "files/" + PathSegments.Encode(id)),
                null,
                await _provider
                    .CreateOpenAIHeadersAsync(null, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        return Read(document.RootElement);
    }

    /// <summary>
    /// Downloads file content as a stream. The stream owns the response and releases it when disposed.
    /// The media type has parameters removed.
    /// </summary>
    public async Task<OpenAIFileDownload> DownloadAsync(
        OpenAIFileReference file,
        CancellationToken cancellationToken
    )
    {
        var id = RequireId(file);
        var response = await _provider
            .Http.OpenBinaryStreamAsync(
                HttpMethod.Get,
                ApiKeys.Combine(
                    _provider.Options.BaseUrl,
                    "files/" + PathSegments.Encode(id) + "/content"
                ),
                await _provider
                    .CreateOpenAIHeadersAsync(null, cancellationToken)
                    .ConfigureAwait(false),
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

        return new OpenAIFileDownload(response.Body, mediaType);
    }

    /// <summary>Deletes a file.</summary>
    public async Task<OpenAIFileDeleteResult> DeleteAsync(
        OpenAIFileReference file,
        CancellationToken cancellationToken
    )
    {
        var id = RequireId(file);
        using var document = await _provider
            .Http.SendJsonAsync(
                HttpMethod.Delete,
                ApiKeys.Combine(_provider.Options.BaseUrl, "files/" + PathSegments.Encode(id)),
                null,
                await _provider
                    .CreateOpenAIHeadersAsync(null, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        var root = document.RootElement;
        var deletedId =
            root.TryGetProperty("id", out var idElement)
            && idElement.ValueKind == JsonValueKind.String
                ? idElement.GetStringValue()!
                : id;
        var deleted =
            root.TryGetProperty("deleted", out var deletedElement)
            && deletedElement.ValueKind == JsonValueKind.True;
        return new OpenAIFileDeleteResult(
            new Dictionary<string, string> { ["openai"] = deletedId },
            deleted
        );
    }

    /// <summary>Returns the OpenAI file id or throws when it is missing.</summary>
    public static string RequireId(OpenAIFileReference file)
    {
        if (file == null || string.IsNullOrWhiteSpace(file.OpenAI))
        {
            throw new ArgumentException("file reference is missing an 'openai' file id.", "file");
        }

        return file.OpenAI!;
    }

    private static OpenAIFileMetadata Read(JsonElement root)
    {
        var id = root.TryGetProperty("id", out var idElement)
            ? idElement.GetStringValue() ?? string.Empty
            : string.Empty;
        var filename =
            root.TryGetProperty("filename", out var filenameElement)
            && filenameElement.ValueKind == JsonValueKind.String
                ? filenameElement.GetStringValue()
                : null;
        var purpose =
            root.TryGetProperty("purpose", out var purposeElement)
            && purposeElement.ValueKind == JsonValueKind.String
                ? purposeElement.GetStringValue()
                : null;
        int? bytes =
            root.TryGetProperty("bytes", out var bytesElement)
            && bytesElement.TryGetInt32(out var size)
                ? size
                : null;
        var status =
            root.TryGetProperty("status", out var statusElement)
            && statusElement.ValueKind == JsonValueKind.String
                ? statusElement.GetStringValue()
                : null;
        DateTimeOffset? expires = null;
        if (
            root.TryGetProperty("expires_at", out var expiresElement)
            && expiresElement.ValueKind == JsonValueKind.Number
            && expiresElement.TryGetInt64(out var expiresAt)
            && expiresAt != 0
        )
        {
            expires = DateTimeOffset.FromUnixTimeSeconds(expiresAt);
        }

        return new OpenAIFileMetadata(
            id,
            filename,
            purpose,
            bytes,
            OpenAIJson.UnixSeconds(OpenAIJson.Unix(root, "created_at")),
            status,
            expires
        );
    }
}
