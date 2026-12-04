// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.RealtimeFixtures;

/// <summary>Port of <c>FakeTrack</c> of <c>__fixtures__/fake-webrtc.ts</c>.</summary>
public sealed class FakeTrack : IRealtimeMediaStreamTrack
{
    private readonly Dictionary<string, List<Action>> _listeners = [];
    private int _stopCount;
    private int _removeListenerCount;

    public bool Enabled { get; set; } = true;

    public bool Muted { get; set; }

    public RealtimeMediaStreamTrackState ReadyState { get; set; } =
        RealtimeMediaStreamTrackState.Live;

    /// <summary>How many times <see cref="Stop"/> was called.</summary>
    public int StopCount => Volatile.Read(ref _stopCount);

    /// <summary>How many times <see cref="RemoveEventListener"/> was called (<c>vi.spyOn(track, 'removeEventListener')</c>).</summary>
    public int RemoveListenerCount => Volatile.Read(ref _removeListenerCount);

    /// <summary><c>dispatchEvent(new Event(type))</c>.</summary>
    public void DispatchEvent(string type)
    {
        Action[] listeners;
        lock (_listeners)
        {
            listeners = _listeners.TryGetValue(type, out var list) ? [.. list] : [];
        }

        foreach (var listener in listeners)
        {
            listener();
        }
    }

    public void Stop()
    {
        Interlocked.Increment(ref _stopCount);
        ReadyState = RealtimeMediaStreamTrackState.Ended;
    }

    public void AddEventListener(string type, Action listener)
    {
        lock (_listeners)
        {
            if (!_listeners.TryGetValue(type, out var list))
            {
                _listeners[type] = list = [];
            }

            list.Add(listener);
        }
    }

    public void RemoveEventListener(string type, Action listener)
    {
        Interlocked.Increment(ref _removeListenerCount);
        lock (_listeners)
        {
            if (_listeners.TryGetValue(type, out var list))
            {
                list.Remove(listener);
            }
        }
    }
}

/// <summary>Port of <c>fakeStream</c> of <c>__fixtures__/fake-webrtc.ts</c>.</summary>
public sealed class FakeStream(params FakeTrack[] tracks)
    : RealtimeModelV4MediaStream,
        IRealtimeMediaStream
{
    public FakeStream()
        : this(new FakeTrack()) { }

    public FakeTrack Track => tracks[0];

    public IReadOnlyList<IRealtimeMediaStreamTrack> GetTracks() => tracks;

    public IReadOnlyList<IRealtimeMediaStreamTrack> GetAudioTracks() => tracks;
}

/// <summary>Port of <c>FakeDataChannel</c> of <c>__fixtures__/fake-webrtc.ts</c>.</summary>
public sealed class FakeDataChannel : IRealtimeDataChannel
{
    private int _closeCount;

    public RealtimeDataChannelState ReadyState { get; set; } = RealtimeDataChannelState.Connecting;

    public long BufferedAmount { get; set; }

    public Action? OnOpen { get; set; }

    public Action? OnClose { get; set; }

    public Action? OnError { get; set; }

    public Action<RealtimeDataChannelMessage>? OnMessage { get; set; }

    public List<JsonNode?> Sent { get; } = [];

    public int CloseCount => Volatile.Read(ref _closeCount);

    public void Send(string data)
    {
        lock (Sent)
        {
            Sent.Add(JsonNode.Parse(data));
        }
    }

    public void Close()
    {
        Interlocked.Increment(ref _closeCount);
        ReadyState = RealtimeDataChannelState.Closed;
        OnClose?.Invoke();
    }

    public void Emit(string json) => OnMessage?.Invoke(RealtimeDataChannelMessage.FromText(json));

    /// <summary>
    /// Opens the channel. A .NET-only concern: upstream's open handler resumes in a microtask, after the same tick has emitted
    /// <paramref name="firstMessage"/>. Here it resumes on another thread, so the message is queued before the open handler runs.
    /// </summary>
    public void Open(string? firstMessage = null)
    {
        ReadyState = RealtimeDataChannelState.Open;
        if (firstMessage != null)
        {
            Emit(firstMessage);
        }

        OnOpen?.Invoke();
    }
}

/// <summary>The <c>sender</c> of <c>FakePeerConnection</c>, with <c>replaceTrack</c> as a recorded mock.</summary>
public sealed class FakeRtpSender : IRealtimeRtpSender
{
    private readonly Queue<Func<IRealtimeMediaStreamTrack?, Task>> _once = [];

    public FakeRtpSender()
    {
        ReplaceTrackImplementation = track =>
        {
            Track = track;
            return Task.CompletedTask;
        };
    }

    public IRealtimeMediaStreamTrack? Track { get; set; }

    /// <summary>The arguments of every <c>replaceTrack</c> call.</summary>
    public List<IRealtimeMediaStreamTrack?> ReplaceTrackCalls { get; } = [];

