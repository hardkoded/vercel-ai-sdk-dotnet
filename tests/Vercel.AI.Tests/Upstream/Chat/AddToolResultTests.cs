// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.AddToolTestHelpers;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class AddToolResultTests
{
    private const string SuitePrefix = Prefix + "addToolResult::";

    [Fact]
    [UpstreamTest(
        SuitePrefix + "should send message when a tool result is submitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_message_when_a_tool_result_is_submitted()
    {
        var server = new ChatTestServer();
        // the 2nd response is held back until the UI of the tool output was checked
        var secondResponse = new ControlledByteStream();
        var requestCount = 0;
        server.Response = () =>
            Interlocked.Increment(ref requestCount) == 1
                ? StreamResponse(
                    Chunk("""{"type":"start"}"""),
                    Chunk("""{"type":"start-step"}"""),
                    Chunk(
                        """{"type":"tool-input-available","toolCallId":"tool-call-0","toolName":"test-tool","input":{"testArg":"test-value"}}"""
                    ),
                    Chunk("""{"type":"finish-step"}"""),
                    Chunk("""{"type":"finish"}""")
                )
                : HeldResponse(secondResponse);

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

        // user submits the tool output
#pragma warning disable CS0618 // AddToolResultAsync maps to the deprecated addToolResult under test.
        await chat.AddToolResultAsync(
            new ChatAddToolOutputOptions
            {
                Tool = "test-tool",
                ToolCallId = "tool-call-0",
                Output = El("\"test-output\""),
            }
        );
#pragma warning restore CS0618

        // UI should show the tool output
        AssertJson(
            """
            [
              {
                "id": "id-0",
                "parts": [{ "text": "Hello, world!", "type": "text" }],
                "role": "user"
              },
              {
                "id": "id-1",
                "parts": [
                  { "type": "step-start" },
                  {
                    "input": { "testArg": "test-value" },
                    "output": "test-output",
                    "state": "output-available",
                    "toolCallId": "tool-call-0",
                    "type": "tool-test-tool"
                  }
                ],
                "role": "assistant"
              }
            ]
            """,
            ToJson(chat.Messages)
        );

        secondResponse.Complete(
            Chunk("""{"type":"start"}"""),
            Chunk("""{"type":"start-step"}"""),
            Chunk("""{"type":"finish-step"}"""),
            Chunk("""{"type":"finish"}""")
        );

        await WithTimeout(onFinishPromise.Promise);

        // 2nd call should happen after the stream is finished
        Assert.Equal(2, server.Calls.Count);

        // check details of the 2nd call
        AssertJson(
            """
            {
              "id": "123",
              "messageId": "id-1",
              "messages": [
                {
                  "id": "id-0",
                  "parts": [{ "text": "Hello, world!", "type": "text" }],
                  "role": "user"
                },
                {
                  "id": "id-1",
                  "parts": [
                    { "type": "step-start" },
                    {
                      "input": { "testArg": "test-value" },
                      "output": "test-output",
                      "state": "output-available",
                      "toolCallId": "tool-call-0",
                      "type": "tool-test-tool"
                    }
                  ],
                  "role": "assistant"
                }
              ],
              "trigger": "submit-message"
            }
            """,
            server.Calls[1].RequestBodyJson
        );
    }
}
