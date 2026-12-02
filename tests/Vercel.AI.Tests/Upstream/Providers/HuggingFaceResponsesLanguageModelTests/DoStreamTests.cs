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

/// <summary>Port of <c>huggingface-responses-language-model.test.ts</c> &gt; <c>HuggingFaceResponsesLanguageModel &gt; doStream</c>.</summary>
public sealed class DoStreamTests
{
    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > doStream::should forward tool choice none while preserving tool definitions",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_tool_choice_none_while_preserving_tool_definitions()
    {
        var handler = new SseStreamHandler(
            new[]
            {
                "data:{\"type\":\"response.completed\",\"response\":{\"id\":\"resp_test\",\"status\":\"completed\",\"incomplete_details\":null,\"usage\":null},\"sequence_number\":1}\n\n",
            }
        );
        var model = HuggingFaceProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, handler)
            .ResponsesModel("test-model");
        var options = ChatTestSupport.Prompt();
        options.Tools = new[]
        {
            new LanguageModelTool("test", null, ChatTestSupport.Json("{\"type\":\"object\"}")),
        };
        options.ToolChoice = ToolChoice.None;

        await ChatTestSupport.Read(await model.DoStreamAsync(options, CancellationToken.None));

        var body = JsonNode.Parse(handler.Body)!;
        Assert.Equal("none", body["tool_choice"]!.GetValue<string>());
        var tool = Assert.Single(body["tools"]!.AsArray());
        Assert.Equal("function", tool!["type"]!.GetValue<string>());
        Assert.Equal("test", tool["name"]!.GetValue<string>());
        Assert.Equal("object", tool["parameters"]!["type"]!.GetValue<string>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > doStream::handles a truncated stream (with error: %s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_a_truncated_stream_with_error(bool withError)
    {
        var handler = new SseStreamHandler(
            new[]
            {
                "data: {\"type\":\"response.created\",\"response\":{\"id\":\"r1\",\"created_at\":1,\"model\":\"test-model\",\"status\":\"in_progress\"}}\n\n",
                "data: {\"type\":\"response.output_text.delta\",\"item_id\":\"msg1\",\"output_index\":0,\"content_index\":0,\"delta\":\"Partial answer\",\"sequence_number\":1}\n\n",
            }.Concat(withError ? new[] { "data: {invalid-json}\n\n" } : Array.Empty<string>())
        );
        var model = HuggingFaceProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, handler)
            .ResponsesModel("test-model");

        var parts = await ChatTestSupport.Read(
            await model.DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None)
        );

        Assert.Contains(parts.OfType<TextDeltaStreamPart>(), part =>
            part.Delta == "Partial answer"
        );
        Assert.Equal(withError ? 1 : 0, parts.OfType<ErrorStreamPart>().Count());
        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        Assert.Equal(
            withError ? FinishReason.Error : FinishReason.Interrupted,
            finish.FinishReason
        );
        Assert.Null(finish.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Model + "doStream::should stream text deltas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stream_emits_text_deltas()
    {
        var parts = await Stream(
            "{\"type\":\"response.created\",\"response\":{\"id\":\"resp_test\",\"object\":\"response\",\"created_at\":1741269019,\"status\":\"in_progress\",\"model\":\"deepseek-ai/DeepSeek-V3-0324\"}}",
            "{\"type\":\"response.in_progress\",\"response\":{\"id\":\"resp_test\",\"object\":\"response\",\"created_at\":1741269019,\"status\":\"in_progress\"}}",
            "{\"type\":\"response.output_item.added\",\"output_index\":0,\"item\":{\"id\":\"msg_test\",\"type\":\"message\",\"role\":\"assistant\",\"status\":\"in_progress\",\"content\":[]},\"sequence_number\":1}",
            "{\"type\":\"response.output_text.delta\",\"item_id\":\"msg_test\",\"output_index\":0,\"content_index\":0,\"delta\":\"Hello,\",\"sequence_number\":2}",
            "{\"type\":\"response.output_text.delta\",\"item_id\":\"msg_test\",\"output_index\":0,\"content_index\":0,\"delta\":\" World!\",\"sequence_number\":3}",
            "{\"type\":\"response.output_item.done\",\"output_index\":0,\"item\":{\"id\":\"msg_test\",\"type\":\"message\",\"role\":\"assistant\",\"status\":\"completed\",\"content\":[{\"type\":\"output_text\",\"text\":\"Hello, World!\"}]},\"sequence_number\":4}",
            "{\"type\":\"response.completed\",\"response\":{\"id\":\"resp_test\",\"model\":\"deepseek-ai/DeepSeek-V3-0324\",\"object\":\"response\",\"created_at\":1741269112,\"status\":\"completed\",\"incomplete_details\":null,\"usage\":{\"input_tokens\":12,\"output_tokens\":25,\"total_tokens\":37},\"output\":[{\"id\":\"msg_test\",\"type\":\"message\",\"role\":\"assistant\",\"status\":\"completed\",\"content\":[{\"type\":\"output_text\",\"text\":\"Hello, World!\"}]}]},\"sequence_number\":5}"
        );
        Assert.Equal(
            new[]
            {
                "stream-start",
                "response-metadata",
                "text-start",
                "text-delta",
                "text-delta",
                "text-end",
                "finish",
            },
            parts.Select(part => part.Type)
        );
        Assert.Empty(Assert.IsType<StreamStartStreamPart>(parts[0]).Warnings);
        AssertMetadata(parts[1], "resp_test", "deepseek-ai/DeepSeek-V3-0324");
        AssertTextStart(parts[2], "msg_test");
        Assert.Equal(
            new[] { "Hello,", " World!" },
            parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta)
        );
        Assert.All(parts.OfType<TextDeltaStreamPart>(), part => Assert.Equal("msg_test", part.Id));
        Assert.Equal("msg_test", Assert.IsType<TextEndStreamPart>(parts[5]).Id);
        AssertFinish(
            parts[6],
            "resp_test",
            12,
            25,
            "{\"input_tokens\":12,\"output_tokens\":25,\"total_tokens\":37}"
        );
    }

    [Fact]
    [UpstreamTest(
        Model + "doStream::should handle streaming without usage",
        Coverage = UpstreamCoverage.Partial,
        Note = "Input, output, cache, reasoning, and raw usage are null. Total becomes 0 because LanguageModelUsage fills a null total."
    )]
    public async Task Stream_without_usage_leaves_token_counts_unset()
    {
        var parts = await Stream(
            "{\"type\":\"response.output_item.added\",\"output_index\":0,\"item\":{\"id\":\"msg_test\",\"type\":\"message\",\"role\":\"assistant\",\"status\":\"in_progress\"},\"sequence_number\":1}",
            "{\"type\":\"response.output_text.delta\",\"item_id\":\"msg_test\",\"output_index\":0,\"content_index\":0,\"delta\":\"Hi!\",\"sequence_number\":2}",
            "{\"type\":\"response.output_item.done\",\"output_index\":0,\"item\":{\"id\":\"msg_test\",\"type\":\"message\",\"role\":\"assistant\",\"status\":\"completed\"},\"sequence_number\":3}",
            "{\"type\":\"response.completed\",\"response\":{\"id\":\"resp_test\",\"status\":\"completed\",\"incomplete_details\":null,\"usage\":null},\"sequence_number\":4}"
        );
        var usage = parts.OfType<FinishStreamPart>().Single().Usage;
        Assert.Null(usage.InputTokens);
        Assert.Null(usage.OutputTokens);
        Assert.Null(usage.CacheReadTokens);
        Assert.Null(usage.CacheWriteTokens);
        Assert.Null(usage.ReasoningTokens);
        Assert.Null(usage.Raw);
    }

    [Fact]
    [UpstreamTest(
        Model + "doStream::should handle non-message item types",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stream_ignores_non_message_items()
    {
        var parts = await Stream(
            "{\"type\":\"response.output_item.added\",\"output_index\":0,\"item\":{\"id\":\"mcp_test\",\"type\":\"mcp_list_tools\",\"server_label\":\"test\"},\"sequence_number\":1}",
            "{\"type\":\"response.output_item.done\",\"output_index\":0,\"item\":{\"id\":\"mcp_test\",\"type\":\"mcp_list_tools\",\"server_label\":\"test\"},\"sequence_number\":2}",
            "{\"type\":\"response.completed\",\"response\":{\"id\":\"resp_test\",\"status\":\"completed\",\"incomplete_details\":null},\"sequence_number\":3}"
        );
        Assert.Equal(new[] { "stream-start", "finish" }, parts.Select(part => part.Type));
    }

    [Fact]
    [UpstreamTest(
        Model + "doStream::should handle streaming errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stream_reports_an_unparsable_chunk()
    {
        var parts = await Stream(
            "{\"type\":\"response.output_item.added\",\"output_index\":0,\"item\":{\"id\":\"msg_test\",\"type\":\"message\",\"role\":\"assistant\"},\"sequence_number\":1}",
            "invalid json}"
        );
        Assert.Single(parts.OfType<ErrorStreamPart>());
        var finish = parts.OfType<FinishStreamPart>().Single();
        Assert.Equal(FinishReason.Error, finish.FinishReason);
        Assert.Null(finish.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Model + "doStream::preserves $expectedType stream errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stream_errors_become_error_parts()
    {
        foreach (
            var (json, message, expectedType, code) in new[]
            {
                (
                    "{\"type\":\"response.failed\",\"response\":{\"error\":{\"code\":\"429\",\"message\":\"Rate limit reached\"}},\"sequence_number\":1}",
                    "Rate limit reached",
                    "response.failed",
                    "429"
                ),
                (
                    "{\"type\":\"error\",\"code\":\"503\",\"message\":\"Service unavailable\",\"param\":null,\"sequence_number\":1}",
                    "Service unavailable",
                    "error",
                    "503"
                ),
            }
        )
        {
            var parts = await Stream(json);
            var error = parts.OfType<ErrorStreamPart>().Single().Error;
            Assert.NotNull(error);
            Assert.Equal(message, error.Message);
            Assert.Equal(expectedType, error.Type);
            Assert.Equal(code, error.Code);
            JsonAssert.Equal(JsonNode.Parse(json), ((JsonElement)error.Data!).GetRawText());
            var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
            Assert.Equal(FinishReason.Error, finish.FinishReason);
        }
    }

    [Fact]
    [UpstreamTest(
        Model + "doStream::should send correct streaming request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stream_sends_stream_true()
    {
        var capture = new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(
                "{\"type\":\"response.completed\",\"response\":{\"id\":\"resp_test\",\"status\":\"completed\"},\"sequence_number\":1}"
            ),
        };
        await ChatTestSupport.Read(
            (
                await Responses(capture)
                    .DoStreamAsync(
                        new LanguageModelCallOptions
                        {
                            Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                            Temperature = 0.7,
                        },
                        CancellationToken.None
                    )
            )
        );
        JsonAssert.Equal(
            JsonNode.Parse(capture.Requests[0].Body),
            "{\"model\":\"deepseek-ai/DeepSeek-V3-0324\",\"temperature\":0.7,\"stream\":true,\"input\":[{\"role\":\"user\",\"content\":[{\"type\":\"input_text\",\"text\":\"Hello\"}]}]}"
        );
    }
}
