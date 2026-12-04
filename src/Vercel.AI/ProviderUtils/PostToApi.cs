// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.ProviderUtils;

/// <summary>The body of <see cref="PostToApi.PostToApiAsync{TResult}"/>. Maps to the <c>body</c> option of <c>postToApi</c>.</summary>
public sealed class PostToApiBody
{
    /// <summary>Creates a body.</summary>
    public PostToApiBody(HttpContent content, object? values)
    {
        Content = content ?? throw new ArgumentNullException(nameof(content));
        Values = values;
    }

    /// <summary>The content that is sent.</summary>
    public HttpContent Content { get; }

    /// <summary>The values that an error reports as its request body values.</summary>
    public object? Values { get; }
}

/// <summary>Sends POST requests and handles the response. Maps to <c>postJsonToApi</c>, <c>postFormDataToApi</c>, and <c>postToApi</c>.</summary>
public static class PostToApi
{
    /// <summary>Sends <paramref name="body"/> as JSON. Maps to <c>postJsonToApi</c>.</summary>
    public static Task<TResult> PostJsonToApiAsync<TResult>(
        string url,
        object? body,
        ResponseHandler<TResult> successfulResponseHandler,
        ResponseHandler<Exception> failedResponseHandler,
        IReadOnlyDictionary<string, string?>? headers = null,
        CancellationToken abortSignal = default,
        FetchFunction? fetch = null
    )
    {
        var json = body is JsonNode node ? node.ToJsonString() : JsonSerializer.Serialize(body);
        var merged = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        {
            ["Content-Type"] = "application/json",
        };
        foreach (var header in headers ?? new Dictionary<string, string?>())
        {
            merged[header.Key] = header.Value;
        }

        return PostToApiAsync(
            url,
            new PostToApiBody(ProviderExchange.Json(json), body),
            successfulResponseHandler,
            failedResponseHandler,
            merged,
            abortSignal,
            fetch
        );
    }

    /// <summary>
    /// Sends <paramref name="formData"/>. Maps to <c>postFormDataToApi</c>. An error reports each text part by name, and each file part by its file name.
    /// </summary>
    public static async Task<TResult> PostFormDataToApiAsync<TResult>(
        string url,
        MultipartFormDataContent formData,
        ResponseHandler<TResult> successfulResponseHandler,
        ResponseHandler<Exception> failedResponseHandler,
        IReadOnlyDictionary<string, string?>? headers = null,
        CancellationToken abortSignal = default,
        FetchFunction? fetch = null
    )
    {
        if (formData is null)
        {
            throw new ArgumentNullException(nameof(formData));
        }

        var values = new Dictionary<string, object?>();
        foreach (var part in formData)
        {
            var disposition = part.Headers.ContentDisposition;
            var name = disposition?.Name?.Trim('"');
            if (name is null)
            {
                continue;
            }

            values[name] =
                disposition!.FileName is { } fileName ? "<file:" + fileName.Trim('"') + ">"
                : part is StringContent ? await part.ReadAsStringAsync().ConfigureAwait(false)
                : null;
        }

        return await PostToApiAsync(
                url,
                new PostToApiBody(formData, values),
                successfulResponseHandler,
                failedResponseHandler,
                headers,
                abortSignal,
                fetch
            )
            .ConfigureAwait(false);
    }

    /// <summary>Sends <paramref name="body"/> with POST. Maps to <c>postToApi</c>.</summary>
    public static async Task<TResult> PostToApiAsync<TResult>(
        string url,
        PostToApiBody body,
        ResponseHandler<TResult> successfulResponseHandler,
        ResponseHandler<Exception> failedResponseHandler,
        IReadOnlyDictionary<string, string?>? headers = null,
        CancellationToken abortSignal = default,
        FetchFunction? fetch = null
    )
    {
        if (body is null)
        {
            throw new ArgumentNullException(nameof(body));
        }

        try
        {
            var response = await (fetch ?? FetchFunctions.GetOriginalFetch())(
                url,
                new FetchRequestInit
                {
                    Method = "POST",
                    Headers = ApiCall.WithUserAgent(headers),
                    Body = body.Content,
                    Signal = abortSignal,
                }
            )
                .ConfigureAwait(false);
            return await ApiCall
                .ProcessResponseAsync(
                    response,
                    url,
                    body.Values,
                    successfulResponseHandler,
                    failedResponseHandler,
                    abortSignal
                )
                .ConfigureAwait(false);
        }
        catch (Exception error)
        {
            var handled = ApiCall.Handle(error, url, body.Values);
            if (ReferenceEquals(handled, error))
            {
                throw;
            }

            throw handled;
        }
    }
}
