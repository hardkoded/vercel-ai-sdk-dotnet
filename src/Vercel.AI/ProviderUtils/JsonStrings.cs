// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

#pragma warning disable RS0030 // These are the lone-surrogate helpers that the secure parser and the SDK's own JSON use.
namespace Vercel.AI.ProviderUtils;

/// <summary>
/// Reads and writes JSON strings as <c>JSON.parse</c> and <c>JSON.stringify</c> do. A JavaScript string can hold a lone
/// surrogate (<c>"\ud83d"</c>), for example a text delta split inside an emoji. <see cref="System.Text.Json"/> throws when
/// it decodes such an escape, and writes U+FFFD for such a character. It cannot look up or list the members of an object
/// that has one in a property name, so parsing replaces it there with U+FFFD.
/// </summary>
internal static class JsonStrings
{
    private static readonly JsonTypeInfo<string> EscapedString =
        JsonMetadataServices.CreateValueInfo<string>(
            // An empty resolver: the converter is given here, and reflection is not needed.
            new JsonSerializerOptions { TypeInfoResolver = JsonTypeInfoResolver.Combine() },
            new EscapedStringConverter()
        );

    /// <summary><see cref="JsonElement.GetString"/> for a string that may hold a lone surrogate escape.</summary>
    public static string? GetStringValue(this JsonElement value)
    {
        try
        {
            return value.GetString();
        }
        catch (InvalidOperationException) when (value.ValueKind == JsonValueKind.String)
        {
            return Unescape(value.GetRawText());
        }
    }

    /// <summary>A string node that keeps a lone surrogate, as an escape, when it is written.</summary>
    public static JsonNode? Node(string? value)
    {
        if (value is null)
        {
            return null;
        }

        return IsWellFormed(value)
            ? JsonValue.Create(value)
            : JsonValue.Create(value, EscapedString);
    }

    /// <summary>
    /// <paramref name="json"/> as <see cref="System.Text.Json"/> can read it: raw lone surrogates are escaped, and one in a
    /// property name is replaced with U+FFFD.
    /// </summary>
    public static string Readable(string json) =>
        // JsonDocument reports a null argument itself.
        json is null
            ? json!
            : ReplaceLoneSurrogatesInNames(EscapeLoneSurrogates(json));

    /// <summary><c>JSON.parse</c> to a node tree, keeping lone surrogates in string values.</summary>
    public static JsonNode? ParseNode(string json)
    {
        if (json is null)
        {
            return JsonNode.Parse(json!);
        }

        if (json.IndexOf("\\ud", StringComparison.OrdinalIgnoreCase) < 0 && IsWellFormed(json))
        {
            return JsonNode.Parse(json);
        }

        using var document = JsonDocument.Parse(Readable(json));
        return document.RootElement.ToNode();
    }

    /// <summary>A node the SDK built, as an element.</summary>
    public static JsonElement ToElement(this JsonNode node)
    {
        using var document = ParseDocument(node.StringifyJson());
        return document.RootElement.Clone();
    }

    /// <summary>
    /// Parses a JSON constant written in the SDK's source. Never pass it data: <see cref="SecureJson"/> reads that.
    /// </summary>
    public static JsonNode? ParseLiteral(
#if NET
        [ConstantExpected]
#endif
        string json) => ParseNode(json);

    /// <summary><c>JsonNode.Parse</c> of an element, keeping lone surrogates in its string values.</summary>
    public static JsonNode? ToNode(this JsonElement element)
    {
        var raw = element.GetRawText();

        // Every surrogate escape starts with \ud. Without one, the element can be written as it is.
        if (!HasSurrogateEscape(raw))
        {
            return JsonNode.Parse(raw);
        }

        // An element from another parser can still hold one in a name.
        var readable = ReplaceLoneSurrogatesInNames(raw);
        if (!ReferenceEquals(readable, raw))
        {
            using var document = JsonDocument.Parse(readable);
            return document.RootElement.ToNode();
        }

        switch (element.ValueKind)
        {
            case JsonValueKind.String:
                return Node(element.GetStringValue());
            case JsonValueKind.Array:
                var array = new JsonArray();
                foreach (var item in element.EnumerateArray())
                {
                    array.Add(item.ToNode());
                }

                return array;
            case JsonValueKind.Object:
                var result = new JsonObject();
                foreach (var property in element.EnumerateObject())
                {
                    result[property.Name] = property.Value.ToNode();
                }

                return result;
            default:
                return JsonNode.Parse(raw);
        }
    }

