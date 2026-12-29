// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway.VercelOidc;

namespace Vercel.AI.Tests.VercelOidc.ExchangeVercelOidcToken;

/// <summary>Port of <c>exchange-vercel-oidc-token.test.ts</c> &gt; <c>exchangeVercelOidcToken</c> (in <c>@vercel/oidc</c>).</summary>
// The catalog covers vercel/ai only, and upstream is vercel/vercel packages/oidc, so these methods carry no UpstreamTest attribute.
public sealed class ExchangeVercelOidcTokenTests : VercelOidcTestBase
{
    private const string Audience = "https://a.example.com";

    private readonly FetchMock _fetch = new();
    private long _now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    public ExchangeVercelOidcTokenTests()
    {
        OAuth.HandlerOverride = _fetch;
        OidcRuntime.NowOverride = () => _now;
        VercelOidcTokenExchange.ResetTokenCache();
    }

    private static Task<string> ExchangeAsync(
        string token = "t",
        string audience = Audience,
        string? jti = null,
        bool skipCache = false
    ) =>
        VercelOidcTokenExchange.ExchangeVercelOidcTokenAsync(
            new ExchangeVercelOidcTokenOptions
            {
                Token = token,
                Audience = audience,
                Jti = jti,
                SkipCache = skipCache,
            },
            CancellationToken.None
        );

    private void ReturnsExchanged(long secondsFromNow = 3600)
    {
        var expiry = (_now / 1000) + secondsFromNow;
        _fetch.Returns(() => FetchMock.Json("{\"token\":\"exchanged\",\"expiry\":" + expiry + "}"));
    }

    [Fact]
    public async Task Reuses_the_cached_token_when_the_API_returns_an_expiry()
    {
        ReturnsExchanged();

        var first = await ExchangeAsync();
        var second = await ExchangeAsync();

        Assert.Equal("exchanged", first);
        Assert.Equal("exchanged", second);
        Assert.Single(_fetch.Calls);
    }

    [Fact]
    public async Task Does_not_cache_when_the_API_omits_the_expiry()
    {
        _fetch.Returns(() => FetchMock.Json("{\"token\":\"exchanged\"}"));

        await ExchangeAsync();
        await ExchangeAsync();

        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task SkipCache_bypasses_the_cache_but_still_refreshes_it()
    {
        ReturnsExchanged();

        await ExchangeAsync();
        await ExchangeAsync(skipCache: true);
        await ExchangeAsync();

        // Call 1 populates, call 2 bypasses and refreshes, call 3 hits the cache.
        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Re_exchanges_once_the_cached_token_has_expired()
    {
        _now = DateTimeOffset.Parse("2025-01-01T00:00:00Z").ToUnixTimeMilliseconds();
        ReturnsExchanged(60);

        await ExchangeAsync();
        _now += 61_000;
        await ExchangeAsync();

        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Keys_the_cache_by_token_audience_and_jti()
    {
        ReturnsExchanged();

        await ExchangeAsync();
        await ExchangeAsync(audience: "https://b.example.com");
        await ExchangeAsync(jti: "x");
        await ExchangeAsync(token: "u");

        Assert.Equal(4, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Evicts_the_least_recently_used_entry_beyond_the_size_limit()
    {
        ReturnsExchanged();

        // Fill one entry past the 1000-entry limit, evicting the oldest (token-0).
        for (var i = 0; i <= 1000; i++)
        {
            await ExchangeAsync(token: "token-" + i);
        }

        Assert.Equal(1001, _fetch.Calls.Count);

        // token-0 was evicted, so this misses and fetches again.
        await ExchangeAsync(token: "token-0");
        Assert.Equal(1002, _fetch.Calls.Count);

        // token-1000 is still the most recent entry, so this hits the cache.
        await ExchangeAsync(token: "token-1000");
        Assert.Equal(1002, _fetch.Calls.Count);
    }
}
