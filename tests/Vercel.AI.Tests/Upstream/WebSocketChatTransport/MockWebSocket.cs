// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Ui;

namespace Vercel.AI.Tests.Upstream.WebSocketChatTransport;

/// <summary>Maps the <c>MockWebSocket</c> of <c>websocket-chat-transport.test.ts</c>.</summary>
internal sealed class MockWebSocket : IWebSocketLike
{
    private static readonly object s_lock = new();

    public MockWebSocket(Uri url, IReadOnlyList<string>? protocols)
    {
        Url = url;
        Protocols = protocols;
    }

    /// <summary>Maps <c>MockWebSocket.instances</c>. Each test uses its own <see cref="MockWebSocketHarness"/>.</summary>
    public static MockWebSocket[] Snapshot(List<MockWebSocket> instances)
    {
        lock (s_lock)
        {
            return instances.ToArray();
        }
    }

    public Uri Url { get; }

    public IReadOnlyList<string>? Protocols { get; }

    public int ReadyState { get; set; }

    public long? BufferedAmount { get; set; } = 0;

    public List<string> Sent { get; } = [];

    public Action? OnSend { get; set; }

    public List<(int? Code, string? Reason)> CloseCalls { get; } = [];

    public Action<object?>? OnOpen { get; set; }

    public Action<object?>? OnMessage { get; set; }

    public Action<object?>? OnError { get; set; }

    public Action<object?>? OnClose { get; set; }

    public void Send(string data)
    {
        lock (Sent)
        {
            Sent.Add(data);
        }

        OnSend?.Invoke();
    }

    public void Send(byte[] data) => Send(Encoding.UTF8.GetString(data));

    public void Close(int? code = null, string? reason = null)
    {
        lock (CloseCalls)
        {
            CloseCalls.Add((code, reason));
        }

        ReadyState = 3;
    }

    public int SentCount
    {
        get
        {
            lock (Sent)
            {
                return Sent.Count;
            }
        }
    }

    public void Open()
    {
        ReadyState = 1;
        OnOpen?.Invoke(null);
    }

    public void Receive(JsonNode value) => OnMessage?.Invoke(value.ToJsonString());

    public void ReceiveBinary(JsonNode value) =>
        OnMessage?.Invoke(Encoding.UTF8.GetBytes(value.ToJsonString()));

    // The browser's Blob has no .NET equivalent: a read-only view of the bytes stands in for it.
    public void ReceiveBlob(JsonNode value) =>
        OnMessage?.Invoke(new ReadOnlyMemory<byte>(Encoding.UTF8.GetBytes(value.ToJsonString())));

    public void Fail() => OnError?.Invoke(null);

    public void FinishClose(int code = 1006, string reason = "")
    {
        ReadyState = 3;
        OnClose?.Invoke(new WebSocketCloseEvent(code, reason));
    }

    public JsonObject ReadFrame(int index = 0)
    {
        lock (Sent)
        {
            return JsonNode.Parse(Sent[index])!.AsObject();
        }
    }
}

/// <summary>The per-test state of the <c>MockWebSocket.instances</c> static.</summary>
internal sealed class MockWebSocketHarness
{
    private readonly List<MockWebSocket> _instances = [];

    public WebSocketFactory Factory =>
        (url, protocols, _) =>
        {
            var socket = new MockWebSocket(url, protocols);
            lock (_instances)
            {
                _instances.Add(socket);
            }

            return socket;
        };

    public IReadOnlyList<MockWebSocket> Instances
    {
        get
        {
            lock (_instances)
            {
                return _instances.ToArray();
            }
        }
    }

    /// <summary>Maps <c>openPendingConnection</c>.</summary>
    public async Task<MockWebSocket> OpenPendingConnection()
    {
        await WaitFor(() => Instances.Count == 1);
        var socket = Instances[0];
        socket.Open();
        return socket;
    }

    /// <summary>Maps <c>vi.waitFor</c>.</summary>
    public static async Task WaitFor(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (!condition())
        {
            if (DateTime.UtcNow > deadline)
            {
                throw new TimeoutException("The condition was not met in time.");
            }

            await Task.Delay(5);
        }
    }

    public WebSocketChatTransportInitOptions Options(string url = "wss://example.com/chat") =>
        new() { Url = url, WebSocket = Factory };

    public static ChatTransportSendMessagesOptions Send(
        string chatId = "chat-1",
        string messageId = "message-1",
        IReadOnlyList<UIMessage>? messages = null,
        Vercel.AI.Util.AbortSignal? abortSignal = null
    ) =>
        new()
        {
            ChatId = chatId,
            MessageId = messageId,
            Trigger = ChatTrigger.SubmitMessage,
            Messages = messages ?? [],
            AbortSignal = abortSignal,
        };

    /// <summary>Maps <c>reader.read()</c>: the next chunk, or null when the stream is done.</summary>
    public static async Task<JsonObject?> Read(IAsyncEnumerator<JsonObject> reader) =>
        await reader.MoveNextAsync() ? reader.Current : null;
}
