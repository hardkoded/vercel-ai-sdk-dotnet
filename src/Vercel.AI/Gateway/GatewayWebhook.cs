// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;
#if NET
using Microsoft.AspNetCore.Http;
#endif

namespace Vercel.AI.Gateway;

/// <summary>Error details of a failed AI Gateway webhook event. Maps to <c>GatewayWebhookError</c>.</summary>
public sealed class GatewayWebhookError
{
    internal GatewayWebhookError(JsonElement raw) => Raw = raw;

    /// <summary>The whole JSON object, including fields this type does not name.</summary>
    public JsonElement Raw { get; }

    /// <summary>Error message.</summary>
    public string Message => WebhookJson.String(Raw, "message") ?? string.Empty;

    /// <summary>Error type.</summary>
    public string? Type => WebhookJson.String(Raw, "type");

    /// <summary>Error code.</summary>
    public string? Code => WebhookJson.String(Raw, "code");
}

/// <summary>Job fields of an AI Gateway webhook event. Maps to <c>GatewayAsyncJobWebhookDataBase</c>.</summary>
public sealed class GatewayAsyncJobWebhookDataBase
{
    internal GatewayAsyncJobWebhookDataBase(JsonElement raw) => Raw = raw;

    /// <summary>The whole JSON object, including fields this type does not name. <see cref="JsonValueKind.Undefined"/> when the event has no <c>data</c>.</summary>
    public JsonElement Raw { get; }

    /// <summary>Job id.</summary>
    public string JobId => WebhookJson.String(Raw, "jobId") ?? string.Empty;

    /// <summary>Terminal job status: <c>completed</c>, <c>failed</c>, or <c>cancelled</c>.</summary>
    public string Status => WebhookJson.String(Raw, "status") ?? string.Empty;

    /// <summary>Model id.</summary>
    public string? ModelId => WebhookJson.String(Raw, "modelId");

    /// <summary>Creation time in Unix milliseconds.</summary>
    public long? CreatedAt => WebhookJson.Int64(Raw, "createdAt");

    /// <summary>Completion time in Unix milliseconds.</summary>
    public long? CompletedAt => WebhookJson.Int64(Raw, "completedAt");

    /// <summary>Failure details of a <c>failed</c> job.</summary>
    public GatewayWebhookError? Error =>
        WebhookJson.Property(Raw, "error") is { ValueKind: JsonValueKind.Object } error
            ? new GatewayWebhookError(error)
            : null;
}

/// <summary>
/// Verified AI Gateway webhook event. Maps to <c>GatewayWebhookEvent</c>. A batch event is a
/// <see cref="GatewayBatchWebhookEvent"/> and a video event is a <see cref="GatewayVideoWebhookEvent"/>.
/// An event type this version does not know is a plain <see cref="GatewayWebhookEvent"/>.
/// </summary>
/// <remarks>The payload shape is not validated: a missing string is empty and a missing optional field is null.</remarks>
public class GatewayWebhookEvent
{
    internal GatewayWebhookEvent(JsonElement raw) => Raw = raw;

    /// <summary>The whole verified JSON payload.</summary>
    public JsonElement Raw { get; }

    /// <summary>Event type, such as <c>batch.completed</c>.</summary>
    public string Type => WebhookJson.String(Raw, "type") ?? string.Empty;

    /// <summary>Event creation time as sent by the Gateway.</summary>
    public string? CreatedAt => WebhookJson.String(Raw, "createdAt");

    /// <summary>Job the event is about.</summary>
    public GatewayAsyncJobWebhookDataBase Data => new(WebhookJson.Property(Raw, "data"));
}

/// <summary>Terminal webhook event of a batch job. Maps to <c>GatewayBatchWebhookEvent</c>.</summary>
public sealed class GatewayBatchWebhookEvent : GatewayWebhookEvent
{
    internal GatewayBatchWebhookEvent(JsonElement raw)
        : base(raw) { }
}

/// <summary>Terminal webhook event of an asynchronous video job. Maps to <c>GatewayVideoWebhookEvent</c>.</summary>
public sealed class GatewayVideoWebhookEvent : GatewayWebhookEvent
{
    internal GatewayVideoWebhookEvent(JsonElement raw)
        : base(raw) { }
}

