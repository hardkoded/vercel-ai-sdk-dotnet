// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertUserAndReasoningSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; assistant messages &gt; reasoning messages (store: false) &gt; merging and sequencing</c>.</summary>
public sealed class MergingAndSequencingTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > merging and sequencing::should merge consecutive parts with same reasoning ID",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_merge_consecutive_parts_with_same_reasoning_ID()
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
                        // encrypted content is stored in the last summary part
                        new AssistantReasoningPart(
                            "Second reasoning step",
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
            [{"encrypted_content":"encrypted_content_001","id":"reasoning_001",
              "summary":[{"text":"First reasoning step","type":"summary_text"},{"text":"Second reasoning step","type":"summary_text"}],
              "type":"reasoning"}]
            """,
            result
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > merging and sequencing::should drop reasoning parts without encrypted content when store is false",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_drop_reasoning_parts_without_encrypted_content_when_store_is_false()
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
                        new AssistantReasoningPart(
                            "Second reasoning step",
                            Options("""{"openai":{"itemId":"reasoning_001"}}""")
                        ),
                    }
                ),
            },
            store: false
        );

        AssertInput("[]", result);
        AssertWarnings(
            result,
            "Reasoning parts without encrypted content are not supported when store is false. Skipping reasoning parts."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > merging and sequencing::should create separate messages for different reasoning IDs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_separate_messages_for_different_reasoning_IDs()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "First reasoning block",
                            Options(
                                """{"openai":{"itemId":"reasoning_001","reasoningEncryptedContent":"encrypted_content_001"}}"""
                            )
                        ),
                        new AssistantReasoningPart(
                            "Second reasoning block",
                            Options(
                                """{"openai":{"itemId":"reasoning_002","reasoningEncryptedContent":"encrypted_content_002"}}"""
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
               "summary":[{"type":"summary_text","text":"First reasoning block"}]},
             {"type":"reasoning","id":"reasoning_002","encrypted_content":"encrypted_content_002",
               "summary":[{"type":"summary_text","text":"Second reasoning block"}]}]
            """,
            result
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > merging and sequencing::should handle reasoning across multiple assistant messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_reasoning_across_multiple_assistant_messages()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new UserModelMessage("First user question"),
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "First reasoning step (message 1)",
                            Options("""{"openai":{"itemId":"reasoning_001"}}""")
                        ),
                        new AssistantReasoningPart(
                            "Second reasoning step (message 1)",
                            Options("""{"openai":{"itemId":"reasoning_001"}}""")
                        ),
                        new AssistantTextPart("First response"),
                    }
                ),
                new UserModelMessage("Second user question"),
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "First reasoning step (message 2)",
                            Options("""{"openai":{"itemId":"reasoning_002"}}""")
                        ),
                        new AssistantTextPart("Second response"),
                    }
                ),
            },
            store: true
        );

        AssertInput(
            """
            [{"content":[{"text":"First user question","type":"input_text"}],"role":"user"},
             {"id":"reasoning_001","type":"item_reference"},
             {"content":"First response","role":"assistant"},
             {"content":[{"text":"Second user question","type":"input_text"}],"role":"user"},
             {"id":"reasoning_002","type":"item_reference"},
             {"content":"Second response","role":"assistant"}]
            """,
            result
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > merging and sequencing::should handle reasoning across multiple assistant messages #2",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_reasoning_across_multiple_assistant_messages_2()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new UserModelMessage("First user question"),
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "First reasoning step (message 1)",
                            Options("""{"openai":{"itemId":"reasoning_001"}}""")
                        ),
                        new AssistantReasoningPart(
                            "Second reasoning step (message 1)",
                            Options(
                                """{"openai":{"itemId":"reasoning_001","reasoningEncryptedContent":"encrypted_content_001"}}"""
                            )
                        ),
                        new AssistantTextPart("First response"),
                    }
                ),
                new UserModelMessage("Second user question"),
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantReasoningPart(
                            "First reasoning step (message 2)",
                            Options(
                                """{"openai":{"itemId":"reasoning_002","reasoningEncryptedContent":"encrypted_content_002"}}"""
                            )
                        ),
                        new AssistantTextPart("Second response"),
                    }
                ),
            },
            store: false
        );

        AssertInput(
            """
            [{"content":[{"text":"First user question","type":"input_text"}],"role":"user"},
             {"encrypted_content":"encrypted_content_001","id":"reasoning_001",
               "summary":[{"text":"First reasoning step (message 1)","type":"summary_text"},{"text":"Second reasoning step (message 1)","type":"summary_text"}],
               "type":"reasoning"},
             {"content":"First response","role":"assistant"},
             {"content":[{"text":"Second user question","type":"input_text"}],"role":"user"},
             {"encrypted_content":"encrypted_content_002","id":"reasoning_002",
               "summary":[{"text":"First reasoning step (message 2)","type":"summary_text"}],
               "type":"reasoning"},
             {"content":"Second response","role":"assistant"}]
            """,
            result
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages > reasoning messages (store: false) > merging and sequencing::should handle complex reasoning sequences with tool interactions",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_complex_reasoning_sequences_with_tool_interactions()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        // First reasoning block: reasoning, reasoning
                        new AssistantReasoningPart(
                            "Initial analysis step 1",
                            Options(
                                """{"openai":{"itemId":"reasoning_001","reasoningEncryptedContent":"encrypted_content_001"}}"""
                            )
                        ),
                        new AssistantReasoningPart(
                            "Initial analysis step 2",
                            Options(
                                """{"openai":{"itemId":"reasoning_001","reasoningEncryptedContent":"encrypted_content_001"}}"""
                            )
                        ),
                        // First tool interaction: tool-call
                        new AssistantToolCallPart(
                            new GeneratedToolCall(
                                "call_001",
                                "search",
                                """{"query":"initial search"}"""
                            )
                        ),
                    }
                ),
                // Tool result comes as separate message
                new ToolModelMessage(
                    "call_001",
                    "search",
                    """{"results":["result1","result2"]}""",
                    false,
                    outputType: "json"
                ),
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        // Second reasoning block: reasoning, reasoning, reasoning
                        new AssistantReasoningPart(
                            "Processing results step 1",
                            Options(
                                """{"openai":{"itemId":"reasoning_002","reasoningEncryptedContent":"encrypted_content_002"}}"""
                            )
                        ),
                        new AssistantReasoningPart(
                            "Processing results step 2",
                            Options(
                                """{"openai":{"itemId":"reasoning_002","reasoningEncryptedContent":"encrypted_content_002"}}"""
                            )
                        ),
                        new AssistantReasoningPart(
                            "Processing results step 3",
                            Options(
                                """{"openai":{"itemId":"reasoning_002","reasoningEncryptedContent":"encrypted_content_002"}}"""
                            )
                        ),
                        // Second tool interaction: tool-call
                        new AssistantToolCallPart(
                            new GeneratedToolCall(
                                "call_002",
                                "calculator",
                                """{"expression":"2 + 2"}"""
                            )
                        ),
                    }
                ),
                // Second tool result
                new ToolModelMessage(
                    "call_002",
                    "calculator",
                    """{"result":4}""",
                    false,
                    outputType: "json"
                ),
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        // Final text output
                        new AssistantTextPart(
                            "Based on my analysis and calculations, here is the final answer."
                        ),
                    }
                ),
            },
            store: false
        );

        AssertInput(
            """
            [
              {"type":"reasoning","id":"reasoning_001","encrypted_content":"encrypted_content_001",
                "summary":[{"type":"summary_text","text":"Initial analysis step 1"},{"type":"summary_text","text":"Initial analysis step 2"}]},
              {"type":"function_call","call_id":"call_001","name":"search","arguments":"{\"query\":\"initial search\"}"},
              {"type":"function_call_output","call_id":"call_001","output":"{\"results\":[\"result1\",\"result2\"]}"},
              {"type":"reasoning","id":"reasoning_002","encrypted_content":"encrypted_content_002",
                "summary":[{"type":"summary_text","text":"Processing results step 1"},{"type":"summary_text","text":"Processing results step 2"},{"type":"summary_text","text":"Processing results step 3"}]},
              {"type":"function_call","call_id":"call_002","name":"calculator","arguments":"{\"expression\":\"2 + 2\"}"},
              {"type":"function_call_output","call_id":"call_002","output":"{\"result\":4}"},
              {"role":"assistant","content":"Based on my analysis and calculations, here is the final answer."}
            ]
            """,
            result
        );
        Assert.Empty(result.Warnings);
    }
}
