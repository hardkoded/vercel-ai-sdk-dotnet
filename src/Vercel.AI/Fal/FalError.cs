// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http;
using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Fal;

/// <summary>Fal error bodies, like upstream's <c>fal-error.ts</c>: <c>{error: {message, code}}</c>.</summary>
internal static class FalError
{
    /// <summary>Port of <c>falFailedResponseHandler</c>.</summary>
    public static ApiException FailedResponseHandler(int statusCode, string body)
    {
        return ProviderHttp.MapStatus(statusCode, ErrorToMessage(statusCode, body), body);
    }

    /// <summary>The message of a queue request that is still running.</summary>
    public const string StillInProgress = "Request is still in progress";

    /// <summary>
    /// Port of <c>falQueueFailedResponseHandler</c>. The queue answers with an error status while a request is still
    /// running, which is reported with the message <see cref="StillInProgress"/> so that callers keep polling.
    /// </summary>
    public static ApiException QueueFailedResponseHandler(int statusCode, string body)
    {
        var parsed = JsonParsing.SafeParse(body);
        if (parsed.RawValue is not { } value)
        {
            // Like upstream, the message of a body that is not JSON is the status text.
            using var response = new HttpResponseMessage((HttpStatusCode)statusCode);
            return ProviderHttp.MapStatus(statusCode, response.ReasonPhrase ?? string.Empty, body);
        }

        if (
            value.ValueKind == JsonValueKind.Object
            && value.TryGetProperty("detail", out var detail)
            && detail.ValueKind == JsonValueKind.String
            && detail.GetStringValue() == StillInProgress
        )
        {
            return new ApiException(StillInProgress, statusCode, body);
        }

        return FailedResponseHandler(statusCode, body);
    }

    private static string ErrorToMessage(int statusCode, string body)
    {
        try
        {
            using var document = JsonStrings.ParseDocument(body);
            if (
                document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("error", out var error)
                && error.ValueKind == JsonValueKind.Object
                && error.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.String
                && error.TryGetProperty("code", out var code)
                && code.ValueKind == JsonValueKind.Number
            )
            {
                return message.GetStringValue()!;
            }
        }
        catch (JsonException)
        {
            // Falls through to the shared extraction.
        }

        return JsonValues.ExtractErrorMessage(body, statusCode);
    }
}
