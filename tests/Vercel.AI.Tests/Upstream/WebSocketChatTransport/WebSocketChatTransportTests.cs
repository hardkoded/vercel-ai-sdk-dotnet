// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream.Chat;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.WebSocketChatTransport.MockWebSocketHarness;
using Transport = Vercel.AI.Ui.WebSocketChatTransport;

namespace Vercel.AI.Tests.Upstream.WebSocketChatTransport;

/// <summary>Port of <c>websocket-chat-transport.test.ts</c> &gt; <c>WebSocketChatTransport</c>.</summary>
public sealed class WebSocketChatTransportTests
{
    private const string Prefix =
        "packages/ai/src/ui/websocket-chat-transport.test.ts::WebSocketChatTransport::";

    private static UIMessage UserText(string id, string text) =>
        new(UIMessageRole.User, [new TextUIPart(text)]) { Id = id };

    private static JsonObject Chunk(string requestId, int sequence, JsonNode chunk) =>
        new()
        {
            ["type"] = "chunk",
            ["requestId"] = requestId,
            ["sequence"] = sequence,
            ["chunk"] = chunk,
        };

    private static JsonObject TextStart(string id) =>
        new() { ["type"] = "text-start", ["id"] = id };

    private static JsonObject Frame(string type, string requestId) =>
        new() { ["type"] = type, ["requestId"] = requestId };

    private static string RequestId(JsonObject frame) => (string)frame["requestId"]!;

    private static void AssertJson(JsonNode expected, JsonNode? actual) =>
        Assert.True(
            JsonNode.DeepEquals(expected, actual),
            "Expected " + expected.ToJsonString() + " but was " + actual?.ToJsonString()
        );

