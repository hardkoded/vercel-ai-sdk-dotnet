// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using Vercel.AI.Util;
using static Vercel.AI.Tests.GatewayWebhook.GatewayWebhookTestSupport;

namespace Vercel.AI.Tests.GatewayWebhook;

public sealed class InvalidOptionsTests
{
    private const string Commit = "b76cfed5f7b2359e2d6d869ee4fc8fd60da640bd";

    private const string Prefix =
        "packages/gateway/src/gateway-webhook.test.ts::verifyGatewayWebhook > invalid options::";

    [Fact]
    [UpstreamTest(
        Prefix + "throws InvalidArgumentError for negative or NaN maxAgeSeconds",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Throws_InvalidArgumentError_for_negative_or_NaN_maxAgeSeconds()
    {
        foreach (var maxAgeSeconds in new[] { -1, double.NaN })
        {
            var options = Options(CreateSignedRequest(CompletedJob));
            options.MaxAgeSeconds = maxAgeSeconds;

            await Assert.ThrowsAsync<InvalidArgumentError>(() =>
                Gateway.GatewayWebhook.VerifyGatewayWebhookAsync(options)
            );
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws InvalidArgumentError for non-positive or non-finite maxBodyBytes",
        Coverage = UpstreamCoverage.Partial,
        Note = "MaxBodyBytes is a long, so an infinite value cannot be passed.",
        Commit = Commit
    )]
    public async Task Partial_throws_InvalidArgumentError_for_non_positive_or_non_finite_maxBodyBytes()
    {
        var options = Options(CreateSignedRequest(CompletedJob));
        options.MaxBodyBytes = 0;

        await Assert.ThrowsAsync<InvalidArgumentError>(() =>
            Gateway.GatewayWebhook.VerifyGatewayWebhookAsync(options)
        );
    }
}
