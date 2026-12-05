// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Deepgram;

/// <summary>The handshake headers and authentication subprotocols of a Deepgram WebSocket.</summary>
internal sealed class DeepgramWebSocketAuth
{
    private static readonly Regex Credentials = new Regex(
        @"^(Token|Bearer) (\S+)\z",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private DeepgramWebSocketAuth(
        IReadOnlyDictionary<string, string?> headers,
        IReadOnlyList<string>? protocols
    )
    {
        Headers = headers;
        Protocols = protocols;
    }

    /// <summary>Handshake headers, keyed by lower-case name.</summary>
    public IReadOnlyDictionary<string, string?> Headers { get; }

    /// <summary>Authentication subprotocols, or <c>null</c> when the request has no authorization header.</summary>
    public IReadOnlyList<string>? Protocols { get; }

    /// <summary>
    /// Resolves the handshake headers and authentication subprotocols for a Deepgram WebSocket from the provider and
    /// per-call headers. Maps to <c>resolveDeepgramWebSocketAuth</c>.
    /// </summary>
    internal static async Task<DeepgramWebSocketAuth> ResolveDeepgramWebSocketAuthAsync(
        DeepgramProvider provider,
        IEnumerable<KeyValuePair<string, string?>> callHeaders,
        CancellationToken cancellationToken
    )
    {
        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (
            var source in new IEnumerable<KeyValuePair<string, string?>>[]
            {
                await provider.CreateHeadersAsync(cancellationToken).ConfigureAwait(false),
                callHeaders,
            }
        )
        {
            foreach (var pair in source)
            {
                headers[pair.Key.ToLowerInvariant()] = pair.Value;
            }
        }

        headers.TryGetValue("authorization", out var authorization);
        // The subprotocol authentication channel also works with native WebSockets, which cannot send custom HTTP
        // headers. Never put credentials in the URL.
        var match = authorization is null ? null : Credentials.Match(authorization);
        if (authorization is not null && !match!.Success)
        {
            throw new InvalidArgumentException(
                "headers",
                null,
                "Deepgram streaming authorization must use the Token or Bearer scheme."
            );
        }

        return new DeepgramWebSocketAuth(
            headers,
            match is not null
                ? [match.Groups[1].Value.ToLowerInvariant(), match.Groups[2].Value]
                : null
        );
    }
}
