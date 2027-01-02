// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mistral;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI;

/// <summary>Application endpoints for token, SDP, provider-managed, or relay connections. Maps to <c>RealtimeSessionOptions.api</c>.</summary>
public sealed class RealtimeSessionApi
{
    /// <summary>Token endpoint (client-secret WebSocket). Maps to <c>token</c>.</summary>
    public string? Token { get; init; }

    /// <summary>SDP endpoint (WebRTC). Maps to <c>session</c>.</summary>
    public string? Session { get; init; }

    /// <summary>Provider-managed endpoint. Maps to <c>provider</c>.</summary>
    public string? Provider { get; init; }

    /// <summary>Relay WebSocket URL. Maps to <c>websocket</c>.</summary>
    public string? Websocket { get; init; }

    /// <summary>Relay subprotocols. Maps to <c>protocols</c>.</summary>
    public IReadOnlyList<string>? Protocols { get; init; }
}

/// <summary>A tool call the model requested. Maps to <c>toolCall</c> of <c>onToolCall</c>.</summary>
public sealed class RealtimeToolCall
{
    /// <summary>Creates a tool call.</summary>
    public RealtimeToolCall(string toolCallId, string toolName, JsonElement? args)
    {
        ToolCallId = toolCallId;
        ToolName = toolName;
        Args = args;
    }

    /// <summary>The call id. Maps to <c>toolCallId</c>.</summary>
    public string ToolCallId { get; }

    /// <summary>The tool name. Maps to <c>toolName</c>.</summary>
    public string ToolName { get; }

    /// <summary>The parsed arguments. Maps to <c>args</c>.</summary>
    public JsonElement? Args { get; }
}

/// <summary>The argument of <c>onToolCall</c>. Maps to <c>{ toolCall }</c>.</summary>
public sealed class RealtimeToolCallArgs
{
    /// <summary>Creates the argument.</summary>
    public RealtimeToolCallArgs(RealtimeToolCall toolCall)
    {
        ToolCall = toolCall;
    }

    /// <summary>The requested call. Maps to <c>toolCall</c>.</summary>
    public RealtimeToolCall ToolCall { get; }
}

/// <summary>Arguments of <see cref="AbstractRealtimeSession.Connect"/>. Maps to <c>connect</c> options.</summary>
public sealed class RealtimeConnectOptions
{
    /// <summary>A caller-owned media stream. Maps to <c>stream</c>.</summary>
    public RealtimeModelV4MediaStream? Stream { get; init; }

    /// <summary>Whether to capture. Maps to <c>capture</c>.</summary>
    public bool? Capture { get; init; }
}

/// <summary>Creates the audio of a session. Maps to <c>new BrowserRealtimeAudio(options)</c>.</summary>
public delegate IBrowserRealtimeAudio BrowserRealtimeAudioFactory(
    BrowserRealtimeAudioOptions options
);

/// <summary>Maps to <c>RealtimeSessionOptions</c>.</summary>
public sealed class RealtimeSessionOptions
{
    /// <summary>Creates the options.</summary>
    public RealtimeSessionOptions(IClientRealtimeModel model, RealtimeSessionApi api)
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
        Api = api ?? throw new ArgumentNullException(nameof(api));
    }

    /// <summary>The model. Maps to <c>model</c>.</summary>
    public IClientRealtimeModel Model { get; }

    /// <summary>The application endpoints. Maps to <c>api</c>.</summary>
    public RealtimeSessionApi Api { get; }

    /// <summary>The session configuration. Maps to <c>sessionConfig</c>.</summary>
    public RealtimeModelV4SessionConfig? SessionConfig { get; init; }

    /// <summary>The audio sample rate. Maps to <c>sampleRate</c>.</summary>
    public int? SampleRate { get; init; }

    /// <summary>The bound on retained events. Maps to <c>maxEvents</c>.</summary>
    public int? MaxEvents { get; init; }

    /// <summary>Maximum time to establish transport and receive readiness. Default: 30s. Maps to <c>startupTimeoutMs</c>.</summary>
    public int? StartupTimeoutMs { get; init; }

    /// <summary>Maximum wait for final usage after close(). Default: 15s. Maps to <c>closeTimeoutMs</c>.</summary>
    public int? CloseTimeoutMs { get; init; }

    /// <summary>WebRTC peer disconnect recovery grace period. Default: 5s. Maps to <c>rtcDisconnectTimeoutMs</c>.</summary>
    public int? RtcDisconnectTimeoutMs { get; init; }

    /// <summary>Continuous PCM only: playback budget in seconds. Default: 2. Maps to <c>maxPlaybackBufferSeconds</c>.</summary>
    public double? MaxPlaybackBufferSeconds { get; init; }

    /// <summary>Handles tool calls; null means the result is submitted later. Maps to <c>onToolCall</c>.</summary>
    public Func<RealtimeToolCallArgs, Task<JsonElement?>>? OnToolCall { get; init; }

    /// <summary>Receives each server event. Maps to <c>onEvent</c>.</summary>
    public Action<RealtimeModelV4ServerEvent>? OnEvent { get; init; }

    /// <summary>
    /// Receives each server event and returns a task whose failure is reported as an error. .NET has no
    /// <c>Promise.resolve(onEvent(event))</c>: upstream observes the promise an <c>onEvent</c> callback returns, so an
    /// asynchronous callback takes this property.
    /// </summary>
    public Func<RealtimeModelV4ServerEvent, Task>? OnEventAsync { get; init; }

    /// <summary>Receives errors. Maps to <c>onError</c>.</summary>
    public Action<Exception>? OnError { get; init; }

    /// <summary>
    /// The audio APIs of the continuous (Live) transport and of <see cref="BrowserRealtimeAudio"/>: audio contexts and
    /// the microphone. .NET-only: the browser provides them as globals.
    /// </summary>
    public RealtimeAudioEnvironment? AudioEnvironment { get; init; }

    /// <summary>Opens the WebSocket. Defaults to a <see cref="System.Net.WebSockets.ClientWebSocket"/>. .NET-only seam for testing.</summary>
    public Func<string, IReadOnlyList<string>?, IRealtimeWebSocket>? CreateWebSocket { get; init; }

    /// <summary>Creates the WebSocket transport. Defaults to <see cref="BrowserRealtimeTransport"/>. .NET-only seam for testing.</summary>
    public BrowserRealtimeTransportFactory? TransportFactory { get; init; }

    /// <summary>Creates the audio. Without it the session does no local audio. .NET-only: .NET has no browser audio.</summary>
    public BrowserRealtimeAudioFactory? AudioFactory { get; init; }

    /// <summary>The client used to fetch the setup. .NET-only: dependency injection.</summary>
    public HttpClient? HttpClient { get; init; }

    /// <summary>
    /// The browser APIs a WebRTC session (<c>api.Session</c>) uses. A .NET-only concern: <c>RTCPeerConnection</c>,
    /// <c>getUserMedia</c>, the audio element and <c>fetch</c> have no .NET counterpart.
    /// </summary>
    public RealtimeWebRTCEnvironment? WebRTCEnvironment { get; init; }

    /// <summary>
    /// Schedules the timers of the session and its transports and returns a handle that cancels one. Stands in for the
    /// global <c>setTimeout</c>, so a test can use a fake clock. .NET-only seam for testing.
    /// </summary>
    internal Func<TimeSpan, Action, IDisposable>? ScheduleTimeout { get; init; }
}

/// <summary>A realtime session over a model. Maps to <c>AbstractRealtimeSession</c>.</summary>
public abstract class AbstractRealtimeSession : IDisposable
{
    private static readonly HttpClient s_httpClient = new();

