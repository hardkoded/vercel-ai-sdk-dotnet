// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Channels;
using Vercel.AI.Ui;

namespace Vercel.AI.Tests.Upstream.Chat;

/// <summary>Maps <c>TestChatState</c> of <c>chat.test.ts</c>.</summary>
internal class TestChatState : IChatState
{
    private Exception? _currentError;

    public TestChatState(IReadOnlyList<UIMessage>? initialMessages = null)
    {
        Messages = initialMessages ?? [];
        History.Add(Clone(Messages));
    }

    public List<IReadOnlyList<UIMessage>> History { get; } = [];

    public List<Exception?> ErrorHistory { get; } = [];

    public ChatStatus Status { get; set; } = ChatStatus.Ready;

    public IReadOnlyList<UIMessage> Messages { get; set; }

    public Exception? Error
    {
        get => _currentError;
        set
        {
            _currentError = value;
            ErrorHistory.Add(value);
        }
    }

    public virtual void PushMessage(UIMessage message)
    {
        Messages = [.. Messages, message];
        History.Add(Clone(Messages));
    }

    public virtual void PopMessage()
    {
        Messages = Messages.Take(Messages.Count - 1).ToList();
        History.Add(Clone(Messages));
    }

    public virtual void ReplaceMessage(int index, UIMessage message)
    {
        Messages = [.. Messages.Take(index), message, .. Messages.Skip(index + 1)];
        History.Add(Clone(Messages));
    }

    public virtual UIMessage Snapshot(UIMessage message) => message;

    protected static IReadOnlyList<UIMessage> Clone(IReadOnlyList<UIMessage> messages) =>
        [.. messages.Select(m => UIMessageJson.FromJson(UIMessageJson.ToJson(m)))];
}

/// <summary>Maps <c>SnapshottingTestChatState</c>.</summary>
internal sealed class SnapshottingTestChatState : TestChatState
{
    public override void ReplaceMessage(int index, UIMessage message)
    {
        Messages = [.. Messages.Take(index), Snapshot(message), .. Messages.Skip(index + 1)];
        History.Add(Clone(Messages));
    }

    public override UIMessage Snapshot(UIMessage message) =>
        UIMessageJson.FromJson(UIMessageJson.ToJson(message));
}

/// <summary>A state that keeps the queued messages itself, as a UI framework state does.</summary>
internal sealed class QueuedTestChatState : TestChatState, IQueuedMessagesChatState
{
    public IReadOnlyList<UIMessage> ExperimentalQueuedMessages { get; set; } = [];
}

/// <summary>Maps <c>TestChat</c>.</summary>
internal sealed class TestChat : AbstractChat
{
    public TestChat(ChatInit init, TestChatState? state = null)
        : base(init, state ?? new TestChatState(init.Messages ?? [])) { }

    public IReadOnlyList<IReadOnlyList<UIMessage>> History => ((TestChatState)State).History;

    public IReadOnlyList<Exception?> ErrorHistory => ((TestChatState)State).ErrorHistory;
}

/// <summary>A transport built from delegates, as the object literals of <c>chat.test.ts</c>.</summary>
internal sealed class FuncChatTransport : IChatTransport
{
    public Func<
        ChatTransportSendMessagesOptions,
        Task<IAsyncEnumerable<JsonObject>>
    >? SendMessages { get; init; }

    public Func<
        ChatTransportReconnectToStreamOptions,
        Task<IAsyncEnumerable<JsonObject>?>
    >? ReconnectToStream { get; init; }

    public Action? OnClose { get; init; }

    public bool ResumeStreamIsReplay { get; init; }

    public void Close() => OnClose?.Invoke();

    public Task<IAsyncEnumerable<JsonObject>> SendMessagesAsync(
        ChatTransportSendMessagesOptions options,
        CancellationToken cancellationToken = default
    ) => SendMessages != null ? SendMessages(options) : Task.FromResult(ChatTestHelpers.Chunks());

