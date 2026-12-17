// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace LiveCamera;

/// <summary>
/// Opens a short Gemini Live session per request. A long-lived session keeps calling the tool
/// or speaking after the tool result, so each frame gets its own.
/// </summary>
internal sealed class CameraAssistant(GatewayRealtimeModel model)
{
    // The model misses the frame when the prompt arrives right behind it.
    private static readonly TimeSpan FrameSettleTime = TimeSpan.FromMilliseconds(600);

    private static readonly RealtimeModelV4ToolDefinition ReportTool = new(
        "report_elements",
        "Report the elements visible in the camera frame.",
        JsonSchemas.FromType<ScanResult>()
    );

    public async Task<ScanResult> ScanAsync(string frame, CancellationToken cancellationToken)
    {
        await foreach (
            var message in ExchangeAsync(
                frame,
                "Call report_elements with every distinct element you can see in the camera frame.",
                "You identify objects in camera frames. Always answer by calling report_elements.",
                ReportTool,
                cancellationToken
            )
        )
        {
            if (message.Type == "function-call-arguments-done")
            {
                return ParseArguments(message.Arguments!);
            }

            if (message.Type == "response-done")
            {
                ThrowIfFailed(message);
                throw new AiSdkException("The model answered without reporting any elements.");
            }
        }

        throw new AiSdkException("The model closed the session without reporting anything.");
    }

    public async Task<Answer> AskAsync(
        string frame,
        string question,
        CancellationToken cancellationToken
    )
    {
        var text = new StringBuilder();
        var audio = new List<string>();
        await foreach (
            var message in ExchangeAsync(
                frame,
                question,
                "Answer questions about the camera frame in one or two short sentences.",
                tool: null,
                cancellationToken
            )
        )
        {
            switch (message.Type)
            {
                case "audio-transcript-delta":
                    text.Append(message.Delta);
                    break;
                case "audio-delta":
                    audio.Add(message.Delta!);
                    break;
                case "response-done":
                    ThrowIfFailed(message);
                    return new Answer(text.ToString(), audio);
            }
        }

        throw new AiSdkException("The model closed the session before finishing its answer.");
    }

    private static void ThrowIfFailed(RealtimeModelV4ServerEvent responseDone)
    {
        if (responseDone.Status != "completed")
        {
            throw new AiSdkException(
                $"The model response ended with status '{responseDone.Status}'."
            );
        }
    }

    private static ScanResult ParseArguments(string arguments)
    {
        try
        {
            var result = JsonSerializer.Deserialize<ScanResult>(
                arguments,
                JsonSchemas.TypeOptions
            )!;
            // The serializer cannot express the box length or reject a null item.
            return new ScanResult([.. result.Elements.Where(e => e is { Box.Length: 4 })]);
        }
        catch (JsonException exception)
        {
            throw new AiSdkException(
                "The model sent arguments that do not match the tool schema.",
                exception
            );
        }
    }

    private async IAsyncEnumerable<RealtimeModelV4ServerEvent> ExchangeAsync(
        string frame,
        string prompt,
        string instructions,
        RealtimeModelV4ToolDefinition? tool,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(30));
        var connection = await model.GetServerWebSocketConfigAsync(
            RealtimeModelV4SessionIntent.Conversation,
            timeout.Token
        );
        using var socket = new ClientWebSocket();
        foreach (var header in connection.Headers)
        {
            socket.Options.SetRequestHeader(header.Key, header.Value);
        }

        await socket.ConnectAsync(new Uri(connection.Url), timeout.Token);
        await SendEventAsync(
            new RealtimeModelV4ClientEvent("session-update")
            {
                Config = new RealtimeModelV4SessionConfig
                {
                    Instructions = instructions,
                    OutputModalities = ["audio"],
                    OutputAudioTranscription = new RealtimeModelV4AudioTranscription(),
                    Tools = tool is null ? null : [tool],
                },
            }
        );

        var buffer = new byte[16 * 1024];
        using var received = new MemoryStream();
        try
        {
            while (true)
            {
                var result = await socket.ReceiveAsync(buffer, timeout.Token);
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    throw new AiSdkException(
                        $"Realtime connection closed ({(int?)result.CloseStatus}): {result.CloseStatusDescription}"
                    );
                }

                received.Write(buffer, 0, result.Count);
                if (!result.EndOfMessage)
                {
                    continue;
                }

                using var document = JsonDocument.Parse(received.ToArray());
                received.SetLength(0);
                var serverEvent = ((IClientRealtimeModel)model).ParseServerEvent(
                    document.RootElement
                )[0];
                if (serverEvent.Type == "error")
                {
                    throw new AiSdkException(serverEvent.Message ?? "Realtime error.");
                }

                if (serverEvent.Type == "session-created")
                {
                    // RealtimeModelV4ClientEvent has no video frame yet, so the example has its own.
                    await SendAsync(
                        JsonSerializer.SerializeToNode(
                            new VideoFrame(frame),
                            JsonSchemas.TypeOptions
                        )!
                    );
                    await Task.Delay(FrameSettleTime, timeout.Token);
                    await SendEventAsync(
                        new RealtimeModelV4ClientEvent("conversation-item-create")
                        {
                            Item = new RealtimeModelV4ConversationItem("text-message")
                            {
                                Role = "user",
                                Text = prompt,
                            },
                        }
                    );
                    await SendEventAsync(new RealtimeModelV4ClientEvent("response-create"));
                }

                yield return serverEvent;
            }
        }
        finally
        {
            // Close cleanly so the Gateway ends the billed session right away.
            if (socket.State == WebSocketState.Open)
            {
                using var closing = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                try
                {
                    await socket.CloseOutputAsync(
                        WebSocketCloseStatus.NormalClosure,
                        null,
                        closing.Token
                    );
                }
                catch (Exception exception)
                    when (exception is WebSocketException or OperationCanceledException)
                {
                    // Closing is best effort.
                }
            }
        }

        async Task SendEventAsync(RealtimeModelV4ClientEvent clientEvent)
        {
            var json = await model.SerializeClientEventAsync(
                clientEvent,
                RealtimeModelV4SessionIntent.Conversation
            );
            await SendAsync(json!);
        }

        Task SendAsync(JsonNode json) =>
            socket.SendAsync(
                Encoding.UTF8.GetBytes(json.ToJsonString()),
                WebSocketMessageType.Text,
                endOfMessage: true,
                timeout.Token
            );
    }
}
