// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Ui;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class ReplaceMessageTests
{
    private const string Prefix = "packages/ai/src/ui/chat.test.ts::Chat > replace message::";

    private readonly ChatTestServer _server = new();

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
}