    private readonly object _gate = new();
    private readonly RealtimeSessionOptions _options;
    private readonly RealtimeModelV4Capabilities? _capabilities;
    private readonly bool _sessionLifecycle;
    private readonly bool _continuous;
    private readonly HashSet<string> _toolCallsInResponse = [];
    private readonly HashSet<string> _submittedToolOutputs = [];
    private RealtimeEventReducer _reducer;
    private RealtimeAttempt? _attempt;
    private RealtimeCommandTracker? _commands;
    private readonly object _stateGate = new();
    private int _publication;
    private IBrowserRealtimeTransport? _transport;
    private BrowserRealtimeLiveWebSocket? _pcm;
    private IBrowserRealtimeAudio? _audio;
    private BrowserRealtimeWebRTC? _rtc;
    private IRealtimeModelV4Transport? _providerTransport;
    private RealtimeModelV4MediaStream? _suppliedStream;
    private int _captureGeneration;
    private bool _captureRequested;
    private bool _responseToolCallsClosed;

    /// <summary>Creates a session.</summary>
    protected AbstractRealtimeSession(RealtimeSessionOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _capabilities = (options.Model as ICapableRealtimeModel)?.Capabilities;
        _sessionLifecycle =
            _capabilities?.Startup == "session-start"
            || _capabilities?.Finalization == "session-close";
        _continuous = _capabilities?.Conversation == "continuous";
        MaxEvents = options.MaxEvents ?? 500;
        if (MaxEvents < 1)
        {
            throw new InvalidOperationException("maxEvents must be a positive integer");
        }

        foreach (
            var timeout in new[]
            {
                options.StartupTimeoutMs ?? 30_000,
                options.CloseTimeoutMs ?? 15_000,
                options.RtcDisconnectTimeoutMs ?? 5_000,
            }
        )
        {
            if (timeout <= 0)
            {
                throw new InvalidOperationException(
                    "Realtime timeouts must be positive finite timer durations"
                );
            }
        }

        var budget = options.MaxPlaybackBufferSeconds ?? 2;
        if (double.IsNaN(budget) || double.IsInfinity(budget) || budget <= 0)
        {
            throw new InvalidOperationException(
                "maxPlaybackBufferSeconds must be positive and finite"
            );
        }

        _reducer = new RealtimeEventReducer(MaxEvents);
        OnToolCall = options.OnToolCall;
        OnEvent = options.OnEvent;
        OnEventAsync = options.OnEventAsync;
        OnError = options.OnError;
    }

    /// <summary>Handles tool calls. Maps to <c>onToolCall</c>.</summary>
    public Func<RealtimeToolCallArgs, Task<JsonElement?>>? OnToolCall { get; set; }

    /// <summary>Receives each server event. Maps to <c>onEvent</c>.</summary>
    public Action<RealtimeModelV4ServerEvent>? OnEvent { get; set; }

    /// <summary>Receives each server event; see <see cref="RealtimeSessionOptions.OnEventAsync"/>.</summary>
    public Func<RealtimeModelV4ServerEvent, Task>? OnEventAsync { get; set; }

    /// <summary>Receives errors. Maps to <c>onError</c>.</summary>
    public Action<Exception>? OnError { get; set; }

    /// <summary>The current state. Maps to <c>state</c>.</summary>
    protected RealtimeState State { get; private set; } =
        RealtimeEventReducer.CreateInitialRealtimeState();

    /// <summary>The bound on retained events. Maps to <c>maxEvents</c>.</summary>
    protected int MaxEvents { get; set; }

