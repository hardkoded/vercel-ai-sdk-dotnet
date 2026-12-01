// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed class OAuthStateValidationTests
{
    private const string Prefix = "packages/mcp/src/tool/oauth.test.ts::OAuth state validation::";

    private static JsonObject ValidTokens() =>
        new JsonObject
        {
            ["access_token"] = "access123",
            ["token_type"] = "Bearer",
            ["expires_in"] = 3600,
            ["refresh_token"] = "refresh123",
        };

    private static TestOAuthProvider CreateMockProvider()
    {
        var provider = new TestOAuthProvider
        {
            ClientMetadata = new OAuthClientMetadata
            {
                RedirectUris = ["http://localhost:3000/callback"],
                ClientName = "Test Client",
            },
            OnCodeVerifier = () => Task.FromResult("test-verifier"),
            SaveAuthorizationServerInformation = _ => Task.CompletedTask,
        };
        provider.OnClientInformation = () =>
            Task.FromResult<OAuthClientInformation?>(
                new OAuthClientInformation
                {
                    ClientId = "test-client",
                    ClientSecret = "test-secret",
                    AuthorizationServer = "https://resource.example.com/",
                    TokenEndpoint = "https://auth.example.com/token",
                }
            );
        return provider;
    }

    private static MockFetch MockMetadataAndTokenFetch()
    {
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (call.Url.Contains("/.well-known/oauth-protected-resource"))
            {
                return MockFetch.Status(404);
            }

            if (call.Url.Contains("/.well-known/oauth-authorization-server"))
            {
                return MockFetch.Json(
                    new
                    {
                        issuer = "https://resource.example.com",
                        authorization_endpoint = "https://auth.example.com/authorize",
                        token_endpoint = "https://auth.example.com/token",
                        response_types_supported = new[] { "code" },
                        code_challenge_methods_supported = new[] { "S256" },
                    }
                );
            }

            if (call.Url.Contains("/token"))
            {
                return MockFetch.Json(ValidTokens());
            }

            return MockFetch.Status(404);
        });
        return fetch;
    }

    private static MockFetch MockMetadataWithRegistration()
    {
        var fetch = new MockFetch();
        fetch.Resolve(call =>
        {
            if (call.Url.Contains("/.well-known/oauth-protected-resource"))
            {
                return MockFetch.Status(404);
            }

            if (call.Url.Contains("/.well-known/oauth-authorization-server"))
            {
                return MockFetch.Json(
                    new
                    {
                        issuer = "https://resource.example.com",
                        authorization_endpoint = "https://auth.example.com/authorize",
                        token_endpoint = "https://auth.example.com/token",
                        registration_endpoint = "https://auth.example.com/register",
                        response_types_supported = new[] { "code" },
                        code_challenge_methods_supported = new[] { "S256" },
                    }
                );
            }

            if (call.Url.Contains("/register"))
            {
                return MockFetch.Json(
                    new
                    {
                        client_id = "new-client",
                        client_secret = "new-secret",
                        client_id_issued_at = 1612137600,
                        client_secret_expires_at = 1612224000,
                        redirect_uris = new[] { "http://localhost:3000/callback" },
                        client_name = "Test Client",
                    }
                );
            }

            return MockFetch.Status(404);
        });
        return fetch;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject token exchange when callback state does not match stored state",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldRejectTokenExchangeWhenCallbackStateDoesNotMatchStoredState()
    {
        var fetch = MockMetadataAndTokenFetch();
        var provider = CreateMockProvider();
        provider.State = () => Task.FromResult("LEGITIMATE_STATE");
        provider.SaveState = _ => Task.CompletedTask;
        provider.StoredState = () => Task.FromResult<string?>("LEGITIMATE_STATE");

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.AuthAsync(
                provider,
                "https://resource.example.com",
                authorizationCode: "auth-code-from-attacker-flow",
                callbackState: "ATTACKER_STATE",
                fetchFn: fetch
            )
        );

        Assert.Matches("(?i)state", error.Message);
        Assert.Empty(provider.SavedTokens);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should allow token exchange when callback state matches stored state",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldAllowTokenExchangeWhenCallbackStateMatchesStoredState()
    {
        var fetch = MockMetadataAndTokenFetch();
        var provider = CreateMockProvider();
        provider.State = () => Task.FromResult("CORRECT_STATE");
        provider.SaveState = _ => Task.CompletedTask;
        provider.StoredState = () => Task.FromResult<string?>("CORRECT_STATE");

        var result = await OAuth.AuthAsync(
            provider,
            "https://resource.example.com",
            authorizationCode: "valid-auth-code",
            callbackState: "CORRECT_STATE",
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Authorized, result);
        var expected = ValidTokens();
        expected["issuer"] = "https://resource.example.com";
        expected["authorization_server"] = "https://resource.example.com/";
        expected["token_endpoint"] = "https://auth.example.com/token";
        var saved = Assert.Single(provider.SavedTokens);
        Assert.True(JsonNode.DeepEquals(expected, saved.ToJson()));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should save state when starting a new authorization flow",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSaveStateWhenStartingANewAuthorizationFlow()
    {
        var fetch = MockMetadataWithRegistration();
        var savedStates = new List<string>();
        var provider = CreateMockProvider();
        provider.OnClientInformation = () => Task.FromResult<OAuthClientInformation?>(null);
        provider.SaveClientInformation = _ => Task.CompletedTask;
        provider.State = () => Task.FromResult("MY_STATE_VALUE");
        provider.SaveState = state =>
        {
            savedStates.Add(state);
            return Task.CompletedTask;
        };

        var result = await OAuth.AuthAsync(
            provider,
            "https://resource.example.com",
            fetchFn: fetch
        );

        Assert.Equal(AuthResult.Redirect, result);
        Assert.Equal(["MY_STATE_VALUE"], savedStates);
    }
}
