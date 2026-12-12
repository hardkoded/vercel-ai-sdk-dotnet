// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.PrepareMetaResponsesCallOptions.Support;

namespace Vercel.AI.Tests.PrepareMetaResponsesCallOptions;

public sealed class StoredResponsesTests
{
    private const string Id = Prefix + " > stored responses::";

    private static IReadOnlyList<ModelMessage> StoredTurn() =>
        [
            UserMessage,
            Assistant(
                new AssistantReasoningPart("", Options("{\"meta\":{\"itemId\":\"rs_1\"}}")),
                new AssistantTextPart("Fixed.", Options("{\"meta\":{\"itemId\":\"msg_1\"}}"))
            ),
            UserMessage,
        ];

    private static void AssertStoreWarning(IReadOnlyList<CallWarning> warnings)
    {
        var warning = Assert.Single(warnings);
        Assert.Equal("other", warning.Type);
        Assert.Contains(
            "store: true sends earlier assistant text and reasoning as item references",
            warning.Message,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "warns when store is enabled and earlier Meta items are replayed",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Warns_when_store_is_enabled_and_earlier_Meta_items_are_replayed()
    {
        AssertStoreWarning(
            Prepare(
                new LanguageModelCallOptions
                {
                    Prompt = StoredTurn(),
                    ProviderOptions = Options("{\"meta\":{\"store\":true}}"),
                }
            ).Warnings
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "warns when store is enabled under providerOptions.openai",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Warns_when_store_is_enabled_under_providerOptions_openai()
    {
        AssertStoreWarning(
            Prepare(
                new LanguageModelCallOptions
                {
                    Prompt = StoredTurn(),
                    ProviderOptions = Options("{\"openai\":{\"store\":true}}"),
                }
            ).Warnings
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "does not warn with the store default",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Does_not_warn_with_the_store_default()
    {
        Assert.Empty(Prepare(new LanguageModelCallOptions { Prompt = StoredTurn() }).Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "does not warn with previousResponseId",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Does_not_warn_with_previousResponseId()
    {
        Assert.Empty(
            Prepare(
                new LanguageModelCallOptions
                {
                    Prompt = StoredTurn(),
                    ProviderOptions = Options(
                        "{\"meta\":{\"store\":true,\"previousResponseId\":\"resp_1\"}}"
                    ),
                }
            ).Warnings
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "does not warn when no earlier Meta items are replayed",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Does_not_warn_when_no_earlier_Meta_items_are_replayed()
    {
        Assert.Empty(
            Prepare(
                new LanguageModelCallOptions
                {
                    Prompt = [UserMessage, Assistant(new AssistantTextPart("Fixed.")), UserMessage],
                    ProviderOptions = Options("{\"meta\":{\"store\":true}}"),
                }
            ).Warnings
        );
    }
}
