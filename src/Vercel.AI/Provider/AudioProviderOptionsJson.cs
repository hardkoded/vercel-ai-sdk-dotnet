// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;

namespace Vercel.AI.Provider;

/// <summary>Helpers the typed speech and transcription options classes share to build their entries.</summary>
internal static class AudioProviderOptionsJson
{
    /// <summary>Returns <paramref name="json"/> keyed under <paramref name="provider"/>.</summary>
    internal static IReadOnlyDictionary<string, JsonElement> Under(
        string provider,
        JsonObject json
    ) =>
        new Dictionary<string, JsonElement>
        {
            [provider] = JsonSerializer.SerializeToElement(json),
        };

    /// <summary>Sets <paramref name="name"/> when <paramref name="value"/> is not null.</summary>
    internal static void Set(this JsonObject json, string name, string? value)
    {
        if (value is not null)
        {
            json[name] = value;
        }
    }

    /// <summary>Sets <paramref name="name"/> when <paramref name="value"/> is not null.</summary>
    internal static void Set(this JsonObject json, string name, bool? value)
    {
        if (value is { } flag)
        {
            json[name] = flag;
        }
    }

    /// <summary>Sets <paramref name="name"/> when <paramref name="value"/> is not null.</summary>
    internal static void Set(this JsonObject json, string name, int? value)
    {
        if (value is { } number)
        {
            json[name] = number;
        }
    }

    /// <summary>Sets <paramref name="name"/> when <paramref name="value"/> is not null.</summary>
    internal static void Set(this JsonObject json, string name, double? value)
    {
        if (value is { } number)
        {
            json[name] = number;
        }
    }

    /// <summary>Sets <paramref name="name"/> to a string array when <paramref name="value"/> is not null.</summary>
    internal static void Set(this JsonObject json, string name, IEnumerable<string>? value)
    {
        if (value is not null)
        {
            json[name] = Strings(value);
        }
    }

    /// <summary>A JSON array of strings.</summary>
    internal static JsonArray Strings(IEnumerable<string> values)
    {
        var array = new JsonArray();
        foreach (var value in values)
        {
            array.Add(JsonValue.Create(value));
        }

        return array;
    }

    /// <summary>Throws when <paramref name="value"/> is outside the inclusive range.</summary>
    internal static void CheckRange(string name, double? value, double min, double max)
    {
        if (value is { } number && (number < min || number > max))
        {
            throw Invalid(
                name,
                name
                    + " must be between "
                    + min.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " and "
                    + max.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + "."
            );
        }
    }

    /// <summary>The error for an option value the provider does not accept.</summary>
    internal static InvalidArgumentException Invalid(string name, string message) =>
        new("providerOptions", name, message);
}
