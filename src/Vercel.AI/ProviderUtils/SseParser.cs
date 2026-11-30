// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;

namespace Vercel.AI.ProviderUtils;

/// <summary>Reads Server-Sent Events <c>data:</c> lines.</summary>
public static class SseParser
{
    /// <summary>
    /// Yields event data. A <c>data: [DONE]</c> line ends the stream.
    /// Multi-line data fields are joined with newlines.
    /// An event larger than <paramref name="maxEventSize"/> characters fails the stream with a
    /// <see cref="ParseError"/> of type <c>max-buffer-size-exceeded</c>.
    /// </summary>
    public static async IAsyncEnumerable<string> ReadDataAsync(
        Stream stream,
        [System.Runtime.CompilerServices.EnumeratorCancellation]
            CancellationToken cancellationToken = default,
        int maxEventSize = JsonStreams.DefaultMaxEventSize
    )
    {
        if (stream is null)
        {
            throw new ArgumentNullException(nameof(stream));
        }

        using var reader = new StreamReader(
            stream,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            bufferSize: 1024,
            leaveOpen: true
        );
        var data = new StringBuilder();
        var line = new StringBuilder();
        var chunk = new char[4096];
        var skipLineFeed = false;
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

            for (var index = 0; index < count; index++)
            {
                var character = chunk[index];
                if (skipLineFeed)
                {
                    skipLineFeed = false;
                    if (character == '\n')
                    {
                        continue;
                    }
                }

                if (character == '\r' || character == '\n')
                {
                    skipLineFeed = character == '\r';
                    var payload = ProcessLine(line, data);
                    line.Clear();
                    if (payload != null)
                    {
                        if (payload == "[DONE]")
                        {
                            yield break;
                        }

                        yield return payload;
                    }

                    continue;
                }

                line.Append(character);
                if ((long)line.Length + data.Length > maxEventSize)
                {
                    throw TooLarge(maxEventSize);
                }
            }
        }

        var last = ProcessLine(line, data);
        if (last != null && last != "[DONE]")
        {
            yield return last;
        }
        else if (last == null && data.Length > 0 && data.ToString() != "[DONE]")
        {
            yield return data.ToString();
        }
    }

    // Returns the event data when the line is the blank line that ends an event.
    private static string? ProcessLine(StringBuilder line, StringBuilder data)
    {
        if (line.Length == 0)
        {
            if (data.Length > 0)
            {
                var payload = data.ToString();
                data.Clear();
                return payload;
            }

            return null;
        }

        var text = line.ToString();
        if (StartsWithOrdinal(text, "data:"))
        {
            var value = text.Length > 5 && text[5] == ' ' ? text.Substring(6) : text.Substring(5);
            if (data.Length > 0)
            {
                data.Append('\n');
            }

            data.Append(value);
        }

        return null;
    }

    private static ParseError TooLarge(int maxEventSize)
    {
        return new ParseError(
            "Buffered data exceeded max buffer size of "
                + maxEventSize.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + " characters",
            ParseError.MaxBufferSizeExceeded
        );
    }

    private static bool StartsWithOrdinal(string value, string prefix)
    {
        return value.Length >= prefix.Length
            && string.CompareOrdinal(value, 0, prefix, 0, prefix.Length) == 0;
    }
}
