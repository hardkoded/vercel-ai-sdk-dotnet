// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway.VercelCliExec;
using GatewayTokenUtil = Vercel.AI.Gateway.VercelOidc.TokenUtil;

namespace Vercel.AI.Tests.VercelOidc.TokenUtil;

/// <summary>Port of <c>token-util.test.ts</c> &gt; <c>getVercelOidcTokenFromCli</c> (in <c>@vercel/oidc</c>).</summary>
// The catalog covers vercel/ai only, and upstream is vercel/vercel packages/oidc, so these methods carry no UpstreamTest attribute.
public sealed class GetVercelOidcTokenFromCliTests : VercelOidcTestBase
{
    [Fact]
    public async Task Ignores_project_local_CLI_installations()
    {
        var localBin = Path.Combine(RootDir, "node_modules", ".bin");
        CreateFakeCli(localBin);
        Lookup.PathOverride = localBin + Path.PathSeparator + Lookup.PathOverride;

        var token = await GatewayTokenUtil.GetVercelOidcTokenFromCliAsync(
            "prj_abc",
            "team_abc",
            CancellationToken.None
        );

        Assert.Equal("cli-token", token.Token);
        Assert.Equal(
            ["project", "token", "prj_abc", "--format=json", "--scope", "team_abc"],
            CliArguments()
        );
        Assert.Equal(GlobalCli, CliRuns[0].FileName);
        Assert.DoesNotContain(localBin, CliRuns[0].Environment["PATH"]);
    }
}