    public Task<IAsyncEnumerable<JsonObject>?> ReconnectToStreamAsync(
        ChatTransportReconnectToStreamOptions options,
        CancellationToken cancellationToken = default
    ) =>
        ReconnectToStream != null
            ? ReconnectToStream(options)
            : Task.FromResult<IAsyncEnumerable<JsonObject>?>(null);
}

/// <summary>A stream that the test feeds chunk by chunk. Maps <c>ReadableStream</c> with a controller.</summary>
internal sealed class ControlledChunkStream : IAsyncEnumerable<JsonObject>
{
    private readonly Channel<object> _channel = Channel.CreateUnbounded<object>();

    public void Enqueue(JsonObject chunk) => _channel.Writer.TryWrite(chunk);

    public void Close() => _channel.Writer.TryComplete();

    public void Error(Exception error) => _channel.Writer.TryComplete(error);

    public async IAsyncEnumerator<JsonObject> GetAsyncEnumerator(
        CancellationToken cancellationToken = default
    )
    {
        var reader = _channel.Reader;
        while (await reader.WaitToReadAsync(cancellationToken).ConfigureAwait(false))
        {
            while (reader.TryRead(out var item))
            {
                yield return (JsonObject)item;
            }
        }
    }
}

/// <summary>Maps <c>createResolvablePromise</c>.</summary>
internal sealed class ResolvablePromise<T>
{
    private readonly TaskCompletionSource<T> _source = new(
        TaskCreationOptions.RunContinuationsAsynchronously
    );

    public Task<T> Promise => _source.Task;

    public void Resolve(T value) => _source.TrySetResult(value);

    public void Reject(Exception error) => _source.TrySetException(error);
}

internal sealed class RecordedServerCall
{
    public string Url { get; init; } = string.Empty;

    public JsonNode? RequestBodyJson { get; init; }

    public IReadOnlyDictionary<string, string> Headers { get; init; } =
        new Dictionary<string, string>();
}

/// <summary>
/// Stands in for <c>createTestServer</c> and its <c>response</c> setting. Pass <see cref="Fetch"/> to a transport.
/// A response is a list of already formatted chunks, a controlled stream, or an error.
/// </summary>
internal sealed class ChatTestServer
{
    public const string Url = "http://localhost:3000/api/chat";

    private readonly object _gate = new();

    public List<RecordedServerCall> Calls { get; } = [];

    /// <summary>The response of the next requests. Set one of the members.</summary>
    public Func<HttpResponseMessage> Response { get; set; } =
        () => ChatTestHelpers.StreamResponse();

    public void StreamChunks(params string[] chunks) =>
        Response = () => ChatTestHelpers.StreamResponse(chunks);

    public void Error(HttpStatusCode status, string body) =>
        Response = () =>
            new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8) };

    public ControlledByteStream ControlledStream()
    {
        var controlled = new ControlledByteStream();
        Response = () =>
            new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(controlled) };
        return controlled;
    }

    public ChatTransportFetch Fetch =>
        (url, init) =>
        {
            lock (_gate)
            {
                Calls.Add(
                    new RecordedServerCall
                    {
                        Url = url,
                        RequestBodyJson = init.Body == null ? null : JsonNode.Parse(init.Body),
                        Headers = init.Headers,
                    }
                );
            }

            return Task.FromResult(Response());
        };

    public DefaultChatTransport Transport(DefaultChatTransportInitOptions? options = null) =>
        new(
            new DefaultChatTransportInitOptions
            {
                Api = options?.Api ?? Url,
                Fetch = Fetch,
                ResumeStreamIsReplay = options?.ResumeStreamIsReplay ?? true,
            }
        );
}

/// <summary>Maps <c>TestResponseController</c>.</summary>
internal sealed class ControlledByteStream : Stream
{
    private readonly Channel<byte[]> _channel = Channel.CreateUnbounded<byte[]>();
    private byte[] _current = [];
    private int _offset;

    public void Write(string text) => _channel.Writer.TryWrite(Encoding.UTF8.GetBytes(text));

    public void Complete() => _channel.Writer.TryComplete();

