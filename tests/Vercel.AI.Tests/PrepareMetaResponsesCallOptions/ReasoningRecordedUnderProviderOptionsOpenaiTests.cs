// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.PrepareMetaResponsesCallOptions.Support;

namespace Vercel.AI.Tests.PrepareMetaResponsesCallOptions;

public sealed class ReasoningRecordedUnderProviderOptionsOpenaiTests
{
    private const string Id = Prefix + " > reasoning recorded under providerOptions.openai::";

    private static AssistantContentPart PrepareReasoning(string providerOptions)
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                Prompt =
                [
                    Assistant(
                        new AssistantReasoningPart("", Options(providerOptions)),
                        new AssistantTextPart("Done.")
                    ),
                ],
            }
        );

        return PartsOf(result.Options.Prompt[0])[0];
    }

    [Fact]
    [UpstreamTest(
        Id + "adopts reasoning that Meta encrypted",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Adopts_reasoning_that_Meta_encrypted()
    {
        var part = Assert.IsType<AssistantReasoningPart>(
            PrepareReasoning(
                "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":\"Q-PaDgabc\"}}"
            )
        );

        Assert.Equal("", part.Text);
        AssertJson(
            "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":\"Q-PaDgabc\"},\"meta\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":\"Q-PaDgabc\"}}",
            part.ProviderOptions
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "adopts Meta reasoning without an item ID",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Adopts_Meta_reasoning_without_an_item_ID()
    {
        var part = PrepareReasoning("{\"openai\":{\"reasoningEncryptedContent\":\"Q-PaDgabc\"}}");

        var meta = part.ProviderOptions!["meta"];
        Assert.Equal("Q-PaDgabc", meta.GetProperty("reasoningEncryptedContent").GetString());
    }

    [Fact]
    [UpstreamTest(
        Id + "adopts every part of a reasoning item that Meta encrypted",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Adopts_every_part_of_a_reasoning_item_that_Meta_encrypted()
    {
        // A streamed reasoning item with several summary parts carries the encrypted content on its last part only.
        var result = Prepare(
            new LanguageModelCallOptions
            {
                Prompt =
                [
                    Assistant(
                        new AssistantReasoningPart(
                            "First summary.",
                            Options("{\"openai\":{\"itemId\":\"rs_1\"}}")
                        ),
                        new AssistantReasoningPart(
                            "Second summary.",
                            Options(
                                "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":null}}"
                            )
                        ),
                        new AssistantReasoningPart(
                            "Third summary.",
                            Options(
                                "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":\"Q-PaDgabc\"}}"
                            )
                        ),
                        new AssistantReasoningPart(
                            "Summary of another item.",
                            Options("{\"openai\":{\"itemId\":\"rs_2\"}}")
                        ),
                        new AssistantTextPart("Done.")
                    ),
                ],
            }
        );

        var parts = PartsOf(result.Options.Prompt[0]);
        AssertJson(
            "{\"openai\":{\"itemId\":\"rs_1\"},\"meta\":{\"itemId\":\"rs_1\"}}",
            parts[0].ProviderOptions
        );
        AssertJson(
            "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":null},\"meta\":{\"itemId\":\"rs_1\"}}",
            parts[1].ProviderOptions
        );
        AssertJson(
            "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":\"Q-PaDgabc\"},\"meta\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":\"Q-PaDgabc\"}}",
            parts[2].ProviderOptions
        );
        AssertJson("{\"openai\":{\"itemId\":\"rs_2\"}}", parts[3].ProviderOptions);
        Assert.Equal("Done.", Assert.IsType<AssistantTextPart>(parts[4]).Text);
    }

    [Fact]
    [UpstreamTest(
        Id + "leaves reasoning from other providers alone",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Leaves_reasoning_from_other_providers_alone()
    {
        const string options =
            "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":\"gAAAAabc\"}}";

        AssertJson(options, PrepareReasoning(options).ProviderOptions);
    }

    [Fact]
    [UpstreamTest(
        Id + "prefers reasoning recorded under providerOptions.meta",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Prefers_reasoning_recorded_under_providerOptions_meta()
    {
        const string options =
            "{\"meta\":{\"reasoningEncryptedContent\":\"Q-PaDgnew\"},\"openai\":{\"reasoningEncryptedContent\":\"Q-PaDgold\"}}";

        AssertJson(options, PrepareReasoning(options).ProviderOptions);
    }
}
