// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;

namespace Vercel.AI.Tests.GatewayErrorTypes;

public sealed class GatewayWebhookVerificationErrorTests
{
    private const string Commit = "b76cfed5f7b2359e2d6d869ee4fc8fd60da640bd";
    private const string Prefix =
        "packages/gateway/src/errors/gateway-error-types.test.ts::GatewayWebhookVerificationError::";

    [Fact]
    [UpstreamTest(
        Prefix + "should create error with default values",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Creates_an_error_with_default_values()
    {
        var error = new GatewayWebhookVerificationError();

        Assert.IsAssignableFrom<Exception>(error);
        Assert.IsAssignableFrom<GatewayError>(error);
        Assert.Equal("GatewayWebhookVerificationError", error.GetType().Name);
        Assert.Equal("webhook_verification_error", error.Type);
        Assert.Equal("Webhook verification failed", error.Message);
        Assert.Equal(401, error.StatusCode);
        Assert.False(error.IsRetryable);
        Assert.Null(error.Cause);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should create error with custom values",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Creates_an_error_with_custom_values()
    {
        var cause = new InvalidOperationException("JSON parse failed");
        var error = new GatewayWebhookVerificationError("Malformed payload", 400, cause);

        Assert.Equal("Malformed payload", error.Message);
        Assert.Equal(400, error.StatusCode);
        Assert.Same(cause, error.Cause);
        Assert.False(error.IsRetryable);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should be identifiable via instance check",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Is_identifiable_via_instance_check()
    {
        var error = new GatewayWebhookVerificationError();
        var otherError = new GatewayAuthenticationError();

        Assert.True(GatewayWebhookVerificationError.IsInstance(error));
        Assert.False(GatewayWebhookVerificationError.IsInstance(otherError));
        Assert.True(GatewayError.IsInstance(error));
    }
}
