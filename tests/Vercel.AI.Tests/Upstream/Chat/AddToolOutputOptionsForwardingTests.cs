// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.AddToolTestHelpers;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class AddToolOutputOptionsForwardingTests
{
    private const string SuitePrefix = Prefix + "addToolOutput options forwarding::";

    [Fact]
    [UpstreamTest(
        SuitePrefix + "should forward options to makeRequest when auto-sending",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_options_to_makeRequest_when_auto_sending()
    {
        var server = new ChatTestServer();
        StreamChunksSequence(
            server,
            [
                Chunk("""{"type":"start"}"""),
                Chunk("""{"type":"start-step"}"""),
                Chunk(
                    """{"type":"tool-input-available","dynamic":true,"toolCallId":"tool-call-0","toolName":"test-tool","input":{"testArg":"test-value"}}"""
                ),
                Chunk("""{"type":"finish-step"}"""),
                Chunk("""{"type":"finish"}"""),
            ],
            [
                Chunk("""{"type":"start"}"""),
                Chunk("""{"type":"start-step"}"""),
                Chunk("""{"type":"finish-step"}"""),
                Chunk("""{"type":"finish"}"""),
            ]
        );

        var callCount = 0;
        var onFinishPromise = new ResolvablePromise<bool>();

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = server.Transport(),
                SendAutomaticallyWhen = messages =>
                    Task.FromResult(
                        UIMessageCompletion.LastAssistantMessageIsCompleteWithToolCalls(messages)
                    ),
                OnFinish = _ =>
                {
                    if (Interlocked.Increment(ref callCount) == 2)
                    {
                        onFinishPromise.Resolve(true);
                    }
                },
            }
        );

        await chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });

        await chat.AddToolOutputAsync(
            new ChatAddToolOutputOptions
            {
                State = ToolUIPartState.OutputAvailable,
                Tool = "test-tool",
                ToolCallId = "tool-call-0",
                Output = El("\"test-output\""),
                Options = new ChatRequestOptions
                {
                    Headers = new Dictionary<string, string> { ["x-custom"] = "test-value" },
                    Body = new JsonObject { ["extra"] = "data" },
                },
            }
        );

        await WithTimeout(onFinishPromise.Promise);

        Assert.Equal(2, server.Calls.Count);
        Assert.Equal("test-value", Header(server.Calls[1], "x-custom"));
        Assert.Equal("data", (string?)server.Calls[1].RequestBodyJson!["extra"]);
    }
}
