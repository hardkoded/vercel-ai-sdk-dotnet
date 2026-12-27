// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Topaz;

/// <summary>Response and error helpers that the Topaz image model shares.</summary>
internal static class TopazApi
{
    /// <summary>
    /// Rewrites a failed response into the Topaz error message. The image API reports errors as
    /// <c>{ "message": ... }</c> and the video API as <c>{ "message": ..., "errorCode": ... }</c>.
    /// <c>detail</c> (a message or a list of validation issues) and <c>error</c> are accepted as well.
    /// </summary>
    internal static ApiException Failed(ApiException exception, string url)
    {
        var body = exception.ResponseBody;
        var message = exception.Message;
        try
        {
            using var document = SecureJson.ParseDocument(
                string.IsNullOrWhiteSpace(body) ? "{}" : body!
            );
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                message = ErrorMessage(root);
            }
        }
        catch (JsonException)
        {
            // Not a Topaz error body. The HTTP failure message stays.
        }

        return new ApiException(message, exception.StatusCode, body)
        {
            Url = url,
            IsRetryable = exception.IsRetryable,
            ResponseHeaders = exception.ResponseHeaders,
            RequestBodyValues = exception.RequestBodyValues,
        };
    }

    private static string ErrorMessage(JsonElement root)
    {
        var message = BaseErrorMessage(root);
        var errorCode = StringProperty(root, "errorCode");
        var withCode = errorCode != null ? message + " (" + errorCode + ")" : message;

        // The video API lists field validation failures separately.
        var issues = Messages(root, "errors");
        return issues.Count > 0 ? withCode + ": " + string.Join("; ", issues) : withCode;
    }

    private static string BaseErrorMessage(JsonElement root)
    {
        if (root.TryGetProperty("detail", out var detail) && detail.ValueKind != JsonValueKind.Null)
        {
            if (detail.ValueKind == JsonValueKind.String)
            {
                return detail.GetStringValue() ?? string.Empty;
            }

            if (detail.ValueKind == JsonValueKind.Array)
            {
                var messages = MessagesFrom(detail);
                if (messages.Count > 0)
                {
                    return string.Join("; ", messages);
                }
            }
        }

        return StringProperty(root, "message")
            ?? StringProperty(root, "error")
            ?? "Unknown Topaz API error";
    }

    private static List<string> Messages(JsonElement root, string name)
    {
        return root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Array
            ? MessagesFrom(value)
            : new List<string>();
    }

    private static List<string> MessagesFrom(JsonElement array)
    {
        var messages = new List<string>();
        foreach (var issue in array.EnumerateArray())
        {
            if (issue.ValueKind == JsonValueKind.Object)
            {
                var message = StringProperty(issue, "msg");
                if (message != null)
                {
                    messages.Add(message);
                }
            }
        }

        return messages;
    }

    internal static JsonDocument Parse(string text)
    {
        try
        {
            return SecureJson.ParseDocument(text);
        }
        catch (JsonException exception)
        {
            throw new InvalidResponseDataException(
                text,
                "Invalid JSON response: " + exception.Message
            );
        }
    }

    internal static string? StringProperty(JsonElement root, string name)
    {
        return root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
    }

    internal static JsonElement? NumberProperty(JsonElement root, string name)
    {
        return root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.Clone()
            : null;
    }

    internal static bool NullableString(JsonElement root, string name)
    {
        return !root.TryGetProperty(name, out var value)
            || value.ValueKind == JsonValueKind.Null
            || value.ValueKind == JsonValueKind.String;
    }

    internal static bool NullableNumber(JsonElement root, string name)
    {
        return !root.TryGetProperty(name, out var value)
            || value.ValueKind == JsonValueKind.Null
            || value.ValueKind == JsonValueKind.Number;
    }
}
