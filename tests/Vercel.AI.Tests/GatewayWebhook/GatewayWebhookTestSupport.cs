// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Vercel.AI.Gateway;

namespace Vercel.AI.Tests.GatewayWebhook;

internal static class GatewayWebhookTestSupport
{
    public const string TestSecret = "whsec_test_signing_secret_1234567890";
    public const long NowSeconds = 1_791_324_000;

    public const string CompletedJob =
        """{"type":"batch.completed","data":{"jobId":"job_1","status":"completed"}}""";

    public static string SignPayload(
        byte[] body,
        string secret = TestSecret,
        long timestampSeconds = NowSeconds
    )
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var message = Encoding.UTF8.GetBytes($"{timestampSeconds}.").Concat(body).ToArray();
        var hex = Convert.ToHexString(hmac.ComputeHash(message)).ToLowerInvariant();
        return $"t={timestampSeconds},v1={hex}";
    }

    public static string SignPayload(
        string body,
        string secret = TestSecret,
        long timestampSeconds = NowSeconds
    ) => SignPayload(Encoding.UTF8.GetBytes(body), secret, timestampSeconds);

    public static HttpRequestMessage CreateRequest(HttpContent content, string? signature)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://example.com/api/batch-webhook?token=tok_123"
        )
        {
            Content = content,
        };
        if (signature != null)
        {
            request.Headers.TryAddWithoutValidation("x-ai-gateway-signature", signature);
        }

        return request;
    }

    public static HttpRequestMessage CreateSignedRequest(
        string body,
        string secret = TestSecret,
        long timestampSeconds = NowSeconds
    ) =>
        CreateRequest(
            new StringContent(body, Encoding.UTF8, "application/json"),
            SignPayload(body, secret, timestampSeconds)
        );

    public static HttpRequest CreateSignedAspNetRequest(string body)
    {
        var bytes = Encoding.UTF8.GetBytes(body);
        var request = new DefaultHttpContext().Request;
        request.Headers["x-ai-gateway-signature"] = SignPayload(bytes);
        request.Body = new MemoryStream(bytes);
        request.ContentLength = bytes.Length;
        return request;
    }

    public static VerifyGatewayWebhookOptions Options(
        HttpRequestMessage? request,
        string secret = TestSecret
    ) =>
        new()
        {
            Request = request,
            Secret = secret,
            Now = () => DateTimeOffset.FromUnixTimeSeconds(NowSeconds),
        };

    public static Task<GatewayWebhookEvent> Verify(
        HttpRequestMessage request,
        string secret = TestSecret
    ) => Gateway.GatewayWebhook.VerifyGatewayWebhookAsync(Options(request, secret));

    public static void AssertPayload(string payload, GatewayWebhookEvent webhookEvent) =>
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(payload),
                JsonNode.Parse(webhookEvent.Raw.GetRawText())
            ),
            webhookEvent.Raw.GetRawText()
        );

    public static async Task ExpectVerificationError(
        Task<GatewayWebhookEvent> task,
        int expectedStatus,
        string expectedMessagePattern
    )
    {
        var error = await Assert.ThrowsAsync<GatewayWebhookVerificationError>(() => task);
        Assert.True(GatewayWebhookVerificationError.IsInstance(error));
        Assert.True(GatewayError.IsInstance(error));
        Assert.Equal(expectedStatus, error.StatusCode);
        Assert.False(error.IsRetryable);
        Assert.Matches(expectedMessagePattern, error.Message);
    }
}

/// <summary>A forward-only upload that records whether it was closed.</summary>
internal sealed class ForwardOnlyStream(byte[] bytes) : Stream
{
    private readonly MemoryStream _inner = new(bytes);

    public bool Closed { get; private set; }

    public override bool CanRead => true;

    public override bool CanSeek => false;

    public override bool CanWrite => false;

    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override int Read(byte[] buffer, int offset, int count) =>
        _inner.Read(buffer, offset, Math.Min(count, 600));

    public override void Flush() { }

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
        Closed = true;
        base.Dispose(disposing);
    }
}

/// <summary>A content that only serializes itself, like <c>JsonContent</c>: <c>ReadAsStreamAsync</c> buffers all of it.</summary>
internal sealed class SelfSerializingContent(Stream source) : HttpContent
{
    protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context)
    {
        using (source)
        {
            await source.CopyToAsync(stream);
        }
    }

    protected override bool TryComputeLength(out long length)
    {
        length = 0;
        return false;
    }

    protected override void Dispose(bool disposing)
    {
        source.Dispose();
        base.Dispose(disposing);
    }
}
