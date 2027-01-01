// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using LegacyIntegration = Vercel.AI.OpenTelemetry.LegacyOpenTelemetry;
using LegacyOptions = Vercel.AI.OpenTelemetry.LegacyOpenTelemetryOptions;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>The helpers at the top of <c>legacy-open-telemetry.test.ts</c> and <c>jsonSpans</c> of <c>mock-tracer.ts</c>.</summary>
internal static class LegacyOpenTelemetrySupport
{
    private static int s_callIdCounter;

    /// <summary>Port of <c>callId = `test-call-${++callIdCounter}`</c>.</summary>
    public static string NextCallId() => "test-call-" + Interlocked.Increment(ref s_callIdCounter);

    /// <summary>Port of <c>new LegacyOpenTelemetry({ tracer })</c>.</summary>
    public static LegacyIntegration Create(MockTracer tracer) =>
        new(new LegacyOptions { Tracer = tracer.Source });

    /// <summary>Port of <c>makeOnStartEvent</c>. The model is <c>test-provider</c> / <c>test-model</c>.</summary>
    public static GenerateTextStartEvent MakeOnStartEvent(
        string callId,
        string operationId = "ai.generateText",
        string? functionId = null,
        bool? recordInputs = null,
        bool? recordOutputs = null,
        IReadOnlyDictionary<string, object?>? runtimeContext = null
    ) =>
        new GenerateTextStartEvent
        {
            CallId = callId,
            OperationId = operationId,
            Provider = "test-provider",
            ModelId = "test-model",
            Messages = [new UserModelMessage("Hello")],
            MaxOutputTokens = 100,
            Temperature = 0.7,
            MaxRetries = 2,
            RuntimeContext = runtimeContext ?? new Dictionary<string, object?>(),
        }.WithTelemetry(
            new TelemetryOptions
            {
                FunctionId = functionId,
                RecordInputs = recordInputs,
                RecordOutputs = recordOutputs,
            }
        );

    /// <summary>Port of <c>makeStepStartEvent</c>.</summary>
    public static GenerateTextStepStartEvent MakeStepStartEvent(
        string callId,
        int stepNumber = 0,
        IReadOnlyList<ModelMessage>? promptMessages = null,
        IReadOnlyList<LanguageModelTool>? stepTools = null,
        ToolChoice? stepToolChoice = null
    ) =>
        new()
        {
            CallId = callId,
            Provider = "test-provider",
            ModelId = "test-model",
            StepNumber = stepNumber,
            PromptMessages = promptMessages,
            StepTools = stepTools,
            StepToolChoice = stepToolChoice,
        };

    /// <summary>Port of <c>makeStepFinishEvent</c>.</summary>
    public static StepResult MakeStepFinishEvent(
        string callId,
        string text = "Hello world",
        IReadOnlyList<GeneratedToolCall>? toolCalls = null,
        FinishReason finishReason = FinishReason.Stop,
        LanguageModelUsage? usage = null,
        int stepNumber = 0,
        IReadOnlyList<GeneratedFile>? files = null,
        IReadOnlyList<GeneratedContent>? content = null,
        StepPerformance? performance = null
    ) =>
        new(
            text,
            null,
            toolCalls ?? [],
            [],
            finishReason,
            usage ?? new LanguageModelUsage(10, 20, 30),
            [],
            files: files,
            provider: "test-provider",
            modelId: "test-model",
            content: content ?? [new GeneratedText(text)],
            performance: performance
                ?? new StepPerformance
                {
                    EffectiveOutputTokensPerSecond = 20,
                    EffectiveTotalTokensPerSecond = 30,
                    StepTimeMs = 1000,
                    ResponseTimeMs = 1000,
                },
            response: new StepResponse(
                "resp-1",
                new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                "test-model"
            )
        )
        {
            CallId = callId,
            StepNumber = stepNumber,
        };

    /// <summary>Port of <c>makeFinishEvent</c>.</summary>
    public static GenerateTextEndEvent MakeFinishEvent(
        string callId,
        LanguageModelUsage? usage = null,
        IReadOnlyList<GeneratedFile>? files = null
    )
    {
        var step = MakeStepFinishEvent(callId, files: files);
        return new GenerateTextEndEvent(
            new GenerateTextResult(
                step.Text,
                null,
                [step],
                step.FinishReason,
                usage ?? new LanguageModelUsage(10, 20, 30),
                null,
                [],
                null
            )
        );
    }

    /// <summary>Port of <c>makeToolCallStartEvent</c>.</summary>
    public static ToolExecutionStartEvent MakeToolCallStartEvent(
        string callId,
        string toolCallId = "tool-call-1",
        string toolName = "myTool",
        string argumentsJson = "{\"query\":\"test\"}"
    ) => new(new GeneratedToolCall(toolCallId, toolName, argumentsJson), []) { CallId = callId };

    /// <summary>Port of <c>makeToolCallFinishEvent</c>.</summary>
    public static ToolExecutionEndEvent MakeToolCallFinishEvent(
        string callId,
        bool success,
        string toolCallId = "tool-call-1"
    )
    {
        var toolCall = new GeneratedToolCall(toolCallId, "myTool", "{\"query\":\"test\"}");
        var output = success
            ? new ExecutedTool("tool-call-1", "myTool", "{\"result\":\"ok\"}", false)
            : new ExecutedTool("tool-call-1", "myTool", "null", true)
            {
                Error = new JsError("tool failed"),
            };
        return new ToolExecutionEndEvent(toolCall, [], output, TimeSpan.FromMilliseconds(42))
        {
            CallId = callId,
        };
    }

    /// <summary>Port of <c>tracer.jsonSpans</c> of <c>mock-tracer.ts</c>: name, attributes, events and the status, if set.</summary>
    public static JsonArray JsonSpans(MockTracer tracer)
    {
        var result = new JsonArray();
        foreach (var span in tracer.Spans)
        {
            var attributes = new JsonObject();
            foreach (var pair in span.Attributes)
            {
                attributes[pair.Key] = JsonSerializer.SerializeToNode(pair.Value);
            }

            var events = new JsonArray();
            foreach (var activityEvent in span.Activity.Events)
            {
                var eventAttributes = new JsonObject();
                foreach (var tag in activityEvent.Tags)
                {
                    eventAttributes[tag.Key] = JsonSerializer.SerializeToNode(tag.Value);
                }

                events.Add(
                    new JsonObject
                    {
                        ["name"] = activityEvent.Name,
                        ["attributes"] = eventAttributes,
                    }
                );
            }

            var node = new JsonObject
            {
                ["name"] = span.Name,
                ["attributes"] = attributes,
                ["events"] = events,
            };
            if (span.Activity.Status != ActivityStatusCode.Unset)
            {
                node["status"] = new JsonObject
                {
                    ["code"] = span.Activity.Status == ActivityStatusCode.Error ? 2 : 1,
                    ["message"] = span.Activity.StatusDescription,
                };
            }

            result.Add(node);
        }

        return result;
    }

    /// <summary>The attributes set by the <c>index</c>-th call of <c>setAttributes</c> are the tags the span has after it ended and did not have when it started.</summary>
    public static IReadOnlyDictionary<string, object?> SetAttributesArg(MockSpan span) =>
        span.RuntimeAttributes;

    /// <summary>Port of <c>getStartSpanAttributes</c>: the attributes the span started with.</summary>
    public static IReadOnlyDictionary<string, object?> GetStartSpanAttributes(
        MockTracer tracer,
        int callIndex
    ) => tracer.Spans[callIndex].InitAttributes;
}
