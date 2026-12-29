// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Gateway.VercelOidc;

/// <summary>Options for <see cref="VercelOidcToken.GetVercelOidcTokenAsync"/>. Maps to the <c>options</c> of <c>getVercelOidcToken</c>.</summary>
internal sealed class VercelOidcTokenOptions
{
    /// <summary>Exchange the token for one with this audience.</summary>
    public string? Audience { get; set; }

    /// <summary>Treat the token as expired this many milliseconds before it is.</summary>
    public double? ExpirationBufferMs { get; set; }

    /// <summary>JTI of the exchanged token. Used only with <see cref="Audience"/>.</summary>
    public string? Jti { get; set; }

    /// <summary>Project id. Read from <c>.vercel/project.json</c> when unset.</summary>
    public string? Project { get; set; }

    /// <summary>Exchange again even when a cached token exists. Used only with <see cref="Audience"/>.</summary>
    public bool SkipCache { get; set; }

    /// <summary>Team id. Read from <c>.vercel/project.json</c> when unset.</summary>
    public string? Team { get; set; }
}

/// <summary>Maps to <c>get-vercel-oidc-token-with-refresh.ts</c> in <c>@vercel/oidc</c>.</summary>
internal static class VercelOidcToken
{
    /// <summary>
    /// Returns the OIDC token, refreshing it through the Vercel CLI credentials when it is missing or expired. The token
    /// comes from the request context, else the file named by <c>VERCEL_OIDC_TOKEN_FILE</c>, else <c>VERCEL_OIDC_TOKEN</c>.
    /// </summary>
    public static async Task<string> GetVercelOidcTokenAsync(
        VercelOidcTokenOptions? options,
        CancellationToken cancellationToken
    )
    {
        var token = "";
        Exception? err = null;
        var tokenFromFile = string.IsNullOrEmpty(
            VercelEnvironment.GetContextHeader("x-vercel-oidc-token")
        )
            ? await TryOidcTokenFromFileAsync(cancellationToken).ConfigureAwait(false)
            : null;
        try
        {
            token = tokenFromFile ?? GetVercelOidcTokenSync();
        }
        catch (InvalidOperationException error)
        {
            err = error;
        }

        try
        {
            if (
                token.Length == 0
                || TokenUtil.IsExpired(
                    TokenUtil.GetTokenPayload(token),
                    options?.ExpirationBufferMs ?? 0
                )
            )
            {
                await Token.RefreshTokenAsync(options, cancellationToken).ConfigureAwait(false);
                token = GetVercelOidcTokenSync();
            }
        }
        catch (Exception error) when (!cancellationToken.IsCancellationRequested)
        {
            throw new VercelOidcTokenError(
                (err is null ? "" : err.Message + "\n") + error.Message,
                error
            );
        }

        if (!string.IsNullOrEmpty(options?.Audience))
        {
            token = await VercelOidcTokenExchange
                .ExchangeVercelOidcTokenAsync(
                    new ExchangeVercelOidcTokenOptions
                    {
                        Token = token,
                        Audience = options!.Audience,
                        Jti = options.Jti,
                        SkipCache = options.SkipCache,
                    },
                    cancellationToken
                )
                .ConfigureAwait(false);
        }

        return token;
    }

    /// <summary>
    /// Reads the OIDC token from the <c>x-vercel-oidc-token</c> header of the Vercel request context
    /// (<see cref="VercelRequestContext"/>), then from <c>VERCEL_OIDC_TOKEN</c> when the header is absent (upstream <c>??</c>).
    /// The refresh in <see cref="GetVercelOidcTokenAsync"/> only updates <c>VERCEL_OIDC_TOKEN</c>, so an expired request
    /// header token is still the one found afterwards, as upstream; hosts must supply a fresh request token.
    /// </summary>
    public static string GetVercelOidcTokenSync()
    {
        var token = VercelEnvironment.GetContextHeader("x-vercel-oidc-token");
        if (token is null)
        {
            token = Environment.GetEnvironmentVariable(
                VercelEnvironment.OidcTokenEnvironmentVariable
            );
        }

        if (string.IsNullOrEmpty(token))
        {
            throw new InvalidOperationException(
                "The 'x-vercel-oidc-token' header is missing from the request. Do you have the OIDC option enabled in the Vercel project settings?"
            );
        }

        return token!;
    }

    private static async Task<string?> TryOidcTokenFromFileAsync(
        CancellationToken cancellationToken
    )
    {
        var tokenFile = Environment.GetEnvironmentVariable("VERCEL_OIDC_TOKEN_FILE");
        if (string.IsNullOrEmpty(tokenFile))
        {
            return null;
        }

#if NET
        var text = await File.ReadAllTextAsync(tokenFile, cancellationToken).ConfigureAwait(false);
#else
        using var reader = new StreamReader(tokenFile);
        cancellationToken.ThrowIfCancellationRequested();
        var text = await reader.ReadToEndAsync().ConfigureAwait(false);
#endif
        var token = text.Trim();
        if (token.Length == 0)
        {
            throw new VercelOidcTokenError($"The Vercel OIDC token file is empty: {tokenFile}");
        }

        return token;
    }
}
