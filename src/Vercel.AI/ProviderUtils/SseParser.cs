// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;

namespace Vercel.AI.ProviderUtils;

/// <summary>Reads the <c>data</c> of Server-Sent Events with <see cref="EventSourceParser"/>.</summary>
public static class SseParser
{
    /// <summary>
    /// Yields event data. An event whose data is <c>[DONE]</c> ends the stream.
    /// Multi-line data fields are joined with newlines.
    /// As upstream does, an event that no blank line ends before the stream does is dropped.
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
        var parser = new EventSourceParser(maxEventSize);
        var events = new Queue<EventSourceMessage>();
        var chunk = new char[4096];
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var count = await CancellableReads
                .ReadAsync(reader, chunk, cancellationToken)
                .ConfigureAwait(false);
            if (count == 0)
            {
                yield break;
            }

            parser.Feed(new string(chunk, 0, count), events.Enqueue);
            while (events.Count > 0)
            {
                var data = events.Dequeue().Data;
                if (data == "[DONE]")
                {
                    yield break;
                }

                yield return data;
            }
        }
    }
}