    /// <summary>Opens the connection. Maps to <c>connect</c>.</summary>
    public async Task Connect(RealtimeConnectOptions? connectOptions = null)
    {
        if (_attempt?.Active == true)
        {
            throw new InvalidOperationException("Realtime session is already active");
        }

        var attempt = new RealtimeAttempt(_options.ScheduleTimeout);
        _attempt = attempt;
        bool Current() => _attempt == attempt && attempt.Active;
        try
        {
            UpdateState(s => s with { Status = RealtimeStatus.Connecting });
            if (!Current())
            {
                return;
            }

            ValidateConnection();
            var model = _options.Model;
            var api = _options.Api;
            var sessionConfig = _options.SessionConfig;
            if (connectOptions?.Capture == false)
            {
                StopAudioCapture();
            }

            if (!Current())
            {
                return;
            }

            if (connectOptions?.Stream != null && connectOptions.Stream != _suppliedStream)
            {
                if (
                    _captureRequested
                    && !_sessionLifecycle
                    && !_continuous
                    && api.Session == null
                    && api.Provider == null
                )
                {
                    StartAudioCapture(connectOptions.Stream);
                }
                else
                {
                    _suppliedStream = connectOptions.Stream;
                }
            }

            if (!Current())
            {
                return;
            }

            _reducer = new RealtimeEventReducer(MaxEvents);
            lock (_gate)
            {
                _toolCallsInResponse.Clear();
                _submittedToolOutputs.Clear();
            }

            _responseToolCallsClosed = false;
            if (_sessionLifecycle)
            {
                UpdateState(s => s with { Session = RealtimeSessionState.CreateSessionState() });
            }

            if (!Current())
            {
                return;
            }

            _commands = new RealtimeCommandTracker(clientEvent =>
            {
                bool Writable() =>
                    Current()
                    && !attempt.TransportClosing
                    && attempt.Cause == null
                    && (!attempt.Closing || clientEvent.Type == "session-close");
                if (!Writable())
                {
                    throw new InvalidOperationException("Realtime connection is closed");
                }

                return SendTransport(clientEvent, Writable);
            });
            attempt.Timer("startup", _options.StartupTimeoutMs ?? 30_000, () =>
            {
                if (Current())
                {
                    Fail(new InvalidOperationException("Realtime session startup timed out"));
                }
            });
            var reportedTransportErrors = attempt.ReportedTransportErrors;

            async Task OnServerEvent(RealtimeModelV4ServerEvent serverEvent)
            {
                if (!Current())
                {
                    return;
                }

                try
                {
                    await HandleServerEvent(serverEvent, attempt).ConfigureAwait(false);
                }
                catch (Exception error)
                {
                    if (Current())
                    {
                        Fail(error, FinishTransport());
                    }
                }
            }

            void OnErrorCallback(Exception error)
            {
                if (Current())
                {
                    lock (reportedTransportErrors)
                    {
                        reportedTransportErrors.Add(error);
                    }

                    ReportError(error, attempt);
                }
            }

            void OnFatalError(Exception error, Task? drain)
            {
                if (Current())
                {
                    Fail(error, drain);
                }
            }

            void OnClosing()
            {
                if (!Current())
                {
                    return;
                }

                attempt.BeginClose();
                attempt.TransportClosing = true;
                attempt.ClearTimer("startup");
                attempt.ClearTimer("close");
                StopAudioCapture();
                if (!Current())
                {
                    return;
                }

                UpdateState(s =>
                    s with
                    {
                        Status =
                            attempt.Cause == null ? RealtimeStatus.Closing : RealtimeStatus.Error,
                    }
                );
            }

            void OnClose(Exception? error)
            {
                if (!Current())
                {
                    return;
                }

                var finalizationConfirmed =
                    _capabilities?.Finalization == "session-close"
                    && State.Session?.Finalization == RealtimeFinalization.Confirmed;
                // Local media can close before remote cleanup settles. The provider's
                // close promise and its deadline own completion during shutdown.
                if (api.Provider != null && attempt.Closing)
                {
                    if (
                        error != null
                        && !finalizationConfirmed
                        && reportedTransportErrors.Add(error)
                    )
                    {
                        ReportError(error, attempt);
                    }

                    return;
                }

                if (error != null && !finalizationConfirmed)
                {
                    Fail(error, null, !reportedTransportErrors.Contains(error));
                }
                else if (!attempt.Ready && !finalizationConfirmed)
                {
                    Fail(
                        new InvalidOperationException(
                            "Realtime connection closed before becoming ready"
                        )
                    );
                }
                else
                {
                    Disconnect();
                }
            }

            if (api.Provider != null)
            {
                var transport = ((IProviderTransportRealtimeModel)model).CreateTransport(
                    new RealtimeModelV4TransportOptions(
                        OnServerEvent,
                        OnErrorCallback,
                        OnFatalError,
                        OnClose,
                        isCapturing =>
                        {
                            if (Current())
                            {
                                UpdateState(s => s with { IsCapturing = isCapturing });
                            }
                        },
                        isPlaying =>
                        {
                            if (Current())
                            {
                                UpdateState(s => s with { IsPlaying = isPlaying });
                            }
                        }
                    )
                );
                if (!Current())
                {
                    transport.Dispose();
                    return;
                }

                _providerTransport = transport;
                await transport
                    .ConnectAsync(
                        new RealtimeModelV4TransportConnectOptions
                        {
                            Api = api.Provider,
                            SessionConfig = sessionConfig,
                            Stream = connectOptions?.Stream,
                            Capture = connectOptions?.Capture,
                            AbortSignal = attempt.AbortSignal,
                        }
                    )
                    .ConfigureAwait(false);
            }
            else if (api.Session != null)
            {
                var environment = _options.WebRTCEnvironment
                    ?? throw new InvalidOperationException(
                        "Realtime WebRTC sessions need the browser APIs in WebRTCEnvironment"
                    );
                var rtc = new BrowserRealtimeWebRTC(
                    new BrowserRealtimeWebRTCOptions(
                        _options.Model,
                        OnServerEvent,
                        OnErrorCallback,
                        OnClose,
                        isCapturing =>
                        {
                            if (Current())
                            {
                                UpdateState(s => s with { IsCapturing = isCapturing });
                            }
                        },
                        isPlaying =>
                        {
                            if (Current())
                            {
                                UpdateState(s => s with { IsPlaying = isPlaying });
                            }
                        },
                        environment
                    )
                    {
                        OnFatalError = OnFatalError,
                        OnClosing = OnClosing,
                        DisconnectTimeoutMs = _options.RtcDisconnectTimeoutMs,
                        ScheduleTimeout = _options.ScheduleTimeout,
                        OnTaskStarted = Observe,
                    }
                );
                _rtc = rtc;
                await rtc.ConnectAsync(
                        new BrowserRealtimeWebRTCConnectOptions(
                            api.Session,
                            _options.StartupTimeoutMs ?? 30_000
                        )
                        {
                            SessionConfig = sessionConfig,
                            Stream = AsWebRTCStream(connectOptions?.Stream),
                            Capture = connectOptions?.Capture != false,
                        }
                    )
                    .ConfigureAwait(false);
            }
            else if (_continuous)
            {
                var pcm = new BrowserRealtimeLiveWebSocket(
                    new BrowserRealtimeLiveWebSocketOptions(
                        _options.Model,
                        OnServerEvent,
                        OnErrorCallback,
                        OnFatalError,
                        OnClose,
                        isCapturing =>
                        {
                            if (Current())
                            {
                                UpdateState(s => s with { IsCapturing = isCapturing });
                            }
                        },
                        isPlaying =>
                        {
                            if (Current())
                            {
                                UpdateState(s => s with { IsPlaying = isPlaying });
                            }
                        }
                    )
                    {
                        SessionConfig = sessionConfig,
                        SampleRate = _options.SampleRate,
                        MaxPlaybackBufferSeconds = _options.MaxPlaybackBufferSeconds,
                        OnClosing = OnClosing,
                        AudioEnvironment = _options.AudioEnvironment,
                        AudioFactory = _options.AudioFactory,
                        TransportFactory = _options.TransportFactory,
                        CreateWebSocket = _options.CreateWebSocket,
                        ScheduleTimeout = _options.ScheduleTimeout,
                    }
                );
                // Publishing the PCM and opening it are one step with retirement: Disconnect swaps _pcm and retires
                // the attempt under the same lock, so it either sees this PCM or the attempt is already retired.
                var published = false;
                lock (_gate)
                {
                    if (Current())
                    {
                        _pcm = pcm;
                        published = true;
                        if (api.Websocket != null)
                        {
                            pcm.Connect(
                                new BrowserRealtimeLiveConnectOptions
                                {
                                    Url = api.Websocket,
                                    Protocols = api.Protocols,
                                    Stream = AsAudioStream(connectOptions?.Stream),
                                    Capture = connectOptions?.Capture,
                                }
                            );
                        }
                        else if (api.Token != null)
                        {
                            pcm.Prepare(
                                new BrowserRealtimeLivePrepareOptions
                                {
                                    Stream = AsAudioStream(connectOptions?.Stream),
                                    Capture = connectOptions?.Capture,
                                }
                            );
                        }
                    }
                }

                if (!published)
                {
                    pcm.Dispose();
                    return;
                }

                if (api.Websocket == null && api.Token != null)
                {
                    var setup = await FetchRealtimeSetup(api.Token, sessionConfig, attempt)
                        .ConfigureAwait(false);
                    if (setup == null || !Current() || _pcm != pcm)
                    {
                        return;
                    }

                    if (setup.Tools is { Count: > 0 })
                    {
                        throw UnsupportedTransport(
                            "Realtime setup tools for continuous sessions; client delegation is application-owned"
                        );
                    }

                    lock (_gate)
                    {
                        if (!Current() || _pcm != pcm)
                        {
                            return;
                        }

                        pcm.Open(
                            new BrowserRealtimeConnectOptions
                            {
                                Mode = "client-secret",
                                Token = setup.Token,
                                Url = setup.Url,
                            }
                        );
                    }
                }
            }
            else
            {
                EnsureAudio();
                var config = sessionConfig ?? new RealtimeModelV4SessionConfig();
                string? token = null;
                var url = api.Websocket;
                if (api.Token != null)
                {
                    var setup = await FetchRealtimeSetup(api.Token, sessionConfig, attempt)
                        .ConfigureAwait(false);
                    if (setup == null)
                    {
                        return;
                    }

                    token = setup.Token;
                    url = setup.Url;
                    config = WithTools(sessionConfig, setup.Tools);
                }

                if (url == null)
                {
                    throw new InvalidOperationException("Realtime WebSocket URL is missing");
                }

                if (api.Token != null && token == null)
                {
                    throw new InvalidOperationException(
                        "Realtime client-secret connection requires a token"
                    );
                }

                EnsureAudio()?.EnsurePlaybackContext();
                if (!Current())
                {
                    return;
                }

                var transportOptions = new BrowserRealtimeTransportOptions(
                    _options.Model,
                    OnServerEvent,
                    OnErrorCallback,
                    OnClose
                )
                {
                    OnFatalError = OnFatalError,
                    OnClosing = OnClosing,
                    CreateWebSocket = _options.CreateWebSocket,
                    ScheduleTimeout = _options.ScheduleTimeout,
                };
                _transport = (_options.TransportFactory ?? (o => new BrowserRealtimeTransport(o)))(
                    transportOptions
                );
                _transport.Connect(
                    new BrowserRealtimeConnectOptions
                    {
                        Mode = token != null ? "client-secret" : "relay",
                        Token = token,
                        Protocols = token != null ? null : api.Protocols,
                        Url = url,
                        OnOpen = () =>
                        {
                            bool Writable() =>
                                Current() && !attempt.Closing && attempt.Cause == null;
                            if (!Writable())
                            {
                                return null;
                            }

                            return SendTransport(
                                new RealtimeModelV4ClientEvent(
                                    _capabilities?.Startup ?? "session-update"
                                )
                                {
                                    Config = config,
                                },
                                Writable
                            );
                        },
                    }
                );
            }
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            if (Current())
            {
                Fail(error);
            }
        }
    }

