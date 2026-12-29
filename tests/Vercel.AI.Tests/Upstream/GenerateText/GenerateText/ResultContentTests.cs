// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Vercel.AI.Testing;
using static Vercel.AI.Tests.Upstream.GenerateText.ResultToolCallsTests;

namespace Vercel.AI.Tests.Upstream.GenerateText.GenerateText;

/// <summary>Port of <c>generate-text.test.ts</c> &gt; <c>generateText &gt; result.content</c>.</summary>
public sealed class ResultContentTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/generate-text.test.ts::generateText > result.content::";

    [Fact]
    [UpstreamTest(Prefix + "should generate content", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_generate_content()
    {
        using var metadata = JsonDocument.Parse("""{"provider":{"custom":"value"}}""");
        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new TestLanguageModel
                    {
                        OnGenerate = _ => new LanguageModelGenerateResult(
                            new GeneratedContent[]
                            {
                                new GeneratedText("Hello, world!"),
                                new GeneratedSource(
                                    "123",
                                    "https://example.com",
                                    "Example",
                                    metadata.RootElement.Clone()
                                ),
                                new GeneratedFile(new byte[] { 1, 2, 3 }, "image/png"),
                                new GeneratedReasoning(
                                    "I will open the conversation with witty banter."
                                ),
                                new GeneratedToolCall(
                                    "call-1",
                                    "tool1",
                                    """{ "value": "value" }"""
                                ),
                                new GeneratedText("More text"),
                            },
                            FinishReason.Stop,
                            new LanguageModelUsage(3, 10, 13),
                            "stop"
                        ),
                    },
                    Prompt = "prompt",
                    Tools = new[]
                    {
                        Tool.Function(
                            "tool1",
                            null,
                            """{"type":"object","properties":{"value":{"type":"string"}},"required":["value"]}""",
                            (args, _) =>
                            {
                                Assert.Equal("value", args.GetProperty("value").GetString());
                                return Task.FromResult("result1");
                            }
                        ),
                    },
                }
            );

        Assert.Equal(7, result.Content.Count);
        Assert.Equal("Hello, world!", Assert.IsType<GeneratedText>(result.Content[0]).Text);
        var source = Assert.IsType<GeneratedSource>(result.Content[1]);
        Assert.Equal("123", source.Id);
        Assert.Equal("https://example.com", source.Url);
        Assert.Equal("Example", source.Title);
        Assert.Equal(
            "value",
            source.ProviderMetadata!.Value.GetProperty("provider").GetProperty("custom").GetString()
        );
        var filePart = Assert.IsType<GeneratedFileContent>(result.Content[2]);
        Assert.Null(filePart.ProviderMetadata);
        Assert.Equal("AQID", filePart.File.Base64);
        Assert.Equal(new byte[] { 1, 2, 3 }, filePart.File.Data);
        Assert.Equal("image/png", filePart.File.MediaType);
        Assert.Null(filePart.File.ProviderMetadata);
        Assert.Equal(
            "I will open the conversation with witty banter.",
            Assert.IsType<GeneratedReasoning>(result.Content[3]).Text
        );
        var call = Assert.IsType<GeneratedToolCall>(result.Content[4]);
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("tool1", call.ToolName);
        Assert.Equal(
            "value",
            JsonDocument.Parse(call.ArgumentsJson).RootElement.GetProperty("value").GetString()
        );
        Assert.False(call.ProviderExecuted);
        Assert.Null(call.ProviderMetadata);
        Assert.Null(call.Title);
        Assert.Equal("More text", Assert.IsType<GeneratedText>(result.Content[5]).Text);
        var toolResult = Assert.IsType<GeneratedToolResult>(result.Content[6]);
        Assert.Equal("call-1", toolResult.ToolCallId);
        Assert.Equal("tool1", toolResult.ToolName);
        Assert.False(toolResult.Dynamic);
        Assert.Contains("value", toolResult.InputJson);
        Assert.Equal("result1", toolResult.ResultJson);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include reasoning-file in content and exclude from files",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2ebc78b65435926718879f85a1a85687b053c542"
    )]
    public async Task Should_include_reasoning_file_in_content_and_exclude_from_files()
    {
        using var metadata = JsonDocument.Parse("""{"google":{"thoughtSignature":"sig123"}}""");
        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new TestLanguageModel
                    {
                        OnGenerate = _ => new LanguageModelGenerateResult(
                            new GeneratedContent[]
                            {
                                new GeneratedText("Here is a thought image:"),
                                new GeneratedReasoningFile(
                                    new byte[] { 10, 20, 30 },
                                    "image/png",
                                    metadata.RootElement.Clone()
                                ),
                                new GeneratedFile(new byte[] { 40, 50, 60 }, "image/jpeg"),
                            },
                            FinishReason.Stop,
                            new LanguageModelUsage(3, 10, 13),
                            "stop"
                        ),
                    },
                    Prompt = "prompt",
                }
            );

        Assert.Equal(3, result.Content.Count);
        Assert.Equal(
            "Here is a thought image:",
            Assert.IsType<GeneratedText>(result.Content[0]).Text
        );
        var reasoningFile = Assert.IsType<ReasoningFileOutput>(result.Content[1]);
        Assert.Equal(new byte[] { 10, 20, 30 }, reasoningFile.File.Data);
        Assert.Equal("image/png", reasoningFile.File.MediaType);
        Assert.Null(reasoningFile.File.ProviderMetadata);
        Assert.Equal(
            "sig123",
            reasoningFile
                .ProviderMetadata!.Value.GetProperty("google")
                .GetProperty("thoughtSignature")
                .GetString()
        );
        var filePart = Assert.IsType<GeneratedFileContent>(result.Content[2]);
        Assert.Null(filePart.ProviderMetadata);
        var file = filePart.File;
        Assert.Equal(new byte[] { 40, 50, 60 }, file.Data);
        Assert.Equal("image/jpeg", file.MediaType);
        Assert.Null(file.ProviderMetadata);

        var onlyFile = Assert.Single(result.Files);
        Assert.Equal(new byte[] { 40, 50, 60 }, onlyFile.Data);
        Assert.Equal("image/jpeg", onlyFile.MediaType);
        Assert.Null(onlyFile.ProviderMetadata);
    }
}
