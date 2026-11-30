// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertUserAndReasoningSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; assistant messages &gt; reasoning messages (store: false) &gt; error handling</c>.</summary>
public sealed class ErrorHandlingTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > error handling::should warn when reasoning part has no provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_warn_when_reasoning_part_has_no_provider_options()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "This is a reasoning part without any provider options"
                        ),
                    }
                ),
            },
            store: false
        );

        Assert.Empty(result.Input);
        AssertWarnings(
            result,
            "Non-OpenAI reasoning parts are not supported. Skipping reasoning part: {\"type\":\"reasoning\",\"text\":\"This is a reasoning part without any provider options\"}."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > error handling::should warn when reasoning part lacks OpenAI-specific reasoning ID provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_warn_when_reasoning_part_lacks_OpenAI_specific_reasoning_ID_provider_options()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "This is a reasoning part without OpenAI-specific reasoning id provider options",
                            Options(
                                """{"openai":{"reasoning":{"encryptedContent":"encrypted_content_001"}}}"""
                            )
                        ),
                    }
                ),
            },
            store: false
        );

        Assert.Empty(result.Input);
        AssertWarnings(
            result,
            "Non-OpenAI reasoning parts are not supported. Skipping reasoning part: {\"type\":\"reasoning\",\"text\":\"This is a reasoning part without OpenAI-specific reasoning id provider options\",\"providerOptions\":{\"openai\":{\"reasoning\":{\"encryptedContent\":\"encrypted_content_001\"}}}}."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > error handling::should include reasoning without id when itemId is absent but encrypted_content is present",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_include_reasoning_without_id_when_itemId_is_absent_but_encrypted_content_is_present()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        // itemId intentionally omitted: the user stripped it to avoid
                        // "Item with id ... not found" errors from the API
                        new AssistantReasoningPart(
                            "Thinking through the problem",
                            Options(
                                """{"openai":{"reasoningEncryptedContent":"encrypted_reasoning_blob"}}"""
                            )
                        ),
                    }
                ),
            },
            store: false
        );

        AssertInput(
            """
            [{"type":"reasoning","encrypted_content":"encrypted_reasoning_blob",
              "summary":[{"type":"summary_text","text":"Thinking through the problem"}]}]
            """,
            result
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > error handling::should still warn when itemId is absent and encrypted_content is also absent",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_still_warn_when_itemId_is_absent_and_encrypted_content_is_also_absent()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "Some reasoning text",
                            Options("""{"openai":{}}""")
                        ),
                    }
                ),
            },
            store: false
        );

        Assert.Empty(result.Input);
        AssertWarnings(
            result,
            "Non-OpenAI reasoning parts are not supported. Skipping reasoning part: {\"type\":\"reasoning\",\"text\":\"Some reasoning text\",\"providerOptions\":{\"openai\":{}}}."
        );
    }
}
