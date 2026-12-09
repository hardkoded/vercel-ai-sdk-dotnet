// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Compaction;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.MessageSupport.MessagesTestSupport;

namespace Vercel.AI.Tests.Upstream.GroupMessageExchanges;

/// <summary>Port of <c>group-message-exchanges.test.ts</c> &gt; <c>groupMessageExchanges</c>.</summary>
public sealed class GroupMessageExchangesTests
{
    private const string Commit = "f4b9fb9cbd7cf8653b3c2c496bd83b2526a57b8c";

    [Fact]
    [UpstreamTest(
        Prefix
            + "group-message-exchanges.test.ts::groupMessageExchanges::groups system, custom, user, assistant, and tool exchanges atomically",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void GroupsSystemCustomUserAssistantAndToolExchangesAtomically()
    {
        ModelMessage[] messages =
        [
            new SystemModelMessage("Be helpful."),
            Assistant(
                new AssistantCustomPart(
                    "openai.compaction",
                    new Dictionary<string, JsonElement>
                    {
                        ["openai"] = JsonSerializer.SerializeToElement(new { itemId = "cmp_1" }),
                    }
                )
            ),
            new UserModelMessage("Inspect a.ts"),
            .. ToolExchange("call-1", "file contents"),
            AssistantText("Looks good."),
        ];

        var exchanges = Ai.GroupMessageExchanges(messages);

        Assert.Equal(
            [
                (MessageExchangeKind.System, 0, 1),
                (MessageExchangeKind.Custom, 1, 2),
                (MessageExchangeKind.User, 2, 3),
                (MessageExchangeKind.ToolExchange, 3, 5),
                (MessageExchangeKind.Assistant, 5, 6),
            ],
            exchanges.Select(e => (e.Kind, e.StartIndex, e.EndIndex))
        );
        Assert.Equal(messages, exchanges.SelectMany(e => e.Messages));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "group-message-exchanges.test.ts::groupMessageExchanges::keeps multi-message tool approval and result flows inside a single tool-exchange",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void KeepsMultiMessageToolApprovalAndResultFlowsInsideASingleToolExchange()
    {
        ModelMessage[] messages =
        [
            new UserModelMessage("Deploy now"),
            Assistant(
                Call("call-deploy", "deploy", "{\"env\":\"prod\"}"),
                new AssistantToolApprovalRequestPart("appr-1", "call-deploy")
            ),
            new ToolModelMessage([Approval("appr-1", true)]),
            Result("call-deploy", "deploy", "deployed"),
        ];

        var exchanges = Ai.GroupMessageExchanges(messages);

        Assert.Equal(2, exchanges.Count);
        Assert.Equal(MessageExchangeKind.ToolExchange, exchanges[1].Kind);
        Assert.Equal(3, exchanges[1].Messages.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "group-message-exchanges.test.ts::groupMessageExchanges::keeps deferred provider-executed tool calls grouped with their later results",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void KeepsDeferredProviderExecutedToolCallsGroupedWithTheirLaterResults()
    {
        ModelMessage[] messages =
        [
            new UserModelMessage("Run programmatic analysis"),
            Assistant(
                Call("ce-1", "code_execution", "{\"code\":\"queryDb()\"}", providerExecuted: true),
                Call("client-1", "queryDb", "{\"sql\":\"SELECT 1\"}")
            ),
            Result("client-1", "queryDb", "1"),
            Assistant(
                AssistantResult("ce-1", "code_execution", "stdout: 1"),
                new AssistantTextPart("Done.")
            ),
        ];

        var exchanges = Ai.GroupMessageExchanges(messages);
        Assert.Equal(2, exchanges.Count);
        Assert.Equal(MessageExchangeKind.ToolExchange, exchanges[1].Kind);
        Assert.Equal(3, exchanges[1].Messages.Count);

        var split = Ai.SplitMessages(
            new SplitMessagesOptions
            {
                Messages = messages,
                KeepRecentExchanges = 1,
                KeepCurrentTurn = false,
            }
        );
        Assert.Equal([messages[0]], split.Older);
        Assert.Equal(messages.Skip(1), split.Recent);
    }
}
