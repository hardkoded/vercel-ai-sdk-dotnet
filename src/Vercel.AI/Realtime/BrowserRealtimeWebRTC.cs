// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI;

/// <summary>The options of a <see cref="BrowserRealtimeWebRTC"/>. Maps to the constructor options of <c>BrowserRealtimeWebRTC</c>.</summary>
public sealed class BrowserRealtimeWebRTCOptions
{
    /// <summary>Creates the options.</summary>
    public BrowserRealtimeWebRTCOptions(
        IClientRealtimeModel model,
        Func<RealtimeModelV4ServerEvent, Task> onEvent,
        Action<Exception> onError,
        Action<Exception?> onClose,
        Action<bool> onCapturing,
        Action<bool> onPlaying,
        RealtimeWebRTCEnvironment environment
    )
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
        OnEvent = onEvent ?? throw new ArgumentNullException(nameof(onEvent));
        OnError = onError ?? throw new ArgumentNullException(nameof(onError));
        OnClose = onClose ?? throw new ArgumentNullException(nameof(onClose));
        OnCapturing = onCapturing ?? throw new ArgumentNullException(nameof(onCapturing));
        OnPlaying = onPlaying ?? throw new ArgumentNullException(nameof(onPlaying));
        Environment = environment ?? throw new ArgumentNullException(nameof(environment));
    }

    /// <summary>The model whose codec the transport uses.</summary>
    public IClientRealtimeModel Model { get; }

    /// <summary>Receives each normalized server event.</summary>
    public Func<RealtimeModelV4ServerEvent, Task> OnEvent { get; }

    /// <summary>Receives recoverable errors.</summary>
    public Action<Exception> OnError { get; }

    /// <summary>Receives the close of the connection, with its error when it was not clean.</summary>
    public Action<Exception?> OnClose { get; }

    /// <summary>Receives whether the microphone is being sent.</summary>
    public Action<bool> OnCapturing { get; }

    /// <summary>Receives whether the model's audio is playing.</summary>
    public Action<bool> OnPlaying { get; }

    /// <summary>The browser APIs the transport uses. A .NET-only concern.</summary>
    public RealtimeWebRTCEnvironment Environment { get; }

    /// <summary>Receives a fatal error and the drain of accepted events, instead of the transport closing itself.</summary>
    public Action<Exception, Task?>? OnFatalError { get; init; }

    /// <summary>How long a disconnected peer may recover. Defaults to 5000.</summary>
    public int? DisconnectTimeoutMs
    {
        get;
        init
        {
            if (value is < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(DisconnectTimeoutMs),
                    value,
                    "DisconnectTimeoutMs must not be negative."
                );
            }

            field = value;
        }
    }

    /// <summary>Called once when teardown begins, before capture callbacks.</summary>
    public Action? OnClosing { get; init; }

    /// <summary>
    /// Schedules the startup, disconnect and finish timers and returns a handle that cancels one. Stands in for the global
    /// <c>setTimeout</c>. .NET-only seam for testing.
    /// </summary>
    internal Func<TimeSpan, Action, IDisposable>? ScheduleTimeout { get; init; }

    /// <summary>Receives each task that is not awaited. .NET-only seam for testing.</summary>
    internal Action<Task>? OnTaskStarted { get; init; }
}

/// <summary>The options of <see cref="BrowserRealtimeWebRTC.ConnectAsync"/>. Maps to the parameter of <c>connect</c>.</summary>
public sealed class BrowserRealtimeWebRTCConnectOptions
{
    /// <summary>Creates the options.</summary>
    public BrowserRealtimeWebRTCConnectOptions(string api, int timeoutMs)
    {
        Api = api ?? throw new ArgumentNullException(nameof(api));
        if (timeoutMs <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(timeoutMs),
                timeoutMs,
                "TimeoutMs must be greater than zero."
            );
        }

        TimeoutMs = timeoutMs;
    }

    /// <summary>The endpoint that exchanges the SDP offer for an answer.</summary>
    public string Api { get; }

    /// <summary>The startup bound in milliseconds.</summary>
    public int TimeoutMs { get; }

    /// <summary>The session configuration sent with the offer.</summary>
    public RealtimeModelV4SessionConfig? SessionConfig { get; init; }

    /// <summary>Caller-owned tracks are detached, never stopped, on disconnect.</summary>
    public IRealtimeMediaStream? Stream { get; init; }

    /// <summary>Whether to publish a microphone. Defaults to true.</summary>
    public bool Capture { get; init; } = true;
}

