// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Vercel.AI.Provider;

namespace Vercel.AI.ProviderUtils;

/// <summary>Builds JSON Schema documents from explicit shapes or from .NET types. This is not a Zod converter.</summary>
public static class JsonSchemas
{
    private static readonly JsonSerializerOptions Compact = new JsonSerializerOptions
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>
    /// The options <see cref="FromType{T}"/> uses by default, to deserialize what the model sends: web naming,
    /// enums as names, numbers only as numbers, and required non-optional constructor parameters. Read-only.
    /// </summary>
    public static JsonSerializerOptions TypeOptions { get; } = CreateTypeOptions();

    /// <summary>
    /// The schema of <typeparamref name="T"/>, with <see cref="DescriptionAttribute"/> on a property or record
    /// parameter as its <c>description</c>. Objects disallow additional properties, as strict tool modes require.
    /// </summary>
    /// <param name="options">
    /// Options that shape the schema. Pass the ones you deserialize with. Defaults to <see cref="TypeOptions"/>.
    /// </param>
    public static JsonElement FromType<T>(JsonSerializerOptions? options = null) =>
        FromType(typeof(T), options);

    internal static JsonElement FromType(Type type, JsonSerializerOptions? options)
    {
        var serializer = WithResolver(options);
        var exporter = new System.Text.Json.Schema.JsonSchemaExporterOptions
        {
            TreatNullObliviousAsNonNullable = true,
            TransformSchemaNode = Complete,
        };
        var schema = System.Text.Json.Schema.JsonSchemaExporter.GetJsonSchemaAsNode(
            serializer,
            type,
            exporter
        );
        if (schema is JsonObject root)
        {
            AddAdditionalProperties(root);
        }

        return JsonStrings.SerializeToElement(schema);
    }

    // The element type of a collection, or JsonElement (any value) for a type that does not name one.
    internal static Type ElementType(Type type, JsonSerializerOptions? options)
    {
        var info = WithResolver(options).GetTypeInfo(type);
        return info.Kind == JsonTypeInfoKind.Enumerable && info.ElementType is { } element
            ? element
            : typeof(JsonElement);
    }

    private static JsonSerializerOptions WithResolver(JsonSerializerOptions? options)
    {
        var serializer = options ?? TypeOptions;
        // Copy, so that the caller's options stay writable.
        return serializer.TypeInfoResolver is null
            ? new JsonSerializerOptions(serializer)
            {
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
            }
            : serializer;
    }

