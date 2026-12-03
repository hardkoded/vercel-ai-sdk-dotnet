// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed partial class ChatTests
{
    private const string Part2Prefix = "packages/ai/src/ui/chat.test.ts::Chat::";

    [Fact]
    [UpstreamTest(
        Part2Prefix + "should not send automatically after a response is stopped",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_automatically_after_a_response_is_stopped()
    {
        var sendCount = 0;
        var responseStream = new ControlledChunkStream();
        responseStream.Enqueue(P2Start());
        responseStream.Enqueue(P2StartStep());
        responseStream.Enqueue(P2TextStart("text-1"));
        responseStream.Enqueue(P2TextDelta("text-1", "Hello"));

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                    {
                        Interlocked.Increment(ref sendCount);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>>(responseStream);
                    },
                    ReconnectToStream = _ => throw new InvalidOperationException("not implemented"),
                },
                SendAutomaticallyWhen = _ => Task.FromResult(true),
            }
        );

        var sendTask = chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });

        await P2WaitUntil(() => P2PartText(chat.Messages, 1, 1) == "Hello");

        await chat.StopAsync();
        await WithTimeout(sendTask);

        Assert.Equal(1, sendCount);
        Assert.Equal(ChatStatus.Ready, chat.Status);
    }

    [Fact]
    [UpstreamTest(
        Part2Prefix
            + "should wait for a pending tool callback and its message update before stop resolves",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_wait_for_a_pending_tool_callback_and_its_message_update_before_stop_resolves()
    {
        var callbackStarted = new ResolvablePromise<bool>();
        var callbackCanFinish = new ResolvablePromise<bool>();
        var toolOutputFinished = new ResolvablePromise<bool>();
        var events = new List<string>();
        Exception? toolOutputError = null;
        TestChat chat = null!;

        void AddEvent(string name)
        {
            lock (events)
            {
                events.Add(name);
            }
        }

        var responseStream = new ControlledChunkStream();
        responseStream.Enqueue(P2Start());
        responseStream.Enqueue(P2StartStep());
        responseStream.Enqueue(P2ToolInputAvailable());

        chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                        Task.FromResult<IAsyncEnumerable<JsonObject>>(responseStream),
                    ReconnectToStream = _ => throw new InvalidOperationException("not implemented"),
                },
                OnToolCall = async toolCall =>
                {
                    AddEvent("tool-callback-started");
                    callbackStarted.Resolve(true);
                    await callbackCanFinish.Promise;

                    _ = AddToolOutput();
                },
            }
        );

        async Task AddToolOutput()
        {
            try
            {
                await chat.AddToolOutputAsync(P2ToolOutput());
                AddEvent("tool-output-finished");
                toolOutputFinished.Resolve(true);
            }
            catch (Exception error)
            {
                toolOutputError = error;
                toolOutputFinished.Resolve(true);
            }
        }

        var sendTask = chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });
        await WithTimeout(callbackStarted.Promise);

        var stopSettled = false;
        async Task StopAndRecord()
        {
            await chat.StopAsync();
            stopSettled = true;
            AddEvent("stop-finished");
        }

        var stopTask = StopAndRecord();

        await Task.Delay(50);
        Assert.False(Volatile.Read(ref stopSettled));

        callbackCanFinish.Resolve(true);
        await WithTimeout(stopTask);

        chat.Messages = [];
        await WithTimeout(Task.WhenAll(sendTask, toolOutputFinished.Promise));
        await Task.Delay(50);

        Assert.Null(toolOutputError);
        Assert.Equal(
            ["tool-callback-started", "tool-output-finished", "stop-finished"],
            events.ToArray()
        );
        Assert.Empty(chat.Messages);
    }

    [Fact]
    [UpstreamTest(
        Part2Prefix + "should not restart the chat from a tool output queued while stopping",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_restart_the_chat_from_a_tool_output_queued_while_stopping()
    {
        var callbackStarted = new ResolvablePromise<bool>();
        var callbackCanFinish = new ResolvablePromise<bool>();
        var sendCount = 0;
        ControlledChunkStream? secondResponseController = null;
        TestChat chat = null!;

        var responseStream = new ControlledChunkStream();
        responseStream.Enqueue(P2Start());
        responseStream.Enqueue(P2StartStep());
        responseStream.Enqueue(P2ToolInputAvailable());

        chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                    {
                        var count = Interlocked.Increment(ref sendCount);

                        if (count == 1)
                        {
                            return Task.FromResult<IAsyncEnumerable<JsonObject>>(responseStream);
                        }

                        secondResponseController = new ControlledChunkStream();
                        return Task.FromResult<IAsyncEnumerable<JsonObject>>(
                            secondResponseController
                        );
                    },
                    ReconnectToStream = _ => throw new InvalidOperationException("not implemented"),
                },
                OnToolCall = async toolCall =>
                {
                    callbackStarted.Resolve(true);
                    await callbackCanFinish.Promise;

                    _ = chat.AddToolOutputAsync(P2ToolOutput());
                },
                SendAutomaticallyWhen = _ => Task.FromResult(true),
            }
        );

        var sendTask = chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });
        await WithTimeout(callbackStarted.Promise);

        var stopTask = chat.StopAsync();
        callbackCanFinish.Resolve(true);
        await WithTimeout(stopTask);

        chat.Messages = [];

        secondResponseController?.Enqueue(P2Start());
        secondResponseController?.Enqueue(P2StartStep());
        secondResponseController?.Enqueue(P2TextStart("text-1"));
        secondResponseController?.Enqueue(P2TextDelta("text-1", "after stop"));
        secondResponseController?.Close();

        await WithTimeout(sendTask);
        await Task.Delay(50);

        Assert.Equal(1, sendCount);
        Assert.Null(P2ActiveResponse(chat));
        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Empty(chat.Messages);
    }

    [Fact]
    [UpstreamTest(
        Part2Prefix + "should not send a message when stopped during message preparation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_a_message_when_stopped_during_message_preparation()
    {
        var sendMessagesCalls = 0;
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                    {
                        Interlocked.Increment(ref sendMessagesCalls);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>>(
                            new ControlledChunkStream()
                        );
                    },
                    ReconnectToStream = _ => throw new InvalidOperationException("not implemented"),
                },
            }
        );

        var sendTask = chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });
        await chat.StopAsync();
        await WithTimeout(sendTask);

        Assert.Equal(0, sendMessagesCalls);
        Assert.Empty(chat.Messages);
        Assert.Equal(ChatStatus.Ready, chat.Status);
    }

    [Fact]
    [UpstreamTest(
        Part2Prefix + "should stop updating messages when a resumed stream is stopped",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stop_updating_messages_when_a_resumed_stream_is_stopped()
    {
        var nextChunk = new ResolvablePromise<bool>();
        AbortSignal? reconnectAbortSignal = null;
        var isCancelled = false;

        var resumeStream = new P2CancelTrackingStream(
            [P2Start(), P2StartStep(), P2TextStart("text-1"), P2TextDelta("text-1", "before stop")],
            onCancel: () => isCancelled = true,
            pull: async cancellationToken =>
            {
                await nextChunk.Promise.WaitAsync(cancellationToken);
                return [P2TextDelta("text-1", " after stop")];
            }
        );

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                        Task.FromResult<IAsyncEnumerable<JsonObject>>(new ControlledChunkStream()),
                    ReconnectToStream = options =>
                    {
                        reconnectAbortSignal = options.AbortSignal;
                        return Task.FromResult<IAsyncEnumerable<JsonObject>?>(resumeStream);
                    },
                },
                OnFinish = _ => { },
            }
        );

        var resumePromise = chat.ResumeStreamAsync();

        await P2WaitUntil(() => P2PartText(chat.Messages, 0, 1) == "before stop");

        await chat.StopAsync();
        nextChunk.Resolve(true);
        await WithTimeout(resumePromise);

        Assert.True(reconnectAbortSignal?.Aborted);
        Assert.True(isCancelled);
        Assert.Equal("before stop", P2PartText(chat.Messages, 0, 1));
    }

    [Fact]
    [UpstreamTest(
        Part2Prefix + "should stop a resumed stream while reconnection is pending",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stop_a_resumed_stream_while_reconnection_is_pending()
    {
        var reconnectResult = new ResolvablePromise<IAsyncEnumerable<JsonObject>?>();
        AbortSignal? reconnectAbortSignal = null;
        var isCancelled = false;

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                        Task.FromResult<IAsyncEnumerable<JsonObject>>(new ControlledChunkStream()),
                    ReconnectToStream = options =>
                    {
                        reconnectAbortSignal = options.AbortSignal;
                        return reconnectResult.Promise;
                    },
                },
                OnFinish = _ => { },
            }
        );

        var resumePromise = chat.ResumeStreamAsync();

        Assert.Equal(ChatStatus.Ready, chat.Status);
        var stopPromise = chat.StopAsync();
        Assert.True(reconnectAbortSignal?.Aborted);

        reconnectResult.Resolve(
            new P2CancelTrackingStream(
                [
                    P2Start(),
                    P2StartStep(),
                    P2TextStart("text-1"),
                    P2TextDelta("text-1", "after stop"),
                ],
                onCancel: () => isCancelled = true
            )
        );

        await WithTimeout(stopPromise);
        await WithTimeout(resumePromise);

        Assert.True(isCancelled);
        Assert.Empty(chat.Messages);
        Assert.Equal(ChatStatus.Ready, chat.Status);
    }

    [Fact]
    [UpstreamTest(
        Part2Prefix + "should only apply the latest overlapping resumed stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_only_apply_the_latest_overlapping_resumed_stream()
    {
        var reconnectResults = new[]
        {
            new ResolvablePromise<IAsyncEnumerable<JsonObject>?>(),
            new ResolvablePromise<IAsyncEnumerable<JsonObject>?>(),
        };
        var reconnectAbortSignals = new List<AbortSignal>();
        var reconnectCount = -1;
        var firstStreamCancelled = false;

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                        Task.FromResult<IAsyncEnumerable<JsonObject>>(new ControlledChunkStream()),
                    ReconnectToStream = options =>
                    {
                        lock (reconnectAbortSignals)
                        {
                            reconnectAbortSignals.Add(options.AbortSignal!);
                        }

                        return reconnectResults[Interlocked.Increment(ref reconnectCount)].Promise;
                    },
                },
                OnFinish = _ => { },
            }
        );

        var firstResumePromise = chat.ResumeStreamAsync();
        var secondResumePromise = chat.ResumeStreamAsync();

        Assert.True(reconnectAbortSignals[0].Aborted);
        Assert.False(reconnectAbortSignals[1].Aborted);

        reconnectResults[0]
            .Resolve(
                new P2CancelTrackingStream(
                    [
                        P2Start(),
                        P2StartStep(),
                        P2TextStart("text-1"),
                        P2TextDelta("text-1", "stale"),
                    ],
                    onCancel: () => firstStreamCancelled = true
                )
            );
        reconnectResults[1]
            .Resolve(
                new P2CancelTrackingStream(
                    [
                        P2Start(),
                        P2StartStep(),
                        P2TextStart("text-1"),
                        P2TextDelta("text-1", "latest"),
                        Json("""{"type":"text-end","id":"text-1"}"""),
                        Json("""{"type":"finish-step"}"""),
                        Json("""{"type":"finish","finishReason":"stop"}"""),
                    ],
                    onCancel: () => { },
                    closeAfterInitial: true
                )
            );

        await WithTimeout(Task.WhenAll(firstResumePromise, secondResumePromise));

        Assert.True(firstStreamCancelled);
        Assert.Single(chat.Messages);
        Assert.Equal("latest", P2PartText(chat.Messages, 0, 1));
        Assert.Equal(ChatStatus.Ready, chat.Status);
    }

    [Fact]
    [UpstreamTest(
        Part2Prefix + "should publish the latest error after repeated failed resume attempts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_publish_the_latest_error_after_repeated_failed_resume_attempts()
    {
        var reconnectErrors = new Exception[]
        {
            new InvalidOperationException("first reconnect failure"),
            new InvalidOperationException("second reconnect failure"),
        };
        var state = new TestChatState();
        var onErrorCalls = new List<Exception>();
        var reconnectCount = -1;

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Transport = new FuncChatTransport
                {
                    SendMessages = _ => throw new InvalidOperationException("not implemented"),
                    ReconnectToStream = _ =>
                        throw reconnectErrors[Interlocked.Increment(ref reconnectCount)],
                },
                OnError = onErrorCalls.Add,
            },
            state
        );

        await chat.ResumeStreamAsync();
        await chat.ResumeStreamAsync();

        Assert.Equal(ChatStatus.Error, chat.Status);
        Assert.Same(reconnectErrors[1], chat.Error);
        Assert.Equal(reconnectErrors, state.ErrorHistory);
        Assert.Equal(reconnectErrors, onErrorCalls);
    }

    [Fact]
    [UpstreamTest(
        Part2Prefix + "should include the metadata of text message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_the_metadata_of_text_message()
    {
        var server = new ChatTestServer();
        server.StreamChunks(
            FormatChunk(P2Start()),
            FormatChunk(P2StartStep()),
            FormatChunk(P2TextStart("text-1")),
            FormatChunk(P2TextDelta("text-1", "Hello, world.")),
            FormatChunk(Json("""{"type":"text-end","id":"text-1"}""")),
            FormatChunk(Json("""{"type":"finish-step"}""")),
            FormatChunk(Json("""{"type":"finish","finishReason":"stop"}"""))
        );

        var finishPromise = new ResolvablePromise<bool>();

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = server.Transport(),
                OnFinish = _ => finishPromise.Resolve(true),
            }
        );

        _ = chat.SendMessageAsync(
            new SendMessageInput
            {
                Text = "Hello, world!",
                Metadata = JsonDocument.Parse("""{"someData":true}""").RootElement.Clone(),
            }
        );

        await WithTimeout(finishPromise.Promise);

        AssertJson(
            """
            {
              "id": "123",
              "messages": [
                {
                  "id": "id-0",
                  "metadata": { "someData": true },
                  "parts": [ { "text": "Hello, world!", "type": "text" } ],
                  "role": "user"
                }
              ],
              "trigger": "submit-message"
            }
            """,
            server.Calls[0].RequestBodyJson
        );

        AssertJson(
            """
            [
              {
                "id": "id-0",
                "metadata": { "someData": true },
                "parts": [ { "text": "Hello, world!", "type": "text" } ],
                "role": "user"
              },
              {
                "id": "id-1",
                "parts": [
                  { "type": "step-start" },
                  { "state": "done", "text": "Hello, world.", "type": "text" }
                ],
                "role": "assistant"
              }
            ]
            """,
            ToJson(chat.Messages)
        );

        AssertJson(
            """
            [
              [],
              [
                {
                  "id": "id-0",
                  "metadata": { "someData": true },
                  "parts": [ { "text": "Hello, world!", "type": "text" } ],
                  "role": "user"
                }
              ],
              [
                {
                  "id": "id-0",
                  "metadata": { "someData": true },
                  "parts": [ { "text": "Hello, world!", "type": "text" } ],
                  "role": "user"
                },
                {
                  "id": "id-1",
                  "parts": [
                    { "type": "step-start" },
                    { "state": "streaming", "text": "", "type": "text" }
                  ],
                  "role": "assistant"
                }
              ],
              [
                {
                  "id": "id-0",
                  "metadata": { "someData": true },
                  "parts": [ { "text": "Hello, world!", "type": "text" } ],
                  "role": "user"
                },
                {
                  "id": "id-1",
                  "parts": [
                    { "type": "step-start" },
                    { "state": "streaming", "text": "Hello, world.", "type": "text" }
                  ],
                  "role": "assistant"
                }
              ],
              [
                {
                  "id": "id-0",
                  "metadata": { "someData": true },
                  "parts": [ { "text": "Hello, world!", "type": "text" } ],
                  "role": "user"
                },
                {
                  "id": "id-1",
                  "parts": [
                    { "type": "step-start" },
                    { "state": "done", "text": "Hello, world.", "type": "text" }
                  ],
                  "role": "assistant"
                }
              ]
            ]
            """,
            P2HistoryJson(chat)
        );
    }

    [Fact]
    [UpstreamTest(
        Part2Prefix + "should replace an existing user message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_replace_an_existing_user_message()
    {
        var server = new ChatTestServer();
        server.StreamChunks(
            FormatChunk(P2Start()),
            FormatChunk(P2StartStep()),
            FormatChunk(P2TextStart("text-1")),
            FormatChunk(P2TextDelta("text-1", "Hello")),
            FormatChunk(P2TextDelta("text-1", ",")),
            FormatChunk(P2TextDelta("text-1", " world")),
            FormatChunk(P2TextDelta("text-1", ".")),
            FormatChunk(Json("""{"type":"text-end","id":"text-1"}""")),
            FormatChunk(Json("""{"type":"finish-step"}""")),
            FormatChunk(Json("""{"type":"finish"}"""))
        );

        var finishPromise = new ResolvablePromise<bool>();

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId("newid"),
                Transport = server.Transport(),
                OnFinish = _ => finishPromise.Resolve(true),
                Messages =
                [
                    new UIMessage(UIMessageRole.User, [new TextUIPart("Hi!")]) { Id = "id-0" },
                    new UIMessage(
                        UIMessageRole.Assistant,
                        [new TextUIPart("How can I help you?") { State = "done" }]
                    )
                    {
                        Id = "id-1",
                    },
                ],
            }
        );

        _ = chat.SendMessageAsync(
            new SendMessageInput { Text = "Hello, world!", MessageId = "id-0" }
        );

        await WithTimeout(finishPromise.Promise);

        AssertJson(
            """
            {
              "id": "123",
              "messageId": "id-0",
              "messages": [
                {
                  "id": "id-0",
                  "parts": [ { "text": "Hello, world!", "type": "text" } ],
                  "role": "user"
                }
              ],
              "trigger": "submit-message"
            }
            """,
            server.Calls[0].RequestBodyJson
        );

        AssertJson(
            """
            [
              {
                "id": "id-0",
                "parts": [ { "text": "Hello, world!", "type": "text" } ],
                "role": "user"
              },
              {
                "id": "newid-0",
                "parts": [
                  { "type": "step-start" },
                  { "state": "done", "text": "Hello, world.", "type": "text" }
                ],
                "role": "assistant"
              }
            ]
            """,
            ToJson(chat.Messages)
        );

        const string user = """
            {
              "id": "id-0",
              "parts": [ { "text": "Hello, world!", "type": "text" } ],
              "role": "user"
            }
            """;

        static string Assistant(string state, string text) =>
            $$"""
                {
                  "id": "newid-0",
                  "parts": [
                    { "type": "step-start" },
                    { "state": "{{state}}", "text": "{{text}}", "type": "text" }
                  ],
                  "role": "assistant"
                }
                """;

        AssertJson(
            $$"""
            [
              [
                {
                  "id": "id-0",
                  "parts": [ { "text": "Hi!", "type": "text" } ],
                  "role": "user"
                },
                {
                  "id": "id-1",
                  "parts": [ { "state": "done", "text": "How can I help you?", "type": "text" } ],
                  "role": "assistant"
                }
              ],
              [ {{user}} ],
              [ {{user}}, {{Assistant("streaming", "")}} ],
              [ {{user}}, {{Assistant("streaming", "Hello")}} ],
              [ {{user}}, {{Assistant("streaming", "Hello,")}} ],
              [ {{user}}, {{Assistant("streaming", "Hello, world")}} ],
              [ {{user}}, {{Assistant("streaming", "Hello, world.")}} ],
              [ {{user}}, {{Assistant("done", "Hello, world.")}} ]
            ]
            """,
            P2HistoryJson(chat)
        );
    }

    [Fact]
    [UpstreamTest(
        Part2Prefix + "should use an explicitly provided ID when replacing a user message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_an_explicitly_provided_ID_when_replacing_a_user_message()
    {
        var server = new ChatTestServer();
        server.StreamChunks(
            FormatChunk(P2Start()),
            FormatChunk(P2StartStep()),
            FormatChunk(Json("""{"type":"finish-step"}""")),
            FormatChunk(Json("""{"type":"finish"}"""))
        );

        var finishPromise = new ResolvablePromise<bool>();
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Transport = server.Transport(),
                OnFinish = _ => finishPromise.Resolve(true),
                Messages =
                [
                    new UIMessage(UIMessageRole.User, [new TextUIPart("Hi!")]) { Id = "id-0" },
                ],
            }
        );

        _ = chat.SendMessageAsync(
            new SendMessageInput
            {
                Id = "replacement-id",
                Parts = [new TextUIPart("Hello, world!")],
                MessageId = "id-0",
            }
        );

        await WithTimeout(finishPromise.Promise);

        // toMatchObject
        var body = server.Calls[0].RequestBodyJson!.AsObject();
        Assert.Equal("id-0", (string?)body["messageId"]);
        var messages = body["messages"]!.AsArray();
        Assert.Single(messages);
        Assert.Equal("replacement-id", (string?)messages[0]!["id"]);
        Assert.Equal("user", (string?)messages[0]!["role"]);
        var parts = messages[0]!["parts"]!.AsArray();
        Assert.Single(parts);
        Assert.Equal("text", (string?)parts[0]!["type"]);
        Assert.Equal("Hello, world!", (string?)parts[0]!["text"]);
        Assert.Equal("replacement-id", chat.Messages[0].Id);
    }

    [Fact]
    [UpstreamTest(
        Part2Prefix + "should reject when onFinish throws",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_when_onFinish_throws()
    {
        var onFinishError = new InvalidOperationException("onFinish failed");
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                        Task.FromResult(
                            Chunks(
                                P2Start(),
                                P2StartStep(),
                                Json("""{"type":"finish-step"}"""),
                                Json("""{"type":"finish","finishReason":"stop"}""")
                            )
                        ),
                    ReconnectToStream = _ => Task.FromResult<IAsyncEnumerable<JsonObject>?>(null),
                },
                OnFinish = _ => throw onFinishError,
            }
        );

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            WithTimeout(chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" }))
        );

        Assert.Same(onFinishError, thrown);
        Assert.Null(P2ActiveResponse(chat));
    }

    private static JsonObject P2Start() => Json("""{"type":"start"}""");

    private static JsonObject P2StartStep() => Json("""{"type":"start-step"}""");

    private static JsonObject P2TextStart(string id) =>
        new() { ["type"] = "text-start", ["id"] = id };

    private static JsonObject P2TextDelta(string id, string delta) =>
        new()
        {
            ["type"] = "text-delta",
            ["id"] = id,
            ["delta"] = delta,
        };

    private static JsonObject P2ToolInputAvailable() =>
        Json(
            """
            {
              "type": "tool-input-available",
              "toolCallId": "tool-call-0",
              "toolName": "test-tool",
              "input": { "testArg": "test-value" }
            }
            """
        );

    private static ChatAddToolOutputOptions P2ToolOutput() =>
        new()
        {
            Tool = "test-tool",
            ToolCallId = "tool-call-0",
            Output = JsonDocument.Parse("\"test-output\"").RootElement.Clone(),
        };

    private static JsonNode P2HistoryJson(TestChat chat) =>
        new JsonArray([.. chat.History.Select(messages => (JsonNode?)ToJson(messages))]);

    /// <summary>Maps <c>(chat as any).activeResponse</c>.</summary>
    private static object? P2ActiveResponse(AbstractChat chat) =>
        typeof(AbstractChat)
            .GetField("_activeResponse", BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(chat);

    private static string? P2PartText(IReadOnlyList<UIMessage> messages, int message, int part) =>
        messages.Count > message
        && messages[message].Parts.Count > part
        && messages[message].Parts[part] is TextUIPart text
            ? text.Text
            : null;

    private static async Task P2WaitUntil(Func<bool> condition)
    {
        var stopwatch = Stopwatch.StartNew();
        while (!condition())
        {
            Assert.True(stopwatch.ElapsedMilliseconds < 10000, "Timed out waiting for the stream.");
            await Task.Delay(1);
        }
    }

    /// <summary>
    /// Maps a <c>ReadableStream</c> with <c>start</c>, <c>pull</c> and <c>cancel</c>. It yields the initial chunks,
    /// then the chunks of <c>pull</c> or nothing until it is cancelled, and reports the cancel when its enumerator
    /// is disposed before the stream ended, even if it was never read.
    /// </summary>
    private sealed class P2CancelTrackingStream(
        IReadOnlyList<JsonObject> initialChunks,
        Action onCancel,
        Func<CancellationToken, Task<IReadOnlyList<JsonObject>>>? pull = null,
        bool closeAfterInitial = false
    ) : IAsyncEnumerable<JsonObject>
    {
        public IAsyncEnumerator<JsonObject> GetAsyncEnumerator(
            CancellationToken cancellationToken = default
        )
        {
            var ended = false;
            return new Enumerator(
                Read(cancellationToken, () => ended = true).GetAsyncEnumerator(cancellationToken),
                () =>
                {
                    if (!ended)
                    {
                        onCancel();
                    }
                }
            );
        }

        private async IAsyncEnumerable<JsonObject> Read(
            [System.Runtime.CompilerServices.EnumeratorCancellation]
                CancellationToken cancellationToken,
            Action markEnded
        )
        {
            foreach (var chunk in initialChunks)
            {
                yield return chunk;
            }

            if (pull != null)
            {
                foreach (var chunk in await pull(cancellationToken))
                {
                    yield return chunk;
                }
            }
            else if (!closeAfterInitial)
            {
                await Task.Delay(Timeout.Infinite, cancellationToken);
            }

            markEnded();
        }

        private sealed class Enumerator(
            IAsyncEnumerator<JsonObject> inner,
            Action onDisposeWhenNotEnded
        ) : IAsyncEnumerator<JsonObject>
        {
            public JsonObject Current => inner.Current;

            public ValueTask<bool> MoveNextAsync() => inner.MoveNextAsync();

            public async ValueTask DisposeAsync()
            {
                onDisposeWhenNotEnded();
                await inner.DisposeAsync();
            }
        }
    }
}
