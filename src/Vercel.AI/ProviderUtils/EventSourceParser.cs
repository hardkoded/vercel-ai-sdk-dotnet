// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text;

namespace Vercel.AI.ProviderUtils;

/// <summary>One Server-Sent Event. Field names are compared without case folding.</summary>
public sealed class EventSourceMessage
{
    /// <summary>Creates a message.</summary>
    public EventSourceMessage(string data, string? eventType, string? id)
    {
        Data = data ?? string.Empty;
        Event = string.IsNullOrEmpty(eventType) ? null : eventType;
        Id = id;
    }

    /// <summary>Joined <c>data</c> fields.</summary>
    public string Data { get; }

    /// <summary>Event type. Null when the stream did not set one.</summary>
    public string? Event { get; }

    /// <summary>Event id. Null when the stream did not set one.</summary>
    public string? Id { get; }
}

/// <summary>
/// Error of the event source parser. Maps to <c>ParseError</c> of <c>eventsource-parser</c>.
/// </summary>
public sealed class ParseError : Exception
{
    /// <summary>The <see cref="Type"/> of an event that is larger than the maximum buffer size.</summary>
    public const string MaxBufferSizeExceeded = "max-buffer-size-exceeded";

    /// <summary>Creates an error.</summary>
    public ParseError(string message, string type)
        : base(message)
    {
        Type = type;
    }

    /// <summary>Error type, for example <c>max-buffer-size-exceeded</c>.</summary>
    public string Type { get; }
}

/// <summary>
/// Incremental Server-Sent Events parser. A UTF-8 BOM is ignored at the start of the
/// stream. A line that ends in a trailing carriage return, which can be half of a
/// <c>\r\n</c> line ending, is held until a later chunk has a line break.
/// <c>[DONE]</c> is ordinary data.
/// </summary>
public sealed class EventSourceParser
{
    private static readonly char[] LineBreaks = ['\r', '\n'];

    private readonly StringBuilder _pending = new StringBuilder();
    private readonly StringBuilder _data = new StringBuilder();
    private bool _firstChunk = true;
    private bool _terminated;
    private int _dataLines;
    private string? _id;
    private string? _eventType;
    private readonly int? _maxBufferSize;

    /// <summary>Creates a parser.</summary>
    /// <param name="maxBufferSize">
    /// Maximum number of characters buffered for one event (the <c>maxBufferSize</c> option of
    /// <c>eventsource-parser</c>). <see cref="Feed"/> throws a <see cref="ParseError"/> of type
    /// <c>max-buffer-size-exceeded</c> when it is exceeded, and every later call throws until
    /// <see cref="Reset"/>. Null means no limit.
    /// </param>
    public EventSourceParser(int? maxBufferSize = null)
    {
        _maxBufferSize = maxBufferSize;
    }

