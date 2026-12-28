// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.AspNetCore;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; result.toUIMessageStream</c>. Only the tests below are ported.</summary>
public sealed class ResultToUIMessageStreamTests
{
    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.toUIMessageStream::should include tool metadata in ui message stream chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_tool_metadata_in_ui_message_stream_chunks()
    {
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ToolCallStreamPart("call-1", "test-tool", "{ \"value\": \"value\" }"),
                new FinishStreamPart(
                    FinishReason.ToolCalls,
                    new LanguageModelUsage(3, 10, 13),
                    "tool-calls"
                ),
            },
        };
        var tool = Tool.DynamicTool(
            "test-tool",
            null,
            "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false}",
            (_, _) => Task.FromResult("\"result\"")
        );
        tool.Metadata = new Dictionary<string, JsonElement>
        {
            ["clientName"] = JsonSerializer.SerializeToElement("MyMCPClient"),
        };
        var result = new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Tools = new[] { tool },
                Prompt = "test-input",
            }
        );

        var chunks = await SingleProviderExecutedToolCallAndResultTests.ReadUiChunks(result);

        var chunk = chunks.Single(item =>
            item!["type"]!.GetValue<string>() == "tool-input-available"
        );
        var expected = JsonNode.Parse(
            """
            {
              "dynamic": true,
              "input": { "value": "value" },
              "toolCallId": "call-1",
              "toolMetadata": { "clientName": "MyMCPClient" },
              "toolName": "test-tool",
              "type": "tool-input-available"
            }
            """
        );
        Assert.True(JsonNode.DeepEquals(expected, chunk), chunk!.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.toUIMessageStream::should send source content when sendSources is true",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_source_content_when_sendSources_is_true()
    {
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new SourceStreamPart(
                    "123",
                    "https://example.com",
                    "Example",
                    JsonSerializer.SerializeToElement(new { provider = new { custom = "value" } })
                ),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello!"),
                new TextEndStreamPart("1"),
                new SourceStreamPart(
                    "456",
                    "https://example.com/2",
                    "Example 2",
                    JsonSerializer.SerializeToElement(new { provider = new { custom = "value2" } })
                ),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), "stop"),
            },
        };
        var result = new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(new StreamTextOptions { Model = model, Prompt = "prompt" });

        var chunks = new JsonArray();
        await foreach (
            var chunk in result.ToUIMessageStream(new UIMessageStreamOptions { SendSources = true })
        )
        {
            chunks.Add(chunk.DeepClone());
        }

        var expected = JsonNode.Parse(
            """
            [
              { "type": "start" },
              { "type": "start-step" },
              {
                "providerMetadata": { "provider": { "custom": "value" } },
                "sourceId": "123",
                "title": "Example",
                "type": "source-url",
                "url": "https://example.com"
              },
              { "id": "1", "type": "text-start" },
              { "delta": "Hello!", "id": "1", "type": "text-delta" },
              { "id": "1", "type": "text-end" },
              {
                "providerMetadata": { "provider": { "custom": "value2" } },
                "sourceId": "456",
                "title": "Example 2",
                "type": "source-url",
                "url": "https://example.com/2"
              },
              { "type": "finish-step" },
              { "finishReason": "stop", "type": "finish" }
            ]
            """
        );
        Assert.True(JsonNode.DeepEquals(expected, chunks), chunks.ToJsonString());
    }
}
