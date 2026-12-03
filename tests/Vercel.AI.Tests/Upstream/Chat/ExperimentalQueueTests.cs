// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class ExperimentalQueueTests
{
    private const string Prefix = "packages/ai/src/ui/chat.test.ts::Chat > experimental_queue::";

    [Fact]
    [UpstreamTest(
        Prefix + "should send a message right away when nothing is in progress",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_a_message_right_away_when_nothing_is_in_progress()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        Assert.Empty(chat.ExperimentalQueuedMessages);

        queue.Answer(0, "answer one");
        await Done(sent);

        Assert.Equal(["user: first"], queue[0].Messages);
        Assert.Equal(ChatStatus.Ready, chat.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should queue messages sent during a response and send them one at a time in order",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_queue_messages_sent_during_a_response_and_send_them_one_at_a_time_in_order()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");
        await WaitFor(() => chat.Status == ChatStatus.Streaming);

        await Done(chat.SendMessageAsync(Send("second")));
        await Done(chat.SendMessageAsync(Send("third")));

        Assert.Equal(1, queue.Count);
        Assert.Equal(ChatStatus.Streaming, chat.Status);
        Assert.Equal(["second", "third"], QueuedTexts(chat));
        Assert.Equal(["user: first", "assistant: answer one"], Conversation(chat));

        queue.FinishAnswer(0);
        await queue.WaitForRequest(2);
        Assert.Equal(["third"], QueuedTexts(chat));

        queue.Answer(1, "answer two");
        await queue.WaitForRequest(3);
        Assert.Empty(chat.ExperimentalQueuedMessages);

        queue.Answer(2, "answer three");
        await Done(sent);
        await WaitFor(() => chat.Status == ChatStatus.Ready);

        Assert.Equal(
            [
                ["user: first"],
                ["user: first", "assistant: answer one", "user: second"],
                [
                    "user: first",
                    "assistant: answer one",
                    "user: second",
                    "assistant: answer two",
                    "user: third",
                ],
            ],
            queue.Requests.Select(request => request.Messages)
        );
        Assert.Equal(
            [
                "user: first",
                "assistant: answer one",
                "user: second",
                "assistant: answer two",
                "user: third",
                "assistant: answer three",
            ],
            Conversation(chat)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send the request options of each queued message with it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_the_request_options_of_each_queued_message_with_it()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");

        await Done(
            chat.SendMessageAsync(
                Send("second"),
                new ChatRequestOptions { Body = new JsonObject { ["mode"] = "fast" } }
            )
        );

        queue.FinishAnswer(0);
        await queue.WaitForRequest(2);
        queue.Answer(1, "answer two");
        await Done(sent);

        Assert.Equal("fast", queue[1].Body?["mode"]?.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not send a removed message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_a_removed_message()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");

        await Done(chat.SendMessageAsync(Send("second")));
        chat.ExperimentalRemoveQueuedMessage(chat.ExperimentalQueuedMessages[0].Id);
        Assert.Empty(chat.ExperimentalQueuedMessages);

        queue.FinishAnswer(0);
        await Done(sent);
        await WaitFor(() => chat.Status == ChatStatus.Ready);

        Assert.Equal(1, queue.Count);
        Assert.Equal(["user: first", "assistant: answer one"], Conversation(chat));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pause the queue on stop and resume it in order with the next message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pause_the_queue_on_stop_and_resume_it_in_order_with_the_next_message()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        _ = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");
        await WaitFor(() => chat.Status == ChatStatus.Streaming);

        await Done(chat.SendMessageAsync(Send("second")));
        await Done(chat.StopAsync());

        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Equal(1, queue.Count);
        Assert.Equal(["second"], QueuedTexts(chat));

        var resumed = chat.SendMessageAsync(Send("third"));
        await queue.WaitForRequest(2);
        Assert.Equal("user: second", queue[1].Messages[^1]);
        Assert.Equal(["third"], QueuedTexts(chat));

        queue.Answer(1, "answer two");
        await queue.WaitForRequest(3);
        queue.Answer(2, "answer three");
        await Done(resumed);

        Assert.Equal("user: third", queue[2].Messages[^1]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pause the queue when a response fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pause_the_queue_when_a_response_fails()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");

        await Done(chat.SendMessageAsync(Send("second")));
        queue[0].Controller.Error(new Exception("boom"));
        await Done(sent);

        Assert.Equal(ChatStatus.Error, chat.Status);
        Assert.Equal(1, queue.Count);
        Assert.Equal(["second"], QueuedTexts(chat));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stop the response and send a queued message now",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stop_the_response_and_send_a_queued_message_now()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        _ = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");
        await WaitFor(() => chat.Status == ChatStatus.Streaming);

        await Done(chat.SendMessageAsync(Send("second")));
        await Done(chat.SendMessageAsync(Send("third")));

        var sentNow = chat.ExperimentalSendQueuedMessageNowAsync(
            chat.ExperimentalQueuedMessages[1].Id
        );
        await queue.WaitForRequest(2);
        Assert.Equal("user: third", queue[1].Messages[^1]);
        Assert.Equal(["second"], QueuedTexts(chat));

        queue.Answer(1, "answer three");
        await queue.WaitForRequest(3);
        queue.Answer(2, "answer two");
        await Done(sentNow);

        Assert.Equal("user: second", queue[2].Messages[^1]);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should wait for a tool approval and send queued messages after the approved request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_wait_for_a_tool_approval_and_send_queued_messages_after_the_approved_request()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport, sendAutomaticallyWhen: messages =>
            Task.FromResult(
                UIMessageCompletion.LastAssistantMessageIsCompleteWithApprovalResponses(messages)
            )
        );

        var sent = chat.SendMessageAsync(Send("delete the file"));
        await queue.WaitForRequest(1);
        var controller = queue[0].Controller;
        controller.Enqueue(Chunk("""{"type":"start"}"""));
        controller.Enqueue(Chunk("""{"type":"start-step"}"""));
        controller.Enqueue(
            Chunk(
                """{"type":"tool-input-available","toolCallId":"call-1","toolName":"deleteFile","input":{"path":"a.txt"}}"""
            )
        );
        controller.Enqueue(
            Chunk(
                """{"type":"tool-approval-request","approvalId":"approval-1","toolCallId":"call-1"}"""
            )
        );
        controller.Enqueue(Chunk("""{"type":"finish-step"}"""));
        controller.Enqueue(Chunk("""{"type":"finish"}"""));
        controller.Close();
        await Done(sent);

        await Done(chat.SendMessageAsync(Send("then list the files")));
        Assert.Equal(1, queue.Count);
        Assert.Equal(["then list the files"], QueuedTexts(chat));

        var approved = chat.AddToolApprovalResponseAsync(
            new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
        );
        await queue.WaitForRequest(2);
        Assert.Equal("assistant: ", queue[1].Messages[^1]);

        queue[1]
            .Controller.Enqueue(
                Chunk(
                    """{"type":"tool-output-available","toolCallId":"call-1","output":"deleted"}"""
                )
            );
        queue.Answer(1, "deleted");
        await queue.WaitForRequest(3);
        Assert.Equal("user: then list the files", queue[2].Messages[^1]);

        queue.Answer(2, "no files left");
        await Done(approved);
        await WaitFor(() => chat.Status == ChatStatus.Ready);
        Assert.Empty(chat.ExperimentalQueuedMessages);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should wait for a client tool result and send queued messages after the tool result request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_wait_for_a_client_tool_result_and_send_queued_messages_after_the_tool_result_request()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport, sendAutomaticallyWhen: messages =>
            Task.FromResult(
                UIMessageCompletion.LastAssistantMessageIsCompleteWithToolCalls(messages)
            )
        );

        var sent = chat.SendMessageAsync(Send("where am i"));
        await queue.WaitForRequest(1);
        StreamGetLocationToolCall(queue[0].Controller);
        await Done(sent);

        await Done(chat.SendMessageAsync(Send("and the weather there")));
        Assert.Equal(1, queue.Count);

        _ = chat.AddToolOutputAsync(GetLocationOutput());
        await queue.WaitForRequest(2);
        Assert.Equal("assistant: ", queue[1].Messages[^1]);

        queue.Answer(1, "you are in Paris");
        await queue.WaitForRequest(3);
        Assert.Equal("user: and the weather there", queue[2].Messages[^1]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should queue a message sent right after another one while idle",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_queue_a_message_sent_right_after_another_one_while_idle()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var first = chat.SendMessageAsync(Send("first"));
        var second = chat.SendMessageAsync(Send("second"));
        await queue.WaitForRequest(1);
        await Done(second);

        Assert.Equal(1, queue.Count);
        Assert.Equal(["second"], QueuedTexts(chat));

        queue.Answer(0, "answer one");
        await queue.WaitForRequest(2);
        queue.Answer(1, "answer two");
        await Done(first);

        Assert.Equal("user: second", queue[1].Messages[^1]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should resume the queue after a stop during a partial tool call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resume_the_queue_after_a_stop_during_a_partial_tool_call()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        _ = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        var controller = queue[0].Controller;
        controller.Enqueue(Chunk("""{"type":"start"}"""));
        controller.Enqueue(Chunk("""{"type":"start-step"}"""));
        controller.Enqueue(
            Chunk("""{"type":"tool-input-start","toolCallId":"call-1","toolName":"weather"}""")
        );
        await WaitFor(() => chat.Status == ChatStatus.Streaming);

        await Done(chat.SendMessageAsync(Send("second")));
        await Done(chat.StopAsync());
        Assert.Equal(["second"], QueuedTexts(chat));

        var resumed = chat.SendMessageAsync(Send("third"));
        await queue.WaitForRequest(2);
        Assert.Equal("user: second", queue[1].Messages[^1]);

        queue.Answer(1, "answer two");
        await queue.WaitForRequest(3);
        queue.Answer(2, "answer three");
        await Done(resumed);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should still wait for a tool approval after an earlier stop",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_still_wait_for_a_tool_approval_after_an_earlier_stop()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        _ = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");
        await Done(chat.StopAsync());

        var sent = chat.SendMessageAsync(Send("delete the file"));
        await queue.WaitForRequest(2);
        var controller = queue[1].Controller;
        controller.Enqueue(Chunk("""{"type":"start"}"""));
        controller.Enqueue(Chunk("""{"type":"start-step"}"""));
        controller.Enqueue(
            Chunk(
                """{"type":"tool-input-available","toolCallId":"call-1","toolName":"deleteFile","input":{"path":"a.txt"}}"""
            )
        );
        controller.Enqueue(
            Chunk(
                """{"type":"tool-approval-request","approvalId":"approval-1","toolCallId":"call-1"}"""
            )
        );
        controller.Enqueue(Chunk("""{"type":"finish-step"}"""));
        controller.Enqueue(Chunk("""{"type":"finish"}"""));
        controller.Close();
        await Done(sent);

        await Done(chat.SendMessageAsync(Send("then list the files")));

        Assert.Equal(2, queue.Count);
        Assert.Equal(["then list the files"], QueuedTexts(chat));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should resume the queue with the next message after a stop while waiting for a tool approval",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resume_the_queue_with_the_next_message_after_a_stop_while_waiting_for_a_tool_approval()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("delete the file"));
        await queue.WaitForRequest(1);
        var controller = queue[0].Controller;
        controller.Enqueue(Chunk("""{"type":"start"}"""));
        controller.Enqueue(Chunk("""{"type":"start-step"}"""));
        controller.Enqueue(
            Chunk(
                """{"type":"tool-input-available","toolCallId":"call-1","toolName":"deleteFile","input":{"path":"a.txt"}}"""
            )
        );
        controller.Enqueue(
            Chunk(
                """{"type":"tool-approval-request","approvalId":"approval-1","toolCallId":"call-1"}"""
            )
        );
        controller.Enqueue(Chunk("""{"type":"finish-step"}"""));
        controller.Enqueue(Chunk("""{"type":"finish"}"""));
        controller.Close();
        await Done(sent);

        await Done(chat.SendMessageAsync(Send("never mind, list the files")));
        Assert.Equal(1, queue.Count);

        await Done(chat.StopAsync());

        var resumed = chat.SendMessageAsync(Send("and count them"));
        await queue.WaitForRequest(2);
        Assert.Equal("user: never mind, list the files", queue[1].Messages[^1]);

        queue.Answer(1, "a.txt");
        await queue.WaitForRequest(3);
        Assert.Equal("user: and count them", queue[2].Messages[^1]);
        queue.Answer(2, "one file");
        await Done(resumed);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should not send queued messages when the chat is stopped during an async sendAutomaticallyWhen",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_queued_messages_when_the_chat_is_stopped_during_an_async_sendAutomaticallyWhen()
    {
        var queue = new QueueTransport();
        var decision = new ResolvablePromise<bool>();
        var decisionRequested = false;
        var chat = CreateQueueChat(queue.Transport, sendAutomaticallyWhen: _ =>
        {
            Volatile.Write(ref decisionRequested, true);
            return decision.Promise;
        });

        var sent = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");
        await Done(chat.SendMessageAsync(Send("second")));

        queue.FinishAnswer(0);
        await WaitFor(() => Volatile.Read(ref decisionRequested));

        await Done(chat.StopAsync());
        decision.Resolve(false);
        await Done(sent);

        Assert.Equal(1, queue.Count);
        Assert.Equal(["second"], QueuedTexts(chat));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should keep the queue paused after a stop when a response finishes that the user did not start",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_keep_the_queue_paused_after_a_stop_when_a_response_finishes_that_the_user_did_not_start()
    {
        var reconnects = new Counter();
        var queue = new QueueTransport(reconnectToStream: _ =>
        {
            if (reconnects.Next() + 1 > 1)
            {
                return Task.FromResult<IAsyncEnumerable<JsonObject>?>(null);
            }

            var stream = new ControlledChunkStream();
            stream.Enqueue(Chunk("""{"type":"start"}"""));
            stream.Enqueue(Chunk("""{"type":"finish"}"""));
            stream.Close();
            return Task.FromResult<IAsyncEnumerable<JsonObject>?>(stream);
        });
        var chat = CreateQueueChat(queue.Transport);

        _ = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");
        await WaitFor(() => chat.Status == ChatStatus.Streaming);
        await Done(chat.SendMessageAsync(Send("second")));
        await Done(chat.StopAsync());

        await Done(chat.ResumeStreamAsync());

        Assert.Equal(1, reconnects.Value);
        Assert.Equal(1, queue.Count);
        Assert.Equal(["second"], QueuedTexts(chat));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stop the response and clear the queue when a message is edited",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stop_the_response_and_clear_the_queue_when_a_message_is_edited()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        _ = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");
        await WaitFor(() => chat.Status == ChatStatus.Streaming);
        await Done(chat.SendMessageAsync(Send("second")));

        var edited = chat.SendMessageAsync(
            new SendMessageInput { Text = "first edited", MessageId = chat.Messages[0].Id }
        );
        await queue.WaitForRequest(2);
        Assert.Empty(chat.ExperimentalQueuedMessages);

        queue.Answer(1, "answer edited");
        await Done(edited);

        Assert.Equal(["user: first edited"], queue[1].Messages);
        Assert.Equal(2, queue.Count);
        Assert.Equal(["user: first edited", "assistant: answer edited"], Conversation(chat));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stop the response and clear the queue on regenerate",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stop_the_response_and_clear_the_queue_on_regenerate()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        _ = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");
        await WaitFor(() => chat.Status == ChatStatus.Streaming);
        await Done(chat.SendMessageAsync(Send("second")));

        var regenerated = chat.RegenerateAsync();
        await queue.WaitForRequest(2);
        Assert.Empty(chat.ExperimentalQueuedMessages);

        queue.Answer(1, "answer again");
        await Done(regenerated);

        Assert.Equal(["user: first"], queue[1].Messages);
        Assert.Equal(2, queue.Count);
        Assert.Equal(["user: first", "assistant: answer again"], Conversation(chat));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send a message queued during a regenerate after a stop",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_a_message_queued_during_a_regenerate_after_a_stop()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        _ = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");
        await WaitFor(() => chat.Status == ChatStatus.Streaming);
        await Done(chat.StopAsync());

        var regenerated = chat.RegenerateAsync();
        await queue.WaitForRequest(2);
        queue.StartAnswer(1, "answer again");
        await WaitFor(() => chat.Status == ChatStatus.Streaming);
        await Done(chat.SendMessageAsync(Send("second")));

        queue[1].Controller.Enqueue(Chunk("""{"type":"text-end","id":"text-1"}"""));
        queue[1].Controller.Enqueue(Chunk("""{"type":"finish-step"}"""));
        queue[1].Controller.Enqueue(Chunk("""{"type":"finish","finishReason":"stop"}"""));
        queue[1].Controller.Close();
        await queue.WaitForRequest(3);

        Assert.Equal("user: second", queue[2].Messages[^1]);
        queue.Answer(2, "answer two");
        await Done(regenerated);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send queued messages after a client tool result without sendAutomaticallyWhen",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_queued_messages_after_a_client_tool_result_without_sendAutomaticallyWhen()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("where am i"));
        await queue.WaitForRequest(1);
        StreamGetLocationToolCall(queue[0].Controller);
        await Done(sent);

        await Done(chat.SendMessageAsync(Send("and the weather there")));
        Assert.Equal(1, queue.Count);

        await Done(chat.AddToolOutputAsync(GetLocationOutput()));
        await queue.WaitForRequest(2);

        Assert.Equal("user: and the weather there", queue[1].Messages[^1]);
        Assert.Contains(chat.Messages[1].Parts, part =>
            part is ToolUIPart { State: ToolUIPartState.OutputAvailable, Output: { } output }
            && output.ValueKind == JsonValueKind.String
            && output.GetString() == "Paris"
        );
        queue.Answer(1, "sunny");
        await WaitFor(() => chat.Status == ChatStatus.Ready);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send the request options of the message that sends a responded tool approval",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_the_request_options_of_the_message_that_sends_a_responded_tool_approval()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("delete it"));
        await queue.WaitForRequest(1);
        StreamApprovalRequest(queue[0].Controller);
        await Done(sent);
        await Done(
            chat.AddToolApprovalResponseAsync(
                new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
            )
        );

        _ = chat.SendMessageAsync(Send("second"), TenantOptions());
        await queue.WaitForRequest(2);

        Assert.Equal(["user: delete it", "assistant: "], queue[1].Messages);
        Assert.Equal("t1", queue[1].Body?["tenant"]?.GetValue<string>());
        Assert.Equal("t1", queue[1].Headers?["x-tenant"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send the request options of a queued message sent now with a responded tool approval",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_the_request_options_of_a_queued_message_sent_now_with_a_responded_tool_approval()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("delete it"));
        await queue.WaitForRequest(1);
        StreamApprovalRequest(queue[0].Controller);
        await Done(sent);

        await Done(chat.SendMessageAsync(Send("second"), TenantOptions()));
        await Done(
            chat.AddToolApprovalResponseAsync(
                new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
            )
        );

        _ = chat.ExperimentalSendQueuedMessageNowAsync(chat.ExperimentalQueuedMessages[0].Id);
        await queue.WaitForRequest(2);

        Assert.Equal(["user: delete it", "assistant: "], queue[1].Messages);
        Assert.Equal("t1", queue[1].Body?["tenant"]?.GetValue<string>());
        Assert.Equal("t1", queue[1].Headers?["x-tenant"]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        Prefix + "should queue a message sent while sendAutomaticallyWhen decides (%s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_queue_a_message_sent_while_sendAutomaticallyWhen_decides(
        bool sendAutomatically
    )
    {
        var queue = new QueueTransport();
        var decision = new ResolvablePromise<bool>();
        var decisions = new Counter();
        var chat = CreateQueueChat(queue.Transport, sendAutomaticallyWhen: _ =>
            decisions.Next() == 0 ? decision.Promise : Task.FromResult(false)
        );

        var sent = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.Answer(0, "answer one");
        await WaitFor(() => decisions.Value == 1);

        _ = chat.SendMessageAsync(Send("second"));
        await WaitFor(() => QueuedTexts(chat).SequenceEqual(["second"]));
        Assert.Equal(1, queue.Count);

        decision.Resolve(sendAutomatically);
        await queue.WaitForRequest(2);

        if (sendAutomatically)
        {
            Assert.Equal("assistant: answer one", queue[1].Messages[^1]);
            queue.Answer(1, "continued");
            await queue.WaitForRequest(3);
            Assert.Equal("user: second", queue[2].Messages[^1]);
            queue.Answer(2, "answer two");
        }
        else
        {
            Assert.Equal("user: second", queue[1].Messages[^1]);
            queue.Answer(1, "answer two");
        }

        await Done(sent);
        await WaitFor(() => chat.Status == ChatStatus.Ready);
    }

    [Theory]
    [InlineData("stop")]
    [InlineData("dispose")]
    [UpstreamTest(
        Prefix + "should cancel a pending send-now operation on a later %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_cancel_a_pending_send_now_operation_on_a_later(string cancel)
    {
        var callbackStarted = new ResolvablePromise<bool>();
        var callbackCanFinish = new ResolvablePromise<bool>();
        var sendMessages = new Counter();
        var transport = new FuncChatTransport
        {
            SendMessages = _ =>
            {
                sendMessages.Next();
                return Task.FromResult(
                    Chunks(
                        Chunk("""{"type":"start"}"""),
                        Chunk("""{"type":"start-step"}"""),
                        Chunk(
                            """{"type":"tool-input-available","toolCallId":"call-1","toolName":"getLocation","input":{}}"""
                        ),
                        Chunk("""{"type":"finish-step"}"""),
                        Chunk("""{"type":"finish"}""")
                    )
                );
            },
        };
        var chat = CreateQueueChat(transport, onToolCall: async _ =>
        {
            callbackStarted.Resolve(true);
            await callbackCanFinish.Promise;
        });

        var sent = chat.SendMessageAsync(Send("first"));
        await Done(callbackStarted.Promise);
        await Done(chat.SendMessageAsync(Send("second")));
        var queuedId = chat.ExperimentalQueuedMessages[0].Id;
        var sendingNow = chat.ExperimentalSendQueuedMessageNowAsync(queuedId);
        var cancelled = cancel == "stop" ? chat.StopAsync() : chat.DisposeAsync();

        callbackCanFinish.Resolve(true);
        await Done(Task.WhenAll(sent, sendingNow, cancelled));

        Assert.Equal(1, sendMessages.Value);
        Assert.Equal(["second"], QueuedTexts(chat));
        Assert.Equal(["user: first", "assistant: "], Conversation(chat));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send a queued message now while sendAutomaticallyWhen decides",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_a_queued_message_now_while_sendAutomaticallyWhen_decides()
    {
        var queue = new QueueTransport();
        var decision = new ResolvablePromise<bool>();
        var decisions = new Counter();
        var chat = CreateQueueChat(queue.Transport, sendAutomaticallyWhen: _ =>
            decisions.Next() == 0 ? decision.Promise : Task.FromResult(false)
        );

        _ = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.Answer(0, "answer one");
        await WaitFor(() => decisions.Value == 1);
        _ = chat.SendMessageAsync(Send("second"));
        await WaitFor(() => chat.ExperimentalQueuedMessages.Count == 1);

        _ = chat.ExperimentalSendQueuedMessageNowAsync(chat.ExperimentalQueuedMessages[0].Id);
        await queue.WaitForRequest(2);
        Assert.Equal("user: second", queue[1].Messages[^1]);

        decision.Resolve(true);
        queue.Answer(1, "answer two");
        await WaitFor(() => chat.Status == ChatStatus.Ready);
        await Settle();
        Assert.Equal(2, queue.Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Prefix
            + "should send an answered tool approval and the queued message after a pending sendAutomaticallyWhen decides %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_an_answered_tool_approval_and_the_queued_message_after_a_pending_sendAutomaticallyWhen_decides(
        bool sendAutomatically
    )
    {
        var queue = new QueueTransport();
        var decision = new ResolvablePromise<bool>();
        var decisions = new Counter();
        var chat = CreateQueueChat(queue.Transport, sendAutomaticallyWhen: _ =>
            decisions.Next() == 1 ? decision.Promise : Task.FromResult(false)
        );

        var sent = chat.SendMessageAsync(Send("delete it"));
        await queue.WaitForRequest(1);
        StreamApprovalRequest(queue[0].Controller);
        await Done(sent);

        _ = chat.AddToolApprovalResponseAsync(
            new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
        );
        await WaitFor(() => decisions.Value == 2);
        _ = chat.SendMessageAsync(Send("second"), TenantOptions());
        await WaitFor(() => chat.ExperimentalQueuedMessages.Count == 1);

        decision.Resolve(sendAutomatically);
        await queue.WaitForRequest(2);
        Assert.Equal(["user: delete it", "assistant: "], queue[1].Messages);
        if (!sendAutomatically)
        {
            Assert.Equal("t1", queue[1].Body?["tenant"]?.GetValue<string>());
        }

        queue[1].Controller.Enqueue(Chunk("""{"type":"start"}"""));
        queue[1]
            .Controller.Enqueue(
                Chunk(
                    """{"type":"tool-output-available","toolCallId":"call-1","output":"deleted"}"""
                )
            );
        queue[1].Controller.Enqueue(Chunk("""{"type":"finish"}"""));
        queue[1].Controller.Close();
        await queue.WaitForRequest(3);
        Assert.Equal("user: second", queue[2].Messages[^1]);
        queue.Answer(2, "answer two");
        await WaitFor(() => chat.Status == ChatStatus.Ready);
        Assert.Equal(3, queue.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should not send an answered tool approval after a stop while sendAutomaticallyWhen decides",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_an_answered_tool_approval_after_a_stop_while_sendAutomaticallyWhen_decides()
    {
        var queue = new QueueTransport();
        var decision = new ResolvablePromise<bool>();
        var decisions = new Counter();
        var chat = CreateQueueChat(queue.Transport, sendAutomaticallyWhen: _ =>
            decisions.Next() == 1 ? decision.Promise : Task.FromResult(false)
        );

        var sent = chat.SendMessageAsync(Send("delete it"));
        await queue.WaitForRequest(1);
        StreamApprovalRequest(queue[0].Controller);
        await Done(sent);

        _ = chat.AddToolApprovalResponseAsync(
            new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
        );
        await WaitFor(() => decisions.Value == 2);
        _ = chat.SendMessageAsync(Send("second"));
        await WaitFor(() => chat.ExperimentalQueuedMessages.Count == 1);
        var stopped = chat.StopAsync();
        decision.Resolve(false);
        await Done(stopped);
        await Settle();

        Assert.Equal(1, queue.Count);
        Assert.Equal(["second"], QueuedTexts(chat));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send a responded tool approval before the queued messages when the user sends again",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_a_responded_tool_approval_before_the_queued_messages_when_the_user_sends_again()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("delete it"));
        await queue.WaitForRequest(1);
        var controller = queue[0].Controller;
        controller.Enqueue(Chunk("""{"type":"start"}"""));
        controller.Enqueue(Chunk("""{"type":"start-step"}"""));
        controller.Enqueue(
            Chunk(
                """{"type":"tool-input-available","toolCallId":"call-1","toolName":"deleteFile","input":{}}"""
            )
        );
        controller.Enqueue(
            Chunk(
                """{"type":"tool-approval-request","approvalId":"approval-1","toolCallId":"call-1"}"""
            )
        );
        controller.Enqueue(Chunk("""{"type":"finish-step"}"""));
        controller.Enqueue(Chunk("""{"type":"finish"}"""));
        controller.Close();
        await Done(sent);

        await Done(chat.SendMessageAsync(Send("second")));
        await Done(
            chat.AddToolApprovalResponseAsync(
                new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
            )
        );
        Assert.Equal(1, queue.Count);

        _ = chat.SendMessageAsync(Send("third"));
        await queue.WaitForRequest(2);
        Assert.Equal(["user: delete it", "assistant: "], queue[1].Messages);

        queue[1].Controller.Enqueue(Chunk("""{"type":"start"}"""));
        queue[1].Controller.Enqueue(Chunk("""{"type":"start-step"}"""));
        queue[1]
            .Controller.Enqueue(
                Chunk(
                    """{"type":"tool-output-available","toolCallId":"call-1","output":"deleted"}"""
                )
            );
        queue[1].Controller.Enqueue(Chunk("""{"type":"finish-step"}"""));
        queue[1].Controller.Enqueue(Chunk("""{"type":"finish"}"""));
        queue[1].Controller.Close();
        await queue.WaitForRequest(3);
        Assert.Equal("user: second", queue[2].Messages[^1]);

        queue.Answer(2, "answer two");
        await queue.WaitForRequest(4);
        Assert.Equal("user: third", queue[3].Messages[^1]);
        queue.Answer(3, "answer three");
        await WaitFor(() => chat.Status == ChatStatus.Ready);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send a responded tool approval before a queued message that is sent now",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_a_responded_tool_approval_before_a_queued_message_that_is_sent_now()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("delete it"));
        await queue.WaitForRequest(1);
        var controller = queue[0].Controller;
        controller.Enqueue(Chunk("""{"type":"start"}"""));
        controller.Enqueue(Chunk("""{"type":"start-step"}"""));
        controller.Enqueue(
            Chunk(
                """{"type":"tool-input-available","toolCallId":"call-1","toolName":"deleteFile","input":{}}"""
            )
        );
        controller.Enqueue(
            Chunk(
                """{"type":"tool-approval-request","approvalId":"approval-1","toolCallId":"call-1"}"""
            )
        );
        controller.Enqueue(Chunk("""{"type":"finish-step"}"""));
        controller.Enqueue(Chunk("""{"type":"finish"}"""));
        controller.Close();
        await Done(sent);

        await Done(chat.SendMessageAsync(Send("second")));
        await Done(
            chat.AddToolApprovalResponseAsync(
                new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
            )
        );

        _ = chat.ExperimentalSendQueuedMessageNowAsync(chat.ExperimentalQueuedMessages[0].Id);
        await queue.WaitForRequest(2);
        Assert.Equal(["user: delete it", "assistant: "], queue[1].Messages);

        queue[1].Controller.Enqueue(Chunk("""{"type":"start"}"""));
        queue[1]
            .Controller.Enqueue(
                Chunk(
                    """{"type":"tool-output-available","toolCallId":"call-1","output":"deleted"}"""
                )
            );
        queue[1].Controller.Enqueue(Chunk("""{"type":"finish"}"""));
        queue[1].Controller.Close();
        await queue.WaitForRequest(3);
        Assert.Equal("user: second", queue[2].Messages[^1]);
        queue.Answer(2, "answer two");
        await WaitFor(() => chat.Status == ChatStatus.Ready);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pause the queue when a response is interrupted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pause_the_queue_when_a_response_is_interrupted()
    {
        var queue = new QueueTransport(reconnectToStream: _ =>
        {
            var stream = new ControlledChunkStream();
            stream.Enqueue(Chunk("""{"type":"start"}"""));
            stream.Enqueue(Chunk("""{"type":"finish"}"""));
            stream.Close();
            return Task.FromResult<IAsyncEnumerable<JsonObject>?>(stream);
        });
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "partial");
        await WaitFor(() => chat.Status == ChatStatus.Streaming);
        await Done(chat.SendMessageAsync(Send("second")));

        var controller = queue[0].Controller;
        controller.Enqueue(Chunk("""{"type":"text-end","id":"text-0"}"""));
        controller.Enqueue(Chunk("""{"type":"finish-step"}"""));
        controller.Enqueue(Chunk("""{"type":"finish","finishReason":"interrupted"}"""));
        controller.Close();
        await Done(sent);

        await Done(chat.ResumeStreamAsync());
        Assert.Equal(1, queue.Count);
        Assert.Equal(["second"], QueuedTexts(chat));

        _ = chat.SendMessageAsync(Send("third"));
        await queue.WaitForRequest(2);
        Assert.Equal("user: second", queue[1].Messages[^1]);
        queue.Answer(1, "answer two");
        await queue.WaitForRequest(3);
        Assert.Equal("user: third", queue[2].Messages[^1]);
        queue.Answer(2, "answer three");
        await WaitFor(() => chat.Status == ChatStatus.Ready);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not send queued messages when a tool result arrives after a stop",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_queued_messages_when_a_tool_result_arrives_after_a_stop()
    {
        var queue = new QueueTransport();
        var chat = CreateQueueChat(queue.Transport);

        var sent = chat.SendMessageAsync(Send("where am i"));
        await queue.WaitForRequest(1);
        StreamGetLocationToolCall(queue[0].Controller);
        await Done(sent);

        await Done(chat.SendMessageAsync(Send("and the weather there")));
        await Done(chat.StopAsync());
        await Done(chat.AddToolOutputAsync(GetLocationOutput()));
        await Settle();

        Assert.Equal(1, queue.Count);
        Assert.Equal(["and the weather there"], QueuedTexts(chat));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should not send queued messages when the chat is stopped while a tool result checks sendAutomaticallyWhen",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_queued_messages_when_the_chat_is_stopped_while_a_tool_result_checks_sendAutomaticallyWhen()
    {
        var queue = new QueueTransport();
        TaskCompletionSource<bool>? sendAutomatically = null;
        var chat = CreateQueueChat(queue.Transport, sendAutomaticallyWhen: _ =>
        {
            var source = new TaskCompletionSource<bool>(
                TaskCreationOptions.RunContinuationsAsynchronously
            );
            Volatile.Write(ref sendAutomatically, source);
            return source.Task;
        });

        var sent = chat.SendMessageAsync(Send("where am i"));
        await queue.WaitForRequest(1);
        StreamGetLocationToolCall(queue[0].Controller);
        await WaitFor(() => Volatile.Read(ref sendAutomatically) != null);
        Volatile.Read(ref sendAutomatically)!.TrySetResult(false);
        await Done(sent);
        Volatile.Write(ref sendAutomatically, null);

        await Done(chat.SendMessageAsync(Send("and the weather there")));
        _ = chat.AddToolOutputAsync(GetLocationOutput());
        await WaitFor(() => Volatile.Read(ref sendAutomatically) != null);

        var stopped = chat.StopAsync();
        Volatile.Read(ref sendAutomatically)!.TrySetResult(false);
        await Done(stopped);
        await Settle();

        Assert.Equal(1, queue.Count);
        Assert.Equal(["and the weather there"], QueuedTexts(chat));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send right away while a response is in progress when the queue is disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_right_away_while_a_response_is_in_progress_when_the_queue_is_disabled()
    {
        var queue = new QueueTransport();
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = queue.Transport,
            }
        );

        _ = chat.SendMessageAsync(Send("first"));
        await queue.WaitForRequest(1);
        queue.StartAnswer(0, "answer one");

        _ = chat.SendMessageAsync(Send("second"));
        await queue.WaitForRequest(2);

        Assert.Empty(chat.ExperimentalQueuedMessages);
    }

    private static SendMessageInput Send(string text) => new() { Text = text };

    private static ChatRequestOptions TenantOptions() =>
        new()
        {
            Headers = new Dictionary<string, string> { ["x-tenant"] = "t1" },
            Body = new JsonObject { ["tenant"] = "t1" },
        };

    private static ChatAddToolOutputOptions GetLocationOutput() =>
        new()
        {
            Tool = "getLocation",
            ToolCallId = "call-1",
            Output = JsonSerializer.SerializeToElement("Paris"),
        };

    private static JsonObject Chunk(string json) => Json(json);

    /// <summary>Maps <c>createQueueChat</c>.</summary>
    private static TestChat CreateQueueChat(
        IChatTransport transport,
        Func<IReadOnlyList<UIMessage>, Task<bool>>? sendAutomaticallyWhen = null,
        Func<JsonObject, Task>? onToolCall = null
    ) =>
        new(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = transport,
                ExperimentalQueue = true,
                SendAutomaticallyWhen = sendAutomaticallyWhen,
                OnToolCall = onToolCall,
            }
        );

    private static string Line(UIMessage message) =>
        message.Role.ToString().ToLowerInvariant() + ": " + GetMessageText(message);

    /// <summary>Maps <c>conversation</c>.</summary>
    private static List<string> Conversation(TestChat chat) => [.. chat.Messages.Select(Line)];

    private static List<string> QueuedTexts(TestChat chat) =>
        [.. chat.ExperimentalQueuedMessages.Select(GetMessageText)];

    private static Task Done(Task task) => WithTimeout(task);

    private static Task<T> Done<T>(Task<T> task) => WithTimeout(task);

    /// <summary>Gives a wrong send the chance to happen before a test asserts that it did not.</summary>
    private static Task Settle() => Task.Delay(50);

    /// <summary>Maps <c>vi.waitFor</c>.</summary>
    private static async Task WaitFor(Func<bool> condition, int timeoutMilliseconds = 10000)
    {
        var stopwatch = Stopwatch.StartNew();
        while (!condition())
        {
            if (stopwatch.ElapsedMilliseconds > timeoutMilliseconds)
            {
                Assert.Fail("Timed out waiting for the condition.");
            }

            await Task.Delay(2);
        }
    }

    private static void StreamGetLocationToolCall(ControlledChunkStream controller)
    {
        controller.Enqueue(Chunk("""{"type":"start"}"""));
        controller.Enqueue(Chunk("""{"type":"start-step"}"""));
        controller.Enqueue(
            Chunk(
                """{"type":"tool-input-available","toolCallId":"call-1","toolName":"getLocation","input":{}}"""
            )
        );
        controller.Enqueue(Chunk("""{"type":"finish-step"}"""));
        controller.Enqueue(Chunk("""{"type":"finish"}"""));
        controller.Close();
    }

    /// <summary>Maps <c>streamApprovalRequest</c>.</summary>
    private static void StreamApprovalRequest(ControlledChunkStream controller)
    {
        controller.Enqueue(Chunk("""{"type":"start"}"""));
        controller.Enqueue(Chunk("""{"type":"start-step"}"""));
        controller.Enqueue(
            Chunk(
                """{"type":"tool-input-available","toolCallId":"call-1","toolName":"deleteFile","input":{}}"""
            )
        );
        controller.Enqueue(
            Chunk(
                """{"type":"tool-approval-request","approvalId":"approval-1","toolCallId":"call-1"}"""
            )
        );
        controller.Enqueue(Chunk("""{"type":"finish-step"}"""));
        controller.Enqueue(Chunk("""{"type":"finish"}"""));
        controller.Close();
    }

    private sealed class Counter
    {
        private int _value;

        public int Value => Volatile.Read(ref _value);

        /// <summary>Returns the value before the increment, as <c>counter++</c>.</summary>
        public int Next() => Interlocked.Increment(ref _value) - 1;
    }

    private sealed class QueuedRequest
    {
        public required IReadOnlyList<string> Messages { get; init; }

        public JsonObject? Body { get; init; }

        public IReadOnlyDictionary<string, string>? Headers { get; init; }

        public required ControlledChunkStream Controller { get; init; }
    }

    /// <summary>Maps <c>createQueueTransport</c>.</summary>
    private sealed class QueueTransport
    {
        private readonly object _gate = new();
        private readonly List<QueuedRequest> _requests = [];

        public QueueTransport(
            Func<
                ChatTransportReconnectToStreamOptions,
                Task<IAsyncEnumerable<JsonObject>?>
            >? reconnectToStream = null
        )
        {
            Transport = new FuncChatTransport
            {
                SendMessages = options =>
                {
                    var controller = new ControlledChunkStream();
                    var request = new QueuedRequest
                    {
                        Messages = [.. options.Messages.Select(Line)],
                        Body = options.Body,
                        Headers = options.Headers,
                        Controller = controller,
                    };
                    lock (_gate)
                    {
                        _requests.Add(request);
                    }

                    return Task.FromResult<IAsyncEnumerable<JsonObject>>(controller);
                },
                ReconnectToStream = reconnectToStream,
            };
        }

        public FuncChatTransport Transport { get; }

        public int Count
        {
            get
            {
                lock (_gate)
                {
                    return _requests.Count;
                }
            }
        }

        public IReadOnlyList<QueuedRequest> Requests
        {
            get
            {
                lock (_gate)
                {
                    return [.. _requests];
                }
            }
        }

        public QueuedRequest this[int index]
        {
            get
            {
                lock (_gate)
                {
                    return _requests[index];
                }
            }
        }

        public void StartAnswer(int index, string text)
        {
            var controller = this[index].Controller;
            controller.Enqueue(Chunk("""{"type":"start"}"""));
            controller.Enqueue(Chunk("""{"type":"start-step"}"""));
            controller.Enqueue(Chunk("{\"type\":\"text-start\",\"id\":\"text-" + index + "\"}"));
            controller.Enqueue(
                Chunk(
                    "{\"type\":\"text-delta\",\"id\":\"text-"
                        + index
                        + "\",\"delta\":\""
                        + text
                        + "\"}"
                )
            );
        }

        public void FinishAnswer(int index)
        {
            var controller = this[index].Controller;
            controller.Enqueue(Chunk("{\"type\":\"text-end\",\"id\":\"text-" + index + "\"}"));
            controller.Enqueue(Chunk("""{"type":"finish-step"}"""));
            controller.Enqueue(Chunk("""{"type":"finish","finishReason":"stop"}"""));
            controller.Close();
        }

        public void Answer(int index, string text)
        {
            StartAnswer(index, text);
            FinishAnswer(index);
        }

        public Task WaitForRequest(int count) => WaitFor(() => Count == count);
    }
}