/// <summary>
/// A realtime session over WebRTC: an SDP exchange through the app's endpoint, a data channel for events, the
/// microphone and the model's audio. Maps to <c>BrowserRealtimeWebRTC</c>.
/// </summary>
public sealed class BrowserRealtimeWebRTC : IDisposable
{
    private const int MaxSessionAnswerBytes = 1024 * 1024;
    private const int MaxBufferedBytes = 1024 * 1024;

    private readonly BrowserRealtimeWebRTCOptions _options;
    private readonly object _gate = new();

    // Timer and peer callbacks run on other threads. This re-entrant lock serializes the state transitions.
    private readonly object _state = new();
    private IRealtimePeerConnection? _pc;
    private IRealtimeDataChannel? _dc;
    private RealtimeEventChannel? _codec;
    private IRealtimeMediaStream? _stream;
    private bool _ownsStream;
    private IRealtimeAudioElement? _audio;
    private AbortController? _abort;
    private int _generation;
    private CancellationTokenSource? _finishTimer;
    private Finishing _finishing;
    private bool _closingNotified;
    private CancellationTokenSource? _disconnectTimer;
    private int _captureGeneration;
    private IRealtimeRtpSender? _sender;
    private Task _senderOperations = Task.CompletedTask;
    private Action<Exception>? _rejectStartup;
    private List<Action> _trackCleanups = [];

