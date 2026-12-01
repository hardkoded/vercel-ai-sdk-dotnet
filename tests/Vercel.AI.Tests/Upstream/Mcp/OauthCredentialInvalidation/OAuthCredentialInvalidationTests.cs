// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Mcp;
using Vercel.AI.Tests.Upstream.Mcp.Oauth;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Mcp.OauthCredentialInvalidation;

/// <summary>Port of <c>oauth-credential-invalidation.test.ts</c> &gt; <c>OAuth credential invalidation</c>.</summary>
public sealed class OAuthCredentialInvalidationTests
{
    private const string Id =
        "packages/mcp/src/tool/oauth-credential-invalidation.test.ts::OAuth credential invalidation::";
    private const string ServerUrl = "https://api.example.com/mcp";
    private const string TokenEndpoint = "https://auth.example.com/token";

    public static TheoryData<string> RejectedCodeCases => ["existing", "newer", "absent"];

    private static OAuthTokens OldTokens() =>
        new OAuthTokens
        {
            AccessToken = "old-access",
            RefreshToken = "old-refresh",
            TokenType = "Bearer",
        };

    private static OAuthTokens NewTokens() =>
        new OAuthTokens
        {
            AccessToken = "new-access",
            RefreshToken = "new-refresh",
            TokenType = "Bearer",
        };

    private static OAuthAuthorizationServerInformation AuthorizationServerInformation() =>
        new OAuthAuthorizationServerInformation
        {
            AuthorizationServerUrl = "https://auth.example.com",
            TokenEndpoint = TokenEndpoint,
        };

    private static CredentialProvider CreateProvider(TokenStore store, bool withPin = true) =>
        new CredentialProvider(store, withPin);

    private static MockFetch CreateFetch(Func<UrlSearchParams, Task<DownloadResponse>> handleToken)
    {
        var fetch = new MockFetch();
        fetch.ResolveAsync(call =>
        {
            if (call.Url.Contains("/.well-known/oauth-protected-resource"))
            {
                return Task.FromResult(
                    MockFetch.Json(
                        new
                        {
                            resource = ServerUrl,
                            authorization_servers = new[] { "https://auth.example.com" },
                        }
                    )
                );
            }

            if (call.Url.Contains("/.well-known/oauth-authorization-server"))
            {
                return Task.FromResult(
                    MockFetch.Json(
                        new
                        {
                            issuer = "https://auth.example.com",
                            authorization_endpoint = "https://auth.example.com/authorize",
                            token_endpoint = TokenEndpoint,
                            response_types_supported = new[] { "code" },
                            grant_types_supported = new[] { "authorization_code", "refresh_token" },
                            code_challenge_methods_supported = new[] { "S256" },
                        }
                    )
                );
            }

            if (call.Url == TokenEndpoint)
            {
                return handleToken(call.Form);
            }

            return Task.FromResult(MockFetch.Status(404));
        });
        return fetch;
    }

    private static DownloadResponse InvalidGrant() =>
        MockFetch.Json(new { error = "invalid_grant" }, status: 400);

    private static string Describe(OAuthTokens? tokens) =>
        tokens?.ToJson().ToJsonString() ?? "undefined";

