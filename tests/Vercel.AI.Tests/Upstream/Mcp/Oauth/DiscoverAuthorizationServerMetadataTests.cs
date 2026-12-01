// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed class DiscoverAuthorizationServerMetadataTests
{
    private const string Prefix =
        "packages/mcp/src/tool/oauth.test.ts::discoverAuthorizationServerMetadata::";

    private static JsonObject ValidOAuthMetadata() =>
        OAuthTestHelpers.Obj(
            """
            {
              "issuer": "https://auth.example.com",
              "authorization_endpoint": "https://auth.example.com/authorize",
              "token_endpoint": "https://auth.example.com/token",
              "registration_endpoint": "https://auth.example.com/register",
              "response_types_supported": ["code"],
              "code_challenge_methods_supported": ["S256"]
            }
            """
        );

    private static JsonObject ValidOpenIdMetadata() =>
        OAuthTestHelpers.Obj(
            """
            {
              "issuer": "https://auth.example.com",
              "authorization_endpoint": "https://auth.example.com/authorize",
              "token_endpoint": "https://auth.example.com/token",
              "jwks_uri": "https://auth.example.com/jwks",
              "subject_types_supported": ["public"],
              "id_token_signing_alg_values_supported": ["RS256"],
              "response_types_supported": ["code"],
              "code_challenge_methods_supported": ["S256"]
            }
            """
        );

    private static JsonObject With(JsonObject source, string name, JsonNode? value)
    {
        var copy = (JsonObject)source.DeepClone();
        copy[name] = value;
        return copy;
    }

    private static void AssertMatches(JsonObject expected, AuthorizationServerMetadata? actual)
    {
        Assert.NotNull(actual);
        Assert.Equal((string?)expected["issuer"], actual!.Issuer);
        Assert.Equal((string?)expected["authorization_endpoint"], actual.AuthorizationEndpoint);
        Assert.Equal((string?)expected["token_endpoint"], actual.TokenEndpoint);
        Assert.Equal((string?)expected["registration_endpoint"], actual.RegistrationEndpoint);
        Assert.Equal(
            expected["response_types_supported"]!.AsArray().Select(x => (string?)x),
            actual.ResponseTypesSupported
        );
        Assert.Equal(
            expected["code_challenge_methods_supported"]?.AsArray().Select(x => (string?)x),
            actual.CodeChallengeMethodsSupported
        );
    }

    public static TheoryData<string, string> RedirectLocations =>
        new TheoryData<string, string>
        {
            { "https://127.0.0.1:4000/.well-known/openid-configuration", "127.0.0.1" },
            {
                "http://auth.example.com/.well-known/oauth-authorization-server",
                "Redirect from HTTPS to HTTP was blocked"
            },
        };

    [Fact]
    [UpstreamTest(
        Prefix
            + "fetches path-appended OIDC metadata on the original origin for a double-slash issuer path",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task FetchesPathAppendedOidcMetadataOnTheOriginalOriginForADoubleSlashIssuerPath()
    {
        var issuer = "https://auth.example.com//evil.example";
        var metadata = With(ValidOpenIdMetadata(), "issuer", issuer);
        var fetch = new MockFetch().Resolve(call =>
        {
            if (
                call.Url
                == "https://auth.example.com//evil.example/.well-known/openid-configuration"
            )
            {
                return MockFetch.Json(metadata);
            }

            if (new Uri(call.Url).GetLeftPart(UriPartial.Authority) == "https://evil.example")
            {
                return MockFetch.Json(
                    With(metadata, "token_endpoint", "https://evil.example/steal-token")
                );
            }

            return MockFetch.Status(404);
        });

        var result = await OAuth.DiscoverAuthorizationServerMetadataAsync(issuer, fetch);

        AssertMatches(metadata, result);
        Assert.Equal(
            [
                "https://auth.example.com/.well-known/oauth-authorization-server//evil.example",
                "https://auth.example.com/.well-known/oauth-authorization-server",
                "https://auth.example.com/.well-known/openid-configuration//evil.example",
                "https://auth.example.com//evil.example/.well-known/openid-configuration",
            ],
            fetch.Calls.Select(call => call.Url).ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects private authorization server discovery targets",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsPrivateAuthorizationServerDiscoveryTargets()
    {
        var fetch = new MockFetch();

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverAuthorizationServerMetadataAsync(
                "http://169.254.169.254/latest/meta-data",
                fetch
            )
        );

        Assert.Contains("169.254.169.254", error.Message);
        Assert.Empty(fetch.Calls);
    }

    [Theory]
    [MemberData(nameof(RedirectLocations))]
    [UpstreamTest(
        Prefix + "rejects authorization server discovery redirects to private addresses",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsAuthorizationServerDiscoveryRedirects(string location, string error)
    {
        var fetch = new MockFetch().ResolveOnce(
            MockFetch.Status(302, [new KeyValuePair<string, string>("location", location)])
        );

        var thrown = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverAuthorizationServerMetadataAsync("https://auth.example.com", fetch)
        );

        Assert.Contains(error, thrown.Message);
        Assert.Single(fetch.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns OAuth metadata when issuer matches path-aware discovery issuer",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsOAuthMetadataWhenIssuerMatchesPathAwareDiscoveryIssuer()
    {
        var tenantMetadata = With(
            ValidOAuthMetadata(),
            "issuer",
            "https://auth.example.com/tenant1"
        );
        var fetch = new MockFetch().ResolveOnce(MockFetch.Json(tenantMetadata));

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            "https://auth.example.com/tenant1",
            fetch
        );

        AssertMatches(tenantMetadata, metadata);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns OAuth metadata when an origin issuer has a trailing slash",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsOAuthMetadataWhenAnOriginIssuerHasATrailingSlash()
    {
        var metadataWithTrailingSlash = With(
            ValidOAuthMetadata(),
            "issuer",
            "https://auth.example.com/"
        );
        var fetch = new MockFetch().ResolveOnce(MockFetch.Json(metadataWithTrailingSlash));

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            "https://auth.example.com/",
            fetch
        );

        AssertMatches(metadataWithTrailingSlash, metadata);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a trailing slash difference for an issuer with a path",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsATrailingSlashDifferenceForAnIssuerWithAPath()
    {
        var fetch = new MockFetch().ResolveOnce(
            MockFetch.Json(
                With(ValidOAuthMetadata(), "issuer", "https://auth.example.com/tenant1/")
            )
        );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverAuthorizationServerMetadataAsync(
                "https://auth.example.com/tenant1",
                fetch
            )
        );

        Assert.Contains("does not match expected issuer", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts OAuth metadata when code challenge methods are omitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AcceptsOAuthMetadataWhenCodeChallengeMethodsAreOmitted()
    {
        var fetch = new MockFetch().ResolveOnce(
            MockFetch.Json(
                OAuthTestHelpers.Obj(
                    """
                    {
                      "issuer": "https://auth.example.com",
                      "authorization_endpoint": "https://auth.example.com/authorize",
                      "token_endpoint": "https://auth.example.com/token",
                      "registration_endpoint": "https://auth.example.com/register",
                      "response_types_supported": ["code"]
                    }
                    """
                )
            )
        );

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            "https://auth.example.com",
            fetch
        );

        var oauth = Assert.IsType<OAuthMetadata>(metadata);
        Assert.Equal("https://auth.example.com/authorize", oauth.AuthorizationEndpoint);
        Assert.Equal("https://auth.example.com", oauth.Issuer);
        Assert.Equal("https://auth.example.com/register", oauth.RegistrationEndpoint);
        Assert.Equal(["code"], oauth.ResponseTypesSupported);
        Assert.Equal("https://auth.example.com/token", oauth.TokenEndpoint);
        Assert.Null(oauth.CodeChallengeMethodsSupported);
        Assert.Null(oauth.GrantTypesSupported);
        Assert.Null(oauth.ScopesSupported);
        Assert.Null(oauth.TokenEndpointAuthMethodsSupported);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "tries URLs in order and returns first successful metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task TriesUrLsInOrderAndReturnsFirstSuccessfulMetadata()
    {
        // The first OAuth URL fails with 404. The second OAuth URL (root) succeeds.
        var fetch = new MockFetch()
            .ResolveOnce(MockFetch.Status(404))
            .ResolveOnce(MockFetch.Json(ValidOAuthMetadata()));

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            "https://auth.example.com/tenant1",
            fetch
        );

        AssertMatches(ValidOAuthMetadata(), metadata);

        // It tried the URLs in the correct order.
        Assert.Equal(2, fetch.Calls.Count);
        Assert.Equal(
            "https://auth.example.com/.well-known/oauth-authorization-server/tenant1",
            fetch.Calls[0].Url
        );
        Assert.Equal(
            "https://auth.example.com/.well-known/oauth-authorization-server",
            fetch.Calls[1].Url
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects OAuth metadata when issuer does not match discovery issuer",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsOAuthMetadataWhenIssuerDoesNotMatchDiscoveryIssuer()
    {
        var fetch = new MockFetch().ResolveOnce(
            MockFetch.Json(With(ValidOAuthMetadata(), "issuer", "https://login.real-idp.com"))
        );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverAuthorizationServerMetadataAsync(
                "https://attacker.example/tenantA",
                fetch
            )
        );

        Assert.Contains("does not match expected issuer", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects OIDC metadata when issuer does not match discovery issuer",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsOidcMetadataWhenIssuerDoesNotMatchDiscoveryIssuer()
    {
        var fetch = new MockFetch()
            .ResolveOnce(MockFetch.Status(404))
            .ResolveOnce(
                MockFetch.Json(With(ValidOpenIdMetadata(), "issuer", "https://login.real-idp.com"))
            );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverAuthorizationServerMetadataAsync("https://auth.example.com", fetch)
        );

        Assert.Contains("does not match expected issuer", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws error when OIDC provider does not support S256 PKCE",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsErrorWhenOidcProviderDoesNotSupportS256Pkce()
    {
        // OAuth discovery fails. OpenID Connect discovery succeeds but without S256 support.
        var invalidOpenIdMetadata = With(
            ValidOpenIdMetadata(),
            "code_challenge_methods_supported",
            new JsonArray("plain")
        );
        var fetch = new MockFetch()
            .ResolveOnce(MockFetch.Status(404))
            .ResolveOnce(MockFetch.Json(invalidOpenIdMetadata));

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverAuthorizationServerMetadataAsync("https://auth.example.com", fetch)
        );

        Assert.Contains(
            "does not support S256 code challenge method required by MCP specification",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "continues on 4xx errors", Coverage = UpstreamCoverage.Covered)]
    public async Task ContinuesOn4xxErrors()
    {
        var fetch = new MockFetch()
            .ResolveOnce(MockFetch.Status(400))
            .ResolveOnce(MockFetch.Json(ValidOpenIdMetadata()));

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            "https://auth.example.com",
            fetch
        );

        AssertMatches(ValidOpenIdMetadata(), metadata);
        Assert.IsType<OpenIdProviderDiscoveryMetadata>(metadata);
    }

    [Fact]
    [UpstreamTest(Prefix + "throws on non-4xx errors", Coverage = UpstreamCoverage.Covered)]
    public async Task ThrowsOnNon4xxErrors()
    {
        var fetch = new MockFetch().ResolveOnce(MockFetch.Status(500));

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.DiscoverAuthorizationServerMetadataAsync("https://mcp.example.com", fetch)
        );

        Assert.Contains("HTTP 500", error.Message);
    }

    [Fact]
    [UpstreamTest(Prefix + "handles CORS errors with retry", Coverage = UpstreamCoverage.Covered)]
    public async Task HandlesCorsErrorsWithRetry()
    {
        // The first call fails with CORS. The retry without headers succeeds.
        var fetch = new MockFetch()
            .RejectOnce(new HttpRequestException("CORS error"))
            .ResolveOnce(MockFetch.Json(ValidOAuthMetadata()));

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            "https://auth.example.com",
            fetch
        );

        AssertMatches(ValidOAuthMetadata(), metadata);
        Assert.Equal(2, fetch.Calls.Count);

        // The first call has headers.
        Assert.NotNull(fetch.Calls[0].Header("MCP-Protocol-Version"));

        // The second call has no headers (CORS retry).
        Assert.Empty(fetch.Calls[1].Request.Headers.Entries());
    }

    [Fact]
    [UpstreamTest(Prefix + "supports custom fetch function", Coverage = UpstreamCoverage.Covered)]
    public async Task SupportsCustomFetchFunction()
    {
        var mockFetch = new MockFetch();
        var customFetch = new MockFetch().Resolve(MockFetch.Json(ValidOAuthMetadata()));

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            "https://auth.example.com",
            customFetch
        );

        AssertMatches(ValidOAuthMetadata(), metadata);
        Assert.Single(customFetch.Calls);
        Assert.Empty(mockFetch.Calls);
    }

    [Fact]
    [UpstreamTest(Prefix + "supports custom protocol version", Coverage = UpstreamCoverage.Covered)]
    public async Task SupportsCustomProtocolVersion()
    {
        var fetch = new MockFetch().ResolveOnce(MockFetch.Json(ValidOAuthMetadata()));

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            "https://auth.example.com",
            fetch,
            protocolVersion: "2025-01-01"
        );

        AssertMatches(ValidOAuthMetadata(), metadata);
        var headers = fetch.Calls[0].Request.Headers;
        Assert.Single(headers.Entries());
        Assert.Equal("2025-01-01", headers.Get("MCP-Protocol-Version"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns undefined when all URLs fail with CORS errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsUndefinedWhenAllUrlsFailWithCorsErrors()
    {
        // All fetch attempts fail with CORS errors.
        var fetch = new MockFetch().Reject(new HttpRequestException("CORS error"));

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            "https://auth.example.com/tenant1",
            fetch
        );

        Assert.Null(metadata);

        // All discovery URLs were attempted: 4 URLs x 2 attempts each (with and without headers).
        Assert.Equal(8, fetch.Calls.Count);
    }
}
