// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI;

/// <summary>Options of a <see cref="BrowserRealtimeLiveWebSocket"/>. Maps to the constructor options.</summary>
public sealed class BrowserRealtimeLiveWebSocketOptions
{
    /// <summary>Creates the options.</summary>
    public BrowserRealtimeLiveWebSocketOptions(
        IClientRealtimeModel model,
        Func<RealtimeModelV4ServerEvent, Task> onEvent,
        Action<Exception> onError,
        Action<Exception, Task?> onFatalError,
        Action<Exception?> onClose,
        Action<bool> onCapturing,
        Action<bool> onPlaying
    )
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
        OnEvent = onEvent ?? throw new ArgumentNullException(nameof(onEvent));
        OnError = onError ?? throw new ArgumentNullException(nameof(onError));
        OnFatalError = onFatalError ?? throw new ArgumentNullException(nameof(onFatalError));
        OnClose = onClose ?? throw new ArgumentNullException(nameof(onClose));
        OnCapturing = onCapturing ?? throw new ArgumentNullException(nameof(onCapturing));
        OnPlaying = onPlaying ?? throw new ArgumentNullException(nameof(onPlaying));
    }

    /// <summary>The model. Maps to <c>model</c>.</summary>
    public IClientRealtimeModel Model { get; }

    /// <summary>Session configuration. Never mutated. Maps to <c>sessionConfig</c>.</summary>
    public RealtimeModelV4SessionConfig? SessionConfig { get; init; }

    /// <summary>The PCM rate when the configuration sets none. Defaults to 24000. Maps to <c>sampleRate</c>.</summary>
    public int? SampleRate { get; init; }

    /// <summary>The playback buffer budget in seconds. Defaults to 2. Maps to <c>maxPlaybackBufferSeconds</c>.</summary>
    public double? MaxPlaybackBufferSeconds { get; init; }

    /// <summary>Receives each server event. Maps to <c>onEvent</c>.</summary>
    public Func<RealtimeModelV4ServerEvent, Task> OnEvent { get; }

    /// <summary>Receives recoverable errors. Maps to <c>onError</c>.</summary>
    public Action<Exception> OnError { get; }

    /// <summary>Receives fatal errors with the drain of accepted events. Maps to <c>onFatalError</c>.</summary>
    public Action<Exception, Task?> OnFatalError { get; }

    /// <summary>Called when the connection starts closing. Maps to <c>onClosing</c>.</summary>
    public Action? OnClosing { get; init; }

    /// <summary>Called when the connection closed. Maps to <c>onClose</c>.</summary>
    public Action<Exception?> OnClose { get; }

    /// <summary>Receives capture state changes. Maps to <c>onCapturing</c>.</summary>
    public Action<bool> OnCapturing { get; }

    /// <summary>Receives playback state changes. Maps to <c>onPlaying</c>.</summary>
    public Action<bool> OnPlaying { get; }

    /// <summary>The audio APIs. Needed unless <see cref="AudioFactory"/> is set. .NET-only.</summary>
    public RealtimeAudioEnvironment? AudioEnvironment { get; init; }

    /// <summary>
    /// Creates the audio. Defaults to <see cref="BrowserRealtimeAudio"/>. .NET-only seam. The audio must stay usable
    /// after <c>Dispose</c>: <see cref="BrowserRealtimeLiveWebSocket.Prepare"/> disposes it before every connection, as
    /// upstream's <c>prepare</c> does.
    /// </summary>
    public BrowserRealtimeAudioFactory? AudioFactory { get; init; }

    /// <summary>Creates the transport. Defaults to <see cref="BrowserRealtimeTransport"/>. .NET-only seam.</summary>
    public BrowserRealtimeTransportFactory? TransportFactory { get; init; }

    /// <summary>Opens the socket. Defaults to a <see cref="System.Net.WebSockets.ClientWebSocket"/>. .NET-only seam.</summary>
    public Func<string, IReadOnlyList<string>?, IRealtimeWebSocket>? CreateWebSocket { get; init; }

    /// <summary>The <c>ScheduleTimeout</c> of the transport. .NET-only seam for testing.</summary>
    internal Func<TimeSpan, Action, IDisposable>? ScheduleTimeout { get; init; }
}

/// <summary>Arguments of <see cref="BrowserRealtimeLiveWebSocket.Prepare"/>. Maps to the options of <c>prepare</c>.</summary>
public class BrowserRealtimeLivePrepareOptions
{
    /// <summary>Caller-owned media. Its tracks are never stopped. Maps to <c>stream</c>.</summary>
    public IRealtimeMediaStream? Stream { get; init; }

    /// <summary>Whether to capture the microphone. Defaults to true. Maps to <c>capture</c>.</summary>
    public bool? Capture { get; init; }
}

