// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>
/// Meta uses the OpenAI error envelope: <c>{ error: { message, type, param, code } }</c>. Maps to
/// <c>metaErrorDataSchema</c> and <c>metaFailedResponseHandler</c> in <c>meta-error.ts</c>.
/// </summary>
internal static class MetaError
{
    /// <summary>Maps to <c>metaFailedResponseHandler</c>.</summary>
    public static ApiException FailedResponseHandler(int statusCode, string body)
    {
        var exception = ProviderHttp.MapStatus(statusCode, ErrorToMessage(statusCode, body), body);
        exception.SetErrorData(ParseErrorData(body));
        return exception;
    }

    /// <summary>The parsed body of a failed response, or null when it is not JSON.</summary>
    internal static object? ParseErrorData(string body)
    {
        try
        {
            using var document = JsonStrings.ParseDocument(body);
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            // Not JSON: the exception carries no parsed data.
            return null;
        }
    }

    /// <summary>Maps to <c>errorToMessage</c>: the message of the error envelope.</summary>
    internal static string ErrorToMessage(int statusCode, string body)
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
