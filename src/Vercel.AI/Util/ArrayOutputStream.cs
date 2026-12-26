// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Util;

/// <summary>
/// Maps to <c>ArrayOutputSnapshot</c>. The parser only appends to its elements. Capturing the length keeps each published prefix
/// stable without retaining a copy for every replay event.
/// </summary>
internal sealed class ArrayOutputSnapshot
{
    // Maps to the 'fallback' result. The caller continues with the stateless partial parser.
    public static readonly ArrayOutputSnapshot Fallback = new(
        new ArrayOutputElements(),
        0,
        null,
        false
    );

    private readonly int? _previousCount;
    private readonly bool _done;

    public ArrayOutputSnapshot(
        ArrayOutputElements elements,
        int length,
        int? previousCount,
        bool done
    )
    {
        Elements = elements;
        Length = length;
        _previousCount = previousCount;
        _done = done;
    }

    /// <summary>The append-only elements shared by every snapshot of one parser. Read only the first <see cref="Length"/>.</summary>
    public ArrayOutputElements Elements { get; }

    public int Length { get; }

    /// <summary>A fresh copy of the elements published by this snapshot.</summary>
    public IReadOnlyList<JsonElement> Partial => Elements.Prefix(Length);

    /// <summary>The <see cref="Partial"/> elements as a JSON array.</summary>
    public JsonElement PartialElement => JsonStrings.SerializeToElement(Partial);

    // Only streamObject needs a JSON delta. streamText already has the raw text.
    public string TextDelta
    {
        get
        {
            var start = _previousCount ?? 0;
            var delta = new StringBuilder();
            if (_previousCount == null)
            {
                delta.Append('[');
            }
            else if (start > 0)
            {
                delta.Append(',');
            }

            for (var index = start; index < Length; index++)
            {
                if (index > start)
                {
                    delta.Append(',');
                }

                delta.Append(JsonStrings.Serialize(Elements[index]));
            }

            if (_done)
            {
                delta.Append(']');
            }

            return delta.ToString();
        }
    }
}

/// <summary>
/// The append-only storage behind <see cref="ArrayOutputSnapshot"/>. A growth copies into a new array, so a reader that holds an
/// older array still sees every element that was published before it read.
/// </summary>
internal sealed class ArrayOutputElements
{
    private JsonElement[] _items = new JsonElement[4];
    private int _count;
    private int _prefixCopies;

    public int Count => Volatile.Read(ref _count);

    public JsonElement this[int index] => Volatile.Read(ref _items)[index];

    public void Add(JsonElement value)
    {
        var items = _items;
        if (_count == items.Length)
        {
            var grown = new JsonElement[items.Length * 2];
            Array.Copy(items, grown, _count);
            items = grown;
        }

        items[_count] = value;
        Volatile.Write(ref _items, items);
        Volatile.Write(ref _count, _count + 1);
    }

    // .NET-only test seam in place of vi.spyOn(ArrayOutputSnapshot.prototype, 'partial', 'get'): how many prefixes were copied.
    internal int PrefixCopies => Volatile.Read(ref _prefixCopies);

    public JsonElement[] Prefix(int length)
    {
        Interlocked.Increment(ref _prefixCopies);
        var result = new JsonElement[length];
        Array.Copy(Volatile.Read(ref _items), result, length);
        return result;
    }
}

/// <summary>Maps to <c>ArrayOutputStreamParser</c>. Returns null for undefined, and <see cref="ArrayOutputSnapshot.Fallback"/> for 'fallback'.</summary>
internal delegate ArrayOutputSnapshot? ArrayOutputStreamParser(string textDelta);

internal static class ArrayOutputStream
{
    // Maps to arrayRetryStarts. Retry boundaries are internal. The next part is marked, so each element stream (including
    // late readers) can restart its own counter.
    internal static readonly System.Runtime.CompilerServices.ConditionalWeakTable<
        object,
        object
    > ArrayRetryStarts = new();

