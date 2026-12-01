// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.Tests.Upstream.RealtimeFixtures;

/// <summary>Port of <c>FakeWebSocket</c> of <c>__fixtures__/fake-live-websocket.ts</c>.</summary>
public sealed class FakeLiveWebSocket(string url, IReadOnlyList<string>? protocols)
    : IRealtimeWebSocket
{
    private int _closeCount;
    private int _sendCount;
    private Exception? _sendFailure;

    public string Url { get; } = url;

    public IReadOnlyList<string>? Protocols { get; } = protocols;

    public RealtimeWebSocketReadyState ReadyState { get; set; } =
        RealtimeWebSocketReadyState.Connecting;

    public long BufferedAmount { get; set; }

    public Action? OnOpen { get; set; }

    public Action<RealtimeWebSocketMessage>? OnMessage { get; set; }

    public Action? OnError { get; set; }

    public Action<RealtimeWebSocketCloseEvent>? OnClose { get; set; }

    /// <summary>The frames sent, parsed.</summary>
    public List<JsonNode?> Sent { get; } = [];

    /// <summary>How many times <c>close</c> was called.</summary>
    public int CloseCount => Volatile.Read(ref _closeCount);

    public void Start() { }

    /// <summary>Makes the next <see cref="Send"/> throw: <c>send.mockImplementationOnce(() =&gt; { throw error })</c>.</summary>
    public Exception? SendFailure
    {
        set => Volatile.Write(ref _sendFailure, value);
    }

    /// <summary>How many times <c>send</c> was called.</summary>
    public int SendCount => Volatile.Read(ref _sendCount);

    /// <summary><c>send.mockClear()</c>.</summary>
    public void ClearSendCount() => Volatile.Write(ref _sendCount, 0);

    public void Send(EncodedRealtimeFrame frame)
    {
        Interlocked.Increment(ref _sendCount);
        var failure = Interlocked.Exchange(ref _sendFailure, null);
        if (failure != null)
        {
            throw failure;
        }

        lock (Sent)
        {
            Sent.Add(JsonNode.Parse(frame.Text!));
        }
    }

    public void Close()
    {
        Interlocked.Increment(ref _closeCount);
        CloseFromServer();
    }

    public void Open()
    {
        ReadyState = RealtimeWebSocketReadyState.Open;
        OnOpen?.Invoke();
    }

    public void Emit(object serverEvent) =>
        OnMessage?.Invoke(new RealtimeWebSocketMessage(JsonSerializer.Serialize(serverEvent)));

    public void Receive(string text) => OnMessage?.Invoke(new RealtimeWebSocketMessage(text));

    public void Receive(RealtimeBlob blob) => OnMessage?.Invoke(new RealtimeWebSocketMessage(blob));

    public void CloseFromServer(int code = 1000, string reason = "", bool wasClean = true)
    {
        ReadyState = RealtimeWebSocketReadyState.Closed;
        OnClose?.Invoke(new RealtimeWebSocketCloseEvent(code, reason, wasClean));
    }

    public string? SentType(Index index) => Sent[index]?["type"]?.GetValue<string>();
}

/// <summary>A blob whose text resolves later: <c>vi.spyOn(blob, 'text').mockReturnValue(promise)</c>.</summary>
public sealed class DelayedLiveBlob(Task<string> text) : RealtimeBlob
{
    public override Task<string> TextAsync() => text;
}

internal sealed class FakeAudioNode : IRealtimeScriptProcessorNode, IRealtimeBufferSourceNode
{
    private int _connectCount;
    private int _disconnectCount;
    private int _stopCount;

    public int DisconnectCount => Volatile.Read(ref _disconnectCount);

    public int StopCount => Volatile.Read(ref _stopCount);

    public int ConnectCount => Volatile.Read(ref _connectCount);

    public Action<float[]>? OnAudioProcess { get; set; }

    public IRealtimeAudioBuffer? Buffer { get; set; }

    public Action? OnEnded { get; set; }

    public void Connect(IRealtimeAudioNode destination) => Interlocked.Increment(ref _connectCount);

    public void Disconnect() => Interlocked.Increment(ref _disconnectCount);

    public List<double> StartTimes { get; } = [];

    public void Start(double when)
    {
        lock (StartTimes)
        {
            StartTimes.Add(when);
        }
    }

    public void Stop() => Interlocked.Increment(ref _stopCount);
}

internal sealed class FakeAudioBuffer(int size, int rate) : IRealtimeAudioBuffer
{
    private readonly float[] _data = new float[size];

    public double Duration => (double)size / rate;

    public float[] GetChannelData(int channel) => _data;
}

/// <summary>Port of <c>FakeAudioContext</c> of <c>__fixtures__/fake-live-websocket.ts</c>.</summary>
public sealed class FakeLiveAudioContext(int sampleRate) : IRealtimeAudioContext
{
    private readonly FakeAudioNode _destination = new();
    private int _resumeCount;
    private int _closeCount;

