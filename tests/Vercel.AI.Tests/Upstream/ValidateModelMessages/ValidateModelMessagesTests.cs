// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Compaction;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.MessageSupport.MessagesTestSupport;

namespace Vercel.AI.Tests.Upstream.ValidateModelMessages;

/// <summary>Port of <c>validate-model-messages.test.ts</c> &gt; <c>validateModelMessages</c>.</summary>
public sealed class ValidateModelMessagesTests
{
    private const string Commit = "c7e6ee808b2ae40d7932961afd767bf2515c3346";

    [Fact]
    [UpstreamTest(
        Prefix
            + "validate-model-messages.test.ts::validateModelMessages::accepts a valid multi-turn conversation with tool calls and approvals",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void AcceptsAValidMultiTurnConversationWithToolCallsAndApprovals()
    {
        ModelMessage[] messages =
        [
            new SystemModelMessage("You are helpful."),
            new UserModelMessage("Check weather"),
            Assistant(
                Call("call-1", "weather", "{\"city\":\"NYC\"}"),
                new AssistantToolApprovalRequestPart("appr-1", "call-1")
            ),
            new ToolModelMessage([Result("call-1", "weather", "72F")])
            {
                ApprovalResponses = [Approval("appr-1", true)],
            },
            AssistantText("It is 72F in NYC."),
        ];

        var result = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions { Messages = messages }
        );

        Assert.True(result.Valid);
        Assert.Equal(messages, result.Messages);
        Assert.Empty(result.Issues);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "validate-model-messages.test.ts::validateModelMessages::reports orphaned tool results, missing tool results, and tool name mismatches",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void ReportsOrphanedToolResultsMissingToolResultsAndToolNameMismatches()
    {
        ModelMessage[] messages =
        [
            new UserModelMessage("Run tools"),
            Assistant(Call("call-1", "readFile")),
            Result("call-unknown", "readFile", "orphan"),
            new UserModelMessage("Continue without resolving call-1"),
        ];

        var result = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions { Messages = messages }
        );

        Assert.False(result.Valid);
        Assert.Equal(
            [
                MessageValidationIssueCode.OrphanedToolResult,
                MessageValidationIssueCode.MissingToolResult,
            ],
            result.Issues.Select(i => i.Code)
        );
        Assert.Equal("call-unknown", result.Issues[0].ToolCallId);
        Assert.Equal("call-1", result.Issues[1].ToolCallId);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "validate-model-messages.test.ts::validateModelMessages::reports empty messages and disallowed system messages",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void ReportsEmptyMessagesAndDisallowedSystemMessages()
    {
        ModelMessage[] messages =
        [
            new SystemModelMessage("Sys"),
            new AssistantModelMessage(Array.Empty<AssistantContentPart>()),
        ];

        var result = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions { Messages = messages, AllowSystemMessages = false }
        );

        Assert.False(result.Valid);
        Assert.Equal(
            [
                MessageValidationIssueCode.SystemMessageDisallowed,
                MessageValidationIssueCode.EmptyMessage,
            ],
            result.Issues.Select(i => i.Code)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "validate-model-messages.test.ts::validateModelMessages::checks pending tool call preservation and non-empty history against previousMessages",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void ChecksPendingToolCallPreservationAndNonEmptyHistoryAgainstPreviousMessages()
    {
        ModelMessage[] previousMessages =
        [
            new UserModelMessage("Do work"),
            Assistant(Call("call-pending", "deploy")),
        ];

        var droppedPending = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions
            {
                Messages = [new UserModelMessage("Compacted summary only")],
                PreviousMessages = previousMessages,
            }
        );
        Assert.False(droppedPending.Valid);
        Assert.Equal(
            MessageValidationIssueCode.PendingToolCallChanged,
            droppedPending.Issues[0].Code
        );
        Assert.Equal("call-pending", droppedPending.Issues[0].ToolCallId);

        var emptied = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions { Messages = [], PreviousMessages = previousMessages }
        );
        Assert.False(emptied.Valid);
        Assert.Contains(emptied.Issues, i => i.Code == MessageValidationIssueCode.EmptyHistory);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "validate-model-messages.test.ts::validateModelMessages::rejects orphaned provider-executed tool results in assistant messages",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void RejectsOrphanedProviderExecutedToolResultsInAssistantMessages()
    {
        var orphaned = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions
            {
                Messages =
                [
                    new UserModelMessage("Search the web"),
                    Assistant(AssistantResult("srv-1", "web_search", "results")),
                ],
            }
        );
        Assert.False(orphaned.Valid);
        var issue = Assert.Single(orphaned.Issues);
        Assert.Equal(MessageValidationIssueCode.OrphanedToolResult, issue.Code);
        Assert.Equal("srv-1", issue.ToolCallId);
        Assert.Equal(1, issue.MessageIndex);
        Assert.Equal(0, issue.PartIndex);

        var paired = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions
            {
                Messages =
                [
                    new UserModelMessage("Search the web"),
                    Assistant(
                        Call(
                            "srv-1",
                            "web_search",
                            "{\"query\":\"ai sdk\"}",
                            providerExecuted: true
                        ),
                        AssistantResult("srv-1", "web_search", "results")
                    ),
                ],
            }
        );
        Assert.True(paired.Valid);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "validate-model-messages.test.ts::validateModelMessages::detects changes to a pending tool call input across rewrites",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void DetectsChangesToAPendingToolCallInputAcrossRewrites()
    {
        ModelMessage[] previousMessages =
        [
            new UserModelMessage("Deploy"),
            Assistant(
                Call(
                    "call-pending",
                    "deploy",
                    "{\"env\":\"staging\",\"flags\":{\"dryRun\":true,\"retries\":2}}"
                )
            ),
        ];

        var sameInputDifferentKeyOrder = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions
            {
                Messages =
                [
                    new UserModelMessage("Summary"),
                    Assistant(
                        Call(
                            "call-pending",
                            "deploy",
                            "{\"flags\":{\"retries\":2,\"dryRun\":true},\"env\":\"staging\"}"
                        )
                    ),
                ],
                PreviousMessages = previousMessages,
            }
        );
        Assert.True(sameInputDifferentKeyOrder.Valid);

        var mutatedInput = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions
            {
                Messages =
                [
                    new UserModelMessage("Summary"),
                    Assistant(
                        Call(
                            "call-pending",
                            "deploy",
                            "{\"env\":\"production\",\"flags\":{\"dryRun\":false,\"retries\":2}}"
                        )
                    ),
                ],
                PreviousMessages = previousMessages,
            }
        );
        Assert.False(mutatedInput.Valid);
        var issue = Assert.Single(mutatedInput.Issues);
        Assert.Equal(MessageValidationIssueCode.PendingToolCallChanged, issue.Code);
        Assert.Equal("call-pending", issue.ToolCallId);
        Assert.Equal(1, issue.MessageIndex);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "validate-model-messages.test.ts::validateModelMessages::returns invalid-schema issues instead of throwing on malformed content parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void ReturnsInvalidSchemaIssuesInsteadOfThrowingOnMalformedContentParts()
    {
        var malformedAssistant = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions
            {
                Messages = [new AssistantModelMessage(new AssistantContentPart[] { null! })],
            }
        );
        Assert.False(malformedAssistant.Valid);
        Assert.Equal(
            [MessageValidationIssueCode.InvalidSchema],
            malformedAssistant.Issues.Select(i => i.Code)
        );

        var malformedTool = Ai.ValidateModelMessages(
            new ValidateModelMessagesOptions
            {
                Messages =
                [
                    new UserModelMessage("Run tool"),
                    Assistant(Call("call-1", "search")),
                    new ToolModelMessage(new ToolApprovalResponseModelMessage[] { null! }),
                ],
            }
        );
        Assert.False(malformedTool.Valid);
        Assert.Equal(
            [MessageValidationIssueCode.InvalidSchema],
            malformedTool.Issues.Select(i => i.Code)
        );
    }
}
