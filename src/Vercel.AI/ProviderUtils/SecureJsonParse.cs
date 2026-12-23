// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.RegularExpressions;

namespace Vercel.AI.ProviderUtils;

/// <summary>Parses JSON and rejects <c>__proto__</c> and <c>constructor.prototype</c> payload keys. Maps to <c>secure-json-parse.ts</c>.</summary>
public static class SecureJson
{
    // No match timeout, like upstream: both patterns run in linear time, and a timeout fails a large valid
    // response on a slow or busy machine. InfiniteMatchTimeout also overrides an app-wide regex default.
    private static readonly Regex SuspectProto = new Regex(
        "\"(?:_|\\\\u005[Ff])(?:_|\\\\u005[Ff])(?:p|\\\\u0070)(?:r|\\\\u0072)(?:o|\\\\u006[Ff])(?:t|\\\\u0074)(?:o|\\\\u006[Ff])(?:_|\\\\u005[Ff])(?:_|\\\\u005[Ff])\"\\s*:",
        RegexOptions.CultureInvariant,
        Regex.InfiniteMatchTimeout
    );

    private static readonly Regex SuspectConstructor = new Regex(
        "\"(?:c|\\\\u0063)(?:o|\\\\u006[Ff])(?:n|\\\\u006[Ee])(?:s|\\\\u0073)(?:t|\\\\u0074)(?:r|\\\\u0072)(?:u|\\\\u0075)(?:c|\\\\u0063)(?:t|\\\\u0074)(?:o|\\\\u006[Ff])(?:r|\\\\u0072)\"\\s*:",
        RegexOptions.CultureInvariant,
        Regex.InfiniteMatchTimeout
    );

    /// <summary>Parses <paramref name="text"/> and returns a detached element.</summary>
    public static JsonElement Parse(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        using (var document = JsonDocument.Parse(text))
        {
            if (SuspectProto.IsMatch(text) || SuspectConstructor.IsMatch(text))
            {
                RejectForbidden(document.RootElement);
            }

            return document.RootElement.Clone();
        }
    }

    /// <summary>
    /// <see cref="Parse"/> for a caller that decodes the strings or writes them again. Also rejects a lone surrogate
    /// escape, which upstream keeps but <see cref="System.Text.Json"/> cannot decode or write.
    /// </summary>
    internal static JsonElement ParseDecodable(string text)
    {
        try
        {
            var value = Parse(text);
            Decode(value, values: true);
            return value;
        }
        catch (InvalidOperationException error)
        {
            throw new JsonException(error.Message, error);
        }
    }

    /// <summary>
    /// <see cref="Parse"/> for the stream envelopes. Keeps a lone surrogate in a string value, as <c>JSON.parse</c> does:
    /// read the strings with <see cref="JsonStrings.GetStringValue"/> and write them with <see cref="JsonStrings"/>.
    /// Rejects one in a property name, which <see cref="System.Text.Json"/> cannot look up.
    /// </summary>
    internal static JsonElement ParseEnvelope(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        try
        {
            var value = Parse(JsonStrings.EscapeLoneSurrogates(text));
            Decode(value, values: false);
            return value;
        }
        catch (InvalidOperationException error)
        {
            throw new JsonException(error.Message, error);
        }
    }

    private static void Decode(JsonElement value, bool values)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.String when values:
                _ = value.GetString();
                break;
            case JsonValueKind.Array:
                foreach (var item in value.EnumerateArray())
                {
                    Decode(item, values);
                }

                break;
            case JsonValueKind.Object:
                foreach (var property in value.EnumerateObject())
                {
                    _ = property.Name;
                    Decode(property.Value, values);
                }

                break;
        }
    }

    private static void RejectForbidden(JsonElement node)
    {
        if (node.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in node.EnumerateObject())
            {
                if (property.NameEquals("__proto__"))
                {
                    throw new JsonException("Object contains forbidden prototype property");
                }

                if (
                    property.NameEquals("constructor")
                    && property.Value.ValueKind == JsonValueKind.Object
                    && property.Value.TryGetProperty("prototype", out _)
                )
                {
                    throw new JsonException("Object contains forbidden prototype property");
                }
            }

            foreach (var property in node.EnumerateObject())
            {
                if (
                    property.Value.ValueKind == JsonValueKind.Object
                    || property.Value.ValueKind == JsonValueKind.Array
                )
                {
                    RejectForbidden(property.Value);
                }
            }
        }
        else if (node.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in node.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.Object || item.ValueKind == JsonValueKind.Array)
                {
                    RejectForbidden(item);
                }
            }
        }
    }
}
