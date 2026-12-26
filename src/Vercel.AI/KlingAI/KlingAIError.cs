// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.KlingAI;

/// <summary>KlingAI error body parsing. Maps to <c>klingai-error.ts</c>.</summary>
internal static class KlingAIError
{
    /// <summary>
    /// Returns the message of a KlingAI error body <c>{ code, message }</c>, or null when the body is not one.
    /// Maps to <c>klingaiFailedResponseHandler</c>.
    /// </summary>
    internal static string? ErrorMessage(string? body)
    {
        try
        {
            using var document = JsonStrings.ParseDocument(body ?? string.Empty);
            return
                document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("code", out var code)
                && code.ValueKind == JsonValueKind.Number
                && document.RootElement.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.String
                ? message.GetStringValue()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
