// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.GenerateText;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.MessageSubclassFields;

/// <summary>
/// .NET only. Upstream spreads a message, so custom fields survive <c>pruneMessages</c> and <c>cloneModelMessages</c>.
/// A subclass of a model message keeps its runtime type and fields through both.
/// </summary>
public sealed class MessageSubclassFieldsTests
{
    private sealed class TaggedUser(IReadOnlyList<UserContentPart> content, string tag)
        : UserModelMessage(content)
    {
        public string Tag { get; } = tag;
    }

    private sealed class TaggedAssistant(IReadOnlyList<AssistantContentPart> parts, string tag)
        : AssistantModelMessage(parts)
    {
        public string Tag { get; } = tag;
    }

    private sealed class TaggedTool(
        string toolCallId,
        string toolName,
        IReadOnlyList<UserContentPart> content,
        string tag
    ) : ToolModelMessage(toolCallId, toolName, content)
    {
        public string Tag { get; } = tag;
    }

    private sealed class TaggedSystem(string content, string tag) : SystemModelMessage(content)
    {
        public string Tag { get; } = tag;
    }

    private static FileContentPart File(byte[] bytes) =>
        new("application/octet-stream", null, bytes, null);

    [Fact]
    public void PruneMessagesKeepsTheFieldsOfAnAssistantSubclass()
    {
        var message = new TaggedAssistant(
            [new AssistantReasoningPart("think"), new AssistantTextPart("answer")],
            "a"
        );

        var result = MessagePruning.PruneMessages(
            new PruneMessagesOptions { Messages = [message], Reasoning = PruneReasoning.All }
        );

        var pruned = Assert.IsType<TaggedAssistant>(Assert.Single(result));
        Assert.Equal("a", pruned.Tag);
        Assert.Equal("answer", pruned.Text);
        Assert.Null(pruned.Reasoning);
        Assert.Single(pruned.Parts);
    }

    [Fact]
    public void PruneMessagesKeepsTheFieldsOfAToolSubclassThatCarriesApprovalResponses()
    {
        var tool = new TaggedTool("c1", "t", [new TextContentPart("out")], "t1")
        {
            ApprovalResponses = [new ToolApprovalResponseModelMessage("ap1", true, null, false)],
        };

        var result = MessagePruning.PruneMessages(
            new PruneMessagesOptions { Messages = [tool], EmptyMessages = PruneEmptyMessages.Keep }
        );

        var kept = Assert.IsType<TaggedTool>(Assert.Single(result, m => m is ToolModelMessage));
        Assert.Equal("t1", kept.Tag);
        Assert.Equal("c1", kept.ToolCallId);
        Assert.Empty(kept.ApprovalResponses);
    }

    [Fact]
    public void PruneMessagesKeepsUserAndSystemSubclasses()
    {
        var user = new TaggedUser([new TextContentPart("hi")], "u");
        var system = new TaggedSystem("rules", "s");

        var result = MessagePruning.PruneMessages(
            new PruneMessagesOptions { Messages = [system, user], Reasoning = PruneReasoning.All }
        );

        Assert.Equal("s", Assert.IsType<TaggedSystem>(result[0]).Tag);
        Assert.Equal("u", Assert.IsType<TaggedUser>(result[1]).Tag);
    }

    [Fact]
    public void CloneModelMessagesKeepsTheFieldsOfEveryMessageSubclass()
    {
        var bytes = new byte[] { 1, 2, 3 };
        ModelMessage[] original =
        [
            new TaggedSystem("rules", "s"),
            new TaggedUser([File(bytes)], "u"),
            new TaggedAssistant(
                [new AssistantFilePart("application/octet-stream", null, bytes)],
                "a"
            ),
            new TaggedTool("c1", "t", [File(bytes)], "t"),
        ];

        var clone = Vercel.AI.Prompt.CloneModelMessage.CloneModelMessages(original);

        Assert.Equal("s", Assert.IsType<TaggedSystem>(clone[0]).Tag);
        var user = Assert.IsType<TaggedUser>(clone[1]);
        Assert.Equal("u", user.Tag);
        Assert.NotSame(bytes, Assert.IsType<FileContentPart>(user.Content[0]).Data);
        var assistant = Assert.IsType<TaggedAssistant>(clone[2]);
        Assert.Equal("a", assistant.Tag);
        Assert.NotSame(bytes, Assert.IsType<AssistantFilePart>(assistant.Parts[0]).Data);
        var tool = Assert.IsType<TaggedTool>(clone[3]);
        Assert.Equal("t", tool.Tag);
        Assert.NotSame(original[3], tool);
        Assert.Same(tool, Assert.Single(tool.Results));
        Assert.NotSame(
            bytes,
            Assert
                .IsType<FileContentPart>(
                    Assert.IsType<List<UserContentPart>>(tool.OutputContent!.ToList())[0]
                )
                .Data
        );
    }

    [Fact]
    public void CloneModelMessagesKeepsTheFieldsOfAGroupedToolSubclass()
    {
        var bytes = new byte[] { 1, 2, 3 };
        var grouped = new TaggedGrouped(
            [
                new ToolModelMessage("c1", "t", [File(bytes)]),
                new ToolModelMessage("c2", "t", "x", false),
            ],
            "g"
        );

        var clone = Assert.IsType<TaggedGrouped>(
            Assert.Single(Vercel.AI.Prompt.CloneModelMessage.CloneModelMessages([grouped]))
        );

        Assert.Equal("g", clone.Tag);
        Assert.Equal(2, clone.Results.Count);
        Assert.NotSame(
            bytes,
            Assert.IsType<FileContentPart>(clone.Results[0].OutputContent![0]).Data
        );
    }

    private sealed class TaggedGrouped(IReadOnlyList<ToolModelMessage> results, string tag)
        : ToolModelMessage(results)
    {
        public string Tag { get; } = tag;
    }
}
