// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.AddToolTestHelpers;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class AddToolApprovalResponseApprovedWithAutomaticSendingTests : IAsyncLifetime
{
    private const string SuitePrefix =
        Prefix + "addToolApprovalResponse > approved with automatic sending::";

    private readonly ResolvablePromise<bool> _onFinishPromise = new();
    private TestChat _chat = null!;

    // beforeEach
    public async Task InitializeAsync()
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

        _chat = new TestChat(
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
                OnFinish = _ => _onFinishPromise.Resolve(true),
            }
        );

        await _chat.AddToolApprovalResponseAsync(
            new ChatAddToolApprovalResponseOptions { Id = "approval-1", Approved = true }
        );

        await WithTimeout(_onFinishPromise.Promise);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    [UpstreamTest(
        SuitePrefix + "should update tool invocation to show the approval response",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_update_tool_invocation_to_show_the_approval_response()
    {
        AssertJson(
            """
            [
              {
                "id": "id-0",
                "parts": [{ "text": "What is the weather in Tokyo?", "type": "text" }],
                "role": "user"
              },
              {
                "id": "id-1",
                "parts": [
                  { "type": "step-start" },
                  {
                    "approval": { "approved": true, "id": "approval-1" },
                    "input": { "city": "Tokyo" },
                    "output": { "temperature": 72, "weather": "sunny" },
                    "state": "output-available",
                    "toolCallId": "call-1",
                    "type": "tool-weather"
                  },
                  { "type": "step-start" },
                  {
                    "state": "done",
                    "text": "The weather in Tokyo is sunny.",
                    "type": "text"
                  }
                ],
                "role": "assistant"
              }
            ]
            """,
            ToJson(_chat.Messages)
        );
    }
}
