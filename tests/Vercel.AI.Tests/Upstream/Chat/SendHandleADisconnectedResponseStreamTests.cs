// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.ChatPart1Helpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class SendHandleADisconnectedResponseStreamTests : IAsyncLifetime
{
    private const string Prefix =
        "packages/ai/src/ui/chat.test.ts::Chat > send handle a disconnected response stream::";

    private const string UserMessage =
        """{"id":"id-0","parts":[{"text":"Hello, world!","type":"text"}],"role":"user"}""";

    private readonly ChatTestServer _server = new();
    private TestChat _chat = null!;
    private ChatOnFinishOptions? _letOnFinishArgs;
    private Task _sendTask = Task.CompletedTask;

    public async Task InitializeAsync()
    {
        var controller = _server.ControlledStream();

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

        controller.Write(Chunk("""{"type":"start"}"""));
        controller.Write(Chunk("""{"type":"start-step"}"""));
        controller.Write(Chunk("""{"type":"text-start","id":"text-1"}"""));
        controller.Write(Chunk("""{"type":"text-delta","id":"text-1","delta":"Hello"}"""));

        // wait until the stream is consumed before sending the error
        await WaitUntil(() =>
            _chat.Messages.Count > 1
            && _chat.Messages[1].Parts.Count > 1
            && _chat.Messages[1].Parts[1] is TextUIPart { Text: "Hello" }
        );

        controller.Error(new HttpRequestException("fetch failed"));

        await ChatTestHelpers.WithTimeout(finishPromise.Promise);
    }

    public async Task DisposeAsync() => await _sendTask;

    private static string AssistantMessage(string text) =>
        """{"id":"id-1","parts":[{"type":"step-start"},"""
        + $$"""{"state":"streaming","text":"{{text}}","type":"text"}],"role":"assistant"}""";

    [Fact]
    [UpstreamTest(
        Prefix + "should call onFinish with message and messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_call_onFinish_with_message_and_messages()
    {
        var args = Assert.IsType<ChatOnFinishOptions>(_letOnFinishArgs);

        Assert.Null(args.FinishReason);
        Assert.False(args.IsAbort);
        Assert.True(args.IsDisconnect);
        Assert.True(args.IsError);
        ChatTestHelpers.AssertJson(AssistantMessage("Hello"), ChatTestHelpers.ToJson(args.Message));
        ChatTestHelpers.AssertJson(
            "[" + UserMessage + "," + AssistantMessage("Hello") + "]",
            ChatTestHelpers.ToJson(args.Messages)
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
            "[" + UserMessage + "," + AssistantMessage("Hello") + "]",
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
        ChatTestHelpers.AssertJson(
            "[[],["
                + UserMessage
                + "],["
                + UserMessage
                + ","
                + AssistantMessage("")
                + "],["
                + UserMessage
                + ","
                + AssistantMessage("Hello")
                + "]]",
            HistoryJson(_chat.History)
        );
    }
}