    /// <summary>Closes the session without waiting. Maps to <c>disconnect</c>.</summary>
    public void Disconnect() => Disconnect(beforeClosed: null);

    // beforeClosed runs before the close task settles, as the code after disconnect() does upstream: a JavaScript
    // promise continuation never runs before the settling function returns, but a .NET one may.
    private void Disconnect(Action? beforeClosed)
    {
        var attempt = _attempt;
        Interlocked.Increment(ref _captureGeneration);
        _captureRequested = false;
        _suppliedStream = null;
        IBrowserRealtimeTransport? transport;
        BrowserRealtimeLiveWebSocket? pcm;
        IBrowserRealtimeAudio? audio;
        BrowserRealtimeWebRTC? rtc;
        IRealtimeModelV4Transport? providerTransport;
        lock (_gate)
        {
            transport = _transport;
            pcm = _pcm;
            audio = _audio;
            rtc = _rtc;
            providerTransport = _providerTransport;
            _transport = null;
            _pcm = null;
            _audio = null;
            _rtc = null;
            _providerTransport = null;
            _commands = null;
            attempt?.Retire(settleClose: false);
        }

        try
        {
            FinishDisconnect(attempt, transport, audio, pcm, rtc, providerTransport);
            beforeClosed?.Invoke();
        }
        finally
        {
            attempt?.SettleClose();
        }
    }

    private void FinishDisconnect(
        RealtimeAttempt? attempt,
        IBrowserRealtimeTransport? transport,
        IBrowserRealtimeAudio? audio,
        BrowserRealtimeLiveWebSocket? pcm,
        BrowserRealtimeWebRTC? rtc,
        IRealtimeModelV4Transport? providerTransport
    )
    {
        // Every resource is released even when an earlier disposal throws.
        try
        {
            transport?.Dispose();
        }
        finally
        {
            try
            {
                audio?.Dispose();
            }
            finally
            {
                try
                {
                    pcm?.Dispose();
                }
                finally
                {
                    try
                    {
                        rtc?.Dispose();
                    }
                    finally
                    {
                        providerTransport?.Dispose();
                    }
                }
            }
        }

        if (_attempt != attempt)
        {
            return;
        }

        UpdateState(s =>
            s with
            {
                Status =
                    attempt?.Cause != null ? RealtimeStatus.Error : RealtimeStatus.Disconnected,
                IsCapturing = false,
                IsPlaying = false,
                Session =
                    s.Session == null ? null
                    : s.Session.Finalization == RealtimeFinalization.Confirmed ? s.Session
                    : s.Session with { Finalization = RealtimeFinalization.Unconfirmed },
            }
        );
    }

    /// <summary>Waits for provider cleanup or supported session-close finalization. Maps to <c>close</c>.</summary>
    public Task Close(string? eventId = null)
    {
        var attempt = _attempt;
        if (attempt?.ClosePromise != null)
        {
            return attempt.ClosePromise;
        }

        var providerTransport = _providerTransport;
        if (providerTransport != null && attempt?.Active == true)
        {
            var promise = attempt.BeginClose();
            attempt.ClearTimer("startup");
            UpdateState(s => s with { Status = RealtimeStatus.Closing });
            if (_attempt != attempt || !attempt.Active)
            {
                return promise;
            }

            StopAudioCapture();
            if (_attempt != attempt || !attempt.Active)
            {
                return promise;
            }

            attempt.Timer("close", _options.CloseTimeoutMs ?? 15_000, () =>
            {
                if (_attempt == attempt && attempt.Active)
                {
                    Fail(
                        new InvalidOperationException("Realtime provider session cleanup timed out")
                    );
                }
            });
            Observe(
                providerTransport
                    .CloseAsync()
                    .ContinueWith(
                        t =>
                        {
                            if (t.IsFaulted)
                            {
                                CloseFailed(attempt, t.Exception!.GetBaseException());
                            }
                            else
                            {
                                FinishAttempt(attempt);
                            }
                        },
                        CancellationToken.None,
                        TaskContinuationOptions.ExecuteSynchronously,
                        TaskScheduler.Default
                    )
            );
            return promise;
        }

        if (
            State.Status != RealtimeStatus.Connected
            || _capabilities?.Finalization != "session-close"
            || attempt == null
        )
        {
            Disconnect();
            return Task.CompletedTask;
        }

        if (eventId != null)
        {
            _commands?.ValidateId(eventId);
        }

        var closePromise = attempt.BeginClose();
        UpdateState(s => s with { Status = RealtimeStatus.Closing });
        if (_attempt != attempt || !attempt.Active || attempt.TransportClosing)
        {
            return closePromise;
        }

        StopAudioCapture();
        if (_attempt != attempt || !attempt.Active || attempt.TransportClosing)
        {
            return closePromise;
        }

        attempt.Timer("close", _options.CloseTimeoutMs ?? 15_000, () => FinishAttempt(attempt));
        try
        {
            var sent = _commands?.Send(
                new RealtimeModelV4ClientEvent("session-close") { EventId = eventId }
            );
            if (sent != null)
            {
                Observe(
                    sent.ContinueWith(
                        t => CloseFailed(attempt, t.Exception!.GetBaseException()),
                        CancellationToken.None,
                        TaskContinuationOptions.OnlyOnFaulted,
                        TaskScheduler.Default
                    )
                );
            }
        }
        catch (Exception error)
        {
            CloseFailed(attempt, error);
        }

        return closePromise;
    }

    /// <summary>Sends a client event. Maps to <c>sendEvent</c>.</summary>
    public Task SendEvent(RealtimeModelV4ClientEvent clientEvent)
    {
        if (
            State.Status == RealtimeStatus.Error
            || State.Status == RealtimeStatus.Closing
            || _attempt?.Closing == true
            || _attempt?.Active != true
        )
        {
            throw new InvalidOperationException("Realtime session is not accepting submissions");
        }

        if (_sessionLifecycle && State.Status != RealtimeStatus.Connected)
        {
            throw new InvalidOperationException("Realtime session is not accepting submissions");
        }

        if (
            (_rtc != null && clientEvent.Type == "input-audio-append")
            || (
                (_continuous || _rtc != null)
                && (
                    clientEvent.Type == "input-audio-commit"
                    || clientEvent.Type == "input-audio-clear"
                )
            )
        )
        {
            throw UnsupportedTransport("JSON audio commands for this session transport");
        }

        if (clientEvent.Type == "session-close")
        {
            return Close(clientEvent.EventId);
        }

        if (clientEvent.Type == "session-start" && _sessionLifecycle)
        {
            throw new InvalidOperationException("Realtime session has already started");
        }

        if (!_sessionLifecycle && State.Session == null)
        {
            var attempt = _attempt;
            return SendTransport(clientEvent, () =>
                _attempt == attempt && attempt!.Active && !attempt.Closing && attempt.Cause == null
            );
        }

        return _commands?.Send(clientEvent) ?? SendTransport(clientEvent);
    }

