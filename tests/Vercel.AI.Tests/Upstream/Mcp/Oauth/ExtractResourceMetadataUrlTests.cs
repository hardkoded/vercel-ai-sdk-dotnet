// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed class ExtractResourceMetadataUrlTests
{
    private const string Prefix =
        "packages/mcp/src/tool/oauth.test.ts::extractResourceMetadataUrl::";

    private static HttpResponseMessage Response(string? challenge)
    {
        var response = new HttpResponseMessage();
        if (challenge != null)
        {
            response.Headers.TryAddWithoutValidation("WWW-Authenticate", challenge);
        }

        return response;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns resource metadata url when present",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ReturnsResourceMetadataUrlWhenPresent()
    {
        var resourceUrl = "https://resource.example.com/.well-known/oauth-protected-resource";
        using var response = Response($"Bearer realm=\"mcp\", resource_metadata=\"{resourceUrl}\"");

        Assert.Equal(new Uri(resourceUrl), OAuth.ExtractResourceMetadataUrl(response));
    }

    [Fact]
    [UpstreamTest(Prefix + "returns undefined if not bearer", Coverage = UpstreamCoverage.Covered)]
    public void ReturnsUndefinedIfNotBearer()
    {
        var resourceUrl = "https://resource.example.com/.well-known/oauth-protected-resource";
        using var response = Response($"Basic realm=\"mcp\", resource_metadata=\"{resourceUrl}\"");

        Assert.Null(OAuth.ExtractResourceMetadataUrl(response));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns undefined if resource_metadata not present",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ReturnsUndefinedIfResourceMetadataNotPresent()
    {
        using var response = Response("Basic realm=\"mcp\"");

        Assert.Null(OAuth.ExtractResourceMetadataUrl(response));
    }

    [Fact]
    [UpstreamTest(Prefix + "returns undefined on invalid url", Coverage = UpstreamCoverage.Covered)]
    public void ReturnsUndefinedOnInvalidUrl()
    {
        using var response = Response("Basic realm=\"mcp\", resource_metadata=\"invalid-url\"");

        Assert.Null(OAuth.ExtractResourceMetadataUrl(response));
    }
}
