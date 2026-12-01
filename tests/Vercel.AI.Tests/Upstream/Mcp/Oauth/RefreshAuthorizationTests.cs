// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed class RefreshAuthorizationTests
{
    private const string P = "packages/mcp/src/tool/oauth.test.ts::refreshAuthorization::";

    private const string ValidTokensJson =
        "{\"access_token\":\"newaccess123\",\"token_type\":\"Bearer\",\"expires_in\":3600}";

    private const string ValidTokensWithNewRefreshTokenJson =
        "{\"access_token\":\"newaccess123\",\"token_type\":\"Bearer\",\"expires_in\":3600,\"refresh_token\":\"newrefresh123\"}";

    private static readonly OAuthClientInformation ValidClientInfo = new OAuthClientInformation
    {
        ClientId = "client123",
        ClientSecret = "secret123",
    };

    private static OAuthMetadata ValidMetadata() =>
        new OAuthMetadata
        {
            Issuer = "https://auth.example.com",
            AuthorizationEndpoint = "https://auth.example.com/authorize",
            TokenEndpoint = "https://auth.example.com/token",
            ResponseTypesSupported = ["code"],
        };

    private static Task<OAuthTokens> Refresh(
        string serverUrl,
        DownloadFetch fetchFn,
        AuthorizationServerMetadata? metadata = null,
        string refreshToken = "refresh123",
        Uri? resource = null,
        Func<
            HeaderCollection,
            UrlSearchParams,
            string,
            AuthorizationServerMetadata?,
            Task
        >? addClientAuthentication = null
    ) =>
        OAuth.RefreshAuthorizationAsync(
            serverUrl,
            ValidClientInfo,
            refreshToken,
            metadata,
            resource,
            addClientAuthentication,
            fetchFn
        );

    private static void AssertTokens(JsonObject expected, OAuthTokens tokens) =>
        Assert.True(JsonNode.DeepEquals(expected, tokens.ToJson()));

    [Fact]
    [UpstreamTest(
        P + "exchanges refresh token for new tokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExchangesRefreshTokenForNewTokens()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidTokensWithNewRefreshTokenJson))
        );

        var tokens = await Refresh(
            "https://auth.example.com",
            fetchFn,
            resource: new Uri("https://api.example.com/mcp-server")
        );

        AssertTokens(OAuthTestHelpers.Obj(ValidTokensWithNewRefreshTokenJson), tokens);
        var call = fetchFn.Calls[0];
        Assert.Equal("https://auth.example.com/token", call.Url);
        Assert.Equal("POST", call.Method);
        Assert.Equal("error", call.Request.Redirect);
        Assert.Equal(2, call.Request.Headers.Entries().Count);
        Assert.Equal("application/x-www-form-urlencoded", call.Header("Content-Type"));
        Assert.Equal("application/json", call.Header("Accept"));

        var body = call.Form;
        Assert.Equal("refresh_token", body.Get("grant_type"));
        Assert.Equal("refresh123", body.Get("refresh_token"));
        Assert.Equal("client123", body.Get("client_id"));
        Assert.Equal("secret123", body.Get("client_secret"));
        Assert.Equal("https://api.example.com/mcp-server", body.Get("resource"));
    }

    [Fact]
    [UpstreamTest(
        P + "exchanges refresh token for new tokens with auth",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExchangesRefreshTokenForNewTokensWithAuth()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidTokensWithNewRefreshTokenJson))
        );

        var tokens = await Refresh(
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
                parameters.Set("example_metadata", metadata?.AuthorizationEndpoint ?? "?");
                parameters.Set("example_param", "example_value");
                return Task.CompletedTask;
            }
        );

        AssertTokens(OAuthTestHelpers.Obj(ValidTokensWithNewRefreshTokenJson), tokens);
        var call = fetchFn.Calls[0];
        Assert.Equal("https://auth.example.com/token", call.Url);
        Assert.Equal("POST", call.Method);
        Assert.Equal("application/x-www-form-urlencoded", call.Header("Content-Type"));
        Assert.Equal("Basic Y2xpZW50MTIzOnNlY3JldDEyMw==", call.Header("Authorization"));
        var body = call.Form;
        Assert.Equal("refresh_token", body.Get("grant_type"));
        Assert.Equal("refresh123", body.Get("refresh_token"));
        Assert.Null(body.Get("client_id"));
        Assert.Equal("https://auth.example.com", body.Get("example_url"));
        Assert.Equal("https://auth.example.com/authorize", body.Get("example_metadata"));
        Assert.Equal("example_value", body.Get("example_param"));
        Assert.Null(body.Get("client_secret"));
    }

    [Fact]
    [UpstreamTest(
        P
            + "exchanges refresh token for new tokens and keep existing refresh token if none is returned",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExchangesRefreshTokenForNewTokensAndKeepExistingRefreshTokenIfNoneIsReturned()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidTokensJson))
        );

        var refreshToken = "refresh123";
        var tokens = await Refresh("https://auth.example.com", fetchFn, refreshToken: refreshToken);

        var expected = OAuthTestHelpers.Obj(ValidTokensJson);
        expected["refresh_token"] = refreshToken;
        AssertTokens(expected, tokens);
    }

    [Fact]
    [UpstreamTest(P + "validates token response schema", Coverage = UpstreamCoverage.Covered)]
    public async Task ValidatesTokenResponseSchema()
    {
        // Missing required fields
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj("{\"access_token\":\"newaccess123\"}"))
        );

        await Assert.ThrowsAnyAsync<Exception>(() => Refresh("https://auth.example.com", fetchFn));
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
                        + "\",\"error_description\":\"Token refresh failed\"}"
                ),
                400
            )
        );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Refresh("https://auth.example.com", fetchFn)
        );
        Assert.Contains("Token refresh failed", error.Message);
    }

    [Fact]
    [UpstreamTest(
        P + "does not add trailing slash to pathless resource URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DoesNotAddTrailingSlashToPathlessResourceUrl()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidTokensWithNewRefreshTokenJson))
        );

        await Refresh(
            "https://auth.example.com",
            fetchFn,
            resource: new Uri("https://mcp.example.com")
        );

        Assert.Equal("https://mcp.example.com", fetchFn.Calls[0].Form.Get("resource"));
    }

    [Fact]
    [UpstreamTest(
        P + "awaits async addClientAuthentication before dispatching refresh request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AwaitsAsyncAddClientAuthenticationBeforeDispatchingRefreshRequest()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidTokensJson))
        );

        await Refresh(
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

    [Fact]
    [UpstreamTest(
        P + "rejects private token endpoints before sending the refresh token",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsPrivateTokenEndpointsBeforeSendingTheRefreshToken()
    {
        var fetchFn = new MockFetch();
        var metadata = ValidMetadata();
        metadata.TokenEndpoint = "http://169.254.169.254/latest/token";

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Refresh("https://attacker.example", fetchFn, metadata, "real-refresh-token")
        );

        Assert.Contains(
            "OAuth endpoint URL is not allowed: http://169.254.169.254/latest/token",
            error.Message
        );
        Assert.Empty(fetchFn.Calls);
    }
}
