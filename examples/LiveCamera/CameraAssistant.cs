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

namespace LiveCamera;

/// <summary>One thing the model found. The box is <c>[ymin, xmin, ymax, xmax]</c> on a 0-1000 scale.</summary>
internal sealed record Element(string Label, double[] Box);

internal sealed record ScanResult(IReadOnlyList<Element> Elements);

/// <summary>A spoken answer. <c>Audio</c> is base64 PCM16, 24 kHz, mono.</summary>
internal sealed record Answer(string Text, IReadOnlyList<string> Audio);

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
        JsonElement.Parse(
            """
            {
              "type": "object",
              "properties": {
                "elements": {
                  "type": "array",
                  "items": {
                    "type": "object",
                    "properties": {
                      "label": { "type": "string", "description": "Short name of the element." },
                      "box_2d": { "type": "array", "items": { "type": "integer" }, "description": "[ymin, xmin, ymax, xmax] scaled 0-1000." }
                    },
                    "required": ["label", "box_2d"]
                  }
                }
              },
              "required": ["elements"]
            }
            """
        )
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
            var type = message.GetProperty("type").GetString();
            if (type == "function-call-arguments-done")
            {
                return new ScanResult(ParseElements(message.GetProperty("arguments").GetString()!));
            }

            if (type == "response-done")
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
            switch (message.GetProperty("type").GetString())
            {
                case "audio-transcript-delta":
                    text.Append(message.GetProperty("delta").GetString());
                    break;
                case "audio-delta":
                    audio.Add(message.GetProperty("delta").GetString()!);
                    break;
                case "response-done":
                    ThrowIfFailed(message);
                    return new Answer(text.ToString(), audio);
            }
        }

        throw new AiSdkException("The model closed the session before finishing its answer.");
    }

    private static void ThrowIfFailed(JsonElement responseDone)
    {
        var status = responseDone.TryGetProperty("status", out var value)
            ? value.GetString()
            : null;
        if (status != "completed")
        {
            throw new AiSdkException($"The model response ended with status '{status}'.");
        }
    }

    // Skips malformed items so one bad entry does not discard the rest of the scan.
    private static List<Element> ParseElements(string arguments)
    {
        var elements = new List<Element>();
        using var document = JsonDocument.Parse(arguments);
        if (
            !document.RootElement.TryGetProperty("elements", out var items)
            || items.ValueKind != JsonValueKind.Array
        )
        {
            return elements;
        }

        foreach (var item in items.EnumerateArray())
        {
            if (
                item.ValueKind == JsonValueKind.Object
                && item.TryGetProperty("label", out var label)
                && label.ValueKind == JsonValueKind.String
                && item.TryGetProperty("box_2d", out var box)
                && box.ValueKind == JsonValueKind.Array
                && box.GetArrayLength() == 4
                && box.EnumerateArray().All(v => v.ValueKind == JsonValueKind.Number)
            )
            {
                elements.Add(
                    new Element(
                        label.GetString()!,
                        box.EnumerateArray().Select(v => v.GetDouble()).ToArray()
                    )
                );
            }
        }

        return elements;
    }

    private async IAsyncEnumerable<JsonElement> ExchangeAsync(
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
                var message = document.RootElement;
                var type = message.GetProperty("type").GetString();
                if (type == "error")
                {
                    throw new AiSdkException(
                        message.TryGetProperty("message", out var error)
                            ? error.GetString() ?? "Realtime error."
                            : "Realtime error."
                    );
                }

                if (type == "session-created")
                {
                    // RealtimeModelV4ClientEvent has no video frame yet, so this one is written by hand.
                    await SendAsync(
                        new JsonObject
                        {
                            ["type"] = "input-video-append",
                            ["frame"] = frame,
                            ["mediaType"] = "image/jpeg",
                        }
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

                yield return message.Clone();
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