    /// <summary><c>JSON.stringify</c> of a node, keeping lone surrogates that <see cref="JsonNode.ToJsonString"/> loses or rejects.</summary>
    public static string StringifyJson(this JsonNode node, JsonSerializerOptions? options = null)
    {
        try
        {
            var json = node.ToJsonString(options);
            if (!MayHaveReplaced(json))
            {
                return json;
            }
        }
        catch (InvalidOperationException)
        {
            // An escape of a lone surrogate that System.Text.Json cannot decode.
        }

        // With options, a node resolves its string converter from them, not from the one it was made with.
        if (options is not null)
        {
            options = new JsonSerializerOptions(options);
            options.Converters.Insert(0, new KeepingStringConverter());
            options.TypeInfoResolver ??= JsonSerializerOptions.Default.TypeInfoResolver;
        }

        return Rebuild(node)!.ToJsonString(options);
    }

    /// <summary><see cref="JsonSerializer.Serialize{TValue}(TValue, JsonSerializerOptions)"/>, keeping lone surrogates.</summary>
    public static string Serialize<T>(T value, JsonSerializerOptions? options = null)
    {
        try
        {
            var json = JsonSerializer.Serialize(value, options);
            if (!MayHaveReplaced(json))
            {
                return json;
            }
        }
        catch (Exception error) when (error is InvalidOperationException or JsonException)
        {
            // An escape of a lone surrogate that System.Text.Json cannot decode. Any other error is thrown again below.
        }

        return SerializeKeeping(value, options);
    }

    /// <summary><see cref="JsonSerializer.SerializeToElement{TValue}(TValue, JsonSerializerOptions)"/>, keeping lone surrogates.</summary>
    public static JsonElement SerializeToElement<T>(T value, JsonSerializerOptions? options = null)
    {
        try
        {
            var element = JsonSerializer.SerializeToElement(value, options);
            if (!MayHaveReplaced(element.GetRawText()))
            {
                return element;
            }
        }
        catch (Exception error) when (error is InvalidOperationException or JsonException)
        {
            // As in Serialize.
        }

        using var document = JsonDocument.Parse(
            SerializeKeeping(value, options),
            new JsonDocumentOptions { MaxDepth = options?.MaxDepth ?? 0 }
        );
        return document.RootElement.Clone();
    }

    /// <summary><see cref="JsonSerializer.SerializeToNode{TValue}(TValue, JsonSerializerOptions)"/>, keeping lone surrogates.</summary>
    public static JsonNode? SerializeToNode<T>(T value, JsonSerializerOptions? options = null)
    {
        try
        {
            var node = JsonSerializer.SerializeToNode(value, options);
            if (node is null || !MayHaveReplaced(node.ToJsonString(options)))
            {
                return node;
            }
        }
        catch (Exception error) when (error is InvalidOperationException or JsonException)
        {
            // As in Serialize.
        }

        return ParseNode(SerializeKeeping(value, options));
    }

    private static string SerializeKeeping<T>(T value, JsonSerializerOptions? options)
    {
        var keeping = new JsonSerializerOptions(options ?? JsonSerializerOptions.Default);
        keeping.Converters.Insert(0, new KeepingStringConverter());
        keeping.Converters.Insert(1, new KeepingElementConverter());
        keeping.Converters.Insert(2, new KeepingNodeConverterFactory());
        return JsonSerializer.Serialize(value, keeping);
    }

    /// <summary><see cref="JsonElement.WriteTo"/> for an element that may hold a lone surrogate escape.</summary>
    public static void WriteKeepingSurrogates(this JsonElement element, Utf8JsonWriter writer)
    {
        if (
            element.ValueKind == JsonValueKind.Undefined
            || !HasSurrogateEscape(element.GetRawText())
        )
        {
            element.WriteTo(writer);
            return;
        }

        element.ToNode()!.WriteTo(writer);
    }

    /// <summary><see cref="Utf8JsonWriter.WriteStringValue(string)"/>, keeping lone surrogates.</summary>
    public static void WriteStringKeepingSurrogates(this Utf8JsonWriter writer, string value)
    {
        if (IsWellFormed(value))
        {
            writer.WriteStringValue(value);
            return;
        }

        Node(value)!.WriteTo(writer);
    }

    // System.Text.Json writes U+FFFD, raw or as an escape, for a lone surrogate. A real U+FFFD also matches: the slow
    // path then writes the same JSON.
    private static bool MayHaveReplaced(string json) =>
        json.IndexOf('\uFFFD') >= 0
        || json.IndexOf("\\uFFFD", StringComparison.OrdinalIgnoreCase) >= 0;

