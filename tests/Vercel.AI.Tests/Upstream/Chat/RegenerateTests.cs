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

        Assert.Equal(ChatStatus.Ready, chat.Status);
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

    [Fact]
    [UpstreamTest(
        Prefix
            + "transitions status to submitted synchronously and prevents duplicate requests from status guards",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Transitions_status_to_submitted_synchronously_and_prevents_duplicate_requests_from_status_guards()
    {
        var requests = 0;
        var gate = new TaskCompletionSource();
        var chat = new TestChat(
            new ChatInit
            {
                Id = "chat",
                Messages =
                [
                    new UIMessage(UIMessageRole.User, [new TextUIPart("hi")]) { Id = "u1" },
                ],
                Transport = CountingTransport(() => Interlocked.Increment(ref requests), gate.Task),
            }
        );

        var pending = new List<Task>();
        void AnswerIfReady()
        {
            if (chat.Status == ChatStatus.Ready && chat.LastMessage?.Role == UIMessageRole.User)
            {
                pending.Add(chat.RegenerateAsync(new ChatRegenerateOptions { MessageId = "u1" }));
            }
        }

        try
        {
            AnswerIfReady();
            Assert.Equal(ChatStatus.Submitted, chat.Status);
            AnswerIfReady();
        }
        finally
        {
            gate.SetResult();
        }

        await Task.WhenAll(pending);
        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Equal(1, requests);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "transitions status to submitted synchronously when experimental_queue is enabled and idle",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Transitions_status_to_submitted_synchronously_when_experimental_queue_is_enabled_and_idle()
    {
        var requests = 0;
        var gate = new TaskCompletionSource();
        var chat = new TestChat(
            new ChatInit
            {
                Id = "chat-queued",
                ExperimentalQueue = true,
                Messages =
                [
                    new UIMessage(UIMessageRole.User, [new TextUIPart("hi")]) { Id = "u1" },
                ],
                Transport = CountingTransport(() => Interlocked.Increment(ref requests), gate.Task),
            }
        );

        var regenerated = chat.RegenerateAsync(new ChatRegenerateOptions { MessageId = "u1" });
        try
        {
            Assert.Equal(ChatStatus.Submitted, chat.Status);
        }
        finally
        {
            gate.SetResult();
        }

        await regenerated;
        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Equal(1, requests);
    }

    private static FuncChatTransport CountingTransport(Action onRequest, Task gate) =>
        new()
        {
            SendMessages = _ =>
            {
                onRequest();
                return Task.FromResult<IAsyncEnumerable<JsonObject>>(EmptyChunks(gate));
            },
            ReconnectToStream = _ => Task.FromResult<IAsyncEnumerable<JsonObject>?>(null),
        };

    private static async IAsyncEnumerable<JsonObject> EmptyChunks(Task gate)
    {
        await gate.ConfigureAwait(false);
        yield break;
    }
}