    /// <summary>Creates a transport.</summary>
    public BrowserRealtimeWebRTC(BrowserRealtimeWebRTCOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    private enum Finishing
    {
        None,
        Close,
        Failure,
    }

    /// <summary>Starts a session, replacing any current one. Maps to <c>connect</c>.</summary>
    public async Task ConnectAsync(BrowserRealtimeWebRTCConnectOptions connectOptions)
    {
        if (connectOptions == null)
        {
            throw new ArgumentNullException(nameof(connectOptions));
        }

        var api = connectOptions.Api;
        if (_options.Environment.SendAsync == null && !Uri.TryCreate(api, UriKind.Absolute, out _))
        {
            throw new ArgumentException(
                "A relative Api endpoint needs RealtimeWebRTCEnvironment.SendAsync to resolve it; the default HttpClient has no base address.",
                nameof(connectOptions)
            );
        }

        var stream = connectOptions.Stream;
        var capture = connectOptions.Capture;
        var generation = _generation + 1;

        // A first connect has nothing to retire, so it reports no capture or playback change.
        DisposeCore(notify: _pc != null || _dc != null || _audio != null);
        bool Current() => generation == _generation;
        if (!Current())
        {
            return;
        }

        var config = _options.Model.GetWebRTCConfig();
        if (!Current())
        {
            return;
        }

        if (config == null)
        {
            throw new InvalidOperationException("This model does not support WebRTC configuration");
        }

        var abort = new AbortController();
        _abort = abort;
        var timeout = Schedule(
            _state,
            () => abort.Abort(new TimeoutException("Realtime startup timed out")),
            connectOptions.TimeoutMs
        );

        Action<Exception>? reject = null;

        async Task Start()
        {
            var captureGeneration = _captureGeneration;
            IRealtimeMediaStream? media = null;
            if (capture)
            {
                media = stream
                    ?? await _options.Environment.GetUserMediaAsync().ConfigureAwait(false);
            }

            if (!Current() || abort.IsAborted)
            {
                if (stream == null)
                {
                    StopTracks(media);
                }

                throw new InvalidOperationException("Realtime connection cancelled");
            }

            if (captureGeneration != _captureGeneration)
            {
                if (stream == null)
                {
                    StopTracks(media);
                }

                media = null;
            }

            _stream = media;
            _ownsStream = stream == null;
            var track = media == null ? null : SelectAudioTrack(media);
            if (media != null && track == null)
            {
                throw new InvalidOperationException("Realtime requires a live audio track");
            }

            var pc = _options.Environment.CreatePeerConnection();
            _pc = pc;
            var audio = _options.Environment.CreateAudioElement();
            audio.Autoplay = true;
            _audio = audio;
            audio.OnPlaying = () =>
            {
                if (Current())
                {
                    _options.OnPlaying(true);
                }
            };
            void Stopped()
            {
                if (Current())
                {
                    _options.OnPlaying(false);
                }
            }

            audio.OnPause = Stopped;
            audio.OnEnded = Stopped;
            audio.OnWaiting = Stopped;
            pc.OnTrack = trackEvent =>
            {
                if (!Current())
                {
                    return;
                }

                audio.SrcObject =
                    trackEvent.Streams.Count > 0
                        ? trackEvent.Streams[0]
                        : _options.Environment.CreateMediaStream([trackEvent.Track]);
                Observe(PlayAsync(audio, Current));
            };
            pc.OnConnectionStateChange = () =>
            {
                if (!Current())
                {
                    return;
                }

                switch (pc.ConnectionState)
                {
                    case RealtimePeerConnectionState.Connected:
                        Clear(ref _disconnectTimer);
                        break;
                    case RealtimePeerConnectionState.Disconnected:
                        Clear(ref _disconnectTimer);
                        _disconnectTimer = Schedule(
                            _state,
                            () =>
                            {
                                if (
                                    Current()
                                    && pc.ConnectionState
                                        == RealtimePeerConnectionState.Disconnected
                                )
                                {
                                    Fail(
                                        new InvalidOperationException(
                                            "Realtime peer disconnected beyond recovery grace period"
                                        )
                                    );
                                }
                            },
                            _options.DisconnectTimeoutMs ?? 5_000
                        );
                        break;
                    case RealtimePeerConnectionState.Closed:
                        DrainClose(
                            new InvalidOperationException("Realtime peer connection closed")
                        );
                        break;
                    case RealtimePeerConnectionState.Failed:
                        Fail(new InvalidOperationException("Realtime peer connection failed"));
                        break;
                }
            };
            pc.OnIceConnectionStateChange = () =>
            {
                if (Current() && pc.IceConnectionState == RealtimeIceConnectionState.Failed)
                {
                    Fail(new InvalidOperationException("Realtime ICE connection failed"));
                }
            };
            var dc = pc.CreateDataChannel(config.DataChannelLabel);
            _dc = dc;
            var codec = new RealtimeEventChannel(
                new RealtimeEventChannelOptions(
                    _options.Model,
                    data =>
                    {
                        if (
                            !Current()
                            || _finishing != Finishing.None
                            || dc.ReadyState != RealtimeDataChannelState.Open
                        )
                        {
                            throw new InvalidOperationException(
                                "Realtime data channel is not open"
                            );
                        }

                        if (dc.BufferedAmount > MaxBufferedBytes)
                        {
                            throw new InvalidOperationException(
                                "Realtime data channel buffer is full"
                            );
                        }

                        var encoded =
                            data is JsonValue value && value.TryGetValue<string>(out var text)
                                ? text
                                : data?.StringifyJson() ?? "null";
                        if (
                            !Current()
                            || _finishing != Finishing.None
                            || dc.ReadyState != RealtimeDataChannelState.Open
                        )
                        {
                            throw new InvalidOperationException(
                                "Realtime data channel is not open"
                            );
                        }

                        dc.Send(encoded);
                    },
                    _options.OnEvent,
                    _options.OnError
                )
                {
                    OnFatalError = error =>
                    {
                        if (Current())
                        {
                            Fail(error);
                        }
                    },
                }
            );
            if (!Current())
            {
                codec.Dispose();
                return;
            }

            _codec = codec;
            dc.OnMessage = message =>
            {
                if (!Current())
                {
                    return;
                }

                if (message.Text != null)
                {
                    _codec?.Receive(message.Text);
                }
                else if (message.Bytes != null)
                {
                    _codec?.Receive(message.Bytes);
                }
                else if (message.Blob != null)
                {
                    _codec?.Receive(message.Blob);
                }
            };
            dc.OnClose = () =>
            {
                if (Current())
                {
                    DrainClose(new InvalidOperationException("Realtime data channel closed"));
                }
            };
            dc.OnError = () =>
            {
                if (Current())
                {
                    Fail(new InvalidOperationException("Realtime data channel error"));
                }
            };
            var opened = new TaskCompletionSource<bool>(
                TaskCreationOptions.RunContinuationsAsynchronously
            );
            reject = error => opened.TrySetException(error);
            _rejectStartup = reject;
            dc.OnOpen = () =>
            {
                Interlocked.CompareExchange(ref _rejectStartup, null, reject);
                opened.TrySetResult(true);
            };
            _ = opened.Task.ContinueWith(
                static t => _ = t.Exception,
                TaskContinuationOptions.OnlyOnFaulted
            );
            var gathered = new TaskCompletionSource<bool>(
                TaskCreationOptions.RunContinuationsAsynchronously
            );
            pc.OnIceGatheringStateChange = () =>
            {
                if (pc.IceGatheringState == RealtimeIceGatheringState.Complete)
                {
                    gathered.TrySetResult(true);
                }
            };
            _sender =
                media != null && track != null
                    ? pc.AddTrack(track, media)
                    : pc.AddSendRecvAudioTransceiver();
            ObserveCapture();
            if (!Current() || abort.IsAborted)
            {
                return;
            }

            var offer = await pc.CreateOfferAsync().ConfigureAwait(false);
            if (!Current() || abort.IsAborted)
            {
                return;
            }

            await pc.SetLocalDescriptionAsync(offer).ConfigureAwait(false);
            if (pc.IceGatheringState != RealtimeIceGatheringState.Complete)
            {
                await Race(gathered.Task, abort.Cancelled).ConfigureAwait(false);
            }

            if (!Current() || abort.IsAborted)
            {
                return;
            }

            var sdp = pc.LocalDescriptionSdp;
            if (sdp == null)
            {
                throw new InvalidOperationException("Realtime offer has no SDP");
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, api)
            {
                Content = ProviderHttp.CreateStringContent(
                    new JsonObject
                    {
                        ["sdp"] = sdp,
                        ["sessionConfig"] = SessionConfigToJson(connectOptions.SessionConfig),
                    }.StringifyJson()
                ),
            };
            using var response = await _options
                .Environment.Send(request, abort.Token)
                .ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Failed to create realtime session: {(int)response.StatusCode}"
                );
            }

            var answer = ParseSessionAnswer(
                await ReadSessionAnswerAsync(response, abort.Token).ConfigureAwait(false)
            );
            if (!Current() || abort.IsAborted)
            {
                return;
            }

            if (answer == null)
            {
                throw new InvalidOperationException("Invalid realtime session answer");
            }

            await pc.SetRemoteDescriptionAsync(answer).ConfigureAwait(false);
            await Race(opened.Task, abort.Cancelled).ConfigureAwait(false);
            await Race(codec.WhenIncomingProcessedAsync(), abort.Cancelled).ConfigureAwait(false);
        }