    private static bool HasSurrogateEscape(string raw) =>
        raw.IndexOf("\\ud", StringComparison.OrdinalIgnoreCase) >= 0;

    // A copy of the tree whose strings keep their lone surrogates when written.
    private static JsonNode? Rebuild(JsonNode? node)
    {
        switch (node)
        {
            case null:
                return null;
            case JsonObject source:
                var result = new JsonObject();
                foreach (var property in source)
                {
                    result[property.Key] = Rebuild(property.Value);
                }

                return result;
            case JsonArray source:
                var array = new JsonArray();
                foreach (var item in source)
                {
                    array.Add(Rebuild(item));
                }

                return array;
            case JsonValue value:
                // The string first: a value made from a .NET string also converts to an element, which loses the surrogate.
                try
                {
                    if (value.TryGetValue<string>(out var text))
                    {
                        return Node(text);
                    }
                }
                catch (InvalidOperationException)
                {
                    // A parsed string with a lone surrogate escape. ToNode reads it below.
                }

                return value.TryGetValue<JsonElement>(out var element)
                    ? element.ToNode()
                    : value.DeepClone();
            default:
                return node.DeepClone();
        }
    }

    /// <summary><c>JSON.parse</c> to a document. Read a string value with <see cref="GetStringValue"/>.</summary>
    public static JsonDocument ParseDocument(string json, JsonDocumentOptions options = default) =>
        JsonDocument.Parse(Readable(json), options);

    /// <summary>
    /// Escapes each raw lone surrogate inside a string literal of <paramref name="json"/>. <c>JSON.parse</c> accepts one,
    /// but <see cref="JsonDocument"/> cannot read a text that holds it.
    /// </summary>
    public static string EscapeLoneSurrogates(string json)
    {
        if (IsWellFormed(json))
        {
            return json;
        }

        var builder = new StringBuilder(json.Length);
        var inString = false;
        var escaped = false;
        for (var index = 0; index < json.Length; index++)
        {
            var character = json[index];
            if (IsPair(json, index))
            {
                builder.Append(character).Append(json[++index]);
                escaped = false;
                continue;
            }

            if (char.IsSurrogate(character))
            {
                // Outside a string, or after a backslash, the text is not valid JSON. U+FFFD keeps it invalid there.
                if (inString && !escaped)
                {
                    AppendEscape(builder, character);
                }
                else
                {
                    builder.Append('\uFFFD');
                }

                escaped = false;
                continue;
            }

            builder.Append(character);
            if (escaped)
            {
                escaped = false;
            }
            else if (character == '\\')
            {
                escaped = inString;
            }
            else if (character == '"')
            {
                inString = !inString;
            }
        }

        return builder.ToString();
    }

    // A name is a string that a colon follows. U+FFFD takes the six characters of the escape it replaces.
    private static string ReplaceLoneSurrogatesInNames(string json)
    {
        if (json.IndexOf("\\ud", StringComparison.OrdinalIgnoreCase) < 0)
        {
            return json;
        }

        char[]? result = null;
        for (var index = 0; index < json.Length; index++)
        {
            if (json[index] != '"')
            {
                continue;
            }

            var end = index + 1;
            while (end < json.Length && json[end] != '"')
            {
                end += json[end] == '\\' ? 2 : 1;
            }

            if (end >= json.Length)
            {
                break;
            }

            var next = end + 1;
            while (next < json.Length && json[next] is ' ' or '\t' or '\r' or '\n')
            {
                next++;
            }

            if (next < json.Length && json[next] == ':')
            {
                var position = index + 1;
                while (position < end)
                {
                    if (json[position] != '\\')
                    {
                        position++;
                    }
                    else if (!TryReadSurrogate(json, position, out var surrogate))
                    {
                        position += 2;
                    }
                    else if (
                        char.IsHighSurrogate(surrogate)
                        && TryReadSurrogate(json, position + 6, out var low)
                        && char.IsLowSurrogate(low)
                    )
                    {
                        position += 12;
                    }
                    else
                    {
                        result ??= json.ToCharArray();
                        "ufffd".CopyTo(0, result, position + 1, 5);
                        position += 6;
                    }
                }
            }

            index = end;
        }

        return result is null ? json : new string(result);
    }

    private static bool TryReadSurrogate(string json, int index, out char surrogate)
    {
        surrogate = default;
        if (
            index + 6 > json.Length
            || json[index] != '\\'
            || json[index + 1] != 'u'
            || !int.TryParse(
                json.Substring(index + 2, 4),
                NumberStyles.AllowHexSpecifier,
                CultureInfo.InvariantCulture,
                out var code
            )
        )
        {
            return false;
        }

        surrogate = (char)code;
        return char.IsSurrogate(surrogate);
    }

