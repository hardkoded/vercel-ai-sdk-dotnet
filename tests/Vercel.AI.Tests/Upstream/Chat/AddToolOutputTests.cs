// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.AddToolTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class AddToolOutputTests
{
    private const string SuitePrefix = Prefix + "addToolOutput::";

    [Fact]
    [UpstreamTest(
        SuitePrefix + "should update a tool call in an earlier message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_update_a_tool_call_in_an_earlier_message()
    {
        UIMessage[] laterMessages = [UserText("id-2", "Continue while the tool runs.")];
        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                Messages =
                [
                    Message(
                        "id-1",
                        UIMessageRole.Assistant,
                        new ToolUIPart(
                            "test-tool",
                            "tool-call-0",
                            ToolUIPartState.InputAvailable,
                            isDynamic: true
                        )
                        {
                            Input = El("""{"testArg":"test-value"}"""),
                        }
                    ),
                    .. laterMessages,
                ],
            }
        );

        await chat.AddToolOutputAsync(
            new ChatAddToolOutputOptions
            {
                Tool = "test-tool",
                ToolCallId = "tool-call-0",
                Output = El("""{"ok":true}"""),
            }
        );

        var part = Assert.IsType<ToolUIPart>(chat.Messages[0].Parts[0]);
        Assert.Equal(ToolUIPartState.OutputAvailable, part.State);
        Assert.Equal("""{"ok":true}""", part.Output!.Value.GetRawText());
        AssertMessagesEqual(laterMessages, chat.Messages.Skip(1));
    }
}
