// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using static Vercel.AI.Tests.GatewayWebhook.GatewayWebhookTestSupport;

namespace Vercel.AI.Tests.GatewayWebhook;

public sealed class SignatureAndTimestampFailuresTests
{
    private const string Commit = "b76cfed5f7b2359e2d6d869ee4fc8fd60da640bd";

    private const string Prefix =
        "packages/gateway/src/gateway-webhook.test.ts::verifyGatewayWebhook > signature and timestamp failures (401)::";

    [Fact]
    [UpstreamTest(
        Prefix + "rejects an empty signing secret",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_an_empty_signing_secret()
    {
        var request = CreateSignedRequest(CompletedJob);

        await ExpectVerificationError(Verify(request, secret: ""), 401, "(?i)signing secret");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a missing x-ai-gateway-signature header",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_a_missing_x_ai_gateway_signature_header()
    {
        var request = CreateRequest(new StringContent(CompletedJob), signature: null);

        await ExpectVerificationError(Verify(request), 401, "Missing x-ai-gateway-signature");
    }

    [Theory]
    [InlineData("malformed")]
    [InlineData("t=notanumber,v1=aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
    [InlineData("t=1791324000,v1=short")]
    [InlineData(
        "t=1791324000,t=1791324000,v1=aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"
    )]
    [InlineData("v1=aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
    [InlineData("t=1791324000")]
    [InlineData(
        "t=1791324000,v1=aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa,"
    )]
    [UpstreamTest(
        Prefix + "rejects malformed signature header: %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_malformed_signature_header(string badHeader)
    {
        var request = CreateRequest(new StringContent("{}"), badHeader);

        await ExpectVerificationError(
            Verify(request),
            401,
            "Invalid x-ai-gateway-signature header format"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a wrong signing secret",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_a_wrong_signing_secret()
    {
        var request = CreateSignedRequest(CompletedJob, secret: "whsec_different_secret");

        await ExpectVerificationError(Verify(request), 401, "Invalid webhook signature");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a tampered body",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_a_tampered_body()
    {
        var tampered = CompletedJob.Replace("job_1", "job_2");
        var request = CreateRequest(new StringContent(tampered), SignPayload(CompletedJob));

        await ExpectVerificationError(Verify(request), 401, "Invalid webhook signature");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects timestamps older than maxAgeSeconds (default 300s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_timestamps_older_than_maxAgeSeconds()
    {
        var request = CreateSignedRequest(CompletedJob, timestampSeconds: NowSeconds - 301);

        await ExpectVerificationError(
            Verify(request),
            401,
            "timestamp is outside the allowed tolerance"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects timestamps further in the future than maxAgeSeconds",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_timestamps_further_in_the_future_than_maxAgeSeconds()
    {
        var request = CreateSignedRequest(CompletedJob, timestampSeconds: NowSeconds + 301);

        await ExpectVerificationError(
            Verify(request),
            401,
            "timestamp is outside the allowed tolerance"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "respects a custom maxAgeSeconds option",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Respects_a_custom_maxAgeSeconds_option()
    {
        var oldOptions = Options(
            CreateSignedRequest(CompletedJob, timestampSeconds: NowSeconds - 600)
        );
        oldOptions.MaxAgeSeconds = 900;

        AssertPayload(
            CompletedJob,
            await Gateway.GatewayWebhook.VerifyGatewayWebhookAsync(oldOptions)
        );

        var strictOptions = Options(
            CreateSignedRequest(CompletedJob, timestampSeconds: NowSeconds - 10)
        );
        strictOptions.MaxAgeSeconds = 5;

        await ExpectVerificationError(
            Gateway.GatewayWebhook.VerifyGatewayWebhookAsync(strictOptions),
            401,
            "timestamp is outside the allowed tolerance"
        );
    }
}
