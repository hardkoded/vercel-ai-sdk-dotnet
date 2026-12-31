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
    private readonly double? _createdAt;
    private readonly double? _expiresAt;

    internal OpenAIFileMetadata(
        string id,
        string? filename,
        string? purpose,
        double? bytes,
        double? createdAt,
        string? status,
        double? expiresAt
    )
    {
        Id = id;
        Filename = filename;
        Purpose = purpose;
        Bytes = bytes;
        _createdAt = createdAt;
        CreatedAt = UnixTime.FromSeconds(createdAt);
        Status = status;
        _expiresAt = expiresAt;
        ExpiresAt = UnixTime.FromSeconds(expiresAt);
    }

    /// <summary>File id.</summary>
    public string Id { get; }

    /// <summary>File name.</summary>
    public string? Filename { get; }

    /// <summary>Upload purpose.</summary>
    public string? Purpose { get; }

    /// <summary>Size in bytes.</summary>
    public double? Bytes { get; }

    /// <summary>Creation time. Null when the response omits it or it is outside the <see cref="DateTimeOffset"/> range.</summary>
    public DateTimeOffset? CreatedAt { get; }

    /// <summary>Provider status.</summary>
    public string? Status { get; }

    /// <summary>Expiry time. Null when the upload has none or it is outside the <see cref="DateTimeOffset"/> range.</summary>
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

            if (Bytes is { } bytes)
            {
                inner["bytes"] = ProviderOptionsJson.Number(bytes);
            }

            if (_createdAt != null)
            {
                inner["createdAt"] = _createdAt;
            }

            if (Status != null)
            {
                inner["status"] = Status;
            }

            if (_expiresAt != null)
            {
                inner["expiresAt"] = _expiresAt;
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
    /// <exception cref="InvalidArgumentException">
    /// <c>providerOptions.openai</c> is not an object, or an option has the wrong type or is null.
    /// </exception>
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
        catch (Exception error)
        {
            // rejected before any request: release the caller's stream
            (call.Data.Data as UploadStream)?.Cancel(error);
            (call.Data.Data as Stream)?.Dispose();
            throw;
        }

        using var content = NewMultipartContent();
        // an empty name is sent as it is
        var fileName = call.Filename ?? "blob";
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
        var name = metadata.Filename ?? call.Filename;
        return new UploadFileModelResult(
            new ProviderFileReference(metadata.Id, "openai"),
            call.MediaType,
            string.IsNullOrEmpty(name) ? null : name,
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
            throw InvalidOptions(openAI, "expected an object");
        }

        string? purpose = null;
        if (openAI.TryGetProperty("purpose", out var purposeElement))
        {
            purpose =
                purposeElement.ValueKind == JsonValueKind.String
                    ? purposeElement.GetStringValue()
                    : throw InvalidOptions(openAI, "purpose must be a string");
        }

        double? expiresAfter = null;
        if (openAI.TryGetProperty("expiresAfter", out var expiresElement))
        {
            expiresAfter =
                expiresElement.ValueKind == JsonValueKind.Number
                && expiresElement.TryGetDouble(out var seconds)
                && !double.IsNaN(seconds)
                && !double.IsInfinity(seconds)
                    ? seconds
                    : throw InvalidOptions(openAI, "expiresAfter must be a number");
        }

        return (purpose, expiresAfter);
    }

    private static InvalidArgumentException InvalidOptions(JsonElement value, string reason) =>
        new("providerOptions", value, "invalid openai provider options: " + reason);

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
        using var content = NewMultipartContent();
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
        MultipartForm.UseUtf8Headers(content);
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
            // MultipartFormDataContent.Add rejects a blank name and a quote, which upstream sends
            MultipartForm.AddFile(
                content,
                configured,
                "file",
                MultipartForm.Utf8HeaderValue(fileName)
            );
            if (configured is StreamContent)
            {
                // upstream's streamed body escapes names with backslashes, not as FormData does
                configured.Headers.Remove("Content-Disposition");
                configured.Headers.TryAddWithoutValidation(
                    "Content-Disposition",
                    "form-data; name=\"file\"; filename=\""
                        + MultipartForm.Utf8HeaderValue(
                            PostMultipartStreamToApi.EscapeMultipartHeaderValue(fileName)
                        )
                        + "\""
                );
            }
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
        var response = await _provider
            .Http.SendBinaryAsync(
                HttpMethod.Post,
                ApiKeys.Combine(_provider.Options.BaseUrl, "files"),
                content,
                headers,
                cancellationToken,
                replayableBody
            )
            .ConfigureAwait(false);
        return Read(
            ResponseHandlers.ParseJsonResponse(
                Encoding.UTF8.GetString(response.Body),
                200,
                ApiKeys.Combine(_provider.Options.BaseUrl, "files").AbsoluteUri,
                response.Headers,
                OpenAIFilesApi.OpenAIFilesResponseSchema,
                response.RequestBodyValues?.Invoke()
            )
        );
    }

    /// <summary>Reads file metadata.</summary>
    /// <exception cref="InvalidArgumentException">The reference has no OpenAI file id.</exception>
    public async Task<OpenAIFileMetadata> GetMetadataAsync(
        OpenAIFileReference file,
        CancellationToken cancellationToken
    )
    {
        var id = RequireId(file);
        var response = await _provider
            .Http.SendJsonStringAsync(
                HttpMethod.Get,
                ApiKeys.Combine(_provider.Options.BaseUrl, "files/" + PathSegments.Encode(id)),
                null,
                await _provider
                    .CreateOpenAIHeadersAsync(null, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        return Read(Validate(response, OpenAIFilesApi.OpenAIFilesResponseSchema));
    }

    /// <summary>
    /// Downloads file content as a stream. The stream owns the response and releases it when disposed.
    /// The media type has parameters removed.
    /// </summary>
    /// <exception cref="InvalidArgumentException">The reference has no OpenAI file id.</exception>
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
    /// <exception cref="InvalidArgumentException">The reference has no OpenAI file id.</exception>
    public async Task<OpenAIFileDeleteResult> DeleteAsync(
        OpenAIFileReference file,
        CancellationToken cancellationToken
    )
    {
        var id = RequireId(file);
        var response = await _provider
            .Http.SendJsonStringAsync(
                HttpMethod.Delete,
                ApiKeys.Combine(_provider.Options.BaseUrl, "files/" + PathSegments.Encode(id)),
                null,
                await _provider
                    .CreateOpenAIHeadersAsync(null, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        var deleted = Validate(response, OpenAIFilesApi.OpenAIFileDeleteResponseSchema);
        return new OpenAIFileDeleteResult(
            new Dictionary<string, string> { ["openai"] = deleted.Id },
            deleted.Deleted
        );
    }

    /// <summary>Returns the OpenAI file id or throws when it is missing.</summary>
    /// <exception cref="InvalidArgumentException">The reference has no OpenAI file id.</exception>
    public static string RequireId(OpenAIFileReference file)
    {
        if (file == null || string.IsNullOrWhiteSpace(file.OpenAI))
        {
            throw new InvalidArgumentException(
                "file",
                file,
                "file reference is missing an 'openai' file id."
            );
        }

        return file.OpenAI!;
    }

    private static T Validate<T>(ProviderTextResponse response, Func<JsonElement, T> schema) =>
        ResponseHandlers.ParseJsonResponse(
            response.Body,
            response.StatusCode,
            response.Url,
            response.Headers,
            schema,
            response.RequestBodyValues?.Invoke()
        );

    private static OpenAIFileMetadata Read(OpenAIFilesResponse response) =>
        new(
            response.Id,
            response.Filename,
            response.Purpose,
            response.Bytes,
            response.CreatedAt,
            response.Status,
            response.ExpiresAt
        );
}
