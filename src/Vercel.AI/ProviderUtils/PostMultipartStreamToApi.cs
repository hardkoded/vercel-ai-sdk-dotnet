// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Vercel.AI.Util;

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// A part of a streaming multipart/form-data request body. Maps to <c>MultipartStreamPart</c>. Parts are emitted in array order,
/// which providers may depend on (xAI requires expiry fields to precede the file part).
/// </summary>
public abstract class MultipartStreamPart
{
    /// <summary>Creates a part.</summary>
    protected MultipartStreamPart(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>The form field name.</summary>
    public string Name { get; }
}

/// <summary>A text field. Maps to <c>{ type: 'field' }</c>.</summary>
public sealed class MultipartStreamFieldPart : MultipartStreamPart
{
    /// <summary>Creates a field.</summary>
    public MultipartStreamFieldPart(string name, string value)
        : base(name)
    {
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>The field value.</summary>
    public string Value { get; }
}

/// <summary>A file. Maps to <c>{ type: 'file' }</c>. The content is a <see cref="System.IO.Stream"/> or a byte array.</summary>
public sealed class MultipartStreamFilePart : MultipartStreamPart
{
    /// <summary>Creates a file part from a stream. The part takes ownership of it.</summary>
    public MultipartStreamFilePart(
        string name,
        Stream content,
        string? filename = null,
        string? mediaType = null
    )
        : base(name)
    {
        Stream = content ?? throw new ArgumentNullException(nameof(content));
        Filename = filename;
        MediaType = mediaType;
    }

    /// <summary>Creates a file part from bytes.</summary>
    public MultipartStreamFilePart(
        string name,
        byte[] content,
        string? filename = null,
        string? mediaType = null
    )
        : base(name)
    {
        Bytes = content ?? throw new ArgumentNullException(nameof(content));
        Filename = filename;
        MediaType = mediaType;
    }

    /// <summary>The file name. <c>blob</c> is sent when it is <c>null</c>.</summary>
    public string? Filename { get; }

    /// <summary>The media type. <c>application/octet-stream</c> is sent when it is <c>null</c>.</summary>
    public string? MediaType { get; }

    /// <summary>The content, when it is a stream.</summary>
    public Stream? Stream { get; }

    /// <summary>The content, when it is bytes.</summary>
    public byte[]? Bytes { get; }
}

/// <summary>Sends a streaming multipart/form-data request. Maps to <c>postMultipartStreamToApi</c>.</summary>
public static class PostMultipartStreamToApi
{
    /// <summary>
    /// POSTs a multipart/form-data body as a request stream, so file parts backed by a <see cref="Stream"/> are sent without buffering
    /// the full file in memory. Callers with fully buffered payloads can keep using <see cref="PostToApi.PostFormDataToApiAsync{TResult}"/>.
    /// After a failed or abandoned request every source stream is released.
    /// </summary>
    public static async Task<TResult> PostMultipartStreamToApiAsync<TResult>(
        string url,
        IReadOnlyList<MultipartStreamPart> parts,
        ResponseHandler<TResult> successfulResponseHandler,
        ResponseHandler<Exception> failedResponseHandler,
        IReadOnlyDictionary<string, string?>? headers = null,
        CancellationToken abortSignal = default,
        FetchFunction? fetch = null
    )
    {
        if (parts is null)
        {
            throw new ArgumentNullException(nameof(parts));
        }

        var boundary = "ai-sdk-multipart-" + IdGenerator.Create()();

        // Stream contents cannot be replayed for error reporting: expose part names, field values, and file placeholders only.
        var requestBodyValues = new Dictionary<string, object?>();
        foreach (var part in parts)
        {
            requestBodyValues[part.Name] = part switch
            {
                MultipartStreamFieldPart field => field.Value,
                MultipartStreamFilePart file => "<file:" + (file.Filename ?? file.Name) + ">",
                _ => null,
            };
        }

        using var body = new MultipartBody(parts, boundary);
        try
        {
            var merged = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in headers ?? new Dictionary<string, string?>())
            {
                merged[header.Key] = header.Value;
            }

            merged["Content-Type"] = "multipart/form-data; boundary=" + boundary;
            var response = await (fetch ?? FetchFunctions.GetOriginalFetch())(
                url,
                new FetchRequestInit
                {
                    Method = "POST",
                    Headers = ApiCall.WithUserAgent(merged),
                    Body = body,
                    Signal = abortSignal,
                }
            )
                .ConfigureAwait(false);
            return await ApiCall
                .ProcessResponseAsync(
                    response,
                    url,
                    requestBodyValues,
                    successfulResponseHandler,
                    failedResponseHandler,
                    abortSignal
                )
                .ConfigureAwait(false);
        }
        catch (Exception error)
        {
            // Fetch implementations do not reliably release streaming request bodies on rejection or abort:
            // release every source part deterministically.
            body.Release();
            var handled = ApiCall.Handle(error, url, requestBodyValues);
            if (ReferenceEquals(handled, error))
            {
                throw;
            }

            throw handled;
        }
    }

