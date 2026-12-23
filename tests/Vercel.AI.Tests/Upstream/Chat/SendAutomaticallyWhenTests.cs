// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

/// <summary>Maps <c>describe('sendAutomaticallyWhen')</c> of <c>chat.test.ts</c>.</summary>
public sealed class SendAutomaticallyWhenTests
{
    private const string Prefix = "packages/ai/src/ui/chat.test.ts::Chat > sendAutomaticallyWhen::";

    private const string UserHelloWorldMessage = """
        {"id":"id-0","parts":[{"type":"text","text":"Hello, world!"}],"role":"user"}
        """;

    private const string StepStart = """{"type":"step-start"}""";

    private const string DynamicToolPartJson = """
        {"type":"dynamic-tool","toolName":"test-tool","toolCallId":"tool-call-0","state":"output-available","input":{"testArg":"test-value"},"output":"test-output"}
        """;

    private const string OutputAvailablePartJson = """
        {"type":"tool-test-tool","toolCallId":"tool-call-0","state":"output-available","input":{"testArg":"test-value"},"output":"test-output"}
        """;

    private const string OutputErrorPartJson = """
        {"type":"tool-test-tool","toolCallId":"tool-call-0","state":"output-error","input":{"testArg":"test-value"},"errorText":"test-error"}
        """;

