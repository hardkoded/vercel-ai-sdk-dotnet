// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>Port of <c>google-error.ts</c>.</summary>
internal static class GoogleError
{
    /// <summary>Google RPC status names can be sent without a numeric HTTP error code.</summary>
    internal static int? MapGoogleErrorStatusToHttpStatusCode(string? status) =>
        status switch
        {
            "CANCELLED" => 499,
            "INVALID_ARGUMENT" or "FAILED_PRECONDITION" or "OUT_OF_RANGE" => 400,
            "DEADLINE_EXCEEDED" => 504,
            "NOT_FOUND" => 404,
            "ALREADY_EXISTS" or "ABORTED" => 409,
            "PERMISSION_DENIED" => 403,
            "UNAUTHENTICATED" => 401,
            "RESOURCE_EXHAUSTED" => 429,
            "UNIMPLEMENTED" => 501,
            "UNKNOWN" or "INTERNAL" or "DATA_LOSS" => 500,
            "UNAVAILABLE" => 503,
            _ => null,
        };

    /// <summary>
    /// Parses a Google error body against <c>googleErrorDataSchema</c>. Returns the whole body, so
    /// <c>error.details</c> such as <c>google.rpc.RetryInfo</c> is kept, or null when it does not match.
    /// </summary>
    internal static object? ParseErrorData(string body)
    {
        try
        {
            using var document = JsonStrings.ParseDocument(body);
            var root = document.RootElement;
            if (
                root.ValueKind == JsonValueKind.Object
                && root.TryGetProperty("error", out var error)
                && error.ValueKind == JsonValueKind.Object
                && error.TryGetProperty("code", out var code)
                && code.ValueKind is JsonValueKind.Number or JsonValueKind.Null
                && error.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.String
                && error.TryGetProperty("status", out var status)
                && status.ValueKind == JsonValueKind.String
                && (
                    !error.TryGetProperty("details", out var details)
                    || details.ValueKind is JsonValueKind.Array or JsonValueKind.Null
                )
            )
            {
                return root.Clone();
            }
        }
        catch (JsonException) { }

        return null;
    }

    /// <summary>
    /// Parses a Decisions API error body against <c>googleDecisionErrorSchema</c>: a string <c>message</c>, a string or numeric
    /// <c>code</c>, an optional <c>status</c> and optional <c>details</c>. Maps to <c>googleDecisionFailedResponseHandler</c>.
    /// </summary>
    internal static object? ParseDecisionErrorData(string body)
    {
        try
        {
            using var document = JsonStrings.ParseDocument(body);
            var root = document.RootElement;
            if (
                root.ValueKind == JsonValueKind.Object
                && root.TryGetProperty("error", out var error)
                && error.ValueKind == JsonValueKind.Object
                && error.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.String
                && (
                    !error.TryGetProperty("code", out var code)
                    || code.ValueKind
                        is JsonValueKind.String
                            or JsonValueKind.Number
                            or JsonValueKind.Null
                )
                && (
                    !error.TryGetProperty("status", out var status)
                    || status.ValueKind is JsonValueKind.String or JsonValueKind.Null
                )
                && (
                    !error.TryGetProperty("details", out var details)
                    || details.ValueKind is JsonValueKind.Array or JsonValueKind.Null
                )
            )
            {
                return root.Clone();
            }
        }
        catch (JsonException) { }

        return null;
    }
}
