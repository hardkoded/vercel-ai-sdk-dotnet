// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>One streamed function-call argument fragment.</summary>
public sealed class GooglePartialArgument
{
    /// <summary>JSONPath such as <c>$.recipe.ingredients[0].name</c>.</summary>
    public string JsonPath { get; set; } = string.Empty;

    /// <summary>String fragment, when this chunk carries one.</summary>
    public string? StringValue { get; set; }

    /// <summary>True when <see cref="StringValue"/> was supplied, including an empty string.</summary>
    public bool HasString { get; set; }

    /// <summary>Number fragment.</summary>
    public double? NumberValue { get; set; }

    /// <summary>Boolean fragment.</summary>
    public bool? BoolValue { get; set; }

    /// <summary>True when the fragment is JSON null.</summary>
    public bool HasNull { get; set; }

    /// <summary>True when a string value will be continued by a later chunk.</summary>
    public bool? WillContinue { get; set; }
}

/// <summary>The object and text produced by one <see cref="GoogleJsonAccumulator"/> update.</summary>
public sealed class GooglePartialArgumentsUpdate
{
    /// <summary>Creates an update.</summary>
    public GooglePartialArgumentsUpdate(JsonObject current, string textDelta)
    {
        Current = current;
        TextDelta = textDelta ?? string.Empty;
    }

    /// <summary>Arguments accumulated so far.</summary>
    public JsonObject Current { get; }

    /// <summary>JSON text emitted for this chunk.</summary>
    public string TextDelta { get; }
}

/// <summary>The completed argument JSON and the suffix still needed to close it.</summary>
public sealed class GooglePartialArgumentsFinal
{
    /// <summary>Creates a finalization result.</summary>
    public GooglePartialArgumentsFinal(string finalJson, string closingDelta)
    {
        FinalJson = finalJson ?? "{}";
        ClosingDelta = closingDelta ?? string.Empty;
    }

    /// <summary>Complete JSON object.</summary>
    public string FinalJson { get; }

    /// <summary>Characters that close the streamed text.</summary>
    public string ClosingDelta { get; }
}

/// <summary>
/// Builds a JSON object from Gemini streaming <c>partialArgs</c> chunks.
/// Concatenated text deltas plus <see cref="Finalize"/> match the serialized object.
/// Keys such as <c>__proto__</c> are stored as ordinary properties.
/// </summary>
public sealed class GoogleJsonAccumulator
{
    private readonly Bag _root = Bag.Object();
    private readonly List<StackEntry> _stack = new();
    private string _jsonText = string.Empty;
    private bool _stringOpen;

    /// <summary>Applies one batch of partial arguments.</summary>
    public GooglePartialArgumentsUpdate Process(IReadOnlyList<GooglePartialArgument>? partialArgs)
    {
        var delta = new StringBuilder();
        if (partialArgs != null)
        {
            for (var i = 0; i < partialArgs.Count; i++)
            {
                delta.Append(Apply(partialArgs[i]));
            }
        }

        var text = delta.ToString();
        _jsonText += text;
        return new GooglePartialArgumentsUpdate(Snapshot(), text);
    }

    /// <summary>Closes any open containers and returns the suffix required to finish the JSON text.</summary>
    public GooglePartialArgumentsFinal Finalize()
    {
        var finalJson = Write(_root);
        var closing =
            finalJson.Length >= _jsonText.Length
                ? finalJson.Substring(_jsonText.Length)
                : string.Empty;
        return new GooglePartialArgumentsFinal(finalJson, closing);
    }

    private JsonObject Snapshot()
    {
#pragma warning disable RS0030 // JSON the SDK wrote.
        return JsonStrings.ParseNode(Write(_root)) as JsonObject ?? new JsonObject();
#pragma warning restore RS0030
    }

