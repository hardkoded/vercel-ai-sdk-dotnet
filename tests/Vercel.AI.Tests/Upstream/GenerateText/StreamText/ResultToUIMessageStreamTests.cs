// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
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
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.toUIMessageStream::should send file content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_file_content()
    {
        var result = ResultStreamTests.Run(ResultStreamTests.FilesModel());

        var chunks = await SingleProviderExecutedToolCallAndResultTests.ReadUiChunks(result);

        var expected = JsonNode.Parse(
            """
            [
              { "type": "start" },
              { "type": "start-step" },
              {
                "mediaType": "text/plain",
                "type": "file",
                "url": "data:text/plain;base64,SGVsbG8gV29ybGQ="
              },
              { "id": "1", "type": "text-start" },
              { "delta": "Hello!", "id": "1", "type": "text-delta" },
              { "id": "1", "type": "text-end" },
              {
                "mediaType": "image/jpeg",
                "type": "file",
                "url": "data:image/jpeg;base64,QkFVRw=="
              },
              { "type": "finish-step" },
              { "finishReason": "stop", "type": "finish" }
            ]
            """
        );
        var actual = new JsonArray(chunks.Select(item => item!.DeepClone()).ToArray());
        Assert.True(JsonNode.DeepEquals(expected, actual), actual.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.toUIMessageStream::should send file content with providerMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_file_content_with_providerMetadata()
    {
        var result = ResultStreamTests.Run(ResultStreamTests.FilesAndProviderMetadataModel());

        var chunks = await SingleProviderExecutedToolCallAndResultTests.ReadUiChunks(result);

        var files = new JsonArray(
            chunks
                .Where(item => item!["type"]!.GetValue<string>() == "file")
                .Select(item => item!.DeepClone())
                .ToArray()
        );
        var expected = JsonNode.Parse(
            """
            [
              {
                "mediaType": "text/plain",
                "providerMetadata": { "testProvider": { "signature": "sig-1" } },
                "type": "file",
                "url": "data:text/plain;base64,SGVsbG8gV29ybGQ="
              },
              {
                "mediaType": "image/jpeg",
                "type": "file",
                "url": "data:image/jpeg;base64,QkFVRw=="
              }
            ]
            """
        );
        Assert.True(JsonNode.DeepEquals(expected, files), files.ToJsonString());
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

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.toUIMessageStream::should send document source content when sendSources is true",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_document_source_content_when_sendSources_is_true()
    {
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new DocumentSourceStreamPart(
                    "doc-123",
                    "application/pdf",
                    "Document Example",
                    "example.pdf",
                    JsonSerializer.SerializeToElement(
                        new { provider = new { custom = "doc-value" } }
                    )
                ),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello from document!"),
                new TextEndStreamPart("1"),
                new DocumentSourceStreamPart(
                    "doc-456",
                    "text/plain",
                    "Text Document",
                    providerMetadata: JsonSerializer.SerializeToElement(
                        new { provider = new { custom = "doc-value2" } }
                    )
                ),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), "stop"),
            },
        };
        var result = new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(new StreamTextOptions { Model = model, Prompt = "test-input" });

        using var body = new MemoryStream();
        await UIMessageStreamResult.WriteAsync(result, body, sendSources: true);

        var chunks = Encoding
            .UTF8.GetString(body.ToArray())
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(frame => frame["data: ".Length..])
            .Where(data => data != "[DONE]")
            .Select(data => JsonNode.Parse(data))
            .ToArray();
        var expected = JsonNode.Parse(
            """
            [
              { "type": "start" },
              { "type": "start-step" },
              {
                "filename": "example.pdf",
                "mediaType": "application/pdf",
                "providerMetadata": { "provider": { "custom": "doc-value" } },
                "sourceId": "doc-123",
                "title": "Document Example",
                "type": "source-document"
              },
              { "id": "1", "type": "text-start" },
              { "delta": "Hello from document!", "id": "1", "type": "text-delta" },
              { "id": "1", "type": "text-end" },
              {
                "mediaType": "text/plain",
                "providerMetadata": { "provider": { "custom": "doc-value2" } },
                "sourceId": "doc-456",
                "title": "Text Document",
                "type": "source-document"
              },
              { "type": "finish-step" },
              { "finishReason": "stop", "type": "finish" }
            ]
            """
        );
        var actual = new JsonArray(chunks);
        Assert.True(JsonNode.DeepEquals(expected, actual), actual.ToJsonString());

        // Not in the upstream test: result.sources holds document sources too (issue #3246).
        Assert.Equal(
            new[] { "doc-123", "doc-456" },
            (await result.Sources).Cast<GeneratedDocumentSource>().Select(source => source.Id)
        );
    }
}
