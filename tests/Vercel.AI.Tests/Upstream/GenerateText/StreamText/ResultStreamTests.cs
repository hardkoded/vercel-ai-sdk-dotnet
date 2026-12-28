// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; result.stream</c>. Only the tests below are ported.</summary>
public sealed class ResultStreamTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.stream::";

    [Fact]
    [UpstreamTest(
        Prefix + "should refine tool input before tool execution, stream parts, and callbacks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_refine_tool_input_before_tool_execution_stream_parts_and_callbacks()
    {
        var modelCallEndEvents = new List<LanguageModelCallEndEvent>();
        var toolExecutionStartEvents = new List<ToolExecutionStartEvent>();
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ToolCallStreamPart("call-1", "tool1", "{ \"value\": \" raw \" }"),
                new FinishStreamPart(
                    FinishReason.ToolCalls,
                    new LanguageModelUsage(3, 10, 13),
                    "tool-calls"
                ),
            },
        };
        var result = new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Tools = new[]
                {
                    Tool.Function(
                        "tool1",
                        null,
                        "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false}",
                        (input, _) =>
                        {
                            Assert.Equal("raw", input.GetProperty("value").GetString());
                            return Task.FromResult(
                                "\"result:" + input.GetProperty("value").GetString() + "\""
                            );
                        }
                    ),
                },
                RefineToolInput = new Dictionary<
                    string,
                    Func<JsonElement, CancellationToken, Task<JsonElement>>
                >
                {
                    ["tool1"] = (input, _) =>
                        Task.FromResult(
                            JsonSerializer.SerializeToElement(
                                new { value = input.GetProperty("value").GetString()!.Trim() }
                            )
                        ),
                },
                OnLanguageModelCallEnd = (@event, _) =>
                {
                    modelCallEndEvents.Add(@event);
                    return Task.CompletedTask;
                },
                OnToolExecutionStart = (@event, _) =>
                {
                    toolExecutionStartEvents.Add(@event);
                    return Task.CompletedTask;
                },
                Prompt = "test-input",
            }
        );

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        var call = Assert.Single(parts.OfType<ToolCallPart>()).ToolCall;
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("tool1", call.ToolName);
        Assert.Equal(
            "{\"value\":\"raw\"}",
            JsonSerializer.Serialize(JsonDocument.Parse(call.ArgumentsJson).RootElement)
        );
        var toolResult = Assert.Single(parts.OfType<ToolResultPart>()).Result;
        Assert.Equal("call-1", toolResult.ToolCallId);
        Assert.Equal("tool1", toolResult.ToolName);
        Assert.Equal(
            "{\"value\":\"raw\"}",
            JsonSerializer.Serialize(JsonDocument.Parse(toolResult.InputJson!).RootElement)
        );
        Assert.Equal("\"result:raw\"", toolResult.OutputJson);
        var callEnd = Assert.IsType<GeneratedToolCall>(modelCallEndEvents[0].Content[0]);
        Assert.Equal(
            "{\"value\":\"raw\"}",
            JsonSerializer.Serialize(JsonDocument.Parse(callEnd.ArgumentsJson).RootElement)
        );
        Assert.Equal(
            "{\"value\":\"raw\"}",
            JsonSerializer.Serialize(
                JsonDocument.Parse(toolExecutionStartEvents[0].ToolCall.ArgumentsJson).RootElement
            )
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should send tool calls", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_tool_calls()
    {
        using var metadata = JsonDocument.Parse("{\"testProvider\":{\"signature\":\"sig\"}}");
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ResponseMetadataStreamPart("id-0", "mock-model-id", DateTimeOffset.UnixEpoch),
                new ToolCallStreamPart(
                    "call-1",
                    "tool1",
                    "{ \"value\": \"value\" }",
                    metadata.RootElement.Clone()
                ),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), "stop"),
            },
        };
        var tool = Tool.Function(
            "tool1",
            null,
            "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false}",
            null
        );
        tool.Title = "Tool 1";
        var result = new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Tools = new[] { tool },
                ToolChoice = ToolChoice.Required,
                Prompt = "test-input",
                NowMs = () => 0,
            }
        );

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        var options = Assert.Single(model.Calls);
        var offered = Assert.Single(options.Tools!);
        Assert.Equal("tool1", offered.Name);
        Assert.Equal("required", options.ToolChoice!.Type);
        var message = Assert.Single(options.Prompt);
        Assert.Equal("user", message.Role);

        Assert.Equal(
            ["start", "start-step", "tool-call", "finish-step", "finish"],
            parts.Select(part => part.Type)
        );
        var call = Assert.IsType<ToolCallPart>(parts[2]).ToolCall;
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("tool1", call.ToolName);
        Assert.Equal("Tool 1", call.Title);
        Assert.False(call.ProviderExecuted);
        Assert.Equal(
            "value",
            JsonDocument.Parse(call.ArgumentsJson).RootElement.GetProperty("value").GetString()
        );
        Assert.Equal(
            "sig",
            call.ProviderMetadata!.Value.GetProperty("testProvider")
                .GetProperty("signature")
                .GetString()
        );
        var finishStep = Assert.IsType<StepFinishPart>(parts[3]);
        Assert.Equal(FinishReason.Stop, finishStep.Step.FinishReason);
        Assert.Equal("stop", finishStep.RawFinishReason);
        Assert.Equal(13, finishStep.Step.Usage.TotalTokens);
        Assert.Equal("id-0", finishStep.Step.Response.Id);
        Assert.Equal("mock-model-id", finishStep.Step.Response.ModelId);
        Assert.Equal(DateTimeOffset.UnixEpoch, finishStep.Step.Response.Timestamp);
        var performance = finishStep.Performance;
        Assert.Equal(0, performance.EffectiveOutputTokensPerSecond);
        Assert.Equal(0, performance.EffectiveTotalTokensPerSecond);
        Assert.Equal(0, performance.InputTokensPerSecond);
        Assert.Equal(0, performance.OutputTokensPerSecond);
        Assert.Equal(0, performance.ResponseTimeMs);
        Assert.Equal(0, performance.StepTimeMs);
        Assert.Equal(0, performance.TimeToFirstOutputMs);
        Assert.Null(performance.TimeBetweenOutputChunksMs);
        Assert.Empty(performance.ToolExecutionMs);
        var finish = Assert.IsType<FinishPart>(parts[4]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal(Vercel.AI.GenerateText.StoppedBy.ToolWithoutExecute, finish.StoppedBy);
        Assert.Equal(13, finish.Usage.TotalTokens);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send reasoning-files",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2ebc78b65435926718879f85a1a85687b053c542"
    )]
    public async Task Should_send_reasoning_files()
    {
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ReasoningFileStreamPart(
                    System.Text.Encoding.UTF8.GetBytes("reasoning-file-data-1"),
                    "image/png"
                ),
                new ReasoningStartStreamPart("1"),
                new ReasoningDeltaStreamPart("1", "Some reasoning text."),
                new ReasoningEndStreamPart("1"),
                new ReasoningFileStreamPart(
                    System.Text.Encoding.UTF8.GetBytes("reasoning-file-data-2"),
                    "image/jpeg",
                    JsonDocument
                        .Parse("{\"testProvider\":{\"signature\":\"rf-sig-1\"}}")
                        .RootElement.Clone()
                ),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello!"),
                new TextEndStreamPart("1"),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), "stop"),
            },
        };
        var result = new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(new StreamTextOptions { Model = model, Prompt = "prompt" });

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        var types = parts.Select(part => part.Type).ToArray();
        Assert.Equal(
            new[]
            {
                "start",
                "start-step",
                "reasoning-file",
                "reasoning-start",
                "reasoning-delta",
                "reasoning-end",
                "reasoning-file",
                "text-start",
                "text-delta",
                "text-end",
            },
            types.Take(10).ToArray()
        );
        Assert.Equal(
            global::Vercel.AI.GenerateText.StoppedBy.Model,
            parts.OfType<FinishPart>().Single().StoppedBy
        );
        var files = parts.OfType<ReasoningFilePart>().ToArray();
        Assert.Equal(2, files.Length);
        Assert.Equal(
            "reasoning-file-data-1",
            System.Text.Encoding.UTF8.GetString(files[0].File.Data)
        );
        Assert.Equal("image/png", files[0].File.MediaType);
        Assert.Null(files[0].ProviderMetadata);
        Assert.Equal(
            "reasoning-file-data-2",
            System.Text.Encoding.UTF8.GetString(files[1].File.Data)
        );
        Assert.Equal("image/jpeg", files[1].File.MediaType);
        Assert.Equal(
            "rf-sig-1",
            files[1]
                .ProviderMetadata!.Value.GetProperty("testProvider")
                .GetProperty("signature")
                .GetString()
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should send text deltas", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_text_deltas()
    {
        var model = new TestLanguageModel("mock-model-id")
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ResponseMetadataStreamPart(
                    "response-id",
                    "response-model-id",
                    DateTimeOffset.FromUnixTimeMilliseconds(5000)
                ),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello"),
                new TextDeltaStreamPart("1", ", "),
                new TextDeltaStreamPart("1", "world!"),
                new TextEndStreamPart("1"),
                new FinishStreamPart(FinishReason.Stop, TestUsage, "stop"),
            },
        };
        var result = Run(model);

        var parts = await ReadAsync(result);

        AssertUserPrompt(model);
        AssertTypes(
            parts,
            "start",
            "start-step",
            "text-start",
            "text-delta",
            "text-delta",
            "text-delta",
            "text-end",
            "finish-step",
            "finish"
        );
        AssertStartStep(parts[1]);
        AssertText(parts, 2, "1", "Hello", ", ", "world!");
        AssertFinish(parts, 7, "response-id", "response-model-id", 5000, zeroGaps: true);
    }

    [Fact]
    [UpstreamTest(Prefix + "should send reasoning deltas", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_reasoning_deltas()
    {
        var model = new TestLanguageModel("mock-model-id")
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ResponseMetadataStreamPart(
                    "id-0",
                    "mock-model-id",
                    DateTimeOffset.FromUnixTimeMilliseconds(0)
                ),
                new ReasoningStartStreamPart("1"),
                new ReasoningDeltaStreamPart("1", "I will open the conversation"),
                new ReasoningDeltaStreamPart("1", " with witty banter."),
                new ReasoningDeltaStreamPart("1", "", Signature("1234567890")),
                new ReasoningEndStreamPart("1"),
                new ReasoningStartStreamPart(
                    "2",
                    Metadata("{\"testProvider\":{\"redactedData\":\"redacted-reasoning-data\"}}")
                ),
                new ReasoningEndStreamPart("2"),
                new ReasoningStartStreamPart("3"),
                new ReasoningDeltaStreamPart("3", " Once the user has relaxed,"),
                new ReasoningDeltaStreamPart("3", " I will pry for valuable information."),
                new ReasoningEndStreamPart("3", Signature("1234567890")),
                new ReasoningStartStreamPart("4", Signature("1234567890")),
                new ReasoningDeltaStreamPart("4", " I need to think about"),
                new ReasoningDeltaStreamPart("4", " this problem carefully."),
                new ReasoningStartStreamPart("5", Signature("1234567890")),
                new ReasoningDeltaStreamPart("5", " The best solution"),
                new ReasoningDeltaStreamPart("5", " requires careful"),
                new ReasoningDeltaStreamPart("5", " consideration of all factors."),
                new ReasoningEndStreamPart("4", Signature("0987654321")),
                new ReasoningEndStreamPart("5", Signature("0987654321")),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hi"),
                new TextDeltaStreamPart("1", " there!"),
                new TextEndStreamPart("1", null, Signature("0987654321")),
                new FinishStreamPart(FinishReason.Stop, TestUsage, "stop"),
            },
        };

        var parts = await ReadAsync(Run(model));

        AssertTypes(
            parts,
            "start",
            "start-step",
            "reasoning-start",
            "reasoning-delta",
            "reasoning-delta",
            "reasoning-delta",
            "reasoning-end",
            "reasoning-start",
            "reasoning-end",
            "reasoning-start",
            "reasoning-delta",
            "reasoning-delta",
            "reasoning-end",
            "reasoning-start",
            "reasoning-delta",
            "reasoning-delta",
            "reasoning-start",
            "reasoning-delta",
            "reasoning-delta",
            "reasoning-delta",
            "reasoning-end",
            "reasoning-end",
            "text-start",
            "text-delta",
            "text-delta",
            "text-end",
            "finish-step",
            "finish"
        );
        AssertStartStep(parts[1]);
        AssertReasoningStart(parts[2], "1", null);
        AssertReasoningDelta(parts[3], "1", "I will open the conversation", null);
        AssertReasoningDelta(parts[4], "1", " with witty banter.", null);
        AssertReasoningDelta(parts[5], "1", "", "1234567890");
        AssertReasoningEnd(parts[6], "1", null);
        var redacted = Assert.IsType<ReasoningStartPart>(parts[7]);
        Assert.Equal("2", redacted.Id);
        Assert.Equal(
            "redacted-reasoning-data",
            redacted
                .ProviderMetadata!.Value.GetProperty("testProvider")
                .GetProperty("redactedData")
                .GetString()
        );
        AssertReasoningEnd(parts[8], "2", null);
        AssertReasoningStart(parts[9], "3", null);
        AssertReasoningDelta(parts[10], "3", " Once the user has relaxed,", null);
        AssertReasoningDelta(parts[11], "3", " I will pry for valuable information.", null);
        AssertReasoningEnd(parts[12], "3", "1234567890");
        AssertReasoningStart(parts[13], "4", "1234567890");
        AssertReasoningDelta(parts[14], "4", " I need to think about", null);
        AssertReasoningDelta(parts[15], "4", " this problem carefully.", null);
        AssertReasoningStart(parts[16], "5", "1234567890");
        AssertReasoningDelta(parts[17], "5", " The best solution", null);
        AssertReasoningDelta(parts[18], "5", " requires careful", null);
        AssertReasoningDelta(parts[19], "5", " consideration of all factors.", null);
        AssertReasoningEnd(parts[20], "4", "0987654321");
        AssertReasoningEnd(parts[21], "5", "0987654321");
        Assert.Equal("1", Assert.IsType<TextStartPart>(parts[22]).Id);
        AssertTextDelta(parts[23], "1", "Hi");
        AssertTextDelta(parts[24], "1", " there!");
        var textEnd = Assert.IsType<TextEndPart>(parts[25]);
        Assert.Equal("1", textEnd.Id);
        Assert.Equal(
            "0987654321",
            textEnd
                .ProviderMetadata!.Value.GetProperty("testProvider")
                .GetProperty("signature")
                .GetString()
        );
        AssertFinish(parts, 26, "id-0", "mock-model-id", 0, zeroGaps: true);
    }

    [Fact]
    [UpstreamTest(Prefix + "should send sources", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_sources()
    {
        var model = new TestLanguageModel("mock-model-id")
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ResponseMetadataStreamPart(
                    "id-0",
                    "mock-model-id",
                    DateTimeOffset.FromUnixTimeMilliseconds(0)
                ),
                new SourceStreamPart(
                    "123",
                    "https://example.com",
                    "Example",
                    Metadata("{\"provider\":{\"custom\":\"value\"}}")
                ),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello!"),
                new TextEndStreamPart("1"),
                new SourceStreamPart(
                    "456",
                    "https://example.com/2",
                    "Example 2",
                    Metadata("{\"provider\":{\"custom\":\"value2\"}}")
                ),
                new FinishStreamPart(FinishReason.Stop, TestUsage, "stop"),
            },
        };

        var parts = await ReadAsync(Run(model));

        AssertTypes(
            parts,
            "start",
            "start-step",
            "source",
            "text-start",
            "text-delta",
            "text-end",
            "source",
            "finish-step",
            "finish"
        );
        AssertStartStep(parts[1]);
        var first = Assert.IsType<SourcePart>(parts[2]).Source;
        Assert.Equal("123", first.Id);
        Assert.Equal("Example", first.Title);
        Assert.Equal("https://example.com", first.Url);
        Assert.Equal(
            "value",
            first.ProviderMetadata!.Value.GetProperty("provider").GetProperty("custom").GetString()
        );
        Assert.Equal("1", Assert.IsType<TextStartPart>(parts[3]).Id);
        AssertTextDelta(parts[4], "1", "Hello!");
        Assert.Equal("1", Assert.IsType<TextEndPart>(parts[5]).Id);
        var second = Assert.IsType<SourcePart>(parts[6]).Source;
        Assert.Equal("456", second.Id);
        Assert.Equal("Example 2", second.Title);
        Assert.Equal("https://example.com/2", second.Url);
        Assert.Equal(
            "value2",
            second.ProviderMetadata!.Value.GetProperty("provider").GetProperty("custom").GetString()
        );
        AssertFinish(parts, 7, "id-0", "mock-model-id", 0, zeroGaps: false);
    }

    [Fact]
    [UpstreamTest(Prefix + "should send files", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_files()
    {
        var model = FilesModel();

        var parts = await ReadAsync(Run(model, generateId: () => "id-0"));

        AssertTypes(
            parts,
            "start",
            "start-step",
            "file",
            "text-start",
            "text-delta",
            "text-end",
            "file",
            "finish-step",
            "finish"
        );
        AssertStartStep(parts[1]);
        AssertFile(parts[2], "SGVsbG8gV29ybGQ=", "text/plain");
        Assert.Equal("1", Assert.IsType<TextStartPart>(parts[3]).Id);
        AssertTextDelta(parts[4], "1", "Hello!");
        Assert.Equal("1", Assert.IsType<TextEndPart>(parts[5]).Id);
        AssertFile(parts[6], "QkFVRw==", "image/jpeg");
        AssertFinish(parts, 7, "id-0", "mock-model-id", 0, zeroGaps: true);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send files with providerMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_files_with_providerMetadata()
    {
        var parts = await ReadAsync(Run(FilesAndProviderMetadataModel()));

        var files = parts.OfType<FilePart>().ToList();
        Assert.Equal(2, files.Count);
        Assert.Equal("SGVsbG8gV29ybGQ=", files[0].File.Base64);
        Assert.Equal("text/plain", files[0].File.MediaType);
        Assert.Null(files[0].File.ProviderMetadata);
        Assert.Equal(
            "{\"testProvider\":{\"signature\":\"sig-1\"}}",
            files[0].ProviderMetadata!.Value.GetRawText()
        );
        Assert.Equal("QkFVRw==", files[1].File.Base64);
        Assert.Equal("image/jpeg", files[1].File.MediaType);
        Assert.Null(files[1].File.ProviderMetadata);
        Assert.Null(files[1].ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(Prefix + "should send custom parts", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_custom_parts()
    {
        var model = new TestLanguageModel("mock-model-id")
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ResponseMetadataStreamPart(
                    "id-0",
                    "mock-model-id",
                    DateTimeOffset.FromUnixTimeMilliseconds(0)
                ),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello!"),
                new TextEndStreamPart("1"),
                new CustomStreamPart(
                    "openai.compaction",
                    Metadata("{\"openai\":{\"itemId\":\"cmp_123\"}}")
                ),
                new FinishStreamPart(FinishReason.Stop, TestUsage, "stop"),
            },
        };

        var parts = await ReadAsync(Run(model));

        AssertTypes(
            parts,
            "start",
            "start-step",
            "text-start",
            "text-delta",
            "text-end",
            "custom",
            "finish-step",
            "finish"
        );
        AssertStartStep(parts[1]);
        Assert.Equal("1", Assert.IsType<TextStartPart>(parts[2]).Id);
        AssertTextDelta(parts[3], "1", "Hello!");
        Assert.Equal("1", Assert.IsType<TextEndPart>(parts[4]).Id);
        var custom = Assert.IsType<CustomPart>(parts[5]);
        Assert.Equal("openai.compaction", custom.Kind);
        Assert.Equal(
            "cmp_123",
            custom.ProviderMetadata!.Value.GetProperty("openai").GetProperty("itemId").GetString()
        );
        AssertFinish(parts, 6, "id-0", "mock-model-id", 0, zeroGaps: false);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use fallback response metadata when response metadata is not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_fallback_response_metadata_when_response_metadata_is_not_provided()
    {
        var model = new TestLanguageModel("mock-model-id")
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello"),
                new TextDeltaStreamPart("1", ", "),
                new TextDeltaStreamPart("1", "world!"),
                new TextEndStreamPart("1"),
                new FinishStreamPart(FinishReason.Stop, TestUsage, "stop"),
            },
        };
        var result = Run(model, generateId: () => "id-2000");

        var parts = await ReadAsync(result);

        AssertUserPrompt(model);
        AssertTypes(
            parts,
            "start",
            "start-step",
            "text-start",
            "text-delta",
            "text-delta",
            "text-delta",
            "text-end",
            "finish-step",
            "finish"
        );
        AssertStartStep(parts[1]);
        AssertText(parts, 2, "1", "Hello", ", ", "world!");
        AssertFinish(parts, 7, "id-2000", "mock-model-id", 0, zeroGaps: true);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should filter out empty text deltas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_filter_out_empty_text_deltas()
    {
        var parts = await ReadAsync(Run(EmptyDeltaModel()));

        AssertTypes(
            parts,
            "start",
            "start-step",
            "text-start",
            "text-delta",
            "text-delta",
            "text-delta",
            "text-end",
            "finish-step",
            "finish"
        );
        AssertStartStep(parts[1]);
        AssertText(parts, 2, "1", "Hello", ", ", "world!");
        AssertFinish(parts, 7, "id-0", "mock-model-id", 0, zeroGaps: true);
    }

    internal static TestLanguageModel EmptyDeltaModel() =>
        new("mock-model-id")
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ResponseMetadataStreamPart(
                    "id-0",
                    "mock-model-id",
                    DateTimeOffset.FromUnixTimeMilliseconds(0)
                ),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", ""),
                new TextDeltaStreamPart("1", "Hello"),
                new TextDeltaStreamPart("1", ""),
                new TextDeltaStreamPart("1", ", "),
                new TextDeltaStreamPart("1", ""),
                new TextDeltaStreamPart("1", "world!"),
                new TextDeltaStreamPart("1", ""),
                new TextEndStreamPart("1"),
                new FinishStreamPart(FinishReason.Stop, TestUsage, "stop"),
            },
        };

    // Upstream's modelWithFiles.
    internal static TestLanguageModel FilesModel() =>
        new("mock-model-id")
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new FileStreamPart("Hello World"u8.ToArray(), "text/plain"),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello!"),
                new TextEndStreamPart("1"),
                new FileStreamPart(Convert.FromBase64String("QkFVRw=="), "image/jpeg"),
                new FinishStreamPart(FinishReason.Stop, TestUsage, "stop"),
            },
        };

    // Upstream's modelWithFilesAndProviderMetadata. A stream part holds bytes here, so "Hello World" is passed as
    // bytes where upstream passes it as the data string.
    internal static TestLanguageModel FilesAndProviderMetadataModel() =>
        new("mock-model-id")
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new FileStreamPart(
                    "Hello World"u8.ToArray(),
                    "text/plain",
                    Metadata("{\"testProvider\":{\"signature\":\"sig-1\"}}")
                ),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello!"),
                new TextEndStreamPart("1"),
                new FileStreamPart(Convert.FromBase64String("QkFVRw=="), "image/jpeg"),
                new FinishStreamPart(FinishReason.Stop, TestUsage, "stop"),
            },
        };

    internal static StreamTextResult Run(
        TestLanguageModel model,
        Func<string>? generateId = null
    ) =>
        new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Prompt = "test-input",
                GenerateId = generateId,
                NowMs = () => 0,
                CurrentDate = () => DateTimeOffset.FromUnixTimeMilliseconds(0),
            }
        );

    private static readonly LanguageModelUsage TestUsage = new(
        3,
        10,
        13,
        noCacheInputTokens: 3,
        textTokens: 10
    );

    private static async Task<List<TextStreamPart>> ReadAsync(StreamTextResult result)
    {
        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        return parts;
    }

    private static JsonElement Metadata(string json) =>
        JsonDocument.Parse(json).RootElement.Clone();

    private static JsonElement Signature(string signature) =>
        Metadata("{\"testProvider\":{\"signature\":\"" + signature + "\"}}");

    private static void AssertUserPrompt(TestLanguageModel model)
    {
        var user = Assert.IsType<UserModelMessage>(
            Assert.Single(Assert.Single(model.Calls).Prompt)
        );
        Assert.Equal(
            "test-input",
            Assert.IsType<TextContentPart>(Assert.Single(user.Content)).Text
        );
    }

    private static void AssertTypes(List<TextStreamPart> parts, params string[] types) =>
        Assert.Equal(types, parts.Select(part => part.Type).ToArray());

    private static void AssertStartStep(TextStreamPart part)
    {
        var startStep = Assert.IsType<StartStepPart>(part);
        Assert.Null(startStep.Request.Body);
        Assert.Null(startStep.Request.Messages);
        Assert.Empty(startStep.Warnings);
    }

    private static void AssertText(
        List<TextStreamPart> parts,
        int startIndex,
        string id,
        params string[] deltas
    )
    {
        Assert.Equal(id, Assert.IsType<TextStartPart>(parts[startIndex]).Id);
        for (var i = 0; i < deltas.Length; i++)
        {
            AssertTextDelta(parts[startIndex + 1 + i], id, deltas[i]);
        }

        Assert.Equal(id, Assert.IsType<TextEndPart>(parts[startIndex + 1 + deltas.Length]).Id);
    }

    private static void AssertFile(TextStreamPart part, string base64, string mediaType)
    {
        var file = Assert.IsType<FilePart>(part);
        Assert.Equal(base64, file.File.Base64);
        Assert.Equal(mediaType, file.File.MediaType);
        Assert.Null(file.File.ProviderMetadata);
        Assert.Null(file.ProviderMetadata);
    }

    private static void AssertTextDelta(TextStreamPart part, string id, string text)
    {
        var delta = Assert.IsType<TextDeltaPart>(part);
        Assert.Equal(id, delta.Id);
        Assert.Equal(text, delta.Text);
        Assert.Null(delta.ProviderMetadata);
    }

    private static void AssertReasoningStart(TextStreamPart part, string id, string? signature)
    {
        var start = Assert.IsType<ReasoningStartPart>(part);
        Assert.Equal(id, start.Id);
        AssertSignature(start.ProviderMetadata, signature);
    }

    private static void AssertReasoningDelta(
        TextStreamPart part,
        string id,
        string text,
        string? signature
    )
    {
        var delta = Assert.IsType<ReasoningDeltaPart>(part);
        Assert.Equal(id, delta.Id);
        Assert.Equal(text, delta.Text);
        AssertSignature(delta.ProviderMetadata, signature);
    }

    private static void AssertReasoningEnd(TextStreamPart part, string id, string? signature)
    {
        var end = Assert.IsType<ReasoningEndPart>(part);
        Assert.Equal(id, end.Id);
        AssertSignature(end.ProviderMetadata, signature);
    }

    private static void AssertSignature(JsonElement? metadata, string? signature)
    {
        if (signature == null)
        {
            Assert.Null(metadata);
            return;
        }

        Assert.Equal(
            signature,
            metadata!.Value.GetProperty("testProvider").GetProperty("signature").GetString()
        );
    }

    // The finish-step and finish parts. zeroGaps: the step had two or more output chunks, so the gap statistics are all zero.
    private static void AssertFinish(
        List<TextStreamPart> parts,
        int finishStepIndex,
        string id,
        string modelId,
        long timestampMs,
        bool zeroGaps
    )
    {
        var finishStep = Assert.IsType<StepFinishPart>(parts[finishStepIndex]);
        Assert.Equal(FinishReason.Stop, finishStep.Step.FinishReason);
        Assert.Equal("stop", finishStep.RawFinishReason);
        Assert.Null(finishStep.ProviderMetadata);
        Assert.Null(finishStep.Response.Headers);
        Assert.Equal(id, finishStep.Response.Id);
        Assert.Equal(modelId, finishStep.Response.ModelId);
        Assert.Equal(
            DateTimeOffset.FromUnixTimeMilliseconds(timestampMs),
            finishStep.Response.Timestamp
        );
        var performance = finishStep.Performance;
        Assert.Equal(0, performance.EffectiveOutputTokensPerSecond);
        Assert.Equal(0, performance.EffectiveTotalTokensPerSecond);
        Assert.Equal(0, performance.InputTokensPerSecond);
        Assert.Equal(0, performance.OutputTokensPerSecond);
        Assert.Equal(0, performance.ResponseTimeMs);
        Assert.Equal(0, performance.StepTimeMs);
        Assert.Equal(0, performance.TimeToFirstOutputMs);
        Assert.Empty(performance.ToolExecutionMs);
        if (zeroGaps)
        {
            var gaps = performance.TimeBetweenOutputChunksMs!;
            Assert.Equal(0, gaps.Avg);
            Assert.Equal(0, gaps.Max);
            Assert.Equal(0, gaps.Median);
            Assert.Equal(0, gaps.Min);
            Assert.Equal(0, gaps.P10);
            Assert.Equal(0, gaps.P90);
        }
        else
        {
            Assert.Null(performance.TimeBetweenOutputChunksMs);
        }

        var finish = Assert.IsType<FinishPart>(parts[finishStepIndex + 1]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal(global::Vercel.AI.GenerateText.StoppedBy.Model, finish.StoppedBy);
        foreach (var usage in new[] { finishStep.Step.Usage, finish.Usage })
        {
            Assert.Equal(3, usage.InputTokens);
            Assert.Equal(10, usage.OutputTokens);
            Assert.Equal(13, usage.TotalTokens);
            Assert.Equal(3, usage.NoCacheInputTokens);
            Assert.Equal(10, usage.TextTokens);
            Assert.Null(usage.CacheReadTokens);
            Assert.Null(usage.CacheWriteTokens);
            Assert.Null(usage.ReasoningTokens);
        }

        Assert.Equal(finishStepIndex + 2, parts.Count);
    }
}
