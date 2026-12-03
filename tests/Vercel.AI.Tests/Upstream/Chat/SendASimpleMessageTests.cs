// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.ChatPart1Helpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class SendASimpleMessageTests : IAsyncLifetime
{
    private const string Prefix = "packages/ai/src/ui/chat.test.ts::Chat > send a simple message::";

    private const string UserMessage =
        """{"id":"id-0","parts":[{"text":"Hello, world!","type":"text"}],"role":"user"}""";

    private readonly ChatTestServer _server = new();
    private TestChat _chat = null!;
    private ChatOnFinishOptions? _letOnFinishArgs;
    private Task _sendTask = Task.CompletedTask;

    public async Task InitializeAsync()
    {
        _server.StreamChunks(
            Chunk("""{"type":"start"}"""),
            Chunk("""{"type":"start-step"}"""),
            Chunk("""{"type":"text-start","id":"text-1"}"""),
            Chunk("""{"type":"text-delta","id":"text-1","delta":"Hello"}"""),
            Chunk("""{"type":"text-delta","id":"text-1","delta":","}"""),
            Chunk("""{"type":"text-delta","id":"text-1","delta":" world"}"""),
            Chunk("""{"type":"text-delta","id":"text-1","delta":"."}"""),
            Chunk("""{"type":"text-end","id":"text-1"}"""),
            Chunk("""{"type":"finish-step"}"""),
            Chunk("""{"type":"finish","finishReason":"stop"}""")
        );

        var finishPromise = new ResolvablePromise<bool>();
        _letOnFinishArgs = null;

        _chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = ChatTestHelpers.MockId(),
                Transport = _server.Transport(),
                OnFinish = args =>
                {
                    _letOnFinishArgs = args;
                    finishPromise.Resolve(true);
                },
            }
        );

        _sendTask = _chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });

        await ChatTestHelpers.WithTimeout(finishPromise.Promise);
    }

    public async Task DisposeAsync() => await _sendTask;

    private static string AssistantMessage(string text, string state) =>
        """{"id":"id-1","parts":[{"type":"step-start"},"""
        + $$"""{"state":"{{state}}","text":"{{text}}","type":"text"}],"role":"assistant"}""";

    [Fact]
    [UpstreamTest(
        Prefix + "should call onFinish with message and messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_call_onFinish_with_message_and_messages()
    {
        var args = Assert.IsType<ChatOnFinishOptions>(_letOnFinishArgs);

        Assert.Equal("stop", args.FinishReason);
        Assert.False(args.IsAbort);
        Assert.False(args.IsDisconnect);
        Assert.False(args.IsError);
        ChatTestHelpers.AssertJson(
            AssistantMessage("Hello, world.", "done"),
            ChatTestHelpers.ToJson(args.Message)
        );
        ChatTestHelpers.AssertJson(
            "[" + UserMessage + "," + AssistantMessage("Hello, world.", "done") + "]",
            ChatTestHelpers.ToJson(args.Messages)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send the messages to the API",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_the_messages_to_the_API()
    {
        ChatTestHelpers.AssertJson(
            """
            {
              "id": "123",
              "messages": [
                {
                  "id": "id-0",
                  "parts": [{ "text": "Hello, world!", "type": "text" }],
                  "role": "user"
                }
              ],
              "trigger": "submit-message"
            }
            """,
            _server.Calls[0].RequestBodyJson
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return the correct final messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_return_the_correct_final_messages()
    {
        ChatTestHelpers.AssertJson(
            "[" + UserMessage + "," + AssistantMessage("Hello, world.", "done") + "]",
            ChatTestHelpers.ToJson(_chat.Messages)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should update the messages during the streaming",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_update_the_messages_during_the_streaming()
    {
        (string Text, string State)[] states =
        [
            ("", "streaming"),
            ("Hello", "streaming"),
            ("Hello,", "streaming"),
            ("Hello, world", "streaming"),
            ("Hello, world.", "streaming"),
            ("Hello, world.", "done"),
        ];

        var expected =
            "[[],["
            + UserMessage
            + "],"
            + string.Join(
                ",",
                states.Select(s =>
                    "[" + UserMessage + "," + AssistantMessage(s.Text, s.State) + "]"
                )
            )
            + "]";

        ChatTestHelpers.AssertJson(expected, HistoryJson(_chat.History));
    }
}