    /// <summary>Maps to <c>createMultipartBody</c>: the request content and its <c>dispose</c>.</summary>
    private sealed class MultipartBody : HttpContent
    {
        private readonly IReadOnlyList<MultipartStreamPart> _parts;
        private readonly string _boundary;
        private readonly CancellationTokenSource _released = new();
        private readonly HashSet<Stream> _entered = [];
        private readonly object _gate = new();
        private bool _isReleased;

        public MultipartBody(IReadOnlyList<MultipartStreamPart> parts, string boundary)
        {
            _parts = parts;
            _boundary = boundary;
            // the content carries its own type: a provider's fetch does not move the request header onto it
            Headers.ContentType = MediaTypeHeaderValue.Parse(
                "multipart/form-data; boundary=" + boundary
            );
        }

        /// <summary>
        /// Cancels the pending read of the active stream and disposes every source stream that is not finished. Safe to call more than once.
        /// </summary>
        public void Release()
        {
            Stream[] unfinished;
            lock (_gate)
            {
                if (_isReleased)
                {
                    return;
                }

                _isReleased = true;
                try
                {
                    _released.Cancel();
                }
                catch (ObjectDisposedException)
                {
                    // the transport already disposed the request content: nothing is left to cancel
                }

                unfinished = _parts
                    .OfType<MultipartStreamFilePart>()
                    .Where(part => part.Stream is not null)
                    .Select(part => part.Stream!)
                    .ToArray();
            }

            foreach (var stream in unfinished)
            {
                try
                {
                    stream.Dispose();
                }
                catch (Exception) { }
            }
        }

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }

        protected override async Task SerializeToStreamAsync(
            Stream stream,
            TransportContext? context
        )
        {
            await WriteAsync(stream, default).ConfigureAwait(false);
        }

#if NET
        protected override async Task SerializeToStreamAsync(
            Stream stream,
            TransportContext? context,
            CancellationToken cancellationToken
        )
        {
            await WriteAsync(stream, cancellationToken).ConfigureAwait(false);
        }
#endif

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _released.Dispose();
            }

            base.Dispose(disposing);
        }

        private async Task WriteAsync(Stream output, CancellationToken cancellationToken)
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                _released.Token
            );
            var token = linked.Token;
            foreach (var part in _parts)
            {
                if (_isReleased)
                {
                    return;
                }

                var disposition =
                    "--"
                    + _boundary
                    + "\r\nContent-Disposition: form-data; name=\""
                    + EscapeMultipartHeaderValue(part.Name)
                    + "\"";
                if (part is MultipartStreamFieldPart field)
                {
                    await WriteTextAsync(
                            output,
                            disposition + "\r\n\r\n" + field.Value + "\r\n",
                            token
                        )
                        .ConfigureAwait(false);
                    continue;
                }

                var file = (MultipartStreamFilePart)part;

                // A filename parameter is always emitted: without it, multipart parsers treat the part as a scalar field.
                var filenameParameter =
                    "; filename=\"" + EscapeMultipartHeaderValue(file.Filename ?? "blob") + "\"";
                var mediaType = (file.MediaType ?? "application/octet-stream")
                    .Replace("\r", string.Empty)
                    .Replace("\n", string.Empty);
                await WriteTextAsync(
                        output,
                        disposition
                            + filenameParameter
                            + "\r\nContent-Type: "
                            + mediaType
                            + "\r\n\r\n",
                        token
                    )
                    .ConfigureAwait(false);

                if (file.Bytes is { } bytes)
                {
                    await output.WriteAsync(bytes, 0, bytes.Length, token).ConfigureAwait(false);
                }
                else
                {
                    var source = file.Stream!;
                    lock (_gate)
                    {
                        _entered.Add(source);
                    }

                    var buffer = new byte[81920];
                    int read;
                    while (
                        (
                            read = await source
                                .ReadAsync(buffer, 0, buffer.Length, token)
                                .ConfigureAwait(false)
                        ) > 0
                    )
                    {
                        await output.WriteAsync(buffer, 0, read, token).ConfigureAwait(false);
                    }
                }

                await WriteTextAsync(output, "\r\n", token).ConfigureAwait(false);
            }

            await WriteTextAsync(output, "--" + _boundary + "--\r\n", token).ConfigureAwait(false);
        }

        private static Task WriteTextAsync(Stream output, string text, CancellationToken token)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            return output.WriteAsync(bytes, 0, bytes.Length, token);
        }

        // Header parameter values must not smuggle CR/LF or break the quoted-string.
        private static string EscapeMultipartHeaderValue(string value)
        {
            return value
                .Replace("\r", string.Empty)
                .Replace("\n", string.Empty)
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"");
        }
    }
}
