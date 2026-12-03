// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Ui;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class IdGenerationTests
{
    private const string Prefix = "packages/ai/src/ui/chat.test.ts::Chat > id generation::";

    private static (Func<string> GenerateId, Func<int> Calls) CountingMockId()
    {
        var inner = ChatTestHelpers.MockId();
        var calls = 0;
        return (
            () =>
            {
                Interlocked.Increment(ref calls);
                return inner();
            },
            () => Volatile.Read(ref calls)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "generates the default id only on first access and keeps it stable",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Generates_the_default_id_only_on_first_access_and_keeps_it_stable()
    {
        var (generateId, calls) = CountingMockId();
        var chat = new TestChat(new ChatInit { GenerateId = generateId });

        Assert.Equal(0, calls());
        var id = chat.Id;
        Assert.Equal("id-0", id);
        Assert.Equal(id, chat.Id);
        Assert.Equal(1, calls());
    }

    [Theory]
    [InlineData("existing-chat")]
    [InlineData("")]
    [UpstreamTest(Prefix + "preserves the explicit id %j", Coverage = UpstreamCoverage.Covered)]
    public void Preserves_the_explicit_id(string id)
    {
        var (generateId, calls) = CountingMockId();
        var chat = new TestChat(new ChatInit { Id = id, GenerateId = generateId });

        Assert.Equal(id, chat.Id);
        Assert.Equal(0, calls());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "uses the same lazily generated id for sending and resuming",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_the_same_lazily_generated_id_for_sending_and_resuming()
    {
        var sendMessagesCalls = new List<ChatTransportSendMessagesOptions>();
        var reconnectToStreamCalls = new List<ChatTransportReconnectToStreamOptions>();
        var (generateId, calls) = CountingMockId();
        var chat = new TestChat(
            new ChatInit
            {
                GenerateId = generateId,
                Transport = new FuncChatTransport
                {
                    SendMessages = options =>
                    {
                        sendMessagesCalls.Add(options);
                        return Task.FromResult(ChatTestHelpers.Chunks());
                    },
                    ReconnectToStream = options =>
                    {
                        reconnectToStreamCalls.Add(options);
                        return Task.FromResult<IAsyncEnumerable<JsonObject>?>(null);
                    },
                },
            }
        );

        Assert.Equal(0, calls());
        await chat.ResumeStreamAsync();
        Assert.Contains(reconnectToStreamCalls, options => options.ChatId == "id-0");

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello" });
        Assert.Contains(sendMessagesCalls, options => options.ChatId == "id-0");
        Assert.Equal("id-0", chat.Id);
    }
}