    /// <summary>Sends a user text message and requests a response. Maps to <c>sendTextMessage</c>.</summary>
    public void SendTextMessage(string text)
    {
        if (_continuous)
        {
            throw UnsupportedTransport(
                "sendTextMessage for continuous sessions; client-delegation text is application-owned, use context-append for context"
            );
        }

        Forget(
            SendEvent(
                new RealtimeModelV4ClientEvent("conversation-item-create")
                {
                    Item = new RealtimeModelV4ConversationItem("text-message")
                    {
                        Role = "user",
                        Text = text,
                    },
                }
            )
        );
        Forget(SendEvent(new RealtimeModelV4ClientEvent("response-create")));
        UpdateState(s => _reducer.AddUserTextMessage(s, text));
    }

    /// <summary>Appends base64 audio to the input buffer. Maps to <c>sendAudio</c>.</summary>
    public void SendAudio(string audio)
    {
        var attempt = _attempt;
        var sent = SendEvent(
            new RealtimeModelV4ClientEvent("input-audio-append") { Audio = audio }
        );
        Observe(
            sent.ContinueWith(
                t =>
                {
                    if (attempt?.Active == true && _attempt == attempt)
                    {
                        ReportError(t.Exception!.GetBaseException(), attempt);
                    }
                },
                CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted,
                TaskScheduler.Default
            )
        );
    }

    /// <summary>Commits the input audio buffer. Maps to <c>commitAudio</c>.</summary>
    public void CommitAudio() =>
        Forget(SendEvent(new RealtimeModelV4ClientEvent("input-audio-commit")));

    /// <summary>Clears the input audio buffer. Maps to <c>clearAudioBuffer</c>.</summary>
    public void ClearAudioBuffer() =>
        Forget(SendEvent(new RealtimeModelV4ClientEvent("input-audio-clear")));

    /// <summary>Requests a response. Maps to <c>requestResponse</c>.</summary>
    public void RequestResponse(IReadOnlyList<string>? modalities = null) =>
        Forget(
            SendEvent(
                new RealtimeModelV4ClientEvent("response-create")
                {
                    Options =
                        modalities == null
                            ? null
                            : new RealtimeModelV4ResponseOptions { Modalities = modalities },
                }
            )
        );

    /// <summary>Cancels the current response. Maps to <c>cancelResponse</c>.</summary>
    public void CancelResponse() =>
        Forget(SendEvent(new RealtimeModelV4ClientEvent("response-cancel")));

    /// <summary>Submits the result of a tool call. Maps to <c>addToolOutput</c>.</summary>
    public void AddToolOutput(string callId, JsonElement result)
    {
        if (_continuous)
        {
            throw UnsupportedTransport(
                "addToolOutput for continuous sessions; client delegation is application-owned"
            );
        }

        var attempt = _attempt;
        if (attempt?.Active != true || attempt.Closing || attempt.Cause != null)
        {
            throw new InvalidOperationException("Realtime session is not accepting submissions");
        }

        RealtimeToolOutputResult reduction = null!;
        UpdateState(s =>
        {
            reduction = _reducer.AddToolOutput(s, callId, result);
            return reduction.State;
        });
        if (_attempt != attempt || !attempt.Active)
        {
            return;
        }

        Forget(
            SendEvent(
                new RealtimeModelV4ClientEvent("conversation-item-create")
                {
                    Item = new RealtimeModelV4ConversationItem("function-call-output")
                    {
                        CallId = reduction.Output.CallId,
                        Name = reduction.Output.Name,
                        Output = reduction.Output.Output,
                    },
                }
            )
        );
        lock (_gate)
        {
            _submittedToolOutputs.Add(callId);
        }

        MaybeRequestToolResponse();
    }

    /// <summary>Starts capturing a stream. Maps to <c>startAudioCapture</c>.</summary>
    public void StartAudioCapture(RealtimeModelV4MediaStream stream)
    {
        var legacy =
            !_sessionLifecycle
            && !_continuous
            && _options.Api.Session == null
            && _options.Api.Provider == null;
        if (!legacy && State.Status != RealtimeStatus.Connected)
        {
            throw new InvalidOperationException("Realtime session is not accepting capture");
        }

        if (_attempt?.Active == true && (_attempt.Closing || _attempt.Cause != null))
        {
            throw new InvalidOperationException("Realtime session is not accepting capture");
        }

        _suppliedStream = stream;
        if (legacy)
        {
            Interlocked.Increment(ref _captureGeneration);
            _captureRequested = true;
            EnsureAudio()?.StartCapture(AsAudioStream(stream)!);
            return;
        }

        var attempt = _attempt;
        Observe(
            ResumeAudioCapture()
                .ContinueWith(
                    t =>
                    {
                        if (attempt?.Active == true)
                        {
                            ReportError(t.Exception!.GetBaseException(), attempt);
                        }
                    },
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnFaulted,
                    TaskScheduler.Default
                )
        );
    }

    /// <summary>Resumes capturing. Maps to <c>resumeAudioCapture</c>.</summary>
    public async Task ResumeAudioCapture()
    {
        bool Accepting() =>
            _attempt?.Closing != true
            && _attempt?.Cause == null
            && (
                State.Status == RealtimeStatus.Connected
                || (!_sessionLifecycle && State.Status == RealtimeStatus.Connecting)
            );
        if (!Accepting())
        {
            throw new InvalidOperationException("Realtime session is not accepting capture");
        }

        _captureRequested = true;
        if (_providerTransport != null)
        {
            await _providerTransport.StartCaptureAsync(_suppliedStream).ConfigureAwait(false);
            return;
        }

        if (_rtc != null)
        {
            await _rtc.StartCaptureAsync(AsWebRTCStream(_suppliedStream)).ConfigureAwait(false);
            return;
        }

        if (_pcm != null)
        {
            await _pcm.ResumeCapture(AsAudioStream(_suppliedStream)).ConfigureAwait(false);
            return;
        }

        var audio = _audio
            ?? throw new InvalidOperationException("Realtime capture transport is not ready");
        var captureGeneration = Interlocked.Increment(ref _captureGeneration);
        var attempt = _attempt;
        var supplied = AsAudioStream(_suppliedStream);
        var stream = supplied ?? await OpenMicrophone().ConfigureAwait(false);
        if (
            attempt?.Active != true
            || _attempt != attempt
            || _audio != audio
            || !Accepting()
            || captureGeneration != Volatile.Read(ref _captureGeneration)
        )
        {
            if (supplied == null)
            {
                // Like upstream's forEach(stop), a failing track surfaces to the caller, after every track was stopped.
                StopTracks(stream)?.Throw();
            }

            return;
        }

        try
        {
            audio.StartCapture(
                stream,
                supplied == null || !_sessionLifecycle || _options.Api.Token != null
            );
            // .NET-only: a Disconnect on another thread can retire this audio between the check and the start.
            if (_audio != audio || _attempt != attempt || attempt.Active != true)
            {
                audio.StopCapture();
                if (supplied == null)
                {
                    StopTracks(stream)?.Throw();
                }
            }
        }
        catch
        {
            // .NET-only: release a microphone this method opened when the capture cannot start.
            // The original exception wins over a failing track.
            if (supplied == null)
            {
                _ = StopTracks(stream);
            }

            throw;
        }
    }

    // .NET-only: every track is stopped even when one throws; the first failure is returned.
    private static ExceptionDispatchInfo? StopTracks(IRealtimeMediaStream stream)
    {
        ExceptionDispatchInfo? failure = null;
        foreach (var track in stream.GetTracks())
        {
            try
            {
                track.Stop();
            }
            catch (Exception error)
            {
                failure ??= ExceptionDispatchInfo.Capture(error);
            }
        }

        return failure;
    }

