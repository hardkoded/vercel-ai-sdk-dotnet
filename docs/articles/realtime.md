# Realtime

`BrowserRealtimeTransport` ports the realtime client WebSocket of `ai`. It opens a socket for a model that implements `IClientRealtimeModel`, either with a short-lived client secret (`Mode = "client-secret"`) or through an application relay (`Mode = "relay"`). A caller without a token must select the relay explicitly.

```csharp
using var transport = new BrowserRealtimeTransport(
    new BrowserRealtimeTransportOptions(model, onServerEvent, onError, onClose)
);
transport.Connect(new BrowserRealtimeConnectOptions
{
    Mode = "relay",
    Url = "wss://relay.example.com",
    OnOpen = () => transport.SendEvent(new RealtimeModelV4ClientEvent("session-update")),
});
```

By default the transport opens a `ClientRealtimeWebSocket`, a `ClientWebSocket` adapter. Set `BrowserRealtimeTransportOptions.CreateWebSocket` to supply another `IRealtimeWebSocket`. It stands in for the browser `WebSocket` constructor. Set `BrowserRealtimeTransportOptions.ScheduleTimeout` to replace the timer of the one-second drain timeout, for example with a manual clock in tests.

`OpenAIRealtimeModel`, `GatewayRealtimeModel`, `GoogleRealtimeModel`, `XaiRealtimeModel`, `CartesiaRealtimeModel`, `MistralRealtimeModel`, `OpenAIRealtimeModelLive` and `GatewayRealtimeModelLive` implement `IClientRealtimeModel`, so they work with `BrowserRealtimeTransport` directly. `OpenAIRealtimeModelLive` and `GatewayRealtimeModelLive` also implement `ICapableRealtimeModel` with continuous (`session-start` / `session-close`) capabilities, `MistralRealtimeModel` also implements `ICapableRealtimeModel`, and `CartesiaRealtimeModel` and `GatewayRealtimeModelLive` implement `IWebSocketConfigRealtimeModel`. `OpenAIRealtimeModelLive` returns the `oai-events` data channel from `GetWebRTCConfig()`, so it also works with the WebRTC transports below; `GatewayRealtimeModelLive` has no WebRTC event channel and returns `null`.

