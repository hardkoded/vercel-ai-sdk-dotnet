// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Encodings.Web;
using System.Text.Json;

namespace Vercel.AI.ProviderUtils;

// Turns .NET values into the JSON that upstream passes around as objects, and back.
internal static class TypedJson
{
    // Writes text as JSON.stringify does.
    private static readonly JsonSerializerOptions Compact = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string Serialize<T>(T value, JsonSerializerOptions? options)
    {
        var node = JsonSerializer.SerializeToNode(value, options ?? JsonSchemas.TypeOptions);
        return node is null ? "null" : node.ToJsonString(Compact);
    }

    public static JsonElement ToElement<T>(T value, JsonSerializerOptions? options)
    {
        return JsonSerializer.SerializeToElement(value, options ?? JsonSchemas.TypeOptions);
    }

    public static T? Deserialize<T>(string json, JsonSerializerOptions? options)
    {
        return JsonSerializer.Deserialize<T>(json, options ?? JsonSchemas.TypeOptions);
    }

    // A tool output is JSON, or the plain text of an error or of a text result.
    public static T? DeserializeOutput<T>(string output, JsonSerializerOptions? options)
    {
        if (typeof(T) == typeof(string) && !IsStringOrNull(output))
        {
            return (T)(object)output;
        }

        return Deserialize<T>(output, options);
    }

    private static bool IsStringOrNull(string json)
    {
        try
        {
            using var document = JsonStrings.ParseDocument(json);
            return document.RootElement.ValueKind is JsonValueKind.String or JsonValueKind.Null;
        }
        catch (JsonException)
        {
            // Not JSON, so it is the text itself.
            return false;
        }
    }
}
