// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway.VercelOidc;
using GatewayTokenUtil = Vercel.AI.Gateway.VercelOidc.TokenUtil;

namespace Vercel.AI.Tests.VercelOidc.TokenUtil;

/// <summary>Port of <c>token-util.test.ts</c> &gt; <c>token cache path</c> (in <c>@vercel/oidc</c>).</summary>
// The catalog covers vercel/ai only, and upstream is vercel/vercel packages/oidc, so these methods carry no UpstreamTest attribute.
public sealed class TokenCachePathTests : VercelOidcTestBase
{
    private static VercelTokenResponse Token() =>
        GatewayTokenUtil.AssertVercelOidcTokenResponse(
            new System.Text.Json.Nodes.JsonObject { ["token"] = "t" }
        );

    [Fact]
    public void Reads_and_writes_the_token_under_the_cache_directory()
    {
        var cachePath = Path.Combine(TokenDataDir, "prj_abc.json");
        File.WriteAllText(cachePath, "{\"token\":\"t\"}");

        Assert.Equal("t", GatewayTokenUtil.LoadToken("prj_abc")!.Token);

        File.Delete(cachePath);
        GatewayTokenUtil.SaveToken(Token(), "prj_abc");

        Assert.Equal("{\"token\":\"t\"}", File.ReadAllText(cachePath));
        if (!OperatingSystem.IsWindows())
        {
            Assert.Equal(
                UnixFileMode.UserRead
                    | UnixFileMode.UserWrite
                    | UnixFileMode.GroupRead
                    | UnixFileMode.GroupWrite,
                File.GetUnixFileMode(cachePath)
            );
        }
    }

    [Theory]
    [InlineData("..")]
    [InlineData("../../outside/project")]
    [InlineData("/etc/passwd")]
    [InlineData("a/b")]
    [InlineData("a\\b")]
    public void Rejects_project_ID_j_without_touching_the_filesystem(string projectId)
    {
        // Without the cache directory, a write would have to create it first.
        Directory.Delete(TokenDataDir);
        var before = Directory.GetFileSystemEntries(RootDir, "*", SearchOption.AllDirectories);

        Assert.Throws<VercelOidcTokenError>(() => GatewayTokenUtil.LoadToken(projectId));
        Assert.Throws<VercelOidcTokenError>(() => GatewayTokenUtil.SaveToken(Token(), projectId));

        Assert.Equal(
            before,
            Directory.GetFileSystemEntries(RootDir, "*", SearchOption.AllDirectories)
        );
    }
}
