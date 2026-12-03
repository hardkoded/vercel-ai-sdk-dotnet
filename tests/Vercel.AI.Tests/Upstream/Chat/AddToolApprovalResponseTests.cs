// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.AddToolTestHelpers;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class AddToolApprovalResponseTests
{
    private const string SuitePrefix = Prefix + "addToolApprovalResponse::";

    private const string WeatherOutputChunk =
        """{"type":"tool-output-available","toolCallId":"call-1","output":{"temperature":72,"weather":"sunny"}}""";

    private static UIMessage[] WeatherLaterMessages() =>
        [UserText("id-2", "What is 2 + 2?"), AssistantText("id-3", "4.")];

    private static void AssertResumedWeatherReply(UIMessage message, string id)
    {
        Assert.Equal(id, message.Id);
        var part = Assert.IsType<ToolUIPart>(Assert.Single(message.Parts));
        Assert.Equal("tool-weather", part.Type);
        Assert.Equal("call-1", part.ToolCallId);
        Assert.Equal(ToolUIPartState.OutputAvailable, part.State);
        AssertJson(
            """{"temperature":72,"weather":"sunny"}""",
            JsonNode.Parse(part.Output!.Value.GetRawText())
        );
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        SuitePrefix + "should update an earlier approval response when approved is %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_update_an_earlier_approval_response_when_approved_is(bool approved)
    {
        var laterMessages = WeatherLaterMessages();
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Messages =
                [
                    UserText("id-0", "What is the weather?"),
                    Message("id-1", UIMessageRole.Assistant, WeatherApprovalRequested()),
                    .. laterMessages,
                ],
            }
        );

        await chat.AddToolApprovalResponseAsync(
            new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = approved }
        );

        var part = Assert.IsType<ToolUIPart>(chat.Messages[1].Parts[0]);
        Assert.Equal(ToolUIPartState.ApprovalResponded, part.State);
        Assert.Equal("approval-1", part.Approval!.Id);
        Assert.Equal(approved, part.Approval.Approved);
        AssertMessagesEqual(laterMessages, chat.Messages.Skip(2));
    }

    [Fact]
    [UpstreamTest(
        SuitePrefix + "should ignore a duplicate response while automatic sending is pending",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_ignore_a_duplicate_response_while_automatic_sending_is_pending()
    {
        var sendMessagesCalls = 0;
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Messages = [Message("id-1", UIMessageRole.Assistant, WeatherApprovalRequested())],
                SendAutomaticallyWhen = async messages =>
                {
                    await Task.Yield();
                    return UIMessageCompletion.LastAssistantMessageIsCompleteWithApprovalResponses(
                        messages
                    );
                },
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                    {
                        Interlocked.Increment(ref sendMessagesCalls);
                        return Task.FromResult(
                            Chunks(
                                Json(WeatherOutputChunk),
                                Json("""{"type":"finish","finishReason":"stop"}""")
                            )
                        );
                    },
                },
            }
        );

        await Task.WhenAll(
            chat.AddToolApprovalResponseAsync(
                new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
            ),
            chat.AddToolApprovalResponseAsync(
                new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
            )
        );

        // stands in for vi.runAllTimersAsync(): let the pending automatic send finish, then a short grace period
        await WaitFor(() => Volatile.Read(ref sendMessagesCalls) >= 1);
        await WaitFor(() => chat.Status == ChatStatus.Ready);
        await Task.Delay(50);

        Assert.Equal(1, Volatile.Read(ref sendMessagesCalls));
    }

    [Fact]
    [UpstreamTest(
        SuitePrefix + "should process results for an approved invocation in an earlier message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_process_results_for_an_approved_invocation_in_an_earlier_message()
    {
        var server = new ChatTestServer();
        server.StreamChunks(
            Chunk("""{"type":"start","messageId":"resumed-reply"}"""),
            Chunk(WeatherOutputChunk),
            Chunk("""{"type":"finish","finishReason":"stop"}""")
        );

        var laterMessages = WeatherLaterMessages();
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Messages =
                [
                    UserText("id-0", "What is the weather?"),
                    Message(
                        "id-1",
                        UIMessageRole.Assistant,
                        new ToolUIPart("weather", "call-1", ToolUIPartState.ApprovalResponded)
                        {
                            Input = El("""{"city":"Tokyo"}"""),
                            Approval = new ToolUIApproval("approval-1") { Approved = true },
                        }
                    ),
                    .. laterMessages,
                ],
                Transport = server.Transport(),
            }
        );

        await chat.SendMessageAsync();

        Assert.Null(chat.Error);
        Assert.Equal(ChatStatus.Ready, chat.Status);
        AssertResumedWeatherReply(chat.Messages[1], "resumed-reply");
        AssertMessagesEqual(laterMessages, chat.Messages.Skip(2));
        Assert.Equal("id-1", (string?)server.Calls[0].RequestBodyJson!["messageId"]);
    }

    [Fact]
    [UpstreamTest(
        SuitePrefix
            + "should retry an earlier approval after a partial response changes its message ID",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_retry_an_earlier_approval_after_a_partial_response_changes_its_message_ID()
    {
        var server = new ChatTestServer();
        StreamChunksSequence(
            server,
            [
                Chunk("""{"type":"start","messageId":"partial-reply"}"""),
                Chunk("""{"type":"error","errorText":"retryable error"}"""),
            ],
            [
                Chunk("""{"type":"start","messageId":"retried-reply"}"""),
                Chunk(WeatherOutputChunk),
                Chunk("""{"type":"finish","finishReason":"stop"}"""),
            ]
        );

        var laterMessages = WeatherLaterMessages();
        var errorPromise = new ResolvablePromise<bool>();
        var automaticallySend = true;
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Messages =
                [
                    UserText("id-0", "What is the weather?"),
                    Message("id-1", UIMessageRole.Assistant, WeatherApprovalRequested()),
                    .. laterMessages,
                ],
                Transport = server.Transport(),
                SendAutomaticallyWhen = _ =>
                {
                    var result = automaticallySend;
                    automaticallySend = false;
                    return Task.FromResult(result);
                },
                OnError = _ => errorPromise.Resolve(true),
            }
        );

        await chat.AddToolApprovalResponseAsync(
            new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
        );
        await WithTimeout(errorPromise.Promise);

        Assert.Equal(ChatStatus.Error, chat.Status);
        Assert.Equal("partial-reply", chat.Messages[1].Id);
        AssertMessagesEqual(laterMessages, chat.Messages.Skip(2));

        await chat.SendMessageAsync();

        Assert.Null(chat.Error);
        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Equal(4, chat.Messages.Count);
        AssertResumedWeatherReply(chat.Messages[1], "retried-reply");
        AssertMessagesEqual(laterMessages, chat.Messages.Skip(2));
        Assert.Equal("id-1", (string?)server.Calls[0].RequestBodyJson!["messageId"]);
        Assert.Equal("partial-reply", (string?)server.Calls[1].RequestBodyJson!["messageId"]);
    }

    [Fact]
    [UpstreamTest(
        SuitePrefix
            + "should resume the approval that was just answered when a later approval has already been answered",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resume_the_approval_that_was_just_answered_when_a_later_approval_has_already_been_answered()
    {
        var server = new ChatTestServer();
        server.StreamChunks(
            Chunk("""{"type":"start","messageId":"resumed-reply"}"""),
            Chunk(WeatherOutputChunk),
            Chunk("""{"type":"finish","finishReason":"stop"}""")
        );

        UIMessage[] laterMessages =
        [
            UserText("id-2", "What time is it?"),
            Message(
                "id-3",
                UIMessageRole.Assistant,
                new ToolUIPart("clock", "call-2", ToolUIPartState.ApprovalResponded)
                {
                    Input = El("""{"timezone":"UTC"}"""),
                    Approval = new ToolUIApproval("approval-2") { Approved = true },
                }
            ),
            UserText("id-4", "Thanks."),
        ];
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Messages =
                [
                    UserText("id-0", "What is the weather?"),
                    Message("id-1", UIMessageRole.Assistant, WeatherApprovalRequested()),
                    .. laterMessages,
                ],
                Transport = server.Transport(),
            }
        );

        await chat.AddToolApprovalResponseAsync(
            new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
        );
        await chat.SendMessageAsync();

        Assert.Null(chat.Error);
        AssertResumedWeatherReply(chat.Messages[1], "resumed-reply");
        AssertMessagesEqual(laterMessages, chat.Messages.Skip(2));
        Assert.Equal("id-1", (string?)server.Calls[0].RequestBodyJson!["messageId"]);
    }

    [Fact]
    [UpstreamTest(
        SuitePrefix + "should preserve signed approval metadata when recording the response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_signed_approval_metadata_when_recording_the_response()
    {
        var server = new ChatTestServer();
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId("newid"),
                Transport = server.Transport(),
                Messages =
                [
                    UserText("id-0", "What is the weather in Tokyo?"),
                    Message(
                        "id-1",
                        UIMessageRole.Assistant,
                        new StepStartUIPart(),
                        new ToolUIPart("weather", "call-1", ToolUIPartState.ApprovalRequested)
                        {
                            Input = El("""{"city":"Tokyo"}"""),
                            Approval = new ToolUIApproval("approval-1")
                            {
                                IsAutomatic = false,
                                RequestReason = "requires operator review",
                                Signature = "signed-approval-envelope",
                            },
                        }
                    ),
                ],
            }
        );

        await chat.AddToolApprovalResponseAsync(
            new ChatAddToolApprovalResponseOptions
            {
                Id = "approval-1",
                Approved = true,
                Reason = "looks good",
            }
        );

        var part = Assert.IsType<ToolUIPart>(chat.Messages[1].Parts[1]);
        Assert.Equal(ToolUIPartState.ApprovalResponded, part.State);
        Assert.Equal("approval-1", part.Approval!.Id);
        Assert.True(part.Approval.Approved);
        Assert.Equal("requires operator review", part.Approval.RequestReason);
        Assert.Equal("looks good", part.Approval.Reason);
        Assert.False(part.Approval.IsAutomatic);
        Assert.Equal("signed-approval-envelope", part.Approval.Signature);
    }
}
