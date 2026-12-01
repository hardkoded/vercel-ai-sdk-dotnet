// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed class ExtractWWWAuthenticateParamsTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/oauth.test.ts::extractWWWAuthenticateParams::returns resource metadata url and scope from a bearer challenge",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ReturnsResourceMetadataUrlAndScopeFromABearerChallenge()
    {
        var resourceUrl = "https://resource.example.com/.well-known/oauth-protected-resource";
        using var response = new HttpResponseMessage();
        response.Headers.TryAddWithoutValidation(
            "www-authenticate",
            $"Bearer realm=\"mcp\", resource_metadata=\"{resourceUrl}\", scope=\"mcp.read mcp.write\""
        );

        var result = OAuth.ExtractWWWAuthenticateParams(response);

        Assert.Equal(new Uri(resourceUrl), result.ResourceMetadataUrl);
        Assert.Equal("mcp.read mcp.write", result.Scope);
    }
}
