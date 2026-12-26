// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Meta;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.PrepareMetaResponsesCallOptions.Support;

namespace Vercel.AI.Tests.PrepareMetaResponsesCallOptions;

public sealed class ReasoningRecordedUnderProviderOptionsOpenaiTests
{
    private const string Id = Prefix + " > reasoning recorded under providerOptions.openai::";

    private static PreparedMetaResponsesCallOptions PrepareReasoning(string providerOptions) =>
        Prepare(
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

    private static void AssertSkipped(CallWarning warning)
    {
        Assert.Equal("other", warning.Type);
        Assert.Equal(
            "Skipping reasoning part without Meta encrypted reasoning content.",
            warning.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "adopts reasoning that Meta encrypted",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Adopts_reasoning_that_Meta_encrypted()
    {
        var result = PrepareReasoning(
            "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":\"Q-PaDgabc\"}}"
        );

        var part = Assert.IsType<AssistantReasoningPart>(PartsOf(result.Options.Prompt[0])[0]);
        Assert.Equal("", part.Text);
        AssertJson(
            "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":\"Q-PaDgabc\"},\"meta\":{\"itemId\":\"rs_1\",\"reasoningContent\":null,\"reasoningEncryptedContent\":\"Q-PaDgabc\"}}",
            part.ProviderOptions
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "adopts Meta reasoning without an item ID",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Adopts_Meta_reasoning_without_an_item_ID()
    {
        var result = PrepareReasoning("{\"openai\":{\"reasoningEncryptedContent\":\"Q-PaDgabc\"}}");

        var meta = PartsOf(result.Options.Prompt[0])[0].ProviderOptions!["meta"];
        Assert.Equal("Q-PaDgabc", meta.GetProperty("reasoningEncryptedContent").GetString());
        Assert.Equal(JsonValueKind.Null, meta.GetProperty("reasoningContent").ValueKind);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "adopts every part of a reasoning item that Meta encrypted and skips unrelated reasoning",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Adopts_every_part_of_a_reasoning_item_that_Meta_encrypted_and_skips_unrelated_reasoning()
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
        Assert.Equal(4, parts.Count);
        AssertJson(
            "{\"openai\":{\"itemId\":\"rs_1\"},\"meta\":{\"itemId\":\"rs_1\",\"reasoningContent\":null,\"reasoningSummary\":[{\"type\":\"summary_text\",\"text\":\"First summary.\"}]}}",
            parts[0].ProviderOptions
        );
        AssertJson(
            "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":null},\"meta\":{\"itemId\":\"rs_1\",\"reasoningContent\":null,\"reasoningSummary\":[{\"type\":\"summary_text\",\"text\":\"Second summary.\"}]}}",
            parts[1].ProviderOptions
        );
        AssertJson(
            "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":\"Q-PaDgabc\"},\"meta\":{\"itemId\":\"rs_1\",\"reasoningContent\":null,\"reasoningEncryptedContent\":\"Q-PaDgabc\",\"reasoningSummary\":[{\"type\":\"summary_text\",\"text\":\"Third summary.\"}]}}",
            parts[2].ProviderOptions
        );
        Assert.Equal("Done.", Assert.IsType<AssistantTextPart>(parts[3]).Text);
        AssertSkipped(Assert.Single(result.Warnings));
    }

    [Fact]
    [UpstreamTest(
        Id + "skips reasoning from other providers with a warning",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Skips_reasoning_from_other_providers_with_a_warning()
    {
        var result = PrepareReasoning(
            "{\"openai\":{\"itemId\":\"rs_1\",\"reasoningEncryptedContent\":\"gAAAAabc\"}}"
        );

        var part = Assert.Single(PartsOf(result.Options.Prompt[0]));
        Assert.Equal("Done.", Assert.IsType<AssistantTextPart>(part).Text);
        AssertSkipped(Assert.Single(result.Warnings));
    }

    [Fact]
    [UpstreamTest(
        Id + "prefers reasoning recorded under providerOptions.meta",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Prefers_reasoning_recorded_under_providerOptions_meta()
    {
        var result = PrepareReasoning(
            "{\"meta\":{\"reasoningEncryptedContent\":\"Q-PaDgnew\"},\"openai\":{\"reasoningEncryptedContent\":\"Q-PaDgold\"}}"
        );

        AssertJson(
            "{\"meta\":{\"reasoningContent\":null,\"reasoningEncryptedContent\":\"Q-PaDgnew\"},\"openai\":{\"reasoningEncryptedContent\":\"Q-PaDgold\"}}",
            PartsOf(result.Options.Prompt[0])[0].ProviderOptions
        );
    }
}
