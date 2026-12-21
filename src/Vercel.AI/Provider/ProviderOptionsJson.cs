// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.Provider;

/// <summary>Helpers the typed provider options classes use to build their wire JSON.</summary>
internal static class ProviderOptionsJson
{
    /// <summary>The wire value of an enum member as <c>UPPER_SNAKE_CASE</c>, such as <c>BlockOnlyHigh</c> to <c>BLOCK_ONLY_HIGH</c>.</summary>
    internal static string Upper(Enum value) => Snake(value, upper: true);

    /// <summary>The wire value of an enum member as <c>lower_snake_case</c>, such as <c>SvgLayering</c> to <c>svg_layering</c>.</summary>
    internal static string Lower(Enum value) => Snake(value, upper: false);

    /// <summary>The wire value of an enum member as <c>camelCase</c>, such as <c>FooBar</c> to <c>fooBar</c>.</summary>
    internal static string Camel(Enum value)
    {
        var name = value.ToString();
        return name.Length == 0 ? name : char.ToLowerInvariant(name[0]) + name.Substring(1);
    }

    /// <summary>Builds the <c>{ provider: options }</c> entry of a typed options class.</summary>
    internal static IReadOnlyDictionary<string, JsonElement> Wrap(
        string provider,
        JsonObject json
    ) =>
        new Dictionary<string, JsonElement>
        {
            [provider] = JsonSerializer.SerializeToElement(json),
        };

    /// <summary>A JSON array of the items, each mapped with <paramref name="map"/>.</summary>
    internal static JsonArray Array<T>(IEnumerable<T> items, Func<T, JsonNode?> map)
    {
        var array = new JsonArray();
        foreach (var item in items)
        {
            array.Add(map(item));
        }

        return array;
    }

    /// <summary>A JSON array of strings.</summary>
    internal static JsonArray Strings(IEnumerable<string> items) =>
        Array(items, item => (JsonNode?)JsonValue.Create(item));

    /// <summary>A JSON object of string values.</summary>
    internal static JsonObject StringMap(IEnumerable<KeyValuePair<string, string>> items)
    {
        var result = new JsonObject();
        foreach (var item in items)
        {
            result[item.Key] = item.Value;
        }

        return result;
    }

    /// <summary>Sets <paramref name="name"/> when the value is not null.</summary>
    internal static void Set(JsonObject json, string name, JsonNode? value)
    {
        if (value is not null)
        {
            json[name] = value;
        }
    }

    /// <summary>A number node that keeps whole numbers whole.</summary>
    internal static JsonNode Number(double value) =>
        value == Math.Floor(value) && Math.Abs(value) < 1e15
            ? JsonValue.Create((long)value)
            : JsonValue.Create(value);

    private static string Snake(Enum value, bool upper)
    {
        var name = value.ToString();
        var builder = new StringBuilder(name.Length + 4);
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (i > 0 && char.IsUpper(c))
            {
                builder.Append('_');
            }

            builder.Append(
                upper
                    ? char.ToUpper(c, CultureInfo.InvariantCulture)
                    : char.ToLower(c, CultureInfo.InvariantCulture)
            );
        }

        return builder.ToString();
    }
}
