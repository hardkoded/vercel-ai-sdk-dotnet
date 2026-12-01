// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed class BuildDiscoveryUrlsTests
{
    private const string Prefix = "packages/mcp/src/tool/oauth.test.ts::buildDiscoveryUrls::";

    public static TheoryData<string, string> OriginPaths =>
        new TheoryData<string, string>
        {
            { "", "/.well-known/openid-configuration" },
            { "/tenant1", "/tenant1/.well-known/openid-configuration" },
            { "/tenant1/", "/tenant1/.well-known/openid-configuration" },
            { "//evil.example", "//evil.example/.well-known/openid-configuration" },
            { "//evil.example/", "//evil.example/.well-known/openid-configuration" },
            { "///evil.example/tenant", "///evil.example/tenant/.well-known/openid-configuration" },
            {
                "//user@evil.example:8443",
                "//user@evil.example:8443/.well-known/openid-configuration"
            },
            { "/%2F%2Fevil.example", "/%2F%2Fevil.example/.well-known/openid-configuration" },
            { "/\\evil.example", "//evil.example/.well-known/openid-configuration" },
            { "//", "//.well-known/openid-configuration" },
        };

    [Theory]
    [MemberData(nameof(OriginPaths))]
    [UpstreamTest(
        Prefix + "preserves the authorization server origin for path %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PreservesTheAuthorizationServerOriginForPath(string path, string expectedPath)
    {
        var issuer = "https://auth.example.com:8443" + path;

        // Upstream also passes a URL object. A Uri is passed as its absolute URI text.
        foreach (var input in new[] { issuer, new Uri(issuer).AbsoluteUri })
        {
            var urls = OAuth.BuildDiscoveryUrls(input);

            Assert.True(
                urls.All(item =>
                    item.Url.GetLeftPart(UriPartial.Authority) == "https://auth.example.com:8443"
                )
            );
            Assert.Equal(expectedPath, urls[urls.Count - 1].Url.AbsolutePath);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "generates correct URLs for server without path",
        Coverage = UpstreamCoverage.Covered
    )]
    public void GeneratesCorrectUrlsForServerWithoutPath()
    {
        var urls = OAuth.BuildDiscoveryUrls("https://auth.example.com");

        Assert.Equal(2, urls.Count);
        Assert.Equal(
            [
                ("https://auth.example.com/.well-known/oauth-authorization-server", "oauth"),
                ("https://auth.example.com/.well-known/openid-configuration", "oidc"),
            ],
            urls.Select(u => (u.Url.ToString(), u.Type)).ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "generates correct URLs for server with path",
        Coverage = UpstreamCoverage.Covered
    )]
    public void GeneratesCorrectUrlsForServerWithPath()
    {
        var urls = OAuth.BuildDiscoveryUrls("https://auth.example.com/tenant1");

        Assert.Equal(4, urls.Count);
        Assert.Equal(
            [
                (
                    "https://auth.example.com/.well-known/oauth-authorization-server/tenant1",
                    "oauth"
                ),
                ("https://auth.example.com/.well-known/oauth-authorization-server", "oauth"),
                ("https://auth.example.com/.well-known/openid-configuration/tenant1", "oidc"),
                ("https://auth.example.com/tenant1/.well-known/openid-configuration", "oidc"),
            ],
            urls.Select(u => (u.Url.ToString(), u.Type)).ToArray()
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "handles URL object input", Coverage = UpstreamCoverage.Covered)]
    public void HandlesUrlObjectInput()
    {
        var urls = OAuth.BuildDiscoveryUrls(
            new Uri("https://auth.example.com/tenant1").AbsoluteUri
        );

        Assert.Equal(4, urls.Count);
        Assert.Equal(
            "https://auth.example.com/.well-known/oauth-authorization-server/tenant1",
            urls[0].Url.ToString()
        );
    }
}