`MetaRealtimeModel` implements `IClientRealtimeModel` for its codec but is server-only: it connects through `GetServerWebSocketConfigAsync` because Meta has no short-lived client secrets, so `BrowserRealtimeTransport` cannot open it. Its first `session-update` becomes the handshake that carries the API key, so it throws in a browser runtime. See [Meta](models/meta.md#realtime-models).

A model that mints client secrets implements `IClientSecretRealtimeModel` (`RealtimeModelV4.doCreateClientSecret`): `DoCreateClientSecretAsync(RealtimeModelV4ClientSecretOptions?, cancellationToken)` returns a `RealtimeModelV4ClientSecretResult` (`Token`, `Url`, `ExpiresAt`). `OpenAIRealtimeModel`, `GatewayRealtimeModel`, `GatewayRealtimeModelLive`, `GoogleRealtimeModel`, `XaiRealtimeModel` and `CartesiaRealtimeModel` implement it, and their provider-specific secret types derive from the result type.

The final URL, from the model or the relay, must be an absolute `ws://` or `wss://` URL with a host and no fragment. Otherwise `Connect` throws before it opens a socket.

`RealtimeToolDefinitions.GetRealtimeToolDefinitions(tools, toolsContext?)` converts a tool set into the `RealtimeModelV4ToolDefinition` list a session configuration takes. It maps `experimental_getRealtimeToolDefinitions` in `ai`: function and dynamic tools become definitions with their name, resolved description, and input schema as `Parameters`, and provider-defined tools are skipped. A tool's `DescriptionFactory` is resolved with its entry in `toolsContext`, when one is given.

## Server-owned connections

`ConnectRealtime.ConnectAsync(options)` maps `experimental_connectRealtime` in `ai`. It opens a server-owned WebSocket to a realtime model, so you don't wire the socket, the serializer and the event parser yourself. The provider credentials stay on your server. The model must implement `IServerWebSocketRealtimeModel` and `IClientRealtimeModel`, and its capabilities must not exclude `server-websocket` from `Connections`. Otherwise `ConnectAsync` throws `UnsupportedFunctionalityException`. `OpenAIRealtimeModel`, `OpenAIRealtimeModelLive`, `GatewayRealtimeModel`, `GatewayRealtimeModelLive` and `XaiRealtimeModel` qualify.

```csharp
await using var session = await ConnectRealtime.ConnectAsync(
    new ConnectRealtimeOptions(model)
    {
        SessionConfig = new RealtimeModelV4SessionConfig { Instructions = "Be concise." },
    }
);

await session.SendAsync(
    new RealtimeModelV4ClientEvent("response-create")
);

await foreach (var serverEvent in session.Events)
{
    if (serverEvent.Type == "text-delta") Console.Write(serverEvent.Delta);
    if (serverEvent.Type == "response-done") await session.CloseAsync();
}
```

- `SessionConfig` is sent as the model's startup event (`session-update` or `session-start`) as soon as the socket opens. It defaults to an empty config, so the session starts with provider defaults. Set `SendStartupEvent = false` (`sessionConfig: false` upstream) to send the startup event yourself.
- `Intent`, `WebSocket` (a `WebSocketFactory`, `ClientWebSocket` by default) and `AbortSignal` (a `CancellationToken`) map `intent`, `webSocket` and `abortSignal`. The abort signal fails the returned task while connecting. After opening, it closes the socket and `Events` throws `OperationCanceledException`.
- `SendAsync` serializes with the model and sends in call order. An event the model serializes to `null` is skipped. A string or binary (`byte[]`) payload is sent unchanged.
- `Events` is a single-consumer `IAsyncEnumerable` of normalized events. It ends when the socket closes normally and throws on an abnormal close or invalid JSON. A second `GetAsyncEnumerator` call throws. Leaving the loop early closes the connection. The buffer has no size limit, so start reading as soon as you connect.
- `CloseAsync(new RealtimeConnectionCloseOptions { TimeoutMs = 15_000 })` sends `session-close` first for models that finalize with it, and waits up to the timeout, including queued sends. The first call sets the deadline, and later calls return the same task. On timeout or a failed finalization it requests socket closure and reports the error through `Events`. `DisposeAsync` calls `CloseAsync`.
- Provider health checks (ping and pong) are answered automatically. Reconnects are not automatic.
- Use it on a trusted server only: the connection uses the long-lived credential of the provider.

## Wire-byte limits

Continuous Live WebSocket sessions have a 128 KiB outgoing wire-frame limit (`EncodeRealtimeFrame.MaxFrameBytes`) and a 128 KiB combined buffered-send budget (`EncodeRealtimeFrame.MaxBufferedBytes`), including the next frame and the JSON or base64 encoding overhead. The transport measures the exact bytes it hands to the socket. Oversized control messages are rejected, not split into several commands. The rejected `SendEvent` task fails and `onError` is called. The connection stays open.

These byte caps do not apply to turn-based sessions, which keep their unlimited byte policy.

## Serialized data

A model's `SerializeClientEventAsync` result is sent as follows:

- A string `JsonValue` is sent as text, without JSON encoding.
- A `JsonValue` that wraps a `byte[]`, an `ArraySegment<byte>` or a `RealtimeBlob` is sent as binary. Only the bytes of the segment count toward the limits.
- Any other node is sent as its JSON text.

## Closing

The transport stops accepting writes before it calls `OnClosing`. It then drains the events it already accepted, for at most one second, and calls `OnClose` once, with the error that ended the connection, if any. An abnormal close, such as code 1011 or an unclean 1006, is an error.

## Video input

A model that accepts realtime video takes still frames from a camera or screen share alongside audio. Send each frame as a base64-encoded image with the `input-video-append` client event (`RealtimeModelV4ClientEvent.Frame` and `MediaType`):

```csharp
await session.SendEvent(
    new RealtimeModelV4ClientEvent("input-video-append")
    {
        Frame = jpegBase64, // one still frame, without a data: URL prefix
        MediaType = "image/jpeg",
    }
);
```

The provider decides the frame rate and image formats it accepts. Google Live models take about one JPEG frame per second. Providers without video input either drop frames (`OpenAIRealtimeModel` and `XaiRealtimeModel`, whose serializers return `null`) or reject them with an `UnsupportedFunctionalityException` (`OpenAIRealtimeModelLive`, `GatewayRealtimeModelLive` and `MistralRealtimeModel`), or throw an `AiSdkException` (`CartesiaRealtimeModel`). `GatewayRealtimeModel` passes the event through unchanged.

## Gemini Live Interactions API

`gemini-live-1` (turn-based, with barge-in) and `gemini-live-duplex-1` (full duplex) run on the [Live Interactions API](https://aistudio.google.com/docs/live-api/live-interactions) (`/v1beta/interactions/live`). Select it with `GoogleProvider.RealtimeModel(id, GoogleRealtimeOptions)`, the port of `google.experimental_realtime(modelId, options)`:

```csharp
// Turn-based conversation with barge-in (default)
var live = google.RealtimeModel("gemini-live-1", new GoogleRealtimeOptions { Api = GoogleRealtimeApi.Interactions });

// Full-duplex conversation: overlapping audio, no turn boundaries
var duplex = google.RealtimeModel(
    "gemini-live-duplex-1",
    new GoogleRealtimeOptions
    {
        Api = GoogleRealtimeApi.Interactions,
        Conversation = GoogleInteractionsRealtimeConversation.Continuous,
    }
);
```

Without `Api = GoogleRealtimeApi.Interactions`, the factory returns the Gemini Live API `GoogleRealtimeModel`. `Conversation` requires the Interactions API; any other combination throws `InvalidArgumentException`. `GoogleProvider.InteractionsRealtimeModel(id, conversation)` returns the same model typed as `GoogleInteractionsRealtimeModel`, so you do not need a cast (a .NET-only convenience, because C# cannot overload on the option value).

`GoogleInteractionsRealtimeModel` supports server-owned connections over WebSocket only: `GetServerWebSocketConfigAsync` returns the `/v1beta/interactions/live` URL with your API key header. Its capabilities are `websocket`, `server-websocket`, `session-update` startup and `session-close` finalization. Use one model instance per connection, because the first `session-update` creates the interaction (`interaction.create`, always with `store: false`) and later ones update it (`interaction.update`). `session-close` sends `interaction.complete`, and the server confirms with `session-closed`. WebRTC and browser client secrets are not supported.

Configure the session with the normalized session config and `providerOptions.google`, built with `GoogleInteractionsRealtimeModelOptions.ToJsonObject()`:

```csharp
var config = new RealtimeModelV4SessionConfig
{
    Instructions = "You are a concise voice assistant.",
    Voice = "Kore",
    ProviderOptions = new SharedProviderOptions
    {
        {
            "google",
            new GoogleInteractionsRealtimeModelOptions
            {
                Language = "en-US",
                GoogleSearch = true,
                ThinkingConfig = new GoogleInteractionsRealtimeThinkingConfig { ThinkingLevel = "low" },
            }.ToJsonObject()
        },
    },
};
```

- `Language` is the speech language sent with the voice, for example `en-US`.
- `GoogleSearch` adds the built-in Google Search tool to the session.
- `ThinkingConfig.ThinkingLevel` is the background reasoning depth (`minimal`, `low`, `medium` or `high`; another value throws `InvalidArgumentException`). `gemini-live-1` defaults to `minimal`. `gemini-live-duplex-1` defaults to `medium` and rejects `minimal`.

| Capability                   | `TurnBased` (`gemini-live-1`)             | `Continuous` (`gemini-live-duplex-1`) |
| ---------------------------- | ----------------------------------------- | ------------------------------------- |
| Model audio events           | `audio-delta` / `audio-done` per response | `audio-chunk`                         |
| Text input                   | Supported                                 | Not supported                         |
| Manual turn detection        | `TurnDetection = new RealtimeModelV4TurnDetection { Type = "disabled" }`   | Not supported                         |
| Mid-session `session-update` | `Instructions` and `Tools`                | Custom function `Tools` only          |
| Session time (`session-usage`) | Not reported                            | Cumulative seconds                    |

With manual turn detection, `input-audio-clear` starts a user turn and `input-audio-commit` ends it. Turns are delimited by `interaction.status_update`: `in_progress` emits `response-created`, and `idle` (or another final status) emits `response-done`. Token usage in `usage_update` events is summed onto that turn's `response-done`. Continuous conversations report cumulative session seconds as `session-usage` events and on `session-closed`. Other provider events, such as `interaction.requires_reconnection` and `step.*`, are emitted as `custom` events with the original payload in `Raw`. `input-video-append` frames are sent as `input.video.append`. Over WebSocket, `gemini-live-duplex-1` needs a continuous audio stream: keep sending audio (silence when the user is quiet) until you close the session.

## Continuous Live sessions over a WebSocket

`BrowserRealtimeLiveWebSocket` ports the continuous PCM16 runtime of `ai`. `AbstractRealtimeSession` uses it for a model whose capabilities declare `Conversation = "continuous"`, over an application relay (`Api.Websocket` with `Api.Protocols`) or with a client secret (`Api.Token`, which needs an explicit `client-secret-websocket` connection). The browser's audio APIs have no .NET counterpart, so the host supplies them in `RealtimeSessionOptions.AudioEnvironment`: a factory for `IRealtimeAudioContext` (the `AudioContext`) and, optionally, `GetUserMediaAsync` for a microphone the session opens itself. A stream you pass in `RealtimeConnectOptions.Stream` must implement `IRealtimeMediaStream`, and a continuous session never stops its tracks. A legacy (token-based, turn-based) session takes ownership of a stream you pass and stops its tracks when capture stops, as `ai` does. A session over a token-based legacy WebSocket also uses `GetUserMediaAsync` when `ResumeAudioCapture` has no supplied stream. It owns that stream and stops its tracks when capture stops, the session disconnects, or a late microphone arrives after either.

```csharp
var session = new MySession(
    new RealtimeSessionOptions(model, new RealtimeSessionApi { Websocket = "wss://app.example/live" })
    {
        AudioEnvironment = new RealtimeAudioEnvironment(
            rate => new MyAudioContext(rate),
            () => MyMicrophone.OpenAsync()
        ),
    }
);
await session.Connect();
```

- The session sends `session-start` first. The microphone starts once the provider answers `session-started`.
- A single-sided `InputAudioFormatRate` or `OutputAudioFormatRate` sets both directions. Conflicting rates are left for the provider to validate. The configuration you pass is never mutated.
- Only `audio/pcm` at 8000 to 96000 Hz is accepted. Another codec fails before a socket or an audio context is created.
- `MaxPlaybackBufferSeconds` (default 2) bounds the playback buffer. Past it, playback pauses and `OnError` is called until `ResumePlayback()`.
- Changing the audio format with `session-update` needs a reconnect. Text, tool output and JSON audio commands are application-owned: use `context-append` for context.
- Eight microphone frames with a send still pending are allowed. The next frame fails the connection. A microphone frame that fails to send, for example past the wire budgets above, fails it too. A rejected `SendEvent` such as an oversized `context-append` leaves the connection open.

For a non-continuous (legacy) WebSocket session, `ResumeAudioCapture()` without a stream passed to `StartAudioCapture` or `RealtimeConnectOptions.Stream` opens the microphone through `AudioEnvironment.GetUserMediaAsync`, as `resumeAudioCapture` does with `getUserMedia`; without it the call throws `UnsupportedFunctionalityException`. The session owns that microphone: it stops the tracks when capture stops, when a newer capture request supersedes the pending one, or when the capture cannot start (.NET-only cleanup).

## Realtime over WebRTC

`BrowserRealtimeWebRTC` ports the WebRTC transport of `ai`. It exchanges an SDP offer for an answer through your application's endpoint, opens a data channel for events, publishes the microphone and plays the model's audio. WebRTC, the microphone and the audio element have no .NET counterpart, so the host supplies them in a `RealtimeWebRTCEnvironment`: factories for `IRealtimePeerConnection`, the microphone (`IRealtimeMediaStream`), `IRealtimeAudioElement` and a media stream, plus an optional `SendAsync` that sends the session request.

```csharp
var environment = new RealtimeWebRTCEnvironment(
    () => new MyPeerConnection(),
    () => MyMicrophone.OpenAsync(),
    () => new MyAudioElement(),
    tracks => new MyMediaStream(tracks)
)
{
    SendAsync = (request, ct) => appHttpClient.SendAsync(request, ct),
};
using var webrtc = new BrowserRealtimeWebRTC(
    new BrowserRealtimeWebRTCOptions(model, onEvent, onError, onClose, onCapturing, onPlaying, environment)
);
await webrtc.ConnectAsync(new BrowserRealtimeWebRTCConnectOptions("https://app.example/realtime", 15_000));
```

- `BrowserRealtimeWebRTCConnectOptions.TimeoutMs` must be greater than zero, and `BrowserRealtimeWebRTCOptions.DisconnectTimeoutMs` (default 5000) must not be negative. Otherwise the constructor or setter throws `ArgumentOutOfRangeException`.
- `Api` must be an absolute URL unless you set `RealtimeWebRTCEnvironment.SendAsync`. The default shared `HttpClient` has no base address, so a relative endpoint throws an `ArgumentException` before any resource is opened. With `SendAsync` you resolve the endpoint yourself.
- The transport serializes its state changes, so timers and peer events from other threads are safe. `Dispose` reports `OnCapturing(false)` and `OnPlaying(false)` only when it retires an existing session, not when `ConnectAsync` starts the first one.
- The model must return a `RealtimeModelV4WebRTCConfig` from `GetWebRTCConfig()`. `IClientRealtimeModel.GetWebRTCConfig` is a required member, so a custom `IClientRealtimeModel` must add it (return `null` when the model has no WebRTC setup). `ConnectAsync` then throws `InvalidOperationException`.

## Realtime sessions over WebRTC

`AbstractRealtimeSession` (`AbstractRealtimeSession` in `ai`) drives `BrowserRealtimeWebRTC` when `RealtimeSessionApi.Session` is set. It is the application endpoint that exchanges the SDP offer. The session posts JSON `{ sdp, sessionConfig }` to that endpoint and expects JSON `{ sdp, sessionId }` back. The answer must contain nonempty `sdp` and `sessionId` strings (after trimming), and the response body is limited to 1 MiB. On the server, authenticate the application user, validate the offer and the allowed settings, and exchange the SDP with the provider key. The model must return a `RealtimeModelV4WebRTCConfig` from `GetWebRTCConfig()`. Otherwise the session throws `InvalidOperationException`.

The browser's `RTCPeerConnection`, `getUserMedia`, audio element and `fetch` have no .NET counterpart. The host supplies them in `RealtimeSessionOptions.WebRTCEnvironment`, the same `RealtimeWebRTCEnvironment` described above. A WebRTC session without it throws `InvalidOperationException`.

```csharp
var session = new MySession(
    new RealtimeSessionOptions(model, new RealtimeSessionApi { Session = "https://app.example/api/realtime-live" })
    {
        WebRTCEnvironment = environment,
        RtcDisconnectTimeoutMs = 5_000,
    }
);
await session.Connect(new RealtimeConnectOptions { Capture = false });
```

- WebRTC negotiates audio through SDP, so omit fixed audio formats and the PCM-only `MaxPlaybackBufferSeconds`. Audio travels as media, and JSON audio commands are rejected.
- `Connect(new RealtimeConnectOptions { Capture = false })` starts without microphone capture. `ResumeAudioCapture()` can attach a microphone later.
- `RtcDisconnectTimeoutMs` (default 5000) is the grace period for a disconnected peer to recover before the session closes. It must be positive.
- One live audio track is selected per attachment, preferring an enabled, unmuted track. `IsCapturing` follows that sender track and never switches tracks automatically. Caller-owned tracks are detached without being stopped or disabled.
- If detaching a track fails, the peer is closed to stop transmission and the borrowed tracks stay untouched.
- Autoplay may need a user gesture followed by `ResumePlayback()`.
- Client delegation stays application-handled, and Live session updates remain unsupported.
