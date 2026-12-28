// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.ProviderUtils;

/// <summary>Small JSON helpers shared by providers.</summary>
public static class JsonValues
{
    /// <summary>Serializer options used for provider bodies.</summary>
    public static JsonSerializerOptions Options { get; } =
        new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System
                .Text
                .Json
                .Serialization
                .JsonIgnoreCondition
                .WhenWritingNull,
        };

    /// <summary>Parses a JSON object or returns an empty object.</summary>
    public static JsonElement ParseOrEmpty(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return EmptyObject();
        }

#pragma warning disable RS0030 // Text that was already parsed and checked.
        using var document = JsonStrings.ParseDocument(json);
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }

    /// <summary>An empty JSON object.</summary>
    public static JsonElement EmptyObject()
    {
#pragma warning disable RS0030 // An SDK constant.
        using var document = JsonDocument.Parse("{}");
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }

    /// <summary>Reads a string property, or null.</summary>
    public static string? GetString(JsonElement element, string name)
    {
        if (
            element.ValueKind != JsonValueKind.Object
            || !element.TryGetProperty(name, out var value)
        )
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.String ? value.GetStringValue() : value.ToString();
    }

    /// <summary>Reads an integer property, or null.</summary>
    public static int? GetInt(JsonElement element, string name)
    {
        if (
            element.ValueKind != JsonValueKind.Object
            || !element.TryGetProperty(name, out var value)
        )
        {
            return null;
        }

        if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number))
        {
            return number;
        }

        return null;
    }

    /// <summary>Reads a number property as <c>z.number()</c> accepts it, a fraction included, or null.</summary>
    public static double? GetNumber(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object
        && element.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.Number
        && value.TryGetDouble(out var number)
            ? number
            : null;

    /// <summary>Best-effort error message from a provider JSON body.</summary>
    public static string ExtractErrorMessage(string? body, int statusCode)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return "Provider request failed with status " + statusCode + ".";
        }

        try
        {
            using var document = SecureJson.ParseDocument(body);
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("error", out var error))
                {
                    if (error.ValueKind == JsonValueKind.String)
                    {
                        return error.GetStringValue() ?? body;
                    }

                    if (error.ValueKind == JsonValueKind.Object)
                    {
                        var message = GetString(error, "message");
                        if (!string.IsNullOrEmpty(message))
                        {
                            var param = GetString(error, "param");
                            return string.IsNullOrEmpty(param)
                                ? message!
                                : message + " (" + param + ")";
                        }

                        var type = GetString(error, "type");
                        if (!string.IsNullOrEmpty(type))
                        {
                            return type!;
                        }
                    }
                }

                if (root.TryGetProperty("detail", out var detail))
                {
                    if (
                        detail.ValueKind == JsonValueKind.String
                        && !string.IsNullOrEmpty(detail.GetStringValue())
                    )
                    {
                        return detail.GetStringValue()!;
                    }

                    if (detail.ValueKind == JsonValueKind.Array)
                    {
                        var parts = new List<string>();
                        foreach (var item in detail.EnumerateArray())
                        {
                            var msg = GetString(item, "msg");
                            if (!string.IsNullOrEmpty(msg))
                            {
                                parts.Add(msg!);
                            }
                        }

                        if (parts.Count > 0)
                        {
                            return string.Join(", ", parts);
                        }
                    }
                }

                var top = GetString(root, "message");
                if (!string.IsNullOrEmpty(top))
                {
                    return top!;
                }
            }
        }
        catch (JsonException) { }

        return body!;
    }

    /// <summary>
    /// True when <paramref name="value"/> is a JSON value: null, a string, a number, a boolean, an array of JSON
    /// values, or an object whose values are JSON values. Maps to <c>isJSONValue</c>. A <see cref="JsonElement"/> is
    /// a JSON value unless it is <see cref="JsonValueKind.Undefined"/>.
    /// </summary>
    public static bool IsJsonValue(object? value)
    {
        switch (value)
        {
            case null:
            case string:
            case bool:
            case byte:
            case sbyte:
            case short:
            case ushort:
            case int:
            case uint:
            case long:
            case ulong:
            case float:
            case double:
            case decimal:
                return true;
            case JsonElement element:
                return IsJsonElementValue(element);
            case JsonArray array:
                foreach (var item in array)
                {
                    if (!IsJsonValue(item))
                    {
                        return false;
                    }
                }

                return true;
            case JsonObject obj:
                foreach (var entry in obj)
                {
                    if (!IsJsonValue(entry.Value))
                    {
                        return false;
                    }
                }

                return true;
            case JsonValue:
                return true;
            case IDictionary<string, object?> dictionary:
                foreach (var entry in dictionary)
                {
                    if (!IsJsonValue(entry.Value))
                    {
                        return false;
                    }
                }

                return true;
            case IReadOnlyDictionary<string, object?> dictionary:
                foreach (var entry in dictionary)
                {
                    if (!IsJsonValue(entry.Value))
                    {
                        return false;
                    }
                }

                return true;
            case IEnumerable<object?> items:
                foreach (var item in items)
                {
                    if (!IsJsonValue(item))
                    {
                        return false;
                    }
                }

                return true;
            default:
                return false;
        }
    }

    /// <summary>True when <paramref name="value"/> is a JSON value. Maps to <c>isJSONValue</c>.</summary>
    public static bool IsJsonValue(JsonElement value)
    {
        return IsJsonElementValue(value);
    }

    /// <summary>
    /// True when <paramref name="value"/> is a JSON array whose items are JSON values.
    /// Maps to <c>isJSONArray</c>. An array is not a JSON object here, unlike the JavaScript guard, under which
    /// <c>typeof []</c> is <c>object</c>.
    /// </summary>
    public static bool IsJsonArray(object? value)
    {
        switch (value)
        {
            case JsonElement element:
                return IsJsonElementArray(element);
            case JsonArray array:
                foreach (var item in array)
                {
                    if (!IsJsonValue(item))
                    {
                        return false;
                    }
                }

                return true;
            case IEnumerable<object?> items:
                foreach (var item in items)
                {
                    if (!IsJsonValue(item))
                    {
                        return false;
                    }
                }

                return true;
            default:
                return false;
        }
    }

    /// <summary>True when <paramref name="value"/> is a JSON array. Maps to <c>isJSONArray</c>.</summary>
    public static bool IsJsonArray(JsonElement value)
    {
        return IsJsonElementArray(value);
    }

    /// <summary>
    /// True when <paramref name="value"/> is a JSON object whose values are JSON values.
    /// Maps to <c>isJSONObject</c>. Like the JavaScript guard, under which <c>typeof []</c> is <c>object</c>,
    /// an empty array or an array whose items are all JSON values is accepted (<see cref="JsonArray"/> and
    /// <see cref="IEnumerable{T}"/> of <see cref="object"/>). A <see cref="JsonElement"/> is checked by kind, so
    /// an array element is not an object.
    /// </summary>
    public static bool IsJsonObject(object? value)
    {
        switch (value)
        {
            case JsonElement element:
                return IsJsonElementObject(element);
            case JsonObject obj:
                foreach (var entry in obj)
                {
                    if (!IsJsonValue(entry.Value))
                    {
                        return false;
                    }
                }

                return true;
            case IDictionary<string, object?> dictionary:
                foreach (var entry in dictionary)
                {
                    if (!IsJsonValue(entry.Value))
                    {
                        return false;
                    }
                }

                return true;
            case IReadOnlyDictionary<string, object?> dictionary:
                foreach (var entry in dictionary)
                {
                    if (!IsJsonValue(entry.Value))
                    {
                        return false;
                    }
                }

                return true;
            case JsonArray array:
                foreach (var item in array)
                {
                    if (!IsJsonValue(item))
                    {
                        return false;
                    }
                }

                return true;
            case IEnumerable<object?> items:
                foreach (var item in items)
                {
                    if (!IsJsonValue(item))
                    {
                        return false;
                    }
                }

                return true;
            default:
                return false;
        }
    }

    /// <summary>True when <paramref name="value"/> is a JSON object. Maps to <c>isJSONObject</c>.</summary>
    public static bool IsJsonObject(JsonElement value)
    {
        return IsJsonElementObject(value);
    }

    private static bool IsJsonElementValue(JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Undefined:
                return false;
            case JsonValueKind.Array:
                return IsJsonElementArray(value);
            case JsonValueKind.Object:
                return IsJsonElementObject(value);
            default:
                return true;
        }
    }

    private static bool IsJsonElementArray(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Array)
        {
            return false;
        }

        foreach (var item in value.EnumerateArray())
        {
            if (!IsJsonElementValue(item))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsJsonElementObject(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        foreach (var entry in value.EnumerateObject())
        {
            if (!IsJsonElementValue(entry.Value))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Creates a new id. Maps to <c>generateId</c>.</summary>
    public static string GenerateId(string prefix)
    {
        return prefix + Guid.NewGuid().ToString("N");
    }
}
