// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Numerics;
using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.ConvertToOpenAIChatMessages.ConvertToOpenAIChatMessagesSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIChatMessages;

/// <summary>Port of <c>convert-to-openai-chat-messages.test.ts</c> &gt; <c>tool calls</c>.</summary>
public sealed class ToolCallsTests
{
    private const string Prefix =
        "packages/openai/src/chat/convert-to-openai-chat-messages.test.ts::";

    [Fact]
    [UpstreamTest(
        Prefix + "tool calls::should add a prompt cache breakpoint to assistant text content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_a_prompt_cache_breakpoint_to_assistant_text_content()
    {
        var result = Convert(
            new AssistantModelMessage(
                new AssistantContentPart[]
                {
                    new AssistantTextPart("Cached assistant content", Breakpoint()),
                }
            )
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"assistant\",\"content\":[{\"type\":\"text\",\"text\":\"Cached assistant content\",\"prompt_cache_breakpoint\":{\"mode\":\"explicit\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "tool calls::should add a prompt cache breakpoint to tool text content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_a_prompt_cache_breakpoint_to_tool_text_content()
    {
        var result = Convert(
            new ToolModelMessage("cached-tool", "cached-tool", "Cached tool content", false, "text")
            {
                OutputProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                    OpenAITestSupport.Json(
                        "{\"openai\":{\"promptCacheBreakpoint\":{\"mode\":\"explicit\"}}}"
                    )
                ),
            }
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"tool\",\"content\":[{\"type\":\"text\",\"text\":\"Cached tool content\",\"prompt_cache_breakpoint\":{\"mode\":\"explicit\"}}],\"tool_call_id\":\"cached-tool\"}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "tool calls::should stringify arguments to tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_stringify_arguments_to_tool_calls()
    {
        var result = OpenAIChatMessages.Convert(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    null,
                    new[] { new GeneratedToolCall("quux", "thwomp", "{\"foo\":\"bar123\"}") },
                    null
                ),
                new ToolModelMessage("quux", "thwomp", "{\"oof\":\"321rab\"}", false, "json"),
            }
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"assistant\",\"content\":null,\"tool_calls\":[{\"type\":\"function\",\"id\":\"quux\",\"function\":{\"name\":\"thwomp\",\"arguments\":\"{\\\"foo\\\":\\\"bar123\\\"}\"}}]},{\"role\":\"tool\",\"content\":\"{\\\"oof\\\":\\\"321rab\\\"}\",\"tool_call_id\":\"quux\"}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "tool calls::should send empty string content for assistant messages with no tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_empty_string_content_for_assistant_messages_with_no_tool_calls()
    {
        var result = Convert(
            new AssistantModelMessage(
                new AssistantContentPart[] { new AssistantTextPart(string.Empty) }
            )
        );

        OpenAITestSupport.Equal(result.Messages, "[{\"role\":\"assistant\",\"content\":\"\"}]");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "tool calls::should default missing tool call input to an empty object",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_default_missing_tool_call_input_to_an_empty_object()
    {
        var result = Convert(
            new AssistantModelMessage(
                null,
                new[] { new GeneratedToolCall("quux", "thwomp", null!) },
                null
            )
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"assistant\",\"content\":null,\"tool_calls\":[{\"id\":\"quux\",\"type\":\"function\",\"function\":{\"name\":\"thwomp\",\"arguments\":\"{}\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "tool calls::should normalize malformed tool call input and preserve the tool error semantics",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_normalize_malformed_tool_call_input_and_preserve_the_tool_error_semantics()
    {
        var result = OpenAIChatMessages.Convert(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    null,
                    new[] { new GeneratedToolCall("quux", "thwomp", "{\"foo\":\"bar\"") },
                    null
                ),
                new ToolModelMessage(
                    "quux",
                    "thwomp",
                    "Invalid input: JSON parsing failed",
                    true,
                    "error-text"
                ),
            }
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"assistant\",\"content\":null,\"tool_calls\":[{\"id\":\"quux\",\"type\":\"function\",\"function\":{\"name\":\"thwomp\",\"arguments\":\"{}\"}}]},{\"role\":\"tool\",\"tool_call_id\":\"quux\",\"content\":\"{\\\"error\\\":\\\"Invalid input: JSON parsing failed\\\"}\"}]"
        );
    }

    [Theory]
    [InlineData("error-text", "E42", "{\"error\":\"E42\"}")]
    [InlineData("error-json", "{\"code\":\"E42\"}", "{\"error\":{\"code\":\"E42\"}}")]
    [UpstreamTest(
        Prefix + "tool calls::should wrap tool errors $output",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_wrap_tool_errors(string outputType, string value, string expected)
    {
        var result = Convert(new ToolModelMessage("error-tool", "deploy", value, true, outputType));

        var message = Assert.Single(result.Messages)!;
        Assert.Equal("tool", (string?)message["role"]);
        Assert.Equal("error-tool", (string?)message["tool_call_id"]);
        Assert.Equal(expected, (string?)message["content"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "tool calls::should handle different tool output types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_different_tool_output_types()
    {
        var result = Convert(
            new ToolModelMessage(
                new[]
                {
                    new ToolModelMessage("text-tool", "text-tool", "Hello world", false, "text"),
                    new ToolModelMessage(
                        "error-tool",
                        "error-tool",
                        "Something went wrong",
                        true,
                        "error-text"
                    ),
                }
            )
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"content\":\"Hello world\",\"role\":\"tool\",\"tool_call_id\":\"text-tool\"},{\"content\":\"{\\\"error\\\":\\\"Something went wrong\\\"}\",\"role\":\"tool\",\"tool_call_id\":\"error-tool\"}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "tool calls::should preserve pre-serialized string tool arguments",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4ae6986cd8dcebdd31a41317c1cdfafd426c1e66"
    )]
    public void Should_preserve_pre_serialized_string_tool_arguments()
    {
        var result = Convert(
            new AssistantModelMessage(
                null,
                new[] { new GeneratedToolCall("call-1", "getWeather", "{\"city\":\"Tokyo\"}") },
                null
            )
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"assistant\",\"content\":null,\"tool_calls\":[{\"type\":\"function\",\"id\":\"call-1\",\"function\":{\"name\":\"getWeather\",\"arguments\":\"{\\\"city\\\":\\\"Tokyo\\\"}\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "tool calls::should serialize BigInt and circular structures in tool arguments without crashing",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4ae6986cd8dcebdd31a41317c1cdfafd426c1e66",
        Note = "The port's tool call input is JSON text, so the object graph goes through StringifyWithBigIntAndCycles before the converter."
    )]
    public void Should_serialize_BigInt_and_circular_structures_in_tool_arguments_without_crashing()
    {
        var circularArgs = new Dictionary<string, object?>
        {
            ["count"] = BigInteger.Parse("9007199254740993", CultureInfo.InvariantCulture),
        };
        circularArgs["self"] = circularArgs;

        var result = Convert(
            new AssistantModelMessage(
                null,
                new[]
                {
                    new GeneratedToolCall(
                        "call-2",
                        "computeStats",
                        StringifyWithBigIntAndCyclesUtil.StringifyWithBigIntAndCycles(circularArgs)
                    ),
                },
                null
            )
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"assistant\",\"content\":null,\"tool_calls\":[{\"type\":\"function\",\"id\":\"call-2\",\"function\":{\"name\":\"computeStats\",\"arguments\":\"{\\\"count\\\":\\\"9007199254740993\\\",\\\"self\\\":\\\"[Circular]\\\"}\"}}]}]"
        );
    }
}