    /// <summary>Opens the microphone. Maps to <c>navigator.mediaDevices.getUserMedia({ audio: true })</c>.</summary>
    private async Task<IRealtimeMediaStream> OpenMicrophone()
    {
        var getUserMedia = _options.AudioEnvironment?.GetUserMediaAsync
            ?? throw new UnsupportedFunctionalityException(
                "getUserMedia",
                "Realtime capture needs a caller-supplied stream or an audio environment with GetUserMediaAsync in .NET"
            );
        return await getUserMedia().ConfigureAwait(false);
    }

    /// <summary>Stops capturing. Maps to <c>stopAudioCapture</c>.</summary>
    public void StopAudioCapture()
    {
        Interlocked.Increment(ref _captureGeneration);
        _captureRequested = false;
        if (_audio != null && (!_sessionLifecycle || _options.Api.Token != null))
        {
            _suppliedStream = null;
        }

        var audio = _audio;
        var rtc = _rtc;
        var providerTransport = _providerTransport;
        var attempt = _attempt;
        if (rtc != null)
        {
            Observe(
                rtc.StopCaptureAsync()
                    .ContinueWith(
                        t =>
                        {
                            if (attempt?.Active == true && _attempt == attempt)
                            {
                                ReportError(t.Exception!.GetBaseException(), attempt);
                            }
                        },
                        CancellationToken.None,
                        TaskContinuationOptions.OnlyOnFaulted,
                        TaskScheduler.Default
                    )
            );
        }

        if (providerTransport != null)
        {
            Observe(
                providerTransport
                    .StopCaptureAsync()
                    .ContinueWith(
                        t =>
                        {
                            if (attempt?.Active == true && _attempt == attempt)
                            {
                                ReportError(t.Exception!.GetBaseException(), attempt);
                            }
                        },
                        CancellationToken.None,
                        TaskContinuationOptions.OnlyOnFaulted,
                        TaskScheduler.Default
                    )
            );
        }

        _pcm?.StopCapture();
        audio?.StopCapture();
    }

    /// <summary>Stops playback. Maps to <c>stopPlayback</c>.</summary>
    public void StopPlayback()
    {
        if (_providerTransport != null)
        {
            _providerTransport.StopPlayback();
        }
        else if (_rtc != null)
        {
            _rtc.StopPlayback();
        }
        else if (_pcm != null)
        {
            _pcm.StopPlayback();
        }
        else
        {
            _audio?.StopPlayback();
        }
    }

    /// <summary>Resumes playback. Maps to <c>resumePlayback</c>.</summary>
    public async Task ResumePlayback()
    {
        if (_providerTransport != null)
        {
            await _providerTransport.ResumePlaybackAsync().ConfigureAwait(false);
        }
        else if (_rtc != null)
        {
            await _rtc.ResumePlaybackAsync().ConfigureAwait(false);
        }
        else if (_pcm != null)
        {
            await _pcm.ResumePlayback().ConfigureAwait(false);
        }
        else if (_audio != null)
        {
            await _audio.ResumePlaybackAsync().ConfigureAwait(false);
        }
    }

    /// <summary>Releases the session. Maps to <c>dispose</c>.</summary>
    public void Dispose() => Disconnect();

    /// <summary>Publishes a changed state member. Maps to the abstract <c>setState</c>.</summary>
    protected abstract void SetState(string key, object? value);

    private static RealtimeModelV4SessionConfig WithTools(
        RealtimeModelV4SessionConfig? config,
        IReadOnlyList<RealtimeModelV4ToolDefinition>? tools
    )
    {
        var source = config ?? new RealtimeModelV4SessionConfig();
        return new RealtimeModelV4SessionConfig
        {
            Instructions = source.Instructions,
            Voice = source.Voice,
            OutputModalities = source.OutputModalities,
            InputAudioFormatType = source.InputAudioFormatType,
            InputAudioFormatRate = source.InputAudioFormatRate,
            OutputAudioFormatType = source.OutputAudioFormatType,
            OutputAudioFormatRate = source.OutputAudioFormatRate,
            InputAudioTranscription = source.InputAudioTranscription,
            OutputAudioTranscription = source.OutputAudioTranscription,
            TurnDetection = source.TurnDetection,
            TurnDetectionDisabled = source.TurnDetectionDisabled,
            Tools = tools ?? source.Tools,
            ProviderOptions = source.ProviderOptions,
        };
    }

    /// <summary>
    /// The in-process audio transports read tracks, so a caller-owned stream must implement
    /// <see cref="IRealtimeMediaStream"/>. .NET-only: the browser <c>MediaStream</c> has them built in.
    /// </summary>
    private static IRealtimeMediaStream? AsAudioStream(RealtimeModelV4MediaStream? stream) =>
        stream == null
            ? null
            : stream as IRealtimeMediaStream
                ?? throw UnsupportedTransport(
                    "A caller-supplied stream that does not implement IRealtimeMediaStream"
                );

    private static UnsupportedFunctionalityException UnsupportedTransport(string functionality) =>
        new(functionality, $"'{functionality}' functionality not supported.");

    // .NET-only: lets the tests wait for the work that is not awaited.
    private void Observe(Task task) =>
        (_options.Model as IRealtimeTaskObserver)?.OnTaskStarted(task);

    private static void Forget(Task task) =>
        _ = task.ContinueWith(
            t => _ = t.Exception,
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnFaulted,
            TaskScheduler.Default
        );

    private void ValidateConnection()
    {
        var model = _options.Model;
        var api = _options.Api;
        if (
            (!_continuous || api.Session != null || api.Provider != null)
            && _options.MaxPlaybackBufferSeconds != null
        )
        {
            throw new InvalidOperationException(
                "maxPlaybackBufferSeconds is supported only for continuous PCM sessions"
            );
        }

        var connection =
            api.Provider != null ? "provider"
            : api.Session != null ? "webrtc"
            : api.Token != null ? "client-secret-websocket"
            : "server-websocket";
        IReadOnlyList<string> connections = _capabilities?.Connections
            ?? ["client-secret-websocket"];
        if (
            !connections.Contains(connection)
            || (
                api.Provider == null
                && _capabilities?.Transports is { Count: > 0 } transports
                && !transports.Contains(api.Session != null ? "webrtc" : "websocket")
            )
        )
        {
            throw new InvalidOperationException($"Realtime model does not support {connection}");
        }

        if (api.Provider != null)
        {
            if (model is not IProviderTransportRealtimeModel)
            {
                throw new InvalidOperationException(
                    "Realtime model does not support a provider transport"
                );
            }

            return;
        }

        if (api.Session != null)
        {
            if (model.GetWebRTCConfig() == null)
            {
                throw new InvalidOperationException(
                    "Realtime model does not support WebRTC configuration"
                );
            }

            return;
        }

        // Continuous token sessions need an explicit declaration, not the legacy default.
        if (
            _continuous
            && api.Token != null
            && _capabilities?.Connections?.Contains("client-secret-websocket") != true
        )
        {
            throw new InvalidOperationException(
                "Realtime model does not support client-secret-websocket"
            );
        }

        if (api.Token != null && model is not IWebSocketConfigRealtimeModel)
        {
            throw new InvalidOperationException(
                "Realtime model does not support client-secret WebSocket configuration"
            );
        }
    }