/// <summary>Options of <c>GatewayWebhook.VerifyGatewayWebhookAsync</c>. Maps to <c>VerifyGatewayWebhookOptions</c>.</summary>
public sealed class VerifyGatewayWebhookOptions
{
    /// <summary>
    /// Incoming webhook request. Its raw body is read once, with a size limit. Set this or, in ASP.NET Core,
    /// <c>HttpRequest</c>.
    /// </summary>
    public HttpRequestMessage? Request { get; set; }

#if NET
    /// <summary>
    /// Incoming ASP.NET Core request, on <c>net10.0</c> only. Its raw body is read once, with a size limit. Do not
    /// bind the body to a parameter before you verify it. Set this or <see cref="Request"/>.
    /// </summary>
    public HttpRequest? HttpRequest { get; set; }
#endif

    /// <summary>
    /// Signing secret returned when the asynchronous job started
    /// (<see cref="GatewayAsyncJobMetadata.WebhookSigningSecret"/>).
    /// </summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>
    /// Allowed difference in seconds between the signature timestamp and now, in either direction.
    /// <see cref="double.PositiveInfinity"/> disables the check. The default is 300.
    /// </summary>
    public double MaxAgeSeconds { get; set; } = 5 * 60;

    /// <summary>Maximum raw body size in bytes. The default is 64 KiB.</summary>
    public long MaxBodyBytes { get; set; } = 64 * 1024;

    // Test seam for the signature age check.
    internal Func<DateTimeOffset>? Now { get; set; }
}

/// <summary>Verifies AI Gateway webhook deliveries. Maps to <c>gateway-webhook.ts</c>.</summary>
public static class GatewayWebhook
{
    private const string SignatureHeaderName = "x-ai-gateway-signature";

    private const long MaxSafeInteger = 9007199254740991;

    /// <summary>
    /// Checks the <c>x-ai-gateway-signature</c> header (<c>t=&lt;unix seconds&gt;,v1=&lt;hex&gt;</c>) against a
    /// size-bounded raw request body with HMAC-SHA256, enforces the timestamp tolerance, and parses the payload.
    /// Maps to <c>verifyGatewayWebhook</c>.
    /// </summary>
    /// <exception cref="GatewayWebhookVerificationError">
    /// Verification failed. <see cref="GatewayError.StatusCode"/> is 401 for a signature or timestamp failure, 413 for
    /// an oversized body, and 400 for a body that was already read or is malformed. A consumed forward-only body
    /// without <c>Content-Length</c> reads as empty, so it fails with 401.
    /// </exception>
    /// <exception cref="InvalidArgumentError">An option is invalid.</exception>
    public static async Task<GatewayWebhookEvent> VerifyGatewayWebhookAsync(
        VerifyGatewayWebhookOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var maxAgeSeconds = options.MaxAgeSeconds;
        var maxBodyBytes = options.MaxBodyBytes;
        if (double.IsNaN(maxAgeSeconds) || maxAgeSeconds < 0)
        {
            throw new InvalidArgumentError(
                "maxAgeSeconds",
                maxAgeSeconds,
                "maxAgeSeconds must be a non-negative number."
            );
        }

        if (maxBodyBytes <= 0)
        {
            throw new InvalidArgumentError(
                "maxBodyBytes",
                maxBodyBytes,
                "maxBodyBytes must be a positive finite number."
            );
        }

        var request = IncomingRequest.From(options);

        if (string.IsNullOrEmpty(options.Secret))
        {
            throw new GatewayWebhookVerificationError(
                "Webhook signing secret must be a non-empty string."
            );
        }

        var signatureHeader = request.Signature;
        if (string.IsNullOrWhiteSpace(signatureHeader))
        {
            throw new GatewayWebhookVerificationError($"Missing {SignatureHeaderName} header.");
        }

        var (timestampRaw, timestamp, digests) = ParseSignatureHeader(signatureHeader!);

        if (request.ContentLength > maxBodyBytes)
        {
            throw TooLarge(maxBodyBytes);
        }

        var rawBodyBytes = await ReadBodyBytesWithLimitAsync(
                request,
                maxBodyBytes,
                cancellationToken
            )
            .ConfigureAwait(false);

        if (!VerifyHmacSignature(options.Secret, timestampRaw, rawBodyBytes, digests))
        {
            throw new GatewayWebhookVerificationError("Invalid webhook signature.");
        }

        var now = options.Now?.Invoke() ?? DateTimeOffset.UtcNow;
        if (Math.Abs(now.ToUnixTimeMilliseconds() / 1000.0 - timestamp) > maxAgeSeconds)
        {
            throw new GatewayWebhookVerificationError(
                "Webhook signature timestamp is outside the allowed tolerance."
            );
        }

        string rawBodyText;
        try
        {
            rawBodyText = new UTF8Encoding(false, true).GetString(rawBodyBytes);
        }
        catch (DecoderFallbackException error)
        {
            throw new GatewayWebhookVerificationError(
                "Webhook request body is not valid UTF-8.",
                400,
                error
            );
        }

        // TextDecoder drops a byte order mark.
        if (rawBodyText.Length > 0 && rawBodyText[0] == '\uFEFF')
        {
            rawBodyText = rawBodyText.Substring(1);
        }

        var parsed = JsonParsing.SafeParse(rawBodyText);
        if (!parsed.Success)
        {
            throw new GatewayWebhookVerificationError(
                "Webhook request body is not valid JSON.",
                400,
                parsed.Error
            );
        }

        return ToEvent(parsed.Value!.Value);
    }

