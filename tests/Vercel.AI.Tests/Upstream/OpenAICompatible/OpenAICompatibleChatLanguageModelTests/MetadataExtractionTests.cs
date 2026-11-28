// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>metadata extraction</c>.</summary>
public sealed class MetadataExtractionTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::metadata extraction::";

    /// <summary>The <c>testMetadataExtractor</c> of the upstream test.</summary>
    private sealed class TestMetadataExtractor : OpenAICompatibleMetadataExtractor
    {
        public override JsonObject? ExtractMetadata(JsonElement parsedBody)
        {
            if (
                parsedBody.ValueKind != JsonValueKind.Object
                || !parsedBody.TryGetProperty("test_field", out var field)
            )
            {
                return null;
            }

            return new JsonObject
            {
                ["test-provider"] = new JsonObject { ["value"] = field.GetString() },
            };
        }

        public override OpenAICompatibleStreamMetadataExtractor CreateStreamExtractor() =>
            new TestStreamExtractor();
    }

    private sealed class TestStreamExtractor : OpenAICompatibleStreamMetadataExtractor
    {
        private string? _accumulatedValue;

        public override void ProcessChunk(JsonElement parsedChunk)
        {
            if (
                parsedChunk.ValueKind == JsonValueKind.Object
                && parsedChunk.TryGetProperty("choices", out var choices)
                && choices.ValueKind == JsonValueKind.Array
                && choices.GetArrayLength() > 0
                && choices[0].TryGetProperty("finish_reason", out var finishReason)
                && finishReason.ValueKind == JsonValueKind.String
                && finishReason.GetString() == "stop"
                && parsedChunk.TryGetProperty("test_field", out var field)
            )
            {
                _accumulatedValue = field.GetString();
            }
        }

        public override JsonObject? BuildMetadata() =>
            string.IsNullOrEmpty(_accumulatedValue)
                ? null
                : new JsonObject
                {
                    ["test-provider"] = new JsonObject { ["value"] = _accumulatedValue },
                };
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should process metadata from complete response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_process_metadata_from_complete_response()
    {
        var handler = JsonBody(
            """
            {
              "id": "chatcmpl-123",
              "object": "chat.completion",
              "created": 1711115037,
              "model": "gpt-5",
              "choices": [{"index": 0, "message": {"role": "assistant"}, "finish_reason": "stop"}],
              "test_field": "test_value"
            }
            """
        );
        var model = Model(handler, "gpt-5", options =>
            options.MetadataExtractor = new TestMetadataExtractor()
        );

        var result = await model.DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson("""{"test-provider":{"value":"test_value"}}""", Node(result.ProviderMetadata));
        AssertJson(
            """{"messages":[{"content":"Hello","role":"user"}],"model":"gpt-5"}""",
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should process metadata from streaming response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_process_metadata_from_streaming_response()
    {
        var handler = Chunks(
            """{"choices":[{"delta":{"content":"Hello"}}]}""",
            """{"choices":[{"finish_reason":"stop"}],"test_field":"test_value"}"""
        );
        var model = Model(handler, "gpt-5", options =>
            options.MetadataExtractor = new TestMetadataExtractor()
        );

        var parts = await Stream(model, TestPrompt());

        var finish = parts.OfType<FinishStreamPart>().First();
        AssertJson("""{"test-provider":{"value":"test_value"}}""", Node(finish.ProviderMetadata));
        AssertJson(
            """{"messages":[{"content":"Hello","role":"user"}],"model":"gpt-5","stream":true}""",
            Body(handler.Body)
        );
    }
}
