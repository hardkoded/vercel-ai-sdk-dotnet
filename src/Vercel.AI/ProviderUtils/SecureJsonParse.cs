// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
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

    private static readonly JsonDocumentOptions UniqueNames = new JsonDocumentOptions
    {
        AllowDuplicateProperties = false,
    };

    /// <summary>
    /// Parses <paramref name="text"/> and returns a detached element. A member that a later member with the same name
    /// overrides is removed, as <c>JSON.parse</c> drops it.
    /// </summary>
    public static JsonElement Parse(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        // JSON.parse accepts a raw lone surrogate, but JsonDocument cannot read a text that holds one.
        text = JsonStrings.EscapeLoneSurrogates(text);

        var suspect = SuspectProto.IsMatch(text) || SuspectConstructor.IsMatch(text);
        using (var unique = ParseUniqueNames(text))
        {
            if (unique is not null)
            {
                return Checked(unique.RootElement, suspect);
            }
        }

        // The text is not JSON, repeats a name, or has a name that System.Text.Json cannot decode.
        using (var document = JsonStrings.ParseDocument(text))
        {
            if (!HasOverriddenMembers(document.RootElement))
            {
                return Checked(document.RootElement, suspect);
            }

            var builder = new StringBuilder(text.Length);
            AppendWithoutOverriddenMembers(builder, document.RootElement);
            using (var filtered = JsonStrings.ParseDocument(builder.ToString()))
            {
                return Checked(filtered.RootElement, suspect);
            }
        }
    }

    // System.Text.Json finds a repeated name while it parses, which costs much less than a walk of every response.
    private static JsonDocument? ParseUniqueNames(string text)
    {
        try
        {
            return JsonStrings.ParseDocument(text, UniqueNames);
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException)
        {
            return null;
        }
    }

    private static JsonElement Checked(JsonElement root, bool suspect)
    {
        if (suspect)
        {
            RejectForbidden(root);
        }

        return root.Clone();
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
    /// <see cref="Parse"/> for the stream envelopes and WebMCP results. Keeps a lone surrogate in a string value, as <c>JSON.parse</c> does:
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
            var value = Parse(text);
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

    private static bool HasOverriddenMembers(JsonElement node)
    {
        if (node.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in node.EnumerateObject())
            {
                if (!names.Add(Name(property)) || HasOverriddenMembers(property.Value))
                {
                    return true;
                }
            }
        }
        else if (node.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in node.EnumerateArray())
            {
                if (HasOverriddenMembers(item))
                {
                    return true;
                }
            }
        }

        return false;
    }

    // Keeps the raw text of every scalar. A repeated name keeps its first position and takes its last value.
    private static void AppendWithoutOverriddenMembers(StringBuilder builder, JsonElement node)
    {
        if (node.ValueKind == JsonValueKind.Object)
        {
            var indexes = new Dictionary<string, int>(StringComparer.Ordinal);
            var members = new List<JsonProperty>();
            foreach (var property in node.EnumerateObject())
            {
                var name = Name(property);
                if (indexes.TryGetValue(name, out var index))
                {
                    members[index] = property;
                }
                else
                {
                    indexes.Add(name, members.Count);
                    members.Add(property);
                }
            }

            builder.Append('{');
            for (var index = 0; index < members.Count; index++)
            {
                if (index > 0)
                {
                    builder.Append(',');
                }

                JsonStrings.AppendJsonString(builder, Name(members[index]));
                builder.Append(':');
                AppendWithoutOverriddenMembers(builder, members[index].Value);
            }

            builder.Append('}');
        }
        else if (node.ValueKind == JsonValueKind.Array)
        {
            var first = true;
            builder.Append('[');
            foreach (var item in node.EnumerateArray())
            {
                if (!first)
                {
                    builder.Append(',');
                }

                first = false;
                AppendWithoutOverriddenMembers(builder, item);
            }

            builder.Append(']');
        }
        else
        {
            builder.Append(node.GetRawText());
        }
    }

    // System.Text.Json cannot decode a name with a lone surrogate escape. Its raw text is read from the member instead:
    // ToString() is "name":value as written.
    private static string Name(JsonProperty property)
    {
        try
        {
            return property.Name;
        }
        catch (InvalidOperationException)
        {
            var member = property.ToString();
            var end = 1;
            while (member[end] != '"')
            {
                end += member[end] == '\\' ? 2 : 1;
            }

            return JsonStrings.Unescape(member.Substring(0, end + 1));
        }
    }

    private static void RejectForbidden(JsonElement node)
    {
        if (node.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in node.EnumerateObject())
            {
                var name = Name(property);
                if (name == "__proto__")
                {
                    throw new JsonException("Object contains forbidden prototype property");
                }

                if (
                    name == "constructor"
                    && property.Value.ValueKind == JsonValueKind.Object
                    && property.Value.EnumerateObject().Any(member => Name(member) == "prototype")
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
