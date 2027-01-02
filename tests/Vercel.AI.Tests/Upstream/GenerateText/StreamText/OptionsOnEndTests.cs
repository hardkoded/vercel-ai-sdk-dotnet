// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream.Telemetry;
using static Vercel.AI.Tests.Upstream.GenerateText.StreamText.ToolExecutionApprovalStreamSupport;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; options.onEnd</c>.</summary>
[Collection("TelemetryRegistry")]
public sealed class OptionsOnEndTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onEnd::";

    private const string SkipUnusedEndEventCommit = "3297dfe33b59a4d9c951d465197ed0e1ec6e608c";

    [Fact]
    [UpstreamTest(
        Prefix
            + "should skip completion event construction when neither onEnd nor telemetry onEnd is registered",
        Coverage = UpstreamCoverage.Covered,
        Commit = SkipUnusedEndEventCommit
    )]
    public async Task Should_skip_completion_event_construction_when_neither_onEnd_nor_telemetry_onEnd_is_registered()
    {
        var endEvents = ObserveEndEvents();
        var onStart = 0;

        var result = StreamHello(
            new TelemetryOptions
            {
                Integrations =
                [
                    new TestTelemetry
                    {
                        OnStart = (_, _) =>
                        {
                            onStart++;
                            return Task.CompletedTask;
                        },
                    },
                ],
            }
        );

        await result.ConsumeStreamAsync();

        Assert.Equal(1, onStart);
        Assert.Equal("Hello", await result.Text);
        Assert.Equal(FinishReason.Stop, await result.FinishReason);
        Assert.Equal(
            ToolExecutionApprovalStreamSupport.Usage.OutputTokens,
            (await result.Usage).OutputTokens
        );
        Assert.Single(await result.Steps);
        Assert.Empty(endEvents);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should skip completion event construction when telemetry is disabled",
        Coverage = UpstreamCoverage.Covered,
        Commit = SkipUnusedEndEventCommit
    )]
    public async Task Should_skip_completion_event_construction_when_telemetry_is_disabled()
    {
        var endEvents = ObserveEndEvents();
        var telemetryOnEnd = new List<IOperationEndEvent>();

        var result = StreamHello(
            new TelemetryOptions
            {
                IsEnabled = false,
                Integrations = [OnEndIntegration(telemetryOnEnd)],
            }
        );

        await result.ConsumeStreamAsync();

        Assert.Empty(telemetryOnEnd);
        Assert.Equal("Hello", await result.Text);
        Assert.Empty(endEvents);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should still construct and deliver completion event to telemetry onEnd when user onEnd is omitted",
        Coverage = UpstreamCoverage.Covered,
        Commit = SkipUnusedEndEventCommit
    )]
    public async Task Should_still_construct_and_deliver_completion_event_to_telemetry_onEnd_when_user_onEnd_is_omitted()
    {
        var telemetryOnEnd = new List<IOperationEndEvent>();

        var result = StreamHello(
            new TelemetryOptions { Integrations = [OnEndIntegration(telemetryOnEnd)] }
        );

        await result.ConsumeStreamAsync();

        var endEvent = Assert.IsType<GenerateTextEndEvent>(Assert.Single(telemetryOnEnd));
        Assert.Equal("Hello", endEvent.Text);
        Assert.Equal(FinishReason.Stop, endEvent.FinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should still construct and deliver completion event to global telemetry onEnd when user onEnd is omitted",
        Coverage = UpstreamCoverage.Covered,
        Commit = SkipUnusedEndEventCommit
    )]
    public async Task Should_still_construct_and_deliver_completion_event_to_global_telemetry_onEnd_when_user_onEnd_is_omitted()
    {
        var previous = Vercel.AI.TelemetryRegistry.Integrations;
        var telemetryOnEnd = new List<IOperationEndEvent>();
        Vercel.AI.TelemetryRegistry.Integrations = [OnEndIntegration(telemetryOnEnd)];

        try
        {
            var result = StreamHello(telemetry: null);

            await result.ConsumeStreamAsync();

            var endEvent = Assert.IsType<GenerateTextEndEvent>(Assert.Single(telemetryOnEnd));
            Assert.Equal("Hello", endEvent.Text);
            Assert.Equal(FinishReason.Stop, endEvent.FinishReason);
        }
        finally
        {
            Vercel.AI.TelemetryRegistry.Integrations = previous;
        }
    }

    [Fact]
    [UpstreamTest(Prefix + "should send correct information", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_correct_information()
    {
        var result = await RunAsync(
            new ScriptedModel(_ =>
                new LanguageModelStreamPart[]
                {
                    new ResponseMetadataStreamPart(
                        "id-0",
                        "mock-model-id",
                        DateTimeOffset.FromUnixTimeMilliseconds(0)
                    ),
                    new TextStartStreamPart("1"),
                    new TextDeltaStreamPart("1", "Hello"),
                    new TextDeltaStreamPart("1", ", "),
                    new ToolCallStreamPart("call-1", "tool1", "{ \"value\": \"value\" }"),
                    new TextDeltaStreamPart("1", "world!"),
                    new TextEndStreamPart("1"),
                    new FinishStreamPart(
                        FinishReason.Stop,
                        ToolExecutionApprovalStreamSupport.Usage,
                        "stop",
                        JsonDocument
                            .Parse("{\"testProvider\":{\"testKey\":\"testValue\"}}")
                            .RootElement.Clone()
                    ),
                }
            )
            {
                ResponseHeaders = new Dictionary<string, string> { ["call"] = "2" },
            },
            Tool.Function(
                "tool1",
                null,
                "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false}",
                (input, _) => Task.FromResult(input.GetProperty("value").GetString() + "-result")
            )
        );

        Assert.Equal("test-telemetry-call-id", result.CallId);
        Assert.Equal(3, result.Content.Count);
        Assert.Equal("Hello, world!", Assert.IsType<GeneratedText>(result.Content[0]).Text);
        Assert.Null(Assert.IsType<GeneratedText>(result.Content[0]).ProviderMetadata);
        var call = Assert.IsType<GeneratedToolCall>(result.Content[1]);
        AssertToolCall(call);
        var toolResult = Assert.IsType<GeneratedToolResult>(result.Content[2]);
        AssertToolResult(toolResult);
        Assert.Empty(result.DynamicToolCalls);
        Assert.Empty(result.DynamicToolResults);
        Assert.Empty(result.Files);

        var finalStep = result.FinalStep;
        Assert.Equal("test-telemetry-call-id", finalStep.CallId);
        Assert.Equal(3, finalStep.Content.Count);
        Assert.Equal("Hello, world!", Assert.IsType<GeneratedText>(finalStep.Content[0]).Text);
        AssertToolCall(Assert.IsType<GeneratedToolCall>(finalStep.Content[1]));
        AssertToolResult(Assert.IsType<GeneratedToolResult>(finalStep.Content[2]));
        Assert.Equal(FinishReason.Stop, finalStep.FinishReason);
        Assert.Equal("mock-model-id", finalStep.Model.ModelId);
        Assert.Equal("mock-provider", finalStep.Model.Provider);
        Assert.Equal(0, finalStep.Performance.EffectiveOutputTokensPerSecond);
        Assert.Equal(0, finalStep.Performance.EffectiveTotalTokensPerSecond);
        Assert.Equal(0, finalStep.Performance.InputTokensPerSecond);
        Assert.Equal(0, finalStep.Performance.OutputTokensPerSecond);
        Assert.Equal(0, finalStep.Performance.ResponseTimeMs);
        Assert.Equal(0, finalStep.Performance.StepTimeMs);
        Assert.Equal(0, finalStep.Performance.TimeToFirstOutputMs);
        var timing = finalStep.Performance.TimeBetweenOutputChunksMs!;
        Assert.Equal(
            new double[] { 0, 0, 0, 0, 0, 0 },
            new[] { timing.Avg, timing.Max, timing.Median, timing.Min, timing.P10, timing.P90 }
        );
        var toolExecution = Assert.Single(finalStep.Performance.ToolExecutionMs);
        Assert.Equal("call-1", toolExecution.Key);
        Assert.Equal(0, toolExecution.Value);
        AssertTestProviderMetadata(finalStep.ProviderMetadata);
        Assert.Equal("stop", finalStep.RawFinishReason);
        Assert.Null(finalStep.Request.Body);
        Assert.Null(finalStep.Request.Messages);
        AssertResponse(finalStep.Response, headers: true);
        Assert.Empty(finalStep.RuntimeContext);
        Assert.Equal(0, finalStep.StepNumber);
        Assert.Empty(finalStep.ToolsContext);
        AssertUsage(finalStep.Usage);
        Assert.Empty(finalStep.Warnings);

        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("mock-model-id", result.Model.ModelId);
        Assert.Equal("mock-provider", result.Model.Provider);
        AssertTestProviderMetadata(result.ProviderMetadata);
        Assert.Equal("stop", result.RawFinishReason);
        Assert.Empty(result.Reasoning);
        Assert.Null(result.ReasoningText);
        Assert.Null(result.Request.Body);
        Assert.Null(result.Request.Messages);
        AssertResponse(result.Response, headers: true);
        Assert.Equal(2, result.ResponseMessages.Count);
        var assistant = Assert.IsType<AssistantModelMessage>(result.ResponseMessages[0]);
        Assert.Equal(2, assistant.Parts.Count);
        Assert.Equal("Hello, world!", Assert.IsType<AssistantTextPart>(assistant.Parts[0]).Text);
        var assistantCall = Assert.IsType<AssistantToolCallPart>(assistant.Parts[1]).ToolCall;
        Assert.Equal("call-1", assistantCall.ToolCallId);
        Assert.Equal("tool1", assistantCall.ToolName);
        Assert.False(assistantCall.ProviderExecuted);
        var toolMessage = Assert.IsType<ToolModelMessage>(result.ResponseMessages[1]);
        Assert.Equal("call-1", toolMessage.ToolCallId);
        Assert.Equal("tool1", toolMessage.ToolName);
        Assert.Equal("text", toolMessage.OutputType);
        Assert.Equal("value-result", toolMessage.OutputJson);
        Assert.Equal(2, result.Response.Messages.Count);
        Assert.Empty(result.RuntimeContext);
        Assert.Empty(result.Sources);
        AssertToolCall(Assert.Single(result.StaticToolCalls));
        AssertToolResult(Assert.Single(result.StaticToolResults));
        Assert.Equal(0, result.StepNumber);
        var step = Assert.Single(result.Steps);
        Assert.Same(finalStep, step);
        Assert.Equal(global::Vercel.AI.GenerateText.StoppedBy.StopCondition, result.StoppedBy);
        Assert.Equal("Hello, world!", result.Text);
        AssertToolCall(Assert.Single(result.ToolCalls));
        AssertToolResult(Assert.Single(result.ToolResults));
        Assert.Empty(result.ToolsContext);
        AssertUsage(result.Usage);
        AssertUsage(result.Usage);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(Prefix + "should send sources", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_sources()
    {
        var result = await RunAsync(
            new ScriptedModel(_ =>
                new LanguageModelStreamPart[]
                {
                    new SourceStreamPart(
                        "123",
                        "https://example.com",
                        "Example",
                        JsonDocument
                            .Parse("{\"provider\":{\"custom\":\"value\"}}")
                            .RootElement.Clone()
                    ),
                    new TextStartStreamPart("1"),
                    new TextDeltaStreamPart("1", "Hello!"),
                    new TextEndStreamPart("1"),
                    new SourceStreamPart(
                        "456",
                        "https://example.com/2",
                        "Example 2",
                        JsonDocument
                            .Parse("{\"provider\":{\"custom\":\"value2\"}}")
                            .RootElement.Clone()
                    ),
                    new FinishStreamPart(
                        FinishReason.Stop,
                        ToolExecutionApprovalStreamSupport.Usage,
                        "stop"
                    ),
                }
            )
        );

        Assert.Equal("test-telemetry-call-id", result.CallId);
        AssertSourcesContent(result.Content);
        AssertSourcesContent(result.FinalStep.Content);
        Assert.Empty(result.DynamicToolCalls);
        Assert.Empty(result.DynamicToolResults);
        Assert.Empty(result.Files);
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("mock-model-id", result.Model.ModelId);
        Assert.Equal("mock-provider", result.Model.Provider);
        Assert.Null(result.ProviderMetadata);
        Assert.Equal("stop", result.RawFinishReason);
        Assert.Empty(result.Reasoning);
        Assert.Null(result.ReasoningText);
        Assert.Null(result.Request.Body);
        Assert.Null(result.Request.Messages);
        AssertResponse(result.Response, headers: false);
        Assert.Equal(
            "Hello!",
            Assert
                .IsType<AssistantTextPart>(
                    Assert.Single(
                        Assert
                            .IsType<AssistantModelMessage>(Assert.Single(result.ResponseMessages))
                            .Parts
                    )
                )
                .Text
        );
        Assert.Empty(result.RuntimeContext);
        Assert.Equal(2, result.Sources.Count);
        Assert.Equal("123", result.Sources[0].Id);
        Assert.Equal(
            "https://example.com/2",
            Assert.IsType<GeneratedSource>(result.Sources[1]).Url
        );
        Assert.Empty(result.StaticToolCalls);
        Assert.Empty(result.StaticToolResults);
        Assert.Equal(0, result.StepNumber);
        var step = Assert.Single(result.Steps);
        Assert.Same(result.FinalStep, step);
        AssertSourcesContent(step.Content);
        Assert.Equal(global::Vercel.AI.GenerateText.StoppedBy.Model, result.StoppedBy);
        Assert.Equal("Hello!", result.Text);
        Assert.Empty(result.ToolCalls);
        Assert.Empty(result.ToolResults);
        Assert.Empty(result.ToolsContext);
        AssertUsage(result.Usage);
        AssertUsage(result.Usage);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(Prefix + "should send files", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_files()
    {
        var result = await RunAsync(
            new ScriptedModel(_ =>
                new LanguageModelStreamPart[]
                {
                    new FileStreamPart(Encoding.UTF8.GetBytes("Hello World"), "text/plain"),
                    new TextStartStreamPart("1"),
                    new TextDeltaStreamPart("1", "Hello!"),
                    new TextEndStreamPart("1"),
                    new FileStreamPart(Convert.FromBase64String("QkFVRw=="), "image/jpeg"),
                    new FinishStreamPart(
                        FinishReason.Stop,
                        ToolExecutionApprovalStreamSupport.Usage,
                        "stop"
                    ),
                }
            )
        );

        Assert.Equal("test-telemetry-call-id", result.CallId);
        AssertFilesContent(result.Content);
        AssertFilesContent(result.FinalStep.Content);
        Assert.Empty(result.DynamicToolCalls);
        Assert.Empty(result.DynamicToolResults);
        Assert.Equal(2, result.Files.Count);
        Assert.Equal("Hello World", Encoding.UTF8.GetString(result.Files[0].Data));
        Assert.Equal("text/plain", result.Files[0].MediaType);
        Assert.Equal("QkFVRw==", Convert.ToBase64String(result.Files[1].Data));
        Assert.Equal("image/jpeg", result.Files[1].MediaType);
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("mock-model-id", result.Model.ModelId);
        Assert.Equal("mock-provider", result.Model.Provider);
        Assert.Null(result.ProviderMetadata);
        Assert.Equal("stop", result.RawFinishReason);
        Assert.Empty(result.Reasoning);
        Assert.Null(result.ReasoningText);
        Assert.Null(result.Request.Body);
        Assert.Null(result.Request.Messages);
        AssertResponse(result.Response, headers: false);
        var message = Assert.IsType<AssistantModelMessage>(Assert.Single(result.ResponseMessages));
        Assert.Equal(3, message.Parts.Count);
        var firstFile = Assert.IsType<AssistantFilePart>(message.Parts[0]);
        Assert.Equal("text/plain", firstFile.MediaType);
        Assert.Equal("Hello World", Encoding.UTF8.GetString(firstFile.Data!));
        Assert.Equal("Hello!", Assert.IsType<AssistantTextPart>(message.Parts[1]).Text);
        var secondFile = Assert.IsType<AssistantFilePart>(message.Parts[2]);
        Assert.Equal("image/jpeg", secondFile.MediaType);
        Assert.Equal("QkFVRw==", Convert.ToBase64String(secondFile.Data!));
        Assert.Empty(result.RuntimeContext);
        Assert.Empty(result.Sources);
        Assert.Empty(result.StaticToolCalls);
        Assert.Empty(result.StaticToolResults);
        Assert.Equal(0, result.StepNumber);
        var step = Assert.Single(result.Steps);
        Assert.Same(result.FinalStep, step);
        AssertFilesContent(step.Content);
        Assert.Equal(global::Vercel.AI.GenerateText.StoppedBy.Model, result.StoppedBy);
        Assert.Equal("Hello!", result.Text);
        Assert.Empty(result.ToolCalls);
        Assert.Empty(result.ToolResults);
        Assert.Empty(result.ToolsContext);
        AssertUsage(result.Usage);
        AssertUsage(result.Usage);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(Prefix + "should send custom parts", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_custom_parts()
    {
        var result = await RunAsync(
            new ScriptedModel(_ =>
                new LanguageModelStreamPart[]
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
                        JsonStrings
                            .ParseLiteral("{\"openai\":{\"itemId\":\"cmp_123\"}}")!
                            .ToElement()
                    ),
                    new FinishStreamPart(
                        FinishReason.Stop,
                        ToolExecutionApprovalStreamSupport.Usage,
                        "stop"
                    ),
                }
            )
        );

        Assert.Equal(2, result.Content.Count);
        var text = Assert.IsType<GeneratedText>(result.Content[0]);
        Assert.Equal("Hello!", text.Text);
        Assert.Null(text.ProviderMetadata);
        var custom = Assert.IsType<GeneratedCustom>(result.Content[1]);
        Assert.Equal("openai.compaction", custom.Kind);
        Assert.Equal(
            "{\"openai\":{\"itemId\":\"cmp_123\"}}",
            custom.ProviderMetadata!.Value.GetRawText()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not prevent error from being forwarded",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_prevent_error_from_being_forwarded()
    {
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new ScriptedModel(_ =>
                        throw new InvalidOperationException("test error")
                    ),
                    Prompt = "test-input",
                    OnEnd = (_, _) => Task.CompletedTask,
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.Collection(
            parts,
            part => Assert.Equal("start", part.Type),
            part => Assert.Equal("test error", Assert.IsType<ErrorPart>(part).Message)
        );
    }

    private static List<GenerateTextEndEvent> ObserveEndEvents()
    {
        var endEvents = new List<GenerateTextEndEvent>();
        StreamTextEventProcessor.s_endEventObserver.Value = endEvents.Add;
        return endEvents;
    }

    private static TestTelemetry OnEndIntegration(List<IOperationEndEvent> events) =>
        new()
        {
            OnEnd = (e, _) =>
            {
                events.Add(e);
                return Task.CompletedTask;
            },
        };

    private static StreamTextResult StreamHello(TelemetryOptions? telemetry) =>
        Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new ScriptedModel(_ =>
                        new LanguageModelStreamPart[]
                        {
                            new TextStartStreamPart("1"),
                            new TextDeltaStreamPart("1", "Hello"),
                            new TextEndStreamPart("1"),
                            new FinishStreamPart(
                                FinishReason.Stop,
                                ToolExecutionApprovalStreamSupport.Usage,
                                "stop"
                            ),
                        }
                    ),
                    Prompt = "test-input",
                    Telemetry = telemetry,
                }
            );

    private static async Task<GenerateTextEndEvent> RunAsync(ScriptedModel model, Tool? tool = null)
    {
        GenerateTextEndEvent? result = null;

        var resultObject = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Tools = tool == null ? null : new[] { tool },
                    OnEnd = (@event, _) =>
                    {
                        result = @event;
                        return Task.CompletedTask;
                    },
                    Prompt = "prompt",
                    GenerateId = StreamMockId("id"),
                    GenerateCallId = () => "test-telemetry-call-id",
                    NowMs = () => 0,
                    CurrentDate = () => DateTimeOffset.FromUnixTimeMilliseconds(0),
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        await resultObject.ConsumeStreamAsync();

        return Assert.IsType<GenerateTextEndEvent>(result);
    }

    private static void AssertToolCall(GeneratedToolCall call)
    {
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("tool1", call.ToolName);
        AssertInput("{\"value\":\"value\"}", JsonDocument.Parse(call.ArgumentsJson).RootElement);
        Assert.False(call.ProviderExecuted);
        Assert.Null(call.ProviderMetadata);
        Assert.Null(call.Title);
    }

    private static void AssertToolResult(ExecutedTool result)
    {
        Assert.False(result.Dynamic);
        AssertInput("{\"value\":\"value\"}", JsonDocument.Parse(result.InputJson!).RootElement);
        Assert.Equal("value-result", result.OutputJson);
        Assert.Equal("call-1", result.ToolCallId);
        Assert.Equal("tool1", result.ToolName);
    }

    private static void AssertToolResult(GeneratedToolResult result)
    {
        Assert.False(result.Dynamic);
        AssertInput("{\"value\":\"value\"}", JsonDocument.Parse(result.InputJson!).RootElement);
        Assert.Equal("value-result", result.ResultJson);
        Assert.Equal("call-1", result.ToolCallId);
        Assert.Equal("tool1", result.ToolName);
    }

    private static void AssertTestProviderMetadata(JsonElement? providerMetadata) =>
        Assert.Equal(
            "testValue",
            providerMetadata!.Value.GetProperty("testProvider").GetProperty("testKey").GetString()
        );

    private static void AssertResponse(StepResponse response, bool headers)
    {
        if (headers)
        {
            Assert.Equal("2", response.Headers!["call"]);
        }
        else
        {
            Assert.Null(response.Headers);
        }

        Assert.Equal("id-0", response.Id);
        Assert.Equal("mock-model-id", response.ModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(0), response.Timestamp);
    }

    private static void AssertSourcesContent(IReadOnlyList<GeneratedContent> content)
    {
        Assert.Equal(3, content.Count);
        var first = Assert.IsType<GeneratedSource>(content[0]);
        Assert.Equal("123", first.Id);
        Assert.Equal("https://example.com", first.Url);
        Assert.Equal("Example", first.Title);
        Assert.Equal(
            "value",
            first.ProviderMetadata!.Value.GetProperty("provider").GetProperty("custom").GetString()
        );
        var text = Assert.IsType<GeneratedText>(content[1]);
        Assert.Equal("Hello!", text.Text);
        Assert.Null(text.ProviderMetadata);
        var second = Assert.IsType<GeneratedSource>(content[2]);
        Assert.Equal("456", second.Id);
        Assert.Equal("https://example.com/2", second.Url);
        Assert.Equal("Example 2", second.Title);
        Assert.Equal(
            "value2",
            second.ProviderMetadata!.Value.GetProperty("provider").GetProperty("custom").GetString()
        );
    }

    private static void AssertFilesContent(IReadOnlyList<GeneratedContent> content)
    {
        Assert.Equal(3, content.Count);
        var first = Assert.IsType<GeneratedFileContent>(content[0]).File;
        Assert.Equal("Hello World", Encoding.UTF8.GetString(first.Data));
        Assert.Equal("text/plain", first.MediaType);
        Assert.Equal("Hello!", Assert.IsType<GeneratedText>(content[1]).Text);
        var second = Assert.IsType<GeneratedFileContent>(content[2]).File;
        Assert.Equal("QkFVRw==", Convert.ToBase64String(second.Data));
        Assert.Equal("image/jpeg", second.MediaType);
    }

    private static AiClient Client() =>
        new(
            Vercel.AI.Gateway.GatewayProvider.Create(
                new Vercel.AI.Gateway.GatewayOptions { ApiKey = "test" }
            )
        );
}