    /// <summary>
    /// Feeds the next text chunk. Callbacks run for events completed by this chunk. The maximum
    /// buffer size is checked after each line, so the callbacks of earlier events in the chunk
    /// run before a <see cref="ParseError"/> is thrown. As in <c>eventsource-parser</c>, a single
    /// <c>data:</c> line that a blank line follows, in text without a carriage return, is not checked.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The parser exceeded its maximum buffer size and was not reset.
    /// </exception>
    public void Feed(
        string? chunk,
        Action<EventSourceMessage> onEvent,
        Action<int>? onRetry = null,
        Action<string>? onComment = null,
        Action<string>? onError = null
    )
    {
        if (onEvent is null)
        {
            throw new ArgumentNullException(nameof(onEvent));
        }

        if (_terminated)
        {
            throw new InvalidOperationException(
                "Cannot feed parser: it was terminated after exceeding the configured max buffer size. "
                    + "Call `reset()` to resume parsing."
            );
        }

        if (string.IsNullOrEmpty(chunk))
        {
            return;
        }

        if (_firstChunk)
        {
            _firstChunk = false;
            chunk = StripBom(chunk!);
            if (chunk.Length == 0)
            {
                return;
            }
        }

        // A chunk without a line break is buffered without copying the pending text. A line that
        // the pending text ends with a carriage return waits too, as in `eventsource-parser`.
        if (chunk!.IndexOfAny(LineBreaks) < 0)
        {
            _pending.Append(chunk);
            CheckBufferSize(_pending.Length);
            return;
        }

        _pending.Append(chunk);
        var text = _pending.ToString();
        var hasCarriageReturn = text.IndexOf('\r') >= 0;
        var index = 0;
        while (index < text.Length)
        {
            var lineEnd = NextLineEnd(text, index);
            if (lineEnd < 0)
            {
                break;
            }

            if (lineEnd == text.Length - 1 && text[lineEnd] == '\r')
            {
                break;
            }

            // A first `data:` line that a blank line follows is dispatched without a check.
            var isSingleDataLine =
                !hasCarriageReturn
                && _dataLines == 0
                && lineEnd + 1 < text.Length
                && text[lineEnd + 1] == '\n'
                && string.CompareOrdinal(text, index, "data:", 0, 5) == 0;

            ParseLine(text, index, lineEnd, onEvent, onRetry, onComment, onError);
            if (!isSingleDataLine)
            {
                // The lines still to parse are not buffered data.
                CheckBufferSize(pendingLength: 0);
            }

            index = lineEnd + 1;
            if (
                lineEnd < text.Length
                && text[lineEnd] == '\r'
                && index < text.Length
                && text[index] == '\n'
            )
            {
                index++;
            }
        }

        _pending.Clear();
        if (index < text.Length)
        {
            _pending.Append(text, index, text.Length - index);
        }

        CheckBufferSize(_pending.Length);
    }

    /// <summary>
    /// Clears parser state. When <paramref name="consume"/> is true, an incomplete
    /// line is parsed first. That can report <c>retry</c>, comments, and errors.
    /// It does not dispatch a data event.
    /// </summary>
    public void Reset(
        bool consume = false,
        Action<int>? onRetry = null,
        Action<string>? onComment = null,
        Action<string>? onError = null
    )
    {
        if (consume && _pending.Length > 0)
        {
            var line = _pending.ToString();
            ParseLine(line, 0, line.Length, _ => { }, onRetry, onComment, onError);
        }

        _pending.Clear();
        _data.Clear();
        _dataLines = 0;
        _id = null;
        _eventType = null;
        _firstChunk = true;
        _terminated = false;
    }

    private void CheckBufferSize(int pendingLength)
    {
        if (_maxBufferSize is int max && (long)pendingLength + _data.Length > max)
        {
            _terminated = true;
            _pending.Clear();
            _data.Clear();
            _dataLines = 0;
            _id = null;
            _eventType = null;
            throw new ParseError(
                "Buffered data exceeded max buffer size of "
                    + max.ToString(CultureInfo.InvariantCulture)
                    + " characters",
                ParseError.MaxBufferSizeExceeded
            );
        }
    }

    private void ParseLine(
        string text,
        int start,
        int end,
        Action<EventSourceMessage> onEvent,
        Action<int>? onRetry,
        Action<string>? onComment,
        Action<string>? onError
    )
    {
        if (start == end)
        {
            Dispatch(onEvent);
            return;
        }

        if (text[start] == ':')
        {
            if (onComment != null)
            {
                var commentStart = start + 1;
                if (commentStart < end && text[commentStart] == ' ')
                {
                    commentStart++;
                }

                onComment(text.Substring(commentStart, end - commentStart));
            }

            return;
        }

        var separator = IndexOfColon(text, start, end);
        string field;
        string value;
        if (separator < 0)
        {
            field = text.Substring(start, end - start);
            value = string.Empty;
        }
        else
        {
            field = text.Substring(start, separator - start);
            var valueStart = separator + 1;
            if (valueStart < end && text[valueStart] == ' ')
            {
                valueStart++;
            }

            value = valueStart >= end ? string.Empty : text.Substring(valueStart, end - valueStart);
        }

        switch (field)
        {
            case "data":
                if (_dataLines > 0)
                {
                    _data.Append('\n');
                }

                _data.Append(value);
                _dataLines++;
                break;
            case "event":
                _eventType = value.Length == 0 ? null : value;
                break;
            case "id":
                _id = value.IndexOf('\0') >= 0 ? null : value;
                break;
            case "retry":
                if (
                    IsDigits(value)
                    && int.TryParse(
                        value,
                        NumberStyles.None,
                        CultureInfo.InvariantCulture,
                        out var retry
                    )
                )
                {
                    if (onRetry != null)
                    {
                        onRetry(retry);
                    }
                }
                else if (onError != null)
                {
                    onError("Invalid `retry` value: \"" + value + "\"");
                }

                break;
            default:
                if (onError != null)
                {
                    var shown = field.Length > 20 ? field.Substring(0, 20) + "…" : field;
                    onError("Unknown field \"" + shown + "\"");
                }

                break;
        }
    }

