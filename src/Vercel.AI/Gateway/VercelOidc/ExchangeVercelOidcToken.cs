// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway.VercelOidc;

/// <summary>Maps to <c>ExchangeVercelOidcTokenOptions</c>.</summary>
internal sealed class ExchangeVercelOidcTokenOptions
{
    /// <summary>The token to exchange.</summary>
    public string Token { get; set; } = "";

    /// <summary>Audience to set on the exchanged token.</summary>
    public string? Audience { get; set; }

    /// <summary>JTI to set on the exchanged token.</summary>
    public string? Jti { get; set; }

    /// <summary>Exchanges again even when a cached token exists. The new token replaces the cached one.</summary>
    public bool SkipCache { get; set; }
}

/// <summary>
/// A bounded, expiry-aware cache of exchanged tokens. An entry is dropped when its expiry passes, and the least
/// recently used entry is dropped beyond the size limit. Maps to <c>TokenCache</c>.
/// </summary>
internal sealed class TokenCache(int maxEntries)
{
    private readonly Dictionary<string, LinkedListNode<CacheEntry>> _entries = new(
        StringComparer.Ordinal
    );

    // Least recently used first.
    private readonly LinkedList<CacheEntry> _order = new();

    public string? Get(string key)
    {
        lock (_entries)
        {
            if (!_entries.TryGetValue(key, out var node))
            {
                return null;
            }

            if (node.Value.ExpiresAt <= OidcRuntime.Now())
            {
                Remove(node);
                return null;
            }

            _order.Remove(node);
            _order.AddLast(node);
            return node.Value.Token;
        }
    }

    public void Set(string key, string token, double expiresAt)
    {
        lock (_entries)
        {
            if (_entries.TryGetValue(key, out var existing))
            {
                Remove(existing);
            }

            _entries[key] = _order.AddLast(new CacheEntry(key, token, expiresAt));
            while (_entries.Count > maxEntries)
            {
                Remove(_order.First!);
            }
        }
    }

    private void Remove(LinkedListNode<CacheEntry> node)
    {
        _entries.Remove(node.Value.Key);
        _order.Remove(node);
    }

    private sealed record CacheEntry(string Key, string Token, double ExpiresAt);
}

/// <summary>Maps to <c>exchange-vercel-oidc-token.ts</c> in <c>@vercel/oidc</c>.</summary>
internal static class VercelOidcTokenExchange
{
    private const int MaxCacheEntries = 1000;

    private static readonly TokenCache s_tokenCache = new(MaxCacheEntries);
    private static readonly AsyncLocal<TokenCache?> s_tokenCacheOverride = new();

    /// <summary>Test seam: upstream's tests reload the module to start with an empty cache.</summary>
    internal static void ResetTokenCache() =>
        s_tokenCacheOverride.Value = new TokenCache(MaxCacheEntries);

    /// <summary>Exchanges a Vercel OIDC token for a Vercel token with a custom audience.</summary>
    public static async Task<string> ExchangeVercelOidcTokenAsync(
        ExchangeVercelOidcTokenOptions options,
        CancellationToken cancellationToken
    )
    {
        var tokenCache = s_tokenCacheOverride.Value ?? s_tokenCache;
        var cacheKey = GetCacheKey(options);
        if (!options.SkipCache && tokenCache.Get(cacheKey) is { } cached)
        {
            return cached;
        }

        var requestBody = new JsonObject { ["token"] = JsonStrings.Node(options.Token) };
        if (options.Audience is not null)
        {
            requestBody["aud"] = JsonStrings.Node(options.Audience);
        }

        if (!string.IsNullOrEmpty(options.Jti))
        {
            requestBody["jti"] = JsonStrings.Node(options.Jti);
        }

        using var client = OAuth.CreateHttpClient();
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://oidc.vercel.com/~token"
        )
        {
            Content = new StringContent(requestBody.StringifyJson()),
        };
        request.Content.Headers.ContentType = new("application/json");
        request.Headers.TryAddWithoutValidation("Accept", "application/json");
        request.Headers.TryAddWithoutValidation(
            "User-Agent",
            "@vercel/oidc@" + Operations.AiSdkVersion.Version
        );
        using var response = await client
            .SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                "Failed to exchange token: "
                    + await ReadErrorMessageAsync(response, cancellationToken).ConfigureAwait(false)
            );
        }

        JsonNode? data;
        try
        {
            data = SecureJson.ParseNode(
                await CancellableReads
                    .ReadAsStringAsync(response.Content, cancellationToken)
                    .ConfigureAwait(false)
            );
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new InvalidOperationException(
                "Failed to exchange token: response was not valid JSON"
            );
        }

        if (
            data is not JsonObject body
            || body["token"] is not JsonValue value
            || !value.TryGetValue<string>(out var token)
        )
        {
            throw new InvalidOperationException(
                "Failed to exchange token: response did not contain a token"
            );
        }

        // `expiry` is the `exp` claim of the exchanged token, in Unix seconds.
        if (body["expiry"] is JsonValue expiry && expiry.TryGetValue<double>(out var seconds))
        {
            var expiresAt = seconds * 1000;
            if (expiresAt > OidcRuntime.Now())
            {
                tokenCache.Set(cacheKey, token, expiresAt);
            }
        }

        return token;
    }

    // Hashed, so the source token is not kept as a key.
    private static string GetCacheKey(ExchangeVercelOidcTokenOptions options)
    {
        var input = new JsonArray(
            JsonStrings.Node(options.Token),
            JsonStrings.Node(options.Audience),
            JsonStrings.Node(options.Jti)
        ).StringifyJson();
        using var sha256 = SHA256.Create();
        return Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(input)));
    }

    // The endpoint answers an error with `{ "error": string }`.
    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var text = await CancellableReads
                .ReadAsStringAsync(response.Content, cancellationToken)
                .ConfigureAwait(false);
            if (
                SecureJson.ParseNode(text) is JsonObject data
                && data["error"] is JsonValue value
                && value.TryGetValue<string>(out var error)
            )
            {
                return error;
            }
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            // Fall back to the status text below.
        }

        return string.IsNullOrEmpty(response.ReasonPhrase)
            ? "HTTP " + (int)response.StatusCode
            : response.ReasonPhrase!;
    }
}
