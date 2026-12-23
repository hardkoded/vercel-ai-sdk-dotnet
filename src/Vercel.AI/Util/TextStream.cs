// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;

namespace Vercel.AI.Util;

/// <summary>One part of a model text stream.</summary>
public sealed class TextStreamPart
{
    /// <summary>Creates a part.</summary>
    public TextStreamPart(string type, string? id = null, string? text = null, string? delta = null)
    {
        Type = type;
        Id = id;
        Text = text;
        Delta = delta;
    }

    /// <summary>Part kind, such as <c>text-delta</c>.</summary>
    public string Type { get; }

    /// <summary>Part id.</summary>
    public string? Id { get; }

    /// <summary>Text carried by a <c>text-delta</c> part.</summary>
    public string? Text { get; }

    /// <summary>Delta carried by provider stream parts that use <c>delta</c> instead of <c>text</c>.</summary>
    public string? Delta { get; }
}

/// <summary>HTTP response whose body is a UTF-8 text stream.</summary>
public sealed class TextStreamResponse
{
    /// <summary>Creates the response.</summary>
    public TextStreamResponse(
        int status,
        string? statusText,
        HeaderCollection headers,
        ReadableStream<byte[]> body
    )
    {
        Status = status;
        StatusText = statusText;
        Headers = headers;
        Body = body;
    }

    /// <summary>HTTP status. Defaults to 200.</summary>
    public int Status { get; }

    /// <summary>HTTP status text.</summary>
    public string? StatusText { get; }

    /// <summary>Response headers, including the default content type when the caller did not set one.</summary>
    public HeaderCollection Headers { get; }

    /// <summary>UTF-8 encoded body chunks.</summary>
    public ReadableStream<byte[]> Body { get; }
}

/// <summary>Text-stream helpers: keep text deltas, build a response, and write it to a server response.</summary>
public static class TextStreams
{
    /// <summary>
    /// Yields the <c>text-delta</c> text of <paramref name="stream"/>. After a <c>reset-step</c>, a text block that repeats
    /// what was already yielded for its id is not yielded again. A block that differs from it is yielded as new text.
    /// Cancelling the returned stream cancels <paramref name="stream"/>. Maps to <c>toTextStream</c>.
    /// </summary>
    public static ReadableStream<string> ToTextStream(
        ReadableStream<Vercel.AI.TextStreamPart> stream
    )
    {
        return ToTextStream(stream, static (transformer, part, output) =>
            transformer.Transform(part, output)
        );
    }

    /// <summary>
    /// Yields the <c>text-delta</c> text of <paramref name="stream"/>, such as <c>StreamTextResult.Stream()</c>, as
    /// the <c>ReadableStream</c> overload does. Maps to <c>toTextStream</c>.
    /// </summary>
    public static ReadableStream<string> ToTextStream(
        IAsyncEnumerable<Vercel.AI.TextStreamPart> stream
    )
    {
        // An AsyncIterableStream is read through its stream, so a cancel reason reaches it.
        return ToTextStream(
            stream is AsyncIterableStream<Vercel.AI.TextStreamPart> iterable
                ? iterable.Stream
                : ReadableStream<Vercel.AI.TextStreamPart>.From(stream)
        );
    }

    /// <summary>
    /// Yields the <c>text-delta</c> text of <paramref name="stream"/>, as
    /// the overloads for the parts of <c>streamText</c> do, for parts that a caller builds as
    /// <see cref="TextStreamPart"/>.
    /// </summary>
    public static ReadableStream<string> ToTextStream(ReadableStream<TextStreamPart> stream)
    {
        return ToTextStream(stream, static (transformer, part, output) =>
            transformer.Transform(part.Type, part.Id, part.Text, output)
        );
    }

    private static ReadableStream<string> ToTextStream<TPart>(
        ReadableStream<TPart> stream,
        Action<ToTextStreamTransformer, TPart, List<string>> transform
    )
    {
        var reader = stream.GetReader();
        var transformer = new ToTextStreamTransformer();
        return new ReadableStream<string>(
            pull: async delegate(ReadableStreamController<string> controller)
            {
                var chunks = new List<string>();
                while (true)
                {
                    var read = await reader.ReadAsync().ConfigureAwait(false);
                    if (read.Rejected)
                    {
                        controller.Error(read.Reason);
                        return;
                    }

                    if (read.Done)
                    {
                        transformer.Flush(chunks);
                    }
                    else if (read.HasValue)
                    {
                        transform(transformer, read.Value, chunks);
                    }

                    foreach (var chunk in chunks)
                    {
                        controller.Enqueue(chunk);
                    }

                    if (read.Done)
                    {
                        controller.Close();
                        return;
                    }

                    if (chunks.Count > 0)
                    {
                        return;
                    }
                }
            },
            cancel: reason => reader.CancelAsync(reason)
        );
    }

    /// <summary>
    /// Builds a response with <c>content-type: text/plain; charset=utf-8</c> unless already set.
    /// Each string chunk is encoded as its own UTF-8 body chunk.
    /// </summary>
    public static TextStreamResponse CreateTextStreamResponse(
        ReadableStream<string> stream,
        int? status = null,
        string? statusText = null,
        HeaderCollection? headers = null
    )
    {
        var prepared = PrepareHeaders.Apply(
            headers,
            new Dictionary<string, string> { { "content-type", "text/plain; charset=utf-8" } }
        );
        return new TextStreamResponse(status ?? 200, statusText, prepared, Encode(stream));
    }