    private static readonly Regex PrefixPattern = new(
        "^\\s*\\{\\s*\"elements\"\\s*:\\s*\\[\\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    // Maps to createArrayStreamParser. The parser state belongs to a stream, not to the reusable output specification.
    internal static ArrayOutputStreamParser? CreateArrayStreamParser(OutputSpec output)
    {
        return output.CreateArrayStreamParser();
    }

    // Maps to createArrayOutputStreamParser.
    internal static ArrayOutputStreamParser CreateArrayOutputStreamParser(
        JsonNode schema,
        bool skipInvalidElements
    )
    {
        return CreateArrayOutputStreamParser(
            element => ProviderUtils.JsonParsing.SafeValidateTypes(element, schema),
            skipInvalidElements
        );
    }

    /// <summary>
    /// Scan only new text and parse/validate each delimited element once. Keep the last element pending until another starts
    /// or the enclosing object closes, matching the partial JSON parser's treatment of an incomplete response.
    /// Nonstandard envelopes and malformed JSON use the existing partial parser.
    /// </summary>
    internal static ArrayOutputStreamParser CreateArrayOutputStreamParser(
        Func<JsonElement, ProviderUtils.JsonParseResult> validate,
        bool skipInvalidElements
    )
    {
        var phase = Phase.Prefix;
        var prefix = new StringBuilder();
        var elementText = new StringBuilder();
        var depth = 0;
        var inString = false;
        var escaped = false;
        var afterComma = false;
        JsonElement? pending = null;
        var elements = new ArrayOutputElements();
        int? publishedCount = null;

        bool FinishElement()
        {
            var parsed = ProviderUtils.JsonParsing.SafeParse(elementText.ToString());
            if (!parsed.Success)
            {
                return false;
            }

            var validated = validate(parsed.Value!.Value);
            if (validated.Success)
            {
                pending = validated.Value;
            }
            else if (!skipInvalidElements)
            {
                return false;
            }

            elementText.Clear();
            return true;
        }

        void PublishPending()
        {
            if (pending != null)
            {
                elements.Add(pending.Value);
                pending = null;
            }
        }

        return textDelta =>
        {
            foreach (var character in textDelta)
            {
                if (phase == Phase.Prefix)
                {
                    prefix.Append(character);
                    if (character == '[')
                    {
                        // Bound prefix scanning; other valid object shapes retain their
                        // existing behavior through the stateless parser.
                        if (!PrefixPattern.IsMatch(prefix.ToString()))
                        {
                            return ArrayOutputSnapshot.Fallback;
                        }

                        phase = Phase.Elements;
                    }
                    else if (prefix.Length > 256)
                    {
                        return ArrayOutputSnapshot.Fallback;
                    }

                    continue;
                }

                if (phase is Phase.Suffix or Phase.Done)
                {
                    if (char.IsWhiteSpace(character))
                    {
                        continue;
                    }

                    if (phase == Phase.Suffix && character == '}')
                    {
                        PublishPending();
                        phase = Phase.Done;
                        continue;
                    }

                    return ArrayOutputSnapshot.Fallback;
                }

                if (!inString && depth == 0 && (character == ',' || character == ']'))
                {
                    if (elementText.Length > 0)
                    {
                        if (!FinishElement())
                        {
                            return ArrayOutputSnapshot.Fallback;
                        }
                    }
                    else if (character == ',' || afterComma)
                    {
                        return ArrayOutputSnapshot.Fallback;
                    }

                    afterComma = character == ',';
                    if (character == ']')
                    {
                        phase = Phase.Suffix;
                    }

                    continue;
                }

                if (elementText.Length == 0)
                {
                    if (char.IsWhiteSpace(character))
                    {
                        continue;
                    }

                    PublishPending();
                    afterComma = false;
                }

                elementText.Append(character);

                if (inString)
                {
                    if (escaped)
                    {
                        escaped = false;
                    }
                    else if (character == '\\')
                    {
                        escaped = true;
                    }
                    else if (character == '"')
                    {
                        inString = false;
                    }
                }
                else if (character == '"')
                {
                    inString = true;
                }
                else if (character is '{' or '[')
                {
                    depth++;
                }
                else if (character is '}' or ']')
                {
                    depth--;
                }
            }

            if (phase == Phase.Prefix || publishedCount == elements.Count)
            {
                return null;
            }

            var snapshot = new ArrayOutputSnapshot(
                elements,
                elements.Count,
                publishedCount,
                phase == Phase.Done
            );
            publishedCount = elements.Count;
            return snapshot;
        };
    }

    private enum Phase
    {
        Prefix,
        Elements,
        Suffix,
        Done,
    }
}
