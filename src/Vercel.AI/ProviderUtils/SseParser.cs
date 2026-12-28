// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.ProviderUtils;

/// <summary>Reads the <c>data</c> of Server-Sent Events with <see cref="EventSourceParser"/>.</summary>
public static class SseParser
{
    /// <summary>
    /// Yields event data. An event whose data is <c>[DONE]</c> is ignored, as upstream's
    /// <c>parseJsonEventStream</c> does.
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

        await foreach (
            var message in EventSourceParserStream
                .ReadAsync(stream, maxEventSize, cancellationToken)
                .ConfigureAwait(false)
        )
        {
            if (message.Data != "[DONE]")
            {
                yield return message.Data;
            }
        }
    }
}