/// <summary>Arguments of <see cref="BrowserRealtimeLiveWebSocket.Connect"/>. Maps to the options of <c>connect</c>.</summary>
public sealed class BrowserRealtimeLiveConnectOptions : BrowserRealtimeLivePrepareOptions
{
    /// <summary>The relay URL. Maps to <c>url</c>.</summary>
    public string Url { get; init; } = string.Empty;

    /// <summary>The subprotocols of the relay. Maps to <c>protocols</c>.</summary>
    public IReadOnlyList<string>? Protocols { get; init; }
}

/// <summary>Continuous PCM16 audio-chunk media over a WebSocket relay or client-secret connection. Maps to <c>BrowserRealtimeLiveWebSocket</c>.</summary>
public sealed class BrowserRealtimeLiveWebSocket : IDisposable
{
    private const int MaxPendingAudio = 8;

    private readonly BrowserRealtimeLiveWebSocketOptions _options;
    private readonly IBrowserRealtimeTransport _transport;
    private readonly IBrowserRealtimeAudio _audio;
    private readonly RealtimeModelV4SessionConfig _config;
    private int _generation;
    private volatile bool _ready;
    private volatile bool _capturingStarted;
    private IRealtimeMediaStream? _stream;
    private readonly object _pendingGate = new();
    private int _pendingAudio;
    private int _captureGeneration;
    private volatile bool _captureEnabled = true;

    /// <summary>Creates the Live WebSocket.</summary>
    public BrowserRealtimeLiveWebSocket(BrowserRealtimeLiveWebSocketOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        var source = options.SessionConfig;
        var sampleRate = source?.InputAudioFormatRate
            ?? source?.OutputAudioFormatRate
            ?? options.SampleRate
            ?? 24000;
        var type = source?.InputAudioFormatType ?? source?.OutputAudioFormatType ?? "audio/pcm";
        _config = CopyConfig(source);
        _config.InputAudioFormatType = source?.InputAudioFormatType ?? type;
        _config.InputAudioFormatRate = source?.InputAudioFormatRate ?? sampleRate;
        _config.OutputAudioFormatType = source?.OutputAudioFormatType ?? type;
        _config.OutputAudioFormatRate = source?.OutputAudioFormatRate ?? sampleRate;

        var transportOptions = new BrowserRealtimeTransportOptions(
            options.Model,
            options.OnEvent,
            options.OnError,
            options.OnClose
        )
        {
            OnFatalError = options.OnFatalError,
            OnClosing = () =>
            {
                var generation = Volatile.Read(ref _generation);
                options.OnClosing?.Invoke();
                if (generation == Volatile.Read(ref _generation))
                {
                    StopCapture();
                }
            },
            CreateWebSocket = options.CreateWebSocket,
            ScheduleTimeout = options.ScheduleTimeout,
        };
        _transport = (options.TransportFactory ?? (o => new BrowserRealtimeTransport(o)))(
            transportOptions
        );
        var audioOptions = new BrowserRealtimeAudioOptions
        {
            CaptureSampleRate = _config.InputAudioFormatRate ?? sampleRate,
            PlaybackSampleRate = _config.OutputAudioFormatRate ?? sampleRate,
            MaxPlaybackSeconds = options.MaxPlaybackBufferSeconds ?? 2,
            OnAudio = SendAudio,
            OnError = options.OnError,
            OnCapturingChange = options.OnCapturing,
            OnPlayingChange = options.OnPlaying,
            Environment = options.AudioEnvironment,
        };
        try
        {
            _audio = (options.AudioFactory ?? (o => new BrowserRealtimeAudio(o)))(audioOptions);
        }
        catch
        {
            _transport.Dispose();
            throw;
        }
    }

    /// <summary>Opens the relay, after <see cref="Prepare"/>. Maps to <c>connect</c>.</summary>
    public void Connect(BrowserRealtimeLiveConnectOptions options)
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var generation = Prepare(options);
        if (generation != Volatile.Read(ref _generation))
        {
            return;
        }

