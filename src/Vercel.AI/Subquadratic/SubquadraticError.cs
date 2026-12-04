// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;

namespace Vercel.AI.Subquadratic;

/// <summary>
/// Maps to <c>subquadraticDecisionFailedResponseHandler</c>: reads the Decisions API <c>{ detail: { message, error_type } }</c> body.
/// The Chat Completions API uses the OpenAI error envelope, which the OpenAI-compatible default already handles.
/// </summary>
internal static class SubquadraticError
{
    internal static string? ErrorMessage(string? body)
    {
        try
        {
            using var document = JsonDocument.Parse(body ?? string.Empty);
            if (
                document.RootElement.ValueKind != JsonValueKind.Object
                || !document.RootElement.TryGetProperty("detail", out var detail)
                || detail.ValueKind != JsonValueKind.Object
                || Read(detail, "message") is not { } message
            )
            {
                return null;
            }

            return message
                + (Read(detail, "error_type") is { } type ? " (" + type + ")" : string.Empty);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string? Read(JsonElement element, string name)
    {
        return
            element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
    }
}
