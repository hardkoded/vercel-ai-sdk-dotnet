// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertUserAndReasoningSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; assistant messages &gt; reasoning messages (store: false) &gt; single summary part with empty text</c>.</summary>
public sealed class SingleSummaryPartWithEmptyTextTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > single summary part with empty text::should create empty summary for initial empty text",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_empty_summary_for_initial_empty_text()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        // Empty text should NOT generate a warning when it is the first reasoning part
                        new AssistantReasoningPart(
                            "",
                            Options(
                                """{"openai":{"itemId":"reasoning_001","reasoningEncryptedContent":"encrypted_content_001"}}"""
                            )
                        ),
                    }
                ),
            },
            store: false
        );

        AssertInput(
            """[{"type":"reasoning","id":"reasoning_001","encrypted_content":"encrypted_content_001","summary":[]}]""",
            result
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > single summary part with empty text::should create empty summary for initial empty text with encrypted content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_empty_summary_for_initial_empty_text_with_encrypted_content()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        // Empty text should NOT generate a warning when it is the first reasoning part
                        new AssistantReasoningPart(
                            "",
                            Options(
                                """{"openai":{"itemId":"reasoning_001","reasoningEncryptedContent":"encrypted_content_001"}}"""
                            )
                        ),
                    }
                ),
            },
            store: false
        );

        AssertInput(
            """[{"type":"reasoning","id":"reasoning_001","encrypted_content":"encrypted_content_001","summary":[]}]""",
            result
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > single summary part with empty text::should warn when appending empty text to existing sequence",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_warn_when_appending_empty_text_to_existing_sequence()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "First reasoning step",
                            Options("""{"openai":{"itemId":"reasoning_001"}}""")
                        ),
                        // Empty text generates a warning when appending to an existing reasoning sequence
                        new AssistantReasoningPart(
                            "",
                            Options(
                                """{"openai":{"itemId":"reasoning_001","reasoningEncryptedContent":"encrypted_content_001"}}"""
                            )
                        ),
                    }
                ),
            },
            store: false
        );

        AssertInput(
            """
            [{"type":"reasoning","id":"reasoning_001","encrypted_content":"encrypted_content_001",
              "summary":[{"type":"summary_text","text":"First reasoning step"}]}]
            """,
            result
        );
        AssertWarnings(
            result,
            "Cannot append empty reasoning part to existing reasoning sequence. Skipping reasoning part: {\"type\":\"reasoning\",\"text\":\"\",\"providerOptions\":{\"openai\":{\"itemId\":\"reasoning_001\",\"reasoningEncryptedContent\":\"encrypted_content_001\"}}}."
        );
    }
}