    private static JsonElement Element(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static IAsyncEnumerable<JsonObject> StreamOf(params string[] chunks) =>
        Chunks([.. chunks.Select(Json)]);

    private static HttpResponseMessage HttpStream(params string[] chunks) =>
        StreamResponse([.. chunks.Select(c => FormatChunk(Json(c)))]);

    /// <summary>Maps an array of responses of the test server: each request takes the next one.</summary>
    private static void Respond(ChatTestServer server, params Func<HttpResponseMessage>[] responses)
    {
        var index = -1;
        server.Response = () =>
        {
            var next = Interlocked.Increment(ref index);

            // an exhausted response array has no handler: the request fails like an unhandled request
            return next < responses.Length
                ? responses[next]()
                : throw new HttpRequestException("No response left for the request.");
        };
    }

    private static Task<bool> ToolCallsComplete(IReadOnlyList<UIMessage> messages) =>
        Task.FromResult(UIMessageCompletion.LastAssistantMessageIsCompleteWithToolCalls(messages));

    private static string AssistantJson(params string[] parts) =>
        "{\"id\":\"id-1\",\"parts\":[" + string.Join(",", parts) + "],\"role\":\"assistant\"}";

    private static string MessagesJson(params string[] messages) =>
        "[" + string.Join(",", messages) + "]";

    private static string SecondRequestBodyJson(string assistantMessage) =>
        "{\"id\":\"123\",\"messageId\":\"id-1\",\"messages\":["
        + UserHelloWorldMessage
        + ","
        + assistantMessage
        + "],\"trigger\":\"submit-message\"}";

    private static ChatAddToolOutputOptions Output(string toolCallId, string output) =>
        new()
        {
            Tool = "test-tool",
            ToolCallId = toolCallId,
            Output = Element(JsonSerializer.Serialize(output)),
        };

    [Theory]
    [InlineData("output-available")]
    [InlineData("output-error")]
    [UpstreamTest(
        Prefix + "should not automatically submit a late %s after an interrupted response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_automatically_submit_a_late_state_after_an_interrupted_response(
        string state
    )
    {
        var sendMessagesCount = 0;
        var sendAutomaticallyWhenCount = 0;
        var transport = new FuncChatTransport
        {
            SendMessages = _ =>
            {
                Interlocked.Increment(ref sendMessagesCount);
                return Task.FromResult(
                    StreamOf(
                        """{"type":"start","messageId":"assistant-1"}""",
                        """{"type":"start-step"}""",
                        """{"type":"tool-input-available","toolCallId":"call-1","toolName":"test-tool","input":{}}""",
                        """{"type":"finish-step"}""",
                        """{"type":"finish","finishReason":"interrupted"}"""
                    )
                );
            },
        };
        var chat = new TestChat(
            new ChatInit
            {
                Transport = transport,
                SendAutomaticallyWhen = messages =>
                {
                    Interlocked.Increment(ref sendAutomaticallyWhenCount);
                    return ToolCallsComplete(messages);
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello" });
        await chat.AddToolOutputAsync(
            state == "output-available"
                ? Output("call-1", "tool-result")
                : new ChatAddToolOutputOptions
                {
                    Tool = "test-tool",
                    ToolCallId = "call-1",
                    State = ToolUIPartState.OutputError,
                    ErrorText = "Tool failed",
                }
        );

        var part = Assert.Single(chat.LastMessage!.Parts.OfType<ToolUIPart>(), p =>
            p.Type == "tool-test-tool" && p.ToolCallId == "call-1"
        );
        if (state == "output-available")
        {
            Assert.Equal(ToolUIPartState.OutputAvailable, part.State);
            Assert.Equal("tool-result", part.Output!.Value.GetString());
        }
        else
        {
            Assert.Equal(ToolUIPartState.OutputError, part.State);
            Assert.Equal("Tool failed", part.ErrorText);
        }

        Assert.Equal(1, sendMessagesCount);
        Assert.Equal(0, sendAutomaticallyWhenCount);
        Assert.Equal(ChatStatus.Ready, chat.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not automatically submit a late approval after an interrupted response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_automatically_submit_a_late_approval_after_an_interrupted_response()
    {
        var sendMessagesCount = 0;
        var sendAutomaticallyWhenCount = 0;
        var transport = new FuncChatTransport
        {
            SendMessages = _ =>
            {
                Interlocked.Increment(ref sendMessagesCount);
                return Task.FromResult(
                    StreamOf(
                        """{"type":"start","messageId":"assistant-1"}""",
                        """{"type":"start-step"}""",
                        """{"type":"tool-input-available","toolCallId":"call-1","toolName":"test-tool","input":{}}""",
                        """{"type":"tool-approval-request","toolCallId":"call-1","approvalId":"approval-1"}""",
                        """{"type":"finish-step"}""",
                        """{"type":"finish","finishReason":"interrupted"}"""
                    )
                );
            },
        };
        var chat = new TestChat(
            new ChatInit
            {
                Transport = transport,
                SendAutomaticallyWhen = messages =>
                {
                    Interlocked.Increment(ref sendAutomaticallyWhenCount);
                    return Task.FromResult(
                        UIMessageCompletion.LastAssistantMessageIsCompleteWithApprovalResponses(
                            messages
                        )
                    );
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello" });
        await chat.AddToolApprovalResponseAsync(
            new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
        );

        var part = Assert.Single(chat.LastMessage!.Parts.OfType<ToolUIPart>(), p =>
            p.ToolCallId == "call-1"
        );
        Assert.Equal(ToolUIPartState.ApprovalResponded, part.State);
        Assert.Equal("approval-1", part.Approval!.Id);
        Assert.True(part.Approval.Approved);
        Assert.Null(part.Approval.Reason);
        Assert.Equal(1, sendMessagesCount);
        Assert.Equal(0, sendAutomaticallyWhenCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve interrupted output without an error or automatic follow-up",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_interrupted_output_without_an_error_or_automatic_follow_up()
    {
        var sendMessagesCount = 0;
        var sendAutomaticallyWhenCount = 0;
        var errors = new List<Exception>();
        var finishes = new List<ChatOnFinishOptions>();
        var transport = new FuncChatTransport
        {
            SendMessages = _ =>
            {
                Interlocked.Increment(ref sendMessagesCount);
                return Task.FromResult(
                    StreamOf(
                        """{"type":"start","messageId":"assistant-1"}""",
                        """{"type":"text-start","id":"text-1"}""",
                        """{"type":"text-delta","id":"text-1","delta":"Partial answer"}""",
                        """{"type":"text-end","id":"text-1"}""",
                        """{"type":"finish","finishReason":"interrupted"}"""
                    )
                );
            },
        };
        var chat = new TestChat(
            new ChatInit
            {
                Transport = transport,
                OnError = errors.Add,
                OnFinish = finishes.Add,
                SendAutomaticallyWhen = _ =>
                {
                    Interlocked.Increment(ref sendAutomaticallyWhenCount);
                    return Task.FromResult(Volatile.Read(ref sendMessagesCount) < 2);
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello" });

        Assert.Equal(1, sendMessagesCount);
        Assert.Equal(0, sendAutomaticallyWhenCount);
        Assert.Empty(errors);
        var finish = Assert.Single(finishes);
        Assert.Equal("interrupted", finish.FinishReason);
        Assert.False(finish.IsAbort);
        Assert.False(finish.IsDisconnect);
        Assert.False(finish.IsError);
        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Equal("Partial answer", GetMessageText(chat.LastMessage));
    }

    [Theory]
    [InlineData("continue")]
    [InlineData("new-message")]
    [UpstreamTest(
        Prefix
            + "should allow explicit %s and subsequent automatic tool follow-ups after interruption",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_allow_explicit_action_and_subsequent_automatic_tool_follow_ups_after_interruption(
        string action
    )
    {
        var completed = new ResolvablePromise<bool>();
        var requestCount = 0;
        var sendMessagesCount = 0;
        var sendAutomaticallyWhenCount = 0;
        var returnTrueOnce = 0;
        var transport = new FuncChatTransport
        {
            SendMessages = _ =>
            {
                Interlocked.Increment(ref sendMessagesCount);
                var count = Interlocked.Increment(ref requestCount);
                var messageId = action == "continue" ? "assistant-1" : $"assistant-{count}";
                var finishReason = count == 1 ? "interrupted" : "tool-calls";
                return Task.FromResult(
                    count < 3
                        ? StreamOf(
                            $$"""{"type":"start","messageId":"{{messageId}}"}""",
                            """{"type":"start-step"}""",
                            $$$"""{"type":"tool-input-available","toolCallId":"call-{{{count}}}","toolName":"test-tool","input":{}}""",
                            """{"type":"finish-step"}""",
                            $$"""{"type":"finish","finishReason":"{{finishReason}}"}"""
                        )
                        : StreamOf(
                            """{"type":"start","messageId":"assistant-3"}""",
                            """{"type":"start-step"}""",
                            """{"type":"text-start","id":"text-1"}""",
                            """{"type":"text-delta","id":"text-1","delta":"Done"}""",
                            """{"type":"text-end","id":"text-1"}""",
                            """{"type":"finish-step"}""",
                            """{"type":"finish","finishReason":"stop"}"""
                        )
                );
            },
        };
        var chat = new TestChat(
            new ChatInit
            {
                Transport = transport,
                // mockReturnValueOnce(true) wins over the tool calls predicate once
                SendAutomaticallyWhen = messages =>
                {
                    Interlocked.Increment(ref sendAutomaticallyWhenCount);
                    return Interlocked.Exchange(ref returnTrueOnce, 0) == 1
                        ? Task.FromResult(true)
                        : ToolCallsComplete(messages);
                },
                OnFinish = _ =>
                {
                    if (Volatile.Read(ref requestCount) == 3)
                    {
                        completed.Resolve(true);
                    }
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello" });
        await chat.AddToolOutputAsync(Output("call-1", "first result"));
        Assert.Equal(1, sendMessagesCount);

        await chat.SendMessageAsync(
            action == "continue" ? null : new SendMessageInput { Text = "Try another request" }
        );
        Assert.Equal(2, sendMessagesCount);

        if (action == "new-message")
        {
            Volatile.Write(ref sendAutomaticallyWhenCount, 0);
            Volatile.Write(ref returnTrueOnce, 1);
            await chat.AddToolOutputAsync(Output("call-1", "updated first result"));
            Assert.Equal(0, sendAutomaticallyWhenCount);
            Assert.Equal(2, sendMessagesCount);
            Volatile.Write(ref returnTrueOnce, 0);
        }

        await chat.AddToolOutputAsync(Output("call-2", "second result"));
        await WithTimeout(completed.Promise);
        Assert.Equal(3, sendMessagesCount);
        Assert.Equal("Done", GetMessageText(chat.LastMessage));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should not continue an interrupted last message when an older tool result arrives",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_continue_an_interrupted_last_message_when_an_older_tool_result_arrives()
    {
        var requestCount = 0;
        var sendMessagesCount = 0;
        var sendAutomaticallyWhenCount = 0;
        var predicateResult = 0;
        var transport = new FuncChatTransport
        {
            SendMessages = _ =>
            {
                Interlocked.Increment(ref sendMessagesCount);
                var count = Interlocked.Increment(ref requestCount);
                var finishReason = count == 1 ? "tool-calls" : "interrupted";
                return Task.FromResult(
                    StreamOf(
                        $$"""{"type":"start","messageId":"assistant-{{count}}"}""",
                        """{"type":"start-step"}""",
                        $$$"""{"type":"tool-input-available","toolCallId":"call-{{{count}}}","toolName":"test-tool","input":{}}""",
                        """{"type":"finish-step"}""",
                        $$"""{"type":"finish","finishReason":"{{finishReason}}"}"""
                    )
                );
            },
        };
        var chat = new TestChat(
            new ChatInit
            {
                Transport = transport,
                SendAutomaticallyWhen = _ =>
                {
                    Interlocked.Increment(ref sendAutomaticallyWhenCount);
                    return Task.FromResult(Volatile.Read(ref predicateResult) == 1);
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "First request" });
        await chat.SendMessageAsync(new SendMessageInput { Text = "Second request" });
        Volatile.Write(ref sendAutomaticallyWhenCount, 0);
        Volatile.Write(ref predicateResult, 1);

        await chat.AddToolOutputAsync(Output("call-1", "late first result"));

        Assert.Equal(0, sendAutomaticallyWhenCount);
        Assert.Equal(2, sendMessagesCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject addToolOutput when the async predicate rejects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_addToolOutput_when_the_async_predicate_rejects()
    {
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Messages =
                [
                    new UIMessage(
                        UIMessageRole.Assistant,
                        [
                            new ToolUIPart(
                                "test-tool",
                                "tool-call-0",
                                ToolUIPartState.InputAvailable
                            )
                            {
                                Input = Element("""{"testArg":"test-value"}"""),
                            },
                        ]
                    )
                    {
                        Id = "id-0",
                    },
                ],
                SendAutomaticallyWhen = _ =>
                    Task.FromException<bool>(new Exception("predicate failed")),
            }
        );

        var error = await Assert.ThrowsAsync<Exception>(() =>
            chat.AddToolOutputAsync(Output("tool-call-0", "test-output"))
        );
        Assert.Contains("predicate failed", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject addToolApprovalResponse when the async predicate rejects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_addToolApprovalResponse_when_the_async_predicate_rejects()
    {
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Messages =
                [
                    new UIMessage(
                        UIMessageRole.Assistant,
                        [
                            new ToolUIPart(
                                "test-tool",
                                "tool-call-0",
                                ToolUIPartState.ApprovalRequested
                            )
                            {
                                Input = Element("""{"testArg":"test-value"}"""),
                                Approval = new ToolUIApproval("approval-0"),
                            },
                        ]
                    )
                    {
                        Id = "id-0",
                    },
                ],
                SendAutomaticallyWhen = _ =>
                    Task.FromException<bool>(new Exception("predicate failed")),
            }
        );

        var error = await Assert.ThrowsAsync<Exception>(() =>
            chat.AddToolApprovalResponseAsync(
                new ChatAddToolApprovalResponseOptions { Id = "approval-0", Approved = true }
            )
        );
        Assert.Contains("predicate failed", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should submit a client tool output when completed text follows the tool call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_submit_a_client_tool_output_when_completed_text_follows_the_tool_call()
    {
        var server = new ChatTestServer();
        server.Response = () =>
            HttpStream(
                """{"type":"start"}""",
                """{"type":"start-step"}""",
                """{"type":"finish-step"}""",
                """{"type":"finish"}"""
            );

        var onFinishPromise = new ResolvablePromise<bool>();
        var callsAtFinish = -1;

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Messages =
                [
                    new UIMessage(
                        UIMessageRole.Assistant,
                        [
                            new StepStartUIPart(),
                            new ToolUIPart(
                                "test-tool",
                                "tool-call-0",
                                ToolUIPartState.InputAvailable
                            )
                            {
                                Input = Element("""{"testArg":"test-value"}"""),
                            },
                            new TextUIPart("I can help with anything else.") { State = "done" },
                        ]
                    )
                    {
                        Id = "id-0",
                    },
                ],
                Transport = server.Transport(),
                SendAutomaticallyWhen = ToolCallsComplete,
                OnFinish = _ =>
                {
                    // upstream checks right after onFinish resolves, before a further automatic request
                    Interlocked.CompareExchange(ref callsAtFinish, server.Calls.Count, -1);
                    onFinishPromise.Resolve(true);
                },
            }
        );

        await chat.AddToolOutputAsync(Output("tool-call-0", "test-output"));
        await WithTimeout(onFinishPromise.Promise);

        Assert.Equal(1, callsAtFinish);

        // the unchanged message is complete again: stop the automatic requests the fake server repeats
        await chat.StopAsync();
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should not submit a client tool output when terminal text has no completed stream state",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_submit_a_client_tool_output_when_terminal_text_has_no_completed_stream_state()
    {
        var server = new ChatTestServer();
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Messages =
                [
                    new UIMessage(
                        UIMessageRole.Assistant,
                        [
                            new StepStartUIPart(),
                            new ToolUIPart(
                                "test-tool",
                                "tool-call-0",
                                ToolUIPartState.InputAvailable
                            )
                            {
                                Input = Element("""{"testArg":"test-value"}"""),
                            },
                            new TextUIPart("Prompt is too long"),
                        ]
                    )
                    {
                        Id = "id-0",
                    },
                ],
                Transport = server.Transport(),
                SendAutomaticallyWhen = ToolCallsComplete,
            }
        );

        await chat.AddToolOutputAsync(Output("tool-call-0", "test-output"));
        // vi.advanceTimersByTimeAsync(0): let any scheduled work run
        await Task.Delay(50);

        Assert.Empty(server.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should delay tool output submission until the stream is finished",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_delay_tool_output_submission_until_the_stream_is_finished()
    {
        var server = new ChatTestServer();
        var controller1 = new ControlledByteStream();
        Respond(
            server,
            () =>
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StreamContent(controller1),
                },
            () => HttpStream("""{"type":"start"}""")
        );

        var toolCallPromise = new ResolvablePromise<bool>();
        var callCount = 0;

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = server.Transport(),
                SendAutomaticallyWhen = _ => Task.FromResult(Volatile.Read(ref callCount) < 2),
                OnToolCall = _ =>
                {
                    toolCallPromise.Resolve(true);
                    return Task.CompletedTask;
                },
                OnFinish = _ => Interlocked.Increment(ref callCount),
            }
        );

        var submitMessageTask = chat.SendMessageAsync(
            new SendMessageInput { Text = "Hello, world!" }
        );

        // start stream
        controller1.Write(FormatChunk(Json("""{"type":"start"}""")));
        controller1.Write(FormatChunk(Json("""{"type":"start-step"}""")));

        // tool call
        controller1.Write(
            FormatChunk(
                Json(
                    """{"type":"tool-input-available","toolCallId":"tool-call-0","toolName":"test-tool","input":{"testArg":"test-value"}}"""
                )
            )
        );

        await WithTimeout(toolCallPromise.Promise);

        // user submits the tool output
        await chat.AddToolOutputAsync(Output("tool-call-0", "test-output"));

        // UI should show the tool output
        AssertJson(
            MessagesJson(UserHelloWorldMessage, AssistantJson(StepStart, OutputAvailablePartJson)),
            ToJson(chat.Messages)
        );

        // should not have called the API yet
        Assert.Single(server.Calls);

        // finish stream
        controller1.Write(FormatChunk(Json("""{"type":"finish-step"}""")));
        controller1.Write(FormatChunk(Json("""{"type":"finish","finishReason":"stop"}""")));

        controller1.Complete();

        await WithTimeout(submitMessageTask);

        // 2nd call should happen after the stream is finished
        Assert.Equal(2, server.Calls.Count);

        // check details of the 2nd call
        AssertJson(
            SecondRequestBodyJson(AssistantJson(StepStart, OutputAvailablePartJson)),
            server.Calls[1].RequestBodyJson
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send message when a tool output is submitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_message_when_a_tool_output_is_submitted()
    {
        var server = new ChatTestServer();
        // the 2nd response is held back until the UI of the tool output was checked
        var secondResponse = new ControlledByteStream();
        Respond(
            server,
            () =>
                HttpStream(
                    """{"type":"start"}""",
                    """{"type":"start-step"}""",
                    """{"type":"tool-input-available","toolCallId":"tool-call-0","toolName":"test-tool","input":{"testArg":"test-value"}}""",
                    """{"type":"finish-step"}""",
                    """{"type":"finish"}"""
                ),
            () => HeldResponse(secondResponse)
        );

        var callCount = 0;
        var onFinishPromise = new ResolvablePromise<bool>();
        var callsAtFinish = -1;

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = server.Transport(),
                SendAutomaticallyWhen = ToolCallsComplete,
                OnFinish = _ =>
                {
                    if (Interlocked.Increment(ref callCount) == 2)
                    {
                        callsAtFinish = server.Calls.Count;
                        onFinishPromise.Resolve(true);
                    }
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });

        // user submits the tool output
        await chat.AddToolOutputAsync(Output("tool-call-0", "test-output"));

        // UI should show the tool output
        AssertJson(
            MessagesJson(UserHelloWorldMessage, AssistantJson(StepStart, OutputAvailablePartJson)),
            ToJson(chat.Messages)
        );

        secondResponse.Complete(
            FormatChunk(Json("""{"type":"start"}""")),
            FormatChunk(Json("""{"type":"start-step"}""")),
            FormatChunk(Json("""{"type":"finish-step"}""")),
            FormatChunk(Json("""{"type":"finish"}"""))
        );

        await WithTimeout(onFinishPromise.Promise);

        // 2nd call should happen after the stream is finished
        Assert.Equal(2, callsAtFinish);

        // the unchanged message is complete again: stop the automatic requests that follow
        await chat.StopAsync();

        // check details of the 2nd call
        AssertJson(
            SecondRequestBodyJson(AssistantJson(StepStart, OutputAvailablePartJson)),
            server.Calls[1].RequestBodyJson
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send message when a tool error result is submitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_message_when_a_tool_error_result_is_submitted()
    {
        var server = new ChatTestServer();
        // the 2nd response is held back until the UI of the tool output was checked
        var secondResponse = new ControlledByteStream();
        Respond(
            server,
            () =>
                HttpStream(
                    """{"type":"start"}""",
                    """{"type":"start-step"}""",
                    """{"type":"tool-input-available","toolCallId":"tool-call-0","toolName":"test-tool","input":{"testArg":"test-value"}}""",
                    """{"type":"finish-step"}""",
                    """{"type":"finish"}"""
                ),
            () => HeldResponse(secondResponse)
        );

        var callCount = 0;
        var onFinishPromise = new ResolvablePromise<bool>();
        var callsAtFinish = -1;

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = server.Transport(),
                SendAutomaticallyWhen = ToolCallsComplete,
                OnFinish = _ =>
                {
                    if (Interlocked.Increment(ref callCount) == 2)
                    {
                        callsAtFinish = server.Calls.Count;
                        onFinishPromise.Resolve(true);
                    }
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });

        // user submits the tool output
        await chat.AddToolOutputAsync(
            new ChatAddToolOutputOptions
            {
                State = ToolUIPartState.OutputError,
                Tool = "test-tool",
                ToolCallId = "tool-call-0",
                ErrorText = "test-error",
            }
        );

        // UI should show the tool output
        AssertJson(
            MessagesJson(UserHelloWorldMessage, AssistantJson(StepStart, OutputErrorPartJson)),
            ToJson(chat.Messages)
        );

        secondResponse.Complete(
            FormatChunk(Json("""{"type":"start"}""")),
            FormatChunk(Json("""{"type":"start-step"}""")),
            FormatChunk(Json("""{"type":"finish-step"}""")),
            FormatChunk(Json("""{"type":"finish"}"""))
        );

        await WithTimeout(onFinishPromise.Promise);

        // 2nd call should happen after the stream is finished
        Assert.Equal(2, callsAtFinish);

        // the unchanged message is complete again: stop the automatic requests that follow
        await chat.StopAsync();

        // check details of the 2nd call
        AssertJson(
            SecondRequestBodyJson(AssistantJson(StepStart, OutputErrorPartJson)),
            server.Calls[1].RequestBodyJson
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send message when a dynamic tool output is submitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_message_when_a_dynamic_tool_output_is_submitted()
    {
        var server = new ChatTestServer();
        // the 2nd response is held back until the UI of the tool output was checked
        var secondResponse = new ControlledByteStream();
        Respond(
            server,
            () =>
                HttpStream(
                    """{"type":"start"}""",
                    """{"type":"start-step"}""",
                    """{"type":"tool-input-available","dynamic":true,"toolCallId":"tool-call-0","toolName":"test-tool","input":{"testArg":"test-value"}}""",
                    """{"type":"finish-step"}""",
                    """{"type":"finish"}"""
                ),
            () => HeldResponse(secondResponse)
        );

        var callCount = 0;
        var onFinishPromise = new ResolvablePromise<bool>();

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = server.Transport(),
                SendAutomaticallyWhen = ToolCallsComplete,
                OnFinish = _ =>
                {
                    if (Interlocked.Increment(ref callCount) == 2)
                    {
                        onFinishPromise.Resolve(true);
                    }
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });

        // user submits the tool output
        await chat.AddToolOutputAsync(
            new ChatAddToolOutputOptions
            {
                State = ToolUIPartState.OutputAvailable,
                Tool = "test-tool",
                ToolCallId = "tool-call-0",
                Output = Element("\"test-output\""),
            }
        );

        // UI should show the tool output
        AssertJson(
            MessagesJson(UserHelloWorldMessage, AssistantJson(StepStart, DynamicToolPartJson)),
            ToJson(chat.Messages)
        );

        foreach (
            var chunk in new[]
            {
                """{"type":"start"}""",
                """{"type":"start-step"}""",
                """{"type":"text-start","id":"id-1"}""",
                """{"type":"text-delta","id":"id-1","delta":"test-delta"}""",
                """{"type":"text-end","id":"id-1"}""",
                """{"type":"finish-step"}""",
                """{"type":"finish","finishReason":"stop"}""",
            }
        )
        {
            secondResponse.Write(FormatChunk(Json(chunk)));
        }

        secondResponse.Complete();

        await WithTimeout(onFinishPromise.Promise);

        // 2nd call should happen after the stream is finished
        Assert.Equal(2, server.Calls.Count);

        // check details of the 2nd call
        AssertJson(
            SecondRequestBodyJson(AssistantJson(StepStart, DynamicToolPartJson)),
            server.Calls[1].RequestBodyJson
        );

        // UI should show the response
        AssertJson(
            MessagesJson(
                UserHelloWorldMessage,
                AssistantJson(
                    StepStart,
                    DynamicToolPartJson,
                    StepStart,
                    """{"type":"text","state":"done","text":"test-delta"}"""
                )
            ),
            ToJson(chat.Messages)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not send message when the server responded with an error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_message_when_the_server_responded_with_an_error()
    {
        var server = new ChatTestServer();
        Respond(
            server,
            () =>
                HttpStream(
                    """{"type":"start"}""",
                    """{"type":"start-step"}""",
                    """{"type":"tool-input-available","dynamic":true,"toolCallId":"tool-call-0","toolName":"test-tool","input":{"testArg":"test-value"}}""",
                    """{"type":"finish-step"}""",
                    """{"type":"finish"}"""
                ),
            () =>
                new HttpResponseMessage(HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent("Internal Server Error"),
                }
        );

        var callCount = 0;
        var onFinishPromise = new ResolvablePromise<bool>();

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = server.Transport(),
                SendAutomaticallyWhen = ToolCallsComplete,
                OnFinish = _ =>
                {
                    if (Interlocked.Increment(ref callCount) == 2)
                    {
                        onFinishPromise.Resolve(true);
                    }
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });

        // user submits the tool output
        await chat.AddToolOutputAsync(
            new ChatAddToolOutputOptions
            {
                State = ToolUIPartState.OutputAvailable,
                Tool = "test-tool",
                ToolCallId = "tool-call-0",
                Output = Element("\"test-output\""),
            }
        );

        // UI should show the tool output
        AssertJson(
            MessagesJson(UserHelloWorldMessage, AssistantJson(StepStart, DynamicToolPartJson)),
            ToJson(chat.Messages)
        );

        await WithTimeout(onFinishPromise.Promise);

        // 2nd call should happen after the stream is finished
        Assert.Equal(2, server.Calls.Count);

        // check details of the 2nd call
        AssertJson(
            SecondRequestBodyJson(AssistantJson(StepStart, DynamicToolPartJson)),
            server.Calls[1].RequestBodyJson
        );

        // UI should not show the response
        AssertJson(
            MessagesJson(UserHelloWorldMessage, AssistantJson(StepStart, DynamicToolPartJson)),
            ToJson(chat.Messages)
        );

        // UI should be in error state
        Assert.Equal(ChatStatus.Error, chat.Status);
        var error = Assert.IsType<ApiException>(chat.Error);
        Assert.Equal("AI_APICallError", error.ErrorName);
        Assert.Equal("Internal Server Error", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not send message when sendAutomaticallyWhen returns false via promise",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_message_when_sendAutomaticallyWhen_returns_false_via_promise()
    {
        var server = new ChatTestServer();
        Respond(server, () =>
            HttpStream(
                """{"type":"start"}""",
                """{"type":"start-step"}""",
                """{"type":"tool-input-available","toolCallId":"tool-call-0","toolName":"test-tool","input":{"testArg":"test-value"}}""",
                """{"type":"finish-step"}""",
                """{"type":"finish"}"""
            )
        );

        var onFinishPromise = new ResolvablePromise<bool>();

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = server.Transport(),
                SendAutomaticallyWhen = _ => Task.FromResult(false),
                OnFinish = _ => onFinishPromise.Resolve(true),
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });

        await WithTimeout(onFinishPromise.Promise);

        // user submits the tool output
        await chat.AddToolOutputAsync(Output("tool-call-0", "test-output"));

        // UI should show the tool output
        AssertJson(
            MessagesJson(UserHelloWorldMessage, AssistantJson(StepStart, OutputAvailablePartJson)),
            ToJson(chat.Messages)
        );

        // should not have made a 2nd call since sendAutomaticallyWhen returns false
        Assert.Single(server.Calls);
    }
}
