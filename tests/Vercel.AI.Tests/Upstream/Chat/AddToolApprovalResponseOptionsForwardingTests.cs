// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.AddToolTestHelpers;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class AddToolApprovalResponseOptionsForwardingTests
{
    private const string SuitePrefix = Prefix + "addToolApprovalResponse options forwarding::";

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
                    """{"type":"tool-output-available","toolCallId":"call-1","output":{"temperature":72,"weather":"sunny"}}"""
                ),
                Chunk("""{"type":"text-start","id":"txt-1"}"""),
                Chunk(
                    """{"type":"text-delta","id":"txt-1","delta":"The weather in Tokyo is sunny."}"""
                ),
                Chunk("""{"type":"text-end","id":"txt-1"}"""),
                Chunk("""{"type":"finish-step"}"""),
                Chunk("""{"type":"finish","finishReason":"stop"}"""),
            ]
        );

        var onFinishPromise = new ResolvablePromise<bool>();

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId("newid"),
                Transport = server.Transport(),
                Messages =
                [
                    UserText("id-0", "What is the weather in Tokyo?"),
                    Message(
                        "id-1",
                        UIMessageRole.Assistant,
                        new StepStartUIPart(),
                        WeatherApprovalRequested()
                    ),
                ],
                SendAutomaticallyWhen = messages =>
                    Task.FromResult(
                        UIMessageCompletion.LastAssistantMessageIsCompleteWithApprovalResponses(
                            messages
                        )
                    ),
                OnFinish = _ => onFinishPromise.Resolve(true),
            }
        );

        await chat.AddToolApprovalResponseAsync(
            new ChatAddToolApprovalResponseOptions
            {
                Id = "approval-1",
                Approved = true,
                Options = new ChatRequestOptions
                {
                    Headers = new Dictionary<string, string> { ["x-custom"] = "test-value" },
                    Body = new JsonObject { ["extra"] = "data" },
                },
            }
        );

        await WithTimeout(onFinishPromise.Promise);

        Assert.Single(server.Calls);
        Assert.Equal("test-value", Header(server.Calls[0], "x-custom"));
        Assert.Equal("data", (string?)server.Calls[0].RequestBodyJson!["extra"]);
    }
}
