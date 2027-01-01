// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;

namespace Vercel.AI;

/// <summary>
/// The event of a finished <c>generateText</c> or <c>streamText</c> call. Maps to <c>GenerateTextEndEvent</c> and
/// <c>StreamTextEndEvent</c>.
/// </summary>
/// <remarks>
/// <see cref="GenerateTextOptions.OnEnd"/> and the <c>OnEnd</c> callback of a telemetry integration receive it. It holds the
/// values of the result of the call, except that <see cref="Reasoning"/> holds model message parts.
/// </remarks>
public sealed class GenerateTextEndEvent : IOperationEndEvent
{
    private readonly GenerateTextResult _result;

    /// <summary>Creates the event of a finished call.</summary>
    /// <param name="result">The result of the call. Its <see cref="GenerateTextResult.Output"/> is not copied.</param>
    public GenerateTextEndEvent(GenerateTextResult result)
    {
        _result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Unique identifier of this generation call. Maps to <c>callId</c>.</summary>
    public string CallId => _result.CallId;

    /// <summary>Zero-based index of the final step. Maps to <c>stepNumber</c>.</summary>
    public int StepNumber => _result.StepNumber;

    /// <summary>Information about the model that produced the final step. Maps to <c>model</c>.</summary>
    public StepModel Model => _result.Model;

    /// <summary>Tool context from the final step. Deprecated upstream: use <c>FinalStep.ToolsContext</c>. Maps to <c>toolsContext</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToolsContext => _result.ToolsContext;

    /// <summary>Runtime context from the final step. Deprecated upstream: use <c>FinalStep.RuntimeContext</c>. Maps to <c>runtimeContext</c>.</summary>
    public IReadOnlyDictionary<string, object?> RuntimeContext => _result.RuntimeContext;

    /// <summary>Content from every step. Maps to <c>content</c>.</summary>
    public IReadOnlyList<GeneratedContent> Content => _result.Content;

    /// <summary>Text from the final step. Maps to <c>text</c>.</summary>
    public string Text => _result.Text;

    /// <summary>
    /// The reasoning of the final step, as model message parts: see <see cref="StepResult.Reasoning"/>. The result of the call
    /// holds the same reasoning as content parts. Deprecated upstream: use <c>FinalStep.Reasoning</c>. Maps to <c>reasoning</c>.
    /// </summary>
    public IReadOnlyList<AssistantContentPart> Reasoning => FinalStep.Reasoning;

    /// <summary>Reasoning text of the final step. Deprecated upstream: use <c>FinalStep.ReasoningText</c>. Maps to <c>reasoningText</c>.</summary>
    public string? ReasoningText => _result.ReasoningText;

    /// <summary>Files from every step. Maps to <c>files</c>.</summary>
    public IReadOnlyList<GeneratedFile> Files => _result.Files;

    /// <summary>Sources from every step. Maps to <c>sources</c>.</summary>
    public IReadOnlyList<Source> Sources => _result.Sources;

    /// <summary>Tool calls from every step. Maps to <c>toolCalls</c>.</summary>
    public IReadOnlyList<GeneratedToolCall> ToolCalls => _result.ToolCalls;

    /// <summary>Static tool calls from every step. Maps to <c>staticToolCalls</c>.</summary>
    public IReadOnlyList<GeneratedToolCall> StaticToolCalls => _result.StaticToolCalls;

    /// <summary>Dynamic tool calls from every step. Maps to <c>dynamicToolCalls</c>.</summary>
    public IReadOnlyList<GeneratedToolCall> DynamicToolCalls => _result.DynamicToolCalls;

    /// <summary>Tool results from every step. Maps to <c>toolResults</c>.</summary>
    public IReadOnlyList<ExecutedTool> ToolResults => _result.ToolResults;

    /// <summary>Static tool results from every step. Maps to <c>staticToolResults</c>.</summary>
    public IReadOnlyList<ExecutedTool> StaticToolResults => _result.StaticToolResults;

    /// <summary>Dynamic tool results from every step. Maps to <c>dynamicToolResults</c>.</summary>
    public IReadOnlyList<ExecutedTool> DynamicToolResults => _result.DynamicToolResults;

    /// <summary>Finish reason of the final step. Maps to <c>finishReason</c>.</summary>
    public FinishReason FinishReason => _result.FinishReason;

    /// <summary>The finish reason of the final step, as the provider reported it. Maps to <c>rawFinishReason</c>.</summary>
    public string? RawFinishReason => _result.RawFinishReason;

    /// <summary>Why the generation stopped its tool loop. Maps to <c>stoppedBy</c>.</summary>
    public StoppedBy? StoppedBy => _result.StoppedBy;

    /// <summary>Usage summed across steps. Maps to <c>usage</c>.</summary>
    public LanguageModelUsage Usage => _result.Usage;

    /// <summary>Warnings from every step. Maps to <c>warnings</c>.</summary>
    public IReadOnlyList<CallWarning> Warnings => _result.Warnings;

    /// <summary>Request information of the final step. Deprecated upstream: use <c>FinalStep.Request</c>. Maps to <c>request</c>.</summary>
    public LanguageModelRequestMetadata Request => _result.Request;

    /// <summary>Response information of the final step. Deprecated upstream: use <c>FinalStep.Response</c>. Maps to <c>response</c>.</summary>
    public StepResponse Response => _result.Response;

    /// <summary>Provider metadata of the final step. Deprecated upstream: use <c>FinalStep.ProviderMetadata</c>. Maps to <c>providerMetadata</c>.</summary>
    public JsonElement? ProviderMetadata => _result.ProviderMetadata;

    /// <summary>The messages the call added to the conversation. Maps to <c>responseMessages</c>.</summary>
    public IReadOnlyList<ModelMessage> ResponseMessages => _result.ResponseMessages;

    /// <summary>Every step. Maps to <c>steps</c>.</summary>
    public IReadOnlyList<StepResult> Steps => _result.Steps;

    /// <summary>The final step. Maps to <c>finalStep</c>.</summary>
    public StepResult FinalStep => _result.FinalStep;

    /// <summary>
    /// The parsed output of a <c>streamText</c> call with an output setting, when parsing succeeded. It is
    /// <see langword="null"/> on the event of <c>generateText</c> and on the event that telemetry integrations receive.
    /// Maps to <c>output</c> of <c>StreamTextEndEvent</c>.
    /// </summary>
    public JsonElement? Output { get; init; }

    /// <summary>Whether input recording was enabled for the call, as <see cref="TelemetryOptions.RecordInputs"/> set it. Set only on events sent to telemetry integrations. Maps to <c>recordInputs</c>.</summary>
    public bool? RecordInputs { get; init; }

    /// <summary>Whether output recording was enabled for the call, as <see cref="TelemetryOptions.RecordOutputs"/> set it. Set only on events sent to telemetry integrations. Maps to <c>recordOutputs</c>.</summary>
    public bool? RecordOutputs { get; init; }

    /// <summary>The <see cref="TelemetryOptions.FunctionId"/> of the call. Set only on events sent to telemetry integrations. Maps to <c>functionId</c>.</summary>
    public string? FunctionId { get; init; }

    /// <summary>The version of the SDK that emitted the event. Set only on events sent to telemetry integrations. Maps to <c>aiVersion</c>.</summary>
    public string? AiVersion { get; init; }

    /// <summary>Time at which the event occurred, in milliseconds since the Unix epoch. Set when events are reported after they happened, for example when a durable workflow reports a run that spanned several processes. Integrations use it instead of the current time when present. Maps to <c>timestamp</c>.</summary>
    public long? Timestamp { get; init; }

    internal GenerateTextResult Result => _result;

    // A copy of the event with other steps. Telemetry uses it to send the steps with filtered contexts.
    internal GenerateTextEndEvent WithSteps(IReadOnlyList<StepResult> steps) =>
        new(_result.WithSteps(steps))
        {
            Output = Output,
            RecordInputs = RecordInputs,
            RecordOutputs = RecordOutputs,
            FunctionId = FunctionId,
            AiVersion = AiVersion,
            Timestamp = Timestamp,
        };
}