        Open(
            new BrowserRealtimeConnectOptions
            {
                Mode = "relay",
                Url = options.Url,
                Protocols = options.Protocols,
            }
        );
    }

    /// <summary>Resets media and primes playback; call while still in the user gesture. Maps to <c>prepare</c>.</summary>
    public int Prepare(BrowserRealtimeLivePrepareOptions options)
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var generation = Volatile.Read(ref _generation) + 1;
        Dispose();
        if (generation != Volatile.Read(ref _generation))
        {
            return generation;
        }

        foreach (
            var (type, rate) in new[]
            {
                (_config.InputAudioFormatType, _config.InputAudioFormatRate),
                (_config.OutputAudioFormatType, _config.OutputAudioFormatRate),
            }
        )
        {
            if (type != "audio/pcm")
            {
                throw new UnsupportedFunctionalityException(
                    "Continuous browser WebSocket audio supports PCM16 only",
                    "'Continuous browser WebSocket audio supports PCM16 only' functionality not supported."
                );
            }

            if (rate == null || rate < 8000 || rate > 96000)
            {
                throw new InvalidOperationException("Invalid realtime PCM sample rate");
            }
        }

        _stream = options.Stream;
        _captureEnabled = options.Capture != false;
        // Create/resume playback while connect is still in the caller's user gesture.
        _audio.EnsurePlaybackContext();
        _ = ResumePlaybackOnPrepareAsync(generation);
        return generation;
    }

    /// <summary>Opens the socket through an application relay or with a client secret. Maps to <c>open</c>.</summary>
    public void Open(BrowserRealtimeConnectOptions connection)
    {
        if (connection == null)
        {
            throw new ArgumentNullException(nameof(connection));
        }

        _transport.Connect(
            new BrowserRealtimeConnectOptions
            {
                Mode = connection.Mode,
                Url = connection.Url,
                Token = connection.Token,
                Protocols = connection.Protocols,
                OnOpen = () =>
                    _transport.SendEvent(
                        new RealtimeModelV4ClientEvent(
                            (_options.Model as ICapableRealtimeModel)?.Capabilities?.Startup
                                ?? "session-update"
                        )
                        {
                            Config = _config,
                        }
                    ),
            }
        );
    }

    /// <summary>Starts the microphone once the provider is ready. Maps to <c>startCapture</c>.</summary>
    public void StartCapture()
    {
        _ready = true;
        if (!_captureEnabled || _capturingStarted)
        {
            return;
        }

        _ = ResumeCaptureReportingAsync();
    }

    /// <summary>Starts or restarts the microphone. Maps to <c>resumeCapture</c>.</summary>
    public async Task ResumeCapture(IRealtimeMediaStream? suppliedStream = null)
    {
        var generation = Volatile.Read(ref _captureGeneration) + 1;
        StopCapture();
        if (generation != Volatile.Read(ref _captureGeneration))
        {
            return;
        }

        _ready = true;
        _capturingStarted = true;
        _captureEnabled = true;
        if (suppliedStream != null)
        {
            _stream = suppliedStream;
        }

        var supplied = _stream;
        var stream = supplied ?? await GetUserMediaAsync().ConfigureAwait(false);
        if (generation != Volatile.Read(ref _captureGeneration) || !_ready)
        {
            if (supplied == null)
            {
                StopTracks(stream);
            }

            return;
        }

        if (
            !stream
                .GetAudioTracks()
                .Any(track => track.ReadyState == RealtimeMediaStreamTrackState.Live)
        )
        {
            if (supplied == null)
            {
                StopTracks(stream);
            }

            throw new InvalidOperationException("Realtime requires a live audio track");
        }

        try
        {
            _audio.StartCapture(stream, supplied == null);
        }
        catch
        {
            _capturingStarted = false;
            throw;
        }
    }

    /// <summary>Sends a client event. Maps to <c>sendEvent</c>.</summary>
    public Task SendEvent(RealtimeModelV4ClientEvent clientEvent, Func<bool>? shouldSend = null)
    {
        if (clientEvent == null)
        {
            throw new ArgumentNullException(nameof(clientEvent));
        }

        if (clientEvent.Type == "session-update" && clientEvent.Config is { } update)
        {
            if (
                Changes(
                    update.InputAudioFormatType,
                    update.InputAudioFormatRate,
                    _config.InputAudioFormatType,
                    _config.InputAudioFormatRate
                )
                || Changes(
                    update.OutputAudioFormatType,
                    update.OutputAudioFormatRate,
                    _config.OutputAudioFormatType,
                    _config.OutputAudioFormatRate
                )
            )
            {
                throw new InvalidOperationException(
                    "Changing Live WebSocket audio format requires reconnecting"
                );
            }
        }

        return _transport.SendEvent(clientEvent, shouldSend);
    }

    /// <summary>Plays a base64 encoded PCM16 chunk. Maps to <c>playAudio</c>.</summary>
    public void PlayAudio(string audio)
    {
        try
        {
            _audio.PlayAudio(audio);
        }
        catch (Exception error)
        {
            _options.OnError(error);
        }
    }

    /// <summary>Stops playback. Maps to <c>stopPlayback</c>.</summary>
    public void StopPlayback() => _audio.StopPlayback();

    /// <summary>Resumes paused playback at the live edge. Maps to <c>resumePlayback</c>.</summary>
    public Task ResumePlayback() => _audio.ResumePlaybackAsync();

    /// <summary>Stops the microphone. Maps to <c>stopCapture</c>.</summary>
    public void StopCapture()
    {
        Interlocked.Increment(ref _captureGeneration);
        _ready = false;
        _capturingStarted = false;
        _captureEnabled = false;
        _audio.StopCapture();
    }

    /// <summary>Drains accepted incoming events. Maps to <c>finish</c>.</summary>
    public Task Finish() => _transport.Finish();

    /// <summary>Releases the connection and media. Maps to <c>dispose</c>.</summary>
    public void Dispose()
    {
        lock (_pendingGate)
        {
            Interlocked.Increment(ref _generation);
        }

        try
        {
            StopCapture();
        }
        finally
        {
            DisposeCore();
        }
    }

    private void DisposeCore()
    {
        _ready = false;
        _capturingStarted = false;
        lock (_pendingGate)
        {
            _pendingAudio = 0;
        }

        _stream = null;
        try
        {
            _transport.Disconnect();
        }
        finally
        {
            _audio.Dispose();
        }
    }

    private int PendingAudio
    {
        get
        {
            lock (_pendingGate)
            {
                return _pendingAudio;
            }
        }
    }

    private static bool Changes(string? type, int? rate, string? currentType, int? currentRate) =>
        (type != null || rate != null)
        && (type != currentType || (rate != null && rate != currentRate));

    private static void StopTracks(IRealtimeMediaStream stream)
    {
        foreach (var track in stream.GetTracks())
        {
            track.Stop();
        }
    }

    private static RealtimeModelV4SessionConfig CopyConfig(RealtimeModelV4SessionConfig? source) =>
        new()
        {
            Instructions = source?.Instructions,
            Voice = source?.Voice,
            OutputModalities = source?.OutputModalities,
            InputAudioFormatType = source?.InputAudioFormatType,
            InputAudioFormatRate = source?.InputAudioFormatRate,
            OutputAudioFormatType = source?.OutputAudioFormatType,
            OutputAudioFormatRate = source?.OutputAudioFormatRate,
            InputAudioTranscription = source?.InputAudioTranscription,
            OutputAudioTranscription = source?.OutputAudioTranscription,
            TurnDetection = source?.TurnDetection,
            TurnDetectionDisabled = source?.TurnDetectionDisabled ?? false,
            Tools = source?.Tools,
            ProviderOptions = source?.ProviderOptions,
        };

    private async Task<IRealtimeMediaStream> GetUserMediaAsync()
    {
        var getUserMedia = _options.AudioEnvironment?.GetUserMediaAsync
            ?? throw new UnsupportedFunctionalityException(
                "getUserMedia",
                "Realtime capture needs a caller-supplied stream or an audio environment with GetUserMediaAsync in .NET"
            );
        return await getUserMedia().ConfigureAwait(false);
    }

    private async Task ResumePlaybackOnPrepareAsync(int generation)
    {
        try
        {
            await _audio.ResumePlaybackAsync().ConfigureAwait(false);
        }
        catch (Exception error)
        {
            if (generation == Volatile.Read(ref _generation))
            {
                _options.OnError(error);
            }
        }
    }

    private async Task ResumeCaptureReportingAsync()
    {
        try
        {
            await ResumeCapture().ConfigureAwait(false);
        }
        catch (Exception error)
        {
            _options.OnError(error);
        }
    }

    private void SendAudio(string audio)
    {
        if (!_ready || !_transport.IsOpen)
        {
            return;
        }

        if (PendingAudio >= MaxPendingAudio)
        {
            _transport.Fail(new InvalidOperationException("Realtime audio send queue is full"));
            return;
        }

        var generation = Volatile.Read(ref _generation);
        Task sent;
        try
        {
            sent = _transport.SendEvent(
                new RealtimeModelV4ClientEvent("input-audio-append") { Audio = audio },
                null,
                true
            );
        }
        catch
        {
            if (!_ready || !_transport.IsOpen)
            {
                return;
            }

            throw;
        }

        lock (_pendingGate)
        {
            _pendingAudio++;
        }

        _ = ObserveSendAsync(sent, generation);
    }

    private async Task ObserveSendAsync(Task sent, int generation)
    {
        try
        {
            await sent.ConfigureAwait(false);
            lock (_pendingGate)
            {
                if (generation == Volatile.Read(ref _generation))
                {
                    _pendingAudio--;
                }
            }
        }
        catch (Exception error)
        {
            if (generation == Volatile.Read(ref _generation) && _ready && _transport.IsOpen)
            {
                _options.OnFatalError(error, null);
            }
        }
    }
}
