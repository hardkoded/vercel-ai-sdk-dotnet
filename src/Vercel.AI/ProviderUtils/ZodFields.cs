// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// The field checks of the zod types that the response schemas use. A value that fails throws
/// <see cref="InvalidDataException"/>. <c>Nullish</c> accepts a missing or null field.
/// </summary>
internal static class ZodFields
{
    public static void Object(JsonElement value, string name)
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            throw Expected(name, "object");
        }
    }

    public static string String(JsonElement value, string name) =>
        value.TryGetProperty(name, out var property) && property.ValueKind == JsonValueKind.String
            ? property.GetStringValue()!
            : throw Expected(name, "string");

    public static bool Boolean(JsonElement value, string name) =>
        value.TryGetProperty(name, out var property)
        && property.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? property.GetBoolean()
            : throw Expected(name, "boolean");

    // z.number(): any finite number, also a fraction or one beyond the long range
    public static double Number(JsonElement value, string name) =>
        value.TryGetProperty(name, out var property)
            ? Finite(property, name)
            : throw Expected(name, "number");

    public static string? NullishString(JsonElement value, string name)
    {
        if (!Present(value, name, out var property))
        {
            return null;
        }

        return property.ValueKind == JsonValueKind.String
            ? property.GetStringValue()
            : throw Expected(name, "string");
    }

    public static double? NullishNumber(JsonElement value, string name) =>
        Present(value, name, out var property) ? Finite(property, name) : null;

    public static JsonElement? NullishObject(JsonElement value, string name)
    {
        if (!Present(value, name, out var property))
        {
            return null;
        }

        Object(property, name);
        return property;
    }

    public static InvalidDataException Expected(string name, string type) =>
        new("Expected " + type + " at \"" + name + "\".");

    private static bool Present(JsonElement value, string name, out JsonElement property) =>
        value.TryGetProperty(name, out property) && property.ValueKind != JsonValueKind.Null;

    private static double Finite(JsonElement property, string name) =>
        property.ValueKind == JsonValueKind.Number
        && property.TryGetDouble(out var number)
        && !double.IsInfinity(number)
            ? number
            : throw Expected(name, "number");
}