        try
        {
            await Race(Start(), abort.Cancelled).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            var reason = abort.Reason;
            if (Current())
            {
                Dispose();
            }

            if (reason != null && !ReferenceEquals(reason, error))
            {
                ExceptionDispatchInfo.Capture(reason).Throw();
            }

            throw;
        }
        finally
        {
            Cancel(timeout);
            abort.Dispose();
            Interlocked.CompareExchange(ref _rejectStartup, null, reject);
        }
    }

    /// <summary>
    /// Sends a client event. Throws before queueing when the data channel is not open. Maps to <c>sendEvent</c>.
    /// </summary>
    public Task SendEventAsync(
        RealtimeModelV4ClientEvent clientEvent,
        Func<bool>? shouldSend = null
    )
    {
        if (_finishing != Finishing.None || _dc?.ReadyState != RealtimeDataChannelState.Open)
        {
            throw new InvalidOperationException("Realtime data channel is not open");
        }

        return _codec?.Send(clientEvent, shouldSend) ?? Task.CompletedTask;
    }

    /// <summary>Resumes the model's audio. Maps to <c>resumePlayback</c>.</summary>
    public Task ResumePlaybackAsync()
    {
        if (_audio == null)
        {
            throw new InvalidOperationException("Realtime playback is not connected");
        }

        return _audio.PlayAsync();
    }

    /// <summary>Pauses the model's audio. Maps to <c>stopPlayback</c>.</summary>
    public void StopPlayback()
    {
        _audio?.Pause();
    }

    /// <summary>Delivers events already received, then stops. Maps to <c>finish</c>.</summary>
    public Task FinishAsync() => _codec?.FinishAsync() ?? Task.CompletedTask;

    /// <summary>Stops publishing the microphone. Maps to <c>stopCapture</c>.</summary>
    public async Task StopCaptureAsync()
    {
        var generation = Interlocked.Increment(ref _captureGeneration);
        RunTrackCleanups();
        if (_ownsStream)
        {
            StopTracks(_stream);
        }

        _stream = null;
        var pc = _pc;
        var sender = _sender;
        await QueueSenderOperation(async () =>
            {
                if (pc != _pc || sender != _sender)
                {
                    return;
                }

                if (pc != null && sender != null)
                {
                    await DetachSender(pc, sender).ConfigureAwait(false);
                }

                if (generation == _captureGeneration && pc == _pc)
                {
                    _options.OnCapturing(false);
                }
            })
            .ConfigureAwait(false);
    }

    /// <summary>Starts publishing a microphone, replacing the current one. Maps to <c>startCapture</c>.</summary>
    public async Task StartCaptureAsync(IRealtimeMediaStream? supplied = null)
    {
        var generation = _captureGeneration + 1;
        await StopCaptureAsync().ConfigureAwait(false);
        if (generation != _captureGeneration || _pc == null || _finishing != Finishing.None)
        {
            return;
        }

        var media = supplied
            ?? await _options.Environment.GetUserMediaAsync().ConfigureAwait(false);
        if (generation != _captureGeneration || _pc == null || _finishing != Finishing.None)
        {
            if (supplied == null)
            {
                StopTracks(media);
            }

            return;
        }

        var track = SelectAudioTrack(media);
        if (track == null)
        {
            if (supplied == null)
            {
                StopTracks(media);
            }

            throw new InvalidOperationException("Realtime requires a live audio track");
        }

        var pc = _pc;
        var sender = _sender;
        await QueueSenderOperation(async () =>
            {
                bool Current() =>
                    generation == _captureGeneration
                    && pc == _pc
                    && sender == _sender
                    && pc.ConnectionState != RealtimePeerConnectionState.Closed
                    && _finishing == Finishing.None;
                var attached = false;
                try
                {
                    if (!Current() || sender == null)
                    {
                        return;
                    }

                    await sender.ReplaceTrackAsync(track).ConfigureAwait(false);
                    if (!Current())
                    {
                        if (pc == _pc)
                        {
                            await DetachSender(pc, sender).ConfigureAwait(false);
                        }

                        return;
                    }

                    _stream = media;
                    _ownsStream = supplied == null;
                    attached = true;
                    ObserveCapture();
                }
                finally
                {
                    if (!attached && supplied == null)
                    {
                        StopTracks(media);
                    }
                }
            })
            .ConfigureAwait(false);
    }

    /// <summary>Retires the connection and releases what it owns. Maps to <c>dispose</c>.</summary>
    public void Dispose() => DisposeCore(notify: true);

    private void DisposeCore(bool notify)
    {
        lock (_state)
        {
            DisposeLocked(notify);
        }
    }

    private void DisposeLocked(bool notify)
    {
        Interlocked.Increment(ref _generation);
        Interlocked.Increment(ref _captureGeneration);
        Exception? failure = null;

        // One throwing step must not skip the remaining teardown.
        void Step(Action action)
        {
            try
            {
                action();
            }
            catch (Exception error)
            {
                failure ??= error;
            }
        }

        Step(() => Clear(ref _finishTimer));
        Step(() => Clear(ref _disconnectTimer));
        _finishing = Finishing.None;
        _closingNotified = false;
        lock (_gate)
        {
            _senderOperations = Task.CompletedTask;
        }

        var abort = _abort;
        _abort = null;
        Step(() => abort?.Abort(new InvalidOperationException("Realtime connection cancelled")));
        Step(() => abort?.Dispose());
        var codec = _codec;
        _codec = null;
        Step(() => codec?.Dispose());
        var dc = _dc;
        _dc = null;
        if (dc != null)
        {
            dc.OnOpen = null;
            dc.OnClose = null;
            dc.OnError = null;
            dc.OnMessage = null;
            Step(dc.Close);
        }

        var pc = _pc;
        _pc = null;
        if (pc != null)
        {
            Step(() => ClosePeer(pc));
        }

        Step(RunTrackCleanups);
        var stream = _stream;
        _stream = null;
        if (_ownsStream)
        {
            Step(() => StopTracks(stream));
        }

        _sender = null;
        var audio = _audio;
        _audio = null;
        if (audio != null)
        {
            audio.OnPlaying = null;
            audio.OnPause = null;
            audio.OnEnded = null;
            audio.OnWaiting = null;
            Step(audio.Pause);
            Step(() => audio.SrcObject = null);
        }

        if (notify)
        {
            Step(() => _options.OnCapturing(false));
            Step(() => _options.OnPlaying(false));
        }

        if (failure != null)
        {
            ExceptionDispatchInfo.Capture(failure).Throw();
        }
    }

    private void RunTrackCleanups()
    {
        List<Action> cleanups;
        lock (_gate)
        {
            cleanups = _trackCleanups;
            _trackCleanups = [];
        }

        foreach (var cleanup in cleanups)
        {
            cleanup();
        }
    }

    private static async Task<string> ReadSessionAnswerAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken
    )
    {
        // Disposing the body stream cancels what remains of it.
        using var body = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
        if (response.Content.Headers.ContentLength > MaxSessionAnswerBytes)
        {
            throw new InvalidOperationException("Realtime session answer exceeds the 1 MiB limit");
        }

        var decoder = Encoding.UTF8.GetDecoder();
        var buffer = new byte[16 * 1024];
        var chars = new char[Encoding.UTF8.GetMaxCharCount(buffer.Length)];
        var text = new StringBuilder();
        long bytes = 0;
        while (true)
        {
            var read = await body.ReadAsync(buffer, 0, buffer.Length, cancellationToken)
                .ConfigureAwait(false);
            if (read == 0)
            {
                var tail = decoder.GetChars(buffer, 0, 0, chars, 0, true);
                return text.Append(chars, 0, tail).ToString();
            }

            bytes += read;
            if (bytes > MaxSessionAnswerBytes)
            {
                throw new InvalidOperationException(
                    "Realtime session answer exceeds the 1 MiB limit"
                );
            }

            var count = decoder.GetChars(buffer, 0, read, chars, 0, false);
            text.Append(chars, 0, count);
        }
    }

    private static string? ParseSessionAnswer(string text)
    {
        try
        {
            using var document = SecureJson.ParseDocument(text);
            var root = document.RootElement;
            if (
                root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("sdp", out var sdp)
                || sdp.ValueKind != JsonValueKind.String
                || string.IsNullOrWhiteSpace(sdp.GetStringValue())
                || !root.TryGetProperty("sessionId", out var sessionId)
                || sessionId.ValueKind != JsonValueKind.String
                || string.IsNullOrWhiteSpace(sessionId.GetStringValue())
            )
            {
                return null;
            }

            return sdp.GetStringValue();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static JsonNode? SessionConfigToJson(RealtimeModelV4SessionConfig? config)
    {
        if (config == null)
        {
            return null;
        }

        var result = new JsonObject();
        if (config.Instructions != null)
        {
            result["instructions"] = config.Instructions;
        }

        if (config.Voice != null)
        {
            result["voice"] = config.Voice;
        }

        if (config.OutputModalities != null)
        {
            result["outputModalities"] = new JsonArray([
                .. config.OutputModalities.Select(m => (JsonNode?)JsonValue.Create(m)),
            ]);
        }

        if (config.InputAudioFormatType != null || config.InputAudioFormatRate != null)
        {
            result["inputAudioFormat"] = AudioFormat(
                config.InputAudioFormatType,
                config.InputAudioFormatRate
            );
        }

        if (config.OutputAudioFormatType != null || config.OutputAudioFormatRate != null)
        {
            result["outputAudioFormat"] = AudioFormat(
                config.OutputAudioFormatType,
                config.OutputAudioFormatRate
            );
        }

        if (config.InputAudioTranscription != null)
        {
            result["inputAudioTranscription"] = Transcription(config.InputAudioTranscription);
        }

        if (config.OutputAudioTranscription != null)
        {
            result["outputAudioTranscription"] = Transcription(config.OutputAudioTranscription);
        }

        if (config.TurnDetectionDisabled)
        {
            result["turnDetection"] = null;
        }
        else if (config.TurnDetection != null)
        {
            var detection = new JsonObject { ["type"] = config.TurnDetection.Type };
            if (config.TurnDetection.Threshold != null)
            {
                detection["threshold"] = config.TurnDetection.Threshold;
            }

            if (config.TurnDetection.SilenceDurationMs != null)
            {
                detection["silenceDurationMs"] = config.TurnDetection.SilenceDurationMs;
            }

            if (config.TurnDetection.PrefixPaddingMs != null)
            {
                detection["prefixPaddingMs"] = config.TurnDetection.PrefixPaddingMs;
            }

            result["turnDetection"] = detection;
        }

        if (config.Tools != null)
        {
            var tools = new JsonArray();
            foreach (var tool in config.Tools)
            {
                var definition = new JsonObject { ["name"] = tool.Name };
                if (tool.Description != null)
                {
                    definition["description"] = tool.Description;
                }

                definition["parameters"] = tool.Parameters.ToNode();
                tools.Add(definition);
            }

            result["tools"] = tools;
        }

        if (config.ProviderOptions != null)
        {
            result["providerOptions"] = config.ProviderOptionsNode;
        }

        return result;
    }

    private static JsonObject AudioFormat(string? type, int? rate)
    {
        var format = new JsonObject();
        if (type != null)
        {
            format["type"] = type;
        }

        if (rate != null)
        {
            format["rate"] = rate;
        }

        return format;
    }

    private static JsonObject Transcription(RealtimeModelV4AudioTranscription transcription)
    {
        var result = new JsonObject();
        if (transcription.Model != null)
        {
            result["model"] = transcription.Model;
        }

        if (transcription.Language != null)
        {
            result["language"] = transcription.Language;
        }

        if (transcription.Prompt != null)
        {
            result["prompt"] = transcription.Prompt;
        }

        return result;
    }

    private static IRealtimeMediaStreamTrack? SelectAudioTrack(IRealtimeMediaStream stream)
    {
        var live = stream
            .GetAudioTracks()
            .Where(track => track.ReadyState == RealtimeMediaStreamTrackState.Live)
            .ToList();
        return live.FirstOrDefault(track => track.Enabled && !track.Muted) ?? live.FirstOrDefault();
    }

    private static void StopTracks(IRealtimeMediaStream? stream)
    {
        if (stream == null)
        {
            return;
        }

        foreach (var track in stream.GetTracks())
        {
            // .NET-only: the startup timeout closes the session while the start function cleans up its own tracks on another thread.
            // Stopping an ended track does nothing in the browser, so skip it and stop each track once.
            if (track.ReadyState == RealtimeMediaStreamTrackState.Ended)
            {
                continue;
            }

            track.Stop();
        }
    }

    private static async Task Race(Task first, Task cancelled)
    {
        var winner = await Task.WhenAny(first, cancelled).ConfigureAwait(false);
        // The loser must not report an unobserved exception.
        _ = first.ContinueWith(static t => _ = t.Exception, TaskContinuationOptions.OnlyOnFaulted);
        await winner.ConfigureAwait(false);
    }

    private CancellationTokenSource Schedule(object state, Action action, int milliseconds)
    {
        var source = new CancellationTokenSource();
        var token = source.Token;
        void Elapsed()
        {
            lock (state)
            {
                // A callback that lost the race with Clear must not run.
                if (!token.IsCancellationRequested)
                {
                    action();
                }
            }
        }

        if (_options.ScheduleTimeout is { } schedule)
        {
            var handle = schedule(TimeSpan.FromMilliseconds(milliseconds), Elapsed);
            token.Register(handle.Dispose);
            return source;
        }

        _ = Task.Delay(milliseconds, token)
            .ContinueWith(
                _ => Elapsed(),
                CancellationToken.None,
                TaskContinuationOptions.NotOnCanceled,
                TaskScheduler.Default
            );
        return source;
    }

    private void Observe(Task task) => _options.OnTaskStarted?.Invoke(task);

    private static void Clear(ref CancellationTokenSource? timer)
    {
        Cancel(Interlocked.Exchange(ref timer, null));
    }

    private static void Cancel(CancellationTokenSource? timer)
    {
        if (timer == null)
        {
            return;
        }

        try
        {
            timer.Cancel();
        }
        finally
        {
            timer.Dispose();
        }
    }

    private async Task PlayAsync(IRealtimeAudioElement audio, Func<bool> current)
    {
        try
        {
            await audio.PlayAsync().ConfigureAwait(false);
        }
        catch (Exception error)
        {
            if (current())
            {
                _options.OnError(error);
            }
        }
    }

    private void Fail(Exception error)
    {
        lock (_state)
        {
            FailLocked(error);
        }
    }

    private void FailLocked(Exception error)
    {
        if (_finishing == Finishing.Failure)
        {
            return;
        }

        _finishing = Finishing.Failure;
        Clear(ref _finishTimer);
        var rejectStartup = _rejectStartup;
        if (rejectStartup != null)
        {
            rejectStartup(error);
            _abort?.Abort(error);
            return;
        }

        var generation = _generation;
        var drain = FinishAsync();
        NotifyClosing();
        if (generation != _generation)
        {
            return;
        }

        Observe(StopCaptureForShutdown(generation));
        if (generation != _generation)
        {
            return;
        }

        if (_options.OnFatalError != null)
        {
            _options.OnFatalError(error, drain);
            return;
        }

        void Complete()
        {
            if (generation != _generation)
            {
                return;
            }

            Dispose();
            try
            {
                _options.OnClose(null);
            }
            catch (Exception cause)
            {
                ReportCallbackError(cause);
            }
        }

        _finishTimer = Schedule(_state, Complete, 1_000);
        Observe(AwaitDrain(drain, Complete));
        try
        {
            _options.OnError(error);
        }
        catch
        {
            // Cleanup is already scheduled.
        }
    }

    private void DrainClose(Exception error)
    {
        lock (_state)
        {
            DrainCloseLocked(error);
        }
    }

    private void DrainCloseLocked(Exception error)
    {
        if (_finishing != Finishing.None)
        {
            return;
        }

        if (_rejectStartup != null)
        {
            Fail(error);
            return;
        }

        _finishing = Finishing.Close;
        var generation = _generation;

        void Complete()
        {
            if (generation != _generation || _finishing != Finishing.Close)
            {
                return;
            }

            Clear(ref _finishTimer);
            try
            {
                _options.OnClose(error);
            }
            catch (Exception cause)
            {
                ReportCallbackError(cause);
            }
            finally
            {
                if (generation == _generation)
                {
                    Dispose();
                }
            }
        }

        _finishTimer = Schedule(_state, Complete, 1_000);
        // JavaScript runs this block without interleaving. Here FinishAsync stops writing, so a send that fails on
        // another thread right after it must already find the closing notification delivered.
        NotifyClosing();
        if (generation != _generation)
        {
            return;
        }

        Observe(AwaitDrain(FinishAsync(), Complete));
        if (generation != _generation)
        {
            return;
        }

        Observe(StopCaptureForShutdown(generation));
    }

    private void NotifyClosing()
    {
        if (_closingNotified)
        {
            return;
        }

        _closingNotified = true;
        try
        {
            _options.OnClosing?.Invoke();
        }
        catch (Exception error)
        {
            ReportCallbackError(error);
        }
    }

    private async Task StopCaptureForShutdown(int generation)
    {
        try
        {
            await StopCaptureAsync().ConfigureAwait(false);
        }
        catch (Exception cause)
        {
            if (generation != _generation || _finishing != Finishing.Close)
            {
                return;
            }

            try
            {
                Fail(cause);
            }
            catch (Exception error)
            {
                ReportCallbackError(error);
            }
        }
    }

    private async Task AwaitDrain(Task drain, Action complete)
    {
        try
        {
            await drain.ConfigureAwait(false);
        }
        catch
        {
            // Transport loss still requires finalization.
        }

        try
        {
            lock (_state)
            {
                complete();
            }
        }
        catch (Exception error)
        {
            ReportCallbackError(error);
        }
    }

    private void ReportCallbackError(Exception error)
    {
        try
        {
            _options.OnError(error);
        }
        catch
        {
            // Application callbacks cannot interrupt teardown.
        }
    }

    private Task QueueSenderOperation(Func<Task> operation)
    {
        lock (_gate)
        {
            var pending = RunAfter(_senderOperations, operation);
            _senderOperations = Swallow(pending);
            return pending;
        }

        static async Task RunAfter(Task previous, Func<Task> operation)
        {
            await Task.Yield();
            await previous.ConfigureAwait(false);
            await operation().ConfigureAwait(false);
        }

        static async Task Swallow(Task task)
        {
            try
            {
                await task.ConfigureAwait(false);
            }
            catch
            {
                // The caller of the operation observes its failure.
            }
        }
    }

    private async Task DetachSender(IRealtimePeerConnection pc, IRealtimeRtpSender sender)
    {
        if (pc.ConnectionState == RealtimePeerConnectionState.Closed)
        {
            return;
        }

        try
        {
            await sender.ReplaceTrackAsync(null).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            if (pc != _pc)
            {
                return;
            }

            // A rejected detach can still transmit borrowed audio. Close the peer first.
            ClosePeer(pc);
            Fail(error);
        }
    }

    private static void ClosePeer(IRealtimePeerConnection pc)
    {
        pc.OnTrack = null;
        pc.OnConnectionStateChange = null;
        pc.OnIceConnectionStateChange = null;
        pc.OnIceGatheringStateChange = null;
        if (pc.ConnectionState != RealtimePeerConnectionState.Closed)
        {
            pc.Close();
        }
    }

    private void ObserveCapture()
    {
        var generation = _captureGeneration;
        var sender = _sender;
        var track = sender?.Track;

        void Update()
        {
            if (generation == _captureGeneration && _sender == sender)
            {
                _options.OnCapturing(
                    sender?.Track != null
                        && sender.Track.ReadyState == RealtimeMediaStreamTrackState.Live
                        && sender.Track.Enabled
                        && !sender.Track.Muted
                );
            }
        }

        if (track != null)
        {
            foreach (var type in new[] { "ended", "mute", "unmute" })
            {
                track.AddEventListener(type, Update);
                lock (_gate)
                {
                    _trackCleanups.Add(() => track.RemoveEventListener(type, Update));
                }
            }
        }

        Update();
    }

    private sealed class AbortController
    {
        private readonly CancellationTokenSource _source = new();
        private readonly TaskCompletionSource<bool> _cancelled = new(
            TaskCreationOptions.RunContinuationsAsynchronously
        );

        public AbortController()
        {
            Token = _source.Token;
            _ = _cancelled.Task.ContinueWith(
                static t => _ = t.Exception,
                TaskContinuationOptions.OnlyOnFaulted
            );
        }

        private bool _disposed;

        public Exception? Reason { get; private set; }

        public bool IsAborted => Reason != null;

        public CancellationToken Token { get; }

        public Task Cancelled => _cancelled.Task;

        public void Abort(Exception reason)
        {
            lock (_source)
            {
                if (Reason != null)
                {
                    return;
                }

                Reason = reason;
            }

            _cancelled.TrySetException(reason);
            lock (_source)
            {
                if (!_disposed)
                {
                    _source.Cancel();
                }
            }
        }

        public void Dispose()
        {
            lock (_source)
            {
                if (_disposed)
                {
                    return;
                }

                _disposed = true;
                _source.Dispose();
            }
        }
    }
}