    /// <summary><c>replaceTrack.mockImplementation</c>; <c>getMockImplementation</c> reads it.</summary>
    public Func<IRealtimeMediaStreamTrack?, Task> ReplaceTrackImplementation { get; set; }

    /// <summary><c>replaceTrack.mockImplementationOnce</c>.</summary>
    public void ReplaceTrackOnce(Func<IRealtimeMediaStreamTrack?, Task> implementation)
    {
        lock (_once)
        {
            _once.Enqueue(implementation);
        }
    }

    public async Task ReplaceTrackAsync(IRealtimeMediaStreamTrack? track)
    {
        Func<IRealtimeMediaStreamTrack?, Task> implementation;
        lock (_once)
        {
            lock (ReplaceTrackCalls)
            {
                ReplaceTrackCalls.Add(track);
            }

            implementation = _once.Count > 0 ? _once.Dequeue() : ReplaceTrackImplementation;
        }

        // A mock of an async function settles on a later microtask.
        await Task.Yield();
        await implementation(track);
    }
}

/// <summary>Port of <c>FakePeerConnection</c> of <c>__fixtures__/fake-webrtc.ts</c>.</summary>
public sealed class FakePeerConnection : IRealtimePeerConnection
{
    private readonly FakeBrowser _browser;
    private int _closeCount;
    private RealtimePeerConnectionState _connectionState = RealtimePeerConnectionState.New;

    public FakePeerConnection(FakeBrowser browser)
    {
        _browser = browser;
        IceGatheringState = browser.Gather
            ? RealtimeIceGatheringState.Complete
            : RealtimeIceGatheringState.Gathering;
        browser.Instances.Add(this);
    }

    public FakeDataChannel Dc { get; } = new();

    public FakeRtpSender Sender { get; } = new();

    public RealtimePeerConnectionState ConnectionState
    {
        get => _connectionState;
        set => _connectionState = value;
    }

    public RealtimeIceConnectionState IceConnectionState { get; set; } =
        RealtimeIceConnectionState.New;

    public RealtimeIceGatheringState IceGatheringState { get; set; }

    public string? LocalDescriptionSdp { get; private set; }

    public Action<RealtimeTrackEvent>? OnTrack { get; set; }

    public Action? OnConnectionStateChange { get; set; }

    public Action? OnIceConnectionStateChange { get; set; }

    public Action? OnIceGatheringStateChange { get; set; }

    public List<string> RemoteDescriptions { get; } = [];

    public int CloseCount => Volatile.Read(ref _closeCount);

    public IRealtimeDataChannel CreateDataChannel(string label)
    {
        DataChannelLabels.Add(label);
        return Dc;
    }

    /// <summary>The arguments of every <c>addTrack</c> call.</summary>
    public List<(
        IRealtimeMediaStreamTrack Track,
        IRealtimeMediaStream Stream
    )> AddTrackCalls { get; } = [];

    /// <summary>How many times <c>addTransceiver('audio', { direction: 'sendrecv' })</c> was called.</summary>
    public int AddTransceiverCount { get; private set; }

    /// <summary>The labels of every <c>createDataChannel</c> call.</summary>
    public List<string> DataChannelLabels { get; } = [];

    public int CreateOfferCount { get; private set; }

    public IRealtimeRtpSender AddTrack(IRealtimeMediaStreamTrack track, IRealtimeMediaStream stream)
    {
        AddTrackCalls.Add((track, stream));
        Sender.Track = track;
        return Sender;
    }

    public IRealtimeRtpSender AddSendRecvAudioTransceiver()
    {
        AddTransceiverCount++;
        return Sender;
    }

    public async Task<string> CreateOfferAsync()
    {
        CreateOfferCount++;
        await Task.Yield();
        if (
            Dc.OnMessage == null
            || OnTrack == null
            || OnIceGatheringStateChange == null
            || Dc.OnOpen == null
        )
        {
            throw new InvalidOperationException("Listeners were installed too late");
        }

        return "local-offer";
    }

    public async Task SetLocalDescriptionAsync(string offerSdp)
    {
        await Task.Yield();
        LocalDescriptionSdp = offerSdp;
    }

    public async Task SetRemoteDescriptionAsync(string answerSdp)
    {
        await Task.Yield();
        lock (RemoteDescriptions)
        {
            RemoteDescriptions.Add(answerSdp);
        }

        const string sessionStarted =
            "{\"type\":\"session-started\",\"sessionId\":\"session-1\",\"delegationMode\":\"client\",\"raw\":{}}";
        if (_browser.AutoOpen)
        {
            Dc.Open(_browser.AutoStart ? sessionStarted : null);
        }
        else if (_browser.AutoStart)
        {
            Dc.Emit(sessionStarted);
        }
    }

    public void Close()
    {
        Interlocked.Increment(ref _closeCount);
        _connectionState = RealtimePeerConnectionState.Closed;
        OnConnectionStateChange?.Invoke();
    }
}