    /// <summary>Appends <paramref name="value"/> as a JSON string literal, as <c>JSON.stringify</c> writes it.</summary>
    public static void AppendJsonString(StringBuilder builder, string value)
    {
        builder.Append('"');
        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];
            switch (character)
            {
                case '"':
                    builder.Append("\\\"");
                    break;
                case '\\':
                    builder.Append("\\\\");
                    break;
                case '\b':
                    builder.Append("\\b");
                    break;
                case '\f':
                    builder.Append("\\f");
                    break;
                case '\n':
                    builder.Append("\\n");
                    break;
                case '\r':
                    builder.Append("\\r");
                    break;
                case '\t':
                    builder.Append("\\t");
                    break;
                default:
                    if (IsPair(value, index))
                    {
                        builder.Append(character).Append(value[++index]);
                    }
                    else if (character < 0x20 || char.IsSurrogate(character))
                    {
                        AppendEscape(builder, character);
                    }
                    else
                    {
                        builder.Append(character);
                    }

                    break;
            }
        }

        builder.Append('"');
    }

    private static void AppendEscape(StringBuilder builder, char character) =>
        builder.Append("\\u").Append(((int)character).ToString("x4", CultureInfo.InvariantCulture));

    private static bool IsPair(string value, int index) =>
        char.IsHighSurrogate(value[index])
        && index + 1 < value.Length
        && char.IsLowSurrogate(value[index + 1]);

    private static bool IsWellFormed(string value)
    {
        for (var index = 0; index < value.Length; index++)
        {
            if (IsPair(value, index))
            {
                index++;
            }
            else if (char.IsSurrogate(value[index]))
            {
                return false;
            }
        }

        return true;
    }

    // The text of a string token that JsonDocument already validated, quotes included.
    public static string Unescape(string raw)
    {
        var text = new StringBuilder(raw.Length);
        for (var i = 1; i < raw.Length - 1; i++)
        {
            var c = raw[i];
            if (c != '\\')
            {
                text.Append(c);
                continue;
            }

            c = raw[++i];
            switch (c)
            {
                case 'u':
                    text.Append(
                        (char)
                            int.Parse(
                                raw.Substring(i + 1, 4),
                                NumberStyles.HexNumber,
                                CultureInfo.InvariantCulture
                            )
                    );
                    i += 4;
                    break;
                case 'b':
                    text.Append('\b');
                    break;
                case 'f':
                    text.Append('\f');
                    break;
                case 'n':
                    text.Append('\n');
                    break;
                case 'r':
                    text.Append('\r');
                    break;
                case 't':
                    text.Append('\t');
                    break;
                default:
                    text.Append(c);
                    break;
            }
        }

        return text.ToString();
    }

    private sealed class EscapedStringConverter : JsonConverter<string>
    {
        public override string Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        ) => reader.GetString()!;

        public override void Write(
            Utf8JsonWriter writer,
            string value,
            JsonSerializerOptions options
        )
        {
            var literal = new StringBuilder(value.Length + 8);
            AppendJsonString(literal, value);
            writer.WriteRawValue(literal.ToString(), skipInputValidation: true);
        }
    }

    private sealed class KeepingStringConverter : JsonConverter<string>
    {
        public override string Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        ) => reader.GetString()!;

        public override void Write(
            Utf8JsonWriter writer,
            string value,
            JsonSerializerOptions options
        ) => writer.WriteStringKeepingSurrogates(value);

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            string value,
            JsonSerializerOptions options
        ) => writer.WritePropertyName(value);
    }

    private sealed class KeepingElementConverter : JsonConverter<JsonElement>
    {
        public override JsonElement Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        ) => JsonElement.ParseValue(ref reader);

        public override void Write(
            Utf8JsonWriter writer,
            JsonElement value,
            JsonSerializerOptions options
        ) => value.WriteKeepingSurrogates(writer);
    }

    private sealed class KeepingNodeConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert) =>
            typeof(JsonNode).IsAssignableFrom(typeToConvert);

        public override JsonConverter CreateConverter(
            Type typeToConvert,
            JsonSerializerOptions options
        ) =>
            (JsonConverter)
                Activator.CreateInstance(
                    typeof(KeepingNodeConverter<>).MakeGenericType(typeToConvert)
                )!;
    }

    private sealed class KeepingNodeConverter<T> : JsonConverter<T>
        where T : JsonNode
    {
        public override T Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        ) => throw new NotSupportedException();

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            Rebuild(value)!.WriteTo(writer);
    }
}