    [Fact]
    [UpstreamTest(
        Prefix + "sends merged request configuration and transformed messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_merged_request_configuration_and_transformed_messages()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(
            new WebSocketChatTransportInitOptions
            {
                Url = "https://example.com/chat?existing=yes",
                Protocols = ["ai-chat"],
                Params = Resolvable<IReadOnlyDictionary<string, string>>.From(
                    new Dictionary<string, string> { ["token"] = "abc" }
                ),
                Headers = Resolvable<IReadOnlyDictionary<string, string>>.From(
                    new Dictionary<string, string> { ["Authorization"] = "Bearer transport" }
                ),
                Body = Resolvable<JsonObject>.From(new JsonObject { ["transportValue"] = true }),
                WebSocket = harness.Factory,
                PrepareSendMessagesRequest = options =>
                    Task.FromResult(
                        new PreparedWebSocketChatTransportSendMessagesRequest
                        {
                            Messages = options.Messages.Skip(options.Messages.Count - 1).ToList(),
                            Headers = new Dictionary<string, string>(options.Headers)
                            {
                                ["x-prepared"] = "yes",
                            },
                            Body = new JsonObject
                            {
                                ["transportValue"] = options.Body["transportValue"]!.DeepClone(),
                                ["requestValue"] = options.Body["requestValue"]!.DeepClone(),
                                ["prepared"] = true,
                            },
                        }
                    ),
            }
        );

        var sendPromise = transport.SendMessagesAsync(
            new ChatTransportSendMessagesOptions
            {
                ChatId = "chat-1",
                MessageId = "message-2",
                Trigger = ChatTrigger.SubmitMessage,
                Messages = [UserText("message-1", "first"), UserText("message-2", "second")],
                Headers = new Dictionary<string, string> { ["Authorization"] = "Bearer request" },
                Body = new JsonObject { ["requestValue"] = true },
                Metadata = new JsonObject { ["source"] = "test" },
                AbortSignal = new AbortController().Signal,
            }
        );

        var socket = await harness.OpenPendingConnection();
        await sendPromise;

        Assert.Equal("wss://example.com/chat?existing=yes&token=abc", socket.Url.AbsoluteUri);
        Assert.Equal(["ai-chat"], socket.Protocols);
        var frame = socket.ReadFrame();
        Assert.Equal("send", (string)frame["type"]!);
        Assert.Equal("chat-1", (string)frame["id"]!);
        Assert.Equal("submit-message", (string)frame["trigger"]!);
        Assert.Equal("message-2", (string)frame["messageId"]!);
        AssertJson(
            JsonNode.Parse(
                """[{"id":"message-2","role":"user","parts":[{"type":"text","text":"second"}]}]"""
            )!,
            frame["messages"]
        );
        AssertJson(
            JsonNode.Parse("""{"authorization":"Bearer request","x-prepared":"yes"}""")!,
            frame["headers"]
        );
        AssertJson(
            JsonNode.Parse("""{"transportValue":true,"requestValue":true,"prepared":true}""")!,
            frame["body"]
        );
        AssertJson(JsonNode.Parse("""{"source":"test"}""")!, frame["metadata"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "streams validated chunks and closes on end",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Streams_validated_chunks_and_closes_on_end()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var streamPromise = transport.SendMessagesAsync(Send());
        var socket = await harness.OpenPendingConnection();
        var stream = await streamPromise;
        var frame = socket.ReadFrame();
        await using var reader = stream.GetAsyncEnumerator();

        socket.ReceiveBinary(Chunk(RequestId(frame), 0, TextStart("text-1")));
        AssertJson(TextStart("text-1"), await Read(reader));

        socket.Receive(Frame("end", RequestId(frame)));
        Assert.Null(await Read(reader));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reuses one connection for sequential requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reuses_one_connection_for_sequential_requests()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var firstPromise = transport.SendMessagesAsync(Send());
        var socket = await harness.OpenPendingConnection();
        var firstStream = await firstPromise;
        var firstFrame = socket.ReadFrame();
        socket.Receive(Frame("end", RequestId(firstFrame)));
        await foreach (var _ in firstStream) { }

        await transport.SendMessagesAsync(Send(messageId: "message-2"));

        Assert.Single(harness.Instances);
        Assert.Equal(2, socket.SentCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "correlates concurrent response streams by request id",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Correlates_concurrent_response_streams_by_request_id()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var firstPromise = transport.SendMessagesAsync(Send());
        var secondPromise = transport.SendMessagesAsync(Send("chat-2", "message-2"));

        var socket = await harness.OpenPendingConnection();
        var firstStream = await firstPromise;
        var secondStream = await secondPromise;
        var frames = new[] { socket.ReadFrame(0), socket.ReadFrame(1) };
        var firstFrame = frames.Single(frame => (string)frame["id"]! == "chat-1");
        var secondFrame = frames.Single(frame => (string)frame["id"]! == "chat-2");
        await using var firstReader = firstStream.GetAsyncEnumerator();
        await using var secondReader = secondStream.GetAsyncEnumerator();

        socket.Receive(Chunk(RequestId(secondFrame), 0, TextStart("second")));
        socket.Receive(Chunk(RequestId(firstFrame), 0, TextStart("first")));

        AssertJson(TextStart("first"), await Read(firstReader));
        AssertJson(TextStart("second"), await Read(secondReader));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps shared requests usable when another request aborts during chunk validation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_shared_requests_usable_when_another_request_aborts_during_chunk_validation()
    {
        var harness = new MockWebSocketHarness();
        var firstAbortController = new AbortController();
        var validationGate = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var validationStarted = 0;
        var transport = new GatedTransport(harness.Options(), async value =>
        {
            Interlocked.Increment(ref validationStarted);
            await validationGate.Task;
            return JsonNode.Parse(value.GetRawText())!.AsObject();
        });

        var firstPromise = transport.SendMessagesAsync(
            Send(abortSignal: firstAbortController.Signal)
        );
        var secondPromise = transport.SendMessagesAsync(Send("chat-2", "message-2"));

        var socket = await harness.OpenPendingConnection();
        var firstStream = await firstPromise;
        var secondStream = await secondPromise;
        await using var firstReader = firstStream.GetAsyncEnumerator();
        await using var secondReader = secondStream.GetAsyncEnumerator();
        var frames = new[] { socket.ReadFrame(0), socket.ReadFrame(1) };
        var firstFrame = frames.Single(frame => (string)frame["id"]! == "chat-1");
        var secondFrame = frames.Single(frame => (string)frame["id"]! == "chat-2");

        socket.Receive(Chunk(RequestId(firstFrame), 0, TextStart("first")));
        await WaitFor(() => Volatile.Read(ref validationStarted) == 1);

        firstAbortController.Abort(null);
        Assert.Null(await Read(firstReader));

        validationGate.SetResult(true);
        socket.Receive(Chunk(RequestId(secondFrame), 0, TextStart("second")));

        AssertJson(TextStart("second"), await Read(secondReader));
        Assert.Empty(socket.CloseCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends an abort frame and closes the local stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_an_abort_frame_and_closes_the_local_stream()
    {
        var harness = new MockWebSocketHarness();
        var abortController = new AbortController();
        var transport = new Transport(harness.Options());

        var streamPromise = transport.SendMessagesAsync(Send(abortSignal: abortController.Signal));
        var socket = await harness.OpenPendingConnection();
        var stream = await streamPromise;
        var sendFrame = socket.ReadFrame();
        await using var reader = stream.GetAsyncEnumerator();

        abortController.Abort(null);

        Assert.Null(await Read(reader));
        await WaitFor(() => socket.SentCount >= 2);
        AssertJson(Frame("abort", RequestId(sendFrame)), socket.ReadFrame(1));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns null when a resume request has no active stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns_null_when_a_resume_request_has_no_active_stream()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var resumePromise = transport.ReconnectToStreamAsync(
            new ChatTransportReconnectToStreamOptions { ChatId = "chat-1" }
        );
        var socket = await harness.OpenPendingConnection();
        await WaitFor(() => socket.SentCount == 1);
        var frame = socket.ReadFrame();
        Assert.Equal("resume", (string)frame["type"]!);

        socket.Receive(Frame("no-active", RequestId(frame)));

        Assert.Null(await resumePromise);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns a resume stream on start before the first chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns_a_resume_stream_on_start_before_the_first_chunk()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var resumePromise = transport.ReconnectToStreamAsync(
            new ChatTransportReconnectToStreamOptions { ChatId = "chat-1" }
        );
        var socket = await harness.OpenPendingConnection();
        await WaitFor(() => socket.SentCount == 1);
        var frame = socket.ReadFrame();

        socket.Receive(Frame("start", RequestId(frame)));
        var stream = await resumePromise;

        Assert.NotNull(stream);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "replays from sequence zero and ignores duplicates within the resumed stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Replays_from_sequence_zero_and_ignores_duplicates_within_the_resumed_stream()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var streamPromise = transport.SendMessagesAsync(Send());
        var firstSocket = await harness.OpenPendingConnection();
        await using var firstReader = (await streamPromise).GetAsyncEnumerator();
        var firstFrame = firstSocket.ReadFrame();

        firstSocket.Receive(Chunk(RequestId(firstFrame), 0, TextStart("text-1")));
        AssertJson(TextStart("text-1"), await Read(firstReader));
        firstSocket.FinishClose();
        await Assert.ThrowsAnyAsync<Exception>(() => Read(firstReader));

        var resumePromise = transport.ReconnectToStreamAsync(
            new ChatTransportReconnectToStreamOptions { ChatId = "chat-1" }
        );
        await WaitFor(() => harness.Instances.Count == 2);
        var secondSocket = harness.Instances[1];
        secondSocket.Open();
        await WaitFor(() => secondSocket.SentCount == 1);
        var resumeFrame = secondSocket.ReadFrame();
        Assert.Equal("resume", (string)resumeFrame["type"]!);
        Assert.False(resumeFrame.ContainsKey("lastSequence"));

        secondSocket.Receive(Frame("start", RequestId(resumeFrame)));
        await using var resumeReader = (await resumePromise)!.GetAsyncEnumerator();
        secondSocket.Receive(Chunk(RequestId(resumeFrame), 0, TextStart("text-1")));
        secondSocket.Receive(Chunk(RequestId(resumeFrame), 0, TextStart("text-1")));
        secondSocket.Receive(
            Chunk(
                RequestId(resumeFrame),
                1,
                new JsonObject
                {
                    ["type"] = "text-delta",
                    ["id"] = "text-1",
                    ["delta"] = "hello",
                }
            )
        );

        AssertJson(TextStart("text-1"), await Read(resumeReader));
        AssertJson(
            JsonNode.Parse("""{"type":"text-delta","id":"text-1","delta":"hello"}""")!,
            await Read(resumeReader)
        );
    }

    private static readonly string[] ResumeChatChunks =
    [
        """{"type":"start","messageId":"assistant-1"}""",
        """{"type":"text-start","id":"text-1"}""",
        """{"type":"text-delta","id":"text-1","delta":"Hello"}""",
        """{"type":"text-delta","id":"text-1","delta":" world"}""",
        """{"type":"text-end","id":"text-1"}""",
        """{"type":"reasoning-start","id":"reasoning-1"}""",
        """{"type":"reasoning-delta","id":"reasoning-1","delta":"Let me"}""",
        """{"type":"reasoning-delta","id":"reasoning-1","delta":" think"}""",
        """{"type":"reasoning-end","id":"reasoning-1"}""",
        """{"type":"tool-input-start","toolCallId":"call-1","toolName":"weather"}""",
        """{"type":"tool-input-delta","toolCallId":"call-1","inputTextDelta":"{\"city\":\"Pa"}""",
        """{"type":"tool-input-delta","toolCallId":"call-1","inputTextDelta":"ris\"}"}""",
        """{"type":"tool-input-available","toolCallId":"call-1","toolName":"weather","input":{"city":"Paris"}}""",
        """{"type":"tool-output-available","toolCallId":"call-1","output":"sunny"}""",
        """{"type":"data-progress","id":"progress","data":1}""",
        """{"type":"data-progress","id":"progress","data":2}""",
        """{"type":"finish","finishReason":"stop"}""",
    ];

    [Theory]
    [InlineData("text", 2)]
    [InlineData("reasoning", 6)]
    [InlineData("tool input", 10)]
    [InlineData("data", 14)]
    [UpstreamTest(
        Prefix + "resumes Chat after an interruption during $name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Resumes_Chat_after_an_interruption_during_name(string name, int lastSequence)
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());
        var chat = new TestChat(new ChatInit { Id = "chat-1", Transport = transport });

        var sending = chat.SendMessageAsync(new SendMessageInput { Text = "hello" });
        var socket = await harness.OpenPendingConnection();
        await WaitFor(() => socket.SentCount == 1);
        var frame = socket.ReadFrame();
        for (var sequence = 0; sequence <= lastSequence; sequence++)
        {
            socket.Receive(
                Chunk(RequestId(frame), sequence, JsonNode.Parse(ResumeChatChunks[sequence])!)
            );
        }

        await WaitFor(() =>
            chat.LastMessage?.Parts.Any(part =>
                name switch
                {
                    "text" => part is TextUIPart { Text: "Hello" },
                    "reasoning" => part is ReasoningUIPart { Text: "Let me" },
                    "tool input" => part is ToolUIPart tool
                        && tool.ToolName == "weather"
                        && tool.Input?.GetProperty("city").GetString() == "Pa",
                    _ => part is DataUIPart { Type: "data-progress" },
                }
            ) == true
        );
        socket.FinishClose();
        await sending;
        Assert.Equal(ChatStatus.Error, chat.Status);

        var resuming = chat.ResumeStreamAsync();
        await WaitFor(() => harness.Instances.Count == 2);
        var secondSocket = harness.Instances[1];
        secondSocket.Open();
        await WaitFor(() => secondSocket.SentCount == 1);
        var resumeFrame = secondSocket.ReadFrame();
        Assert.Equal("resume", (string)resumeFrame["type"]!);
        secondSocket.Receive(Frame("start", RequestId(resumeFrame)));
        // Follow the documented server protocol, including its optional cursor.
        var cursor = resumeFrame["lastSequence"] is { } last ? (int)last : -1;
        for (var sequence = 0; sequence < ResumeChatChunks.Length; sequence++)
        {
            if (sequence > cursor)
            {
                secondSocket.Receive(
                    Chunk(
                        RequestId(resumeFrame),
                        sequence,
                        JsonNode.Parse(ResumeChatChunks[sequence])!
                    )
                );
            }
        }

        secondSocket.Receive(Frame("end", RequestId(resumeFrame)));
        await resuming;

        Assert.Null(chat.Error);
        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Equal(2, chat.Messages.Count);
        var message = chat.LastMessage!;
        Assert.Equal("assistant-1", message.Id);
        Assert.Equal(4, message.Parts.Count);
        var text = Assert.IsType<TextUIPart>(message.Parts[0]);
        Assert.Equal("Hello world", text.Text);
        Assert.Equal("done", text.State);
        var reasoning = Assert.IsType<ReasoningUIPart>(message.Parts[1]);
        Assert.Equal("Let me think", reasoning.Text);
        Assert.Equal("done", reasoning.State);
        var tool = Assert.IsType<ToolUIPart>(message.Parts[2]);
        Assert.Equal("weather", tool.ToolName);
        Assert.Equal("call-1", tool.ToolCallId);
        Assert.Equal("Paris", tool.Input!.Value.GetProperty("city").GetString());
        Assert.Equal("sunny", tool.Output!.Value.GetString());
        Assert.Equal(ToolUIPartState.OutputAvailable, tool.State);
        var data = Assert.IsType<DataUIPart>(message.Parts[3]);
        Assert.Equal("data-progress", data.Type);
        Assert.Equal("progress", data.Id);
        Assert.Equal(2, data.Data.GetInt32());
        transport.Close();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "serializes concurrent writes before checking backpressure",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Serializes_concurrent_writes_before_checking_backpressure()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var firstPromise = transport.SendMessagesAsync(Send());
        var secondPromise = transport.SendMessagesAsync(Send("chat-2", "message-2"));
        // Threads run the sends here: hook the socket before it opens, or the first frame can be written before OnSend is set.
        await WaitFor(() => harness.Instances.Count == 1);
        var socket = harness.Instances[0];
        socket.OnSend = () =>
        {
            if (socket.SentCount == 1)
            {
                socket.BufferedAmount = 2 * 1024 * 1024;
            }
        };
        socket.Open();

        // Either caller can win the send queue: wait for the first frame, whoever sent it.
        // The mock records a frame before it calls OnSend: wait for the callback to raise the buffer too.
        await WaitFor(() => socket.SentCount == 1 && socket.BufferedAmount > 0);
        await Task.Delay(30);
        Assert.Equal(1, socket.SentCount);

        socket.BufferedAmount = 0;
        await firstPromise;
        await secondPromise;
        Assert.Equal(2, socket.SentCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "decodes Blob response frames",
        Coverage = UpstreamCoverage.Covered,
        Note = "A browser Blob has no .NET equivalent. The frame arrives as a ReadOnlyMemory<byte>, the other buffer payload the WebSocket helpers read."
    )]
    public async Task Decodes_Blob_response_frames()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var streamPromise = transport.SendMessagesAsync(Send());
        var socket = await harness.OpenPendingConnection();
        await using var reader = (await streamPromise).GetAsyncEnumerator();
        var frame = socket.ReadFrame();

        socket.ReceiveBlob(Chunk(RequestId(frame), 0, TextStart("text-1")));

        AssertJson(TextStart("text-1"), await Read(reader));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors a stream when the server sends an error frame",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Errors_a_stream_when_the_server_sends_an_error_frame()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var streamPromise = transport.SendMessagesAsync(Send());
        var socket = await harness.OpenPendingConnection();
        await using var reader = (await streamPromise).GetAsyncEnumerator();
        var frame = socket.ReadFrame();

        var error = Frame("error", RequestId(frame));
        error["errorText"] = "Request failed.";
        socket.Receive(error);

        var thrown = await Assert.ThrowsAnyAsync<Exception>(() => Read(reader));
        Assert.Contains("Request failed.", thrown.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects nullable error text as an invalid response frame",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_nullable_error_text_as_an_invalid_response_frame()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var streamPromise = transport.SendMessagesAsync(Send());
        var socket = await harness.OpenPendingConnection();
        await using var reader = (await streamPromise).GetAsyncEnumerator();
        var frame = socket.ReadFrame();

        var error = Frame("error", RequestId(frame));
        error["errorText"] = null;
        socket.Receive(error);

        var thrown = await Assert.ThrowsAnyAsync<Exception>(() => Read(reader));
        Assert.Contains("Invalid WebSocket chat error response.", thrown.Message);
        Assert.Equal([(1011, "WebSocket chat transport error")], socket.CloseCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "closes the connection for an unknown active response type",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Closes_the_connection_for_an_unknown_active_response_type()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var streamPromise = transport.SendMessagesAsync(Send());
        var socket = await harness.OpenPendingConnection();
        await using var reader = (await streamPromise).GetAsyncEnumerator();
        var frame = socket.ReadFrame();

        socket.Receive(Frame("future-frame", RequestId(frame)));

        var thrown = await Assert.ThrowsAnyAsync<Exception>(() => Read(reader));
        Assert.Contains("Unknown WebSocket chat response type: future-frame.", thrown.Message);
        Assert.Equal([(1011, "WebSocket chat transport error")], socket.CloseCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects out-of-order response chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_out_of_order_response_chunks()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var streamPromise = transport.SendMessagesAsync(Send());
        var socket = await harness.OpenPendingConnection();
        await using var reader = (await streamPromise).GetAsyncEnumerator();
        var frame = socket.ReadFrame();

        socket.Receive(Chunk(RequestId(frame), 1, TextStart("text-1")));

        var thrown = await Assert.ThrowsAnyAsync<Exception>(() => Read(reader));
        Assert.Contains("Out-of-order WebSocket chat chunk sequence.", thrown.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not send a request aborted while the connection is pending",
        Coverage = UpstreamCoverage.Covered,
        Note = "The AbortError of the browser is an OperationCanceledException."
    )]
    public async Task Does_not_send_a_request_aborted_while_the_connection_is_pending()
    {
        var harness = new MockWebSocketHarness();
        var abortController = new AbortController();
        var transport = new Transport(harness.Options());

        var sendPromise = transport.SendMessagesAsync(Send(abortSignal: abortController.Signal));
        await WaitFor(() => harness.Instances.Count == 1);
        abortController.Abort(null);

        await Assert.ThrowsAsync<OperationCanceledException>(() => sendPromise);
        Assert.Equal(0, harness.Instances[0].SentCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "handles abort, connection close, and transport close races",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_abort_connection_close_and_transport_close_races()
    {
        var harness = new MockWebSocketHarness();
        var abortController = new AbortController();
        var transport = new Transport(harness.Options());

        var streamPromise = transport.SendMessagesAsync(Send(abortSignal: abortController.Signal));
        var socket = await harness.OpenPendingConnection();
        await using var reader = (await streamPromise).GetAsyncEnumerator();

        abortController.Abort(null);
        socket.FinishClose();
        transport.Close();

        Assert.Null(await Read(reader));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors active streams when the connection closes unexpectedly",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Errors_active_streams_when_the_connection_closes_unexpectedly()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var streamPromise = transport.SendMessagesAsync(Send());
        var socket = await harness.OpenPendingConnection();
        await using var reader = (await streamPromise).GetAsyncEnumerator();

        socket.FinishClose(1006, "network lost");

        var thrown = await Assert.ThrowsAnyAsync<Exception>(() => Read(reader));
        Assert.Contains(
            "WebSocket chat network connection closed (code 1006: network lost).",
            thrown.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "closes the connection when a response frame is malformed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Closes_the_connection_when_a_response_frame_is_malformed()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var streamPromise = transport.SendMessagesAsync(Send());
        var socket = await harness.OpenPendingConnection();
        await using var reader = (await streamPromise).GetAsyncEnumerator();

        socket.OnMessage!("{\"type\":\"chunk\"}");

        var thrown = await Assert.ThrowsAnyAsync<Exception>(() => Read(reader));
        Assert.Contains("Invalid WebSocket chat response frame.", thrown.Message);
        Assert.Equal([(1011, "WebSocket chat transport error")], socket.CloseCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "close releases the socket and the next request opens a new one",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Close_releases_the_socket_and_the_next_request_opens_a_new_one()
    {
        var harness = new MockWebSocketHarness();
        var transport = new Transport(harness.Options());

        var firstPromise = transport.SendMessagesAsync(Send());
        var firstSocket = await harness.OpenPendingConnection();
        await using var firstReader = (await firstPromise).GetAsyncEnumerator();

        transport.Close();

        var thrown = await Assert.ThrowsAnyAsync<Exception>(() => Read(firstReader));
        Assert.Contains("WebSocket chat transport was closed.", thrown.Message);
        Assert.Equal([(1000, "Client closed transport")], firstSocket.CloseCalls);

        var secondPromise = transport.SendMessagesAsync(Send(messageId: "message-2"));
        await WaitFor(() => harness.Instances.Count == 2);
        harness.Instances[1].Open();
        await secondPromise;
    }

    // Maps the vi.spyOn of the private validateResponseChunk.
    private sealed class GatedTransport(
        WebSocketChatTransportInitOptions options,
        Func<JsonElement, Task<JsonObject>> validate
    ) : Transport(options)
    {
        internal override Task<JsonObject> ValidateResponseChunkAsync(JsonElement value) =>
            validate(value);
    }
}
