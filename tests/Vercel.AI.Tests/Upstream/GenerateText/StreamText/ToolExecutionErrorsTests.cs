// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Vercel.AI.AspNetCore;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.Testing;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; tool execution errors</c>. Only the UI message stream tests are ported here.</summary>
public sealed class ToolExecutionErrorsTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > tool execution errors::";
    private const string RedactPrefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > tool execution errors > redactToolErrors: true::";

    [Fact]
    [UpstreamTest(
        Prefix + "should include tool error part in the full stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_tool_error_part_in_the_full_stream()
    {
        var parts = new List<TextStreamPart>();
        await foreach (var part in Run().Stream())
        {
            parts.Add(part);
        }

        Assert.Equal(
            ["start", "start-step", "tool-call", "tool-error", "finish-step", "finish"],
            parts.Select(part => part.Type)
        );
        var startStep = Assert.IsType<StartStepPart>(parts[1]);
        Assert.Null(startStep.Request.Body);
        Assert.Null(startStep.Request.Messages);
        Assert.Empty(startStep.Warnings);
        var call = Assert.IsType<ToolCallPart>(parts[2]).ToolCall;
        Assert.True(
            JsonElement.DeepEquals(
                JsonDocument.Parse(call.ArgumentsJson).RootElement,
                JsonDocument.Parse("{\"value\":\"value\"}").RootElement
            )
        );
        Assert.False(call.ProviderExecuted);
        Assert.Null(call.ProviderMetadata);
        Assert.Null(call.Title);
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("tool1", call.ToolName);
        var error = Assert.IsType<ToolErrorPart>(parts[3]).Result;
        Assert.False(error.Dynamic);
        Assert.Equal("test error", error.Error!.Message);
        Assert.True(
            JsonElement.DeepEquals(
                JsonDocument.Parse(error.InputJson!).RootElement,
                JsonDocument.Parse("{\"value\":\"value\"}").RootElement
            )
        );
        Assert.Equal("call-1", error.ToolCallId);
        Assert.Equal("tool1", error.ToolName);
        var finishStep = Assert.IsType<StepFinishPart>(parts[4]);
        Assert.Equal(FinishReason.Stop, finishStep.Step.FinishReason);
        Assert.Equal("stop", finishStep.RawFinishReason);
        Assert.Null(finishStep.Step.ProviderMetadata);
        Assert.Null(finishStep.Response.Headers);
        Assert.Equal("id-0", finishStep.Response.Id);
        Assert.Equal("mock-model-id", finishStep.Response.ModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(0), finishStep.Response.Timestamp);
        var performance = finishStep.Step.Performance;
        Assert.Equal(0, performance.EffectiveOutputTokensPerSecond);
        Assert.Equal(0, performance.EffectiveTotalTokensPerSecond);
        Assert.Equal(0, performance.InputTokensPerSecond);
        Assert.Equal(0, performance.OutputTokensPerSecond);
        Assert.Equal(0, performance.ResponseTimeMs);
        Assert.Equal(0, performance.StepTimeMs);
        Assert.Null(performance.TimeBetweenOutputChunksMs);
        Assert.Equal(0, performance.TimeToFirstOutputMs);
        Assert.Equal(0, Assert.Single(performance.ToolExecutionMs, e => e.Key == "call-1").Value);
        var finish = Assert.IsType<FinishPart>(parts[5]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal(global::Vercel.AI.GenerateText.StoppedBy.StopCondition, finish.StoppedBy);
        foreach (var usage in new[] { finishStep.Step.Usage, finish.Usage })
        {
            Assert.Equal(3, usage.InputTokens);
            Assert.Equal(3, usage.NoCacheInputTokens);
            Assert.Null(usage.CacheReadTokens);
            Assert.Null(usage.CacheWriteTokens);
            Assert.Equal(10, usage.OutputTokens);
            Assert.Null(usage.ReasoningTokens);
            Assert.Equal(10, usage.TextTokens);
            Assert.Equal(13, usage.TotalTokens);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add tool-error parts to ui message stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_tool_error_parts_to_ui_message_stream()
    {
        var chunks = await SingleProviderExecutedToolCallAndResultTests.ReadUiChunks(Run());

        var expected = JsonNode.Parse(
            """
            [
              { "type": "start" },
              { "type": "start-step" },
              { "input": { "value": "value" }, "toolCallId": "call-1", "toolName": "tool1", "type": "tool-input-available" },
              { "errorText": "Error: test error", "toolCallId": "call-1", "type": "tool-output-error" },
              { "type": "finish-step" },
              { "finishReason": "stop", "type": "finish" }
            ]
            """
        );
        Assert.True(JsonNode.DeepEquals(expected, chunks), chunks.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        RedactPrefix + "should redact the tool error in toUIMessageStream",
        Coverage = UpstreamCoverage.Covered,
        Commit = "1a94af38c72f7f4c0df39984a170f3b02ae24bdc"
    )]
    public async Task Should_redact_the_tool_error_in_toUIMessageStream()
    {
        var chunks = await SingleProviderExecutedToolCallAndResultTests.ReadUiChunks(
            Run(),
            redactToolErrors: true
        );

        var errors = chunks
            .Where(chunk => (string?)chunk!["type"] == "tool-output-error")
            .ToArray();
        var error = Assert.Single(errors)!;
        Assert.Equal("An error occurred.", (string?)error["errorText"]);
        Assert.Equal("call-1", (string?)error["toolCallId"]);
    }

    [Fact]
    [UpstreamTest(
        RedactPrefix + "should redact the tool error in toUIMessageStreamResponse",
        Coverage = UpstreamCoverage.Covered,
        Commit = "1a94af38c72f7f4c0df39984a170f3b02ae24bdc"
    )]
    public async Task Should_redact_the_tool_error_in_toUIMessageStreamResponse()
    {
        var body = new MemoryStream();
        var context = new DefaultHttpContext();
        context.Response.Body = body;

        await Run().ToUIMessageStreamResult(redactToolErrors: true).ExecuteAsync(context);

        var text = Encoding.UTF8.GetString(body.ToArray());
        Assert.Contains("\"errorText\":\"An error occurred.\"", text, StringComparison.Ordinal);
        Assert.DoesNotContain("test error", text, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        RedactPrefix + "should redact the tool error in pipeUIMessageStreamToResponse",
        Coverage = UpstreamCoverage.Covered,
        Commit = "1a94af38c72f7f4c0df39984a170f3b02ae24bdc"
    )]
    public async Task Should_redact_the_tool_error_in_pipeUIMessageStreamToResponse()
    {
        var mockResponse = new ServerResponse();

        await Run().PipeUIMessageStreamToResponseAsync(mockResponse, redactToolErrors: true);
        await mockResponse.WaitForEndAsync();

        var body = string.Join(string.Empty, mockResponse.GetDecodedChunks());
        Assert.Contains("\"errorText\":\"An error occurred.\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("test error", body, StringComparison.Ordinal);
    }

    private static StreamTextResult Run()
    {
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ResponseMetadataStreamPart(
                    "id-0",
                    "mock-model-id",
                    DateTimeOffset.FromUnixTimeMilliseconds(0)
                ),
                new ToolCallStreamPart("call-1", "tool1", "{ \"value\": \"value\" }"),
                new FinishStreamPart(
                    FinishReason.Stop,
                    new LanguageModelUsage(3, 10, 13, noCacheInputTokens: 3, textTokens: 10),
                    "stop"
                ),
            },
        };
        var tool = Tool.Function(
            "tool1",
            null,
            "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"]}",
            (_, _) => throw new JsError("test error")
        );
        return new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Prompt = "test-input",
                Tools = new[] { tool },
                NowMs = () => 0,
            }
        );
    }
}
