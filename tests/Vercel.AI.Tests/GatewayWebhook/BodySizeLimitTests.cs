// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.Gateway;
using static Vercel.AI.Tests.GatewayWebhook.GatewayWebhookTestSupport;

namespace Vercel.AI.Tests.GatewayWebhook;

public sealed class BodySizeLimitTests
{
    private const string Commit = "b76cfed5f7b2359e2d6d869ee4fc8fd60da640bd";

    private const string Prefix =
        "packages/gateway/src/gateway-webhook.test.ts::verifyGatewayWebhook > body size limit (413)::";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Prefix + "rejects when content-length exceeds maxBodyBytes",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_when_content_length_exceeds_maxBodyBytes(bool aspNetCore)
    {
        var options = Options(null);
        options.MaxBodyBytes = 1024;
        if (aspNetCore)
        {
            options.HttpRequest = CreateSignedAspNetRequest(CompletedJob);
            options.HttpRequest.ContentLength = 100000;
        }
        else
        {
            options.Request = CreateSignedRequest(CompletedJob);
            options.Request.Content!.Headers.ContentLength = 100000;
        }

        await ExpectVerificationError(
            Gateway.GatewayWebhook.VerifyGatewayWebhookAsync(options),
            413,
            "exceeds maximum size"
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Prefix + "rejects when streamed body exceeds maxBodyBytes without content-length",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_when_streamed_body_exceeds_maxBodyBytes_without_content_length(
        bool selfSerializing
    )
    {
        var largeBody =
            $$$"""{"type":"batch.completed","data":{"jobId":"job_1","status":"completed","padding":"{{{new string('x', 2048)}}}"}}""";
        var stream = new ForwardOnlyStream(Encoding.UTF8.GetBytes(largeBody));
        HttpContent content = selfSerializing
            ? new SelfSerializingContent(stream)
            : new StreamContent(stream);
        var options = Options(CreateRequest(content, SignPayload(largeBody)));
        options.MaxBodyBytes = 1024;
        Assert.Null(options.Request!.Content!.Headers.ContentLength);

        await ExpectVerificationError(
            Gateway.GatewayWebhook.VerifyGatewayWebhookAsync(options),
            413,
            "exceeds maximum size"
        );
        Assert.True(stream.Closed);
    }
}
