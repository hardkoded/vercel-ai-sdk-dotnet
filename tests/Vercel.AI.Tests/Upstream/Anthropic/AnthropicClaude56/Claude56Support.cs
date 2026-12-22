// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Anthropic;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicClaude56;

/// <summary>The request and response helpers of <c>anthropic-claude-5-6.test.ts</c>.</summary>
internal static class Claude56Support
{
    public const string TestFile = "packages/anthropic/src/anthropic-claude-5-6.test.ts::";
    public const string Commit = "5d67eaacd453af1d726813e642761b46e748281b";
    public const string Usage = """{"input_tokens":1,"output_tokens":2}""";
    public const string Binding = """{"prefix_mismatch_behavior":"drop_block"}""";

    public static CaptureHandler Respond(string content = "[]", string stopReason = "end_turn") =>
        AnthropicParity.Ok(
            $$"""{"type":"message","content":{{content}},"stop_reason":"{{stopReason}}","usage":{{Usage}}}"""
        );

    public static CaptureHandler StreamBlock(
        string contentBlock,
        string[] deltas,
        string stopReason
    )
    {
        var chunks = new List<string>
        {
            $$$"""{"type":"message_start","message":{"id":"msg","usage":{{{Usage}}}}}""",
            $$$"""{"type":"content_block_start","index":0,"content_block":{{{contentBlock}}}}""",
        };
        chunks.AddRange(
            deltas.Select(delta =>
                $$$"""{"type":"content_block_delta","index":0,"delta":{{{delta}}}}"""
            )
        );
        // Anthropic can omit the block stop when a tool input hits the token limit.
        if (stopReason != "max_tokens")
        {
            chunks.Add("""{"type":"content_block_stop","index":0}""");
        }

        chunks.Add(
            $$$"""{"type":"message_delta","delta":{"stop_reason":"{{{stopReason}}}"},"usage":{{{Usage}}}}"""
        );
        chunks.Add("""{"type":"message_stop"}""");
        var handler = AnthropicParity.Ok(
            string.Concat(chunks.Select(chunk => "data: " + chunk + "\n\n"))
        );
        handler.ContentType = "text/event-stream";
        return handler;
    }

    public static Task<LanguageModelGenerateResult> Generate(
        CaptureHandler handler,
        string modelId,
        LanguageModelCallOptions? options = null
    ) => AnthropicParity.Generate(AnthropicParity.Client(handler), modelId, options);

    public static async Task<List<LanguageModelStreamPart>> Stream(
        CaptureHandler handler,
        string modelId,
        LanguageModelCallOptions options
    )
    {
        var result = await AnthropicParity
            .Client(handler)
            .LanguageModel(modelId)
            .DoStreamAsync(options, CancellationToken.None);
        var parts = new List<LanguageModelStreamPart>();
        await foreach (var part in result)
        {
            parts.Add(part);
        }

        return parts;
    }

    public static JsonNode Body(CaptureHandler handler) => JsonNode.Parse(handler.Body)!;

    public static void AssertJson(string expected, JsonNode? actual) =>
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expected), actual),
            "Expected " + expected + " but was " + actual?.ToJsonString()
        );
}
