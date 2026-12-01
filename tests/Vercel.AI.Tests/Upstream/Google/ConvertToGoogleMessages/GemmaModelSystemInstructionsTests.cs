// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using static Vercel.AI.Tests.ConvertToGoogleMessages.ConvertSupport;

namespace Vercel.AI.Tests.ConvertToGoogleMessages;

/// <summary>Port of <c>convert-to-google-messages.test.ts</c> &gt; <c>Gemma model system instructions</c>.</summary>
public sealed class GemmaModelSystemInstructionsTests
{
    private const string Suite = TestFile + "Gemma model system instructions::";

    [Fact]
    [UpstreamTest(
        Suite + "should prepend system instruction to first user message for Gemma models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_prepend_system_instruction_to_first_user_message_for_Gemma_models()
    {
        var prompt = Convert(
            new GoogleMessageOptions { IsGemmaModel = true },
            new GoogleSystemTurn("You are a helpful assistant."),
            User("Hello")
        );

        Assert.Null(prompt.SystemInstruction);
        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"user\",\"parts\":[{\"text\":\"You are a helpful assistant.\\n\\n\"},{\"text\":\"Hello\"}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle multiple system messages for Gemma models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_multiple_system_messages_for_Gemma_models()
    {
        var prompt = Convert(
            new GoogleMessageOptions { IsGemmaModel = true },
            new GoogleSystemTurn("You are helpful."),
            new GoogleSystemTurn("Be concise."),
            User("Hi")
        );

        Assert.Null(prompt.SystemInstruction);
        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"user\",\"parts\":[{\"text\":\"You are helpful.\\n\\nBe concise.\\n\\n\"},{\"text\":\"Hi\"}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should not affect non-Gemma models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_affect_non_Gemma_models()
    {
        var prompt = Convert(
            new GoogleMessageOptions { IsGemmaModel = false },
            new GoogleSystemTurn("You are helpful."),
            User("Hello")
        );

        GoogleTestSupport.JsonEqual(
            prompt.SystemInstruction,
            "{\"parts\":[{\"text\":\"You are helpful.\"}]}"
        );
        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"user\",\"parts\":[{\"text\":\"Hello\"}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle Gemma model with system instruction but no user messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_Gemma_model_with_system_instruction_but_no_user_messages()
    {
        var prompt = Convert(
            new GoogleMessageOptions { IsGemmaModel = true },
            new GoogleSystemTurn("You are helpful.")
        );

        Assert.Empty(prompt.Contents);
        Assert.Null(prompt.SystemInstruction);
    }
}
