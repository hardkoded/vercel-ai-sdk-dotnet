// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed partial class ChatTests
{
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
