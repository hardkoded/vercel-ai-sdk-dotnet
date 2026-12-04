// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;

namespace Vercel.AI.ProviderUtils;

/// <summary>The options of one <see cref="FetchFunction"/> call. Maps to the <c>RequestInit</c> that upstream passes to <c>fetch</c>.</summary>
public sealed class FetchRequestInit
{
    /// <summary>HTTP method. Defaults to <c>GET</c>.</summary>
    public string Method { get; init; } = "GET";

    /// <summary>Request headers, with lower-case names. A <c>Content-Type</c> header belongs to <see cref="Body"/>.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; init; } =
        new Dictionary<string, string>();

    /// <summary>Request body. Maps to <c>body</c>. A streamed body is sent as it is read, like upstream's <c>duplex: 'half'</c>.</summary>
    public HttpContent? Body { get; init; }

    /// <summary><c>manual</c> when the caller follows redirects itself. <c>null</c> lets the fetch follow them.</summary>
    public string? Redirect { get; init; }

    /// <summary>Cancellation token. Maps to <c>signal</c>.</summary>
    public CancellationToken Signal { get; init; }
}

/// <summary>Sends a request. Maps to <c>FetchFunction</c>. The default sends it with <see cref="HttpClient"/>.</summary>
public delegate Task<HttpResponseMessage> FetchFunction(string url, FetchRequestInit init);

/// <summary>The fetch that a call uses when none is passed. Maps to <c>getOriginalFetch</c> (<c>globalThis.fetch</c>).</summary>
public static class FetchFunctions
{
    private static readonly Lazy<HttpClient> FollowClient = new Lazy<HttpClient>(() =>
        new HttpClient()
    );

    /// <summary>Replaces the default fetch, like assigning <c>globalThis.fetch</c>. <c>null</c> restores the <see cref="HttpClient"/> fetch.</summary>
    public static FetchFunction? GlobalFetch { get; set; }

    /// <summary>Returns <see cref="GlobalFetch"/>, or a fetch that sends through a shared <see cref="HttpClient"/>.</summary>
    public static FetchFunction GetOriginalFetch()
    {
        return GlobalFetch ?? DefaultFetchAsync;
    }

    private static async Task<HttpResponseMessage> DefaultFetchAsync(
        string url,
        FetchRequestInit init
    )
    {
        var request = new HttpRequestMessage(new HttpMethod(init.Method), url);
        try
        {
            request.Content = init.Body;
            foreach (var header in init.Headers)
            {
                if (!request.Headers.TryAddWithoutValidation(header.Key, header.Value))
                {
                    if (init.Body is null)
                    {
                        continue;
                    }

                    init.Body.Headers.Remove(header.Key);
                    init.Body.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            var client = string.Equals(init.Redirect, "manual", StringComparison.Ordinal)
                ? ProviderExchange.DownloadClient((HttpClient?)null)
                : FollowClient.Value;
            return await client
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, init.Signal)
                .ConfigureAwait(false);
        }
        catch
        {
            request.Dispose();
            throw;
        }
    }
}