    private static GatewayWebhookEvent ToEvent(JsonElement value) =>
        WebhookJson.String(value, "type") switch
        {
            "batch.completed" or "batch.failed" or "batch.cancelled" =>
                new GatewayBatchWebhookEvent(value),
            "video.generation.completed"
            or "video.generation.failed"
            or "video.generation.cancelled" => new GatewayVideoWebhookEvent(value),
            _ => new GatewayWebhookEvent(value),
        };

    private static GatewayWebhookVerificationError InvalidHeader() =>
        new($"Invalid {SignatureHeaderName} header format.");

    private static GatewayWebhookVerificationError TooLarge(long maxBytes) =>
        new(
            string.Format(
                CultureInfo.InvariantCulture,
                "Webhook request body exceeds maximum size of {0} bytes.",
                maxBytes
            ),
            413
        );

    private static (string TimestampRaw, long Timestamp, List<byte[]> Digests) ParseSignatureHeader(
        string header
    )
    {
        string? timestampRaw = null;
        long timestamp = 0;
        var digests = new List<byte[]>();

        foreach (var part in header.Split(','))
        {
            var trimmed = part.Trim();
            var eqIndex = trimmed.IndexOf('=');
            if (eqIndex <= 0)
            {
                throw InvalidHeader();
            }

            var key = trimmed.Substring(0, eqIndex).Trim();
            var value = trimmed.Substring(eqIndex + 1).Trim();

            if (key == "t")
            {
                // NumberStyles.None accepts ASCII digits only.
                if (
                    timestampRaw != null
                    || !long.TryParse(
                        value,
                        NumberStyles.None,
                        CultureInfo.InvariantCulture,
                        out timestamp
                    )
                    || timestamp > MaxSafeInteger
                )
                {
                    throw InvalidHeader();
                }

                timestampRaw = value;
            }
            else if (key == "v1" && value.Length == 64 && value.All(Uri.IsHexDigit))
            {
                digests.Add(DecodeHex(value));
            }
        }

        if (timestampRaw == null || digests.Count == 0)
        {
            throw InvalidHeader();
        }

        return (timestampRaw, timestamp, digests);
    }

    private static byte[] DecodeHex(string hex)
    {
        var bytes = new byte[hex.Length / 2];
        for (var i = 0; i < bytes.Length; i++)
        {
            bytes[i] = byte.Parse(
                hex.Substring(i * 2, 2),
                NumberStyles.AllowHexSpecifier,
                CultureInfo.InvariantCulture
            );
        }

        return bytes;
    }

    private static async Task<byte[]> ReadBodyBytesWithLimitAsync(
        IncomingRequest request,
        long maxBytes,
        CancellationToken cancellationToken
    )
    {
        var body = await request.OpenBodyAsync(maxBytes, cancellationToken).ConfigureAwait(false);
        if (body == null)
        {
            return [];
        }

        if (body.CanSeek && body.Position != 0)
        {
            throw AlreadyRead();
        }

        using var result = new MemoryStream();
        var buffer = new byte[8192];
        while (true)
        {
            var read = await body.ReadAsync(buffer, 0, buffer.Length, cancellationToken)
                .ConfigureAwait(false);
            if (read == 0)
            {
                break;
            }

            if (result.Length + read > maxBytes)
            {
                throw TooLarge(maxBytes);
            }

            result.Write(buffer, 0, read);
        }

        // A consumed forward-only stream reads as empty although the request declared a body.
        if (result.Length == 0 && request.ContentLength > 0)
        {
            throw AlreadyRead();
        }

        return result.ToArray();
    }

    private static GatewayWebhookVerificationError AlreadyRead() =>
        new("Webhook request body has already been read.", 400);

    private static bool VerifyHmacSignature(
        string secret,
        string timestampRaw,
        byte[] rawBodyBytes,
        List<byte[]> digests
    )
    {
        var prefix = Encoding.UTF8.GetBytes(timestampRaw + ".");
        var message = new byte[prefix.Length + rawBodyBytes.Length];
        Buffer.BlockCopy(prefix, 0, message, 0, prefix.Length);
        Buffer.BlockCopy(rawBodyBytes, 0, message, prefix.Length, rawBodyBytes.Length);

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var expected = hmac.ComputeHash(message);

        return digests.Any(digest => FixedTimeEquals(expected, digest));
    }