    /// <summary>Writes the chunks of a response that was held back, then ends it.</summary>
    public void Complete(params string[] chunks)
    {
        foreach (var chunk in chunks)
        {
            Write(chunk);
        }

        Complete();
    }

    public void Error(Exception error) => _channel.Writer.TryComplete(error);

    public override bool CanRead => true;

    public override bool CanSeek => false;

    public override bool CanWrite => false;

    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Flush() { }

    public override int Read(byte[] buffer, int offset, int count) =>
        ReadAsync(buffer, offset, count, CancellationToken.None).GetAwaiter().GetResult();

    public override async Task<int> ReadAsync(
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken
    )
    {
        while (_offset >= _current.Length)
        {
            if (!await _channel.Reader.WaitToReadAsync(cancellationToken).ConfigureAwait(false))
            {
                return 0;
            }

            if (_channel.Reader.TryRead(out var next))
            {
                _current = next;
                _offset = 0;
            }
        }

        var n = Math.Min(count, _current.Length - _offset);
        Array.Copy(_current, _offset, buffer, offset, n);
        _offset += n;
        return n;
    }

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();
}

internal static class ChatTestHelpers
{
    /// <summary>Maps <c>formatChunk</c>.</summary>
    public static string FormatChunk(JsonObject part) => "data: " + part.ToJsonString() + "\n\n";

    /// <summary>Parses a JSON literal. Single quotes may stand for double quotes.</summary>
    public static JsonObject Json(string json) => (JsonObject)JsonNode.Parse(json)!;

    /// <summary>Maps <c>getMessageText</c>.</summary>
    public static string GetMessageText(UIMessage? message) =>
        message == null
            ? string.Empty
            : string.Concat(message.Parts.OfType<TextUIPart>().Select(p => p.Text));

    /// <summary>Maps <c>mockId()</c>: <c>id-0</c>, <c>id-1</c>, ...</summary>
    public static Func<string> MockId(string prefix = "id")
    {
        var counter = -1;
        return () => prefix + "-" + Interlocked.Increment(ref counter);
    }

    public static HttpResponseMessage StreamResponse(params string[] chunks) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(string.Concat(chunks), Encoding.UTF8, "text/event-stream"),
        };

    /// <summary>
    /// A response that sends nothing until the test writes to <paramref name="stream"/>. Use it to check the
    /// messages before an automatic request can change them: upstream's event loop orders that by itself.
    /// </summary>
    public static HttpResponseMessage HeldResponse(ControlledByteStream stream) =>
        new(HttpStatusCode.OK) { Content = new StreamContent(stream) };

    public static IAsyncEnumerable<JsonObject> Chunks(params JsonObject[] chunks) =>
        ToAsync(chunks);

    private static async IAsyncEnumerable<JsonObject> ToAsync(IEnumerable<JsonObject> chunks)
    {
        await Task.CompletedTask;
        foreach (var chunk in chunks)
        {
            yield return chunk;
        }
    }

    /// <summary>The message as the plain JSON that <c>toMatchInlineSnapshot</c> shows.</summary>
    public static JsonNode ToJson(UIMessage message) => UIMessageJson.ToJson(message);

    public static JsonNode ToJson(IEnumerable<UIMessage> messages) =>
        new JsonArray([.. messages.Select(m => (JsonNode?)UIMessageJson.ToJson(m))]);

    /// <summary>Asserts that two JSON values are deeply equal, ignoring the order of object keys.</summary>
    public static void AssertJson(string expected, JsonNode? actual)
    {
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expected), actual),
            "Expected: " + expected + "\nActual: " + actual?.ToJsonString()
        );
    }

    public static async Task<T> WithTimeout<T>(Task<T> task, int milliseconds = 10000)
    {
        var completed = await Task.WhenAny(task, Task.Delay(milliseconds));
        Assert.Same(task, completed);
        return await task;
    }

    public static async Task WithTimeout(Task task, int milliseconds = 10000)
    {
        var completed = await Task.WhenAny(task, Task.Delay(milliseconds));
        Assert.Same(task, completed);
        await task;
    }
}
