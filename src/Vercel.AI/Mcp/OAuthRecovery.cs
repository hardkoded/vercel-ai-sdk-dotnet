// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.Util;

namespace Vercel.AI.Mcp;

/// <summary>
/// Runs one OAuth recovery flow for concurrent <c>401</c> responses of an MCP transport. Maps to <c>authorizeOnce</c>,
/// <c>commonHeaders</c> authorization, and <c>accessTokenChanged</c> of the upstream transports.
/// </summary>
internal sealed class OAuthRecovery(HttpClient httpClient, Uri url, IOAuthClientProvider provider)
{
    private readonly object _gate = new object();
    private Task<AuthResult>? _authTask;

    /// <summary>Sets <c>Authorization: Bearer</c> from the provider's tokens, when it has an access token.</summary>
    public async Task ApplyAuthorizationAsync(HttpRequestMessage request)
    {
        var tokens = await provider.TokensAsync().ConfigureAwait(false);
        if (!string.IsNullOrEmpty(tokens?.AccessToken))
        {
            request.Headers.Remove("Authorization");
            request.Headers.TryAddWithoutValidation(
                "Authorization",
                "Bearer " + tokens!.AccessToken
            );
        }
    }

    /// <summary>Whether the provider now holds an access token other than the one the request used.</summary>
    public async Task<bool> AccessTokenChangedAsync(string? requestAuthorization)
    {
        var accessToken = (await provider.TokensAsync().ConfigureAwait(false))?.AccessToken;
        return !string.IsNullOrEmpty(accessToken)
            && requestAuthorization != "Bearer " + accessToken;
    }

    /// <summary>Starts the OAuth flow unless one is running, and waits for it. The flow is shared by concurrent callers.</summary>
    public async Task<AuthResult> AuthorizeOnceAsync(
        WWWAuthenticateParams challenge,
        CancellationToken cancellationToken
    )
    {
        Task<AuthResult> task;
        lock (_gate)
        {
            _authTask ??= RunAsync(challenge);
            task = _authTask;
        }

        if (!cancellationToken.CanBeCanceled)
        {
            return await task.ConfigureAwait(false);
        }

        var cancelled = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        using (cancellationToken.Register(() => cancelled.TrySetResult(true)))
        {
            if (await Task.WhenAny(task, cancelled.Task).ConfigureAwait(false) != task)
            {
                throw new OperationCanceledException(cancellationToken);
            }
        }

        return await task.ConfigureAwait(false);
    }

    /// <summary>The fetch OAuth requests use: the transport's own client.</summary>
    private DownloadFetch CreateFetch()
    {
        DownloadFetch fetch = (target, request) => Download.SendAsync(httpClient, target, request);
        if (!GuardedFetch.IsValidatingClient(httpClient))
        {
            // A plain client is upstream's native default fetch: it has no connect-time DNS validation.
            Download.MarkNativeDefault(fetch);
        }

        return fetch;
    }

    private async Task<AuthResult> RunAsync(WWWAuthenticateParams challenge)
    {
        try
        {
            return await OAuth
                .AuthAsync(
                    provider,
                    url.AbsoluteUri,
                    scope: challenge.Scope,
                    resourceMetadataUrl: challenge.ResourceMetadataUrl,
                    fetchFn: CreateFetch()
                )
                .ConfigureAwait(false);
        }
        finally
        {
            lock (_gate)
            {
                _authTask = null;
            }
        }
    }
}