    private void Dispatch(Action<EventSourceMessage> onEvent)
    {
        if (_dataLines > 0)
        {
            onEvent(new EventSourceMessage(_data.ToString(), _eventType, _id));
        }

        _id = null;
        _eventType = null;
        _data.Clear();
        _dataLines = 0;
    }

    private static int NextLineEnd(string text, int start)
    {
        var carriage = text.IndexOf('\r', start);
        var line = text.IndexOf('\n', start);
        if (carriage < 0)
        {
            return line;
        }

        if (line < 0)
        {
            return carriage;
        }

        return carriage < line ? carriage : line;
    }

    private static int IndexOfColon(string text, int start, int end)
    {
        for (var index = start; index < end; index++)
        {
            if (text[index] == ':')
            {
                return index;
            }
        }

        return -1;
    }

    private static bool IsDigits(string value)
    {
        if (value.Length == 0)
        {
            return false;
        }

        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];
            if (character < '0' || character > '9')
            {
                return false;
            }
        }

        return true;
    }

    private static string StripBom(string chunk)
    {
        if (chunk[0] == '\uFEFF')
        {
            return chunk.Substring(1);
        }

        if (
            chunk.Length >= 3
            && chunk[0] == '\u00EF'
            && chunk[1] == '\u00BB'
            && chunk[2] == '\u00BF'
        )
        {
            return chunk.Substring(3);
        }

        return chunk;
    }
}

/// <summary>
/// Reads the events of a response body. Maps to piping the body through <c>TextDecoderStream</c> and
/// <c>EventSourceParserStream</c> of <c>eventsource-parser</c>.
/// </summary>
internal static class EventSourceParserStream
{
    internal static async IAsyncEnumerable<EventSourceMessage> ReadAsync(
        Stream stream,
        int? maxBufferSize = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        var parser = new EventSourceParser(maxBufferSize);
        var events = new Queue<EventSourceMessage>();
        // Not a StreamReader: it waits for more bytes after a read that fills its buffer,
        // which holds back the last event of a stream that stays open.
        var decoder = Encoding.UTF8.GetDecoder();
        var bytes = new byte[4096];
        var chars = new char[Encoding.UTF8.GetMaxCharCount(bytes.Length)];
        ExceptionDispatchInfo? failure = null;
        while (true)
        {
            // A cancelled token still reaches the next read, so that the stream sees the cancel,
            // as it sees `reader.cancel()` upstream.
            var count = await CancellableReads
                .ReadAsync(stream, bytes, cancellationToken)
                .ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            if (count == 0)
            {
                yield break;
            }

            var length = decoder.GetChars(bytes, 0, count, chars, 0);
            try
            {
                parser.Feed(new string(chars, 0, length), events.Enqueue);
            }
            catch (ParseError error)
            {
                failure = ExceptionDispatchInfo.Capture(error);
            }

            if (failure != null)
            {
                // Upstream's stream hands the first event of the chunk to the waiting reader
                // before the error discards the rest of its queue.
                if (events.Count > 0)
                {
                    yield return events.Dequeue();
                }

                failure.Throw();
            }

            while (events.Count > 0)
            {
                yield return events.Dequeue();
            }
        }
    }
}