    [Fact]
    [UpstreamTest(
        Id + "preserves a concurrent refresh winner in shared storage and retries its tokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesAConcurrentRefreshWinnerInSharedStorageAndRetriesItsTokens()
    {
        var store = new TokenStore { Tokens = OldTokens() };
        var first = CreateProvider(store);
        var second = CreateProvider(store);
        var bothRefreshing = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var winnerSaved = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var oldRefreshes = 0;
        var refreshTokens = new List<string>();

        foreach (var provider in new[] { first, second })
        {
            provider.OnSaveTokens = tokens =>
            {
                store.Tokens = tokens;
                winnerSaved.TrySetResult(true);
                return Task.CompletedTask;
            };
        }

        var fetch = CreateFetch(async parameters =>
        {
            var refreshToken = parameters.Get("refresh_token")!;
            lock (refreshTokens)
            {
                refreshTokens.Add(refreshToken);
            }

            if (refreshToken == OldTokens().RefreshToken)
            {
                var attempt = Interlocked.Increment(ref oldRefreshes);
                if (attempt == 2)
                {
                    bothRefreshing.TrySetResult(true);
                }

                await bothRefreshing.Task;
                if (attempt == 2)
                {
                    await winnerSaved.Task;
                    return InvalidGrant();
                }
            }

            return MockFetch.Json(NewTokens().ToJson());
        });

        var results = await Task.WhenAll(
            OAuth.AuthAsync(first, ServerUrl, fetchFn: fetch),
            OAuth.AuthAsync(second, ServerUrl, fetchFn: fetch)
        );

        Assert.Equal([AuthResult.Authorized, AuthResult.Authorized], results);
        Assert.Equal(NewTokens().AccessToken, store.Tokens!.AccessToken);
        Assert.Equal(NewTokens().RefreshToken, store.Tokens.RefreshToken);
        Assert.Equal(["old-refresh", "old-refresh", "new-refresh"], refreshTokens);
        var invalidations = first.Invalidations.Concat(second.Invalidations).ToList();
        var invalidation = Assert.Single(invalidations);
        Assert.Equal(OAuthInvalidationScope.Tokens, invalidation.Scope);
        Assert.Equal(Describe(OldTokens()), Describe(invalidation.Context!.Tokens));
        Assert.Empty(first.RedirectedTo);
        Assert.Empty(second.RedirectedTo);
    }

    [Fact]
    [UpstreamTest(
        Id + "deletes a rejected generation that is still stored and starts authorization",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DeletesARejectedGenerationThatIsStillStoredAndStartsAuthorization()
    {
        var store = new TokenStore { Tokens = OldTokens() };
        var provider = CreateProvider(store);
        var tokenCalls = 0;
        var fetch = CreateFetch(_ =>
        {
            tokenCalls++;
            return Task.FromResult(InvalidGrant());
        });

        using var pkce = OAuthTestHelpers.MockPkce();
        Assert.Equal(
            AuthResult.Redirect,
            await OAuth.AuthAsync(provider, ServerUrl, fetchFn: fetch)
        );

        Assert.Null(store.Tokens);
        Assert.Equal(1, tokenCalls);
        var invalidation = Assert.Single(provider.Invalidations);
        Assert.Equal(OAuthInvalidationScope.Tokens, invalidation.Scope);
        Assert.Equal(Describe(OldTokens()), Describe(invalidation.Context!.Tokens));
        Assert.Single(provider.RedirectedTo);
    }

    [Fact]
    [UpstreamTest(
        Id + "snapshots the attempted tokens even when the provider mutates its token object",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SnapshotsTheAttemptedTokensEvenWhenTheProviderMutatesItsTokenObject()
    {
        var tokens = OldTokens();
        var store = new TokenStore { Tokens = tokens };
        var provider = CreateProvider(store);
        var attempts = 0;
        var fetch = CreateFetch(_ =>
        {
            if (++attempts == 1)
            {
                var next = NewTokens();
                tokens.AccessToken = next.AccessToken;
                tokens.RefreshToken = next.RefreshToken;
                return Task.FromResult(InvalidGrant());
            }

            return Task.FromResult(MockFetch.Json(NewTokens().ToJson()));
        });

        Assert.Equal(
            AuthResult.Authorized,
            await OAuth.AuthAsync(provider, ServerUrl, fetchFn: fetch)
        );
        var invalidation = Assert.Single(provider.Invalidations);
        Assert.Equal(OAuthInvalidationScope.Tokens, invalidation.Scope);
        Assert.Equal(Describe(OldTokens()), Describe(invalidation.Context!.Tokens));
        Assert.Equal(NewTokens().AccessToken, store.Tokens!.AccessToken);
        Assert.Equal(NewTokens().RefreshToken, store.Tokens.RefreshToken);
    }

    [Fact]
    [UpstreamTest(
        Id + "supports legacy providers that ignore the invalidation context",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SupportsLegacyProvidersThatIgnoreTheInvalidationContext()
    {
        var store = new TokenStore { Tokens = OldTokens() };
        var provider = CreateProvider(store);
        provider.InvalidateCredentials = (scope, _) =>
        {
            if (scope == OAuthInvalidationScope.Tokens)
            {
                store.Tokens = null;
            }

            return Task.CompletedTask;
        };

        using var pkce = OAuthTestHelpers.MockPkce();
        Assert.Equal(
            AuthResult.Redirect,
            await OAuth.AuthAsync(
                provider,
                ServerUrl,
                fetchFn: CreateFetch(_ => Task.FromResult(InvalidGrant()))
            )
        );
        Assert.Null(store.Tokens);
    }

    [Theory]
    [MemberData(nameof(RejectedCodeCases))]
    [UpstreamTest(
        Id + "preserves $name credentials when an authorization code is rejected",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesCredentialsWhenAnAuthorizationCodeIsRejected(string name)
    {
        var tokens = name switch
        {
            "existing" => OldTokens(),
            "newer" => NewTokens(),
            _ => null,
        };
        var store = new TokenStore { Tokens = tokens };
        // No StoredState hook: the rejected code reaches the token endpoint.
        var provider = CreateProvider(store);
        var tokenCalls = new List<UrlSearchParams>();
        var fetch = CreateFetch(parameters =>
        {
            tokenCalls.Add(parameters);
            return Task.FromResult(InvalidGrant());
        });

        await Assert.ThrowsAsync<InvalidGrantError>(() =>
            OAuth.AuthAsync(provider, ServerUrl, authorizationCode: "rejected-code", fetchFn: fetch)
        );

        Assert.Same(tokens, store.Tokens);
        Assert.Empty(provider.Invalidations);
        Assert.Empty(provider.SavedTokens);
        Assert.Empty(provider.RedirectedTo);
        var call = Assert.Single(tokenCalls);
        Assert.Equal("authorization_code", call.Get("grant_type"));
    }

    [Fact]
    [UpstreamTest(
        Id + "preserves tokens saved while an authorization-code exchange is in flight",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesTokensSavedWhileAnAuthorizationCodeExchangeIsInFlight()
    {
        var store = new TokenStore { Tokens = OldTokens() };
        var provider = CreateProvider(store);
        var tokenCalls = 0;
        var fetch = CreateFetch(_ =>
        {
            tokenCalls++;
            store.Tokens = NewTokens();
            return Task.FromResult(InvalidGrant());
        });

        await Assert.ThrowsAsync<InvalidGrantError>(() =>
            OAuth.AuthAsync(provider, ServerUrl, authorizationCode: "rejected-code", fetchFn: fetch)
        );

        Assert.Equal(Describe(NewTokens()), Describe(store.Tokens));
        Assert.Empty(provider.Invalidations);
        Assert.Equal(1, tokenCalls);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "includes the stored generation when invalidating tokens without an authorization server pin",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesTheStoredGenerationWhenInvalidatingTokensWithoutAnAuthorizationServerPin()
    {
        var store = new TokenStore { Tokens = OldTokens() };
        var provider = CreateProvider(store, withPin: false);
        var tokenCalls = 0;
        var fetch = CreateFetch(_ =>
        {
            tokenCalls++;
            return Task.FromResult(MockFetch.Json(NewTokens().ToJson()));
        });

        using var pkce = OAuthTestHelpers.MockPkce();
        Assert.Equal(
            AuthResult.Redirect,
            await OAuth.AuthAsync(provider, ServerUrl, fetchFn: fetch)
        );
        var invalidation = Assert.Single(provider.Invalidations);
        Assert.Equal(OAuthInvalidationScope.Tokens, invalidation.Scope);
        Assert.Equal(Describe(OldTokens()), Describe(invalidation.Context!.Tokens));
        Assert.Equal(0, tokenCalls);
        Assert.Null(store.Tokens);
    }

    private sealed class TokenStore
    {
        public OAuthTokens? Tokens { get; set; }
    }

    private sealed record Invalidation(
        OAuthInvalidationScope Scope,
        OAuthInvalidationContext? Context
    );

    /// <summary>Upstream's <c>createProvider</c>: shared token storage with an atomic compare-and-delete.</summary>
    private sealed class CredentialProvider : IOAuthClientProvider
    {
        private readonly TokenStore _store;

        public CredentialProvider(TokenStore store, bool withPin)
        {
            _store = store;
            if (withPin)
            {
                AuthorizationServerInformation = () =>
                    Task.FromResult<OAuthAuthorizationServerInformation?>(
                        OAuthCredentialInvalidationTests.AuthorizationServerInformation()
                    );
            }

            InvalidateCredentials = (scope, context) =>
            {
                Invalidations.Add(new Invalidation(scope, context));
                if (scope == OAuthInvalidationScope.Tokens || scope == OAuthInvalidationScope.All)
                {
                    // No await between comparison and deletion: atomic for this memory store.
                    if (
                        context == null
                        || (
                            _store.Tokens?.AccessToken == context.Tokens.AccessToken
                            && _store.Tokens?.RefreshToken == context.Tokens.RefreshToken
                        )
                    )
                    {
                        _store.Tokens = null;
                    }
                }

                return Task.CompletedTask;
            };
        }

        public string RedirectUrl => "http://localhost:3000/callback";

        public OAuthClientMetadata ClientMetadata =>
            new OAuthClientMetadata { RedirectUris = ["http://localhost:3000/callback"] };

        public Func<
            HeaderCollection,
            UrlSearchParams,
            string,
            AuthorizationServerMetadata?,
            Task
        >? AddClientAuthentication => null;

        public Func<
            OAuthInvalidationScope,
            OAuthInvalidationContext?,
            Task
        >? InvalidateCredentials { get; set; }

        public Func<Task<bool>>? IsClientInformationDynamicallyRegistered => null;

        public Func<OAuthClientInformation, Task>? SaveClientInformation => null;

        public Func<
            Task<OAuthAuthorizationServerInformation?>
        >? AuthorizationServerInformation { get; }

        public Func<
            OAuthAuthorizationServerInformation,
            Task
        >? SaveAuthorizationServerInformation => _ => Task.CompletedTask;

        public Func<string, string, Task>? ValidateAuthorizationServerURL => null;

        public Func<Task<string>>? State => null;

        public Func<string, Task>? SaveState => null;

        public Func<Task<string?>>? StoredState => null;

        public Func<string, string?, Task<Uri?>>? ValidateResourceURL => null;

        public Func<OAuthTokens, Task>? OnSaveTokens { get; set; }

        public List<Invalidation> Invalidations { get; } = [];

        public List<OAuthTokens> SavedTokens { get; } = [];

        public List<Uri> RedirectedTo { get; } = [];

        public Task<OAuthTokens?> TokensAsync() => Task.FromResult(_store.Tokens);

        public Task SaveTokensAsync(OAuthTokens tokens)
        {
            SavedTokens.Add(tokens);
            if (OnSaveTokens != null)
            {
                return OnSaveTokens(tokens);
            }

            _store.Tokens = tokens;
            return Task.CompletedTask;
        }

        public Task RedirectToAuthorizationAsync(Uri authorizationUrl)
        {
            RedirectedTo.Add(authorizationUrl);
            return Task.CompletedTask;
        }

        public Task SaveCodeVerifierAsync(string codeVerifier) => Task.CompletedTask;

        public Task<string> CodeVerifierAsync() => Task.FromResult("verifier");

        public Task<OAuthClientInformation?> ClientInformationAsync() =>
            Task.FromResult<OAuthClientInformation?>(
                new OAuthClientInformation { ClientId = "shared-client" }
            );
    }
}