    private string Apply(GooglePartialArgument arg)
    {
        var hasValue = TryResolve(arg, out var value, out var valueJson);
        // Vertex terminates an array with a value-less `$.path[]` entry and an object with a
        // value-less `$.path{}` entry. For an empty container, that terminator is the only entry
        // sent for the path.
        var jsonPath = arg.JsonPath ?? string.Empty;
        var isArrayTerminator = !hasValue && jsonPath.EndsWith("[]", StringComparison.Ordinal);
        var isObjectTerminator = !hasValue && jsonPath.EndsWith("{}", StringComparison.Ordinal);
        if (isArrayTerminator || isObjectTerminator)
        {
            jsonPath = jsonPath.Substring(0, jsonPath.Length - 2);
        }

        var rawPath = jsonPath;
        if (rawPath.StartsWith("$.", StringComparison.Ordinal))
        {
            rawPath = rawPath.Substring(2);
        }

        if (rawPath.Length == 0 || rawPath == "$")
        {
            return string.Empty;
        }

        var segments = ParsePath(rawPath);
        if (segments.Count == 0)
        {
            return string.Empty;
        }

        if (!NormalizeAndCheckIndexes(_root, segments))
        {
            return string.Empty;
        }

        var existing = Get(_root, segments);
        if (arg.HasString && existing is { Kind: BagKind.String })
        {
            existing.String = (existing.String ?? string.Empty) + (arg.StringValue ?? string.Empty);
            var escaped = EscapeFragment(arg.StringValue ?? string.Empty);
            return arg.WillContinue == true ? escaped : escaped + CloseOpenString();
        }

        if (!hasValue)
        {
            // A value-less entry for a path without a value is an empty container (an empty
            // container has no leaves to stream). Value-less entries for existing paths are string,
            // array, or object terminators. A string terminator closes the open string; container
            // terminators are ignored.
            if (existing != null)
            {
                return existing.Kind == BagKind.String && arg.WillContinue != true
                    ? CloseOpenString()
                    : string.Empty;
            }

            if (arg.WillContinue == true)
            {
                return string.Empty;
            }

            Set(_root, segments, isArrayTerminator ? Bag.Array() : Bag.Object());
            return EmitContainer(segments, isArrayTerminator);
        }

        Set(_root, segments, value);
        return Emit(segments, arg, valueJson);
    }

    private string CloseOpenString()
    {
        if (!_stringOpen)
        {
            return string.Empty;
        }

        _stringOpen = false;
        return "\"";
    }

    private string Emit(
        IReadOnlyList<Segment> segments,
        GooglePartialArgument arg,
        string valueJson
    )
    {
        var fragment = CloseOpenString();
        fragment += EnsureRoot();

        var containers = new List<Segment>();
        for (var i = 0; i < segments.Count - 1; i++)
        {
            containers.Add(segments[i]);
        }

        var leaf = segments[segments.Count - 1];
        fragment += CloseDownTo(CommonDepth(containers));
        fragment += OpenDownTo(containers, leaf);
        fragment += EmitLeaf(leaf, arg, valueJson);
        return fragment;
    }

    private string EnsureRoot()
    {
        if (_stack.Count != 0)
        {
            return string.Empty;
        }

        _stack.Add(new StackEntry(string.Empty, false));
        return "{";
    }

    // Navigates to the segments and opens a container there. The container stays open so later
    // entries for its children continue inside it; it is closed by later navigation or Finalize.
    private string EmitContainer(IReadOnlyList<Segment> segments, bool isArray)
    {
        var fragment = CloseOpenString();
        fragment += EnsureRoot();
        fragment += CloseDownTo(CommonDepth(segments));

        // OpenDownTo infers the innermost container type from the leaf segment type.
        fragment += OpenDownTo(segments, isArray ? Segment.At(0) : Segment.Property(string.Empty));
        return fragment;
    }

    private int CommonDepth(IReadOnlyList<Segment> containers)
    {
        var max = Math.Min(_stack.Count - 1, containers.Count);
        var common = 0;
        for (var i = 0; i < max; i++)
        {
            if (_stack[i + 1].Segment == containers[i].Key)
            {
                common++;
            }
            else
            {
                break;
            }
        }

        return common + 1;
    }

    private string CloseDownTo(int targetDepth)
    {
        var fragment = string.Empty;
        while (_stack.Count > targetDepth)
        {
            var entry = _stack[_stack.Count - 1];
            _stack.RemoveAt(_stack.Count - 1);
            fragment += entry.IsArray ? "]" : "}";
        }

        return fragment;
    }

    private string OpenDownTo(IReadOnlyList<Segment> containers, Segment leaf)
    {
        var fragment = string.Empty;
        for (var i = _stack.Count - 1; i < containers.Count; i++)
        {
            var segment = containers[i];
            var parent = _stack[_stack.Count - 1];
            if (parent.ChildCount > 0)
            {
                fragment += ",";
            }

            parent.ChildCount++;
            if (segment.Name != null)
            {
                fragment += JsonStrings.Serialize(segment.Name, GoogleJson.Options) + ":";
            }

            var child = i + 1 < containers.Count ? containers[i + 1] : leaf;
            var isArray = child.Index != null;
            fragment += isArray ? "[" : "{";
            _stack.Add(new StackEntry(segment.Key, isArray));
        }

        return fragment;
    }

    private string EmitLeaf(Segment leaf, GooglePartialArgument arg, string valueJson)
    {
        var fragment = string.Empty;
        var container = _stack[_stack.Count - 1];
        if (container.ChildCount > 0)
        {
            fragment += ",";
        }

        container.ChildCount++;
        if (leaf.Name != null)
        {
            fragment += JsonStrings.Serialize(leaf.Name, GoogleJson.Options) + ":";
        }

        if (arg.HasString && arg.WillContinue == true)
        {
            fragment += valueJson.Substring(0, valueJson.Length - 1);
            _stringOpen = true;
        }
        else
        {
            fragment += valueJson;
        }

        return fragment;
    }

