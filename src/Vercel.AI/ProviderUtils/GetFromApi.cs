// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.Util;

namespace Vercel.AI.ProviderUtils;

/// <summary>Sends a GET request and handles the response. Maps to <c>getFromApi</c>.</summary>
public static class GetFromApi
{
    /// <summary>
    /// Sends a GET request. A failed response throws the error of <paramref name="failedResponseHandler"/>. A transport failure goes
    /// through <see cref="FetchErrors.HandleFetchError"/>.
    /// </summary>
    /// <param name="url">URL to request.</param>
    /// <param name="successfulResponseHandler">Handles a successful response.</param>
    /// <param name="failedResponseHandler">Builds the error of a failed response.</param>
    /// <param name="headers">Request headers. A header whose value is <c>null</c> is left out.</param>
    /// <param name="abortSignal">Cancellation token. Maps to <c>abortSignal</c>.</param>
    /// <param name="fetch">Fetch to send with. Defaults to <see cref="FetchFunctions.GetOriginalFetch"/>.</param>
    /// <param name="validateUrl">
    /// <c>true</c> when <paramref name="url"/> is untrusted (for example taken from a provider response body): it is routed through
    /// <see cref="Download.FetchWithValidatedRedirectsAsync(string, HeaderCollection?, CancellationToken, int, DownloadFetch?, string?)"/>,
    /// which rejects private, loopback, and link-local targets and re-validates redirect hops. A blocked URL throws <see cref="DownloadError"/>.
    /// <c>false</c> only for a URL built from a developer-configured endpoint. <c>null</c> behaves like <c>false</c>.
    /// </param>
    /// <param name="credentialedOrigin">
    /// When set, <paramref name="headers"/> are sent only if <paramref name="url"/> is same-origin with it. The user-agent suffix is always kept.
    /// </param>
    /// <param name="trustedOrigin">
    /// A developer-configured origin, such as the provider's base URL, that is exempt from URL validation when <paramref name="validateUrl"/> is
    /// <c>true</c>. Never derive it from response data.
    /// </param>
    public static async Task<TResult> GetFromApiAsync<TResult>(
        string url,
        ResponseHandler<TResult> successfulResponseHandler,
        ResponseHandler<Exception> failedResponseHandler,
        IReadOnlyDictionary<string, string?>? headers = null,
        CancellationToken abortSignal = default,
        FetchFunction? fetch = null,
        bool? validateUrl = null,
        string? credentialedOrigin = null,
        string? trustedOrigin = null
    )
    {
        try
        {
            // Withhold caller headers when the URL is not same-origin with the origin allowed to receive credentials.
            var outgoingHeaders =
                credentialedOrigin != null && !ProviderValues.IsSameOrigin(url, credentialedOrigin)
                    ? null
                    : headers;
            var requestHeaders = ApiCall.WithUserAgent(outgoingHeaders);

            HttpResponseMessage response;
            if (validateUrl == true)
            {
                var downloadFetch = ToDownloadFetch(fetch ?? FetchFunctions.GlobalFetch);
                var validated = await Download
                    .FetchWithValidatedRedirectsAsync(
                        url,
                        new HeaderCollection(requestHeaders),
                        abortSignal,
                        fetch: downloadFetch,
                        trustedOrigin: trustedOrigin
                    )
                    .ConfigureAwait(false);
                response = ToHttpResponse(validated);
            }
            else
            {
                response = await (fetch ?? FetchFunctions.GetOriginalFetch())(
                    url,
                    new FetchRequestInit
                    {
                        Method = "GET",
                        Headers = requestHeaders,
                        Signal = abortSignal,
                    }
                )
                    .ConfigureAwait(false);
            }

            return await ApiCall
                .ProcessResponseAsync(
                    response,
                    url,
                    new Dictionary<string, object?>(),
                    successfulResponseHandler,
                    failedResponseHandler,
                    abortSignal
                )
                .ConfigureAwait(false);
        }
        catch (Exception error)
        {
            var handled = ApiCall.Handle(error, url, new Dictionary<string, object?>());
            if (ReferenceEquals(handled, error))
            {
                throw;
            }

            throw handled;
        }
    }

    private static DownloadFetch? ToDownloadFetch(FetchFunction? fetch)
    {
        if (fetch is null)
        {
            return null;
        }

        return async (url, request) =>
        {
            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in request.Headers.Entries())
            {
                headers[header.Key.ToLowerInvariant()] = headers.TryGetValue(
                    header.Key,
                    out var existing
                )
                    ? existing + ", " + header.Value
                    : header.Value;
            }

            using var response = await fetch(
                    url,
                    new FetchRequestInit
                    {
                        Method = request.Method,
                        Headers = headers,
                        Redirect = request.Redirect,
                        Signal = request.AbortSignal,
                    }
                )
                .ConfigureAwait(false);
            var responseHeaders = new HeaderCollection();
            foreach (var header in response.Headers)
            {
                responseHeaders.Add(header.Key, string.Join(", ", header.Value));
            }

            var bytes = Array.Empty<byte>();
            if (response.Content is not null)
            {
                foreach (var header in response.Content.Headers)
                {
                    responseHeaders.Add(header.Key, string.Join(", ", header.Value));
                }

                bytes = await ResponseBodies
                    .ReadResponseWithSizeLimitAsync(
                        response,
                        url,
                        request.MaxBytes,
                        request.AbortSignal
                    )
                    .ConfigureAwait(false);
            }

            return new DownloadResponse(
                (int)response.StatusCode,
                response.ReasonPhrase,
                responseHeaders,
                bytes
            );
        };
    }

    private static HttpResponseMessage ToHttpResponse(DownloadResponse response)
    {
        var message = new HttpResponseMessage((System.Net.HttpStatusCode)response.Status)
        {
            ReasonPhrase = response.StatusText,
            Content = new ByteArrayContent(response.Body ?? Array.Empty<byte>()),
        };
        foreach (var header in response.Headers.Entries())
        {
            if (!message.Headers.TryAddWithoutValidation(header.Key, header.Value))
            {
                message.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        return message;
    }
}
