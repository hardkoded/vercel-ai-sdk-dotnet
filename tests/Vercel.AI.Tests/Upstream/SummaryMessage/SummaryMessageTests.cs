// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Compaction;
using Vercel.AI.GenerateText;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.MessageSupport;
using static Vercel.AI.Tests.Upstream.MessageSupport.MessagesTestSupport;

namespace Vercel.AI.Tests.Upstream.SummaryMessage;

/// <summary>Port of <c>summary-message.test.ts</c> &gt; <c>summary-message</c>.</summary>
public sealed class SummaryMessageTests
{
    private const string Commit = "654dd0d04d9666871f913b08522e7f9d71d8ccb8";

    [Fact]
    [UpstreamTest(
        Prefix
            + "summary-message.test.ts::summary-message::marks and detects a summary message via summary while preserving custom fields and providerOptions",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void MarksAndDetectsASummaryMessageViaSummaryWhilePreservingCustomFieldsAndProviderOptions()
    {
        var providerOptions = new Dictionary<string, System.Text.Json.JsonElement>
        {
            ["anthropic"] = System.Text.Json.JsonSerializer.SerializeToElement(
                new { cacheControl = new { type = "ephemeral" } }
            ),
        };
        var original = new EveUserMessage("Summary so far", "context.compaction")
        {
            ProviderOptions = providerOptions,
        };

        var marked = Ai.MarkSummaryMessage(original);

        Assert.False(Ai.IsSummaryMessage(original));
        Assert.True(Ai.IsSummaryMessage(marked));
        Assert.Equal("context.compaction", marked.Kind);
        Assert.True(marked.Summary);
        Assert.Same(providerOptions, marked.ProviderOptions);
        Assert.Equal(original.Content, marked.Content);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "summary-message.test.ts::summary-message::overwrites summary: false when marking a message as a summary",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void OverwritesSummaryFalseWhenMarkingAMessageAsASummary()
    {
        var original = new UserModelMessage("Earlier summary");
        original.Summary = false;

        var marked = Ai.MarkSummaryMessage(original);

        Assert.False(original.Summary);
        Assert.False(Ai.IsSummaryMessage(original));
        Assert.Equal("user", marked.Role);
        Assert.Equal("Earlier summary", Assert.IsType<TextContentPart>(marked.Content[0]).Text);
        Assert.True(marked.Summary);
        Assert.True(Ai.IsSummaryMessage(marked));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "summary-message.test.ts::summary-message::creates a marked user summary message via createSummaryMessage",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void CreatesAMarkedUserSummaryMessageViaCreateSummaryMessage()
    {
        var summary = Ai.CreateSummaryMessage("Key facts from earlier turns.");

        Assert.Equal("user", summary.Role);
        Assert.Equal(
            "Key facts from earlier turns.",
            Assert.IsType<TextContentPart>(Assert.Single(summary.Content)).Text
        );
        Assert.True(summary.Summary);
        Assert.Null(summary.ProviderOptions);
        Assert.True(Ai.IsSummaryMessage(summary));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "summary-message.test.ts::summary-message::does not forward summary to providers in convertToLanguageModelPrompt",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task DoesNotForwardSummaryToProvidersInConvertToLanguageModelPrompt()
    {
        var summary = Ai.CreateSummaryMessage("Earlier summary");
        var assistantSummary = Ai.MarkSummaryMessage(AssistantText("Assistant summary"));

        var prompt = await LanguageModelPrompts.ConvertToLanguageModelPromptAsync(
            [summary, assistantSummary],
            new Dictionary<string, string>(),
            null
        );

        Assert.Equal(2, prompt.Count);
        var user = Assert.IsType<UserModelMessage>(prompt[0]);
        Assert.Equal(
            "Earlier summary",
            Assert.IsType<TextContentPart>(Assert.Single(user.Content)).Text
        );
        Assert.Null(user.ProviderOptions);
        var assistant = Assert.IsType<AssistantModelMessage>(prompt[1]);
        Assert.Equal("Assistant summary", assistant.Text);
        Assert.Null(assistant.ProviderOptions);
        Assert.NotEqual(true, prompt[0].Summary);
        Assert.NotEqual(true, prompt[1].Summary);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "summary-message.test.ts::summary-message::validates the summary field in modelMessageSchema",
        Coverage = UpstreamCoverage.Partial,
        Commit = Commit,
        Note = "The port has no modelMessageSchema. It checks ValidateModelMessages instead, and a typed bool? Summary cannot hold the non-boolean 'yes', so that rejection case is enforced by the compiler."
    )]
    public void ValidatesTheSummaryFieldInModelMessageSchema()
    {
        var summaryUser = new UserModelMessage("Compacted summary");
        summaryUser.Summary = true;
        var regularAssistant = new AssistantModelMessage("Regular reply", null, null);
        regularAssistant.Summary = false;

        var result = ModelMessageValidation.ValidateModelMessages(
            new ValidateModelMessagesOptions { Messages = [summaryUser, regularAssistant] }
        );

        Assert.True(result.Valid);
        Assert.Empty(result.Issues);
        Assert.True(result.Messages[0].Summary);
        Assert.False(result.Messages[1].Summary);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "summary-message.test.ts::summary-message::preserves summary across cloneModelMessages and pruneMessages",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void PreservesSummaryAcrossCloneModelMessagesAndPruneMessages()
    {
        var summary = Ai.CreateSummaryMessage("Earlier summary");
        var cloned = Vercel.AI.Prompt.CloneModelMessage.CloneModelMessages([summary]);
        Assert.True(cloned[0].Summary);
        Assert.True(Ai.IsSummaryMessage(cloned[0]));

        var pruned = Ai.PruneMessages(
            new PruneMessagesOptions
            {
                Messages = [summary, AssistantText("Answer")],
                Reasoning = PruneReasoning.All,
            }
        );
        Assert.True(pruned[0].Summary);
        Assert.True(Ai.IsSummaryMessage(pruned[0]));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "summary-message.test.ts::summary-message::extracts the latest summary message and removes all marked summaries from remaining messages",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void ExtractsTheLatestSummaryMessageAndRemovesAllMarkedSummariesFromRemainingMessages()
    {
        var olderSummary = Ai.CreateSummaryMessage("Old summary");
        var newerSummary = Ai.CreateSummaryMessage("Newer summary");
        ModelMessage userMsg = new UserModelMessage("Next question");
        ModelMessage assistantMsg = AssistantText("Answer");

        var result = Ai.ExtractSummary<ModelMessage>([
            olderSummary,
            userMsg,
            newerSummary,
            assistantMsg,
        ]);

        Assert.Same(newerSummary, result.Summary);
        Assert.Equal(2, result.SummaryIndex);
        Assert.Equal([userMsg, assistantMsg], result.Messages);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "summary-message.test.ts::summary-message::returns undefined and -1 when no summary messages are present",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void ReturnsUndefinedAndMinus1WhenNoSummaryMessagesArePresent()
    {
        var assistant = AssistantText("Hello");
        assistant.Summary = false;
        ModelMessage[] messages = [new UserModelMessage("Hi"), assistant];

        var result = Ai.ExtractSummary<ModelMessage>(messages);

        Assert.Null(result.Summary);
        Assert.Equal(-1, result.SummaryIndex);
        Assert.Equal(messages, result.Messages);
    }
}
