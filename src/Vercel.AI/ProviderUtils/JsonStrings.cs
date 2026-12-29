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
/// that has one in a property name, so parsing encodes it there as U+FDD0 (a noncharacter) and its four hex digits, and
/// writing turns that back into the surrogate. Parsing of input (<see cref="SecureJson"/>) encodes a U+FDD0 that the name
/// already holds in the same way, so the two names stay distinct. .NET-only: a JavaScript object holds the name as it is.
/// </summary>
internal static class JsonStrings
{
    // Starts an encoded character in a property name. Unicode reserves it, so it is not meant to be interchanged.
    private const char NameMarker = '\uFDD0';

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
    /// property name is encoded.
    /// </summary>
    public static string Readable(string json) =>
        // JsonDocument reports a null argument itself.
        json is null
            ? json!
            : EncodeNames(EscapeLoneSurrogates(json), literalMarker: false);

    /// <summary>
    /// <see cref="Readable"/> for input, which holds no encoded name yet: also encodes a U+FDD0 in a property name. Do not
    /// pass it the text of an element or node, which holds names in the encoded form; use <see cref="SourceText"/> first.
    /// </summary>
    public static string ReadableInput(string json) =>
        json is null ? json! : EncodeNames(EscapeLoneSurrogates(json), literalMarker: true);

    /// <summary>
    /// <see cref="JsonElement.GetRawText"/> with each encoded name turned back into the escapes of the input, so that
    /// <see cref="SecureJson"/> can parse the text again.
    /// </summary>
    public static string SourceText(this JsonElement element)
    {
        var raw = element.GetRawText();
        if (!MayHaveMarker(raw))
        {
            return raw;
        }

        return RewriteNames(raw, (string json, int position, int end, out string? replacement) =>
        {
            replacement = null;
            var length = MarkerLength(json, position);
            if (
                length == 0
                || position + length + 4 > end
                || !TryReadHex(json, position + length, out var code)
                || !IsEncodable(code)
            )
            {
                return 0;
            }

            replacement = "\\u" + json.Substring(position + length, 4);
            return length + 4;
        });
    }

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

