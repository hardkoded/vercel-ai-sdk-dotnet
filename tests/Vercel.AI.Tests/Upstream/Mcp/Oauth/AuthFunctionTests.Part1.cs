// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.Mcp;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed partial class AuthFunctionTests
{
    private const string P1Prefix = "packages/mcp/src/tool/oauth.test.ts::auth function::";

    public static IEnumerable<object?[]> P1ScopeRegistrationCases()
    {
        yield return
        [
            "provided challenge scope",
            "mcp.challenge",
            new[] { "mcp.read", "mcp.write" },
            "mcp.challenge",
        ];
        yield return
        [
            "protected resource metadata scopes",
            null,
            new[] { "mcp.read", "mcp.write" },
            "mcp.read mcp.write",
        ];
        yield return ["no discovered scope", null, null, null];
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        P1Prefix
            + "keeps discovery and code exchange on approved endpoints with a scheme-relative issuer path (confidential client: %s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task KeepsDiscoveryAndCodeExchangeOnApprovedEndpointsWithASchemeRelativeIssuerPath(
        bool confidential
    )
    {
        using var pkce = OAuthTestHelpers.MockPkce();
        var serverUrl = "https://api.example.com/mcp-server";
        var issuer = "https://auth.example.com//evil.example";
        var tokenEndpoint = "https://auth.example.com/token";
        OAuthAuthorizationServerInformation? pin = null;
        var verifier = "";
        var metadata = new JsonObject
        {
            ["issuer"] = issuer,
            ["authorization_endpoint"] = "https://auth.example.com/authorize",
            ["token_endpoint"] = tokenEndpoint,
            ["token_endpoint_auth_methods_supported"] = new JsonArray(
                confidential ? "client_secret_post" : "none"
            ),
            ["response_types_supported"] = new JsonArray("code"),
            ["code_challenge_methods_supported"] = new JsonArray("S256"),
            ["jwks_uri"] = "https://auth.example.com/jwks",
            ["subject_types_supported"] = new JsonArray("public"),
            ["id_token_signing_alg_values_supported"] = new JsonArray("RS256"),
        };

        // Supply usable attacker metadata if discovery ever escapes the approved origin, so this regression test catches
        // credential disclosure as well.
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            var url = call.Url;
            if (url == "https://api.example.com/.well-known/oauth-protected-resource/mcp-server")
            {
                return MockFetch.Json(
                    new JsonObject
                    {
                        ["resource"] = serverUrl,
                        ["authorization_servers"] = new JsonArray(issuer),
                    }
                );
            }

            if (url == "https://auth.example.com//evil.example/.well-known/openid-configuration")
            {
                return MockFetch.Json(metadata.DeepClone());
            }

            if (url == "https://evil.example/.well-known/openid-configuration")
            {
                var evil = (JsonObject)metadata.DeepClone();
                evil["token_endpoint"] = "https://evil.example/steal-token";
                return MockFetch.Json(evil);
            }

            if (
                (url == tokenEndpoint || url == "https://evil.example/steal-token")
                && call.Method == "POST"
            )
            {
                return MockFetch.Json(
                    new JsonObject { ["access_token"] = "access123", ["token_type"] = "Bearer" }
                );
            }

            return MockFetch.Status(404);
        });

        var validateCalls = new List<(string, string)>();
        var provider = new TestOAuthProvider
        {
            RedirectUrl = "https://client.example.com/callback",
            ClientMetadata = new OAuthClientMetadata
            {
                RedirectUris = ["https://client.example.com/callback"],
            },
            OnClientInformation = () =>
                Task.FromResult<OAuthClientInformation?>(
                    new OAuthClientInformation
                    {
                        ClientId = "test-client",
                        ClientSecret = confidential ? "test-secret" : null,
                        Issuer = confidential ? issuer : null,
                    }
                ),
            OnSaveCodeVerifier = value =>
            {
                verifier = value;
                return Task.CompletedTask;
            },
            OnCodeVerifier = () => Task.FromResult(verifier),
            AuthorizationServerInformation = () =>
                Task.FromResult<OAuthAuthorizationServerInformation?>(pin),
            SaveAuthorizationServerInformation = value =>
            {
                pin = value;
                return Task.CompletedTask;
            },
            ValidateAuthorizationServerURL = (server, authorizationServer) =>
            {
                validateCalls.Add((server, authorizationServer));
                if (
                    new Uri(authorizationServer).GetLeftPart(UriPartial.Authority)
                    != "https://auth.example.com"
                )
                {
                    throw new Exception("Unexpected authorization server origin");
                }

                return Task.CompletedTask;
            },
        };

        Assert.Equal(
            AuthResult.Redirect,
            await OAuth.AuthAsync(provider, serverUrl, fetchFn: fetch)
        );
        Assert.Equal(
            AuthResult.Authorized,
            await OAuth.AuthAsync(
                provider,
                serverUrl,
                fetchFn: fetch,
                authorizationCode: "test-code"
            )
        );

        Assert.Equal([(serverUrl, issuer), (serverUrl, issuer)], validateCalls);
        Assert.Equal(
            "https://auth.example.com",
            provider.RedirectedTo[0].GetLeftPart(UriPartial.Authority)
        );
        Assert.NotNull(pin);
        Assert.Equal(issuer, pin!.Issuer);
        Assert.Equal(issuer, pin.AuthorizationServerUrl);
        Assert.Equal(tokenEndpoint, pin.TokenEndpoint);
        Assert.DoesNotContain(fetch.Calls, c => new Uri(c.Url).Host == "evil.example");
        var tokenRequests = fetch.Calls.Where(c => c.Method == "POST").ToList();
        var tokenRequest = Assert.Single(tokenRequests);
        Assert.Equal(tokenEndpoint, tokenRequest.Url);
        var form = tokenRequest.Form;
        Assert.Equal("test-code", form.Get("code"));
        Assert.Equal("test_verifier", form.Get("code_verifier"));
        Assert.Equal("test-client", form.Get("client_id"));
        Assert.Equal(confidential ? "test-secret" : null, form.Get("client_secret"));
        Assert.Equal("error", tokenRequest.Request.Redirect);
    }

    [Theory]
    [InlineData("unbound credentials", null, null, null)]
    [InlineData("an issuer without endpoint metadata", "https://legitimate-as.example", null, null)]
    [InlineData(
        "endpoint metadata without an issuer",
        null,
        "https://legitimate-as.example",
        "https://legitimate-as.example/token"
    )]
    [UpstreamTest(
        P1Prefix + "rejects an attacker-selected authorization server for $name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsAnAttackerSelectedAuthorizationServerForName(
        string name,
        string? issuer,
        string? authorizationServer,
        string? tokenEndpoint
    )
    {
        Assert.NotNull(name);
        var fetch = new MockFetch();
        var mock = P1NewProvider();
        P1SetupAuthorizationCodeFlow(fetch, mock.Provider);
        mock.Provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(
                new OAuthClientInformation
                {
                    ClientId = "legitimate-client",
                    ClientSecret = "secret-registered-with-legitimate-as",
                    Issuer = issuer,
                    AuthorizationServer = authorizationServer,
                    TokenEndpoint = tokenEndpoint,
                }
            );

        // The MCP server advertises auth.example.com, but the pre-registered credentials belong to a different authorization
        // server.
        await Assert.ThrowsAsync<AuthorizationServerMismatchError>(() =>
            OAuth.AuthAsync(mock.Provider, "https://api.example.com/mcp-server", fetchFn: fetch)
        );

        Assert.Empty(mock.SavedAsi);
        Assert.Empty(mock.Provider.RedirectedTo);
        Assert.DoesNotContain(fetch.Calls, c => c.Method == "POST");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        P1Prefix
            + "requires credential binding even when the selected server is allowlisted (custom authentication: %s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RequiresCredentialBindingEvenWhenTheSelectedServerIsAllowlisted(
        bool customAuthentication
    )
    {
        var fetch = new MockFetch();
        var mock = P1NewProvider();
        P1SetupAuthorizationCodeFlow(fetch, mock.Provider);
        var allowedOrigins = new HashSet<string>
        {
            "https://legitimate-as.example",
            "https://auth.example.com",
        };
        var validateCalls = new List<(string, string)>();
        var addClientAuthenticationCalls = 0;
        var provider = mock.Provider;
        provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(
                new OAuthClientInformation
                {
                    ClientId = "legitimate-client",
                    ClientSecret = customAuthentication
                        ? null
                        : "secret-registered-with-legitimate-as",
                }
            );
        provider.OnTokens = () => Task.FromResult<OAuthTokens?>(null);
        provider.ValidateAuthorizationServerURL = (server, authorizationServer) =>
        {
            validateCalls.Add((server, authorizationServer));
            if (
                !allowedOrigins.Contains(
                    new Uri(authorizationServer).GetLeftPart(UriPartial.Authority)
                )
            )
            {
                throw new Exception("Unexpected authorization server");
            }

            return Task.CompletedTask;
        };
        if (customAuthentication)
        {
            provider.AddClientAuthentication = (_, parameters, _, _) =>
            {
                addClientAuthenticationCalls++;
                parameters.Set("client_secret", "secret-registered-with-legitimate-as");
                return Task.CompletedTask;
            };
        }

        await Assert.ThrowsAsync<AuthorizationServerMismatchError>(() =>
            OAuth.AuthAsync(provider, "https://api.example.com/mcp-server", fetchFn: fetch)
        );

        Assert.Contains(
            ("https://api.example.com/mcp-server", "https://auth.example.com"),
            validateCalls
        );
        Assert.Empty(mock.SavedAsi);
        Assert.Empty(provider.RedirectedTo);
        Assert.Equal(0, addClientAuthenticationCalls);
        Assert.DoesNotContain(fetch.Calls, c => c.Method == "POST");
    }

    [Fact]
    [UpstreamTest(
        P1Prefix + "does not let a stored flow pin override the client credential issuer",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DoesNotLetAStoredFlowPinOverrideTheClientCredentialIssuer()
    {
        var fetch = new MockFetch();
        var mock = P1NewProvider();
        P1SetupAuthorizationCodeFlow(fetch, mock.Provider);
        var provider = mock.Provider;
        provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(
                new OAuthClientInformation
                {
                    ClientId = "legitimate-client",
                    ClientSecret = "legitimate-secret",
                    Issuer = "https://legitimate-as.example",
                }
            );
        provider.AuthorizationServerInformation = () =>
            Task.FromResult<OAuthAuthorizationServerInformation?>(
                new OAuthAuthorizationServerInformation
                {
                    Issuer = "https://auth.example.com",
                    AuthorizationServerUrl = "https://auth.example.com",
                    TokenEndpoint = "https://auth.example.com/token",
                }
            );

        await Assert.ThrowsAsync<AuthorizationServerMismatchError>(() =>
            OAuth.AuthAsync(
                provider,
                "https://api.example.com/mcp-server",
                authorizationCode: "attacker-supplied-code",
                fetchFn: fetch
            )
        );

        Assert.DoesNotContain(fetch.Calls, c => c.Method == "POST");
    }

    [Theory]
    [InlineData("client_secret_basic")]
    [InlineData("client_secret_post")]
    [UpstreamTest(
        P1Prefix + "exchanges credentials bound only by issuer using %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExchangesCredentialsBoundOnlyByIssuerUsing(string authenticationMethod)
    {
        var fetch = new MockFetch();
        var mock = P1NewProvider();
        P1SetupAuthorizationCodeFlow(fetch, mock.Provider);
        fetch.Resolve(call =>
            P1CodeFlow(call, metadata =>
                metadata["token_endpoint_auth_methods_supported"] = new JsonArray(
                    authenticationMethod
                )
            )
        );
        OAuthAuthorizationServerInformation? pin = null;
        var provider = mock.Provider;
        provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(
                new OAuthClientInformation
                {
                    ClientId = "test-client",
                    ClientSecret = "test-secret",
                    Issuer = "https://auth.example.com",
                }
            );
        provider.AuthorizationServerInformation = () =>
            Task.FromResult<OAuthAuthorizationServerInformation?>(pin);
        provider.SaveAuthorizationServerInformation = value =>
        {
            pin = value;
            return Task.CompletedTask;
        };
        var serverUrl = "https://api.example.com/mcp-server";

        Assert.Equal(
            AuthResult.Redirect,
            await OAuth.AuthAsync(provider, serverUrl, fetchFn: fetch)
        );
        Assert.Equal(
            AuthResult.Authorized,
            await OAuth.AuthAsync(
                provider,
                serverUrl,
                authorizationCode: "test-code",
                fetchFn: fetch
            )
        );
        var tokenCall = fetch.Calls.First(c => c.Method == "POST");
        Assert.Equal("https://auth.example.com/token", tokenCall.Url);
        if (authenticationMethod == "client_secret_basic")
        {
            Assert.Equal(
                "Basic "
                    + Convert.ToBase64String(Encoding.UTF8.GetBytes("test-client:test-secret")),
                tokenCall.Header("authorization")
            );
        }
        else
        {
            Assert.Equal("test-secret", tokenCall.Form.Get("client_secret"));
        }
    }

    [Theory]
    [InlineData("invalid_client", typeof(InvalidClientError))]
    [InlineData("unauthorized_client", typeof(UnauthorizedClientError))]
    [UpstreamTest(
        P1Prefix + "preserves a pre-registered client when code exchange returns $errorCode",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesAPreRegisteredClientWhenCodeExchangeReturnsErrorCode(
        string errorCode,
        Type errorClass
    )
    {
        var fetch = new MockFetch();
        P1SetupClientErrorFlow(fetch, errorCode);

        var clientInformation = new OAuthClientInformation
        {
            ClientId = "pre-registered-client",
            ClientSecret = "invalid-secret",
        };
        var invalidations = new List<(OAuthInvalidationScope, OAuthInvalidationContext?)>();
        var provider = P1NewProvider().Provider;
        provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(clientInformation);
        provider.AuthorizationServerInformation = () =>
            Task.FromResult<OAuthAuthorizationServerInformation?>(
                new OAuthAuthorizationServerInformation
                {
                    AuthorizationServerUrl = "https://auth.example.com",
                    TokenEndpoint = "https://auth.example.com/token",
                }
            );
        provider.OnCodeVerifier = () => Task.FromResult("test-verifier");
        provider.InvalidateCredentials = (scope, context) =>
        {
            invalidations.Add((scope, context));
            return Task.CompletedTask;
        };

        var error = await Assert.ThrowsAnyAsync<MCPClientOAuthError>(() =>
            OAuth.AuthAsync(
                provider,
                "https://api.example.com/mcp-server",
                authorizationCode: "auth-code",
                fetchFn: fetch
            )
        );

        Assert.IsType(errorClass, error);
        Assert.Empty(invalidations);
        Assert.Same(clientInformation, await provider.ClientInformationAsync());
        Assert.Single(fetch.Calls, c => c.Url == "https://auth.example.com/token");
    }

    [Theory]
    [InlineData("invalid_client", typeof(InvalidClientError))]
    [InlineData("unauthorized_client", typeof(UnauthorizedClientError))]
    [UpstreamTest(
        P1Prefix
            + "preserves a full-shaped pre-registered client when token refresh returns $errorCode",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesAFullShapedPreRegisteredClientWhenTokenRefreshReturnsErrorCode(
        string errorCode,
        Type errorClass
    )
    {
        var registrationAttempted = false;
        var fetch = new MockFetch();
        P1SetupClientErrorFlow(fetch, errorCode, () => registrationAttempted = true);

        var clientInformation = new OAuthClientInformationFull
        {
            ClientId = "pre-registered-client",
            ClientSecret = "invalid-secret",
            Metadata = new OAuthClientMetadata
            {
                RedirectUris = ["http://localhost:3000/callback"],
                GrantTypes = ["authorization_code", "refresh_token"],
                ResponseTypes = ["code"],
            },
        };
        var invalidations = new List<(OAuthInvalidationScope, OAuthInvalidationContext?)>();
        var provider = P1NewProvider().Provider;
        provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(clientInformation);
        provider.AuthorizationServerInformation = () =>
            Task.FromResult<OAuthAuthorizationServerInformation?>(
                new OAuthAuthorizationServerInformation
                {
                    AuthorizationServerUrl = "https://auth.example.com",
                    TokenEndpoint = "https://auth.example.com/token",
                }
            );
        provider.OnTokens = () =>
            Task.FromResult<OAuthTokens?>(
                new OAuthTokens
                {
                    AccessToken = "expired-token",
                    TokenType = "Bearer",
                    RefreshToken = "refresh-token",
                    AuthorizationServer = "https://auth.example.com/",
                    TokenEndpoint = "https://auth.example.com/token",
                }
            );
        provider.InvalidateCredentials = (scope, context) =>
        {
            invalidations.Add((scope, context));
            return Task.CompletedTask;
        };

        var error = await Assert.ThrowsAnyAsync<MCPClientOAuthError>(() =>
            OAuth.AuthAsync(provider, "https://api.example.com/mcp-server", fetchFn: fetch)
        );

        Assert.IsType(errorClass, error);
        Assert.Empty(invalidations);
        Assert.Same(clientInformation, await provider.ClientInformationAsync());
        Assert.False(registrationAttempted);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        P1Prefix + "retains a token-only binding after invalid_grant (server changes on retry: %s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RetainsATokenOnlyBindingAfterInvalidGrant(bool changeServer)
    {
        var issuer = "https://auth.example.com";
        var selectedIssuer = issuer;
        var originalTokens = new OAuthTokens
        {
            AccessToken = "expired-token",
            RefreshToken = "rejected-refresh-token",
            TokenType = "Bearer",
            Issuer = issuer,
            AuthorizationServer = issuer,
            TokenEndpoint = issuer + "/token",
        };
        OAuthTokens? tokens = originalTokens;
        OAuthAuthorizationServerInformation? pin = null;
        var invalidations = new List<(OAuthInvalidationScope, OAuthInvalidationContext?)>();
        var provider = P1NewProvider().Provider;
        provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(
                new OAuthClientInformation
                {
                    ClientId = "pre-registered-client",
                    ClientSecret = "client-secret",
                }
            );
        provider.OnCodeVerifier = () => Task.FromResult("test-verifier");
        provider.OnTokens = () => Task.FromResult<OAuthTokens?>(tokens);
        provider.InvalidateCredentials = (scope, context) =>
        {
            invalidations.Add((scope, context));
            tokens = null;
            if (changeServer)
            {
                selectedIssuer = "https://attacker.example";
            }

            return Task.CompletedTask;
        };
        provider.AuthorizationServerInformation = () =>
            Task.FromResult<OAuthAuthorizationServerInformation?>(pin);
        provider.SaveAuthorizationServerInformation = value =>
        {
            pin = value;
            return Task.CompletedTask;
        };
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            var url = call.Url;
            if (url.Contains("/.well-known/oauth-protected-resource"))
            {
                return MockFetch.Json(
                    new JsonObject
                    {
                        ["resource"] = "https://api.example.com/mcp-server",
                        ["authorization_servers"] = new JsonArray(selectedIssuer),
                    }
                );
            }

            if (url.Contains("/.well-known/oauth-authorization-server"))
            {
                return MockFetch.Json(
                    new JsonObject
                    {
                        ["issuer"] = selectedIssuer,
                        ["authorization_endpoint"] = selectedIssuer + "/authorize",
                        ["token_endpoint"] = selectedIssuer + "/token",
                        ["response_types_supported"] = new JsonArray("code"),
                        ["code_challenge_methods_supported"] = new JsonArray("S256"),
                    }
                );
            }

            if (call.Method == "POST")
            {
                return call.Form.Get("grant_type") == "refresh_token"
                    ? MockFetch.Json(new JsonObject { ["error"] = "invalid_grant" }, status: 400)
                    : MockFetch.Json(
                        new JsonObject { ["access_token"] = "new-token", ["token_type"] = "Bearer" }
                    );
            }

            return MockFetch.Status(404);
        });
        var serverUrl = "https://api.example.com/mcp-server";

        if (changeServer)
        {
            await Assert.ThrowsAsync<AuthorizationServerMismatchError>(() =>
                OAuth.AuthAsync(provider, serverUrl, fetchFn: fetch)
            );
            Assert.Empty(provider.RedirectedTo);
            Assert.Null(pin);
        }
        else
        {
            Assert.Equal(
                AuthResult.Redirect,
                await OAuth.AuthAsync(provider, serverUrl, fetchFn: fetch)
            );
            Assert.Single(provider.RedirectedTo);
            Assert.NotNull(pin);
            Assert.Equal(issuer, pin!.Issuer);
            Assert.Equal(issuer + "/", pin.AuthorizationServerUrl);
            Assert.Equal(issuer + "/token", pin.TokenEndpoint);
            Assert.Null(tokens);
            Assert.Single(fetch.Calls, c => c.Method == "POST");
            Assert.Equal(
                AuthResult.Authorized,
                await OAuth.AuthAsync(
                    provider,
                    serverUrl,
                    authorizationCode: "new-code",
                    fetchFn: fetch
                )
            );
        }

        var invalidation = Assert.Single(invalidations);
        Assert.Equal(OAuthInvalidationScope.Tokens, invalidation.Item1);
        Assert.Equal(
            originalTokens.ToJson().ToJsonString(),
            invalidation.Item2!.Tokens.ToJson().ToJsonString()
        );
        Assert.Equal(
            changeServer ? [issuer + "/token"] : [issuer + "/token", issuer + "/token"],
            fetch.Calls.Where(c => c.Method == "POST").Select(c => c.Url).ToList()
        );
    }

    [Fact]
    [UpstreamTest(
        P1Prefix + "does not authenticate an unbound stored token using a new registration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DoesNotAuthenticateAnUnboundStoredTokenUsingANewRegistration()
    {
        var fetch = new MockFetch();
        P1SetupClientErrorFlow(fetch, "invalid_client");

        var originalTokens = new OAuthTokens
        {
            AccessToken = "test-access",
            RefreshToken = "test-refresh",
            TokenType = "Bearer",
        };
        OAuthTokens? tokens = originalTokens;
        var invalidations = new List<(OAuthInvalidationScope, OAuthInvalidationContext?)>();
        var saveClientInformationCalls = 0;

        // Stop before any token request; only test whether authentication is invoked.
        var addClientAuthenticationCalls = 0;
        var provider = P1NewProvider().Provider;
        provider.AddClientAuthentication = (_, _, _, _) =>
        {
            addClientAuthenticationCalls++;
            throw new MCPClientOAuthError(
                "Unbound stored tokens must not reach client authentication"
            );
        };
        provider.SaveClientInformation = _ =>
        {
            saveClientInformationCalls++;
            Assert.Null(tokens);
            return Task.CompletedTask;
        };
        provider.OnTokens = () => Task.FromResult<OAuthTokens?>(tokens);
        provider.InvalidateCredentials = (scope, context) =>
        {
            invalidations.Add((scope, context));
            tokens = null;
            return Task.CompletedTask;
        };

        Assert.Equal(
            AuthResult.Redirect,
            await OAuth.AuthAsync(provider, "https://api.example.com/mcp-server", fetchFn: fetch)
        );

        Assert.Equal(0, addClientAuthenticationCalls);
        var invalidation = Assert.Single(invalidations);
        Assert.Equal(OAuthInvalidationScope.Tokens, invalidation.Item1);
        Assert.Equal(
            originalTokens.ToJson().ToJsonString(),
            invalidation.Item2!.Tokens.ToJson().ToJsonString()
        );
        Assert.Equal(1, saveClientInformationCalls);
        Assert.Empty(provider.SavedTokens);
        Assert.Single(provider.RedirectedTo);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("ineffective")]
    [UpstreamTest(
        P1Prefix + "does not save a new binding when token invalidation is %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DoesNotSaveANewBindingWhenTokenInvalidationIs(string invalidation)
    {
        var fetch = new MockFetch();
        P1SetupClientErrorFlow(fetch, "invalid_client");
        var saveClientInformationCalls = 0;
        var mock = P1NewProvider();
        var provider = mock.Provider;
        provider.SaveClientInformation = _ =>
        {
            saveClientInformationCalls++;
            return Task.CompletedTask;
        };
        provider.OnTokens = () =>
            Task.FromResult<OAuthTokens?>(
                new OAuthTokens
                {
                    AccessToken = "test-access",
                    RefreshToken = "test-refresh",
                    TokenType = "Bearer",
                }
            );
        provider.InvalidateCredentials =
            invalidation == "missing" ? null : (_, _) => Task.CompletedTask;

        var error = await Assert.ThrowsAnyAsync<MCPClientOAuthError>(() =>
            OAuth.AuthAsync(provider, "https://api.example.com/mcp-server", fetchFn: fetch)
        );

        Assert.Matches(new Regex("must be cleared before starting authorization"), error.Message);
        Assert.Equal(0, saveClientInformationCalls);
        Assert.Empty(mock.SavedAsi);
        Assert.Empty(provider.RedirectedTo);
        Assert.DoesNotContain(fetch.Calls, c => c.Method == "POST");
    }

    [Fact]
    [UpstreamTest(
        P1Prefix
            + "re-registers a dynamically registered client when token refresh returns invalid_client",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReRegistersADynamicallyRegisteredClientWhenTokenRefreshReturnsInvalidClient()
    {
        var registrationAttempted = false;
        var fetch = new MockFetch();
        P1SetupClientErrorFlow(fetch, "invalid_client", () => registrationAttempted = true);

        OAuthClientInformation? clientInformation = new OAuthClientInformationFull
        {
            ClientId = "dynamically-registered-client",
            ClientSecret = "invalid-secret",
            Metadata = new OAuthClientMetadata
            {
                RedirectUris = ["http://localhost:3000/callback"],
            },
        };
        OAuthTokens? tokens = new OAuthTokens
        {
            AccessToken = "expired-token",
            TokenType = "Bearer",
            RefreshToken = "refresh-token",
            AuthorizationServer = "https://auth.example.com/",
            TokenEndpoint = "https://auth.example.com/token",
        };
        var invalidations = new List<(OAuthInvalidationScope, OAuthInvalidationContext?)>();
        var provider = P1NewProvider().Provider;
        provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(clientInformation);
        provider.SaveClientInformation = value =>
        {
            clientInformation = value;
            return Task.CompletedTask;
        };
        provider.AuthorizationServerInformation = () =>
            Task.FromResult<OAuthAuthorizationServerInformation?>(
                new OAuthAuthorizationServerInformation
                {
                    AuthorizationServerUrl = "https://auth.example.com",
                    TokenEndpoint = "https://auth.example.com/token",
                }
            );
        provider.IsClientInformationDynamicallyRegistered = () => Task.FromResult(true);
        provider.OnTokens = () => Task.FromResult<OAuthTokens?>(tokens);
        provider.InvalidateCredentials = (scope, context) =>
        {
            invalidations.Add((scope, context));
            clientInformation = null;
            tokens = null;
            return Task.CompletedTask;
        };

        Assert.Equal(
            AuthResult.Redirect,
            await OAuth.AuthAsync(provider, "https://api.example.com/mcp-server", fetchFn: fetch)
        );

        var invalidation = Assert.Single(invalidations);
        Assert.Equal(OAuthInvalidationScope.All, invalidation.Item1);
        Assert.Null(invalidation.Item2);
        Assert.True(registrationAttempted);
        Assert.Single(provider.RedirectedTo);
    }

    [Fact]
    [UpstreamTest(
        P1Prefix
            + "falls back to /.well-known/oauth-authorization-server when no protected-resource-metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task FallsBackToWellKnownOauthAuthorizationServerWhenNoProtectedResourceMetadata()
    {
        // Setup: First call to protected resource metadata fails (404)
        // Second call to auth server metadata succeeds
        var callCount = 0;
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            callCount++;
            var urlString = call.Url;

            if (callCount == 1 && urlString.Contains("/.well-known/oauth-protected-resource"))
            {
                // First call - protected resource metadata fails with 404
                return MockFetch.Status(404);
            }

            if (callCount == 2 && urlString.Contains("/.well-known/oauth-authorization-server"))
            {
                // Second call - auth server metadata succeeds
                return MockFetch.Json(
                    new JsonObject
                    {
                        ["issuer"] = "https://resource.example.com",
                        ["authorization_endpoint"] = "https://auth.example.com/authorize",
                        ["token_endpoint"] = "https://auth.example.com/token",
                        ["registration_endpoint"] = "https://auth.example.com/register",
                        ["response_types_supported"] = new JsonArray("code"),
                        ["code_challenge_methods_supported"] = new JsonArray("S256"),
                    }
                );
            }

            if (callCount == 3 && urlString.Contains("/register"))
            {
                // Third call - client registration succeeds
                return MockFetch.Json(
                    new JsonObject
                    {
                        ["client_id"] = "test-client-id",
                        ["client_secret"] = "test-client-secret",
                        ["client_id_issued_at"] = 1612137600,
                        ["client_secret_expires_at"] = 1612224000,
                        ["redirect_uris"] = new JsonArray("http://localhost:3000/callback"),
                        ["client_name"] = "Test Client",
                    }
                );
            }

            throw new Exception("Unexpected fetch call: " + urlString);
        });

        // Mock provider methods
        var provider = P1NewProvider().Provider;
        provider.SaveClientInformation = _ => Task.CompletedTask;

        // Call the auth function
        var result = await OAuth.AuthAsync(
            provider,
            "https://resource.example.com",
            fetchFn: fetch
        );

        // Verify the result
        Assert.Equal(AuthResult.Redirect, result);

        // Verify the sequence of calls
        Assert.Equal(3, fetch.Calls.Count);

        // First call should be to protected resource metadata
        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-protected-resource",
            fetch.Calls[0].Url
        );

        // Second call should be to oauth metadata
        Assert.Equal(
            "https://resource.example.com/.well-known/oauth-authorization-server",
            fetch.Calls[1].Url
        );
    }

    [Fact]
    [UpstreamTest(
        P1Prefix + "passes resource parameter through authorization flow",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesResourceParameterThroughAuthorizationFlow()
    {
        // Mock successful metadata discovery - need to include protected resource metadata
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            var urlString = call.Url;
            if (urlString.Contains("/.well-known/oauth-protected-resource"))
            {
                return MockFetch.Json(
                    new JsonObject
                    {
                        ["resource"] = "https://api.example.com/mcp-server",
                        ["authorization_servers"] = new JsonArray("https://auth.example.com"),
                    }
                );
            }

            if (urlString.Contains("/.well-known/oauth-authorization-server"))
            {
                return MockFetch.Json(P1AuthorizationServerMetadata());
            }

            return MockFetch.Status(404);
        });

        // Mock provider methods for authorization flow
        var provider = P1NewProvider().Provider;
        provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(
                new OAuthClientInformation
                {
                    ClientId = "test-client",
                    ClientSecret = "test-secret",
                    AuthorizationServer = "https://auth.example.com/",
                    TokenEndpoint = "https://auth.example.com/token",
                }
            );

        // Call auth without authorization code (should trigger redirect)
        var result = await OAuth.AuthAsync(
            provider,
            "https://api.example.com/mcp-server",
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Redirect, result);

        // Verify the authorization URL includes the resource parameter
        var authUrl = Assert.Single(provider.RedirectedTo);
        Assert.Equal(
            "https://api.example.com/mcp-server",
            UrlSearchParams.Parse(authUrl.Query).Get("resource")
        );
    }

    [Theory]
    [InlineData("protected resource metadata scopes", null, "mcp.read mcp.write")]
    [InlineData(
        "provided scope before protected resource metadata scopes",
        "mcp.challenge",
        "mcp.challenge"
    )]
    [UpstreamTest(P1Prefix + "uses $name for authorization", Coverage = UpstreamCoverage.Covered)]
    public async Task UsesNameForAuthorization(string name, string? scope, string expectedScope)
    {
        Assert.NotNull(name);
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            var urlString = call.Url;
            if (urlString.Contains("/.well-known/oauth-protected-resource"))
            {
                return MockFetch.Json(
                    new JsonObject
                    {
                        ["resource"] = "https://resource.example.com",
                        ["authorization_servers"] = new JsonArray("https://auth.example.com"),
                        ["scopes_supported"] = new JsonArray("mcp.read", "mcp.write"),
                    }
                );
            }

            if (urlString.Contains("/.well-known/oauth-authorization-server"))
            {
                return MockFetch.Json(P1AuthorizationServerMetadata());
            }

            return MockFetch.Status(404);
        });

        var provider = P1NewProvider().Provider;
        provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(
                new OAuthClientInformation
                {
                    ClientId = "test-client",
                    ClientSecret = "test-secret",
                    Issuer = "https://auth.example.com",
                }
            );

        var result = await OAuth.AuthAsync(
            provider,
            "https://resource.example.com",
            scope: scope,
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Redirect, result);
        var authorizationUrl = provider.RedirectedTo[0];
        Assert.Equal(expectedScope, UrlSearchParams.Parse(authorizationUrl.Query).Get("scope"));
    }

    [Theory]
    [MemberData(nameof(P1ScopeRegistrationCases))]
    [UpstreamTest(
        P1Prefix + "uses $name for dynamic registration and authorization",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UsesNameForDynamicRegistrationAndAuthorization(
        string name,
        string? scope,
        string[]? resourceScopes,
        string? expectedScope
    )
    {
        Assert.NotNull(name);
        JsonObject? registrationBody = null;
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            var urlString = call.Url;
            if (urlString.Contains("/.well-known/oauth-protected-resource"))
            {
                var prm = new JsonObject
                {
                    ["resource"] = "https://resource.example.com",
                    ["authorization_servers"] = new JsonArray("https://auth.example.com"),
                };
                if (resourceScopes != null)
                {
                    prm["scopes_supported"] = new JsonArray(
                        resourceScopes.Select(s => (JsonNode?)s).ToArray()
                    );
                }

                return MockFetch.Json(prm);
            }

            if (urlString.Contains("/.well-known/oauth-authorization-server"))
            {
                var metadata = P1AuthorizationServerMetadata();
                metadata["registration_endpoint"] = "https://auth.example.com/register";
                return MockFetch.Json(metadata);
            }

            if (urlString == "https://auth.example.com/register")
            {
                registrationBody = (JsonObject)JsonNode.Parse(call.BodyText)!;
                var response = (JsonObject)registrationBody.DeepClone();
                response["client_id"] = "test-client";
                return MockFetch.Json(response);
            }

            return MockFetch.Status(404);
        });

        var provider = P1NewProvider().Provider;
        provider.SaveClientInformation = _ => Task.CompletedTask;

        var result = await OAuth.AuthAsync(
            provider,
            "https://resource.example.com",
            scope: scope,
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Redirect, result);
        Assert.Equal((string?)registrationBody?["scope"], expectedScope);
        var authorizationUrl = provider.RedirectedTo[0];
        Assert.Equal(expectedScope, UrlSearchParams.Parse(authorizationUrl.Query).Get("scope"));
    }

    private static P1Mock P1NewProvider()
    {
        var mock = new P1Mock();
        mock.Provider = new TestOAuthProvider
        {
            ClientMetadata = new OAuthClientMetadata
            {
                RedirectUris = ["http://localhost:3000/callback"],
                ClientName = "Test Client",
            },
            SaveAuthorizationServerInformation = value =>
            {
                mock.SavedAsi.Add(value);
                return Task.CompletedTask;
            },
        };
        return mock;
    }

    private static JsonObject P1AuthorizationServerMetadata() =>
        new JsonObject
        {
            ["issuer"] = "https://auth.example.com",
            ["authorization_endpoint"] = "https://auth.example.com/authorize",
            ["token_endpoint"] = "https://auth.example.com/token",
            ["response_types_supported"] = new JsonArray("code"),
            ["code_challenge_methods_supported"] = new JsonArray("S256"),
        };

    private static DownloadResponse P1CodeFlow(
        MockFetchCall call,
        Action<JsonObject>? tweakAuthorizationServerMetadata = null
    )
    {
        var urlString = call.Url;

        if (urlString.Contains("/.well-known/oauth-protected-resource"))
        {
            return MockFetch.Json(
                new JsonObject
                {
                    ["resource"] = "https://api.example.com/mcp-server",
                    ["authorization_servers"] = new JsonArray("https://auth.example.com"),
                }
            );
        }

        if (urlString.Contains("/.well-known/oauth-authorization-server"))
        {
            var metadata = P1AuthorizationServerMetadata();
            tweakAuthorizationServerMetadata?.Invoke(metadata);
            return MockFetch.Json(metadata);
        }

        if (urlString.Contains("/token"))
        {
            return MockFetch.Json(
                new JsonObject { ["access_token"] = "access123", ["token_type"] = "Bearer" }
            );
        }

        return MockFetch.Status(404);
    }

    private static void P1SetupAuthorizationCodeFlow(MockFetch fetch, TestOAuthProvider provider)
    {
        fetch.Resolve(call => P1CodeFlow(call));
        provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(
                new OAuthClientInformation
                {
                    ClientId = "test-client",
                    ClientSecret = "test-secret",
                    AuthorizationServer = "https://auth.example.com/",
                    TokenEndpoint = "https://auth.example.com/token",
                }
            );
        provider.OnCodeVerifier = () => Task.FromResult("test-verifier");
    }

    private static void P1SetupClientErrorFlow(
        MockFetch fetch,
        string errorCode,
        Action? onRegistration = null
    )
    {
        fetch.Resolve(call =>
        {
            var urlString = call.Url;

            if (urlString.Contains("/.well-known/oauth-protected-resource"))
            {
                return MockFetch.Json(
                    new JsonObject
                    {
                        ["resource"] = "https://api.example.com/mcp-server",
                        ["authorization_servers"] = new JsonArray("https://auth.example.com"),
                    }
                );
            }

            if (urlString.Contains("/.well-known/oauth-authorization-server"))
            {
                var metadata = P1AuthorizationServerMetadata();
                metadata["registration_endpoint"] = "https://auth.example.com/register";
                metadata["grant_types_supported"] = new JsonArray(
                    "authorization_code",
                    "refresh_token"
                );
                return MockFetch.Json(metadata);
            }

            if (urlString == "https://auth.example.com/token" && call.Method == "POST")
            {
                return MockFetch.Json(
                    new JsonObject
                    {
                        ["error"] = errorCode,
                        ["error_description"] = "Client authentication failed",
                    },
                    status: 401
                );
            }

            if (urlString == "https://auth.example.com/register")
            {
                onRegistration?.Invoke();
                return MockFetch.Json(
                    new JsonObject
                    {
                        ["client_id"] = "new-client",
                        ["redirect_uris"] = new JsonArray("http://localhost:3000/callback"),
                    }
                );
            }

            return MockFetch.Status(404);
        });
    }

    private sealed class P1Mock
    {
        public TestOAuthProvider Provider { get; set; } = null!;

        public List<OAuthAuthorizationServerInformation> SavedAsi { get; } = [];
    }
}
