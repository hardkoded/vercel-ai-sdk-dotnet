// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using static Vercel.AI.Tests.GatewayWebhook.GatewayWebhookTestSupport;

namespace Vercel.AI.Tests.GatewayWebhook;

public sealed class VerifyGatewayWebhookTests
{
    private const string Commit = "b76cfed5f7b2359e2d6d869ee4fc8fd60da640bd";

    private const string Prefix =
        "packages/gateway/src/gateway-webhook.test.ts::verifyGatewayWebhook::";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Prefix + "verifies and parses a batch.completed webhook event",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Verifies_and_parses_a_batch_completed_webhook_event(bool aspNetCore)
    {
        const string payload = """
            {"type":"batch.completed","createdAt":"2026-10-06T18:00:00.000Z","data":{"jobId":"job_01JABC","status":"completed","modelId":"anthropic/claude-haiku-4.5","createdAt":1791320400000,"completedAt":1791324000000}}
            """;
        var options = Options(null);
        if (aspNetCore)
        {
            options.HttpRequest = CreateSignedAspNetRequest(payload);
            options.HttpRequest.Headers["x-ai-gateway-idempotency-key"] = "job_01JABC-completed";
        }
        else
        {
            options.Request = CreateSignedRequest(payload);
            options.Request.Headers.Add("x-ai-gateway-idempotency-key", "job_01JABC-completed");
        }

        var webhookEvent = await Gateway.GatewayWebhook.VerifyGatewayWebhookAsync(options);

        AssertPayload(payload, webhookEvent);
        Assert.Equal("anthropic/claude-haiku-4.5", webhookEvent.Data.ModelId);
        Assert.Equal(1791320400000, webhookEvent.Data.CreatedAt);
        Assert.Equal(1791324000000, webhookEvent.Data.CompletedAt);
        Assert.Equal("2026-10-06T18:00:00.000Z", webhookEvent.CreatedAt);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "verifies and parses batch.failed and batch.cancelled events",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Verifies_and_parses_batch_failed_and_batch_cancelled_events()
    {
        const string failedPayload = """
            {"type":"batch.failed","createdAt":"2026-10-06T18:00:00.000Z","data":{"jobId":"job_01JFAIL","status":"failed","modelId":"openai/gpt-5-mini","error":{"message":"Upstream batch expired","code":"batch_expired"}}}
            """;
        const string cancelledPayload = """
            {"type":"batch.cancelled","data":{"jobId":"job_01JCANCEL","status":"cancelled"}}
            """;

        var failed = await Verify(CreateSignedRequest(failedPayload));
        AssertPayload(failedPayload, failed);
        Assert.Equal("Upstream batch expired", failed.Data.Error!.Message);
        Assert.Equal("batch_expired", failed.Data.Error.Code);
        AssertPayload(cancelledPayload, await Verify(CreateSignedRequest(cancelledPayload)));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "verifies and parses video generation webhook events",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Verifies_and_parses_video_generation_webhook_events()
    {
        const string payload = """
            {"type":"video.generation.completed","data":{"jobId":"job_01M0BR9PFAW07NGK9813RGPJJ2","modelId":"alibaba/wan-v2.6-t2v","status":"completed","createdAt":1787100977641,"completedAt":1787101050089}}
            """;

        var webhookEvent = await Verify(CreateSignedRequest(payload));
        AssertPayload(payload, webhookEvent);
        Assert.Equal("alibaba/wan-v2.6-t2v", webhookEvent.Data.ModelId);
        Assert.Equal(1787101050089, webhookEvent.Data.CompletedAt);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "allows future unknown event types with a valid envelope",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Allows_future_unknown_event_types_with_a_valid_envelope()
    {
        const string payload = """
            {"type":"image.generation.completed","createdAt":"2026-10-06T18:00:00.000Z","data":{"jobId":"job_future_1","status":"completed","extraField":true}}
            """;

        AssertPayload(payload, await Verify(CreateSignedRequest(payload)));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "handles non-ASCII UTF-8 bytes in the raw body",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Handles_non_ASCII_UTF_8_bytes_in_the_raw_body()
    {
        const string payload = """
            {"type":"batch.failed","data":{"jobId":"job_utf8","status":"failed","error":{"message":"Échec du lot 🚀 — 日本語"}}}
            """;

        AssertPayload(payload, await Verify(CreateSignedRequest(payload)));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "accepts uppercase hex digests, whitespace, unknown header keys, and multiple v1 signatures",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Accepts_uppercase_hex_digests_whitespace_unknown_header_keys_and_multiple_v1_signatures()
    {
        const string payload = """
            {"type":"batch.completed","data":{"jobId":"job_rot","status":"completed"}}
            """;
        var validDigest = SignPayload(payload).Split("v1=")[1].ToUpperInvariant();
        var otherDigest = new string('0', 64);
        var request = CreateRequest(
            new StringContent(payload),
            $"t={NowSeconds}, v1={otherDigest}, v1={validDigest}, v2=ignored"
        );

        AssertPayload(payload, await Verify(request));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts null for optional fields on known event types",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Accepts_null_for_optional_fields_on_known_event_types()
    {
        const string payload = """
            {"type":"batch.failed","createdAt":null,"data":{"jobId":"job_nulls","status":"failed","modelId":null,"createdAt":null,"completedAt":null,"error":null}}
            """;

        AssertPayload(payload, await Verify(CreateSignedRequest(payload)));
    }
}
