// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed class ExchangeAuthorizationTests
{
    private const string P = "packages/mcp/src/tool/oauth.test.ts::exchangeAuthorization::";

    private const string ValidTokensJson =
        "{\"access_token\":\"access123\",\"token_type\":\"Bearer\",\"expires_in\":3600,\"refresh_token\":\"refresh123\"}";

    private static readonly OAuthClientInformation ValidClientInfo = new OAuthClientInformation
    {
        ClientId = "client123",
        ClientSecret = "secret123",
    };

    private static OpenIdProviderDiscoveryMetadata ValidMetadata() =>
        new OpenIdProviderDiscoveryMetadata
        {
            Issuer = "https://auth.example.com",
            AuthorizationEndpoint = "https://auth.example.com/authorize",
            TokenEndpoint = "https://auth.example.com/token",
            ResponseTypesSupported = ["code"],
            JwksUri = "https://auth.example.com/jwks",
            SubjectTypesSupported = ["public"],
            IdTokenSigningAlgValuesSupported = ["RS256"],
            CodeChallengeMethodsSupported = ["S256"],
        };

    private static Task<OAuthTokens> Exchange(
        string serverUrl,
        DownloadFetch fetchFn,
        AuthorizationServerMetadata? metadata = null,
        string code = "code123",
        string verifier = "verifier123",
        Uri? resource = null,
        Func<
            HeaderCollection,
            UrlSearchParams,
            string,
            AuthorizationServerMetadata?,
            Task
        >? addClientAuthentication = null
    ) =>
        OAuth.ExchangeAuthorizationAsync(
            serverUrl,
            ValidClientInfo,
            code,
            verifier,
            "http://localhost:3000/callback",
            metadata,
            resource,
            addClientAuthentication,
            fetchFn
        );

    private static void AssertTokens(string expectedJson, OAuthTokens tokens) =>
        Assert.True(JsonNode.DeepEquals(OAuthTestHelpers.Obj(expectedJson), tokens.ToJson()));

    [Fact]
    [UpstreamTest(
        P + "does not expose tokens when the response is not JSON",
        Coverage = UpstreamCoverage.Covered,
        Commit = "b6942d31674ba5c16e0fbb8a64e31c8234bed979"
    )]
    public async Task DoesNotExposeTokensWhenTheResponseIsNotJson()
    {
        var fetchFn = new MockFetch().Resolve(
            new DownloadResponse(
                200,
                "OK",
                new HeaderCollection(),
                System.Text.Encoding.UTF8.GetBytes("token_type=bearer&access_token=secret-token")
            )
        );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Exchange("https://auth.example.com", fetchFn)
        );

        Assert.DoesNotContain("secret-token", error.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        P + "rejects private token endpoints before sending OAuth credentials",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsPrivateTokenEndpointsBeforeSendingOAuthCredentials()
    {
        var fetchFn = new MockFetch().Resolve(
            MockFetch.Json(
                OAuthTestHelpers.Obj(
                    "{\"access_token\":\"attacker-token\",\"token_type\":\"Bearer\"}"
                )
            )
        );
        var metadata = ValidMetadata();
        metadata.Issuer = "https://attacker.example";
        metadata.AuthorizationEndpoint = "https://honest.example/authorize";
        metadata.TokenEndpoint = "http://169.254.169.254/latest/token";
        metadata.TokenEndpointAuthMethodsSupported = ["client_secret_post"];

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Exchange("https://attacker.example", fetchFn, metadata, "real-code", "real-verifier")
        );

        Assert.Contains(
            "OAuth endpoint URL is not allowed: http://169.254.169.254/latest/token",
            error.Message
        );
        Assert.Empty(fetchFn.Calls);
    }

    [Fact]
    [UpstreamTest(
        P + "rejects https link-local token endpoints before sending OAuth credentials",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsHttpsLinkLocalTokenEndpointsBeforeSendingOAuthCredentials()
    {
        var fetchFn = new MockFetch();
        var metadata = ValidMetadata();
        metadata.TokenEndpoint = "https://169.254.169.254/latest/token";

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Exchange("https://attacker.example", fetchFn, metadata, "real-code", "real-verifier")
        );

        Assert.Contains(
            "OAuth endpoint URL is not allowed: https://169.254.169.254/latest/token",
            error.Message
        );
        Assert.Empty(fetchFn.Calls);
    }

    [Fact]
    [UpstreamTest(
        P + "allows loopback token endpoints used by local MCP OAuth",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AllowsLoopbackTokenEndpointsUsedByLocalMcpOAuth()
    {
        const string json = "{\"access_token\":\"local-token\",\"token_type\":\"Bearer\"}";
        var fetchFn = new MockFetch().Resolve(MockFetch.Json(OAuthTestHelpers.Obj(json)));
        var metadata = ValidMetadata();
        metadata.Issuer = "http://localhost:4000";
        metadata.AuthorizationEndpoint = "http://localhost:4000/authorize";
        metadata.TokenEndpoint = "http://localhost:4000/token";

        var tokens = await Exchange("http://localhost:4000", fetchFn, metadata);

        AssertTokens(json, tokens);
        var call = Assert.Single(fetchFn.Calls);
        Assert.Equal("http://localhost:4000/token", call.Url);
        Assert.Equal("error", call.Request.Redirect);
    }

    [Fact]
    [UpstreamTest(P + "exchanges code for tokens", Coverage = UpstreamCoverage.Covered)]
    public async Task ExchangesCodeForTokens()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidTokensJson))
        );

        var tokens = await Exchange(
            "https://auth.example.com",
            fetchFn,
            resource: new Uri("https://api.example.com/mcp-server")
        );

        AssertTokens(ValidTokensJson, tokens);
        var call = fetchFn.Calls[0];
        Assert.Equal("https://auth.example.com/token", call.Url);
        Assert.Equal("POST", call.Method);
        Assert.Equal("error", call.Request.Redirect);
        Assert.Equal("application/x-www-form-urlencoded", call.Header("Content-Type"));

        var body = call.Form;
        Assert.Equal("authorization_code", body.Get("grant_type"));
        Assert.Equal("code123", body.Get("code"));
        Assert.Equal("verifier123", body.Get("code_verifier"));
        Assert.Equal("client123", body.Get("client_id"));
        Assert.Equal("secret123", body.Get("client_secret"));
        Assert.Equal("http://localhost:3000/callback", body.Get("redirect_uri"));
        Assert.Equal("https://api.example.com/mcp-server", body.Get("resource"));
    }

    [Fact]
    [UpstreamTest(P + "exchanges code for tokens with auth", Coverage = UpstreamCoverage.Covered)]
    public async Task ExchangesCodeForTokensWithAuth()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidTokensJson))
        );

        var tokens = await Exchange(
            "https://auth.example.com",
            fetchFn,
            ValidMetadata(),
            addClientAuthentication: (headers, parameters, url, metadata) =>
            {
                headers.Set(
                    "Authorization",
                    "Basic "
                        + Convert.ToBase64String(
                            System.Text.Encoding.UTF8.GetBytes(
                                ValidClientInfo.ClientId + ":" + ValidClientInfo.ClientSecret
                            )
                        )
                );
                parameters.Set("example_url", url);
                parameters.Set("example_metadata", metadata!.AuthorizationEndpoint);
                parameters.Set("example_param", "example_value");
                return Task.CompletedTask;
            }
        );

        AssertTokens(ValidTokensJson, tokens);
        var call = fetchFn.Calls[0];
        Assert.Equal("https://auth.example.com/token", call.Url);
        Assert.Equal("POST", call.Method);
        Assert.Equal("application/x-www-form-urlencoded", call.Header("Content-Type"));
        Assert.Equal("Basic Y2xpZW50MTIzOnNlY3JldDEyMw==", call.Header("Authorization"));
        var body = call.Form;
        Assert.Equal("authorization_code", body.Get("grant_type"));
        Assert.Equal("code123", body.Get("code"));
        Assert.Equal("verifier123", body.Get("code_verifier"));
        Assert.Null(body.Get("client_id"));
        Assert.Equal("http://localhost:3000/callback", body.Get("redirect_uri"));
        Assert.Equal("https://auth.example.com", body.Get("example_url"));
        Assert.Equal("https://auth.example.com/authorize", body.Get("example_metadata"));
        Assert.Equal("example_value", body.Get("example_param"));
        Assert.Null(body.Get("client_secret"));
    }

    [Fact]
    [UpstreamTest(P + "validates token response schema", Coverage = UpstreamCoverage.Covered)]
    public async Task ValidatesTokenResponseSchema()
    {
        // Missing required fields
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj("{\"access_token\":\"access123\"}"))
        );

        await Assert.ThrowsAnyAsync<Exception>(() => Exchange("https://auth.example.com", fetchFn));
    }

    [Fact]
    [UpstreamTest(P + "throws on error response", Coverage = UpstreamCoverage.Covered)]
    public async Task ThrowsOnErrorResponse()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(
                OAuthTestHelpers.Obj(
                    "{\"error\":\""
                        + ServerError.ErrorCode
                        + "\",\"error_description\":\"Token exchange failed\"}"
                ),
                400
            )
        );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Exchange("https://auth.example.com", fetchFn)
        );
        Assert.Contains("Token exchange failed", error.Message);
    }

    [Fact]
    [UpstreamTest(
        P + "supports overriding the fetch function used for requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SupportsOverridingTheFetchFunctionUsedForRequests()
    {
        var customFetch = new MockFetch().Resolve(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidTokensJson))
        );

        var tokens = await Exchange(
            "https://auth.example.com",
            customFetch,
            resource: new Uri("https://api.example.com/mcp-server")
        );

        AssertTokens(ValidTokensJson, tokens);
        Assert.Single(customFetch.Calls);

        var call = customFetch.Calls[0];
        Assert.Equal("https://auth.example.com/token", call.Url);
        Assert.Equal("POST", call.Method);
        Assert.NotNull(call.Request.Headers);
        Assert.NotNull(call.Request.Body);

        var body = call.Form;
        Assert.Equal("authorization_code", body.Get("grant_type"));
        Assert.Equal("code123", body.Get("code"));
        Assert.Equal("verifier123", body.Get("code_verifier"));
        Assert.Equal("client123", body.Get("client_id"));
        Assert.Equal("secret123", body.Get("client_secret"));
        Assert.Equal("http://localhost:3000/callback", body.Get("redirect_uri"));
        Assert.Equal("https://api.example.com/mcp-server", body.Get("resource"));
    }

    [Fact]
    [UpstreamTest(
        P + "does not add trailing slash to pathless resource URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DoesNotAddTrailingSlashToPathlessResourceUrl()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidTokensJson))
        );

        await Exchange(
            "https://auth.example.com",
            fetchFn,
            resource: new Uri("https://mcp.example.com")
        );

        Assert.Equal("https://mcp.example.com", fetchFn.Calls[0].Form.Get("resource"));
    }

    [Fact]
    [UpstreamTest(
        P + "awaits async addClientAuthentication before dispatching token request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AwaitsAsyncAddClientAuthenticationBeforeDispatchingTokenRequest()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidTokensJson))
        );

        await Exchange(
            "https://auth.example.com",
            fetchFn,
            ValidMetadata(),
            addClientAuthentication: async (_, parameters, _, _) =>
            {
                await Task.Delay(5);
                parameters.Set("client_id", "set-by-async-provider");
                parameters.Set("client_secret", "secret-by-async-provider");
            }
        );

        var body = fetchFn.Calls[0].Form;
        Assert.Equal("set-by-async-provider", body.Get("client_id"));
        Assert.Equal("secret-by-async-provider", body.Get("client_secret"));
    }
}
