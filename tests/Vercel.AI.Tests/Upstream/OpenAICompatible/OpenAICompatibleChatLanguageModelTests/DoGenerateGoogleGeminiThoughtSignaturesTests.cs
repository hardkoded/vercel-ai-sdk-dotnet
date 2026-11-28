// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doGenerate &gt; Google Gemini thought signatures (OpenAI compatibility)</c>.</summary>
public sealed class DoGenerateGoogleGeminiThoughtSignaturesTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > Google Gemini thought signatures (OpenAI compatibility)::";

    [Fact]
    [UpstreamTest(
        Prefix
            + "should parse thought signature from extra_content and include in providerMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_parse_thought_signature_from_extra_content_and_include_in_providerMetadata()
    {
        var handler = JsonResponse(
            toolCalls: """
            [
              {
                "id": "function-call-1",
                "type": "function",
                "function": {"name": "check_flight", "arguments": "{\"flight\":\"AA100\"}"},
                "extra_content": {"google": {"thought_signature": "<Signature A>"}}
              }
            ]
            """
        );
        var options = TestPrompt();
        options.Tools = new[]
        {
            Tool(
                "check_flight",
                "{\"type\":\"object\",\"properties\":{\"flight\":{\"type\":\"string\"}},\"required\":[\"flight\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
            ),
        };

        var result = await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            [
              {
                "input": "{\"flight\":\"AA100\"}",
                "providerMetadata": {"test-provider": {"thoughtSignature": "<Signature A>"}},
                "toolCallId": "function-call-1",
                "toolName": "check_flight",
                "type": "tool-call"
              }
            ]
            """,
            ContentJson(result.Content)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle parallel tool calls with signature only on first call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_parallel_tool_calls_with_signature_only_on_first_call()
    {
        var handler = JsonResponse(
            toolCalls: """
            [
              {
                "id": "function-call-paris",
                "type": "function",
                "function": {"name": "get_current_temperature", "arguments": "{\"location\":\"Paris\"}"},
                "extra_content": {"google": {"thought_signature": "<Signature A>"}}
              },
              {
                "id": "function-call-london",
                "type": "function",
                "function": {"name": "get_current_temperature", "arguments": "{\"location\":\"London\"}"}
              }
            ]
            """
        );
        var options = TestPrompt();
        options.Tools = new[]
        {
            Tool(
                "get_current_temperature",
                "{\"type\":\"object\",\"properties\":{\"location\":{\"type\":\"string\"}},\"required\":[\"location\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
            ),
        };

        var result = await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            [
              {
                "input": "{\"location\":\"Paris\"}",
                "providerMetadata": {"test-provider": {"thoughtSignature": "<Signature A>"}},
                "toolCallId": "function-call-paris",
                "toolName": "get_current_temperature",
                "type": "tool-call"
              },
              {
                "input": "{\"location\":\"London\"}",
                "toolCallId": "function-call-london",
                "toolName": "get_current_temperature",
                "type": "tool-call"
              }
            ]
            """,
            ContentJson(result.Content)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not include providerMetadata when no thought signature is present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_include_providerMetadata_when_no_thought_signature_is_present()
    {
        var handler = JsonResponse(
            toolCalls: """
            [
              {
                "id": "call-1",
                "type": "function",
                "function": {"name": "some_tool", "arguments": "{\"param\":\"value\"}"}
              }
            ]
            """
        );
        var options = TestPrompt();
        options.Tools = new[]
        {
            Tool(
                "some_tool",
                "{\"type\":\"object\",\"properties\":{\"param\":{\"type\":\"string\"}},\"required\":[\"param\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
            ),
        };

        var result = await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            [
              {
                "input": "{\"param\":\"value\"}",
                "toolCallId": "call-1",
                "toolName": "some_tool",
                "type": "tool-call"
              }
            ]
            """,
            ContentJson(result.Content)
        );
    }
}