    private static bool FixedTimeEquals(byte[] left, byte[] right)
    {
#if NET
        return CryptographicOperations.FixedTimeEquals(left, right);
#else
        var difference = left.Length ^ right.Length;
        for (var i = 0; i < left.Length && i < right.Length; i++)
        {
            difference |= left[i] ^ right[i];
        }

        return difference == 0;
#endif
    }

    // The two request types the options accept, seen as the parts of a web `Request` that verification reads.
    private sealed class IncomingRequest
    {
        private readonly Func<long, CancellationToken, Task<Stream?>> _openBody;

        private IncomingRequest(
            string? signature,
            long? contentLength,
            Func<long, CancellationToken, Task<Stream?>> openBody
        )
        {
            Signature = signature;
            ContentLength = contentLength;
            _openBody = openBody;
        }

        public string? Signature { get; }

        public long? ContentLength { get; }

        public static IncomingRequest From(VerifyGatewayWebhookOptions options)
        {
            var message = options.Request;
#if NET
            var http = options.HttpRequest;
            if (http != null && message == null)
            {
                var values = http.Headers[SignatureHeaderName];
                return new IncomingRequest(
                    values.Count == 0 ? null : string.Join(", ", values.ToArray()),
                    http.ContentLength,
                    (_, _) => Task.FromResult<Stream?>(http.Body)
                );
            }

            if (http != null)
            {
                throw new InvalidArgumentError(
                    "request",
                    null,
                    "Set either Request or HttpRequest, not both."
                );
            }
#endif
            if (message == null)
            {
                throw new InvalidArgumentError("request", null, "A request is required.");
            }

            return new IncomingRequest(
                message.Headers.TryGetValues(SignatureHeaderName, out var header)
                    ? string.Join(", ", header)
                    : null,
                message.Content?.Headers.ContentLength,
                (maxBytes, cancellationToken) =>
                    OpenMessageBodyAsync(message.Content, maxBytes, cancellationToken)
            );
        }

        public Task<Stream?> OpenBodyAsync(long maxBytes, CancellationToken cancellationToken) =>
            _openBody(maxBytes, cancellationToken);

        // `ReadAsStreamAsync` buffers a content that only serializes itself, so buffer it under the limit first.
        private static async Task<Stream?> OpenMessageBodyAsync(
            HttpContent? content,
            long maxBytes,
            CancellationToken cancellationToken
        )
        {
            if (content == null)
            {
                return null;
            }

            try
            {
                await CancellableReads
                    .LoadIntoBufferAsync(
                        content,
                        Math.Min(maxBytes, int.MaxValue),
                        cancellationToken
                    )
                    .ConfigureAwait(false);

                return await CancellableReads
                    .ReadAsStreamAsync(content, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (HttpRequestException error) when (IsBufferLimit(error))
            {
                // Closes the upload, as upstream cancels its reader.
                content.Dispose();
                throw TooLarge(maxBytes);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                content.Dispose();
                throw;
            }
        }

        private static bool IsBufferLimit(HttpRequestException error) =>
#if NET
            error.HttpRequestError == HttpRequestError.ConfigurationLimitExceeded;
#else
            // An I/O failure is wrapped with its cause. The size limit has none.
            error.InnerException == null;
#endif
    }
}

// Reads fields of a payload whose shape was not validated.
internal static class WebhookJson
{
    public static JsonElement Property(JsonElement value, string name)
    {
        JsonElement found = default;
        if (value.ValueKind != JsonValueKind.Object)
        {
            return found;
        }

        // Not TryGetProperty: it throws on a member name with a lone surrogate escape. The last duplicate wins.
        foreach (var property in value.EnumerateObject())
        {
            try
            {
                if (property.NameEquals(name))
                {
                    found = property.Value;
                }
            }
            catch (InvalidOperationException)
            {
                // Such a name is never one of the ASCII names asked for.
            }
        }

        return found;
    }

    public static string? String(JsonElement value, string name) =>
        Property(value, name) is { ValueKind: JsonValueKind.String } property
            ? JsonStrings.GetStringValue(property)
            : null;

    public static long? Int64(JsonElement value, string name) =>
        Property(value, name) is { ValueKind: JsonValueKind.Number } property
        && property.TryGetInt64(out var number)
            ? number
            : null;
}
