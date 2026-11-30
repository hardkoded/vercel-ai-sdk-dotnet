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

By default the transport opens a `ClientRealtimeWebSocket`, a `ClientWebSocket` adapter. Set `BrowserRealtimeTransportOptions.CreateWebSocket` to supply another `IRealtimeWebSocket`. It stands in for the browser `WebSocket` constructor.

The final URL, from the model or the relay, must be an absolute `ws://` or `wss://` URL with a host and no fragment. Otherwise `Connect` throws before it opens a socket.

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
