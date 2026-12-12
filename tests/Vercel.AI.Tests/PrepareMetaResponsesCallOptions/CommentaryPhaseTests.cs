// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.PrepareMetaResponsesCallOptions.Support;

namespace Vercel.AI.Tests.PrepareMetaResponsesCallOptions;

public sealed class CommentaryPhaseTests
{
    private const string Id = Prefix + " > commentary phase::";

    private static IReadOnlyList<ModelMessage> PreparePrompt(params ModelMessage[] prompt) =>
        Prepare(new LanguageModelCallOptions { Prompt = prompt }).Options.Prompt;

    private static void AssertParts(string expected, AssistantContentPart part)
    {
        AssertJson(expected, part.ProviderOptions);
    }

    [Fact]
    [UpstreamTest(
        Id + "marks text before a tool call as commentary",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Marks_text_before_a_tool_call_as_commentary()
    {
        var toolCall = new AssistantToolCallPart(ToolCall());
        var prompt = PreparePrompt(
            UserMessage,
            Assistant(new AssistantTextPart("Reading the file."), toolCall)
        );

        var parts = PartsOf(prompt[1]);
        Assert.Equal(2, parts.Count);
        var text = Assert.IsType<AssistantTextPart>(parts[0]);
        Assert.Equal("Reading the file.", text.Text);
        AssertParts("{\"meta\":{\"phase\":\"commentary\"}}", text);
        Assert.Same(toolCall, parts[1]);
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps the other provider options of the text part",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_the_other_provider_options_of_the_text_part()
    {
        var prompt = PreparePrompt(
            Assistant(
                new AssistantTextPart(
                    "Reading the file.",
                    Options(
                        "{\"google\":{\"thoughtSignature\":\"sig\"},\"meta\":{\"itemId\":\"msg_1\"}}"
                    )
                ),
                new AssistantToolCallPart(ToolCall())
            )
        );

        AssertParts(
            "{\"google\":{\"thoughtSignature\":\"sig\"},\"meta\":{\"itemId\":\"msg_1\",\"phase\":\"commentary\"}}",
            PartsOf(prompt[0])[0]
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps a phase that the caller set",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_a_phase_that_the_caller_set()
    {
        var message = Assistant(
            new AssistantTextPart("Done.", Options("{\"meta\":{\"phase\":\"final_answer\"}}")),
            new AssistantToolCallPart(ToolCall())
        );

        Assert.Same(message, PreparePrompt(message)[0]);
    }

    [Fact]
    [UpstreamTest(
        Id + "leaves text without a tool call after it unchanged",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Leaves_text_without_a_tool_call_after_it_unchanged()
    {
        var first = Assistant(new AssistantTextPart("All done, the tests pass."));
        var second = Assistant(
            new AssistantToolCallPart(ToolCall()),
            new AssistantTextPart("Trailing text.")
        );

        var prompt = PreparePrompt(first, second);

        Assert.Same(first, prompt[0]);
        Assert.Same(second, prompt[1]);
    }

    [Fact]
    [UpstreamTest(
        Id + "uses a phase that was recorded under providerOptions.openai",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Uses_a_phase_that_was_recorded_under_providerOptions_openai()
    {
        var toolCall = new AssistantToolCallPart(ToolCall());
        var prompt = PreparePrompt(
            Assistant(
                new AssistantTextPart(
                    "The file is fine.",
                    Options("{\"openai\":{\"phase\":\"final_answer\"}}")
                ),
                toolCall,
                new AssistantTextPart(
                    "Checking one more thing.",
                    Options("{\"openai\":{\"itemId\":\"msg_1\",\"phase\":\"commentary\"}}")
                )
            )
        );

        var parts = PartsOf(prompt[0]);
        AssertParts(
            "{\"openai\":{\"phase\":\"final_answer\"},\"meta\":{\"phase\":\"final_answer\"}}",
            parts[0]
        );
        Assert.Same(toolCall, parts[1]);
        AssertParts(
            "{\"openai\":{\"itemId\":\"msg_1\",\"phase\":\"commentary\"},\"meta\":{\"phase\":\"commentary\"}}",
            parts[2]
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "ignores providerOptions.openai for the phase when providerOptions.meta is set",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Ignores_providerOptions_openai_for_the_phase_when_providerOptions_meta_is_set()
    {
        var prompt = PreparePrompt(
            Assistant(
                new AssistantTextPart(
                    "Reading the file.",
                    Options(
                        "{\"meta\":{\"itemId\":\"msg_1\"},\"openai\":{\"phase\":\"final_answer\"}}"
                    )
                ),
                new AssistantToolCallPart(ToolCall())
            )
        );

        var options = PartsOf(prompt[0])[0].ProviderOptions!["meta"];
        Assert.Equal("msg_1", options.GetProperty("itemId").GetString());
        Assert.Equal("commentary", options.GetProperty("phase").GetString());
    }

    [Fact]
    [UpstreamTest(
        Id + "ignores an unknown phase under providerOptions.openai",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Ignores_an_unknown_phase_under_providerOptions_openai()
    {
        var message = Assistant(
            new AssistantTextPart("Done.", Options("{\"openai\":{\"phase\":\"analysis\"}}"))
        );

        Assert.Same(message, PreparePrompt(message)[0]);
    }

    [Fact]
    [UpstreamTest(
        Id + "marks every text part before the last tool call",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Marks_every_text_part_before_the_last_tool_call()
    {
        var prompt = PreparePrompt(
            Assistant(
                new AssistantTextPart("First."),
                new AssistantToolCallPart(ToolCall()),
                new AssistantTextPart("Second."),
                new AssistantToolCallPart(ToolCall("call_2")),
                new AssistantTextPart("After.")
            )
        );

        Assert.Equal(
            ["commentary", "tool-call", "commentary", "tool-call", null],
            PartsOf(prompt[0]).Select(part => part is AssistantTextPart ? Phase(part) : part.Type)
        );
    }
}
