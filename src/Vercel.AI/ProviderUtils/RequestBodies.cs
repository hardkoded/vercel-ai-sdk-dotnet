// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using System.Text;
using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace Vercel.AI.ProviderUtils;

/// <summary>A request body that keeps its text, so an error can report it after the send disposed the content.</summary>
internal sealed class JsonBodyContent(string body) : StringContent(body, Encoding.UTF8)
{
    public string Body { get; } = body;
}

/// <summary>Builds the <c>requestBodyValues</c> of an <c>APICallError</c> from what a request sends.</summary>
internal static class RequestBodies
{
    /// <summary>
    /// Runs a model's own check of a response, and gives an <see cref="ApiException"/> it throws the request body values.
    /// .NET-only: upstream runs these checks in the response handler, which holds <c>requestBodyValues</c>.
    /// </summary>
    internal static T Read<T>(Func<object?>? requestBodyValues, Func<T> read)
    {
        try
        {
            return read();
        }
        catch (ApiException error)
        {
            error.SetRequestBodyValues(requestBodyValues?.Invoke());
            throw;
        }
    }

    /// <summary>The <c>{}</c> of <c>getFromApi</c>, for a request without a body.</summary>
    internal static object NoBody() => FromJson(null);

    /// <summary>The parsed body, <c>{}</c> for none, or the text itself when it is not JSON.</summary>
    internal static object FromJson(string? body)
    {
        if (body is null)
        {
            return new Dictionary<string, object?>();
        }

        try
        {
            // The body is the SDK's own, so it is read back with a depth limit that cannot reject it.
#pragma warning disable RS0030 // JSON the SDK wrote.
            using var document = JsonStrings.ParseDocument(
                body,
                new JsonDocumentOptions { MaxDepth = int.MaxValue }
            );
#pragma warning restore RS0030
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            return body;
        }
    }

    /// <summary>
    /// Call before the send, which can dispose the content. The text is parsed only when the result is read, for an error.
    /// Raw bytes and streams give null: their caller passes the values itself.
    /// </summary>
    internal static async Task<Func<object?>> CaptureAsync(HttpContent? content)
    {
        switch (content)
        {
            case null:
                return static () => FromJson(null);
            case MultipartFormDataContent formData:
                var values = await FromFormDataAsync(formData).ConfigureAwait(false);
                return () => values;
            case JsonBodyContent json:
                var body = json.Body;
                return () => FromJson(body);
            case StringContent text:
                var value = await text.ReadAsStringAsync().ConfigureAwait(false);
                return () => FromJson(value);
            default:
                return static () => null;
        }
    }

    /// <summary>Each text part by name, and each file part by its file name. Maps to the <c>values</c> of <c>postFormDataToApi</c>.</summary>
    internal static async Task<Dictionary<string, object?>> FromFormDataAsync(
        MultipartFormDataContent formData
    )
    {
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
                : part is StringContent ? await ReadPartAsync(part).ConfigureAwait(false)
                : null;
        }

        return values;
    }

    private static async Task<string> ReadPartAsync(HttpContent part)
    {
        // Reading a part buffers it, which would add a Content-Length header to the part that is sent.
        var hadLength = part.Headers.Contains("Content-Length");
        var value = await part.ReadAsStringAsync().ConfigureAwait(false);
        if (!hadLength)
        {
            part.Headers.ContentLength = null;
        }

        return value;
    }
}
