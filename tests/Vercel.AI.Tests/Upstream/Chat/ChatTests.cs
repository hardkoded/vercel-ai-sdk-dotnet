// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Chat.ChatPart1Helpers;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class ChatTests
{
    private const string Part1Prefix = "packages/ai/src/ui/chat.test.ts::Chat::";

    [Fact]
    [UpstreamTest(
        Part1Prefix + "disposes the configured transport",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Disposes_the_configured_transport()
    {
        var close = 0;
        var transport = new FuncChatTransport
        {
            OnClose = () => Interlocked.Increment(ref close),
            SendMessages = _ =>
                Task.FromResult<IAsyncEnumerable<JsonObject>>(new ControlledChunkStream()),
            ReconnectToStream = _ => Task.FromResult<IAsyncEnumerable<JsonObject>?>(null),
        };
        var chat = new TestChat(new ChatInit { Transport = transport });

        await chat.DisposeAsync();

        Assert.Equal(1, close);
    }

    [Theory]
    [InlineData("network connection lost")]
    [InlineData("Failed to fetch")]
    [InlineData("network error")]
    [InlineData("NetworkError when attempting to fetch resource.")]
    [InlineData("fetch failed")]
    [InlineData("Load failed")]
    [UpstreamTest(
        Part1Prefix + "should continue an active text part after a disconnect with \"%s\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_continue_an_active_text_part_after_a_disconnect_with(
        string errorMessage
    )
    {
        var finishes = new List<ChatOnFinishOptions>();
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = ChatTestHelpers.MockId(),
                OnFinish = args => finishes.Add(args),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                    {
                        var stream = new ControlledChunkStream();
                        stream.Enqueue(Part1Json("""{"type":"start","messageId":"assistant-1"}"""));
                        stream.Enqueue(Part1Json("""{"type":"start-step"}"""));
                        stream.Enqueue(Part1Json("""{"type":"text-start","id":"text-1"}"""));
                        stream.Enqueue(
                            Part1Json("""{"type":"text-delta","id":"text-1","delta":"Hello"}""")
                        );
                        stream.Error(new HttpRequestException(errorMessage));
                        return Task.FromResult<IAsyncEnumerable<JsonObject>>(stream);
                    },
                    ReconnectToStream = _ =>
                        Task.FromResult<IAsyncEnumerable<JsonObject>?>(
                            ChatTestHelpers.Chunks(
                                Part1Json(
                                    """{"type":"text-delta","id":"text-1","delta":" and loved well"}"""
                                ),
                                Part1Json("""{"type":"text-end","id":"text-1"}"""),
                                Part1Json("""{"type":"finish-step"}"""),
                                Part1Json("""{"type":"finish","finishReason":"stop"}""")
                            )
                        ),
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Continue the response." });

        Assert.Equal(ChatStatus.Error, chat.Status);
        Assert.Contains(finishes, args => args.IsDisconnect && args.IsError);
        ChatTestHelpers.AssertJson(
            """
            [
              { "type": "step-start" },
              { "type": "text", "text": "Hello", "state": "streaming" }
            ]
            """,
            ChatTestHelpers.ToJson(chat.Messages[^1])["parts"]
        );

        chat.ClearError();
        await chat.ResumeStreamAsync();

        Assert.Equal(ChatStatus.Ready, chat.Status);
        ChatTestHelpers.AssertJson(
            """
            [
              { "type": "step-start" },
              { "type": "text", "text": "Hello and loved well", "state": "done" }
            ]
            """,
            ChatTestHelpers.ToJson(chat.Messages[^1])["parts"]
        );
    }

    [Fact]
    [UpstreamTest(
        Part1Prefix + "should wait for an active response to disconnect before resuming",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_wait_for_an_active_response_to_disconnect_before_resuming()
    {
        var responseController = new ResolvablePromise<ControlledChunkStream>();
        var reconnectToStream = 0;
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = ChatTestHelpers.MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                    {
                        var stream = new ControlledChunkStream();
                        responseController.Resolve(stream);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>>(stream);
                    },
                    ReconnectToStream = _ =>
                    {
                        Interlocked.Increment(ref reconnectToStream);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>?>(
                            ChatTestHelpers.Chunks(
                                Part1Json(
                                    """{"type":"text-delta","id":"text-1","delta":", world."}"""
                                ),
                                Part1Json("""{"type":"text-end","id":"text-1"}"""),
                                Part1Json("""{"type":"finish"}""")
                            )
                        );
                    },
                },
            }
        );

        var sendPromise = chat.SendMessageAsync(new SendMessageInput { Text = "hi" });
        var controller = await ChatTestHelpers.WithTimeout(responseController.Promise);
        controller.Enqueue(Part1Json("""{"type":"start","messageId":"assistant-1"}"""));
        controller.Enqueue(Part1Json("""{"type":"text-start","id":"text-1"}"""));
        controller.Enqueue(Part1Json("""{"type":"text-delta","id":"text-1","delta":"Hello"}"""));
        await WaitUntil(() => chat.Status == ChatStatus.Streaming);

        var resumePromise = chat.ResumeStreamIfDisconnectedAsync();
        Assert.Equal(0, Volatile.Read(ref reconnectToStream));

        controller.Error(new HttpRequestException("network connection lost"));
        await ChatTestHelpers.WithTimeout(Task.WhenAll(sendPromise, resumePromise));

        Assert.Equal(1, Volatile.Read(ref reconnectToStream));
        Assert.Equal(ChatStatus.Ready, chat.Status);
        ChatTestHelpers.AssertJson(
            """[ { "type": "text", "text": "Hello, world.", "state": "done" } ]""",
            ChatTestHelpers.ToJson(chat.Messages[^1])["parts"]
        );
    }

    [Fact]
    [UpstreamTest(
        Part1Prefix + "should not resume an active response after a non-network error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_resume_an_active_response_after_a_non_network_error()
    {
        var responseController = new ResolvablePromise<ControlledChunkStream>();
        var reconnectToStream = 0;
        var applicationError = new InvalidOperationException("application failed");
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                    {
                        var stream = new ControlledChunkStream();
                        responseController.Resolve(stream);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>>(stream);
                    },
                    ReconnectToStream = _ =>
                    {
                        Interlocked.Increment(ref reconnectToStream);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>?>(null);
                    },
                },
            }
        );

        var sendPromise = chat.SendMessageAsync(new SendMessageInput { Text = "hi" });
        var controller = await ChatTestHelpers.WithTimeout(responseController.Promise);
        var resumePromise = chat.ResumeStreamIfDisconnectedAsync();

        controller.Error(applicationError);
        await ChatTestHelpers.WithTimeout(Task.WhenAll(sendPromise, resumePromise));

        Assert.Equal(0, Volatile.Read(ref reconnectToStream));
        Assert.Equal(ChatStatus.Error, chat.Status);
        Assert.Same(applicationError, chat.Error);
    }

    private static JsonObject Part1Json(string json) => ChatTestHelpers.Json(json);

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

        // upstream's one thread always runs stop() before the preparation continues. here the test holds it:
        var preparation = new ResolvablePromise<bool>();
        chat.YieldToStop = () => preparation.Promise;

        var sendTask = chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });
        await chat.StopAsync();
        preparation.Resolve(true);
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

    private const string Part3Prefix = "packages/ai/src/ui/chat.test.ts::Chat::";

    [Theory]
    [InlineData("a message id", """{"type":"start","messageId":"response-id"}""")]
    [InlineData(
        "message metadata",
        """{"type":"start","messageMetadata":{"model":"test-model"}}"""
    )]
    [InlineData("no message fields", """{"type":"start"}""")]
    [UpstreamTest(
        Part3Prefix
            + "should remain submitted after a start chunk with $name until content arrives",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_remain_submitted_after_a_start_chunk_with_name_until_content_arrives(
        string name,
        string chunk
    )
    {
        Assert.NotEmpty(name);
        var stream = new ControlledChunkStream();
        var startProcessed = new ResolvablePromise<bool>();
        var contentProcessed = new ResolvablePromise<bool>();
        var startStepAfterStart = Json("""{"type":"start-step"}""");
        var startStepAfterContent = Json("""{"type":"start-step"}""");

        // the C# chunks are plain JSON, so a chunk counts as processed when the chat asks for the next one
        var observed = Part3Helpers.Observe(stream, processed =>
        {
            if (ReferenceEquals(processed, startStepAfterStart))
            {
                startProcessed.Resolve(true);
            }
            else if (ReferenceEquals(processed, startStepAfterContent))
            {
                contentProcessed.Resolve(true);
            }
        });

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ => Task.FromResult<IAsyncEnumerable<JsonObject>>(observed),
                    ReconnectToStream = _ => Task.FromResult<IAsyncEnumerable<JsonObject>?>(null),
                },
            }
        );

        var sendPromise = chat.SendMessageAsync(new SendMessageInput { Text = "Hello" });

        stream.Enqueue(Json(chunk));
        stream.Enqueue(startStepAfterStart);

        await WithTimeout(startProcessed.Promise);

        Assert.Equal(ChatStatus.Submitted, chat.Status);

        stream.Enqueue(Json("""{"type":"text-start","id":"text-1"}"""));
        stream.Enqueue(startStepAfterContent);

        await WithTimeout(contentProcessed.Promise);

        Assert.Equal(ChatStatus.Streaming, chat.Status);

        stream.Enqueue(Json("""{"type":"text-end","id":"text-1"}"""));
        stream.Enqueue(Json("""{"type":"finish","finishReason":"stop"}"""));
        stream.Close();

        await WithTimeout(sendPromise);
    }

    [Fact]
    [UpstreamTest(
        Part3Prefix
            + "should update a streaming response in place after a later message is appended",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_update_a_streaming_response_in_place_after_a_later_message_is_appended()
    {
        var stream = new ControlledChunkStream();
        var chat = new TestChat(
            new ChatInit
            {
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ => Task.FromResult<IAsyncEnumerable<JsonObject>>(stream),
                    ReconnectToStream = _ => Task.FromResult<IAsyncEnumerable<JsonObject>?>(null),
                },
            },
            Part3Helpers.SnapshottingState()
        );

        var sendPromise = chat.SendMessageAsync(new SendMessageInput { Text = "first question" });
        stream.Enqueue(Json("""{"type":"start","messageId":"reply-1"}"""));
        stream.Enqueue(Json("""{"type":"text-start","id":"text-1"}"""));
        stream.Enqueue(Json("""{"type":"text-delta","id":"text-1","delta":"Hel"}"""));

        await Part3Helpers.WaitFor(() =>
            GetMessageText(chat.Messages.FirstOrDefault(message => message.Id == "reply-1"))
            == "Hel"
        );

        chat.Messages =
        [
            .. chat.Messages,
            Part3Helpers.Message(
                """{"id":"user-2","role":"user","parts":[{"type":"text","text":"follow-up"}]}"""
            ),
        ];

        stream.Enqueue(Json("""{"type":"text-delta","id":"text-1","delta":"lo"}"""));
        stream.Enqueue(Json("""{"type":"text-end","id":"text-1"}"""));
        stream.Enqueue(Json("""{"type":"finish"}"""));
        stream.Close();
        await WithTimeout(sendPromise);

        var ids = chat.Messages.Select(message => message.Id).ToList();
        Assert.Equal(3, ids.Count);
        Assert.False(string.IsNullOrEmpty(ids[0]));
        Assert.Equal("reply-1", ids[1]);
        Assert.Equal("user-2", ids[2]);
        Assert.Equal(UIMessageRole.User, chat.Messages[0].Role);
        Assert.Equal("first question", GetMessageText(chat.Messages[0]));
        Assert.Equal("Hello", GetMessageText(chat.Messages[1]));
    }

    [Fact]
    [UpstreamTest(
        Part3Prefix
            + "should update an earlier streaming response after preceding messages are removed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_update_an_earlier_streaming_response_after_preceding_messages_are_removed()
    {
        var stream = new ControlledChunkStream();
        var chat = new TestChat(
            new ChatInit
            {
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ => Task.FromResult<IAsyncEnumerable<JsonObject>>(stream),
                    ReconnectToStream = _ => Task.FromResult<IAsyncEnumerable<JsonObject>?>(null),
                },
            },
            Part3Helpers.SnapshottingState(Part3Helpers.ApprovedToolConversation())
        );

        var sendPromise = chat.SendMessageAsync();
        stream.Enqueue(Json("""{"type":"text-start","id":"text-1"}"""));
        stream.Enqueue(Json("""{"type":"text-delta","id":"text-1","delta":"Hel"}"""));

        await Part3Helpers.WaitFor(() =>
            GetMessageText(chat.Messages.FirstOrDefault(message => message.Id == "assistant-1"))
            == "Hel"
        );

        chat.Messages = [.. chat.Messages.Where(message => message.Id != "user-before")];

        stream.Enqueue(Json("""{"type":"text-delta","id":"text-1","delta":"lo"}"""));
        stream.Enqueue(Json("""{"type":"text-end","id":"text-1"}"""));
        stream.Enqueue(Json("""{"type":"finish"}"""));
        stream.Close();
        await WithTimeout(sendPromise);

        Assert.Equal(
            ["assistant-1", "user-later", "assistant-later"],
            chat.Messages.Select(message => message.Id).ToList()
        );
        Assert.Equal("Hello", GetMessageText(chat.Messages[0]));
        Assert.Equal("Keep this message.", GetMessageText(chat.Messages[1]));
    }

    [Fact]
    [UpstreamTest(
        Part3Prefix
            + "should update a renamed earlier response after preceding messages are removed before streaming starts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_update_a_renamed_earlier_response_after_preceding_messages_are_removed_before_streaming_starts()
    {
        var stream = new ControlledChunkStream();
        var chat = new TestChat(
            new ChatInit
            {
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ => Task.FromResult<IAsyncEnumerable<JsonObject>>(stream),
                    ReconnectToStream = _ => Task.FromResult<IAsyncEnumerable<JsonObject>?>(null),
                },
            },
            Part3Helpers.SnapshottingState(Part3Helpers.ApprovedToolConversation())
        );

        var sendPromise = chat.SendMessageAsync();

        chat.Messages = [.. chat.Messages.Where(message => message.Id != "user-before")];

        stream.Enqueue(Json("""{"type":"start","messageId":"renamed-assistant"}"""));
        stream.Enqueue(Json("""{"type":"text-start","id":"text-1"}"""));
        stream.Enqueue(Json("""{"type":"text-delta","id":"text-1","delta":"Hello"}"""));
        stream.Enqueue(Json("""{"type":"text-end","id":"text-1"}"""));
        stream.Enqueue(Json("""{"type":"finish"}"""));
        stream.Close();
        await WithTimeout(sendPromise);

        Assert.Equal(
            ["renamed-assistant", "user-later", "assistant-later"],
            chat.Messages.Select(message => message.Id).ToList()
        );
        Assert.Equal("Hello", GetMessageText(chat.Messages[0]));
        Assert.Equal("Keep this message.", GetMessageText(chat.Messages[1]));
    }

    [Fact]
    [UpstreamTest(Part3Prefix + "should handle error parts", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_handle_error_parts()
    {
        var server = new ChatTestServer();
        server.StreamChunks(
            FormatChunk(Json("""{"type":"start"}""")),
            FormatChunk(Json("""{"type":"error","errorText":"test-error"}"""))
        );

        var errorPromise = new ResolvablePromise<bool>();

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = server.Transport(),
                OnError = _ => errorPromise.Resolve(true),
            }
        );

        _ = chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });

        await WithTimeout(errorPromise.Promise);

        // toMatchInlineSnapshot(`[Error: test-error]`)
        Assert.NotNull(chat.Error);
        Assert.Equal("test-error", chat.Error.Message);
        Assert.Equal(ChatStatus.Error, chat.Status);
    }

    [Fact]
    [UpstreamTest(
        Part3Prefix + "should not copy the previous assistant message when resuming a stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_copy_the_previous_assistant_message_when_resuming_a_stream()
    {
        var state = Part3Helpers.SnapshottingState(
            Part3Helpers.Message(
                """{"id":"user-1","role":"user","parts":[{"type":"text","text":"What was the previous result?"}]}"""
            ),
            Part3Helpers.Message(
                """{"id":"assistant-1","role":"assistant","parts":[{"type":"text","text":"The previous result was 42."}]}"""
            )
        );

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ => throw new InvalidOperationException("not implemented"),
                    ReconnectToStream = _ =>
                        Task.FromResult<IAsyncEnumerable<JsonObject>?>(
                            Chunks(
                                Json("""{"type":"start","messageId":"assistant-2"}"""),
                                Json("""{"type":"text-start","id":"text-1"}"""),
                                Json(
                                    """{"type":"text-delta","id":"text-1","delta":"The resumed result is 43."}"""
                                ),
                                Json("""{"type":"text-end","id":"text-1"}"""),
                                Json("""{"type":"finish"}""")
                            )
                        ),
                },
            },
            state
        );

        await WithTimeout(chat.ResumeStreamAsync());

        AssertJson(
            """
            [
              {
                "id": "user-1",
                "parts": [{ "text": "What was the previous result?", "type": "text" }],
                "role": "user"
              },
              {
                "id": "assistant-1",
                "parts": [{ "text": "The previous result was 42.", "type": "text" }],
                "role": "assistant"
              },
              {
                "id": "assistant-2",
                "parts": [{ "state": "done", "text": "The resumed result is 43.", "type": "text" }],
                "role": "assistant"
              }
            ]
            """,
            ToJson(chat.Messages)
        );
    }

    [Fact]
    [UpstreamTest(
        Part3Prefix + "should start a separate resumed message after an answered approval",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_start_a_separate_resumed_message_after_an_answered_approval()
    {
        var previousMessage = Part3Helpers.Message(
            """
            {
              "id": "assistant-1",
              "role": "assistant",
              "metadata": { "label": "previous response" },
              "parts": [
                { "type": "text", "text": "Please approve." },
                {
                  "type": "tool-updateProduct",
                  "toolCallId": "call-1",
                  "state": "approval-responded",
                  "input": { "price": 12 },
                  "approval": { "id": "approval-1", "approved": true }
                }
              ]
            }
            """
        );
        var state = Part3Helpers.SnapshottingState(previousMessage);

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ => throw new InvalidOperationException("not implemented"),
                    ReconnectToStream = _ =>
                        Task.FromResult<IAsyncEnumerable<JsonObject>?>(
                            Chunks(
                                Json("""{"type":"start","messageId":"assistant-2"}"""),
                                Json("""{"type":"text-start","id":"text-1"}"""),
                                Json("""{"type":"text-delta","id":"text-1","delta":"Updated."}"""),
                                Json("""{"type":"text-end","id":"text-1"}"""),
                                Json("""{"type":"finish"}""")
                            )
                        ),
                },
            },
            state
        );

        await WithTimeout(chat.ResumeStreamAsync());

        Assert.Null(chat.Error);
        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Equal(2, chat.Messages.Count);
        Assert.True(
            JsonNode.DeepEquals(ToJson(previousMessage), ToJson(chat.Messages[0])),
            "Expected the previous message to stay as it was: "
                + ToJson(chat.Messages[0]).ToJsonString()
        );

        // toEqual ignores the undefined metadata, and the parts are objectContaining
        var resumed = (JsonObject)ToJson(chat.Messages[1]);
        Assert.Equal(["id", "parts", "role"], resumed.Select(p => p.Key).Order().ToList());
        Assert.Equal("assistant-2", (string?)resumed["id"]);
        Assert.Equal("assistant", (string?)resumed["role"]);
        Part3Helpers.AssertMatchesObject(
            """[{"type":"text","state":"done","text":"Updated."}]""",
            resumed["parts"]
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("assistant-1")]
    [UpstreamTest(
        Part3Prefix
            + "should resume an approved tool result in the existing assistant message with start ID %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resume_an_approved_tool_result_in_the_existing_assistant_message_with_start_ID(
        string? messageId
    )
    {
        var state = Part3Helpers.SnapshottingState(
            Part3Helpers.Message(
                """{"id":"user-1","role":"user","parts":[{"type":"text","text":"Set the price to 12"}]}"""
            ),
            Part3Helpers.Message(
                """
                {
                  "id": "assistant-1",
                  "role": "assistant",
                  "parts": [
                    {
                      "type": "tool-updateProduct",
                      "toolCallId": "call-1",
                      "state": "approval-requested",
                      "input": { "price": 12 },
                      "approval": { "id": "approval-1" }
                    }
                  ]
                }
                """
            )
        );

        var chunks = new List<JsonObject>();
        if (messageId != null)
        {
            chunks.Add(Json("""{"type":"start","messageId":"assistant-1"}"""));
        }

        chunks.Add(
            Json("""{"type":"tool-output-available","toolCallId":"call-1","output":{"price":12}}""")
        );
        chunks.Add(Json("""{"type":"text-start","id":"text-1"}"""));
        chunks.Add(Json("""{"type":"text-delta","id":"text-1","delta":"Updated."}"""));
        chunks.Add(Json("""{"type":"text-end","id":"text-1"}"""));
        chunks.Add(Json("""{"type":"finish"}"""));

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ => throw new InvalidOperationException("not implemented"),
                    ReconnectToStream = _ =>
                        Task.FromResult<IAsyncEnumerable<JsonObject>?>(
                            Chunks([.. chunks.Select(chunk => (JsonObject)chunk.DeepClone())])
                        ),
                },
            },
            state
        );

        await WithTimeout(
            chat.AddToolApprovalResponseAsync(
                new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
            )
        );
        Part3Helpers.AssertMatchesObject(
            """{"state":"approval-responded"}""",
            ToJson(chat.Messages[1])["parts"]![0]
        );

        await WithTimeout(chat.ResumeStreamAsync());

        Assert.Null(chat.Error);
        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Equal(2, chat.Messages.Count);
        Assert.Equal("assistant-1", chat.Messages[1].Id);
        Part3Helpers.AssertMatchesObject(
            """
            [
              {
                "type": "tool-updateProduct",
                "toolCallId": "call-1",
                "state": "output-available",
                "input": { "price": 12 },
                "output": { "price": 12 },
                "approval": { "id": "approval-1", "approved": true }
              },
              { "type": "text", "state": "done", "text": "Updated." }
            ]
            """,
            ToJson(chat.Messages[1])["parts"]
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("assistant-1")]
    [UpstreamTest(
        Part3Prefix
            + "should resume a provider-executed tool result in the existing assistant message with start ID %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resume_a_provider_executed_tool_result_in_the_existing_assistant_message_with_start_ID(
        string? messageId
    )
    {
        var state = Part3Helpers.SnapshottingState(
            Part3Helpers.Message(
                """{"id":"user-1","role":"user","parts":[{"type":"text","text":"Set the price to 12"}]}"""
            ),
            Part3Helpers.Message(
                """
                {
                  "id": "assistant-1",
                  "role": "assistant",
                  "parts": [
                    {
                      "type": "tool-updateProduct",
                      "toolCallId": "call-1",
                      "state": "input-available",
                      "input": { "price": 12 },
                      "providerExecuted": true
                    }
                  ]
                }
                """
            )
        );

        var chunks = new List<JsonObject>();
        if (messageId != null)
        {
            chunks.Add(Json("""{"type":"start","messageId":"assistant-1"}"""));
        }

        chunks.Add(
            Json(
                """{"type":"tool-output-available","toolCallId":"call-1","output":{"price":12},"providerExecuted":true}"""
            )
        );
        chunks.Add(Json("""{"type":"finish"}"""));

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ => throw new InvalidOperationException("not implemented"),
                    ReconnectToStream = _ =>
                        Task.FromResult<IAsyncEnumerable<JsonObject>?>(
                            Chunks([.. chunks.Select(chunk => (JsonObject)chunk.DeepClone())])
                        ),
                },
            },
            state
        );

        await WithTimeout(chat.ResumeStreamAsync());

        Assert.Null(chat.Error);
        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Equal(2, chat.Messages.Count);
        AssertJson(
            """
            {
              "id": "assistant-1",
              "role": "assistant",
              "parts": [
                {
                  "type": "tool-updateProduct",
                  "toolCallId": "call-1",
                  "state": "output-available",
                  "input": { "price": 12 },
                  "output": { "price": 12 },
                  "providerExecuted": true
                }
              ]
            }
            """,
            ToJson(chat.Messages[1])
        );
    }

    [Fact]
    [UpstreamTest(
        Part3Prefix
            + "should continue a hydrated partial static tool call across repeated stream interruptions",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_continue_a_hydrated_partial_static_tool_call_across_repeated_stream_interruptions()
    {
        var state = Part3Helpers.SnapshottingState(
            Part3Helpers.Message(
                """
                {
                  "id": "assistant-1",
                  "role": "assistant",
                  "parts": [
                    {
                      "type": "tool-createDocument",
                      "toolCallId": "tool-1",
                      "state": "input-streaming",
                      "input": { "title": "Hel" },
                      "rawInput": "{\"title\":\"Hel"
                    }
                  ]
                }
                """
            )
        );
        var reconnectCount = 0;

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ => throw new InvalidOperationException("not implemented"),
                    ReconnectToStream = _ =>
                    {
                        var count = Interlocked.Increment(ref reconnectCount);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>?>(
                            count == 1
                                ? Chunks(
                                    Json(
                                        """{"type":"tool-input-delta","toolCallId":"tool-1","inputTextDelta":"lo"}"""
                                    )
                                )
                                : Chunks(
                                    Json(
                                        """{"type":"tool-input-delta","toolCallId":"tool-1","inputTextDelta":"\"}"}"""
                                    ),
                                    Json(
                                        """{"type":"tool-input-available","toolCallId":"tool-1","toolName":"createDocument","input":{"title":"Hello"}}"""
                                    )
                                )
                        );
                    },
                },
            },
            state
        );

        await WithTimeout(chat.ResumeStreamAsync());

        Assert.Null(chat.Error);
        Part3Helpers.AssertMatchesObject(
            """
            [
              {
                "type": "tool-createDocument",
                "toolCallId": "tool-1",
                "state": "input-streaming",
                "input": { "title": "Hello" },
                "rawInput": "{\"title\":\"Hello"
              }
            ]
            """,
            ToJson(chat.Messages[0])["parts"]
        );

        await WithTimeout(chat.ResumeStreamAsync());

        Assert.Null(chat.Error);
        Assert.Single(chat.Messages);
        Part3Helpers.AssertMatchesObject(
            """
            [
              {
                "type": "tool-createDocument",
                "toolCallId": "tool-1",
                "state": "input-available",
                "input": { "title": "Hello" }
              }
            ]
            """,
            ToJson(chat.Messages[0])["parts"]
        );
        Assert.Equal(2, Volatile.Read(ref reconnectCount));
    }

    [Fact]
    [UpstreamTest(
        Part3Prefix
            + "should not throw to console when an overlapped request clears activeResponse before resume-stream finishes",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_throw_to_console_when_an_overlapped_request_clears_activeResponse_before_resume_stream_finishes()
    {
        var resumeStream = new ControlledChunkStream();
        resumeStream.Enqueue(Json("""{"type":"start"}"""));
        resumeStream.Enqueue(Json("""{"type":"start-step"}"""));
        resumeStream.Enqueue(Json("""{"type":"text-start","id":"text-1"}"""));
        resumeStream.Enqueue(Json("""{"type":"text-delta","id":"text-1","delta":"resumed"}"""));

        var submitStream = Chunks(
            Json("""{"type":"start"}"""),
            Json("""{"type":"start-step"}"""),
            Json("""{"type":"text-start","id":"text-1"}"""),
            Json("""{"type":"text-delta","id":"text-1","delta":"submitted"}"""),
            Json("""{"type":"text-end","id":"text-1"}"""),
            Json("""{"type":"finish-step"}"""),
            Json("""{"type":"finish","finishReason":"stop"}""")
        );

        // C# has no console.error to spy on: an error that upstream would log to the console
        // reaches onError, throws out of a request or sets the chat error
        var errors = new List<Exception>();

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ => Task.FromResult(submitStream),
                    ReconnectToStream = _ =>
                        Task.FromResult<IAsyncEnumerable<JsonObject>?>(resumeStream),
                },
                OnFinish = _ => { },
                OnError = error =>
                {
                    lock (errors)
                    {
                        errors.Add(error);
                    }
                },
            }
        );

        var resumeSettled = false;
        var resumePromise = Part3Helpers.Finally(chat.ResumeStreamAsync(), () =>
            Volatile.Write(ref resumeSettled, true)
        );

        await Part3Helpers.WaitFor(() =>
            chat.Messages.Count > 0
            && chat.Messages[0].Parts.Count > 1
            && chat.Messages[0].Parts[1] is TextUIPart { Text: "resumed" }
        );

        Assert.False(Volatile.Read(ref resumeSettled));

        await WithTimeout(chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" }));

        Assert.Null(Part3Helpers.ActiveResponse(chat));

        resumeStream.Enqueue(Json("""{"type":"text-end","id":"text-1"}"""));
        resumeStream.Enqueue(Json("""{"type":"finish-step"}"""));
        resumeStream.Enqueue(Json("""{"type":"finish","finishReason":"stop"}"""));
        resumeStream.Close();
        await WithTimeout(resumePromise);

        lock (errors)
        {
            Assert.Empty(errors);
        }

        Assert.Null(chat.Error);
    }

    private static class Part3Helpers
    {
        public static UIMessage Message(string json) => UIMessageJson.FromJson(Json(json));

        // Maps `new SnapshottingTestChatState(messages)`
        public static SnapshottingTestChatState SnapshottingState(params UIMessage[] messages) =>
            new() { Messages = messages };

        public static UIMessage[] ApprovedToolConversation() =>
            [
                Message(
                    """{"id":"user-before","role":"user","parts":[{"type":"text","text":"Run the approved tool."}]}"""
                ),
                Message(
                    """
                    {
                      "id": "assistant-1",
                      "role": "assistant",
                      "parts": [
                        {
                          "type": "tool-weather",
                          "toolCallId": "call-1",
                          "state": "approval-responded",
                          "input": { "city": "Tokyo" },
                          "approval": { "id": "approval-1", "approved": true }
                        }
                      ]
                    }
                    """
                ),
                Message(
                    """{"id":"user-later","role":"user","parts":[{"type":"text","text":"Keep this message."}]}"""
                ),
                Message(
                    """{"id":"assistant-later","role":"assistant","parts":[{"type":"text","text":"This is a later response."}]}"""
                ),
            ];

        /// <summary>Maps <c>vi.waitFor</c>: retries until the condition holds.</summary>
        public static async Task WaitFor(Func<bool> condition, int timeoutMilliseconds = 10000)
        {
            var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMilliseconds);
            while (!condition())
            {
                Assert.True(DateTime.UtcNow < deadline, "Timed out waiting for the condition.");
                await Task.Delay(1);
            }
        }

        /// <summary>Maps <c>promise.finally(callback)</c>.</summary>
        public static async Task Finally(Task task, Action callback)
        {
            try
            {
                await task;
            }
            finally
            {
                callback();
            }
        }

        /// <summary>Maps <c>(chat as any).activeResponse</c>.</summary>
        public static object? ActiveResponse(AbstractChat chat) =>
            typeof(AbstractChat)
                .GetField("_activeResponse", BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(chat);

        /// <summary>Maps <c>toMatchObject</c> and <c>expect.objectContaining</c>: extra object members are allowed.</summary>
        public static void AssertMatchesObject(string expected, JsonNode? actual) =>
            Assert.True(
                Matches(JsonNode.Parse(expected), actual),
                "Expected to match: " + expected + "\nActual: " + actual?.ToJsonString()
            );

        public static async IAsyncEnumerable<JsonObject> Observe(
            IAsyncEnumerable<JsonObject> source,
            Action<JsonObject> processed,
            [EnumeratorCancellation] CancellationToken cancellationToken = default
        )
        {
            await foreach (var chunk in source.WithCancellation(cancellationToken))
            {
                yield return chunk;
                processed(chunk);
            }
        }

        private static bool Matches(JsonNode? expected, JsonNode? actual)
        {
            switch (expected)
            {
                case JsonObject expectedObject:
                    return actual is JsonObject actualObject
                        && expectedObject.All(property =>
                            actualObject.TryGetPropertyValue(property.Key, out var value)
                            && Matches(property.Value, value)
                        );
                case JsonArray expectedArray:
                    return actual is JsonArray actualArray
                        && expectedArray.Count == actualArray.Count
                        && expectedArray
                            .Select((item, i) => Matches(item, actualArray[i]))
                            .All(matched => matched);
                default:
                    return JsonNode.DeepEquals(expected, actual);
            }
        }
    }
}
