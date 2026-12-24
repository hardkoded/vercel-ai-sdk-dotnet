// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using static Vercel.AI.Tests.GatewayWebhook.GatewayWebhookTestSupport;

namespace Vercel.AI.Tests.GatewayWebhook;

public sealed class MalformedPayloadFailuresTests
{
    private const string Commit = "b76cfed5f7b2359e2d6d869ee4fc8fd60da640bd";

    private const string Prefix =
        "packages/gateway/src/gateway-webhook.test.ts::verifyGatewayWebhook > malformed payload failures (400)::";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Prefix + "rejects a request whose body was already read",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_a_request_whose_body_was_already_read(bool aspNetCore)
    {
        var options = Options(null);
        if (aspNetCore)
        {
            options.HttpRequest = CreateSignedAspNetRequest(CompletedJob);
            await options.HttpRequest.Body.CopyToAsync(Stream.Null);
        }
        else
        {
            options.Request = CreateSignedRequest(CompletedJob);
            await (await options.Request.Content!.ReadAsStreamAsync()).CopyToAsync(Stream.Null);
        }

        await ExpectVerificationError(
            Gateway.GatewayWebhook.VerifyGatewayWebhookAsync(options),
            400,
            "already been read"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects invalid UTF-8 bytes even when signed",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_invalid_UTF_8_bytes_even_when_signed()
    {
        byte[] invalidUtf8 = [0xff, 0xfe, 0xfd];
        var request = CreateRequest(new ByteArrayContent(invalidUtf8), SignPayload(invalidUtf8));

        await ExpectVerificationError(Verify(request), 400, "not valid UTF-8");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects invalid JSON even when signed",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_invalid_JSON_even_when_signed()
    {
        var request = CreateSignedRequest("not valid json");

        await ExpectVerificationError(Verify(request), 400, "not valid JSON");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects prototype pollution payloads safely via safeParseJSON",
        Coverage = UpstreamCoverage.Partial,
        Note = "C# objects have no prototype, so the check that none was polluted has no form.",
        Commit = Commit
    )]
    public async Task Partial_rejects_prototype_pollution_payloads_safely_via_safeParseJSON()
    {
        var request = CreateSignedRequest(
            """{"__proto__":{"polluted":true},"type":"batch.completed","data":{"jobId":"job_1","status":"completed"}}"""
        );

        await ExpectVerificationError(Verify(request), 400, "not valid JSON");
    }
}