    private static bool TryResolve(GooglePartialArgument arg, out Bag value, out string json)
    {
        if (arg.HasString)
        {
            value = Bag.FromString(arg.StringValue ?? string.Empty);
            json = JsonStrings.Serialize(arg.StringValue ?? string.Empty, GoogleJson.Options);
            return true;
        }

        if (arg.NumberValue is { } number)
        {
            value = Bag.FromNumber(number);
            json = value.NumberJson;
            return true;
        }

        if (arg.BoolValue is { } flag)
        {
            value = Bag.FromBool(flag);
            json = flag ? "true" : "false";
            return true;
        }

        if (arg.HasNull)
        {
            value = Bag.Null();
            json = "null";
            return true;
        }

        value = Bag.Null();
        json = string.Empty;
        return false;
    }

    private static string EscapeFragment(string value)
    {
        var json = JsonStrings.Serialize(value, GoogleJson.Options);
        return json.Length >= 2 ? json.Substring(1, json.Length - 2) : string.Empty;
    }

    private static List<Segment> ParsePath(string rawPath)
    {
        var segments = new List<Segment>();
        var parts = rawPath.Split('.');
        for (var i = 0; i < parts.Length; i++)
        {
            var part = parts[i];
            if (part.Length == 0)
            {
                continue;
            }

            var bracket = part.IndexOf('[');
            if (bracket < 0)
            {
                segments.Add(Segment.Property(part));
                continue;
            }

            if (bracket > 0)
            {
                segments.Add(Segment.Property(part.Substring(0, bracket)));
            }

            var cursor = bracket;
            while (cursor < part.Length)
            {
                var open = part.IndexOf('[', cursor);
                if (open < 0)
                {
                    break;
                }

                var close = part.IndexOf(']', open + 1);
                if (close < 0)
                {
                    break;
                }

                if (
                    int.TryParse(
                        part.Substring(open + 1, close - open - 1),
                        NumberStyles.None,
                        CultureInfo.InvariantCulture,
                        out var index
                    )
                )
                {
                    segments.Add(Segment.At(index));
                }

                cursor = close + 1;
            }
        }

        return segments;
    }

    private static Bag? Get(Bag root, IReadOnlyList<Segment> segments)
    {
        Bag? current = root;
        for (var i = 0; i < segments.Count; i++)
        {
            if (current == null)
            {
                return null;
            }

            current = current.Child(segments[i]);
        }

        return current;
    }

    // Dotted numeric segments on an existing array are normalized to indexes in place, then every
    // array index on the path must be an existing element or the next one. Arrays are streamed in
    // order, and a sparse index would make Write emit one null per hole, so a tiny response could
    // allocate without bound. A missing or null parent is replaced by a new array, so it starts at 0.
    private static bool NormalizeAndCheckIndexes(Bag root, List<Segment> segments)
    {
        Bag? current = root;
        for (var i = 0; i < segments.Count; i++)
        {
            var segment = segments[i];
            if (
                current is { Kind: BagKind.Array }
                && segment.Name != null
                && TryCanonicalIndex(segment.Name, out var canonical)
            )
            {
                if (canonical < 0)
                {
                    // Canonical array index too large to ever be contiguous.
                    return false;
                }

                segment = Segment.At(canonical);
                segments[i] = segment;
            }

            if (segment.Index is { } index)
            {
                int? length =
                    current == null || current.Kind == BagKind.Null ? 0
                    : current.Kind == BagKind.Array ? current.ItemCount
                    : null;
                if (length is { } known && index > known)
                {
                    return false;
                }
            }

            current = current?.Child(segment);
        }

        return true;
    }

    // Only canonical array-index keys (no sign, no leading zeros, below 2^32 - 1) affect an array's
    // length; every other key stays a string. A canonical index above int.MaxValue yields -1.
    private static bool TryCanonicalIndex(string name, out int index)
    {
        index = 0;
        if (name.Length == 0 || name.Length > 10 || (name.Length > 1 && name[0] == '0'))
        {
            return false;
        }

        long value = 0;
        foreach (var c in name)
        {
            if (c < '0' || c > '9')
            {
                return false;
            }

            value = (value * 10) + (c - '0');
        }

        if (value >= uint.MaxValue)
        {
            return false;
        }

        index = value > int.MaxValue ? -1 : (int)value;
        return true;
    }

