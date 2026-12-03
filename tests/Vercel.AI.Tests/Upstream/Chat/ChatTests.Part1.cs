// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.ChatPart1Helpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed partial class ChatTests
{
    private const string Part1Prefix = "packages/ai/src/ui/chat.test.ts::Chat::";

    [Fact]
    [UpstreamTest(
        Part1Prefix + "disposes the configured transport",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Disposes_the_configured_transport()
    {
        var close = 0;
        var transport = new FuncChatTransport
        {
            OnClose = () => Interlocked.Increment(ref close),
            SendMessages = _ =>
                Task.FromResult<IAsyncEnumerable<JsonObject>>(new ControlledChunkStream()),
            ReconnectToStream = _ => Task.FromResult<IAsyncEnumerable<JsonObject>?>(null),
        };
        var chat = new TestChat(new ChatInit { Transport = transport });

        await chat.DisposeAsync();

        Assert.Equal(1, close);
    }

    [Theory]
    [InlineData("network connection lost")]
    [InlineData("Failed to fetch")]
    [InlineData("network error")]
    [InlineData("NetworkError when attempting to fetch resource.")]
    [InlineData("fetch failed")]
    [InlineData("Load failed")]
    [UpstreamTest(
        Part1Prefix + "should continue an active text part after a disconnect with \"%s\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_continue_an_active_text_part_after_a_disconnect_with(
        string errorMessage
    )
    {
        var finishes = new List<ChatOnFinishOptions>();
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = ChatTestHelpers.MockId(),
                OnFinish = args => finishes.Add(args),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                    {
                        var stream = new ControlledChunkStream();
                        stream.Enqueue(Part1Json("""{"type":"start","messageId":"assistant-1"}"""));
                        stream.Enqueue(Part1Json("""{"type":"start-step"}"""));
                        stream.Enqueue(Part1Json("""{"type":"text-start","id":"text-1"}"""));
                        stream.Enqueue(
                            Part1Json("""{"type":"text-delta","id":"text-1","delta":"Hello"}""")
                        );
                        stream.Error(new HttpRequestException(errorMessage));
                        return Task.FromResult<IAsyncEnumerable<JsonObject>>(stream);
                    },
                    ReconnectToStream = _ =>
                        Task.FromResult<IAsyncEnumerable<JsonObject>?>(
                            ChatTestHelpers.Chunks(
                                Part1Json(
                                    """{"type":"text-delta","id":"text-1","delta":" and loved well"}"""
                                ),
                                Part1Json("""{"type":"text-end","id":"text-1"}"""),
                                Part1Json("""{"type":"finish-step"}"""),
                                Part1Json("""{"type":"finish","finishReason":"stop"}""")
                            )
                        ),
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Continue the response." });

        Assert.Equal(ChatStatus.Error, chat.Status);
        Assert.Contains(finishes, args => args.IsDisconnect && args.IsError);
        ChatTestHelpers.AssertJson(
            """
            [
              { "type": "step-start" },
              { "type": "text", "text": "Hello", "state": "streaming" }
            ]
            """,
            ChatTestHelpers.ToJson(chat.Messages[^1])["parts"]
        );

        chat.ClearError();
        await chat.ResumeStreamAsync();

        Assert.Equal(ChatStatus.Ready, chat.Status);
        ChatTestHelpers.AssertJson(
            """
            [
              { "type": "step-start" },
              { "type": "text", "text": "Hello and loved well", "state": "done" }
            ]
            """,
            ChatTestHelpers.ToJson(chat.Messages[^1])["parts"]
        );
    }

    [Fact]
    [UpstreamTest(
        Part1Prefix + "should wait for an active response to disconnect before resuming",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_wait_for_an_active_response_to_disconnect_before_resuming()
    {
        var responseController = new ResolvablePromise<ControlledChunkStream>();
        var reconnectToStream = 0;
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = ChatTestHelpers.MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                    {
                        var stream = new ControlledChunkStream();
                        responseController.Resolve(stream);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>>(stream);
                    },
                    ReconnectToStream = _ =>
                    {
                        Interlocked.Increment(ref reconnectToStream);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>?>(
                            ChatTestHelpers.Chunks(
                                Part1Json(
                                    """{"type":"text-delta","id":"text-1","delta":", world."}"""
                                ),
                                Part1Json("""{"type":"text-end","id":"text-1"}"""),
                                Part1Json("""{"type":"finish"}""")
                            )
                        );
                    },
                },
            }
        );

        var sendPromise = chat.SendMessageAsync(new SendMessageInput { Text = "hi" });
        var controller = await ChatTestHelpers.WithTimeout(responseController.Promise);
        controller.Enqueue(Part1Json("""{"type":"start","messageId":"assistant-1"}"""));
        controller.Enqueue(Part1Json("""{"type":"text-start","id":"text-1"}"""));
        controller.Enqueue(Part1Json("""{"type":"text-delta","id":"text-1","delta":"Hello"}"""));
        await WaitUntil(() => chat.Status == ChatStatus.Streaming);

        var resumePromise = chat.ResumeStreamIfDisconnectedAsync();
        Assert.Equal(0, Volatile.Read(ref reconnectToStream));

        controller.Error(new HttpRequestException("network connection lost"));
        await ChatTestHelpers.WithTimeout(Task.WhenAll(sendPromise, resumePromise));

        Assert.Equal(1, Volatile.Read(ref reconnectToStream));
        Assert.Equal(ChatStatus.Ready, chat.Status);
        ChatTestHelpers.AssertJson(
            """[ { "type": "text", "text": "Hello, world.", "state": "done" } ]""",
            ChatTestHelpers.ToJson(chat.Messages[^1])["parts"]
        );
    }

    [Fact]
    [UpstreamTest(
        Part1Prefix + "should not resume an active response after a non-network error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_resume_an_active_response_after_a_non_network_error()
    {
        var responseController = new ResolvablePromise<ControlledChunkStream>();
        var reconnectToStream = 0;
        var applicationError = new InvalidOperationException("application failed");
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Transport = new FuncChatTransport
                {
                    SendMessages = _ =>
                    {
                        var stream = new ControlledChunkStream();
                        responseController.Resolve(stream);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>>(stream);
                    },
                    ReconnectToStream = _ =>
                    {
                        Interlocked.Increment(ref reconnectToStream);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>?>(null);
                    },
                },
            }
        );

        var sendPromise = chat.SendMessageAsync(new SendMessageInput { Text = "hi" });
        var controller = await ChatTestHelpers.WithTimeout(responseController.Promise);
        var resumePromise = chat.ResumeStreamIfDisconnectedAsync();

        controller.Error(applicationError);
        await ChatTestHelpers.WithTimeout(Task.WhenAll(sendPromise, resumePromise));

        Assert.Equal(0, Volatile.Read(ref reconnectToStream));
        Assert.Equal(ChatStatus.Error, chat.Status);
        Assert.Same(applicationError, chat.Error);
    }

    private static JsonObject Part1Json(string json) => ChatTestHelpers.Json(json);
}