/// <summary>The audio element of <c>installWebRTC</c>.</summary>
public sealed class FakeAudio : IRealtimeAudioElement
{
    public bool Autoplay { get; set; }

    public IRealtimeMediaStream? SrcObject { get; set; }

    public Action? OnPlaying { get; set; }

    public Action? OnPause { get; set; }

    public Action? OnEnded { get; set; }

    public Action? OnWaiting { get; set; }

    private int _playCount;
    private int _pauseCount;
    private int _failures;

    public int PlayCount => Volatile.Read(ref _playCount);

    public int PauseCount => Volatile.Read(ref _pauseCount);

    /// <summary><c>play.mockRejectedValueOnce</c>.</summary>
    public void FailNextPlay() => Interlocked.Increment(ref _failures);

    public Task PlayAsync()
    {
        Interlocked.Increment(ref _playCount);
        return Interlocked.Decrement(ref _failures) >= 0
            ? Task.FromException(new InvalidOperationException("autoplay blocked"))
            : Task.CompletedTask;
    }

    public void Pause() => Interlocked.Increment(ref _pauseCount);
}

/// <summary>Port of <c>installWebRTC</c> of <c>__fixtures__/fake-webrtc.ts</c>.</summary>
public sealed class FakeBrowser
{
    private readonly Queue<Task<IRealtimeMediaStream>> _userMediaOnce = [];
    private int _getUserMediaCount;

    public FakeBrowser()
    {
        Stream = new FakeStream();
        Environment = new RealtimeWebRTCEnvironment(
            () => new FakePeerConnection(this),
            GetUserMedia,
            () => Audio,
            tracks => new FakeStream([.. tracks.Cast<FakeTrack>()])
        )
        {
            SendAsync = async (request, cancellationToken) =>
            {
                var body =
                    request.Content == null ? null : await request.Content.ReadAsStringAsync();
                lock (Requests)
                {
                    Requests.Add(
                        new FetchRequest(
                            request.RequestUri?.OriginalString,
                            body,
                            cancellationToken
                        )
                    );
                }

                return await Fetch();
            },
        };
    }

    public List<FakePeerConnection> Instances { get; } = [];

    /// <summary>The calls of <c>fetch</c>.</summary>
    public List<FetchRequest> Requests { get; } = [];

    /// <summary>How many times <c>getUserMedia</c> was called.</summary>
    public int GetUserMediaCount => Volatile.Read(ref _getUserMediaCount);

    /// <summary><c>getUserMedia.mockResolvedValue</c>.</summary>
    public Func<IRealtimeMediaStream>? GetUserMediaDefault { get; set; }

    public bool AutoOpen { get; set; } = true;

    public bool AutoStart { get; set; } = true;

    public bool Gather { get; set; } = true;

    public FakeStream Stream { get; }

    public FakeTrack Track => Stream.Track;

    public FakeAudio Audio { get; } = new();

    public RealtimeWebRTCEnvironment Environment { get; }

    /// <summary><c>fetch.mockImplementation</c>.</summary>
    public Func<Task<HttpResponseMessage>> Fetch { get; set; } =
        () =>
            Task.FromResult(
                JsonResponse("{\"sessionId\":\"session-1\",\"sdp\":\"remote-answer\"}")
            );

    /// <summary><c>getUserMedia.mockReturnValueOnce</c>.</summary>
    public void GetUserMediaOnce(Task<IRealtimeMediaStream> result)
    {
        lock (_userMediaOnce)
        {
            _userMediaOnce.Enqueue(result);
        }
    }

    /// <summary><c>fetch.mockResolvedValueOnce</c>.</summary>
    public void FetchOnce(HttpResponseMessage response)
    {
        var previous = Fetch;
        var used = 0;
        Fetch = () =>
            Interlocked.Exchange(ref used, 1) == 0 ? Task.FromResult(response) : previous();
    }

    /// <summary><c>fetch.mockReturnValueOnce</c> of a pending response.</summary>
    public void FetchOnce(Task<HttpResponseMessage> response)
    {
        var previous = Fetch;
        var used = 0;
        Fetch = () => Interlocked.Exchange(ref used, 1) == 0 ? response : previous();
    }

    public static HttpResponseMessage JsonResponse(string json) =>
        new(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json"),
        };

    private Task<IRealtimeMediaStream> GetUserMedia()
    {
        Interlocked.Increment(ref _getUserMediaCount);
        lock (_userMediaOnce)
        {
            if (_userMediaOnce.Count > 0)
            {
                return _userMediaOnce.Dequeue();
            }
        }

        return Task.FromResult(GetUserMediaDefault?.Invoke() ?? (IRealtimeMediaStream)Stream);
    }
}

/// <summary>One call of the <c>fetch</c> mock: the URL, the body and the abort signal.</summary>
public sealed record FetchRequest(string? Url, string? Body, CancellationToken Signal);