    private static JsonSerializerOptions CreateTypeOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            NumberHandling = JsonNumberHandling.Strict,
            RespectNullableAnnotations = true,
            RespectRequiredConstructorParameters = true,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
            // The input validator does not follow $ref, so the converter also has to reject enum numbers.
            Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
        };
        options.MakeReadOnly();
        return options;
    }

    private static JsonNode Complete(
        System.Text.Json.Schema.JsonSchemaExporterContext context,
        JsonNode schema
    )
    {
        // The exporter lists enum names without a type, which some providers require.
        if (schema is JsonObject named && named.ContainsKey("enum") && !named.ContainsKey("type"))
        {
            // A nullable enum lists null among its values.
            named["type"] =
                named["enum"] is JsonArray values && values.Any(value => value is null)
                    ? new JsonArray("string", "null")
                    : "string";
        }

        // A dictionary of any value stays open, as a Zod record does: its value schema is `{}`.
        if (
            context.TypeInfo.Kind == JsonTypeInfoKind.Dictionary
            && schema is JsonObject dictionary
            && dictionary["additionalProperties"] is not JsonObject
        )
        {
            dictionary["additionalProperties"] = new JsonObject();
        }

        var property = context.PropertyInfo;
        var description = Describe(property?.AttributeProvider)
            ?? Describe(property?.AssociatedParameter?.AttributeProvider);
        if (description is null)
        {
            return schema;
        }

        // A property that accepts any value has the schema `true`, which cannot hold a description.
        var described = schema as JsonObject ?? new JsonObject();
        described["description"] = description;
        return described;
    }

    private static string? Describe(System.Reflection.ICustomAttributeProvider? member)
    {
        return member
            ?.GetCustomAttributes(typeof(DescriptionAttribute), inherit: false)
            .OfType<DescriptionAttribute>()
            .FirstOrDefault()
            ?.Description;
    }

    /// <summary>Empty object schema used when a caller does not supply one.</summary>
    public static JsonObject EmptyObject()
    {
        return new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject(),
            ["additionalProperties"] = false,
        };
    }

    /// <summary>Schema that accepts any value.</summary>
    public static JsonObject Anything()
    {
        return new JsonObject();
    }

    /// <summary>JSON Schema <c>not</c> of an empty schema, used for an explicit undefined alternative.</summary>
    public static JsonObject NotEmpty()
    {
        return new JsonObject { ["not"] = new JsonObject() };
    }

    /// <summary>String schema.</summary>
    public static JsonObject String(
        int? minLength = null,
        int? maxLength = null,
        string? format = null,
        string? pattern = null,
        string? contentEncoding = null,
        JsonArray? allOf = null,
        JsonArray? anyOf = null
    )
    {
        var schema = new JsonObject { ["type"] = "string" };
        Set(schema, "minLength", minLength);
        Set(schema, "maxLength", maxLength);
        Set(schema, "format", format);
        Set(schema, "pattern", pattern);
        Set(schema, "contentEncoding", contentEncoding);
        if (allOf != null)
        {
            schema["allOf"] = allOf;
        }

        if (anyOf != null)
        {
            schema["anyOf"] = anyOf;
        }

        return schema;
    }

    /// <summary>Number schema.</summary>
    public static JsonObject Number(
        double? minimum = null,
        double? maximum = null,
        double? exclusiveMinimum = null,
        double? exclusiveMaximum = null,
        double? multipleOf = null
    )
    {
        var schema = new JsonObject { ["type"] = "number" };
        Set(schema, "minimum", minimum);
        Set(schema, "maximum", maximum);
        Set(schema, "exclusiveMinimum", exclusiveMinimum);
        Set(schema, "exclusiveMaximum", exclusiveMaximum);
        Set(schema, "multipleOf", multipleOf);
        return schema;
    }

    /// <summary>Integer schema.</summary>
    public static JsonObject Integer(
        double? minimum = null,
        double? maximum = null,
        string? format = null
    )
    {
        var schema = new JsonObject { ["type"] = "integer" };
        Set(schema, "format", format);
        Set(schema, "minimum", minimum);
        Set(schema, "maximum", maximum);
        return schema;
    }

    /// <summary>Boolean schema.</summary>
    public static JsonObject Boolean()
    {
        return new JsonObject { ["type"] = "boolean" };
    }

    /// <summary>Null schema.</summary>
    public static JsonObject Null()
    {
        return new JsonObject { ["type"] = "null" };
    }

    /// <summary>Array schema. <paramref name="items"/> may be a schema or a tuple of schemas.</summary>
    public static JsonObject Array(
        JsonNode? items = null,
        int? minItems = null,
        int? maxItems = null,
        JsonNode? additionalItems = null
    )
    {
        var schema = new JsonObject { ["type"] = "array" };
        if (items != null)
        {
            schema["items"] = items;
        }

        Set(schema, "minItems", minItems);
        Set(schema, "maxItems", maxItems);
        if (additionalItems != null)
        {
            schema["additionalItems"] = additionalItems;
        }

        return schema;
    }

    /// <summary>
    /// Object schema. Pass <paramref name="additionalProperties"/> for a schema, or
    /// <paramref name="additionalPropertiesFlag"/> for true or false. Omit both to leave the keyword unset.
    /// </summary>
    public static JsonObject Object(
        IReadOnlyList<KeyValuePair<string, JsonNode>>? properties = null,
        IReadOnlyList<string>? required = null,
        JsonNode? additionalProperties = null,
        bool? additionalPropertiesFlag = null,
        JsonNode? defaultValue = null
    )
    {
        var schema = new JsonObject { ["type"] = "object" };
        if (properties != null)
        {
            var map = new JsonObject();
            foreach (var property in properties)
            {
                map[property.Key] = property.Value;
            }

            schema["properties"] = map;
        }

        if (required != null)
        {
            var names = new JsonArray();
            foreach (var name in required)
            {
                names.Add(name);
            }

            schema["required"] = names;
        }

        if (additionalProperties != null)
        {
            schema["additionalProperties"] = additionalProperties;
        }
        else if (additionalPropertiesFlag is bool flag)
        {
            schema["additionalProperties"] = flag;
        }

        if (defaultValue != null)
        {
            schema["default"] = defaultValue;
        }

        return schema;
    }

    /// <summary>Enum schema. <paramref name="type"/> may be a string or an array of type names.</summary>
    public static JsonObject Enum(JsonNode type, JsonArray values)
    {
        return new JsonObject { ["type"] = type, ["enum"] = values };
    }

    /// <summary>A single literal.</summary>
    public static JsonObject Literal(string type, JsonNode constant, string? description = null)
    {
        var schema = new JsonObject { ["type"] = type, ["const"] = constant };
        Set(schema, "description", description);
        return schema;
    }

    /// <summary><c>anyOf</c> schema.</summary>
    public static JsonObject AnyOf(params JsonNode[] schemas)
    {
        var array = new JsonArray();
        foreach (var schema in schemas)
        {
            array.Add(schema);
        }

        return new JsonObject { ["anyOf"] = array };
    }

    /// <summary>Union of primitive type names.</summary>
    public static JsonObject PrimitiveUnion(params string[] types)
    {
        var array = new JsonArray();
        foreach (var type in types)
        {
            array.Add(type);
        }

        return new JsonObject { ["type"] = array };
    }

    /// <summary>Object whose values match <paramref name="additionalProperties"/>.</summary>
    public static JsonObject Record(JsonNode additionalProperties, JsonNode? propertyNames = null)
    {
        var schema = new JsonObject
        {
            ["type"] = "object",
            ["additionalProperties"] = additionalProperties,
        };
        if (propertyNames != null)
        {
            schema["propertyNames"] = propertyNames;
        }

        return schema;
    }

    /// <summary>Date-time string.</summary>
    public static JsonObject DateTimeString()
    {
        return String(format: "date-time");
    }

    /// <summary>Copies <paramref name="schema"/> and sets <c>default</c>.</summary>
    public static JsonObject WithDefault(JsonObject schema, JsonNode defaultValue)
    {
        var copy = (JsonObject)schema.DeepClone();
        copy["default"] = defaultValue;
        return copy;
    }

    /// <summary>Escapes a literal for a JSON Schema pattern.</summary>
    public static string EscapePattern(string literal)
    {
        var builder = new StringBuilder(literal.Length);
        foreach (var character in literal)
        {
            if ("\\^$.|?*+()[]{}".IndexOf(character) >= 0)
            {
                builder.Append('\\');
            }

            builder.Append(character);
        }

        return builder.ToString();
    }

    /// <summary>Pattern that anchors <paramref name="literal"/> at the start.</summary>
    public static string StartsWithPattern(string literal)
    {
        return "^" + EscapePattern(literal);
    }

    /// <summary>Pattern that anchors <paramref name="literal"/> at the end.</summary>
    public static string EndsWithPattern(string literal)
    {
        return EscapePattern(literal) + "$";
    }

    /// <summary>Pattern that contains <paramref name="literal"/>.</summary>
    public static string IncludesPattern(string literal)
    {
        return EscapePattern(literal);
    }

    /// <summary>
    /// Serializes a value the way <c>JSON.stringify</c> does: no extra whitespace, insertion order, and each number as
    /// JavaScript prints it. A number is a double there, so <c>5.0</c> is written as <c>5</c>, and an integer above
    /// 2^53 is rounded.
    /// </summary>
    public static string Stringify(JsonNode? node)
    {
        if (node is null)
        {
            return "null";
        }

        return RelaxNonAscii(RewriteNumbers(node.StringifyJson(Compact)));
    }

    // System.Text.Json writes a parsed number with its source text. JSON.stringify formats the parsed value.
    private static string RewriteNumbers(string json)
    {
        StringBuilder? builder = null;
        var copied = 0;
        var inString = false;
        for (var i = 0; i < json.Length; i++)
        {
            var character = json[i];
            if (inString)
            {
                if (character == '\\')
                {
                    i++;
                }
                else if (character == '"')
                {
                    inString = false;
                }

                continue;
            }

            if (character == '"')
            {
                inString = true;
                continue;
            }

            if (character != '-' && character is < '0' or > '9')
            {
                continue;
            }

            var end = i + 1;
            var integer = true;
            while (
                end < json.Length
                && json[end] is (>= '0' and <= '9') or '.' or 'e' or 'E' or '+' or '-'
            )
            {
                integer &= json[end] is >= '0' and <= '9';
                end++;
            }

            // An integer of at most 15 digits is exact as a double, so its text is already right. -0 is not.
            var length = end - i;
            if (!integer || length > 15 || (length == 2 && character == '-' && json[i + 1] == '0'))
            {
                builder ??= new StringBuilder(json.Length);
                builder
                    .Append(json, copied, i - copied)
                    .Append(FormatNumber(json.Substring(i, length)));
                copied = end;
            }

            i = end - 1;
        }

        return builder is null
            ? json
            : builder.Append(json, copied, json.Length - copied).ToString();
    }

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

    /// <summary>
    /// Turns <c>\u</c> escapes above ASCII back into characters. System.Text.Json writes emoji as surrogate escapes
    /// even when the encoder allows them, and JSON.stringify leaves those characters in place. The escapes that stay
    /// get lowercase hex, as JSON.stringify writes them.
    /// </summary>
    private static string RelaxNonAscii(string json)
    {
        var builder = new StringBuilder(json.Length);
        for (var i = 0; i < json.Length; i++)
        {
            if (
                json[i] == '\\'
                && i + 5 < json.Length
                && json[i + 1] == 'u'
                && TryHex(json, i + 2, out var code)
            )
            {
                if (
                    code >= 0xD800
                    && code <= 0xDBFF
                    && i + 11 < json.Length
                    && json[i + 6] == '\\'
                    && json[i + 7] == 'u'
                    && TryHex(json, i + 8, out var low)
                    && low >= 0xDC00
                    && low <= 0xDFFF
                )
                {
                    var rune = ((code - 0xD800) << 10) + (low - 0xDC00) + 0x10000;
                    builder.Append(char.ConvertFromUtf32(rune));
                    i += 11;
                    continue;
                }

                // DEL (0x7f) is the one ASCII character the encoder escapes and JSON.stringify does not.
                if (code >= 0x7F && !char.IsSurrogate((char)code))
                {
                    builder.Append((char)code);
                }
                else
                {
                    // A control character or a lone surrogate stays an escape. JSON.stringify writes it in lowercase hex.
                    builder
                        .Append("\\u")
                        .Append(code.ToString("x4", CultureInfo.InvariantCulture));
                }

                i += 5;
                continue;
            }

            // An escaped backslash: the "u" after it is text.
            if (json[i] == '\\' && i + 1 < json.Length && json[i + 1] == '\\')
            {
                builder.Append(json[i++]);
            }

            builder.Append(json[i]);
        }

        return builder.ToString();
    }

    private static bool TryHex(string text, int start, out int value)
    {
        value = 0;
        for (var i = 0; i < 4; i++)
        {
            var digit = text[start + i];
            int nibble;
            if (digit >= '0' && digit <= '9')
            {
                nibble = digit - '0';
            }
            else if (digit >= 'a' && digit <= 'f')
            {
                nibble = digit - 'a' + 10;
            }
            else if (digit >= 'A' && digit <= 'F')
            {
                nibble = digit - 'A' + 10;
            }
            else
            {
                return false;
            }

            value = (value << 4) + nibble;
        }

        return true;
    }

    /// <summary>
    /// Sets <c>additionalProperties</c> to false on object schemas, including objects nested in
    /// combinators, items, and definitions. A schema-valued <c>additionalProperties</c> is kept and visited.
    /// </summary>
    public static JsonObject AddAdditionalProperties(JsonObject schema)
    {
        if (schema is null)
        {
            throw new ArgumentNullException(nameof(schema));
        }

        if (IsObjectType(schema))
        {
            if (schema["additionalProperties"] is JsonObject additional)
            {
                AddAdditionalProperties(additional);
            }
            else
            {
                schema["additionalProperties"] = false;
            }

            if (schema["properties"] is JsonObject properties)
            {
                foreach (var property in properties)
                {
                    if (property.Value is JsonObject child)
                    {
                        AddAdditionalProperties(child);
                    }
                }
            }
        }

        VisitList(schema, "items");
        VisitList(schema, "anyOf");
        VisitList(schema, "allOf");
        VisitList(schema, "oneOf");
        if (schema["definitions"] is JsonObject definitions)
        {
            foreach (var property in definitions)
            {
                if (property.Value is JsonObject child)
                {
                    AddAdditionalProperties(child);
                }
            }
        }

        return schema;
    }

    private static void VisitList(JsonObject schema, string name)
    {
        if (schema[name] is JsonObject child)
        {
            AddAdditionalProperties(child);
            return;
        }

        if (schema[name] is not JsonArray array)
        {
            return;
        }

        foreach (var item in array)
        {
            if (item is JsonObject childSchema)
            {
                AddAdditionalProperties(childSchema);
            }
        }
    }

    private static bool IsObjectType(JsonObject schema)
    {
        if (schema["type"] is JsonValue type && type.TryGetValue<string>(out var name))
        {
            return name == "object";
        }

        if (schema["type"] is JsonArray types)
        {
            foreach (var item in types)
            {
                if (
                    item is JsonValue value
                    && value.TryGetValue<string>(out var typeName)
                    && typeName == "object"
                )
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static void Set(JsonObject schema, string name, int? value)
    {
        if (value is int number)
        {
            schema[name] = number;
        }
    }

    private static void Set(JsonObject schema, string name, double? value)
    {
        if (value is not double number)
        {
            return;
        }

        if (number == Math.Floor(number) && number <= long.MaxValue && number >= long.MinValue)
        {
            var whole = (long)number;
            if (whole <= int.MaxValue && whole >= int.MinValue)
            {
                schema[name] = (int)whole;
            }
            else
            {
                schema[name] = whole;
            }

            return;
        }

        schema[name] = number;
    }

    private static void Set(JsonObject schema, string name, string? value)
    {
        if (value != null)
        {
            schema[name] = value;
        }
    }
}

/// <summary>Appends a JSON schema instruction to a prompt or to the first system message.</summary>
public static class JsonInstructions
{
    private const string SchemaPrefix = "JSON schema:";
    private const string SchemaSuffix =
        "You MUST answer with a JSON object that matches the JSON schema above.";
    private const string GenericSuffix = "You MUST answer with JSON.";

    /// <summary>Joins an optional prompt with a JSON schema instruction.</summary>
    public static string Inject(
        string? prompt,
        JsonNode? schema,
        string? schemaPrefix = null,
        string? schemaSuffix = null,
        bool prefixSpecified = false,
        bool suffixSpecified = false
    )
    {
        var prefix =
            prefixSpecified ? schemaPrefix
            : schema != null ? SchemaPrefix
            : null;
        var suffix =
            suffixSpecified ? schemaSuffix
            : schema != null ? SchemaSuffix
            : GenericSuffix;
        var lines = new List<string>();
        if (!string.IsNullOrEmpty(prompt))
        {
            lines.Add(prompt!);
            lines.Add(string.Empty);
        }

        if (prefix != null)
        {
            lines.Add(prefix);
        }

        if (schema != null)
        {
            lines.Add(JsonSchemas.Stringify(schema));
        }

        if (suffix != null)
        {
            lines.Add(suffix);
        }

        return string.Join("\n", lines);
    }

    /// <summary>Writes the instruction into the first system message, or inserts one.</summary>
    public static IReadOnlyList<ModelMessage> InjectIntoMessages(
        IReadOnlyList<ModelMessage> messages,
        JsonNode? schema = null,
        string? schemaPrefix = null,
        string? schemaSuffix = null,
        bool prefixSpecified = false,
        bool suffixSpecified = false
    )
    {
        if (messages is null)
        {
            throw new ArgumentNullException(nameof(messages));
        }

        var hasSystem = messages.Count > 0 && messages[0].Role == "system";
        var systemContent =
            hasSystem && messages[0] is SystemModelMessage systemMessage
                ? systemMessage.Content
                : string.Empty;
        var system = new SystemModelMessage(
            Inject(
                systemContent,
                schema,
                schemaPrefix,
                schemaSuffix,
                prefixSpecified,
                suffixSpecified
            )
        );
        var result = new List<ModelMessage> { system };
        var start = hasSystem ? 1 : 0;
        for (var index = start; index < messages.Count; index++)
        {
            result.Add(messages[index]);
        }

        return result;
    }
}

/// <summary>Reads JSON and Server-Sent Event bodies, including response headers.</summary>
public static class JsonStreams
{
    /// <summary>
    /// Default maximum size of a single event: 64 * 1024 * 1024 characters.
    /// An event is buffered until it is complete, so a stream that never completes an event
    /// would grow the buffer until the process runs out of memory.
    /// </summary>
    public const int DefaultMaxEventSize = 64 * 1024 * 1024;

    /// <summary>Lower-cases response and content header names and joins repeated values with a comma.</summary>
    public static IReadOnlyDictionary<string, string> ExtractResponseHeaders(
        HttpResponseMessage response
    )
    {
        if (response is null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        var headers = new Dictionary<string, string>(StringComparer.Ordinal);
        Copy(headers, response.Headers);
        if (response.Content != null)
        {
            Copy(headers, response.Content.Headers);
        }

        return headers;
    }

    /// <summary>A parsed JSON body and the headers that came with it.</summary>
    public sealed class JsonBody
    {
        /// <summary>Creates a body.</summary>
        public JsonBody(
            JsonElement value,
            JsonElement rawValue,
            IReadOnlyDictionary<string, string> headers,
            IReadOnlyDictionary<string, byte[]>? binaries = null
        )
        {
            Value = value;
            RawValue = rawValue;
            Headers = headers;
            Binaries = binaries ?? new Dictionary<string, byte[]>();
        }

        /// <summary>Value after the schema projection.</summary>
        public JsonElement Value { get; }

        /// <summary>Parsed JSON before projection.</summary>
        public JsonElement RawValue { get; }

        /// <summary>Response headers.</summary>
        public IReadOnlyDictionary<string, string> Headers { get; }

        /// <summary>
        /// The bytes extracted at the paths of <c>experimentalBinaryFields</c>, by the placeholder string that stands in for them in
        /// <see cref="Value"/> and <see cref="RawValue"/>. Empty when no path was given or nothing was extracted.
        /// </summary>
        public IReadOnlyDictionary<string, byte[]> Binaries { get; }
    }

    /// <summary>
    /// Reads a JSON response. Unknown object properties are removed when the schema says so.
    /// A body above <see cref="Util.Download.DefaultMaxBytes"/> throws a <see cref="Util.DownloadError"/> before it is read.
    /// <paramref name="experimentalBinaryFields"/> are the paths of string fields that carry large base64 data, such as <c>images[*]</c>
    /// or <c>content[*].data.data</c>. A path is a sequence of plain object keys joined by <c>.</c>, with <c>[*]</c> for every element of an array.
    /// By default the whole body is buffered, decoded to text, parsed, and the base64 string is decoded again later.
    /// With paths the body is read as a stream and canonical base64 strings of at least 64 KiB at those paths are decoded to bytes while
    /// they arrive. <see cref="JsonBody.Value"/> and <see cref="JsonBody.RawValue"/> hold a short placeholder string such as
    /// <c>[binary data: 2097152 bytes; ref ...]</c> in their place, and <see cref="JsonBody.Binaries"/> maps the placeholder to the bytes.
    /// Other strings, and strings at other paths, are parsed as usual. Maps to <c>createJsonResponseHandler</c>.
    /// </summary>
    /// <exception cref="Util.InvalidArgumentError">A path in <paramref name="experimentalBinaryFields"/> is not valid.</exception>
    public static async Task<JsonBody> ReadJsonAsync(
        HttpResponseMessage response,
        JsonNode? schema,
        CancellationToken cancellationToken = default,
        IReadOnlyList<string>? experimentalBinaryFields = null
    )
    {
        if (response is null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        var binaryFieldPaths = experimentalBinaryFields is { Count: > 0 }
            ? JsonBinaryFieldScanner.CompileBinaryFieldPaths(experimentalBinaryFields)
            : null;
        var url = response.RequestMessage?.RequestUri?.ToString() ?? string.Empty;
        string text;
        IReadOnlyDictionary<string, byte[]>? binaries = null;
        if (binaryFieldPaths is null)
        {
            var bytes = await ResponseBodies
                .ReadResponseWithSizeLimitAsync(response, url, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
            text = ResponseEncoding(response).GetString(bytes).TrimStart('\uFEFF');
        }
        else
        {
            var scanner = new JsonBinaryFieldScanner(binaryFieldPaths);
            await ResponseBodies
                .ReadResponseWithSizeLimitAsync(
                    response,
                    url,
                    cancellationToken: cancellationToken,
                    onChunk: scanner.Push
                )
                .ConfigureAwait(false);
            var scanned = scanner.Finish();
            text = scanned.Text.TrimStart('\uFEFF');
            binaries = scanned.Binaries;
        }

        var parsed = JsonParsing.SafeParse(text, schema);
        if (!parsed.Success || parsed.Value is null || parsed.RawValue is null)
        {
            throw parsed.Error
                ?? new JsonParseException(text, new JsonException("Invalid JSON response"));
        }

        return new JsonBody(
            parsed.Value.Value,
            parsed.RawValue.Value,
            ExtractResponseHeaders(response),
            binaries
        );
    }

    internal static Encoding ResponseEncoding(HttpResponseMessage response)
    {
        var charset = response.Content?.Headers.ContentType?.CharSet?.Trim('"', '\'', ' ');
        if (!string.IsNullOrEmpty(charset))
        {
            try
            {
                return Encoding.GetEncoding(charset);
            }
            catch (ArgumentException)
            {
                // An unknown charset falls back to UTF-8.
            }
        }

        return Encoding.UTF8;
    }

    /// <summary>Default largest JSON Lines row, in UTF-8 bytes.</summary>
    public const int DefaultMaxLineBytes = 64 * 1024 * 1024;

    /// <summary>
    /// Yields one JSON value per non-empty line. Lines may be split across reads.
    /// A final line without a newline is still yielded. Early disposal cancels <paramref name="onCancel"/>.
    /// A row longer than <paramref name="maxLineBytes"/> UTF-8 bytes (the newline excluded) throws a
    /// <see cref="Util.DownloadError"/> for <paramref name="url"/> and cancels the body.
    /// </summary>
    public static async IAsyncEnumerable<JsonElement> ReadJsonLinesAsync(
        Stream? stream,
        JsonNode? schema = null,
        Action? onCancel = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default,
        int maxLineBytes = DefaultMaxLineBytes,
        string url = ""
    )
    {
        if (maxLineBytes <= 0)
        {
            throw new Util.InvalidArgumentError(
                "maxLineBytes",
                maxLineBytes,
                "maxLineBytes must be a positive safe integer."
            );
        }

        if (stream is null)
        {
            throw new InvalidOperationException("Empty response body");
        }

        var finished = false;
        try
        {
            var line = new MemoryStream();
            var first = true;
            var chunk = new byte[4096];
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var count = await stream
                    .ReadAsync(chunk, 0, chunk.Length, cancellationToken)
                    .ConfigureAwait(false);
                if (count == 0)
                {
                    finished = true;
                    break;
                }

                var start = 0;
                while (start < count)
                {
                    var newline = Array.IndexOf(chunk, (byte)'\n', start, count - start);
                    var end = newline < 0 ? count : newline;
                    if (line.Length + (end - start) > maxLineBytes)
                    {
                        finished = true;
                        try
                        {
                            onCancel?.Invoke();
                        }
                        catch (Exception)
                        {
                            // The size error is the one the caller needs to see.
                        }

                        throw new Util.DownloadError(
                            url,
                            "JSON Lines response exceeded maximum line size of "
                                + maxLineBytes
                                + " bytes."
                        );
                    }

                    line.Write(chunk, start, end - start);
                    if (newline < 0)
                    {
                        break;
                    }

                    var text = DecodeLine(line, ref first);
                    if (text != null)
                    {
                        yield return JsonParsing.Parse(text, schema);
                    }

                    start = newline + 1;
                }
            }

            var tail = DecodeLine(line, ref first);
            if (tail != null)
            {
                yield return JsonParsing.Parse(tail, schema);
            }
        }
        finally
        {
            if (!finished && onCancel != null)
            {
                onCancel();
            }
        }
    }

    /// <summary>
    /// Parses a Server-Sent Event stream into JSON values. <c>data: [DONE]</c> is ignored.
    /// Events are validated with <paramref name="schema"/> when it is supplied.
    /// An event larger than <paramref name="maxEventSize"/> characters fails the stream with a
    /// <see cref="ParseError"/> of type <c>max-buffer-size-exceeded</c> and releases the stream.
    /// Maps to <c>parseJsonEventStream</c>.
    /// </summary>
    public static async IAsyncEnumerable<JsonParseResult> ReadJsonEventsAsync(
        Stream stream,
        JsonNode? schema = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default,
        int maxEventSize = DefaultMaxEventSize
    )
    {
        if (stream is null)
        {
            throw new ArgumentNullException(nameof(stream));
        }

        var parser = new EventSourceParser(maxEventSize);
        var pending = new Queue<EventSourceMessage>();
        using (
            var reader = new StreamReader(
                stream,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: true,
                bufferSize: 1024,
                leaveOpen: true
            )
        )
        {
            var chunk = new char[256];
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var count = await CancellableReads
                    .ReadAsync(reader, chunk, cancellationToken)
                    .ConfigureAwait(false);
                if (count == 0)
                {
                    break;
                }

                parser.Feed(new string(chunk, 0, count), message => pending.Enqueue(message));
                while (pending.Count > 0)
                {
                    var message = pending.Dequeue();
                    if (message.Data == "[DONE]")
                    {
                        continue;
                    }

                    yield return JsonParsing.SafeParse(message.Data, schema);
                }
            }
        }
    }

    private static string? DecodeLine(MemoryStream line, ref bool first)
    {
        var bytes = line.GetBuffer();
        var length = (int)line.Length;
        line.SetLength(0);
        var offset =
            first && length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF
                ? 3
                : 0;
        if (length > offset && bytes[length - 1] == (byte)'\r')
        {
            length--;
        }

        first = false;
        var text = Encoding.UTF8.GetString(bytes, offset, length - offset);
        return text.Trim().Length > 0 ? text : null;
    }

    private static void Copy(
        Dictionary<string, string> target,
        System.Net.Http.Headers.HttpHeaders headers
    )
    {
        foreach (var header in headers)
        {
            target[header.Key.ToLowerInvariant()] = string.Join(", ", header.Value);
        }
    }
}
