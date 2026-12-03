// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Chat.ChatPart1Helpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class RegenerateTests
{
    private const string Prefix = "packages/ai/src/ui/chat.test.ts::Chat > regenerate::";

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
            chat.RegenerateAsync(new ChatRegenerateOptions { MessageId = "missing-message" })
        );

        Assert.True(InvalidArgumentError.IsInstance(error));
        var invalidArgument = Assert.IsType<InvalidArgumentError>(error);
        Assert.Equal("AI_InvalidArgumentError", invalidArgument.ErrorName);
        Assert.Equal("messageId", invalidArgument.Parameter);
        Assert.Equal("missing-message", invalidArgument.Value);
        Assert.Equal(
            "Invalid argument for parameter messageId: message missing-message not found",
            invalidArgument.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves a preceding assistant message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_a_preceding_assistant_message()
    {
        _server.StreamChunks(
            Chunk("""{"type":"start"}"""),
            Chunk("""{"type":"text-start","id":"text-1"}"""),
            Chunk("""{"type":"text-delta","id":"text-1","delta":"regenerated target"}"""),
            Chunk("""{"type":"text-end","id":"text-1"}"""),
            Chunk("""{"type":"finish","finishReason":"stop"}""")
        );

        IReadOnlyList<UIMessage> initialMessages =
        [
            new UIMessage(UIMessageRole.User, [new TextUIPart("prompt")]) { Id = "user" },
            new UIMessage(UIMessageRole.Assistant, [new TextUIPart("parent")])
            {
                Id = "assistant-parent",
            },
            new UIMessage(UIMessageRole.Assistant, [new TextUIPart("target")])
            {
                Id = "assistant-target",
            },
        ];
        var expectedRequestMessages = ChatTestHelpers.ToJson(initialMessages.Take(2));
        var expectedAssistantParent = ChatTestHelpers.ToJson(initialMessages[1]);

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = ChatTestHelpers.MockId(),
                Messages = initialMessages,
                Transport = _server.Transport(),
            }
        );

        await chat.RegenerateAsync(new ChatRegenerateOptions { MessageId = "assistant-target" });

        AssertMatchObject(
            new JsonObject
            {
                ["trigger"] = "regenerate-message",
                ["messageId"] = "assistant-target",
                ["messages"] = expectedRequestMessages,
            },
            _server.Calls[0].RequestBodyJson
        );
        AssertMatchObject(
            new JsonArray(
                ChatTestHelpers.ToJson(initialMessages[0]),
                expectedAssistantParent,
                ChatTestHelpers.Json(
                    """
                    {
                      "id": "id-0",
                      "role": "assistant",
                      "parts": [{ "type": "text", "text": "regenerated target" }]
                    }
                    """
                )
            ),
            ChatTestHelpers.ToJson(chat.Messages)
        );
    }
}
