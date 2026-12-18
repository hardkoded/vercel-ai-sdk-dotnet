// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Vercel.AI.Meta;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("META_API_KEY")))
{
    Console.WriteLine("Set META_API_KEY to run this example.");
    return;
}

// The session handshake carries the API key, so connect from the server.
var model = MetaProvider.Create().ExperimentalRealtime("muse-realtime-voice-1.0");
var connection = await model.GetServerWebSocketConfigAsync(
    RealtimeModelV4SessionIntent.Conversation,
    CancellationToken.None
);

using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
using var socket = new ClientWebSocket();
foreach (var header in connection.Headers)
{
    socket.Options.SetRequestHeader(header.Key, header.Value);
}

await socket.ConnectAsync(new Uri(connection.Url), timeout.Token);

async Task SendAsync(RealtimeModelV4ClientEvent clientEvent)
{
    var frame = (await model.SerializeClientEventAsync(clientEvent))!.ToJsonString();
    await socket.SendAsync(
        Encoding.UTF8.GetBytes(frame),
        WebSocketMessageType.Text,
        endOfMessage: true,
        timeout.Token
    );
}

await SendAsync(
    new RealtimeModelV4ClientEvent("session-update")
    {
        Config = new RealtimeModelV4SessionConfig
        {
            Instructions = "You are a friendly assistant. Keep answers short.",
            Voice = "rain",
        },
    }
);

var audioBytes = 0;
var buffer = new byte[64 * 1024];
while (true)
{
    using var message = new MemoryStream();
    WebSocketReceiveResult received;
    do
    {
        received = await socket.ReceiveAsync(buffer, timeout.Token);
        if (received.MessageType == WebSocketMessageType.Close)
        {
            throw new InvalidOperationException("Socket closed before the reply finished.");
        }

        message.Write(buffer, 0, received.Count);
    } while (!received.EndOfMessage);

    using var document = JsonDocument.Parse(message.ToArray());
    var serverEvent = model.ParseServerEvent(document.RootElement);
    switch (serverEvent.Type)
    {
        case "session-created":
            // Without microphone audio, ask the model to speak first.
            await SendAsync(
                new RealtimeModelV4ClientEvent("context-append")
                {
                    Content = "Greet the user and share one fun fact about otters.",
                }
            );
            await SendAsync(new RealtimeModelV4ClientEvent("response-create"));
            break;
        case "audio-delta":
            audioBytes += Convert.FromBase64String(serverEvent.Delta!).Length;
            break;
        case "audio-transcript-delta":
            Console.Write(serverEvent.Delta);
            break;
        case "response-done":
            Console.WriteLine(
                $"\nStatus: {serverEvent.Status}, audio: {audioBytes / 48_000.0:F1}s"
            );
            // The session is billed while the socket is open, so close it promptly.
            await socket.CloseAsync(
                WebSocketCloseStatus.NormalClosure,
                null,
                CancellationToken.None
            );
            return;
        case "error":
            throw new InvalidOperationException(serverEvent.Message);
    }
}