    private static void Set(Bag root, IReadOnlyList<Segment> segments, Bag value)
    {
        var current = root;
        for (var i = 0; i < segments.Count - 1; i++)
        {
            current = current.Ensure(segments[i], segments[i + 1].Index != null);
        }

        current.Put(segments[segments.Count - 1], value);
    }

    private static string Write(Bag bag)
    {
        var builder = new StringBuilder();
        bag.Write(builder);
        return builder.ToString();
    }

    private enum BagKind
    {
        Object,
        Array,
        String,
        Number,
        Bool,
        Null,
    }

    private sealed class Bag
    {
        private readonly List<string> _order = new();
        private readonly Dictionary<string, Bag> _props = new(StringComparer.Ordinal);
        private readonly List<Bag?> _items = new();

        public BagKind Kind { get; private set; }

        public string? String { get; set; }

        public string NumberJson { get; private set; } = "0";

        public bool Bool { get; private set; }

        public static Bag Object()
        {
            return new Bag { Kind = BagKind.Object };
        }

        public static Bag Array()
        {
            return new Bag { Kind = BagKind.Array };
        }

        public static Bag FromString(string value)
        {
            return new Bag { Kind = BagKind.String, String = value };
        }

        public static Bag FromNumber(double number)
        {
            string json;
            if (number == Math.Truncate(number) && number <= int.MaxValue && number >= int.MinValue)
            {
                json = ((int)number).ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                json = JsonStrings.Serialize(number, GoogleJson.Options);
            }

            return new Bag { Kind = BagKind.Number, NumberJson = json };
        }

        public static Bag FromBool(bool value)
        {
            return new Bag { Kind = BagKind.Bool, Bool = value };
        }

        public static Bag Null()
        {
            return new Bag { Kind = BagKind.Null };
        }

        public int ItemCount => _items.Count;

        public Bag? Child(Segment segment)
        {
            if (segment.Name != null)
            {
                return _props.TryGetValue(segment.Name, out var child) ? child : null;
            }

            var index = segment.Index ?? -1;
            return index >= 0 && index < _items.Count ? _items[index] : null;
        }

        public Bag Ensure(Segment segment, bool nextIsArray)
        {
            var existing = Child(segment);
            if (
                existing != null
                && (existing.Kind == BagKind.Object || existing.Kind == BagKind.Array)
            )
            {
                return existing;
            }

            var created = nextIsArray ? Array() : Object();
            Put(segment, created);
            return created;
        }

        public void Put(Segment segment, Bag value)
        {
            if (segment.Name != null)
            {
                if (!_props.ContainsKey(segment.Name))
                {
                    _order.Add(segment.Name);
                }

                _props[segment.Name] = value;
                return;
            }

            var index = segment.Index ?? 0;
            while (_items.Count <= index)
            {
                _items.Add(null);
            }

            _items[index] = value;
        }

        public void Write(StringBuilder builder)
        {
            switch (Kind)
            {
                case BagKind.Object:
                    builder.Append('{');
                    for (var i = 0; i < _order.Count; i++)
                    {
                        if (i > 0)
                        {
                            builder.Append(',');
                        }

                        var name = _order[i];
                        builder.Append(JsonStrings.Serialize(name, GoogleJson.Options));
                        builder.Append(':');
                        _props[name].Write(builder);
                    }

                    builder.Append('}');
                    break;
                case BagKind.Array:
                    builder.Append('[');
                    for (var i = 0; i < _items.Count; i++)
                    {
                        if (i > 0)
                        {
                            builder.Append(',');
                        }

                        if (_items[i] == null)
                        {
                            builder.Append("null");
                        }
                        else
                        {
                            _items[i]!.Write(builder);
                        }
                    }

                    builder.Append(']');
                    break;
                case BagKind.String:
                    builder.Append(
                        JsonStrings.Serialize(String ?? string.Empty, GoogleJson.Options)
                    );
                    break;
                case BagKind.Number:
                    builder.Append(NumberJson);
                    break;
                case BagKind.Bool:
                    builder.Append(Bool ? "true" : "false");
                    break;
                default:
                    builder.Append("null");
                    break;
            }
        }
    }

    private sealed class StackEntry
    {
        public StackEntry(string segment, bool isArray)
        {
            Segment = segment;
            IsArray = isArray;
        }

        public string Segment { get; }

        public bool IsArray { get; }

        public int ChildCount { get; set; }
    }

    private readonly struct Segment
    {
        private Segment(string? name, int? index)
        {
            Name = name;
            Index = index;
        }

        public string? Name { get; }

        public int? Index { get; }

        public string Key
        {
            get { return Name ?? (Index?.ToString(CultureInfo.InvariantCulture) ?? string.Empty); }
        }

        public static Segment Property(string name)
        {
            return new Segment(name, null);
        }

        public static Segment At(int index)
        {
            return new Segment(null, index);
        }
    }
}
