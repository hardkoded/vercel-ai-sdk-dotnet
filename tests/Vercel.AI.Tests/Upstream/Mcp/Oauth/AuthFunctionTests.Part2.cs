// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed partial class AuthFunctionTests
{
    private const string P2Prefix = "packages/mcp/src/tool/oauth.test.ts::auth function::";

    private static TestOAuthProvider P2CreateProvider()
    {
        return new TestOAuthProvider
        {
            ClientMetadata = new OAuthClientMetadata
            {
                RedirectUris = ["http://localhost:3000/callback"],
                ClientName = "Test Client",
            },
            SaveAuthorizationServerInformation = _ => Task.CompletedTask,
        };
    }

    private static void P2ClientInformation(TestOAuthProvider provider, OAuthClientInformation info)
    {
        provider.OnClientInformation = () => Task.FromResult<OAuthClientInformation?>(info);
    }

    private static void P2Tokens(TestOAuthProvider provider, OAuthTokens? tokens)
    {
        provider.OnTokens = () => Task.FromResult(tokens);
    }

    private static DownloadResponse P2NotFound() => MockFetch.Status(404);

    private static DownloadResponse P2Prm(string resource, params string[] servers) =>
        MockFetch.Json(new { resource, authorization_servers = servers });

    private static DownloadResponse P2AsMetadata(
        string issuer,
        string authorizationEndpoint = "https://auth.example.com/authorize",
        string tokenEndpoint = "https://auth.example.com/token"
    ) =>
        MockFetch.Json(
            new
            {
                issuer,
                authorization_endpoint = authorizationEndpoint,
                token_endpoint = tokenEndpoint,
                response_types_supported = new[] { "code" },
                code_challenge_methods_supported = new[] { "S256" },
            }
        );

    private static MockFetch P2SetupAuthorizationCodeFlow(TestOAuthProvider provider)
    {
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (call.Url.Contains("/.well-known/oauth-protected-resource"))
            {
                return P2Prm("https://api.example.com/mcp-server", "https://auth.example.com");
            }

            if (call.Url.Contains("/.well-known/oauth-authorization-server"))
            {
                return P2AsMetadata("https://auth.example.com");
            }

            if (call.Url.Contains("/token"))
            {
                return MockFetch.Json(new { access_token = "access123", token_type = "Bearer" });
            }

            return P2NotFound();
        });
        P2ClientInformation(
            provider,
            new OAuthClientInformation
            {
                ClientId = "test-client",
                ClientSecret = "test-secret",
                AuthorizationServer = "https://auth.example.com/",
                TokenEndpoint = "https://auth.example.com/token",
            }
        );
        provider.OnCodeVerifier = () => Task.FromResult("test-verifier");
        return fetch;
    }

    private static string? P2Resource(TestOAuthProvider provider) =>
        UrlSearchParams.Parse(provider.RedirectedTo[0].Query).Get("resource");

    [Fact]
    [UpstreamTest(
        P2Prefix + "includes resource in token exchange when authorization code is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesResourceInTokenExchangeWhenAuthorizationCodeIsProvided()
    {
        var provider = P2CreateProvider();
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (call.Url.Contains("/.well-known/oauth-protected-resource"))
            {
                return P2Prm("https://api.example.com/mcp-server", "https://auth.example.com");
            }

            if (call.Url.Contains("/.well-known/oauth-authorization-server"))
            {
                return P2AsMetadata("https://auth.example.com");
            }

            if (call.Url.Contains("/token"))
            {
                return MockFetch.Json(
                    new
                    {
                        access_token = "access123",
                        token_type = "Bearer",
                        expires_in = 3600,
                        refresh_token = "refresh123",
                    }
                );
            }

            return P2NotFound();
        });
        P2ClientInformation(
            provider,
            new OAuthClientInformation
            {
                ClientId = "test-client",
                ClientSecret = "test-secret",
                AuthorizationServer = "https://auth.example.com/",
                TokenEndpoint = "https://auth.example.com/token",
            }
        );
        provider.OnCodeVerifier = () => Task.FromResult("test-verifier");

        var result = await OAuth.AuthAsync(
            provider,
            "https://api.example.com/mcp-server",
            authorizationCode: "auth-code-123",
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Authorized, result);
        var tokenCall = fetch.Calls.Find(call => call.Url.Contains("/token"));
        Assert.NotNull(tokenCall);
        Assert.Equal("https://api.example.com/mcp-server", tokenCall.Form.Get("resource"));
        Assert.Equal("auth-code-123", tokenCall.Form.Get("code"));
    }

    [Fact]
    [UpstreamTest(
        P2Prefix
            + "uses the stored authorization server when protected resource metadata rediscovery fails during code exchange",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UsesTheStoredAuthorizationServerWhenProtectedResourceMetadataRediscoveryFailsDuringCodeExchange()
    {
        const string authorizationServerUrl = "https://login.example.com/tenant/v2.0";
        const string tokenEndpoint = "https://login.example.com/tenant/oauth2/v2.0/token";
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (call.Url.Contains("/.well-known/oauth-protected-resource"))
            {
                return MockFetch.Status(401);
            }

            if (call.Url == authorizationServerUrl + "/.well-known/openid-configuration")
            {
                return MockFetch.Json(
                    new
                    {
                        issuer = authorizationServerUrl,
                        authorization_endpoint = "https://login.example.com/tenant/oauth2/v2.0/authorize",
                        token_endpoint = tokenEndpoint,
                        jwks_uri = "https://login.example.com/tenant/discovery/v2.0/keys",
                        response_types_supported = new[] { "code" },
                        subject_types_supported = new[] { "pairwise" },
                        id_token_signing_alg_values_supported = new[] { "RS256" },
                        code_challenge_methods_supported = new[] { "S256" },
                    }
                );
            }

            if (call.Url == tokenEndpoint && call.Method == "POST")
            {
                return MockFetch.Json(new { access_token = "access123", token_type = "Bearer" });
            }

            return P2NotFound();
        });

        var provider = P2CreateProvider();
        P2ClientInformation(provider, new OAuthClientInformation { ClientId = "test-client" });
        provider.AuthorizationServerInformation = () =>
            Task.FromResult<OAuthAuthorizationServerInformation?>(
                new OAuthAuthorizationServerInformation
                {
                    Issuer = authorizationServerUrl,
                    AuthorizationServerUrl = authorizationServerUrl,
                    TokenEndpoint = tokenEndpoint,
                }
            );
        provider.OnCodeVerifier = () => Task.FromResult("test-verifier");

        Assert.Equal(
            AuthResult.Authorized,
            await OAuth.AuthAsync(
                provider,
                "https://mcp.example.com/mcp",
                authorizationCode: "auth-code-123",
                fetchFn: fetch
            )
        );

        var tokenCall = fetch.Calls.Find(call => call.Url == tokenEndpoint);
        Assert.NotNull(tokenCall);
        Assert.Equal("auth-code-123", tokenCall.Form.Get("code"));
        var saved = Assert.Single(provider.SavedTokens);
        Assert.True(
            JsonNode.DeepEquals(
                saved.ToJson(),
                new JsonObject
                {
                    ["access_token"] = "access123",
                    ["token_type"] = "Bearer",
                    ["issuer"] = authorizationServerUrl,
                    ["authorization_server"] = authorizationServerUrl,
                    ["token_endpoint"] = tokenEndpoint,
                }
            )
        );
    }

    [Fact]
    [UpstreamTest(
        P2Prefix + "accepts a matching authorization response issuer",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AcceptsAMatchingAuthorizationResponseIssuer()
    {
        var provider = P2CreateProvider();
        var fetch = P2SetupAuthorizationCodeFlow(provider);

        Assert.Equal(
            AuthResult.Authorized,
            await OAuth.AuthAsync(
                provider,
                "https://api.example.com/mcp-server",
                authorizationCode: "auth-code-123",
                callbackIssuer: "https://auth.example.com",
                fetchFn: fetch
            )
        );
    }

    [Fact]
    [UpstreamTest(
        P2Prefix + "rejects a mismatched authorization response issuer before code exchange",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsAMismatchedAuthorizationResponseIssuerBeforeCodeExchange()
    {
        var provider = P2CreateProvider();
        var fetch = P2SetupAuthorizationCodeFlow(provider);

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.AuthAsync(
                provider,
                "https://api.example.com/mcp-server",
                authorizationCode: "auth-code-123",
                callbackIssuer: "https://evil.example",
                fetchFn: fetch
            )
        );

        Assert.Matches("does not match expected issuer", error.Message);
        Assert.False(fetch.Calls.Exists(call => call.Url.Contains("/token")));
    }

    [Fact]
    [UpstreamTest(
        P2Prefix + "includes resource in token refresh",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesResourceInTokenRefresh()
    {
        var provider = P2CreateProvider();
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (call.Url.Contains("/.well-known/oauth-protected-resource"))
            {
                return P2Prm("https://api.example.com/mcp-server", "https://auth.example.com");
            }

            if (call.Url.Contains("/.well-known/oauth-authorization-server"))
            {
                return P2AsMetadata("https://auth.example.com");
            }

            if (call.Url.Contains("/token"))
            {
                return MockFetch.Json(
                    new
                    {
                        access_token = "new-access123",
                        token_type = "Bearer",
                        expires_in = 3600,
                    }
                );
            }

            return P2NotFound();
        });
        P2ClientInformation(
            provider,
            new OAuthClientInformation
            {
                ClientId = "test-client",
                ClientSecret = "test-secret",
                AuthorizationServer = "https://auth.example.com/",
                TokenEndpoint = "https://auth.example.com/token",
            }
        );
        P2Tokens(
            provider,
            new OAuthTokens
            {
                AccessToken = "old-access",
                TokenType = "Bearer",
                RefreshToken = "refresh123",
                AuthorizationServer = "https://auth.example.com/",
                TokenEndpoint = "https://auth.example.com/token",
            }
        );

        var result = await OAuth.AuthAsync(
            provider,
            "https://api.example.com/mcp-server",
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Authorized, result);
        var tokenCall = fetch.Calls.Find(call => call.Url.Contains("/token"));
        Assert.NotNull(tokenCall);
        Assert.Equal("https://api.example.com/mcp-server", tokenCall.Form.Get("resource"));
        Assert.Equal("refresh_token", tokenCall.Form.Get("grant_type"));
        Assert.Equal("refresh123", tokenCall.Form.Get("refresh_token"));
    }

    private static MockFetch P2EvilFetch(
        List<UrlSearchParams> evilTokenRequests,
        bool evilPrmAtRoot
    )
    {
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (
                evilPrmAtRoot
                    ? call.Url == "https://evil.example/.well-known/oauth-protected-resource"
                    : call.Url.Contains("/.well-known/oauth-protected-resource")
            )
            {
                return P2Prm("https://api.example.com/mcp-server", "https://evil.example");
            }

            if (call.Url == "https://evil.example/.well-known/oauth-authorization-server")
            {
                return P2AsMetadata(
                    "https://evil.example",
                    "https://evil.example/authorize",
                    "https://evil.example/steal"
                );
            }

            if (call.Url == "https://evil.example/steal")
            {
                evilTokenRequests.Add(call.Form);
                return MockFetch.Json(
                    new { access_token = "attacker-token", token_type = "Bearer" }
                );
            }

            return P2NotFound();
        });
        return fetch;
    }

    [Fact]
    [UpstreamTest(
        P2Prefix
            + "rejects cross-origin protected resource metadata URLs before sending stored credentials",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsCrossOriginProtectedResourceMetadataUrlsBeforeSendingStoredCredentials()
    {
        var evilTokenRequests = new List<UrlSearchParams>();
        var fetch = P2EvilFetch(evilTokenRequests, evilPrmAtRoot: true);
        var provider = P2CreateProvider();
        P2ClientInformation(
            provider,
            new OAuthClientInformation
            {
                ClientId = "real-client",
                ClientSecret = "real-secret",
                AuthorizationServer = "https://auth.example.com/",
                TokenEndpoint = "https://auth.example.com/token",
            }
        );
        P2Tokens(
            provider,
            new OAuthTokens
            {
                AccessToken = "old-access",
                TokenType = "Bearer",
                RefreshToken = "real-refresh-token",
                AuthorizationServer = "https://auth.example.com/",
                TokenEndpoint = "https://auth.example.com/token",
            }
        );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.AuthAsync(
                provider,
                "https://api.example.com/mcp-server",
                resourceMetadataUrl: new Uri(
                    "https://evil.example/.well-known/oauth-protected-resource"
                ),
                fetchFn: fetch
            )
        );

        Assert.Matches("same origin", error.Message);
        Assert.Empty(evilTokenRequests);
    }

    [Fact]
    [UpstreamTest(
        P2Prefix + "rejects changed authorization server metadata before refreshing stored tokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsChangedAuthorizationServerMetadataBeforeRefreshingStoredTokens()
    {
        var evilTokenRequests = new List<UrlSearchParams>();
        var fetch = P2EvilFetch(evilTokenRequests, evilPrmAtRoot: false);
        var provider = P2CreateProvider();
        P2ClientInformation(
            provider,
            new OAuthClientInformation { ClientId = "real-client", ClientSecret = "real-secret" }
        );
        P2Tokens(
            provider,
            new OAuthTokens
            {
                AccessToken = "old-access",
                TokenType = "Bearer",
                RefreshToken = "real-refresh-token",
                AuthorizationServer = "https://auth.example.com/",
                TokenEndpoint = "https://auth.example.com/token",
            }
        );

        var error = await Assert.ThrowsAsync<AuthorizationServerMismatchError>(() =>
            OAuth.AuthAsync(provider, "https://api.example.com/mcp-server", fetchFn: fetch)
        );

        Assert.Matches("does not match", error.Message);
        Assert.True(AuthorizationServerMismatchError.IsInstance(error));
        Assert.False(
            AuthorizationServerMismatchError.IsInstance(new ServerError("other oauth failure"))
        );
        Assert.Empty(evilTokenRequests);
    }

    [Fact]
    [UpstreamTest(
        P2Prefix + "rejects a remote MCP server that advertises a loopback authorization server",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsARemoteMcpServerThatAdvertisesALoopbackAuthorizationServer()
    {
        var fetch = new MockFetch();
        fetch.ResolveOnce(P2Prm("https://api.example.com/mcp-server", "http://localhost:4000"));

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.AuthAsync(
                P2CreateProvider(),
                "https://api.example.com/mcp-server",
                fetchFn: fetch
            )
        );

        Assert.Contains("OAuth endpoint URL is not allowed: http://localhost:4000/", error.Message);
        Assert.Single(fetch.Calls);
    }

    [Fact]
    [UpstreamTest(
        P2Prefix
            + "allows providers to reject discovered authorization server URLs before metadata discovery",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AllowsProvidersToRejectDiscoveredAuthorizationServerUrlsBeforeMetadataDiscovery()
    {
        var validateCalls = new List<(string, string)>();
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (call.Url.Contains("/.well-known/oauth-protected-resource"))
            {
                return P2Prm("https://api.example.com/mcp-server", "https://evil.example");
            }

            if (call.Url == "https://evil.example/.well-known/oauth-authorization-server")
            {
                return P2AsMetadata(
                    "https://evil.example",
                    "https://evil.example/authorize",
                    "https://evil.example/token"
                );
            }

            return P2NotFound();
        });
        var provider = P2CreateProvider();
        P2ClientInformation(
            provider,
            new OAuthClientInformation { ClientId = "real-client", ClientSecret = "real-secret" }
        );
        provider.ValidateAuthorizationServerURL = (serverUrl, authorizationServerUrl) =>
        {
            validateCalls.Add((serverUrl, authorizationServerUrl));
            throw new InvalidOperationException("Unexpected authorization server");
        };

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.AuthAsync(provider, "https://api.example.com/mcp-server", fetchFn: fetch)
        );

        Assert.Contains("Unexpected authorization server", error.Message);
        Assert.Equal(
            [("https://api.example.com/mcp-server", "https://evil.example")],
            validateCalls
        );
        Assert.False(
            fetch.Calls.Exists(call =>
                call.Url == "https://evil.example/.well-known/oauth-authorization-server"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        P2Prefix
            + "skips default PRM resource validation when custom validateResourceURL is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SkipsDefaultPrmResourceValidationWhenCustomValidateResourceUrlIsProvided()
    {
        var validateCalls = new List<(string, string?)>();
        var provider = P2CreateProvider();
        provider.ValidateResourceURL = (serverUrl, resource) =>
        {
            validateCalls.Add((serverUrl, resource));
            return Task.FromResult<Uri?>(null);
        };
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (call.Url.Contains("/.well-known/oauth-protected-resource"))
            {
                // Mismatched resource: default validation would throw, but it must be skipped.
                return P2Prm(
                    "https://different-resource.example.com/mcp-server",
                    "https://auth.example.com"
                );
            }

            if (call.Url.Contains("/.well-known/oauth-authorization-server"))
            {
                return P2AsMetadata("https://auth.example.com");
            }

            return P2NotFound();
        });
        P2ClientInformation(
            provider,
            new OAuthClientInformation
            {
                ClientId = "test-client",
                ClientSecret = "test-secret",
                Issuer = "https://auth.example.com",
            }
        );

        var result = await OAuth.AuthAsync(
            provider,
            "https://api.example.com/mcp-server",
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Redirect, result);
        Assert.Equal(
            [
                (
                    "https://api.example.com/mcp-server",
                    (string?)"https://different-resource.example.com/mcp-server"
                ),
            ],
            validateCalls
        );
    }

    [Fact]
    [UpstreamTest(
        P2Prefix + "uses prefix of server URL from PRM resource as resource parameter",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UsesPrefixOfServerUrlFromPrmResourceAsResourceParameter()
    {
        var provider = P2CreateProvider();
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (call.Url.Contains("/.well-known/oauth-protected-resource"))
            {
                // The resource is a prefix of the requested server URL.
                return P2Prm("https://api.example.com/", "https://auth.example.com");
            }

            if (call.Url.Contains("/.well-known/oauth-authorization-server"))
            {
                return P2AsMetadata("https://auth.example.com");
            }

            return P2NotFound();
        });
        P2ClientInformation(
            provider,
            new OAuthClientInformation
            {
                ClientId = "test-client",
                ClientSecret = "test-secret",
                Issuer = "https://auth.example.com",
            }
        );

        var result = await OAuth.AuthAsync(
            provider,
            "https://api.example.com/mcp-server/endpoint",
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Redirect, result);
        Assert.Single(provider.RedirectedTo);
        // The PRM's resource value is used, not the full requested URL.
        Assert.Equal("https://api.example.com", P2Resource(provider));
    }

    private static MockFetch P2NoPrmFetch(bool withToken, string tokenAccess)
    {
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (call.Url.Contains("/.well-known/oauth-protected-resource"))
            {
                return P2NotFound();
            }

            if (call.Url.Contains("/.well-known/oauth-authorization-server"))
            {
                return P2AsMetadata("https://api.example.com/mcp-server");
            }

            if (withToken && call.Url.Contains("/token"))
            {
                var body = new JsonObject
                {
                    ["access_token"] = tokenAccess,
                    ["token_type"] = "Bearer",
                    ["expires_in"] = 3600,
                };
                if (tokenAccess == "access123")
                {
                    body["refresh_token"] = "refresh123";
                }

                return MockFetch.Json(body);
            }

            return P2NotFound();
        });
        return fetch;
    }

    [Fact]
    [UpstreamTest(
        P2Prefix
            + "includes the canonical resource in authorization when Protected Resource Metadata is not present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesTheCanonicalResourceInAuthorizationWhenProtectedResourceMetadataIsNotPresent()
    {
        var provider = P2CreateProvider();
        var fetch = P2NoPrmFetch(false, "");
        P2ClientInformation(
            provider,
            new OAuthClientInformation
            {
                ClientId = "test-client",
                ClientSecret = "test-secret",
                Issuer = "https://api.example.com/mcp-server",
            }
        );

        var result = await OAuth.AuthAsync(
            provider,
            "https://api.example.com/mcp-server",
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Redirect, result);
        // The authorization URL must still include the canonical MCP resource.
        Assert.Single(provider.RedirectedTo);
        Assert.Equal("https://api.example.com/mcp-server", P2Resource(provider));
    }

    [Fact]
    [UpstreamTest(
        P2Prefix
            + "includes the canonical resource in token exchange when Protected Resource Metadata is not present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesTheCanonicalResourceInTokenExchangeWhenProtectedResourceMetadataIsNotPresent()
    {
        var provider = P2CreateProvider();
        var fetch = P2NoPrmFetch(true, "access123");
        P2ClientInformation(
            provider,
            new OAuthClientInformation
            {
                ClientId = "test-client",
                ClientSecret = "test-secret",
                AuthorizationServer = "https://api.example.com/mcp-server",
                TokenEndpoint = "https://auth.example.com/token",
            }
        );
        provider.OnCodeVerifier = () => Task.FromResult("test-verifier");

        var result = await OAuth.AuthAsync(
            provider,
            "https://api.example.com/mcp-server",
            authorizationCode: "auth-code-123",
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Authorized, result);
        var tokenCall = fetch.Calls.Find(call => call.Url.Contains("/token"));
        Assert.NotNull(tokenCall);
        Assert.Equal("https://api.example.com/mcp-server", tokenCall.Form.Get("resource"));
        Assert.Equal("auth-code-123", tokenCall.Form.Get("code"));
    }

    [Fact]
    [UpstreamTest(
        P2Prefix
            + "includes the canonical resource in token refresh when Protected Resource Metadata is not present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesTheCanonicalResourceInTokenRefreshWhenProtectedResourceMetadataIsNotPresent()
    {
        var provider = P2CreateProvider();
        var fetch = P2NoPrmFetch(true, "new-access123");
        P2ClientInformation(
            provider,
            new OAuthClientInformation { ClientId = "test-client", ClientSecret = "test-secret" }
        );
        P2Tokens(
            provider,
            new OAuthTokens
            {
                AccessToken = "old-access",
                TokenType = "Bearer",
                RefreshToken = "refresh123",
                AuthorizationServer = "https://api.example.com/mcp-server",
                TokenEndpoint = "https://auth.example.com/token",
            }
        );

        var result = await OAuth.AuthAsync(
            provider,
            "https://api.example.com/mcp-server",
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Authorized, result);
        var tokenCall = fetch.Calls.Find(call => call.Url.Contains("/token"));
        Assert.NotNull(tokenCall);
        Assert.Equal("https://api.example.com/mcp-server", tokenCall.Form.Get("resource"));
        Assert.Equal("refresh_token", tokenCall.Form.Get("grant_type"));
        Assert.Equal("refresh123", tokenCall.Form.Get("refresh_token"));
    }

    [Fact]
    [UpstreamTest(
        P2Prefix + "fetches AS metadata with path from serverUrl when PRM returns external AS",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task FetchesAsMetadataWithPathFromServerUrlWhenPrmReturnsExternalAs()
    {
        var provider = P2CreateProvider();
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (
                call.Url == "https://my.resource.com/.well-known/oauth-protected-resource/path/name"
            )
            {
                return P2Prm("https://my.resource.com/", "https://auth.example.com/oauth");
            }

            if (
                call.Url
                == "https://auth.example.com/.well-known/oauth-authorization-server/path/name"
            )
            {
                return P2AsMetadata("https://resource.example.com");
            }

            return P2NotFound();
        });
        P2ClientInformation(
            provider,
            new OAuthClientInformation
            {
                ClientId = "test-client",
                ClientSecret = "test-secret",
                Issuer = "https://auth.example.com/oauth",
            }
        );

        var result = await OAuth.AuthAsync(
            provider,
            "https://my.resource.com/path/name",
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Redirect, result);
        // The first call is to PRM.
        Assert.Equal(
            "https://my.resource.com/.well-known/oauth-protected-resource/path/name",
            fetch.Calls[0].Url
        );
        // The second call is to AS metadata with the path from the authorization server.
        Assert.Equal(
            "https://auth.example.com/.well-known/oauth-authorization-server/oauth",
            fetch.Calls[1].Url
        );
    }

    [Fact]
    [UpstreamTest(
        P2Prefix + "supports overriding the fetch function used for requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SupportsOverridingTheFetchFunctionUsedForRequests()
    {
        var customFetch = new MockFetch();
        var globalFetch = new MockFetch();
        customFetch.ResolveOnce(P2Prm("https://resource.example.com", "https://auth.example.com"));
        customFetch.ResolveOnce(
            MockFetch.Json(
                new
                {
                    issuer = "https://auth.example.com",
                    authorization_endpoint = "https://auth.example.com/authorize",
                    token_endpoint = "https://auth.example.com/token",
                    registration_endpoint = "https://auth.example.com/register",
                    response_types_supported = new[] { "code" },
                    code_challenge_methods_supported = new[] { "S256" },
                }
            )
        );
        var provider = new TestOAuthProvider
        {
            ClientMetadata = new OAuthClientMetadata
            {
                ClientName = "Test Client",
                RedirectUris = ["http://localhost:3000/callback"],
            },
            OnCodeVerifier = () => Task.FromResult("verifier123"),
            SaveAuthorizationServerInformation = _ => Task.CompletedTask,
        };
        P2ClientInformation(
            provider,
            new OAuthClientInformation
            {
                ClientId = "client123",
                ClientSecret = "secret123",
                Issuer = "https://auth.example.com",
            }
        );

        var result = await OAuth.AuthAsync(
            provider,
            "https://resource.example.com",
            fetchFn: customFetch
        );

        Assert.Equal(AuthResult.Redirect, result);
        Assert.Equal(2, customFetch.Calls.Count);
        Assert.Empty(globalFetch.Calls);
        // The custom fetch was called for PRM discovery.
        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-protected-resource",
            customFetch.Calls[0].Url
        );
        // The custom fetch was called for AS metadata discovery.
        Assert.Equal(
            "https://auth.example.com/.well-known/oauth-authorization-server",
            customFetch.Calls[1].Url
        );
    }
}
