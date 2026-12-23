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
        var value = Parse(text);
        try
        {
            Decode(value);
        }
        catch (InvalidOperationException error)
        {
            throw new JsonException(error.Message, error);
        }

        return value;
    }

    private static void Decode(JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.String:
                _ = value.GetString();
                break;
            case JsonValueKind.Array:
                foreach (var item in value.EnumerateArray())
                {
                    Decode(item);
                }

                break;
            case JsonValueKind.Object:
                foreach (var property in value.EnumerateObject())
                {
                    _ = property.Name;
                    Decode(property.Value);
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
                if (
                    IsNamed(property, "__proto__")
                    || (
                        IsNamed(property, "constructor")
                        && property.Value.ValueKind == JsonValueKind.Object
                        && property
                            .Value.EnumerateObject()
                            .Any(child => IsNamed(child, "prototype"))
                    )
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

    // NameEquals throws for a name that holds a lone surrogate. Such a name equals none of the forbidden ones.
    private static bool IsNamed(JsonProperty property, string name)
    {
        try
        {
            return property.NameEquals(name);
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }
}
