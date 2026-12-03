// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.AddToolTestHelpers;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class AddToolOutputApprovalMetadataTests
{
    private const string SuitePrefix = Prefix + "addToolOutput approval metadata::";

    [Theory]
    [InlineData("output-available")]
    [InlineData("output-error")]
    [UpstreamTest(
        SuitePrefix
            + "should keep the active response valid after adding %s while approval is pending",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_keep_the_active_response_valid_after_adding_state_while_approval_is_pending(
        string state
    )
    {
        var server = new ChatTestServer();
        var controller = server.ControlledStream();
        var chat = new TestChat(new ChatInit { Transport = server.Transport() });
        var response = chat.SendMessageAsync(new SendMessageInput { Text = "Rename note" });
        controller.Write(Chunk("""{"type":"start"}"""));
        controller.Write(Chunk("""{"type":"start-step"}"""));
        controller.Write(
            Chunk(
                """{"type":"tool-input-available","toolName":"test-tool","toolCallId":"tool-call-0","input":{"testArg":"test-value"}}"""
            )
        );
        controller.Write(
            Chunk(
                """{"type":"tool-approval-request","toolCallId":"tool-call-0","approvalId":"approval-1"}"""
            )
        );
        await WaitFor(() =>
            chat.Messages.LastOrDefault()?.Parts.LastOrDefault()
                is ToolUIPart { State: ToolUIPartState.ApprovalRequested }
        );

        await chat.AddToolOutputAsync(
            new ChatAddToolOutputOptions
            {
                Tool = "test-tool",
                ToolCallId = "tool-call-0",
                State = ParseState(state),
                Output = state == "output-error" ? null : El("\"test-output\""),
                ErrorText = state == "output-error" ? "client-side error" : null,
            }
        );
        controller.Write(Chunk("""{"type":"finish-step"}"""));
        controller.Write(Chunk("""{"type":"finish"}"""));
        controller.Complete();
        await WithTimeout(response);

        var last = Assert.IsType<ToolUIPart>(chat.Messages[^1].Parts[^1]);
        Assert.Equal(ParseState(state), last.State);
        var validated = await Ai.ValidateUIMessagesAsync(
            new ValidateUIMessagesOptions { Messages = chat.Messages }
        );
        AssertMessagesEqual(chat.Messages, validated);
    }

    [Theory]
    [InlineData(false, "output-available", "pending")]
    [InlineData(false, "output-available", "approved")]
    [InlineData(false, "output-available", "denied")]
    [InlineData(false, "output-error", "pending")]
    [InlineData(false, "output-error", "approved")]
    [InlineData(false, "output-error", "denied")]
    [InlineData(true, "output-available", "pending")]
    [InlineData(true, "output-available", "approved")]
    [InlineData(true, "output-available", "denied")]
    [InlineData(true, "output-error", "pending")]
    [InlineData(true, "output-error", "approved")]
    [InlineData(true, "output-error", "denied")]
    [UpstreamTest(
        SuitePrefix
            + "should keep only granted approval metadata for ${dynamic ? 'dynamic' : 'static'} ${state} with %s approval",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_keep_only_granted_approval_metadata(
        bool dynamic,
        string state,
        string approvalState
    )
    {
        var descriptor = El("""{"label":"Rename note"}""");
        var approval = new ToolUIApproval("approval-1")
        {
            Descriptor = descriptor,
            RequestReason = "Requires confirmation",
            Signature = "signed-approval-envelope",
        };
        var part = new ToolUIPart(
            "test-tool",
            "tool-call-0",
            approvalState == "pending"
                ? ToolUIPartState.ApprovalRequested
                : ToolUIPartState.ApprovalResponded,
            isDynamic: dynamic
        )
        {
            Input = El("""{"testArg":"test-value"}"""),
            Approval =
                approvalState == "pending"
                    ? approval
                    : new ToolUIApproval("approval-1")
                    {
                        Descriptor = descriptor,
                        RequestReason = "Requires confirmation",
                        Signature = "signed-approval-envelope",
                        Approved = approvalState == "approved",
                        Reason = "User decision",
                    },
        };
        var original = Message("message-1", UIMessageRole.Assistant, part);
        var chat = new TestChat(new ChatInit { Messages = [original] });

        await chat.AddToolOutputAsync(
            new ChatAddToolOutputOptions
            {
                Tool = "test-tool",
                ToolCallId = "tool-call-0",
                State = ParseState(state),
                Output = state == "output-error" ? null : El("\"test-output\""),
                ErrorText = state == "output-error" ? "client-side error" : null,
            }
        );

        var expected = (JsonObject)ToJson(original)["parts"]![0]!.DeepClone();
        expected["state"] = state;
        if (state == "output-available")
        {
            expected["output"] = "test-output";
            expected.Remove("errorText");
        }
        else
        {
            expected.Remove("output");
            expected["errorText"] = "client-side error";
        }

        if (approvalState == "approved")
        {
            expected["approval"] = JsonNode.Parse(
                """{"id":"approval-1","descriptor":{"label":"Rename note"},"requestReason":"Requires confirmation","signature":"signed-approval-envelope","approved":true,"reason":"User decision"}"""
            );
        }
        else
        {
            expected.Remove("approval");
        }

        AssertJson(expected.ToJsonString(), ToJson(chat.Messages[0])["parts"]![0]);
        var validated = await Ai.ValidateUIMessagesAsync(
            new ValidateUIMessagesOptions { Messages = chat.Messages }
        );
        AssertMessagesEqual(chat.Messages, validated);
    }
}