    /// <summary>Encodes <paramref name="stream"/> as UTF-8 and writes it to <paramref name="response"/>.</summary>
    public static Task PipeTextStreamToResponseAsync(
        ServerResponse response,
        ReadableStream<string> stream,
        int? status = null,
        string? statusText = null,
        HeaderCollection? headers = null
    )
    {
        var prepared = PrepareHeaders.Apply(
            headers,
            new Dictionary<string, string> { { "content-type", "text/plain; charset=utf-8" } }
        );
        return ServerResponseWriter.WriteAsync(
            response,
            Encode(stream),
            status,
            statusText,
            prepared
        );
    }

    private static ReadableStream<byte[]> Encode(ReadableStream<string> stream)
    {
        var reader = stream.GetReader();
        return new ReadableStream<byte[]>(
            pull: async delegate(ReadableStreamController<byte[]> controller)
            {
                var read = await reader.ReadAsync().ConfigureAwait(false);
                if (read.Rejected)
                {
                    controller.Error(read.Reason);
                    return;
                }

                if (read.Done)
                {
                    controller.Close();
                    return;
                }

                controller.Enqueue(
                    Encoding.UTF8.GetBytes(read.HasValue ? read.Value : string.Empty)
                );
            },
            cancel: reason => reader.CancelAsync(reason)
        );
    }
}

// The transform of upstream's toTextStream. It is a class of its own because TextStreams.ToTextStream and
// StreamTextResult.TextStream read different part types and share it.
internal sealed class ToTextStreamTransformer
{
    private readonly Dictionary<string, TextDigest> _emittedDigests = new(StringComparer.Ordinal);
    private readonly Dictionary<string, PendingReplay> _pendingReplays = new(
        StringComparer.Ordinal
    );
    private Dictionary<string, TextDigest> _replayTargets = new(StringComparer.Ordinal);
    private int _pendingOrder;

    public void Transform(Vercel.AI.TextStreamPart part, List<string> output)
    {
        var (id, text) = part switch
        {
            TextDeltaPart delta => (delta.Id, delta.Text),
            TextEndPart end => (end.Id, null),
            _ => ((string?)null, (string?)null),
        };
        Transform(part.Type, id, text, output);
    }

    public void Transform(string type, string? id, string? text, List<string> output)
    {
        id ??= string.Empty;
        text ??= string.Empty;
        switch (type)
        {
            case "start-step":
            case "finish-step":
                Flush(output);
                _emittedDigests.Clear();
                _replayTargets.Clear();
                return;
            case "reset-step":
                _replayTargets = new(_emittedDigests, StringComparer.Ordinal);
                _emittedDigests.Clear();
                _pendingReplays.Clear();
                return;
            case "text-end":
                FlushPending(id, output);
                return;
            case "text-delta":
                TransformTextDelta(id, text, output);
                return;
        }
    }

    public void Flush(List<string> output)
    {
        // The pending replays are flushed in the order they started, as a JavaScript Map iterates.
        foreach (
            var id in _pendingReplays
                .OrderBy(pair => pair.Value.Order)
                .Select(pair => pair.Key)
                .ToArray()
        )
        {
            FlushPending(id, output);
        }
    }

    private void TransformTextDelta(string id, string text, List<string> output)
    {
        if (!_replayTargets.TryGetValue(id, out var target))
        {
            if (!_emittedDigests.TryGetValue(id, out var digest))
            {
                digest = new TextDigest();
                _emittedDigests[id] = digest;
            }

            digest.Update(text);
            output.Add(text);
            return;
        }

        if (!_pendingReplays.TryGetValue(id, out var pending))
        {
            pending = new PendingReplay(_pendingOrder++);
            _pendingReplays[id] = pending;
        }

        pending.Chunks.Add(text);
        pending.Digest.Update(text);

        if (pending.Digest.Length < target.Length)
        {
            return;
        }

        if (pending.Digest.Matches(target))
        {
            _pendingReplays.Remove(id);
            _replayTargets.Remove(id);
            _emittedDigests[id] = pending.Digest;
            return;
        }

        FlushPending(id, output);
    }

    private void FlushPending(string id, List<string> output)
    {
        if (!_pendingReplays.TryGetValue(id, out var pending))
        {
            return;
        }

        _pendingReplays.Remove(id);
        _replayTargets.Remove(id);
        _emittedDigests[id] = pending.Digest;
        output.AddRange(pending.Chunks);
    }

    // The length and two hashes of the text of a block, so the text itself is not kept.
    private sealed class TextDigest
    {
        private uint _h1 = 0x811c9dc5;
        private uint _h2 = 0x9e3779b9;

        public int Length { get; private set; }

        public void Update(string text)
        {
            foreach (var code in text)
            {
                _h1 = unchecked((_h1 ^ code) * 0x01000193);
                _h2 = unchecked((_h2 ^ code) * 0x85ebca6b);
            }

            Length += text.Length;
        }

        public bool Matches(TextDigest other) =>
            Length == other.Length && _h1 == other._h1 && _h2 == other._h2;
    }

    private sealed class PendingReplay(int order)
    {
        public int Order { get; } = order;

        public List<string> Chunks { get; } = [];

        public TextDigest Digest { get; } = new();
    }
}
