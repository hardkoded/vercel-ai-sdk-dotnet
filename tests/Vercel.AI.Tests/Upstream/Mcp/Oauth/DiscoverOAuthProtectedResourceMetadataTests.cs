// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed class DiscoverOAuthProtectedResourceMetadataTests
{
    private const string Prefix =
        "packages/mcp/src/tool/oauth.test.ts::discoverOAuthProtectedResourceMetadata::";

    private const string Resource = "https://resource.example.com";

    private static JsonObject ValidMetadata() =>
        OAuthTestHelpers.Obj(
            "{\"resource\":\"https://resource.example.com\",\"authorization_servers\":[\"https://auth.example.com\"]}"
        );

    private static void AssertValidMetadata(OAuthProtectedResourceMetadata metadata)
    {
        Assert.Equal("https://resource.example.com", metadata.Resource);
        Assert.Equal(["https://auth.example.com"], metadata.AuthorizationServers);
    }

    private static void AssertDiscoveryHeaders(MockFetchCall call)
    {
        Assert.Single(call.Request.Headers.Entries());
        Assert.Equal(
            Vercel.AI.Mcp.McpClient.LatestProtocolVersion,
            call.Header("MCP-Protocol-Version")
        );
    }

    public static TheoryData<string, string> RedirectLocations =>
        new TheoryData<string, string>
        {
            { "https://169.254.169.254/latest/meta-data", "169.254.169.254" },
            {
                "http://resource.example.com/.well-known/oauth-protected-resource",
                "Redirect from HTTPS to HTTP was blocked"
            },
        };

    public static TheoryData<int> FallbackStatuses =>
        new TheoryData<int> { 400, 401, 403, 404, 410, 422, 429 };

    [Fact]
    [UpstreamTest(
        Prefix + "returns metadata when discovery succeeds",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsMetadataWhenDiscoverySucceeds()
    {
        var fetch = new MockFetch().ResolveOnce(MockFetch.Json(ValidMetadata()));

        var metadata = await OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
            Resource,
            fetchFn: fetch
        );

        AssertValidMetadata(metadata);
        Assert.Single(fetch.Calls);
        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-protected-resource",
            fetch.Calls[0].Url
        );
    }

    [Theory]
    [MemberData(nameof(RedirectLocations))]
    [UpstreamTest(
        Prefix + "rejects redirects from protected resource discovery to private addresses",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsProtectedResourceDiscoveryRedirects(string location, string error)
    {
        var fetch = new MockFetch().ResolveOnce(
            MockFetch.Status(302, [new KeyValuePair<string, string>("location", location)])
        );

        var thrown = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
                "https://resource.example.com/mcp",
                fetchFn: fetch
            )
        );

        Assert.Contains(error, thrown.Message);
        Assert.Single(fetch.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns metadata when first fetch fails but second without MCP header succeeds",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsMetadataWhenFirstFetchFailsButSecondWithoutMcpHeaderSucceeds()
    {
        var callCount = 0;
        var fetch = new MockFetch().ResolveAsync(_ =>
        {
            callCount++;
            // A network failure is a TypeError in fetch. The first call carries the MCP header and fails.
            return callCount == 1
                ? Task.FromException<Vercel.AI.Util.DownloadResponse>(
                    new HttpRequestException("Network error")
                )
                : Task.FromResult(MockFetch.Json(ValidMetadata()));
        });

        var metadata = await OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
            Resource,
            fetchFn: fetch
        );

        AssertValidMetadata(metadata);
        Assert.Equal(2, fetch.Calls.Count);
        Assert.NotNull(fetch.Calls[0].Header("MCP-Protocol-Version"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws an error when all fetch attempts fail",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsAnErrorWhenAllFetchAttemptsFail()
    {
        var callCount = 0;
        var fetch = new MockFetch().ResolveAsync(_ =>
        {
            callCount++;
            return callCount == 1
                ? Task.FromException<Vercel.AI.Util.DownloadResponse>(
                    new HttpRequestException("First failure")
                )
                : Task.FromException<Vercel.AI.Util.DownloadResponse>(
                    new Exception("Second failure")
                );
        });

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverOAuthProtectedResourceMetadataAsync(Resource, fetchFn: fetch)
        );

        Assert.Contains("Second failure", error.Message);
        Assert.Equal(2, fetch.Calls.Count);
    }

    [Fact]
    [UpstreamTest(Prefix + "throws on 404 errors", Coverage = UpstreamCoverage.Covered)]
    public async Task ThrowsOn404Errors()
    {
        var fetch = new MockFetch().ResolveOnce(MockFetch.Status(404));

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverOAuthProtectedResourceMetadataAsync(Resource, fetchFn: fetch)
        );

        Assert.Contains(
            "Resource server does not implement OAuth 2.0 Protected Resource Metadata.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "throws on non-404 errors", Coverage = UpstreamCoverage.Covered)]
    public async Task ThrowsOnNon404Errors()
    {
        var fetch = new MockFetch().ResolveOnce(MockFetch.Status(500));

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverOAuthProtectedResourceMetadataAsync(Resource, fetchFn: fetch)
        );

        Assert.Contains("HTTP 500", error.Message);
    }

    [Fact]
    [UpstreamTest(Prefix + "validates metadata schema", Coverage = UpstreamCoverage.Covered)]
    public async Task ValidatesMetadataSchema()
    {
        // Missing required fields.
        var fetch = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj("{\"scopes_supported\":[\"email\",\"mcp\"]}"))
        );

        await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverOAuthProtectedResourceMetadataAsync(Resource, fetchFn: fetch)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns metadata when discovery succeeds with path",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsMetadataWhenDiscoverySucceedsWithPath()
    {
        var fetch = new MockFetch().ResolveOnce(MockFetch.Json(ValidMetadata()));

        var metadata = await OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
            "https://resource.example.com/path/name",
            fetchFn: fetch
        );

        AssertValidMetadata(metadata);
        Assert.Single(fetch.Calls);
        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-protected-resource/path/name",
            fetch.Calls[0].Url
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves query parameters in path-aware discovery",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesQueryParametersInPathAwareDiscovery()
    {
        var fetch = new MockFetch().ResolveOnce(MockFetch.Json(ValidMetadata()));

        var metadata = await OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
            "https://resource.example.com/path?param=value",
            fetchFn: fetch
        );

        AssertValidMetadata(metadata);
        Assert.Single(fetch.Calls);
        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-protected-resource/path?param=value",
            fetch.Calls[0].Url
        );
    }

    [Theory]
    [MemberData(nameof(FallbackStatuses))]
    [UpstreamTest(
        Prefix + "falls back to root discovery when path-aware discovery returns %d",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task FallsBackToRootDiscoveryWhenPathAwareDiscoveryReturns(int statusCode)
    {
        // First call (path-aware) returns 4xx. Second call (root fallback) succeeds.
        var fetch = new MockFetch()
            .ResolveOnce(MockFetch.Status(statusCode))
            .ResolveOnce(MockFetch.Json(ValidMetadata()));

        var metadata = await OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
            "https://resource.example.com/path/name",
            fetchFn: fetch
        );

        AssertValidMetadata(metadata);
        Assert.Equal(2, fetch.Calls.Count);

        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-protected-resource/path/name",
            fetch.Calls[0].Url
        );
        AssertDiscoveryHeaders(fetch.Calls[0]);

        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-protected-resource",
            fetch.Calls[1].Url
        );
        AssertDiscoveryHeaders(fetch.Calls[1]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws error when both path-aware and root discovery return 404",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsErrorWhenBothPathAwareAndRootDiscoveryReturn404()
    {
        var fetch = new MockFetch()
            .ResolveOnce(MockFetch.Status(404))
            .ResolveOnce(MockFetch.Status(404));

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
                "https://resource.example.com/path/name",
                fetchFn: fetch
            )
        );

        Assert.Contains(
            "Resource server does not implement OAuth 2.0 Protected Resource Metadata.",
            error.Message
        );
        Assert.Equal(2, fetch.Calls.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws error on 500 status and does not fallback",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsErrorOn500StatusAndDoesNotFallback()
    {
        var fetch = new MockFetch().ResolveOnce(MockFetch.Status(500));

        await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
                "https://resource.example.com/path/name",
                fetchFn: fetch
            )
        );

        // Should not attempt fallback.
        Assert.Single(fetch.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not fallback when the original URL is already at root path",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DoesNotFallbackWhenTheOriginalUrlIsAlreadyAtRootPath()
    {
        var fetch = new MockFetch().ResolveOnce(MockFetch.Status(404));

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
                "https://resource.example.com/",
                fetchFn: fetch
            )
        );

        Assert.Contains(
            "Resource server does not implement OAuth 2.0 Protected Resource Metadata.",
            error.Message
        );
        Assert.Single(fetch.Calls);
        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-protected-resource",
            fetch.Calls[0].Url
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not fallback when the original URL has no path",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DoesNotFallbackWhenTheOriginalUrlHasNoPath()
    {
        var fetch = new MockFetch().ResolveOnce(MockFetch.Status(404));

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverOAuthProtectedResourceMetadataAsync(Resource, fetchFn: fetch)
        );

        Assert.Contains(
            "Resource server does not implement OAuth 2.0 Protected Resource Metadata.",
            error.Message
        );
        Assert.Single(fetch.Calls);
        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-protected-resource",
            fetch.Calls[0].Url
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "falls back when path-aware discovery encounters CORS error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task FallsBackWhenPathAwareDiscoveryEncountersCorsError()
    {
        // First call (path-aware) fails with a network error (CORS). The retry without headers returns 404. The root fallback succeeds.
        var fetch = new MockFetch()
            .RejectOnce(new HttpRequestException("CORS error"))
            .ResolveOnce(MockFetch.Status(404))
            .ResolveOnce(MockFetch.Json(ValidMetadata()));

        var metadata = await OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
            "https://resource.example.com/deep/path",
            fetchFn: fetch
        );

        AssertValidMetadata(metadata);
        Assert.Equal(3, fetch.Calls.Count);

        // The final call is the root fallback.
        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-protected-resource",
            fetch.Calls[2].Url
        );
        AssertDiscoveryHeaders(fetch.Calls[2]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not fallback when resourceMetadataUrl is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DoesNotFallbackWhenResourceMetadataUrlIsProvided()
    {
        var fetch = new MockFetch().ResolveOnce(MockFetch.Status(404));

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
                "https://resource.example.com/path",
                resourceMetadataUrl: new Uri("https://custom.example.com/metadata"),
                fetchFn: fetch
            )
        );

        Assert.Contains(
            "Resource server does not implement OAuth 2.0 Protected Resource Metadata.",
            error.Message
        );
        // Should not attempt fallback when an explicit URL is provided.
        Assert.Single(fetch.Calls);
        Assert.Equal("https://custom.example.com/metadata", fetch.Calls[0].Url);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "supports overriding the fetch function used for requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SupportsOverridingTheFetchFunctionUsedForRequests()
    {
        var mockFetch = new MockFetch();
        var customFetch = new MockFetch().Resolve(MockFetch.Json(ValidMetadata()));

        var metadata = await OAuth.DiscoverOAuthProtectedResourceMetadataAsync(
            Resource,
            fetchFn: customFetch
        );

        AssertValidMetadata(metadata);
        Assert.Single(customFetch.Calls);
        Assert.Empty(mockFetch.Calls);
        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-protected-resource",
            customFetch.Calls[0].Url
        );
        AssertDiscoveryHeaders(customFetch.Calls[0]);
    }
}
