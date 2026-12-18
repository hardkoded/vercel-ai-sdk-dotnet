// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;

// The directory name would shadow the VercelEnvironment type in sibling tests, so the namespace gets a suffix.
namespace Vercel.AI.Tests.Upstream.Gateway.VercelEnvironmentTests;

/// <summary>Port of <c>vercel-environment.test.ts</c> &gt; <c>getVercelRuntimeOidcToken</c>.</summary>
[Collection("GatewayAuthEnvironment")]
public sealed class VercelEnvironmentGetVercelRuntimeOidcTokenTests : IDisposable
{
    private const string Prefix =
        "packages/gateway/src/vercel-environment.test.ts::getVercelRuntimeOidcToken::";
    private readonly string? _vercel = Environment.GetEnvironmentVariable("VERCEL");
    private readonly string? _token = Environment.GetEnvironmentVariable("VERCEL_OIDC_TOKEN");

    public VercelEnvironmentGetVercelRuntimeOidcTokenTests()
    {
        Environment.SetEnvironmentVariable("VERCEL", null);
        Environment.SetEnvironmentVariable("VERCEL_OIDC_TOKEN", null);
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("VERCEL", _vercel);
        Environment.SetEnvironmentVariable("VERCEL_OIDC_TOKEN", _token);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "prefers x-vercel-oidc-token from the Vercel request context",
        Coverage = UpstreamCoverage.Covered,
        Commit = "111ac8a42c22b5437ba3ce17288d20b060c4c9b6"
    )]
    public void Prefers_x_vercel_oidc_token_from_the_Vercel_request_context()
    {
        Environment.SetEnvironmentVariable("VERCEL", "1");
        Environment.SetEnvironmentVariable("VERCEL_OIDC_TOKEN", "env-oidc-token");
        using var _ = VercelRequestContext.Use(
            new Dictionary<string, string?> { ["x-vercel-oidc-token"] = "  req-oidc-token  " }
        );

        Assert.Equal(
            "req-oidc-token",
            Vercel.AI.Gateway.VercelEnvironment.GetVercelRuntimeOidcToken()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "falls back to VERCEL_OIDC_TOKEN when running on Vercel",
        Coverage = UpstreamCoverage.Covered,
        Commit = "111ac8a42c22b5437ba3ce17288d20b060c4c9b6"
    )]
    public void Falls_back_to_VERCEL_OIDC_TOKEN_when_running_on_Vercel()
    {
        Environment.SetEnvironmentVariable("VERCEL", "1");
        Environment.SetEnvironmentVariable("VERCEL_OIDC_TOKEN", "env-oidc-token");
        using var _ = VercelRequestContext.Use(
            new Dictionary<string, string?> { ["x-vercel-oidc-token"] = "   " }
        );

        Assert.Equal(
            "env-oidc-token",
            Vercel.AI.Gateway.VercelEnvironment.GetVercelRuntimeOidcToken()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "ignores VERCEL_OIDC_TOKEN outside Vercel when request context has no token",
        Coverage = UpstreamCoverage.Covered,
        Commit = "111ac8a42c22b5437ba3ce17288d20b060c4c9b6"
    )]
    public void Ignores_VERCEL_OIDC_TOKEN_outside_Vercel_when_request_context_has_no_token()
    {
        Environment.SetEnvironmentVariable("VERCEL_OIDC_TOKEN", "local-oidc-token");

        Assert.Null(Vercel.AI.Gateway.VercelEnvironment.GetVercelRuntimeOidcToken());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns undefined when no runtime OIDC token is present",
        Coverage = UpstreamCoverage.Covered,
        Commit = "111ac8a42c22b5437ba3ce17288d20b060c4c9b6"
    )]
    public void Returns_undefined_when_no_runtime_OIDC_token_is_present()
    {
        Environment.SetEnvironmentVariable("VERCEL", "1");
        Environment.SetEnvironmentVariable("VERCEL_OIDC_TOKEN", "   ");

        Assert.Null(Vercel.AI.Gateway.VercelEnvironment.GetVercelRuntimeOidcToken());
    }
}
