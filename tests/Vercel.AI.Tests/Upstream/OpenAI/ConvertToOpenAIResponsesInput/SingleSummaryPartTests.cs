// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertUserAndReasoningSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; assistant messages &gt; reasoning messages (store: false) &gt; single summary part</c>.</summary>
public sealed class SingleSummaryPartTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > single summary part::should convert single reasoning part with text",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_single_reasoning_part_with_text()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "Analyzing the problem step by step",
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
              "summary":[{"type":"summary_text","text":"Analyzing the problem step by step"}]}]
            """,
            result
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > single summary part::should convert single reasoning part with encrypted content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_single_reasoning_part_with_encrypted_content()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "Analyzing the problem step by step",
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
              "summary":[{"type":"summary_text","text":"Analyzing the problem step by step"}]}]
            """,
            result
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > single summary part::should convert single reasoning part with null encrypted content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_single_reasoning_part_with_null_encrypted_content()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "Analyzing the problem step by step",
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
              "summary":[{"type":"summary_text","text":"Analyzing the problem step by step"}]}]
            """,
            result
        );
        Assert.Empty(result.Warnings);
    }
}