    public RealtimeAudioContextState State { get; set; } = RealtimeAudioContextState.Suspended;

    public double CurrentTime { get; set; }

    public int SampleRate { get; } = sampleRate;

    public IRealtimeAudioNode Destination => _destination;

    public Action? OnStateChange { get; set; }

    public int ResumeCount => Volatile.Read(ref _resumeCount);

    public int CloseCount => Volatile.Read(ref _closeCount);

    /// <summary>The nodes made by <c>createScriptProcessor</c>.</summary>
    internal List<FakeAudioNode> Processors { get; } = [];

    /// <summary>The nodes made by <c>createBufferSource</c>.</summary>
    internal List<FakeAudioNode> Sources { get; } = [];

    /// <summary>The nodes made by <c>createMediaStreamSource</c>.</summary>
    internal List<FakeAudioNode> MediaSources { get; } = [];

    public Task ResumeAsync()
    {
        Interlocked.Increment(ref _resumeCount);
        State = RealtimeAudioContextState.Running;
        return Task.CompletedTask;
    }

    public Task CloseAsync()
    {
        Interlocked.Increment(ref _closeCount);
        State = RealtimeAudioContextState.Closed;
        return Task.CompletedTask;
    }

    public IRealtimeScriptProcessorNode CreateScriptProcessor(
        int bufferSize,
        int inputChannels,
        int outputChannels
    )
    {
        var node = new FakeAudioNode();
        Processors.Add(node);
        return node;
    }

    /// <summary>The streams <c>createMediaStreamSource</c> was called with.</summary>
    internal List<IRealtimeMediaStream> MediaSourceStreams { get; } = [];

    public IRealtimeAudioNode CreateMediaStreamSource(IRealtimeMediaStream stream)
    {
        MediaSourceStreams.Add(stream);
        var node = new FakeAudioNode();
        MediaSources.Add(node);
        return node;
    }

    public IRealtimeBufferSourceNode CreateBufferSource()
    {
        var node = new FakeAudioNode();
        Sources.Add(node);
        return node;
    }

    public IRealtimeAudioBuffer CreateBuffer(int channels, int length, int rate) =>
        new FakeAudioBuffer(length, rate);
}

/// <summary>Port of <c>installLiveWebSocket</c> of <c>__fixtures__/fake-live-websocket.ts</c>.</summary>
public sealed class LiveBrowser
{
    private int _getUserMediaCount;

    public LiveBrowser()
    {
        Environment = new RealtimeAudioEnvironment(
            rate =>
            {
                var context = new FakeLiveAudioContext(rate);
                lock (Contexts)
                {
                    Contexts.Add(context);
                }

                return context;
            },
            () =>
            {
                Interlocked.Increment(ref _getUserMediaCount);
                return GetUserMedia!();
            }
        );
        GetUserMedia = () => Task.FromResult<IRealtimeMediaStream>(Stream);
    }

    public List<FakeLiveWebSocket> Sockets { get; } = [];

    public List<FakeLiveAudioContext> Contexts { get; } = [];

    /// <summary>The microphone stream, <c>fakeStream()</c>.</summary>
    public FakeStream Stream { get; } = new();

    public FakeTrack Track => Stream.Track;

    /// <summary><c>getUserMedia</c> as a mock: replace to change what it returns.</summary>
    public Func<Task<IRealtimeMediaStream>>? GetUserMedia { get; set; }

    public int GetUserMediaCount => Volatile.Read(ref _getUserMediaCount);

    /// <summary><c>fetch</c> as a mock.</summary>
    public Func<HttpRequestMessage, Task<HttpResponseMessage>>? Fetch { get; set; }

    public List<(HttpMethod Method, string Uri, string Body)> Requests { get; } = [];

    public RealtimeAudioEnvironment Environment { get; }

    public FakeLiveWebSocket Socket
    {
        get
        {
            lock (Sockets)
            {
                return Sockets[^1];
            }
        }
    }

    public IRealtimeWebSocket CreateWebSocket(string url, IReadOnlyList<string>? protocols)
    {
        var socket = new FakeLiveWebSocket(url, protocols);
        lock (Sockets)
        {
            Sockets.Add(socket);
        }

        return socket;
    }

    public HttpClient CreateHttpClient() =>
        new(new FetchHandler(this)) { BaseAddress = new Uri("https://app.example/") };

    private sealed class FetchHandler(LiveBrowser browser) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var body =
                request.Content == null
                    ? string.Empty
                    : await request.Content.ReadAsStringAsync(cancellationToken);
            lock (browser.Requests)
            {
                browser.Requests.Add((request.Method, request.RequestUri!.AbsolutePath, body));
            }

            return await browser.Fetch!(request);
        }
    }
}
