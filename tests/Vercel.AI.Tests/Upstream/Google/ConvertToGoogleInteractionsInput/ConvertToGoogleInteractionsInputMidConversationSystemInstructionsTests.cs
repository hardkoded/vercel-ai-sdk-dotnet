// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using S = Vercel.AI.Tests.Upstream.Google.ConvertToGoogleInteractionsInput.ConvertToGoogleInteractionsInputMessageSupport;

namespace Vercel.AI.Tests.Upstream.Google.ConvertToGoogleInteractionsInput;

/// <summary>Port of <c>convert-to-google-interactions-input.test.ts</c> &gt; <c>convertToGoogleInteractionsInput</c> &gt; <c>mid-conversation system instructions</c>.</summary>
public sealed class ConvertToGoogleInteractionsInputMidConversationSystemInstructionsTests
{
    private const string Commit = "d48a06cd03767f8c7dbd45526a2530245700d385";
    private const string Prefix =
        ConvertToGoogleInteractionsInputSupport.Id + "mid-conversation system instructions::";
    private const string EmptySchema = "{\"type\":\"object\",\"properties\":{}}";

    private static UserModelMessage User => new("Hello");

    private static AssistantModelMessage Assistant => new("Hi", null, null);

    private static ConvertToGoogleInteractionsInputResult Convert(
        string? previousInteractionId,
        IReadOnlyList<LanguageModelTool>? tools,
        params ModelMessage[] prompt
    )
    {
        return GoogleInteractionsInput.Convert(prompt, previousInteractionId, null, null, tools);
    }

    private static SystemModelMessage System(string content, string? googleOptionsJson = null)
    {
        return new SystemModelMessage(
            content,
            googleOptionsJson == null
                ? null
                : GoogleTestSupport.ProviderOptions("{\"google\":" + googleOptionsJson + "}")
        );
    }

    private static LanguageModelTool Function(
        string name,
        string? description = null,
        bool omit = false
    )
    {
        var tool = GoogleTestSupport.Function(name, EmptySchema, description);
        return omit
            ? new LanguageModelTool(name, description, tool.InputSchema)
            {
                ProviderOptions = new GoogleInteractionsToolOptions
                {
                    OmitFromRequestTools = true,
                }.ToProviderOptions(),
            }
            : tool;
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps leading instructions separate and merges consecutive updates into one system_input",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_leading_instructions_separate_and_merges_consecutive_updates_into_one_system_input()
    {
        var result = Convert(
            null,
            null,
            System("Baseline one"),
            System("Baseline two"),
            User,
            Assistant,
            System("Use Spanish"),
            System("Be brief"),
            User
        );

        Assert.Equal("Baseline one\n\nBaseline two", result.SystemInstruction);
        GoogleTestSupport.JsonEqual(
            result.Input,
            "[{\"type\":\"user_input\",\"content\":[{\"type\":\"text\",\"text\":\"Hello\"}]},{\"type\":\"model_output\",\"content\":[{\"type\":\"text\",\"text\":\"Hi\"}]},{\"type\":\"system_input\",\"content\":[{\"type\":\"text\",\"text\":\"Use Spanish\"},{\"type\":\"text\",\"text\":\"Be brief\"}]},{\"type\":\"user_input\",\"content\":[{\"type\":\"text\",\"text\":\"Hello\"}]}]"
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "supports an explicit update before the first local user message in a stateful request",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Supports_an_explicit_update_before_the_first_local_user_message_in_a_stateful_request()
    {
        var result = Convert(
            "prior",
            null,
            System("Baseline"),
            System("Use Spanish", "{\"systemInput\":true}"),
            User
        );

        Assert.Equal("Baseline", result.SystemInstruction);
        GoogleTestSupport.JsonEqual(
            result.Input[0],
            "{\"type\":\"system_input\",\"content\":[{\"type\":\"text\",\"text\":\"Use Spanish\"}]}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not promote an update to the baseline after compaction",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Does_not_promote_an_update_to_the_baseline_after_compaction()
    {
        var result = Convert(
            "prior",
            null,
            S.Assistant(S.Text("Hi", "{\"google\":{\"interactionId\":\"prior\"}}")),
            System("Use Spanish"),
            User
        );

        Assert.Null(result.SystemInstruction);
        Assert.Equal(new[] { "system_input", "user_input" }, S.StepTypes(result));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "adds registered function definitions and removes tools by descriptor without requiring text",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Adds_registered_function_definitions_and_removes_tools_by_descriptor_without_requiring_text()
    {
        var result = Convert(
            null,
            [Function("escalate", "Escalate an issue", omit: true), Function("refund", null)],
            System("", "{\"addedTools\":[\"escalate\"],\"removedTools\":[\"refund\"]}"),
            User
        );

        Assert.Null(result.SystemInstruction);
        GoogleTestSupport.JsonEqual(
            result.Input[0],
            "{\"type\":\"system_input\",\"content\":[],\"added_tools\":[{\"type\":\"function\",\"name\":\"escalate\",\"description\":\"Escalate an issue\",\"parameters\":{\"type\":\"object\",\"properties\":{}}}],\"removed_tools\":[{\"type\":\"function\",\"name\":\"refund\"}]}"
        );
    }

    [Theory]
    [InlineData("addedTools")]
    [InlineData("removedTools")]
    [UpstreamTest(
        Prefix + "rejects missing and provider-defined tools in %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Rejects_missing_and_provider_defined_tools(string option)
    {
        var providerDefined = LanguageModelTool.ProviderDefined(
            "google.google_search",
            "search",
            JsonDocument.Parse("{}").RootElement.Clone()
        );
        foreach (var tools in new IReadOnlyList<LanguageModelTool>?[] { null, [providerDefined] })
        {
            var exception = Assert.Throws<UnsupportedFunctionalityException>(() =>
                Convert(null, tools, System("", "{\"" + option + "\":[\"search\"]}"), User)
            );
            Assert.Contains("only registered, active function tools", exception.Functionality);
        }
    }

    public static TheoryData<int> UpdateWithoutFollowingUserMessage => [0, 1, 2];

    [Theory]
    [MemberData(nameof(UpdateWithoutFollowingUserMessage))]
    [UpstreamTest(
        Prefix + "rejects an update without an immediately following user message: %j",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Rejects_an_update_without_an_immediately_following_user_message(int index)
    {
        ModelMessage[][] prompts =
        [
            [User, System("Use Spanish")],
            [User, System("Use Spanish"), Assistant],
            [User, System("Use Spanish"), new ToolModelMessage("call", "test", "result", false)],
        ];

        var exception = Assert.Throws<UnsupportedFunctionalityException>(() =>
            GoogleInteractionsInput.Convert(prompts[index])
        );
        Assert.Contains("must be followed directly by a user message", exception.Functionality);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects empty updates and empty following user messages",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Rejects_empty_updates_and_empty_following_user_messages()
    {
        ModelMessage[][] prompts =
        [
            [User, System(""), User],
            [User, System("Use Spanish"), new UserModelMessage(Array.Empty<UserContentPart>())],
        ];

        foreach (var prompt in prompts)
        {
            var exception = Assert.Throws<UnsupportedFunctionalityException>(() =>
                GoogleInteractionsInput.Convert(prompt)
            );
            Assert.Contains("requires text or tool updates", exception.Functionality);
        }
    }
}
