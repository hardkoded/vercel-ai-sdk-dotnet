// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using static Vercel.AI.Tests.GatewayWebhook.GatewayWebhookTestSupport;

namespace Vercel.AI.Tests.GatewayWebhook;

/// <summary>Runtime form of the <c>gateway-webhook.test-d.ts</c> checks.</summary>
public sealed class VerifyGatewayWebhookTypesTests
{
    private const string Commit = "b76cfed5f7b2359e2d6d869ee4fc8fd60da640bd";

    private const string Prefix =
        "packages/gateway/src/gateway-webhook.test-d.ts::verifyGatewayWebhook types::";

    [Fact]
    [UpstreamTest(
        Prefix + "accepts request and secret options and returns GatewayWebhookEvent",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Accepts_request_and_secret_options_and_returns_GatewayWebhookEvent()
    {
        // This only has to compile and keep the signature.
        Func<VerifyGatewayWebhookOptions, CancellationToken, Task<GatewayWebhookEvent>> verify =
            Gateway.GatewayWebhook.VerifyGatewayWebhookAsync;

        Assert.NotNull(verify);
    }

    [Theory]
    [InlineData("batch.completed", "completed", typeof(GatewayBatchWebhookEvent))]
    [InlineData("batch.failed", "failed", typeof(GatewayBatchWebhookEvent))]
    [InlineData("video.generation.completed", "completed", typeof(GatewayVideoWebhookEvent))]
    [InlineData("video.generation.failed", "failed", typeof(GatewayVideoWebhookEvent))]
    [UpstreamTest(
        Prefix + "narrows batch and video webhook events by type",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Narrows_batch_and_video_webhook_events_by_type(
        string type,
        string status,
        Type expected
    )
    {
        var payload =
            $$$"""{"type":"{{{type}}}","data":{"jobId":"job_1","status":"{{{status}}}"}}""";

        var webhookEvent = await Verify(CreateSignedRequest(payload));

        Assert.IsType(expected, webhookEvent);
        Assert.Equal("job_1", webhookEvent.Data.JobId);
        Assert.Equal(status, webhookEvent.Data.Status);
        Assert.Null(webhookEvent.Data.Error);
    }
}
