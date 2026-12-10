// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// The response handling that upstream repeats in <c>getFromApi</c>, <c>deleteFromApi</c>, <c>postToApi</c>, and
/// <c>postMultipartStreamToApi</c>. .NET-only: one copy instead of four.
/// </summary>
internal static class ApiCall
{
    /// <summary>The runtime part of the user agent. A test replaces it, like upstream's mock of <c>getRuntimeEnvironmentUserAgent</c>.</summary>
    internal static Func<string> GetRuntimeEnvironmentUserAgent { get; set; } =
        () => ProviderValues.GetRuntimeEnvironmentUserAgent();

    /// <summary>Adds <c>ai-sdk-provider-utils/{version}</c> and the runtime to the user agent, and drops headers without a value.</summary>
    internal static Dictionary<string, string> WithUserAgent(
        IEnumerable<KeyValuePair<string, string?>>? headers
    )
    {
        return ProviderValues.WithUserAgentSuffix(
            headers,
            "ai-sdk-provider-utils/" + Vercel.AI.Operations.AiSdkVersion.Version,
            GetRuntimeEnvironmentUserAgent()
        );
    }

    /// <summary>Throws what <see cref="FetchErrors.HandleFetchError"/> makes of <paramref name="error"/>, keeping the stack of an unchanged error.</summary>
    internal static Exception Handle(Exception error, string url, object? requestBodyValues)
    {
        return FetchErrors.HandleFetchError(error, url, requestBodyValues!);
    }

    /// <summary>
    /// Runs the failed or successful handler on <paramref name="response"/>. A failed response throws the handler's error. An error of a
    /// handler that is not an abort or an <see cref="ApiException"/> is wrapped, with the status and headers of the response.
    /// The response is disposed after the handler finishes, whether it returns or throws.
    /// </summary>
    internal static async Task<TResult> ProcessResponseAsync<TResult>(
        HttpResponseMessage response,
        string url,
        object? requestBodyValues,
        ResponseHandler<TResult> successfulResponseHandler,
        ResponseHandler<Exception> failedResponseHandler,
        CancellationToken cancellationToken
    )
    {
        var responseHeaders = JsonStreams.ExtractResponseHeaders(response);
        if (!response.IsSuccessStatusCode)
        {
            Exception value;
            try
            {
                value = await failedResponseHandler(
                        response,
                        url,
                        requestBodyValues,
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }
            catch (Exception error) when (!IsPassedThrough(error))
            {
                throw Wrap(
                    "Failed to process error response",
                    error,
                    response,
                    url,
                    responseHeaders,
                    requestBodyValues
                );
            }
            finally
            {
                response.Dispose();
            }

            throw value;
        }

        var keepOpen = false;
        try
        {
            var result = await successfulResponseHandler(
                    response,
                    url,
                    requestBodyValues,
                    cancellationToken
                )
                .ConfigureAwait(false);
            keepOpen = result is IOwnsResponse { OwnsResponse: true };
            return result;
        }
        catch (Exception error) when (!IsPassedThrough(error))
        {
            throw Wrap(
                "Failed to process successful response",
                error,
                response,
                url,
                responseHeaders,
                requestBodyValues
            );
        }
        finally
        {
            // An event stream reads the body after this call returns and releases the response itself.
            if (!keepOpen)
            {
                response.Dispose();
            }
        }
    }

    private static bool IsPassedThrough(Exception error)
    {
        return AbortErrors.IsAbortError(error) || error is ApiException;
    }

    private static ApiException Wrap(
        string message,
        Exception cause,
        HttpResponseMessage response,
        string url,
        IReadOnlyDictionary<string, string> responseHeaders,
        object? requestBodyValues
    )
    {
        var statusCode = (int)response.StatusCode;
        return new ApiException(message, statusCode, null, cause)
        {
            Url = url,
            ResponseHeaders = responseHeaders,
            RequestBodyValues = requestBodyValues,
        };
    }
}
