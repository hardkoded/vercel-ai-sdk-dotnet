// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Compaction;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.MessageSupport.MessagesTestSupport;

namespace Vercel.AI.Tests.Upstream.GroupMessageExchanges;

/// <summary>Port of <c>group-message-exchanges.test.ts</c> &gt; <c>splitMessages</c>.</summary>
public sealed class SplitMessagesTests
{
    private const string Commit = "f4b9fb9cbd7cf8653b3c2c496bd83b2526a57b8c";

    [Fact]
    [UpstreamTest(
        Prefix
            + "group-message-exchanges.test.ts::splitMessages::separates leading system and custom items and never splits mid-tool-exchange",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void SeparatesLeadingSystemAndCustomItemsAndNeverSplitsMidToolExchange()
    {
        ModelMessage systemMsg = new SystemModelMessage("Sys");
        ModelMessage customMsg = Assistant(new AssistantCustomPart("openai.compaction"));
        ModelMessage[] turn1 =
        [
            new UserModelMessage("Turn 1"),
            .. ToolExchange("call-1", "res-1"),
            AssistantText("Done 1"),
        ];
        ModelMessage[] turn2 = [new UserModelMessage("Turn 2"), .. ToolExchange("call-2", "res-2")];

        ModelMessage[] messages = [systemMsg, customMsg, .. turn1, .. turn2];

        var result = Ai.SplitMessages(
            new SplitMessagesOptions
            {
                Messages = messages,
                KeepRecentExchanges = 1,
                KeepCurrentTurn = true,
            }
        );

        Assert.Equal([systemMsg], result.System);
        Assert.Equal([customMsg], result.Custom);
        Assert.Equal(turn1, result.Older);
        Assert.Equal(turn2, result.Recent);
        Assert.Equal(
            messages,
            result.System.Concat(result.Custom).Concat(result.Older).Concat(result.Recent)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "group-message-exchanges.test.ts::splitMessages::allows splitting inside the current turn when keepCurrentTurn is false",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void AllowsSplittingInsideTheCurrentTurnWhenKeepCurrentTurnIsFalse()
    {
        ModelMessage[] messages =
        [
            new UserModelMessage("Big task"),
            .. ToolExchange("call-1", "step 1"),
            .. ToolExchange("call-2", "step 2"),
        ];

        var result = Ai.SplitMessages(
            new SplitMessagesOptions
            {
                Messages = messages,
                KeepRecentExchanges = 1,
                KeepCurrentTurn = false,
            }
        );

        Assert.Equal(messages.Take(3), result.Older);
        Assert.Equal(messages.Skip(3), result.Recent);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "group-message-exchanges.test.ts::splitMessages::ignores marked summary messages when locating the current user turn",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void IgnoresMarkedSummaryMessagesWhenLocatingTheCurrentUserTurn()
    {
        var summary = Ai.CreateSummaryMessage("Prior summary");
        var acknowledged = AssistantText("Acknowledged");
        ModelMessage[] messages = [summary, acknowledged];

        var result = Ai.SplitMessages(
            new SplitMessagesOptions
            {
                Messages = messages,
                KeepRecentExchanges = 1,
                KeepCurrentTurn = true,
            }
        );

        Assert.Equal([summary], result.Older);
        Assert.Equal([acknowledged], result.Recent);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "group-message-exchanges.test.ts::splitMessages::splits by token budget while preserving atomic tool exchanges and custom fields",
        Coverage = UpstreamCoverage.Partial,
        Commit = Commit,
        Note = "A .NET message has no custom fields such as Eve's kind, so the test does not check that they survive."
    )]
    public void SplitsByTokenBudgetWhilePreservingAtomicToolExchangesAndCustomFields()
    {
        ModelMessage[] messages =
        [
            new UserModelMessage("Turn 1"),
            AssistantText("Answer 1"),
            new UserModelMessage("Turn 2"),
            .. ToolExchange("call-2", new string('x', 200)),
            new UserModelMessage("Turn 3"),
            AssistantText("Answer 3"),
        ];

        static int CountTokens(IReadOnlyList<ModelMessage> slice) =>
            slice.Sum(m => JsonSerializer.Serialize(ContentOf(m)).Length);

        var result = Ai.SplitMessages(
            new SplitMessagesOptions
            {
                Messages = messages,
                MaxRecentTokens = 100,
                CountTokens = CountTokens,
                KeepCurrentTurn = false,
            }
        );

        // Turn 3 (user + assistant) fits within 100 chars; adding call-2 (200+ chars) would exceed.
        Assert.Equal(messages.TakeLast(2), result.Recent);
        Assert.Equal(messages.SkipLast(2), result.Older);
        Assert.Equal("user", result.Recent[0].Role);
    }

    // The text that upstream's JSON.stringify(message.content) measures.
    private static string ContentOf(ModelMessage message) =>
        message switch
        {
            UserModelMessage user => string.Concat(
                user.Content.OfType<TextContentPart>().Select(p => p.Text)
            ),
            AssistantModelMessage assistant => string.Concat(
                assistant.Parts.Select(p =>
                    p switch
                    {
                        AssistantTextPart text => text.Text,
                        AssistantToolCallPart call => call.ToolCall.ArgumentsJson,
                        _ => string.Empty,
                    }
                )
            ),
            ToolModelMessage tool => tool.OutputJson,
            _ => string.Empty,
        };
}
