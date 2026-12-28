// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway;

/// <summary>Reads warnings from Gateway responses. Maps to <c>gatewayWarningSchema</c>.</summary>
internal static class GatewayWarningSchema
{
    /// <summary>
    /// Parses a warning after <see cref="Validate"/>, or for extraction, whose upstream schema keeps one this client does
    /// not know as an <c>other</c> warning.
    /// </summary>
    public static OperationWarning Parse(JsonElement warning)
    {
        if (
            warning.ValueKind == JsonValueKind.Object
            && Text(warning, "type") is { } type
            && Known(warning, type) is { } known
        )
        {
            return known;
        }

        return new OperationWarning(
            "other",
            message: "Unknown warning: " + JsonStrings.Serialize(warning)
        );
    }

    /// <summary>
    /// The <c>warnings: z.optional(z.array(gatewayWarningSchema()))</c> field of a response schema. A warning it does not
    /// know fails the response.
    /// </summary>
    public static JsonElement Validate(JsonElement response)
    {
        if (
            response.ValueKind != JsonValueKind.Object
            || !response.TryGetProperty("warnings", out var warnings)
        )
        {
            return response;
        }

        if (
            warnings.ValueKind != JsonValueKind.Array
            || warnings
                .EnumerateArray()
                .Any(warning =>
                    warning.ValueKind != JsonValueKind.Object
                    || Text(warning, "type") is not { } type
                    || Known(warning, type) is null
                    // z.optional rejects null.
                    || (
                        type is "unsupported" or "compatibility"
                        && warning.TryGetProperty("details", out var details)
                        && details.ValueKind != JsonValueKind.String
                    )
                )
        )
        {
            throw new InvalidDataException("Invalid Gateway warnings.");
        }

        return response;
    }

    private static OperationWarning? Known(JsonElement warning, string type)
    {
        switch (type)
        {
            case "unsupported":
            case "compatibility":
                return Text(warning, "feature") is { } feature
                    ? new OperationWarning(
                        type,
                        feature: feature,
                        details: Text(warning, "details")
                    )
                    : null;
            case "deprecated":
                return
                    Text(warning, "setting") is { } setting
                    && Text(warning, "message") is { } deprecatedMessage
                    ? new OperationWarning(type, message: deprecatedMessage, setting: setting)
                    : null;
            case "other":
                return Text(warning, "message") is { } message
                    ? new OperationWarning(type, message: message)
                    : null;
            default:
                return null;
        }
    }

    private static string? Text(JsonElement element, string name)
    {
        return
            element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
    }
}