    /// <summary>A node the SDK built, as an element. It is a copy, not a <c>JSON.stringify</c>: numbers keep their text.</summary>
    public static JsonElement ToElement(this JsonNode node)
    {
        using var document = ParseDocument(node.WriteNode(null));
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
        var readable = EncodeNames(raw, literalMarker: false);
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

    /// <summary>
    /// <c>JSON.stringify</c> of a node: numbers and object keys as <see cref="AsJavaScript"/> writes them, keeping lone
    /// surrogates that <see cref="JsonNode.ToJsonString"/> loses or rejects.
    /// </summary>
    public static string StringifyJson(this JsonNode node, JsonSerializerOptions? options = null) =>
        AsJavaScript(node.WriteNode(options));

    // The text of a node, with its numbers and keys as the node holds them.
    private static string WriteNode(this JsonNode node, JsonSerializerOptions? options)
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

    /// <summary>
    /// <c>JSON.stringify</c> of a value: <see cref="JsonSerializer.Serialize{TValue}(TValue, JsonSerializerOptions)"/>
    /// with numbers and object keys as <see cref="AsJavaScript"/> writes them, keeping lone surrogates.
    /// </summary>
    public static string Serialize<T>(T value, JsonSerializerOptions? options = null)
    {
        try
        {
            var json = JsonSerializer.Serialize(value, options);
            if (!MayHaveReplaced(json))
            {
                return AsJavaScript(json);
            }
        }
        catch (Exception error) when (error is InvalidOperationException or JsonException)
        {
            // An escape of a lone surrogate that System.Text.Json cannot decode. Any other error is thrown again below.
        }

        return AsJavaScript(SerializeKeeping(value, options));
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

    /// <summary>
    /// <c>JSON.stringify</c> of an element. An element keeps its source text, so this drops the whitespace between tokens
    /// and then writes the rest as <see cref="AsJavaScript"/> does.
    /// </summary>
    public static string StringifyJson(this JsonElement element) =>
        AsJavaScript(RemoveWhitespace(element.GetRawText()));

    private static string RemoveWhitespace(string json)
    {
        var builder = new StringBuilder(json.Length);
        for (var index = 0; index < json.Length; index++)
        {
            var character = json[index];
            if (character == '"')
            {
                var end = StringEnd(json, index);
                builder.Append(json, index, end - index);
                index = end - 1;
            }
            else if (character is not (' ' or '\t' or '\r' or '\n'))
            {
                builder.Append(character);
            }
        }

        return builder.Length == json.Length ? json : builder.ToString();
    }

    /// <summary>
    /// Rewrites valid JSON text as <c>JSON.stringify</c> writes it. System.Text.Json writes a parsed number with its
    /// source text, object keys in insertion order, and <c>\u</c> escapes in uppercase hex, also for characters that
    /// JSON.stringify leaves as they are. JSON.stringify formats the parsed value, escapes only control characters and
    /// lone surrogates besides <c>"</c> and <c>\</c>, and JavaScript lists keys that are array indexes first. An integer that a <see cref="long"/> or <see cref="ulong"/> holds stays exact,
    /// as .NET callers pass IDs that way, unless <paramref name="roundIntegers"/> is set.
    /// </summary>
    public static string AsJavaScript(string json, bool roundIntegers = false)
    {
        if (!DiffersInJavaScript(json, roundIntegers))
        {
            return json;
        }

        var builder = new StringBuilder(json.Length);
        var index = 0;
        AppendValue(builder, json, ref index, roundIntegers);
        return builder.Append(json, index, json.Length - index).ToString();
    }

    // Whether a string has a \u or \/ escape, a number is not written as JavaScript writes it, or a name starts with a digit.
    private static bool DiffersInJavaScript(string json, bool roundIntegers)
    {
        for (var index = 0; index < json.Length; index++)
        {
            var character = json[index];
            if (character == NameMarker)
            {
                return true;
            }

            if (character == '"')
            {
                var end = StringEnd(json, index);
                // An escape can spell a digit.
                if (
                    HasRewrittenEscape(json, index, end)
                    || json.IndexOf(NameMarker, index, end - index) >= 0
                    || (json[index + 1] is (>= '0' and <= '9') or '\\' && IsName(json, end))
                )
                {
                    return true;
                }

                index = end - 1;
            }
            else if (character == '-' || character is >= '0' and <= '9')
            {
                var end = NumberEnd(json, index);
                if (!IsAsJavaScript(json, index, end, roundIntegers))
                {
                    return true;
                }

                index = end - 1;
            }
        }

        return false;
    }

    // Appends the value at index, with the whitespace before it, and leaves index after it.
    private static void AppendValue(
        StringBuilder builder,
        string json,
        ref int index,
        bool roundIntegers
    )
    {
        AppendWhitespace(builder, json, ref index);
        var start = index;
        switch (json[index])
        {
            case '{':
                AppendObject(builder, json, ref index, roundIntegers);
                break;
            case '[':
                builder.Append(json[index++]);
                AppendWhitespace(builder, json, ref index);
                while (json[index] != ']')
                {
                    AppendValue(builder, json, ref index, roundIntegers);
                    AppendWhitespace(builder, json, ref index);
                    if (json[index] == ',')
                    {
                        builder.Append(json[index++]);
                    }
                }

                builder.Append(json[index++]);
                break;
            case '"':
                index = StringEnd(json, index);
                AppendString(builder, json, start, index);
                break;
            case '-':
            case >= '0' and <= '9':
                index = NumberEnd(json, index);
                if (IsAsJavaScript(json, start, index, roundIntegers))
                {
                    builder.Append(json, start, index - start);
                }
                else
                {
                    var number = json.Substring(start, index - start);
                    builder.Append(
                        !roundIntegers && ExactInteger(number) is { } exact
                            ? exact
                            : FormatNumber(number)
                    );
                }

                break;
            default:
                // true, false or null.
                while (index < json.Length && json[index] is >= 'a' and <= 'z')
                {
                    builder.Append(json[index++]);
                }

                break;
        }
    }

    private static void AppendObject(
        StringBuilder builder,
        string json,
        ref int index,
        bool roundIntegers
    )
    {
        builder.Append(json[index++]);

        // Where each member is in the builder, from its name to the end of its value.
        var members = new List<(int Start, int Length, uint? ArrayIndex)>();
        AppendWhitespace(builder, json, ref index);
        while (json[index] != '}')
        {
            var start = builder.Length;
            var nameEnd = StringEnd(json, index);
            var name = json.Substring(index, nameEnd - index);
            var value =
                name.IndexOf('\\') < 0 ? name.Substring(1, name.Length - 2) : Unescape(name);
            var arrayIndex = ArrayIndex(value);
            if (value.IndexOf(NameMarker) < 0)
            {
                AppendString(builder, json, index, nameEnd);
            }
            else
            {
                AppendJsonString(builder, DecodeName(value));
            }

            index = nameEnd;
            AppendWhitespace(builder, json, ref index);
            builder.Append(json[index++]); // ':'
            AppendValue(builder, json, ref index, roundIntegers);
            members.Add((start, builder.Length - start, arrayIndex));
            AppendWhitespace(builder, json, ref index);
            if (json[index] == ',')
            {
                builder.Append(json[index++]);
                AppendWhitespace(builder, json, ref index);
            }
        }

        Reorder(builder, members);
        builder.Append(json[index++]);
    }

    // Puts the members whose name is an array index first, ascending. What is between two members stays in place.
    private static void Reorder(
        StringBuilder builder,
        List<(int Start, int Length, uint? ArrayIndex)> members
    )
    {
        // OrderBy is stable, so the other names keep their insertion order.
        var ordered = members
            .OrderBy(member => member.ArrayIndex is null)
            .ThenBy(member => member.ArrayIndex)
            .ToList();
        if (ordered.SequenceEqual(members))
        {
            return;
        }

        var first = members[0].Start;
        var text = builder.ToString(first, builder.Length - first);
        builder.Length = first;
        for (var i = 0; i < members.Count; i++)
        {
            builder.Append(text, ordered[i].Start - first, ordered[i].Length);
            var end = members[i].Start + members[i].Length;
            var next = i + 1 < members.Count ? members[i + 1].Start : first + text.Length;
            builder.Append(text, end - first, next - end);
        }
    }

    // An array index of ECMA-262: the canonical text of an integer below 2^32 - 1.
    private static uint? ArrayIndex(string name) =>
        uint.TryParse(name, NumberStyles.None, CultureInfo.InvariantCulture, out var value)
        && value != uint.MaxValue
        && (name.Length == 1 || name[0] != '0')
            ? value
            : null;

    private static void AppendWhitespace(StringBuilder builder, string json, ref int index)
    {
        while (index < json.Length && json[index] is ' ' or '\t' or '\r' or '\n')
        {
            builder.Append(json[index++]);
        }
    }

    // Appends the string literal from start to end with the escapes of JSON.stringify.
    private static void AppendString(StringBuilder builder, string json, int start, int end)
    {
        if (HasRewrittenEscape(json, start, end))
        {
            AppendJsonString(builder, Unescape(json.Substring(start, end - start)));
            return;
        }

        builder.Append(json, start, end - start);
    }

    private static bool HasRewrittenEscape(string json, int start, int end)
    {
        for (var index = start + 1; index < end - 1; index++)
        {
            if (json[index] == '\\')
            {
                // The character after a backslash is part of the same escape: \\u is a backslash and a "u".
                if (json[++index] is 'u' or '/')
                {
                    return true;
                }
            }
        }

        return false;
    }

    // The index after the closing quote of the string that opens at start.
    private static int StringEnd(string json, int start)
    {
        var index = start + 1;
        while (json[index] != '"')
        {
            index += json[index] == '\\' ? 2 : 1;
        }

        return index + 1;
    }

    private static bool IsName(string json, int end)
    {
        while (end < json.Length && json[end] is ' ' or '\t' or '\r' or '\n')
        {
            end++;
        }

        return end < json.Length && json[end] == ':';
    }

    private static int NumberEnd(string json, int start)
    {
        var end = start + 1;
        while (
            end < json.Length && json[end] is (>= '0' and <= '9') or '.' or 'e' or 'E' or '+' or '-'
        )
        {
            end++;
        }

        return end;
    }

    // Whether the text of a number can stay. An integer of at most 15 digits is exact as a double. -0 is written as 0.
    private static bool IsAsJavaScript(string json, int start, int end, bool roundIntegers)
    {
        if (end - start == 2 && json[start] == '-' && json[start + 1] == '0')
        {
            return false;
        }

        for (var index = start + 1; index < end; index++)
        {
            if (json[index] is < '0' or > '9')
            {
                return false;
            }
        }

        if (end - start <= 15)
        {
            return true;
        }

        if (roundIntegers)
        {
            return false;
        }

        var text = json.Substring(start, end - start);
        return long.TryParse(
                text,
                NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out _
            ) || ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out _);
    }

    // The digits of an integer above 2^53 that a long or ulong holds, however it is written (9007199254740993.0).
    private static string? ExactInteger(string source) =>
        decimal.TryParse(source, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
        && value == decimal.Truncate(value)
        && Math.Abs(value) > 9007199254740992m
        && value >= long.MinValue
        && value <= ulong.MaxValue
            ? decimal.Truncate(value).ToString("0", CultureInfo.InvariantCulture)
            : null;

    // Number::toString of ECMA-262, for the double that JSON.parse reads from a number.
    private static string FormatNumber(string source)
    {
        // Out of range is Infinity, which JSON.stringify writes as null. .NET Framework reports it as a failure.
        if (
            !double.TryParse(
                source,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var value
            ) || double.IsInfinity(value)
        )
        {
            return "null";
        }

        if (value == 0)
        {
            return "0";
        }

        // The shortest digits that read back as the value, and the place of the decimal point among them.
        var text = Math.Abs(value).ToString("R", CultureInfo.InvariantCulture);
        // .NET Framework does not always round-trip with "R".
        if (double.Parse(text, CultureInfo.InvariantCulture) != Math.Abs(value))
        {
            text = Math.Abs(value).ToString("G17", CultureInfo.InvariantCulture);
        }

        var exponentStart = text.IndexOf('E');
        var exponent =
            exponentStart < 0
                ? 0
                : int.Parse(text.Substring(exponentStart + 1), CultureInfo.InvariantCulture);
        var mantissa = exponentStart < 0 ? text : text.Substring(0, exponentStart);
        var dot = mantissa.IndexOf('.');
        var all = dot < 0 ? mantissa : mantissa.Remove(dot, 1);
        var significant = all.TrimStart('0');
        var point =
            (dot < 0 ? mantissa.Length : dot) + exponent - (all.Length - significant.Length);
        var digits = significant.TrimEnd('0');
        var sign = value < 0 ? "-" : string.Empty;

        if (digits.Length <= point && point <= 21)
        {
            return sign + digits + new string('0', point - digits.Length);
        }

        if (0 < point && point <= 21)
        {
            return sign + digits.Insert(point, ".");
        }

        if (-6 < point && point <= 0)
        {
            return sign + "0." + new string('0', -point) + digits;
        }

        var power = point - 1;
        return sign
            + (digits.Length == 1 ? digits : digits.Insert(1, "."))
            + (power < 0 ? "e" : "e+")
            + power.ToString(CultureInfo.InvariantCulture);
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
                    result[EncodeName(property.Key)] = Rebuild(property.Value);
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

    // Each lone surrogate escape in a name becomes the marker and its digits, as does the marker itself in input.
    private static string EncodeNames(string json, bool literalMarker)
    {
        if (
            json.IndexOf("\\ud", StringComparison.OrdinalIgnoreCase) < 0
            && !(literalMarker && MayHaveMarker(json))
        )
        {
            return json;
        }

        return RewriteNames(json, (string text, int position, int _, out string? replacement) =>
        {
            replacement = null;
            if (literalMarker && MarkerLength(text, position) is > 0 and var length)
            {
                replacement = "\\ufdd0" + Hex(NameMarker);
                return length;
            }

            if (!TryReadSurrogate(text, position, out var surrogate))
            {
                return 0;
            }

            if (
                char.IsHighSurrogate(surrogate)
                && TryReadSurrogate(text, position + 6, out var low)
                && char.IsLowSurrogate(low)
            )
            {
                // A pair stays as it is.
                return 12;
            }

            replacement = "\\ufdd0" + Hex(surrogate);
            return 6;
        });
    }

    // What replaces the text at position in a name that ends at end, and how much of the text that is. Without a
    // replacement the text stays: that much of it, or with zero the character or escape there.
    private delegate int NameRewriter(string json, int position, int end, out string? replacement);

    // A name is a string that a colon follows.
    private static string RewriteNames(string json, NameRewriter rewrite)
    {
        var result = new StringBuilder(json.Length + 4);
        var copied = 0;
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

            if (IsName(json, end + 1))
            {
                var position = index + 1;
                while (position < end)
                {
                    var consumed = rewrite(json, position, end, out var replacement);
                    if (replacement is null)
                    {
                        position +=
                            consumed > 0 ? consumed
                            : json[position] == '\\' ? 2
                            : 1;
                    }
                    else
                    {
                        result.Append(json, copied, position - copied).Append(replacement);
                        position += consumed;
                        copied = position;
                    }
                }
            }

            index = end;
        }

        return copied == 0 ? json : result.Append(json, copied, json.Length - copied).ToString();
    }

    private static bool MayHaveMarker(string json) =>
        json.IndexOf(NameMarker) >= 0
        || json.IndexOf("\\ufdd0", StringComparison.OrdinalIgnoreCase) >= 0;

    // The length of the marker at position, raw or as an escape, or zero.
    private static int MarkerLength(string json, int position)
    {
        if (json[position] == NameMarker)
        {
            return 1;
        }

        return
            position + 6 <= json.Length
            && json[position] == '\\'
            && json[position + 1] == 'u'
            && TryReadHex(json, position + 2, out var code)
            && code == NameMarker
            ? 6
            : 0;
    }

    // The characters that a name holds as the marker and four hex digits.
    private static bool IsEncodable(char code) => code == NameMarker || char.IsSurrogate(code);

    private static bool TryReadHex(string text, int index, out char code)
    {
        var read = int.TryParse(
            text.Substring(index, 4),
            NumberStyles.AllowHexSpecifier,
            CultureInfo.InvariantCulture,
            out var value
        );
        code = (char)value;
        return read;
    }

    // A .NET name with its lone surrogates encoded, as parsing encodes them.
    private static string EncodeName(string name)
    {
        if (IsWellFormed(name))
        {
            return name;
        }

        var builder = new StringBuilder(name.Length + 4);
        for (var index = 0; index < name.Length; index++)
        {
            if (IsPair(name, index))
            {
                builder.Append(name[index]).Append(name[++index]);
            }
            else if (char.IsSurrogate(name[index]))
            {
                builder.Append(NameMarker).Append(Hex(name[index]));
            }
            else
            {
                builder.Append(name[index]);
            }
        }

        return builder.ToString();
    }

    // The name with each encoded character turned back.
    private static string DecodeName(string name)
    {
        var builder = new StringBuilder(name.Length);
        for (var index = 0; index < name.Length; index++)
        {
            if (
                name[index] == NameMarker
                && index + 4 < name.Length
                && TryReadHex(name, index + 1, out var code)
                && IsEncodable(code)
            )
            {
                builder.Append(code);
                index += 4;
            }
            else
            {
                builder.Append(name[index]);
            }
        }

        return builder.ToString();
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
        builder.Append("\\u").Append(Hex(character));

    private static string Hex(char character) =>
        ((int)character).ToString("x4", CultureInfo.InvariantCulture);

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
        ) =>
            writer.WritePropertyName(
                EncodeName(options.DictionaryKeyPolicy?.ConvertName(value) ?? value)
            );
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
