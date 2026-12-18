// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;

// The directory name would shadow the VercelEnvironment type in sibling tests, so the namespace gets a suffix.
namespace Vercel.AI.Tests.Upstream.Gateway.VercelEnvironmentTests;

/// <summary>Port of the top-level test of <c>vercel-environment.test.ts</c>.</summary>
public sealed class VercelEnvironmentTests
{
    [Fact]
    [UpstreamTest(
        "packages/gateway/src/vercel-environment.test.ts::loads OIDC only for token lookups and resolves the token per request",
        Coverage = UpstreamCoverage.Partial,
        Note = "Upstream asserts that @vercel/oidc is imported lazily. .NET has no dynamic module import, so this checks that only the token lookup reaches the token source and that it resolves per call.",
        Commit = "111ac8a42c22b5437ba3ce17288d20b060c4c9b6"
    )]
    public async Task ResolvesTheOidcTokenPerRequestAndOnlyForTokenLookups()
    {
        var calls = 0;
        var tokens = new Queue<string>(["first", "second"]);
        Vercel.AI.Gateway.VercelEnvironment.OidcTokenOverride = _ =>
        {
            calls++;
            return Task.FromResult(tokens.Dequeue());
        };

        try
        {
            Vercel.AI.Gateway.VercelEnvironment.GetVercelRequestId();
            Vercel.AI.Gateway.VercelEnvironment.GetVercelRuntimeOidcToken();
            Assert.Equal(0, calls);

            Assert.Equal(
                "first",
                await Vercel.AI.Gateway.VercelEnvironment.GetVercelOidcTokenAsync(default)
            );
            Assert.Equal(
                "second",
                await Vercel.AI.Gateway.VercelEnvironment.GetVercelOidcTokenAsync(default)
            );
        }
        finally
        {
            Vercel.AI.Gateway.VercelEnvironment.OidcTokenOverride = null;
        }
    }
}
