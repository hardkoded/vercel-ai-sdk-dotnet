// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.ChatPart1Helpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class DefaultChatTransportResumeAfterDisconnectTests
{
    private const string Prefix =
        "packages/ai/src/ui/chat.test.ts::Chat > DefaultChatTransport resume after disconnect::";

    private static readonly string[] PrefixChunks =
    [
        """{"type":"start","messageId":"answer-1"}""",
        """{"type":"start-step"}""",
        """{"type":"reasoning-start","id":"reasoning-1"}""",
        """{"type":"reasoning-delta","id":"reasoning-1","delta":"Thinking"}""",
        """{"type":"text-start","id":"text-1"}""",
        """{"type":"text-delta","id":"text-1","delta":"Hello"}""",
    ];

    private static readonly string[] SuffixChunks =
    [
        """{"type":"reasoning-delta","id":"reasoning-1","delta":" done."}""",
        """{"type":"reasoning-end","id":"reasoning-1"}""",
        """{"type":"text-delta","id":"text-1","delta":" world!"}""",
        """{"type":"text-end","id":"text-1"}""",
        """{"type":"finish-step"}""",
        """{"type":"finish"}""",
    ];

    private static async Task DisconnectAndResume(
        string[] resumedChunks,
        bool? resumeStreamIsReplay = null
    )
    {
        var received = new ResolvablePromise<bool>();
        var finishes = new List<ChatOnFinishOptions>();
        var methods = new List<string>();
        var fetch = new ChatTransportFetch(
            (url, init) =>
            {
                lock (methods)
                {
                    methods.Add(init.Method);
                }

                if (init.Method != "POST")
                {
                    return Task.FromResult(
                        ChatTestHelpers.StreamResponse(resumedChunks.Select(Chunk).ToArray())
                    );
                }

                var stream = new ControlledByteStream();
                stream.Write(
                    string.Concat(
                        PrefixChunks
                            .Concat(["""{"type":"data-checkpoint","data":null,"transient":true}"""])
                            .Select(Chunk)
                    )
                );
                _ = received.Promise.ContinueWith(
                    _ => stream.Error(new HttpRequestException("network connection lost")),
                    TaskScheduler.Default
                );

                return Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StreamContent(stream),
                    }
                );
            }
        );
        var chat = new TestChat(
            new ChatInit
            {
                Transport = new DefaultChatTransport(
                    new DefaultChatTransportInitOptions
                    {
                        Api = ChatTestServer.Url,
                        Fetch = fetch,
                        ResumeStreamIsReplay = resumeStreamIsReplay ?? true,
                    }
                ),
                OnData = _ => received.Resolve(true),
                OnFinish = args =>
                {
                    lock (finishes)
                    {
                        finishes.Add(args);
                    }
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello" });
        Assert.Equal(ChatStatus.Error, chat.Status);
        Assert.Contains(finishes, args => args.IsDisconnect);
        Assert.Equal(3, chat.LastMessage?.Parts.Count);

        await chat.ResumeStreamAsync();

        Assert.Equal(["POST", "GET"], methods);
        Assert.Null(chat.Error);
        Assert.Equal(ChatStatus.Ready, chat.Status);
        Assert.Equal(2, chat.Messages.Count);
        ChatTestHelpers.AssertJson(
            """
            {
              "id": "answer-1",
              "role": "assistant",
              "parts": [
                { "type": "step-start" },
                {
                  "type": "reasoning",
                  "id": "reasoning-1",
                  "text": "Thinking done.",
                  "state": "done"
                },
                { "type": "text", "text": "Hello world!", "state": "done" }
              ]
            }
            """,
            ChatTestHelpers.ToJson(chat.LastMessage!)
        );
    }

    [Theory]
    [InlineData("answer-1")]
    [InlineData(null)]
    [UpstreamTest(
        Prefix + "rebuilds replayed parts with start message ID %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rebuilds_replayed_parts_with_start_message_ID(string? messageId)
    {
        var start = new JsonObject { ["type"] = "start" };
        if (messageId != null)
        {
            start["messageId"] = messageId;
        }

        await DisconnectAndResume([start.ToJsonString(), .. PrefixChunks.Skip(1), .. SuffixChunks]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves active parts when resuming with only remaining chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_active_parts_when_resuming_with_only_remaining_chunks()
    {
        await DisconnectAndResume(SuffixChunks);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "allows a continuation endpoint to send a start without resetting parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Allows_a_continuation_endpoint_to_send_a_start_without_resetting_parts()
    {
        await DisconnectAndResume(
            ["""{"type":"start","messageId":"answer-1"}""", .. SuffixChunks],
            false
        );
    }
}
