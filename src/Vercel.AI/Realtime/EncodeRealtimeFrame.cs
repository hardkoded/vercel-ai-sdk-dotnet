// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI;

/// <summary>
/// The payload of a realtime WebSocket frame and its exact size on the wire. Maps to <c>EncodedRealtimeFrame</c>.
/// Exactly one of <see cref="Text"/>, <see cref="Bytes"/> and <see cref="Blob"/> is set.
/// </summary>
public sealed class EncodedRealtimeFrame
{
    internal EncodedRealtimeFrame(
        string? text,
        ArraySegment<byte>? bytes,
        RealtimeBlob? blob,
        long byteLength
    )
    {
        Text = text;
        Bytes = bytes;
        Blob = blob;
        ByteLength = byteLength;
    }

    /// <summary>The text payload.</summary>
    public string? Text { get; }

    /// <summary>The binary payload, a view over the array that may start past its first byte.</summary>
    public ArraySegment<byte>? Bytes { get; }

    /// <summary>The blob payload.</summary>
    public RealtimeBlob? Blob { get; }

    /// <summary>The size in bytes of the payload handed to the socket. Maps to <c>byteLength</c>.</summary>
    public long ByteLength { get; }
}

/// <summary>Wire budgets and frame encoding of the live continuous transports. Maps to <c>encode-realtime-frame.ts</c>.</summary>
public static class EncodeRealtimeFrame
{
    /// <summary>The largest frame in bytes. Maps to <c>REALTIME_MAX_FRAME_BYTES</c>.</summary>
    public const int MaxFrameBytes = 128 * 1024;

    /// <summary>The largest backlog of unsent bytes. Maps to <c>REALTIME_MAX_BUFFERED_BYTES</c>.</summary>
    public const int MaxBufferedBytes = 128 * 1024;

    /// <summary>
    /// Serializes once, measuring the exact payload passed to the socket. A <see cref="JsonValue"/> that wraps a
    /// <c>byte[]</c>, an <c>ArraySegment&lt;byte&gt;</c> or a <see cref="RealtimeBlob"/> is binary, and one that wraps
    /// a string is sent as it is. Anything else is sent as its JSON. Maps to <c>encodeRealtimeFrame</c>.
    /// </summary>
    public static EncodedRealtimeFrame Encode(JsonNode? value)
    {
        if (value is JsonValue jsonValue)
        {
            if (jsonValue.TryGetValue<byte[]>(out var array))
            {
                return new EncodedRealtimeFrame(
                    null,
                    new ArraySegment<byte>(array),
                    null,
                    array.Length
                );
            }

            if (jsonValue.TryGetValue<ArraySegment<byte>>(out var segment))
            {
                return new EncodedRealtimeFrame(null, segment, null, segment.Count);
            }

            if (jsonValue.TryGetValue<RealtimeBlob>(out var blob))
            {
                return new EncodedRealtimeFrame(null, null, blob, blob.Size);
            }

            if (jsonValue.TryGetValue<string>(out var text))
            {
                return Text(text);
            }
        }

        return Text(value == null ? "null" : value.StringifyJson());
    }

    /// <summary>Throws when the frame exceeds the frame limit or would overflow the send buffer. Maps to <c>assertRealtimeFrameBudget</c>.</summary>
    public static void AssertRealtimeFrameBudget(EncodedRealtimeFrame frame, long bufferedAmount)
    {
        if (frame == null)
        {
            throw new ArgumentNullException(nameof(frame));
        }

        if (frame.ByteLength > MaxFrameBytes)
        {
            throw new InvalidOperationException(
                $"Realtime frame exceeds the {MaxFrameBytes}-byte limit; reduce the event payload"
            );
        }

        if (bufferedAmount + frame.ByteLength > MaxBufferedBytes)
        {
            throw new InvalidOperationException(
                $"Realtime send buffer is full ({MaxBufferedBytes}-byte limit); wait before retrying"
            );
        }
    }

    private static EncodedRealtimeFrame Text(string text) =>
        new(text, null, null, Encoding.UTF8.GetByteCount(text));
}