    /// <summary>Fetches the application's token setup; null when the attempt ended.</summary>
    private async Task<RealtimeSetupResponse?> FetchRealtimeSetup(
        string endpoint,
        RealtimeModelV4SessionConfig? sessionConfig,
        RealtimeAttempt attempt
    )
    {
        bool Current() => _attempt == attempt && attempt.Active;
        var body = new JsonObject();
        if (sessionConfig != null)
        {
            body["sessionConfig"] = MistralRealtimeTransport.SessionConfigToJson(sessionConfig);
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = ProviderHttp.CreateStringContent(body.StringifyJson()),
        };
        using var response = await (_options.HttpClient ?? s_httpClient)
            .SendAsync(request, attempt.AbortSignal)
            .ConfigureAwait(false);
        if (!Current())
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Failed to fetch realtime setup: {(int)response.StatusCode}"
            );
        }

        JsonElement payload;
        try
        {
            payload = SecureJson.Parse(
                await response.Content.ReadAsStringAsync().ConfigureAwait(false)
            );
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException)
        {
            throw new InvalidOperationException("Invalid realtime setup response");
        }

        if (!Current() || attempt.Closing)
        {
            return null;
        }

        return RealtimeSetupValidator.ValidateRealtimeSetup(payload);
    }

    private void Fail(Exception error, Task? drain = null, bool report = true)
    {
        var attempt = _attempt;
        if (attempt == null || !attempt.Active || attempt.Cause != null)
        {
            return;
        }

        attempt.Cause = error;
        if (drain != null)
        {
            attempt.BeginClose();
        }

        UpdateState(s => s with { Status = RealtimeStatus.Error });
        if (_attempt != attempt || !attempt.Active)
        {
            return;
        }

        StopAudioCapture();
        if (_attempt != attempt || !attempt.Active)
        {
            return;
        }

        void Report()
        {
            if (report)
            {
                ReportError(attempt.Cause, attempt);
            }
        }

        if (drain == null)
        {
            Disconnect(Report);
        }
        else
        {
            // A drain that already completed finishes the attempt synchronously, so report first.
            Report();
            Observe(DrainAttempt(attempt, drain));
        }
    }

    private async Task DrainAttempt(RealtimeAttempt attempt, Task? drain)
    {
        if (_attempt == attempt && attempt.Active)
        {
            attempt.Timer("drain", 1_000, () => FinishAttempt(attempt));
        }

        try
        {
            if (drain != null)
            {
                await drain.ConfigureAwait(false);
            }
        }
        catch
        {
            // Finalize unconfirmed when draining fails.
        }

        FinishAttempt(attempt);
    }

    private void FinishAttempt(RealtimeAttempt attempt)
    {
        if (_attempt != attempt || !attempt.Active)
        {
            return;
        }

        try
        {
            Disconnect();
        }
        catch (Exception error)
        {
            ReportError(error, attempt);
        }
    }

    private void CloseFailed(RealtimeAttempt attempt, Exception error)
    {
        if (_attempt != attempt || !attempt.Active || attempt.TransportClosing)
        {
            return;
        }

        attempt.ClearTimer("close");
        var drain = FinishTransport();
        // A drain that already completed finishes the attempt synchronously, so report first.
        if (attempt.ReportedTransportErrors.Add(error))
        {
            ReportError(error, attempt);
        }

        Observe(DrainAttempt(attempt, drain));
    }

    private Task SendTransport(
        RealtimeModelV4ClientEvent clientEvent,
        Func<bool>? guard = null,
        bool automaticAudio = false
    )
    {
        if (_providerTransport is { } provider)
        {
            var attempt = _attempt;
            var sent = provider.SendEventAsync(clientEvent, guard);
            Observe(
                sent.ContinueWith(
                    t =>
                    {
                        if (attempt?.Active == true && _attempt == attempt)
                        {
                            ReportError(t.Exception!.GetBaseException(), attempt);
                        }
                    },
                    CancellationToken.None,
                    // Registered before the caller awaits, so OnError runs before the caller sees the failure.
                    TaskContinuationOptions.OnlyOnFaulted
                        | TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default
                )
            );
            return sent;
        }

        if (_rtc is { } rtc)
        {
            return rtc.SendEventAsync(clientEvent, guard);
        }

        if (_pcm is { } pcm)
        {
            return pcm.SendEvent(clientEvent, guard);
        }

        var transport = _transport
            ?? throw new InvalidOperationException("Realtime connection is not open");
        return transport.SendEvent(clientEvent, guard, automaticAudio);
    }

    private Task? FinishTransport() =>
        _providerTransport?.FinishAsync()
        ?? _rtc?.FinishAsync()
        ?? _pcm?.Finish()
        ?? _transport?.Finish();

    private static IRealtimeMediaStream? AsWebRTCStream(RealtimeModelV4MediaStream? stream) =>
        stream == null
            ? null
            : stream as IRealtimeMediaStream
                ?? throw new InvalidOperationException(
                    "A WebRTC session needs a stream that implements IRealtimeMediaStream"
                );

    private void SendAutomaticAudio(string audio)
    {
        if (
            State.Status != RealtimeStatus.Connected
            || _attempt?.Active != true
            || _attempt.Closing
        )
        {
            return;
        }

        var attempt = _attempt;
        void Failed(Exception error)
        {
            if (attempt?.Active == true && _attempt == attempt && !attempt.Closing)
            {
                Fail(error);
            }
        }

        try
        {
            var sent = SendTransport(
                new RealtimeModelV4ClientEvent("input-audio-append") { Audio = audio },
                () => _attempt == attempt && attempt.Active && !attempt.Closing,
                true
            );
            Observe(
                sent.ContinueWith(
                    t => Failed(t.Exception!.GetBaseException()),
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnFaulted,
                    TaskScheduler.Default
                )
            );
        }
        catch (Exception error)
        {
            Failed(error);
        }
    }

    private void MaybeRequestToolResponse()
    {
        lock (_gate)
        {
            if (
                _providerTransport != null
                || State.Status != RealtimeStatus.Connected
                || _attempt?.Closing == true
                || !_responseToolCallsClosed
                || _toolCallsInResponse.Count == 0
                || _toolCallsInResponse.Any(id => !_submittedToolOutputs.Contains(id))
            )
            {
                return;
            }

            Forget(SendEvent(new RealtimeModelV4ClientEvent("response-create")));
            _toolCallsInResponse.Clear();
            _submittedToolOutputs.Clear();
            _responseToolCallsClosed = false;
        }
    }

    private IBrowserRealtimeAudio? EnsureAudio()
    {
        if (_audio != null)
        {
            return _audio;
        }

        if (_options.AudioFactory == null && _options.AudioEnvironment == null)
        {
            return null;
        }

        var createAudio = _options.AudioFactory ?? (o => new BrowserRealtimeAudio(o));

        var config = _options.SessionConfig;
        IBrowserRealtimeAudio? audio = null;
        audio = createAudio(
            new BrowserRealtimeAudioOptions
            {
                Environment = _options.AudioEnvironment,
                CaptureSampleRate = config?.InputAudioFormatRate ?? _options.SampleRate ?? 24000,
                PlaybackSampleRate = config?.OutputAudioFormatRate ?? _options.SampleRate ?? 24000,
                OnAudio = value =>
                {
                    if (_audio == audio)
                    {
                        SendAutomaticAudio(value);
                    }
                },
                OnError = error =>
                {
                    if (_audio == audio && _attempt != null)
                    {
                        ReportError(error, _attempt);
                    }
                },
                OnCapturingChange = isCapturing =>
                {
                    if (_audio == audio)
                    {
                        UpdateState(s => s with { IsCapturing = isCapturing });
                    }
                },
                OnPlayingChange = isPlaying =>
                {
                    if (_audio == audio)
                    {
                        UpdateState(s => s with { IsPlaying = isPlaying });
                    }
                },
            }
        );
        _audio = audio;
        return audio;
    }

    private void UpdateState(Func<RealtimeState, RealtimeState> update)
    {
        // Events and transport callbacks run on different threads. Reading State and writing it back in one
        // step keeps a concurrent Status, IsCapturing or IsPlaying update from being lost.
        RealtimeState previous;
        RealtimeState nextState;
        int publication;
        lock (_stateGate)
        {
            previous = State;
            nextState = update(previous);
            State = nextState;
            publication = ++_publication;
        }

        void Update(string key, object? before, object? after)
        {
            if (
                Volatile.Read(ref _publication) == publication
                && !ReferenceEquals(before, after)
                && !Equals(before, after)
            )
            {
                SetState(key, after);
            }
        }

        Update("status", previous.Status, nextState.Status);
        Update("messages", previous.Messages, nextState.Messages);
        Update("events", previous.Events, nextState.Events);
        Update("isCapturing", previous.IsCapturing, nextState.IsCapturing);
        Update("isPlaying", previous.IsPlaying, nextState.IsPlaying);
        Update("session", previous.Session, nextState.Session);
    }

    private async Task ExecuteTool(
        string callId,
        string name,
        JsonElement? args,
        RealtimeAttempt attempt
    )
    {
        if (
            _continuous
            || _attempt != attempt
            || !attempt.Active
            || attempt.Closing
            || attempt.Cause != null
        )
        {
            return;
        }

        try
        {
            if (OnToolCall == null)
            {
                ReportError(
                    new InvalidOperationException($"No handler provided for tool \"{name}\""),
                    attempt
                );
                return;
            }

            var result = await OnToolCall(
                    new RealtimeToolCallArgs(new RealtimeToolCall(callId, name, args))
                )
                .ConfigureAwait(false);
            if (
                result != null
                && _attempt == attempt
                && attempt.Active
                && State.Status == RealtimeStatus.Connected
            )
            {
                AddToolOutput(callId, result.Value);
            }
        }
        catch (Exception error)
        {
            if (attempt.Active)
            {
                ReportError(error, attempt);
            }
        }
    }

    private async Task HandleServerEvent(
        RealtimeModelV4ServerEvent serverEvent,
        RealtimeAttempt attempt
    )
    {
        bool Current() => _attempt == attempt && attempt.Active;
        if (!Current())
        {
            return;
        }

        if (serverEvent.Type == "session-started" && serverEvent.DelegationMode == "provider")
        {
            throw UnsupportedTransport(
                "Provider delegation mode; this realtime runtime supports client delegation only"
            );
        }

        if (_continuous && serverEvent.Type == "audio-delta")
        {
            throw UnsupportedTransport(
                "Turn-based audio-delta in a continuous PCM session; use audio-chunk"
            );
        }

        var command = _commands?.Receive(serverEvent);
        var result = await _reducer
            .ReduceServerEventAsync(State, serverEvent)
            .ConfigureAwait(false);
        if (!Current())
        {
            return;
        }

        var session = State.Session
            ?? (
                serverEvent.Type == "session-started"
                    ? RealtimeSessionState.CreateSessionState()
                    : null
            );
        UpdateState(s =>
            result.State with
            {
                Status = s.Status,
                Session =
                    session == null
                        ? result.State.Session
                        : RealtimeSessionState.ReduceSessionState(
                            session,
                            serverEvent,
                            MaxEvents,
                            command?.Muted
                        ),
            }
        );
        if (!Current())
        {
            return;
        }

        foreach (var effect in result.Effects)
        {
            HandleReducerEffect(effect, attempt);
            if (!Current())
            {
                return;
            }
        }

        if (serverEvent.Type == "audio-chunk" && serverEvent.Delta != null)
        {
            if (_pcm != null)
            {
                _pcm.PlayAudio(serverEvent.Delta);
            }
            else
            {
                _audio?.PlayAudio(serverEvent.Delta);
            }
        }

        if (!Current())
        {
            return;
        }

        bool hasToolCalls;
        lock (_gate)
        {
            hasToolCalls = _toolCallsInResponse.Count > 0;
        }

        if (serverEvent.Type == "response-done" && hasToolCalls)
        {
            _responseToolCallsClosed = true;
            MaybeRequestToolResponse();
        }

        if (!Current())
        {
            return;
        }

        if (serverEvent.Type == "session-closed" && session != null)
        {
            Disconnect();
            NotifyEvent(serverEvent, attempt, true);
            return;
        }

        if (
            (
                serverEvent.Type == "session-started"
                || serverEvent.Type == "session-created"
                || serverEvent.Type == "session-updated"
            )
            && attempt.Active
            && !attempt.Closing
            && attempt.Cause == null
        )
        {
            var ready =
                _capabilities?.Startup == "session-start"
                    ? serverEvent.Type == "session-started"
                    : serverEvent.Type != "session-started";
            if (ready)
            {
                attempt.Ready = true;
                attempt.ClearTimer("startup");
                UpdateState(s => s with { Status = RealtimeStatus.Connected });
                if (!Current() || attempt.Closing)
                {
                    return;
                }

                _pcm?.StartCapture();
            }
        }

        if (Current())
        {
            NotifyEvent(serverEvent, attempt);
        }
    }

    private void HandleReducerEffect(RealtimeReducerEffect effect, RealtimeAttempt attempt)
    {
        switch (effect.Type)
        {
            case "play-audio":
                if (effect.Delta != null)
                {
                    _audio?.PlayAudio(effect.Delta, effect.ItemId);
                }

                break;
            case "speech-started":
                if (!_continuous && State.IsPlaying)
                {
                    var position = _audio?.GetPlaybackPosition();
                    _audio?.StopPlayback();
                    if (_attempt != attempt || !attempt.Active)
                    {
                        return;
                    }

                    if (position != null && !attempt.Closing && attempt.Cause == null)
                    {
                        Forget(
                            SendEvent(
                                new RealtimeModelV4ClientEvent("conversation-item-truncate")
                                {
                                    ItemId = position.Value.ItemId,
                                    ContentIndex = 0,
                                    AudioEndMs = position.Value.AudioEndMs,
                                }
                            )
                        );
                    }
                }

                break;
            case "tool-call":
                if (_continuous || effect.CallId == null)
                {
                    break;
                }

                lock (_gate)
                {
                    _toolCallsInResponse.Add(effect.CallId);
                }

                Observe(
                    ExecuteTool(effect.CallId, effect.Name ?? string.Empty, effect.Args, attempt)
                );
                break;
            case "error":
                if (effect.Error != null)
                {
                    ReportError(effect.Error, attempt);
                }

                break;
        }
    }

    private void ReportError(Exception error, RealtimeAttempt? attempt)
    {
        if (_attempt != attempt)
        {
            return;
        }

        try
        {
            OnError?.Invoke(error);
        }
        catch
        {
            // Application callbacks cannot interrupt cleanup.
        }
    }

    private void NotifyEvent(
        RealtimeModelV4ServerEvent serverEvent,
        RealtimeAttempt attempt,
        bool terminal = false
    )
    {
        if (_attempt != attempt || (!attempt.Active && !terminal))
        {
            return;
        }

        void Report(Exception error)
        {
            if (attempt.Active || terminal)
            {
                ReportError(error, attempt);
            }
        }

        try
        {
            OnEvent?.Invoke(serverEvent);
        }
        catch (Exception error)
        {
            Report(error);
        }

        try
        {
            var pending = OnEventAsync?.Invoke(serverEvent);
            if (pending != null)
            {
                Observe(
                    pending.ContinueWith(
                        task => Report(task.Exception!.GetBaseException()),
                        CancellationToken.None,
                        TaskContinuationOptions.OnlyOnFaulted
                            | TaskContinuationOptions.ExecuteSynchronously,
                        TaskScheduler.Default
                    )
                );
            }
        }
        catch (Exception error)
        {
            Report(error);
        }
    }
}
