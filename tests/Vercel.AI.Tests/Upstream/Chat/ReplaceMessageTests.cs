// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class ReplaceMessageTests
{
    private const string Prefix = "packages/ai/src/ui/chat.test.ts::Chat > replace message::";

    private readonly ChatTestServer _server = new();

    [Fact]
    [UpstreamTest(
        Prefix
            + "transitions status to submitted synchronously when replacing a message with parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Transitions_status_to_submitted_synchronously_when_replacing_a_message_with_parts()
    {
        var requests = 0;
        var gate = new TaskCompletionSource();
        var chat = new TestChat(
            new ChatInit
            {
                Id = "chat-replace",
                Messages =
                [
                    new UIMessage(UIMessageRole.User, [new TextUIPart("hi")]) { Id = "u1" },
                ],
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                    {
                        Interlocked.Increment(ref requests);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>>(
                            EmptyChunks(gate.Task)
                        );
                    },
                    ReconnectToStream = _ => Task.FromResult<IAsyncEnumerable<JsonObject>?>(null),
                },
            }
        );

        var replaced = chat.SendMessageAsync(
            new SendMessageInput { Parts = [new TextUIPart("updated")], MessageId = "u1" }
        );
        try
        {
            Assert.Equal(ChatStatus.Submitted, chat.Status);
        }
        finally
        {
            gate.SetResult();
        }

        await replaced;
        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Equal(1, requests);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws InvalidArgumentError when the message is not found",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Throws_InvalidArgumentError_when_the_message_is_not_found()
    {
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Messages = [],
                Transport = _server.Transport(),
            }
        );

        var error = await Record.ExceptionAsync(() =>
            chat.SendMessageAsync(
                new SendMessageInput { Text = "updated prompt", MessageId = "missing-message" }
            )
        );

        Assert.True(InvalidArgumentError.IsInstance(error));
        var invalidArgument = Assert.IsType<InvalidArgumentError>(error);
        Assert.Equal("AI_InvalidArgumentError", invalidArgument.ErrorName);
        Assert.Equal("message.messageId", invalidArgument.Parameter);
        Assert.Equal("missing-message", invalidArgument.Value);
        Assert.Equal(
            "Invalid argument for parameter message.messageId: message with id missing-message not found",
            invalidArgument.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws InvalidArgumentError when the message is not a user message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Throws_InvalidArgumentError_when_the_message_is_not_a_user_message()
    {
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Messages =
                [
                    new UIMessage(UIMessageRole.Assistant, [new TextUIPart("response")])
                    {
                        Id = "assistant-message",
                    },
                ],
                Transport = _server.Transport(),
            }
        );

        var error = await Record.ExceptionAsync(() =>
            chat.SendMessageAsync(
                new SendMessageInput { Text = "updated prompt", MessageId = "assistant-message" }
            )
        );

        Assert.True(InvalidArgumentError.IsInstance(error));
        var invalidArgument = Assert.IsType<InvalidArgumentError>(error);
        Assert.Equal("AI_InvalidArgumentError", invalidArgument.ErrorName);
        Assert.Equal("message.messageId", invalidArgument.Parameter);
        Assert.Equal("assistant-message", invalidArgument.Value);
        Assert.Equal(
            "Invalid argument for parameter message.messageId: message with id assistant-message is not a user message",
            invalidArgument.Message
        );
    }

    private static async IAsyncEnumerable<JsonObject> EmptyChunks(Task gate)
    {
        await gate.ConfigureAwait(false);
        yield break;
    }
}
