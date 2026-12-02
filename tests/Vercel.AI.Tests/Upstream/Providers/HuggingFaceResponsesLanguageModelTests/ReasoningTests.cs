// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.HuggingFace;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.HuggingFaceTestSupport;

namespace Vercel.AI.Tests.HuggingFaceResponsesLanguageModelTests;

/// <summary>Port of <c>huggingface-responses-language-model.test.ts</c> &gt; <c>HuggingFaceResponsesLanguageModel</c> &gt; <c>reasoning</c>.</summary>
public sealed class ReasoningTests
{
    [Fact]
    [UpstreamTest(
        Model + "reasoning::should handle reasoning content in responses",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reasoning_items_precede_the_answer()
    {
        var result = await Generate(
            "{\"output\":[{\"id\":\"reasoning_1\",\"type\":\"reasoning\",\"content\":[{\"type\":\"reasoning_text\",\"text\":\"Let me think about this problem step by step...\"}]},{\"id\":\"msg_after_reasoning\",\"type\":\"message\",\"role\":\"assistant\",\"content\":[{\"type\":\"output_text\",\"text\":\"The answer is 42.\"}]}]}"
        );
        Assert.Equal(2, result.Content.Count);
        var reasoning = Assert.IsType<HuggingFaceReasoning>(result.Content[0]);
        Assert.Equal("Let me think about this problem step by step...", reasoning.Text);
        JsonAssert.Equal(
            reasoning.ProviderMetadata!.Value,
            "{\"huggingface\":{\"itemId\":\"reasoning_1\"}}"
        );
        AssertText(result.Content[1], "The answer is 42.", "msg_after_reasoning");
    }

    [Fact]
    [UpstreamTest(
        Model + "reasoning::should stream reasoning content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reasoning_streams_before_the_answer()
    {
        var parts = await Stream(
            "{\"type\":\"response.created\",\"response\":{\"id\":\"resp_reasoning_stream\",\"object\":\"response\",\"created_at\":1741269019,\"status\":\"in_progress\",\"model\":\"deepseek-ai/DeepSeek-R1\"}}",
            "{\"type\":\"response.output_item.added\",\"output_index\":0,\"item\":{\"id\":\"reasoning_stream\",\"type\":\"reasoning\"},\"sequence_number\":1}",
            "{\"type\":\"response.reasoning_text.delta\",\"item_id\":\"reasoning_stream\",\"output_index\":0,\"content_index\":0,\"delta\":\"Thinking about\",\"sequence_number\":2}",
            "{\"type\":\"response.reasoning_text.delta\",\"item_id\":\"reasoning_stream\",\"output_index\":0,\"content_index\":0,\"delta\":\" the problem...\",\"sequence_number\":3}",
            "{\"type\":\"response.reasoning_text.done\",\"item_id\":\"reasoning_stream\",\"output_index\":0,\"content_index\":0,\"text\":\"Thinking about the problem...\",\"sequence_number\":4}",
            "{\"type\":\"response.output_item.done\",\"output_index\":0,\"item\":{\"id\":\"reasoning_stream\",\"type\":\"reasoning\",\"content\":[{\"type\":\"reasoning_text\",\"text\":\"Thinking about the problem...\"}]},\"sequence_number\":5}",
            "{\"type\":\"response.output_item.added\",\"output_index\":1,\"item\":{\"id\":\"msg_stream\",\"type\":\"message\",\"role\":\"assistant\"},\"sequence_number\":6}",
            "{\"type\":\"response.output_text.delta\",\"item_id\":\"msg_stream\",\"output_index\":1,\"content_index\":0,\"delta\":\"The solution is\",\"sequence_number\":7}",
            "{\"type\":\"response.output_text.delta\",\"item_id\":\"msg_stream\",\"output_index\":1,\"content_index\":0,\"delta\":\" simple.\",\"sequence_number\":8}",
            "{\"type\":\"response.output_item.done\",\"output_index\":1,\"item\":{\"id\":\"msg_stream\",\"type\":\"message\",\"role\":\"assistant\",\"status\":\"completed\",\"content\":[{\"type\":\"output_text\",\"text\":\"The solution is simple.\"}]},\"sequence_number\":9}",
            "{\"type\":\"response.completed\",\"response\":{\"id\":\"resp_reasoning_stream\",\"status\":\"completed\",\"usage\":{\"input_tokens\":10,\"output_tokens\":20,\"total_tokens\":30}},\"sequence_number\":10}"
        );
        Assert.Equal(
            new[]
            {
                "stream-start",
                "response-metadata",
                "reasoning-start",
                "reasoning-delta",
                "reasoning-delta",
                "reasoning-end",
                "text-start",
                "text-delta",
                "text-delta",
                "text-end",
                "finish",
            },
            parts.Select(part => part.Type)
        );
        AssertMetadata(parts[1], "resp_reasoning_stream", "deepseek-ai/DeepSeek-R1");
        var reasoningStart = Assert.IsType<ReasoningStartStreamPart>(parts[2]);
        Assert.Equal("reasoning_stream", reasoningStart.Id);
        JsonAssert.Equal(
            reasoningStart.ProviderMetadata!.Value,
            "{\"huggingface\":{\"itemId\":\"reasoning_stream\"}}"
        );
        Assert.Equal(
            new[] { "Thinking about", " the problem..." },
            parts.OfType<ReasoningDeltaStreamPart>().Select(part => part.Delta)
        );
        Assert.All(parts.OfType<ReasoningDeltaStreamPart>(), part =>
            Assert.Equal("reasoning_stream", part.Id)
        );
        Assert.Equal("reasoning_stream", Assert.IsType<ReasoningEndStreamPart>(parts[5]).Id);
        AssertTextStart(parts[6], "msg_stream");
        Assert.Equal(
            new[] { "The solution is", " simple." },
            parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta)
        );
        Assert.All(parts.OfType<TextDeltaStreamPart>(), part =>
            Assert.Equal("msg_stream", part.Id)
        );
        Assert.Equal("msg_stream", Assert.IsType<TextEndStreamPart>(parts[9]).Id);
        AssertFinish(
            parts[10],
            "resp_reasoning_stream",
            10,
            20,
            "{\"input_tokens\":10,\"output_tokens\":20,\"total_tokens\":30}"
        );
    }
}
