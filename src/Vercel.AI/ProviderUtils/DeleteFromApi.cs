// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.ProviderUtils;

/// <summary>Sends a DELETE request. Maps to <c>deleteFromApi</c>.</summary>
public static class DeleteFromApi
{
    /// <summary>
    /// Sends a DELETE request. For URLs built from developer-configured endpoints only: there is no untrusted-URL validation path
    /// (use <see cref="GetFromApi.GetFromApiAsync{TResult}"/> with <c>validateUrl</c> for response-supplied URLs).
    /// </summary>
    public static async Task<TResult> DeleteFromApiAsync<TResult>(
        string url,
        ResponseHandler<TResult> successfulResponseHandler,
        ResponseHandler<Exception> failedResponseHandler,
        IReadOnlyDictionary<string, string?>? headers = null,
        CancellationToken abortSignal = default,
        FetchFunction? fetch = null
    )
    {
        try
        {
            var response = await (fetch ?? FetchFunctions.GetOriginalFetch())(
                url,
                new FetchRequestInit
                {
                    Method = "DELETE",
                    Headers = ApiCall.WithUserAgent(headers),
                    Signal = abortSignal,
                }
            )
                .ConfigureAwait(false);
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
}
