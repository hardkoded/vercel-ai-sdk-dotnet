// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.HeyGen;

/// <summary>Maps to <c>heygenFailedResponseHandler</c>: reads HeyGen's <c>{ error: { code, message, param } }</c> body.</summary>
internal static class HeyGenError
{
    internal static string? ErrorMessage(string? body)
    {
        try
        {
            using var document = JsonStrings.ParseDocument(body ?? string.Empty);
            if (
                document.RootElement.ValueKind != JsonValueKind.Object
                || !document.RootElement.TryGetProperty("error", out var error)
                || error.ValueKind != JsonValueKind.Object
                || Read(error, "message") is not { } message
            )
            {
                return null;
            }

            return message
                + (Read(error, "code") is { } code ? " (" + code + ")" : string.Empty)
                + (Read(error, "param") is { } param ? " [" + param + "]" : string.Empty);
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
            ? value.GetStringValue()
            : null;
    }
}
