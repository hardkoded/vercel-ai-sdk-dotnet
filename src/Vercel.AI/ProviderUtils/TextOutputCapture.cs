// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.Util;

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// Keeps a prefix of a text stream while counting all UTF-16 code units, like <c>String.Length</c>.
/// Appending more output does not retain the discarded text. Maps to <c>createTextOutputCapture</c>.
/// </summary>
public sealed class TextOutputCapture
{
    private const long MaxSafeInteger = 9007199254740991;

    private readonly long _maxLength;
    private readonly StringBuilder _text = new();
    private long _length;

    /// <summary>Creates a capture that keeps at most <paramref name="maxLength"/> code units. Maps to <c>createTextOutputCapture({ maxLength })</c>.</summary>
    /// <exception cref="InvalidArgumentError"><paramref name="maxLength"/> is not a positive safe integer.</exception>
    public TextOutputCapture(long maxLength)
    {
        if (maxLength < 1 || maxLength > MaxSafeInteger)
        {
            throw new InvalidArgumentError(
                "maxOutputLength",
                maxLength,
                "Must be a positive safe integer."
            );
        }

        _maxLength = maxLength;
    }

    /// <summary>The retained prefix. Maps to <c>text</c>.</summary>
    public string Text => _text.ToString();

    /// <summary>The count of all appended UTF-16 code units, including the discarded ones. Maps to <c>length</c>.</summary>
    public long Length => _length;

    /// <summary>Appends <paramref name="chunk"/>. Maps to <c>append</c>.</summary>
    public void Append(string chunk)
    {
        if (chunk is null)
        {
            throw new ArgumentNullException(nameof(chunk));
        }

        _length += chunk.Length;
        var remaining = _maxLength - _text.Length;
        if (remaining > 0)
        {
            // StringBuilder copies the code units, so the retained text never keeps the chunk alive.
            _text.Append(chunk, 0, (int)Math.Min(remaining, chunk.Length));
        }
    }
}
