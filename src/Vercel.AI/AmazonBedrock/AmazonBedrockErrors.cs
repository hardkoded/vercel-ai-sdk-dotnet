// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.AmazonBedrock;

/// <summary>Maps a Bedrock JSON error body onto the SDK exception hierarchy.</summary>
public static class AmazonBedrockErrors
{
    /// <summary>
    /// Returns the provider message. When <c>type</c> is present the message is <c>{type}: {message}</c>.
    /// </summary>
    public static string? FormatMessage(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var document = SecureJson.ParseDocument(body);
            return FormatMessage(document.RootElement);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Formats a parsed Bedrock error object.</summary>
    public static string? FormatMessage(JsonElement root)
    {
        if (
            root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("message", out var messageElement)
            || messageElement.ValueKind != JsonValueKind.String
        )
        {
            return null;
        }

        var message = messageElement.GetStringValue() ?? string.Empty;
        if (
            root.TryGetProperty("type", out var typeElement)
            && typeElement.ValueKind == JsonValueKind.String
        )
        {
            var type = typeElement.GetStringValue();
            if (!string.IsNullOrEmpty(type))
            {
                return type + ": " + message;
            }
        }

        return message;
    }

    /// <summary>Creates the status exception, using the Bedrock <c>type</c> prefix when the body has one.</summary>
    public static ApiException Create(int statusCode, string? body) =>
        ProviderHttp.MapStatus(statusCode, ErrorMessage(statusCode, body), body);

    /// <summary>
    /// The exception of a failed <paramref name="response"/>, with the URL, headers, request body values, and parsed
    /// error of the call, as <c>amazonBedrockFailedResponseHandler</c> sets them.
    /// </summary>
    internal static ApiException Create(
        HttpResponseMessage response,
        string? body,
        string url,
        object? requestBodyValues
    )
    {
        var statusCode = (int)response.StatusCode;
        var error = ProviderHttp.MapStatusWithHeaders(
            statusCode,
            ErrorMessage(statusCode, body),
            body,
            JsonStreams.ExtractResponseHeaders(response),
            url,
            requestBodyValues
        );
        error.SetErrorData(ParseErrorData(body));
        return error;
    }

    // The body when it matches AmazonBedrockErrorSchema, as APICallError.data holds it.
    private static object? ParseErrorData(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var document = SecureJson.ParseDocument(body!);
            var root = document.RootElement;
            return
                FormatMessage(root) is null
                || (
                    root.TryGetProperty("type", out var type)
                    && type.ValueKind is not (JsonValueKind.String or JsonValueKind.Null)
                )
                ? null
                : root.Clone();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string ErrorMessage(int statusCode, string? body) =>
        FormatMessage(body) ?? JsonValues.ExtractErrorMessage(body, statusCode);
}
