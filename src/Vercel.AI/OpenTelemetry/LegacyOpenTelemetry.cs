// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.GenerateObject;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenTelemetry;

/// <summary>Options of <see cref="LegacyOpenTelemetry"/>. Maps to the <c>{ tracer?: Tracer }</c> constructor argument.</summary>
public sealed class LegacyOpenTelemetryOptions
{
    /// <summary>The tracer to use for the telemetry data. Null uses the <c>ai</c> activity source.</summary>
    public ActivitySource? Tracer { get; set; }
}

/// <summary>
/// Telemetry integration that records the <c>ai.*</c> attribute spans of the previous AI SDK telemetry on an
/// <see cref="ActivitySource"/>. Maps to <c>LegacyOpenTelemetry</c> in <c>packages/otel/src/legacy-open-telemetry.ts</c>. Pass it in
/// <see cref="TelemetryOptions.Integrations"/> or register it with <see cref="TelemetryRegistry.RegisterTelemetry"/>.
/// </summary>
public class LegacyOpenTelemetry : ITelemetry
{
    private static readonly Lazy<ActivitySource> DefaultTracer = new(() =>
        new ActivitySource("ai")
    );

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        NumberHandling = System
            .Text
            .Json
            .Serialization
            .JsonNumberHandling
            .AllowNamedFloatingPointLiterals,
    };

    /// <summary>Test seam: called each time the integration calls <c>span.end()</c>, because an <see cref="Activity"/> ignores a second <c>Stop</c> and the call count is otherwise not observable.</summary>
    internal Action<Activity>? SpanEnding;

    private readonly ConcurrentDictionary<string, CallState> _callStates = new(
        StringComparer.Ordinal
    );

    /// <summary>The tracer to use for the telemetry data.</summary>
    private readonly ActivitySource _tracer;

    /// <summary>Creates the integration.</summary>
    /// <param name="options">Options. Null uses the defaults.</param>
    public LegacyOpenTelemetry(LegacyOpenTelemetryOptions? options = null)
    {
        _tracer = options?.Tracer ?? DefaultTracer.Value;
    }

    /// <inheritdoc />
    public IDurableTelemetry? ExperimentalDurable => null;

    /// <inheritdoc />
    public Func<IOperationStartEvent, CancellationToken, Task>? OnStart =>
        (e, _) =>
        {
            switch (e)
            {
                case GenerateSpeechStartEvent speech:
                    OnAudioOperationStart(
                        speech.CallId,
                        speech.OperationId,
                        speech.Provider,
                        speech.ModelId,
                        speech.RecordInputs,
                        speech.RecordOutputs,
                        speech.FunctionId,
                        speech.Headers,
                        audio: null,
                        speech.Text
                    );
                    break;
                case TranscriptionStartEvent transcription:
                    OnAudioOperationStart(
                        transcription.CallId,
                        transcription.OperationId,
                        transcription.Provider,
                        transcription.ModelId,
                        transcription.RecordInputs,
                        transcription.RecordOutputs,
                        transcription.FunctionId,
                        transcription.Headers,
                        transcription.Audio,
                        text: null
                    );
                    break;
                case EmbedStartEvent embed:
                    OnEmbedOperationStart(embed);
                    break;
                case RerankStartEvent rerank:
                    OnRerankOperationStart(rerank);
                    break;
                case GenerateObjectStartEvent objectStart:
                    OnObjectOperationStart(objectStart);
                    break;
                case GenerateTextStartEvent start:
                    OnGenerateStart(start);
                    break;
            }

            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<
        StreamTranscriptionStartEvent,
        CancellationToken,
        Task
    >? OnStreamTranscriptionStart =>
        (e, _) =>
        {
            OnAudioOperationStart(
                e.CallId,
                e.OperationId,
                e.Provider,
                e.ModelId,
                e.RecordInputs,
                e.RecordOutputs,
                e.FunctionId,
                e.Headers,
                e.Audio,
                text: null
            );
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<StreamTranscriptionEndEvent, CancellationToken, Task>? OnStreamTranscriptionEnd =>
        (e, _) =>
        {
            OnAudioOperationEnd(
                e.CallId,
                isSpeech: false,
                inputAudio: e.Audio,
                outputAudio: null,
                e.Text,
                e.Usage,
                e.ProviderMetadata
            );
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<GenerateObjectStepStartEvent, CancellationToken, Task>? OnObjectStepStart =>
        (e, _) =>
        {
            OnObjectStepStartCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<GenerateObjectStepEndEvent, CancellationToken, Task>? OnObjectStepEnd =>
        (e, _) =>
        {
            OnObjectStepEndCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<GenerateTextStepStartEvent, CancellationToken, Task>? OnStepStart =>
        (e, _) =>
        {
            OnStepStartCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<ToolExecutionStartEvent, CancellationToken, Task>? OnToolExecutionStart =>
        (e, _) =>
        {
            OnToolExecutionStartCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<ToolExecutionEndEvent, CancellationToken, Task>? OnToolExecutionEnd =>
        (e, _) =>
        {
            OnToolExecutionEndCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<StepResult, CancellationToken, Task>? OnStepEnd =>
        (e, _) =>
        {
            OnStepEndCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<GenerateTextStepErrorEvent, CancellationToken, Task>? OnStepError =>
        (e, _) =>
        {
            OnStepErrorCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<IOperationEndEvent, CancellationToken, Task>? OnEnd =>
        (e, _) =>
        {
            if (!TryGetCallState(CallIdOf(e), out var state) || state.RootSpan is null)
            {
                return Task.CompletedTask;
            }

            switch (e)
            {
                case EmbedEndEvent embed:
                    OnEmbedOperationEnd(embed);
                    break;
                case RerankEndEvent rerank:
                    OnRerankOperationEnd(rerank);
                    break;
                case GenerateSpeechEndEvent speech:
                    OnAudioOperationEnd(
                        speech.CallId,
                        isSpeech: true,
                        inputAudio: null,
                        outputAudio: speech.Audio,
                        transcript: null,
                        speech.Usage,
                        speech.ProviderMetadata
                    );
                    break;
                case TranscriptionEndEvent transcription:
                    OnAudioOperationEnd(
                        transcription.CallId,
                        isSpeech: false,
                        inputAudio: transcription.Audio,
                        outputAudio: null,
                        transcription.Text,
                        transcription.Usage,
                        transcription.ProviderMetadata
                    );
                    break;
                case GenerateTextEndEvent result:
                    OnGenerateEnd(result);
                    break;
                case IObjectEndEvent objectEnd:
                    OnObjectOperationEnd(objectEnd);
                    break;
            }

            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<EmbeddingModelCallStartEvent, CancellationToken, Task>? OnEmbedStart =>
        (e, _) =>
        {
            OnEmbedStartCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<EmbeddingModelCallEndEvent, CancellationToken, Task>? OnEmbedEnd =>
        (e, _) =>
        {
            OnEmbedEndCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<RerankingModelCallStartEvent, CancellationToken, Task>? OnRerankStart =>
        (e, _) =>
        {
            OnRerankStartCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<RerankingModelCallEndEvent, CancellationToken, Task>? OnRerankEnd =>
        (e, _) =>
        {
            OnRerankEndCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<StreamAbortContext, CancellationToken, Task>? OnAbort =>
        (e, _) =>
        {
            OnAbortCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<TelemetryErrorEvent, CancellationToken, Task>? OnError =>
        (e, _) =>
        {
            OnErrorCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<LanguageModelCallStartEvent, CancellationToken, Task>? OnLanguageModelCallStart =>
        null;

    /// <inheritdoc />
    public Func<LanguageModelCallEndEvent, CancellationToken, Task>? OnLanguageModelCallEnd => null;

    /// <inheritdoc />
    public virtual Func<DecideEvent, CancellationToken, Task>? OnDecideStart =>
        (e, _) =>
        {
            OnDecideOperationStart(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public virtual Func<DecisionModelEvent, CancellationToken, Task>? OnDecisionModelCallStart =>
        (e, _) =>
        {
            OnDecisionModelCallStartCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public virtual Func<DecisionModelEvent, CancellationToken, Task>? OnDecisionModelCallEnd =>
        (e, _) =>
        {
            OnDecisionModelCallEndCore(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public virtual Func<DecideEvent, CancellationToken, Task>? OnDecideEnd =>
        (e, _) =>
        {
            OnDecideOperationEnd(e);
            return Task.CompletedTask;
        };

    /// <inheritdoc />
    public Func<ExtractStartEvent, CancellationToken, Task>? OnExtractStart => null;

    /// <inheritdoc />
    public Func<
        ExtractionModelCallStartEvent,
        CancellationToken,
        Task
    >? OnExtractionModelCallStart => null;

    /// <inheritdoc />
    public Func<ExtractionModelCallEndEvent, CancellationToken, Task>? OnExtractionModelCallEnd =>
        null;

    /// <inheritdoc />
    public Func<ExtractEndEvent, CancellationToken, Task>? OnExtractEnd => null;

    /// <inheritdoc />
    public IExecuteLanguageModelCall? ExecuteLanguageModelCall => new ModelCallContext(this);

    /// <inheritdoc />
    public IExecuteTool? ExecuteTool => new ToolContext(this);

    private static ResolvableTelemetryAttribute In(Func<object?> resolve) =>
        ResolvableTelemetryAttribute.Input(resolve);

    private static ResolvableTelemetryAttribute Out(Func<object?> resolve) =>
        ResolvableTelemetryAttribute.Output(resolve);

    private static Dictionary<string, object?> Merge(
        params IEnumerable<KeyValuePair<string, object?>>[] maps
    )
    {
        var result = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var map in maps)
        {
            foreach (var pair in map)
            {
                result[pair.Key] = pair.Value;
            }
        }

        return result;
    }

    private static string Json(object? value) => JsonStrings.Serialize(value, JsonOptions);

    private static string? CallIdOf(IOperationEndEvent e) =>
        e switch
        {
            GenerateTextEndEvent result => result.CallId,
            EmbedEndEvent embed => embed.CallId,
            RerankEndEvent rerank => rerank.CallId,
            GenerateSpeechEndEvent speech => speech.CallId,
            TranscriptionEndEvent transcription => transcription.CallId,
            IObjectEndEvent objectEnd => objectEnd.CallId,
            _ => null,
        };

    private static string Iso(DateTimeOffset timestamp) =>
        timestamp.UtcDateTime.ToString(
            "yyyy-MM-dd'T'HH:mm:ss.fff'Z'",
            CultureInfo.InvariantCulture
        );

    // An undefined enum value is the port's undefined finishReason: the array holds no primitive, so the sanitizer omits it.
    private static string?[] FinishReasonAttribute(FinishReason finishReason) =>
        [
            Enum.IsDefined(typeof(FinishReason), finishReason)
                ? GenAiConventions.FormatFinishReason(finishReason)
                : null,
        ];

    private static string? ProviderMetadataJson(JsonElement? providerMetadata) =>
        providerMetadata
            is { ValueKind: not JsonValueKind.Undefined and not JsonValueKind.Null } value
            ? value.StringifyJson()
            : null;

    private static string? Joined(IReadOnlyList<AssistantContentPart> reasoning)
    {
        if (reasoning.Count == 0)
        {
            return null;
        }

        return string.Join(
            "\n",
            reasoning.OfType<AssistantReasoningPart>().Select(part => part.Text)
        );
    }

    private static string? ToolCallsJson(IReadOnlyList<GeneratedToolCall> toolCalls)
    {
        if (toolCalls.Count == 0)
        {
            return null;
        }

        var array = new JsonArray();
        foreach (var toolCall in toolCalls)
        {
            array.Add(
                new JsonObject
                {
                    ["toolCallId"] = toolCall.ToolCallId,
                    ["toolName"] = toolCall.ToolName,
                    ["input"] = ParseJson(toolCall.ArgumentsJson),
                }
            );
        }

        return array.StringifyJson();
    }

    private static string? FilesJson(IReadOnlyList<GeneratedFile> files)
    {
        if (files.Count == 0)
        {
            return null;
        }

        var array = new JsonArray();
        foreach (var file in files)
        {
            array.Add(
                new JsonObject
                {
                    ["type"] = "file",
                    ["mediaType"] = file.MediaType,
                    ["data"] = Convert.ToBase64String(file.Data),
                }
            );
        }

        return array.StringifyJson();
    }

    private static JsonNode? ParseJson(string? json)
    {
        if (json is null)
        {
            return null;
        }

        try
        {
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
            return JsonStrings.ParseNode(json);
#pragma warning restore RS0030
        }
        catch (JsonException)
        {
            return JsonValue.Create(json);
        }
    }

    // Maps to JSON.stringify of the system instructions: a string, a system message, or an array of them.
    private static JsonNode? InstructionsNode(Instructions? instructions)
    {
        if (instructions is null)
        {
            return null;
        }

        if (instructions.Text is { } text)
        {
            return JsonValue.Create(text);
        }

        var messages = instructions.Messages ?? [];
        if (messages.Count == 1)
        {
            return MessageNode(messages[0]);
        }

        var array = new JsonArray();
        foreach (var message in messages)
        {
            array.Add(MessageNode(message));
        }

        return array;
    }

    // Maps to JSON.stringify of a ModelMessage. A user message with one plain text part is the string form.
    private static JsonNode? MessageNode(ModelMessage message)
    {
        if (
            message is UserModelMessage { ProviderOptions: null, Content.Count: 1 } user
            && user.Content[0] is TextContentPart onlyText
        )
        {
            return new JsonObject { ["role"] = "user", ["content"] = onlyText.Text };
        }

        return Gateway.V4Json.Message(message);
    }

    private static JsonArray MessagesNode(IEnumerable<ModelMessage> messages)
    {
        var array = new JsonArray();
        foreach (var message in messages)
        {
            array.Add(MessageNode(message));
        }

        return array;
    }

    private static string PromptJson(
        Instructions? system,
        string? prompt,
        IReadOnlyList<ModelMessage>? messages
    )
    {
        var node = new JsonObject();
        if (InstructionsNode(system) is { } systemNode)
        {
            node["system"] = systemNode;
        }

        if (prompt is not null)
        {
            node["prompt"] = prompt;
        }

        if (messages is not null)
        {
            node["messages"] = MessagesNode(messages);
        }

        return node.StringifyJson();
    }

    private static IEnumerable<KeyValuePair<string, string?>>? NullableValues(
        IEnumerable<KeyValuePair<string, string>>? headers
    ) => headers?.Select(pair => new KeyValuePair<string, string?>(pair.Key, pair.Value));

    private static object? Setting(CallState state, string key) =>
        state.Settings.TryGetValue(key, out var value) ? value : null;

    private static void SetAttributes(
        Activity span,
        IReadOnlyDictionary<string, object?> attributes
    )
    {
        foreach (var pair in attributes)
        {
            span.SetTag(pair.Key, pair.Value);
        }
    }

    private void End(Activity? span)
    {
        if (span is null)
        {
            return;
        }

        SpanEnding?.Invoke(span);

        var current = Activity.Current;
        span.Stop();
        Activity.Current = current == span ? span.Parent : current;
    }

    private static void RecordSpanError(Activity span, object? error) =>
        TelemetrySpan.RecordError(span, error ?? "error");

    private static TelemetrySelection SelectionOf(bool? recordInputs, bool? recordOutputs) =>
        new() { RecordInputs = recordInputs, RecordOutputs = recordOutputs };

    private bool TryGetCallState(string? callId, out CallState state)
    {
        state = null!;
        return callId is not null && _callStates.TryGetValue(callId, out state!);
    }

    private Activity? StartSpan(
        string name,
        IReadOnlyDictionary<string, object?> attributes,
        ActivityContext parent
    )
    {
        var previous = Activity.Current;
        var span = _tracer.StartActivity(
            name,
            ActivityKind.Internal,
            parent,
            attributes,
            links: null,
            startTime: default
        );
        Activity.Current = previous;
        return span;
    }

    private void StartRoot(
        string callId,
        string operationId,
        TelemetrySelection telemetry,
        string? functionId,
        Dictionary<string, object?> baseTelemetryAttributes,
        Dictionary<string, object?> settings,
        Dictionary<string, object?> attributes
    )
    {
        var rootSpan = StartSpan(
            operationId,
            TelemetryAttributes.SelectAttributes(telemetry, attributes),
            Activity.Current?.Context ?? default
        );

        _callStates[callId] = new CallState(operationId, telemetry, functionId)
        {
            RootSpan = rootSpan,
            BaseTelemetryAttributes = baseTelemetryAttributes,
            Settings = settings,
        };
    }

    private void OnAudioOperationStart(
        string callId,
        string operationId,
        string provider,
        string modelId,
        bool? recordInputs,
        bool? recordOutputs,
        string? functionId,
        IReadOnlyDictionary<string, string>? headers,
        TranscriptionAudioInfo? audio,
        string? text
    )
    {
        var telemetry = SelectionOf(recordInputs, recordOutputs);
        var baseTelemetryAttributes = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["ai.model.provider"] = provider,
            ["ai.model.id"] = modelId,
        };
        foreach (var pair in headers ?? new Dictionary<string, string>())
        {
            baseTelemetryAttributes["ai.request.headers." + pair.Key] = pair.Value;
        }

        StartRoot(
            callId,
            operationId,
            telemetry,
            functionId,
            baseTelemetryAttributes,
            [],
            Merge(
                AssembleOperationNameHelpers.AssembleOperationName(operationId, functionId),
                baseTelemetryAttributes,
                new Dictionary<string, object?>
                {
                    ["ai.request.text"] = text is null ? null : In(() => text),
                    ["ai.request.audio.size"] = audio?.ByteLength is { } byteLength
                        ? In(() => byteLength)
                        : null,
                    ["ai.request.audio.mediaType"] = audio is null
                        ? null
                        : In(() => audio.MediaType),
                }
            )
        );
    }

    private void OnGenerateStart(GenerateTextStartEvent e)
    {
        var telemetry = SelectionOf(e.RecordInputs, e.RecordOutputs);
        var settings = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["maxOutputTokens"] = e.MaxOutputTokens,
            ["temperature"] = e.Temperature,
            ["topP"] = e.TopP,
            ["topK"] = e.TopK,
            ["presencePenalty"] = e.PresencePenalty,
            ["frequencyPenalty"] = e.FrequencyPenalty,
            ["stopSequences"] = e.StopSequences,
            ["seed"] = e.Seed,
            ["maxRetries"] = e.MaxRetries,
        };

        var baseTelemetryAttributes = GetBaseTelemetryAttributesHelpers.GetBaseTelemetryAttributes(
            e.Provider,
            e.ModelId,
            settings,
            e.Headers,
            e.RuntimeContext
        );

        StartRoot(
            e.CallId,
            e.OperationId,
            telemetry,
            e.FunctionId,
            baseTelemetryAttributes,
            settings,
            Merge(
                AssembleOperationNameHelpers.AssembleOperationName(e.OperationId, e.FunctionId),
                baseTelemetryAttributes,
                new Dictionary<string, object?>
                {
                    ["ai.model.provider"] = e.Provider,
                    ["ai.model.id"] = e.ModelId,
                    ["ai.prompt"] = In(() => PromptJson(e.Instructions, null, e.Messages)),
                }
            )
        );
    }

    private void OnObjectOperationStart(GenerateObjectStartEvent e)
    {
        var telemetry = SelectionOf(e.RecordInputs, e.RecordOutputs);
        var settings = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["maxOutputTokens"] = e.MaxOutputTokens,
            ["temperature"] = e.Temperature,
            ["topP"] = e.TopP,
            ["topK"] = e.TopK,
            ["presencePenalty"] = e.PresencePenalty,
            ["frequencyPenalty"] = e.FrequencyPenalty,
            ["seed"] = e.Seed,
            ["maxRetries"] = e.MaxRetries,
        };

        var baseTelemetryAttributes = GetBaseTelemetryAttributesHelpers.GetBaseTelemetryAttributes(
            e.Provider,
            e.ModelId,
            settings,
            e.Headers,
            context: null
        );

        StartRoot(
            e.CallId,
            e.OperationId,
            telemetry,
            e.FunctionId,
            baseTelemetryAttributes,
            settings,
            Merge(
                AssembleOperationNameHelpers.AssembleOperationName(e.OperationId, e.FunctionId),
                baseTelemetryAttributes,
                new Dictionary<string, object?>
                {
                    ["ai.prompt"] = In(() => PromptJson(e.System, e.Prompt, e.Messages)),
                    ["ai.schema"] = e.Schema is { } schema
                        ? In(() => schema.StringifyJson())
                        : null,
                    ["ai.schema.name"] = e.SchemaName,
                    ["ai.schema.description"] = e.SchemaDescription,
                    ["ai.settings.output"] = e.Output,
                }
            )
        );
    }

    /// <summary>Maps to <c>onObjectStepStart</c>.</summary>
    private void OnObjectStepStartCore(GenerateObjectStepStartEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        var stepOperationId =
            state.OperationId == "ai.streamObject"
                ? "ai.streamObject.doStream"
                : "ai.generateObject.doGenerate";

        var attributes = Merge(
            AssembleOperationNameHelpers.AssembleOperationName(stepOperationId, state.FunctionId),
            state.BaseTelemetryAttributes,
            new Dictionary<string, object?>
            {
                ["ai.prompt.messages"] = In(() =>
                    e.PromptMessages is { } promptMessages
                        ? StringifyForTelemetry.StringifyForTelemetryPrompt(promptMessages)
                        : null
                ),
                ["gen_ai.system"] = e.Provider,
                ["gen_ai.request.model"] = e.ModelId,
                ["gen_ai.request.frequency_penalty"] = Setting(state, "frequencyPenalty"),
                ["gen_ai.request.max_tokens"] = Setting(state, "maxOutputTokens"),
                ["gen_ai.request.presence_penalty"] = Setting(state, "presencePenalty"),
                ["gen_ai.request.temperature"] = Setting(state, "temperature"),
                ["gen_ai.request.top_k"] = Setting(state, "topK"),
                ["gen_ai.request.top_p"] = Setting(state, "topP"),
            }
        );

        state.StepSpan = StartSpan(
            stepOperationId,
            TelemetryAttributes.SelectAttributes(state.Telemetry, attributes),
            state.RootSpan.Context
        );
    }

    /// <summary>Maps to <c>onObjectStepEnd</c>.</summary>
    private void OnObjectStepEndCore(GenerateObjectStepEndEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.StepSpan is null)
        {
            return;
        }

        if (e.FinishReason == FinishReason.Error)
        {
            state.StepSpan.SetStatus(ActivityStatusCode.Error);
        }

        SetAttributes(
            state.StepSpan,
            TelemetryAttributes.SelectAttributes(
                state.Telemetry,
                new Dictionary<string, object?>
                {
                    ["ai.response.finishReason"] = GenAiConventions.FormatFinishReason(
                        e.FinishReason
                    ),
                    ["ai.response.object"] = Out(() =>
                    {
                        try
                        {
                            return JsonParsing.IsParsable(e.ObjectText)
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
                                ? JsonStrings.ParseNode(e.ObjectText)?.StringifyJson()
#pragma warning restore RS0030
                                : e.ObjectText;
                        }
                        catch (JsonException)
                        {
                            return e.ObjectText;
                        }
                    }),
                    ["ai.response.id"] = e.Response.Id,
                    ["ai.response.model"] = e.Response.ModelId,
                    ["ai.response.timestamp"] = Iso(e.Response.Timestamp),
                    ["ai.response.providerMetadata"] = ProviderMetadataJson(e.ProviderMetadata),
                    ["ai.usage.inputTokens"] = TelemetryAttributes.Count(e.Usage.InputTokens),
                    ["ai.usage.outputTokens"] = TelemetryAttributes.Count(e.Usage.OutputTokens),
                    ["ai.usage.totalTokens"] = TelemetryAttributes.Count(e.Usage.TotalTokens),
                    ["ai.usage.reasoningTokens"] = TelemetryAttributes.Count(
                        e.Usage.ReasoningTokens
                    ),
                    ["ai.usage.cachedInputTokens"] = TelemetryAttributes.Count(
                        e.Usage.CacheReadTokens
                    ),
                    ["gen_ai.response.finish_reasons"] = FinishReasonAttribute(e.FinishReason),
                    ["gen_ai.response.id"] = e.Response.Id,
                    ["gen_ai.response.model"] = e.Response.ModelId,
                    ["gen_ai.usage.input_tokens"] = TelemetryAttributes.Count(e.Usage.InputTokens),
                    ["gen_ai.usage.output_tokens"] = TelemetryAttributes.Count(
                        e.Usage.OutputTokens
                    ),
                }
            )
        );

        if (e.MsToFirstChunk is { } msToFirstChunk)
        {
            state.StepSpan.AddEvent(
                new ActivityEvent(
                    "ai.stream.firstChunk",
                    tags: new ActivityTagsCollection
                    {
                        { "ai.stream.msToFirstChunk", msToFirstChunk },
                    }
                )
            );
            state.StepSpan.SetTag("ai.stream.msToFirstChunk", msToFirstChunk);
        }

        End(state.StepSpan);
        state.StepSpan = null;
    }

    private void OnEmbedOperationStart(EmbedStartEvent e)
    {
        var telemetry = SelectionOf(e.RecordInputs, e.RecordOutputs);
        var settings = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["maxRetries"] = e.MaxRetries,
        };
        var baseTelemetryAttributes = GetBaseTelemetryAttributesHelpers.GetBaseTelemetryAttributes(
            e.Provider,
            e.ModelId,
            settings,
            NullableValues(e.Headers),
            e.RuntimeContext
        );

        var isMany = e.OperationId == "ai.embedMany";
        StartRoot(
            e.CallId,
            e.OperationId,
            telemetry,
            e.FunctionId,
            baseTelemetryAttributes,
            settings,
            Merge(
                AssembleOperationNameHelpers.AssembleOperationName(e.OperationId, e.FunctionId),
                baseTelemetryAttributes,
                isMany
                    ? new Dictionary<string, object?>
                    {
                        ["ai.values"] = In(() => (e.Value.Many ?? []).Select(Json).ToArray()),
                    }
                    : new Dictionary<string, object?> { ["ai.value"] = In(() => Json(e.Value.One)) }
            )
        );
    }

    private void OnStepStartCore(GenerateTextStepStartEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        var stepOperationId =
            state.OperationId == "ai.streamText"
                ? "ai.streamText.doStream"
                : "ai.generateText.doGenerate";

        var attributes = Merge(
            AssembleOperationNameHelpers.AssembleOperationName(stepOperationId, state.FunctionId),
            state.BaseTelemetryAttributes,
            new Dictionary<string, object?>
            {
                ["ai.model.provider"] = e.Provider,
                ["ai.model.id"] = e.ModelId,
                ["ai.prompt.messages"] = In(() =>
                    e.PromptMessages is { } promptMessages
                        ? StringifyForTelemetry.StringifyForTelemetryPrompt(promptMessages)
                        : null
                ),
                ["ai.prompt.tools"] = In(() =>
                    e.StepTools?.Select(tool => Json(RedactToolDefinition.Redact(tool))).ToArray()
                ),
                ["ai.prompt.toolChoice"] = In(() =>
                    e.StepToolChoice is { } toolChoice ? ToolChoiceJson(toolChoice) : null
                ),
                ["gen_ai.system"] = e.Provider,
                ["gen_ai.request.model"] = e.ModelId,
                ["gen_ai.request.frequency_penalty"] = Setting(state, "frequencyPenalty"),
                ["gen_ai.request.max_tokens"] = Setting(state, "maxOutputTokens"),
                ["gen_ai.request.presence_penalty"] = Setting(state, "presencePenalty"),
                ["gen_ai.request.stop_sequences"] = Setting(state, "stopSequences"),
                ["gen_ai.request.temperature"] = Setting(state, "temperature"),
                ["gen_ai.request.top_k"] = Setting(state, "topK"),
                ["gen_ai.request.top_p"] = Setting(state, "topP"),
            }
        );

        state.StepSpan = StartSpan(
            stepOperationId,
            TelemetryAttributes.SelectAttributes(state.Telemetry, attributes),
            state.RootSpan.Context
        );
    }

    private static string ToolChoiceJson(ToolChoice toolChoice) =>
        toolChoice is ToolChoice.NamedChoice named
            ? "{\"type\":\"tool\",\"toolName\":" + JsonStrings.Serialize(named.ToolName) + "}"
            : "{\"type\":" + JsonStrings.Serialize(toolChoice.Type) + "}";

    private void OnToolExecutionStartCore(ToolExecutionStartEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.StepSpan is null)
        {
            return;
        }

        var toolCall = e.ToolCall;
        var attributes = Merge(
            AssembleOperationNameHelpers.AssembleOperationName("ai.toolCall", state.FunctionId),
            state.BaseTelemetryAttributes.Where(pair =>
                pair.Key.StartsWith("ai.settings.context.", StringComparison.Ordinal)
            ),
            new Dictionary<string, object?>
            {
                ["ai.toolCall.name"] = toolCall.ToolName,
                ["ai.toolCall.id"] = toolCall.ToolCallId,
                ["ai.toolCall.args"] = Out(() =>
                    // Upstream stringifies the parsed input, so the attribute is compact JSON, not the raw text of the model.
                    ParseJson(toolCall.ArgumentsJson)?.StringifyJson()
                    ?? toolCall.ArgumentsJson
                ),
            }
        );

        var toolSpan = StartSpan(
            "ai.toolCall",
            TelemetryAttributes.SelectAttributes(state.Telemetry, attributes),
            state.StepSpan.Context
        );
        if (toolSpan is not null)
        {
            state.ToolSpans[toolCall.ToolCallId] = toolSpan;
        }
    }

    private void OnToolExecutionEndCore(ToolExecutionEndEvent e)
    {
        if (
            !TryGetCallState(e.CallId, out var state)
            || !state.ToolSpans.TryGetValue(e.ToolCall.ToolCallId, out var span)
        )
        {
            return;
        }

        if (!e.ToolOutput.IsError)
        {
            SetAttributes(
                span,
                TelemetryAttributes.SelectAttributes(
                    state.Telemetry,
                    new Dictionary<string, object?>
                    {
                        ["ai.toolCall.result"] = Out(() => e.ToolOutput.OutputJson),
                    }
                )
            );
        }
        else
        {
            RecordSpanError(span, e.ToolOutput.Error);
        }

        End(span);
        state.ToolSpans.Remove(e.ToolCall.ToolCallId);
    }

    private static Dictionary<string, object?> UsageAttributes(LanguageModelUsage usage) =>
        new()
        {
            ["ai.usage.inputTokens"] = TelemetryAttributes.Count(usage.InputTokens),
            ["ai.usage.outputTokens"] = TelemetryAttributes.Count(usage.OutputTokens),
            ["ai.usage.totalTokens"] = TelemetryAttributes.Count(usage.TotalTokens),
            ["ai.usage.reasoningTokens"] = TelemetryAttributes.Count(usage.ReasoningTokens),
            ["ai.usage.cachedInputTokens"] = TelemetryAttributes.Count(usage.CacheReadTokens),
            ["ai.usage.inputTokenDetails.noCacheTokens"] = TelemetryAttributes.Count(
                usage.NoCacheInputTokens
            ),
            ["ai.usage.inputTokenDetails.cacheReadTokens"] = TelemetryAttributes.Count(
                usage.CacheReadTokens
            ),
            ["ai.usage.inputTokenDetails.cacheWriteTokens"] = TelemetryAttributes.Count(
                usage.CacheWriteTokens
            ),
            ["ai.usage.outputTokenDetails.textTokens"] = TelemetryAttributes.Count(
                usage.TextTokens
            ),
            ["ai.usage.outputTokenDetails.reasoningTokens"] = TelemetryAttributes.Count(
                usage.ReasoningTokens
            ),
        };

    private void OnStepEndCore(StepResult e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.StepSpan is null)
        {
            return;
        }

        if (e.FinishReason == FinishReason.Error)
        {
            state.StepSpan.SetStatus(ActivityStatusCode.Error);
        }

        var isStreamText = state.OperationId == "ai.streamText";
        SetAttributes(
            state.StepSpan,
            TelemetryAttributes.SelectAttributes(
                state.Telemetry,
                Merge(
                    new Dictionary<string, object?>
                    {
                        ["ai.response.finishReason"] = GenAiConventions.FormatFinishReason(
                            e.FinishReason
                        ),
                        ["ai.response.text"] = Out(() => e.Text),
                        ["ai.response.reasoning"] = Out(() => Joined(e.Reasoning)),
                        ["ai.response.toolCalls"] = Out(() => ToolCallsJson(e.ToolCalls)),
                        ["ai.response.files"] = Out(() => FilesJson(e.Files)),
                        ["ai.response.id"] = e.Response.Id,
                        ["ai.response.model"] = e.Response.ModelId,
                        ["ai.response.timestamp"] = Iso(e.Response.Timestamp),
                        ["ai.response.providerMetadata"] = ProviderMetadataJson(e.ProviderMetadata),
                        ["ai.response.msToFirstChunk"] = isStreamText
                            ? e.Performance.TimeToFirstOutputMs
                            : null,
                        ["ai.response.msToFinish"] = isStreamText
                            ? e.Performance.ResponseTimeMs
                            : null,
                        ["ai.response.avgOutputTokensPerSecond"] = isStreamText
                            ? e.Performance.EffectiveOutputTokensPerSecond
                            : null,
                    },
                    UsageAttributes(e.Usage),
                    new Dictionary<string, object?>
                    {
                        ["gen_ai.response.finish_reasons"] = FinishReasonAttribute(e.FinishReason),
                        ["gen_ai.response.id"] = e.Response.Id,
                        ["gen_ai.response.model"] = e.Response.ModelId,
                        ["gen_ai.usage.input_tokens"] = TelemetryAttributes.Count(
                            e.Usage.InputTokens
                        ),
                        ["gen_ai.usage.output_tokens"] = TelemetryAttributes.Count(
                            e.Usage.OutputTokens
                        ),
                    }
                )
            )
        );

        if (isStreamText && e.Performance.TimeToFirstOutputMs is { } timeToFirstOutputMs)
        {
            state.StepSpan.AddEvent(
                new ActivityEvent(
                    "ai.stream.firstChunk",
                    tags: new ActivityTagsCollection
                    {
                        { "ai.response.msToFirstChunk", timeToFirstOutputMs },
                    }
                )
            );
        }

        if (isStreamText)
        {
            state.StepSpan.AddEvent(
                new ActivityEvent(
                    "ai.stream.finish",
                    tags: new ActivityTagsCollection
                    {
                        { "ai.response.msToFinish", e.Performance.ResponseTimeMs },
                        {
                            "ai.response.avgOutputTokensPerSecond",
                            e.Performance.EffectiveOutputTokensPerSecond
                        },
                    }
                )
            );
        }

        End(state.StepSpan);
        state.StepSpan = null;
    }

    private void OnStepErrorCore(GenerateTextStepErrorEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.StepSpan is null)
        {
            return;
        }

        RecordSpanError(state.StepSpan, e.Error);
        End(state.StepSpan);
        state.StepSpan = null;
    }

    private void OnGenerateEnd(GenerateTextEndEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        if (e.FinishReason == FinishReason.Error)
        {
            state.RootSpan.SetStatus(ActivityStatusCode.Error);
        }

        SetAttributes(
            state.RootSpan,
            TelemetryAttributes.SelectAttributes(
                state.Telemetry,
                Merge(
                    new Dictionary<string, object?>
                    {
                        ["ai.response.finishReason"] = GenAiConventions.FormatFinishReason(
                            e.FinishReason
                        ),
                        ["ai.response.text"] = Out(() => e.Text),
                        ["ai.response.reasoning"] = Out(() => Joined(e.FinalStep.Reasoning)),
                        ["ai.response.toolCalls"] = Out(() => ToolCallsJson(e.ToolCalls)),
                        ["ai.response.files"] = Out(() => FilesJson(e.Files)),
                        ["ai.response.providerMetadata"] = ProviderMetadataJson(
                            e.FinalStep.ProviderMetadata
                        ),
                    },
                    UsageAttributes(e.Usage)
                )
            )
        );

        End(state.RootSpan);
        _callStates.TryRemove(e.CallId, out _);
    }

    private void OnObjectOperationEnd(IObjectEndEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        if (e.FinishReason == FinishReason.Error)
        {
            state.RootSpan.SetStatus(ActivityStatusCode.Error);
        }

        SetAttributes(
            state.RootSpan,
            TelemetryAttributes.SelectAttributes(
                state.Telemetry,
                new Dictionary<string, object?>
                {
                    ["ai.response.finishReason"] = GenAiConventions.FormatFinishReason(
                        e.FinishReason
                    ),
                    ["ai.response.object"] = Out(() => e.ObjectJson),
                    ["ai.response.providerMetadata"] = ProviderMetadataJson(e.ProviderMetadata),
                    ["ai.usage.inputTokens"] = TelemetryAttributes.Count(e.Usage.InputTokens),
                    ["ai.usage.outputTokens"] = TelemetryAttributes.Count(e.Usage.OutputTokens),
                    ["ai.usage.totalTokens"] = TelemetryAttributes.Count(e.Usage.TotalTokens),
                    ["ai.usage.reasoningTokens"] = TelemetryAttributes.Count(
                        e.Usage.ReasoningTokens
                    ),
                    ["ai.usage.cachedInputTokens"] = TelemetryAttributes.Count(
                        e.Usage.CacheReadTokens
                    ),
                }
            )
        );

        End(state.RootSpan);
        _callStates.TryRemove(e.CallId, out _);
    }

    private void OnEmbedOperationEnd(EmbedEndEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        var isMany = state.OperationId == "ai.embedMany";
        SetAttributes(
            state.RootSpan,
            TelemetryAttributes.SelectAttributes(
                state.Telemetry,
                Merge(
                    isMany
                        ? new Dictionary<string, object?>
                        {
                            ["ai.embeddings"] = Out(() =>
                                (e.Embedding.Many ?? []).Select(Json).ToArray()
                            ),
                        }
                        : new Dictionary<string, object?>
                        {
                            ["ai.embedding"] = Out(() => Json(e.Embedding.One)),
                        },
                    new Dictionary<string, object?>
                    {
                        ["ai.usage.tokens"] = TelemetryAttributes.Count(e.Usage.Tokens),
                    }
                )
            )
        );

        End(state.RootSpan);
        _callStates.TryRemove(e.CallId, out _);
    }

    private void OnEmbedStartCore(EmbeddingModelCallStartEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        var attributes = Merge(
            AssembleOperationNameHelpers.AssembleOperationName(e.OperationId, state.FunctionId),
            state.BaseTelemetryAttributes,
            new Dictionary<string, object?>
            {
                ["ai.values"] = In(() => e.Values.Select(Json).ToArray()),
            }
        );

        var embedSpan = StartSpan(
            e.OperationId,
            TelemetryAttributes.SelectAttributes(state.Telemetry, attributes),
            state.RootSpan.Context
        );
        if (embedSpan is not null)
        {
            state.EmbedSpans[e.EmbedCallId] = embedSpan;
        }
    }

    private void OnEmbedEndCore(EmbeddingModelCallEndEvent e)
    {
        if (
            !TryGetCallState(e.CallId, out var state)
            || !state.EmbedSpans.TryGetValue(e.EmbedCallId, out var span)
        )
        {
            return;
        }

        SetAttributes(
            span,
            TelemetryAttributes.SelectAttributes(
                state.Telemetry,
                new Dictionary<string, object?>
                {
                    ["ai.embeddings"] = Out(() => e.Embeddings.Select(Json).ToArray()),
                    ["ai.usage.tokens"] = TelemetryAttributes.Count(e.Usage.Tokens),
                }
            )
        );

        End(span);
        state.EmbedSpans.TryRemove(e.EmbedCallId, out _);
    }

    private void OnRerankOperationStart(RerankStartEvent e)
    {
        var telemetry = SelectionOf(e.RecordInputs, e.RecordOutputs);
        var settings = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["maxRetries"] = e.MaxRetries,
        };
        var baseTelemetryAttributes = GetBaseTelemetryAttributesHelpers.GetBaseTelemetryAttributes(
            e.Provider,
            e.ModelId,
            settings,
            NullableValues(e.Headers),
            e.RuntimeContext
        );

        StartRoot(
            e.CallId,
            e.OperationId,
            telemetry,
            e.FunctionId,
            baseTelemetryAttributes,
            settings,
            Merge(
                AssembleOperationNameHelpers.AssembleOperationName(e.OperationId, e.FunctionId),
                baseTelemetryAttributes,
                new Dictionary<string, object?>
                {
                    ["ai.documents"] = In(() => e.Documents.Select(Json).ToArray()),
                }
            )
        );
    }

    private void OnRerankOperationEnd(RerankEndEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        End(state.RootSpan);
        _callStates.TryRemove(e.CallId, out _);
    }

    private void OnRerankStartCore(RerankingModelCallStartEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        var attributes = Merge(
            AssembleOperationNameHelpers.AssembleOperationName(e.OperationId, state.FunctionId),
            state.BaseTelemetryAttributes,
            new Dictionary<string, object?>
            {
                ["ai.documents"] = In(() => e.Documents.Select(Json).ToArray()),
            }
        );

        state.RerankSpan = StartSpan(
            e.OperationId,
            TelemetryAttributes.SelectAttributes(state.Telemetry, attributes),
            state.RootSpan.Context
        );
    }

    private void OnRerankEndCore(RerankingModelCallEndEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RerankSpan is null)
        {
            return;
        }

        SetAttributes(
            state.RerankSpan,
            TelemetryAttributes.SelectAttributes(
                state.Telemetry,
                new Dictionary<string, object?>
                {
                    ["ai.ranking.type"] = e.DocumentsType,
                    ["ai.ranking"] = Out(() =>
                        e
                            .Ranking.Select(r =>
                                Json(new { index = r.Index, relevanceScore = r.RelevanceScore })
                            )
                            .ToArray()
                    ),
                }
            )
        );

        End(state.RerankSpan);
        state.RerankSpan = null;
    }

    private void OnDecideOperationStart(DecideEvent e)
    {
        var telemetry = SelectionOf(e.RecordInputs, e.RecordOutputs);
        var settings = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["maxRetries"] = e.MaxRetries,
        };
        var baseTelemetryAttributes = GetBaseTelemetryAttributesHelpers.GetBaseTelemetryAttributes(
            e.Provider,
            e.ModelId,
            settings,
            NullableValues(e.Headers),
            e.RuntimeContext
        );

        StartRoot(
            e.CallId,
            e.OperationId,
            telemetry,
            e.FunctionId,
            baseTelemetryAttributes,
            settings,
            Merge(
                AssembleOperationNameHelpers.AssembleOperationName(e.OperationId, e.FunctionId),
                baseTelemetryAttributes,
                new Dictionary<string, object?>
                {
                    ["ai.decision.state"] = e.State is null
                        ? null
                        : In(() =>
                            StringifyForTelemetry.StringifyDecisionStateForTelemetry(e.State)
                        ),
                    ["ai.decision.questions"] = In(() =>
                        StringifyForTelemetry.StringifyQuestions(e.Questions)
                    ),
                }
            )
        );
    }

    private void OnDecideOperationEnd(DecideEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        SetAttributes(
            state.RootSpan,
            TelemetryAttributes.SelectAttributes(
                state.Telemetry,
                new Dictionary<string, object?>
                {
                    ["ai.decision.answers"] = e.Answers is null
                        ? null
                        : Out(() => StringifyForTelemetry.StringifyDecisionAnswers(e.Answers)),
                }
            )
        );
        End(state.RootSpan);
        _callStates.TryRemove(e.CallId, out _);
    }

    private void OnDecisionModelCallStartCore(DecisionModelEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        var attributes = Merge(
            AssembleOperationNameHelpers.AssembleOperationName(e.OperationId, state.FunctionId),
            state.BaseTelemetryAttributes,
            new Dictionary<string, object?>
            {
                ["ai.decision.state"] = e.State is null
                    ? null
                    : In(() => StringifyForTelemetry.StringifyDecisionModelState(e.State)),
                ["ai.decision.questions"] = In(() =>
                    StringifyForTelemetry.StringifyQuestions(e.Questions)
                ),
            }
        );

        state.DecisionSpan = StartSpan(
            e.OperationId,
            TelemetryAttributes.SelectAttributes(state.Telemetry, attributes),
            state.RootSpan.Context
        );
    }

    private void OnDecisionModelCallEndCore(DecisionModelEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.DecisionSpan is null)
        {
            return;
        }

        SetAttributes(
            state.DecisionSpan,
            TelemetryAttributes.SelectAttributes(
                state.Telemetry,
                new Dictionary<string, object?>
                {
                    ["ai.decision.answers"] = e.Answers is null
                        ? null
                        : Out(() => StringifyForTelemetry.StringifyDecisionAnswers(e.Answers)),
                    ["ai.usage.inputTokens"] = TelemetryAttributes.Count(e.Usage?.InputTokens),
                    ["ai.usage.outputTokens"] = TelemetryAttributes.Count(e.Usage?.OutputTokens),
                    ["ai.response.providerMetadata"] = ProviderMetadataJson(e.ProviderMetadata),
                }
            )
        );
        End(state.DecisionSpan);
        state.DecisionSpan = null;
    }

    private void OnAudioOperationEnd(
        string callId,
        bool isSpeech,
        TranscriptionAudioInfo? inputAudio,
        GenerateSpeechAudioInfo? outputAudio,
        string? transcript,
        JsonElement? usage,
        JsonElement? providerMetadata
    )
    {
        if (!TryGetCallState(callId, out var state) || state.RootSpan is null)
        {
            return;
        }

        var attributes = new Dictionary<string, object?>
        {
            ["ai.request.audio.size"] =
                !isSpeech && inputAudio?.ByteLength is { } inputSize ? In(() => inputSize) : null,
            ["ai.request.audio.mediaType"] =
                !isSpeech && inputAudio is not null ? In(() => inputAudio.MediaType) : null,
            ["ai.response.text"] = transcript is null ? null : Out(() => transcript),
            ["ai.response.audio.size"] =
                isSpeech && outputAudio is not null ? Out(() => outputAudio.ByteLength) : null,
            ["ai.response.audio.mediaType"] =
                isSpeech && outputAudio is not null ? Out(() => outputAudio.MediaType) : null,
            ["ai.response.audio.format"] =
                isSpeech && outputAudio is not null ? Out(() => outputAudio.Format) : null,
        };
        foreach (var pair in ProviderUsageAttributes.GetProviderUsageAttributes(usage, "ai.usage"))
        {
            attributes[pair.Key] = pair.Value;
        }

        attributes["ai.response.usage"] = usage is { ValueKind: not JsonValueKind.Undefined } value
            ? value.StringifyJson()
            : null;
        attributes["ai.response.providerMetadata"] = ProviderMetadataJson(providerMetadata);

        SetAttributes(
            state.RootSpan,
            TelemetryAttributes.SelectAttributes(state.Telemetry, attributes)
        );
        End(state.RootSpan);
        _callStates.TryRemove(callId, out _);
    }

    private void OnAbortCore(StreamAbortContext e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        foreach (var toolSpan in state.ToolSpans.Values)
        {
            End(toolSpan);
        }

        state.ToolSpans.Clear();

        if (state.StepSpan is not null)
        {
            End(state.StepSpan);
            state.StepSpan = null;
        }

        foreach (var embedSpan in state.EmbedSpans.Values)
        {
            End(embedSpan);
        }

        state.EmbedSpans.Clear();

        if (state.RerankSpan is not null)
        {
            End(state.RerankSpan);
            state.RerankSpan = null;
        }

        if (state.DecisionSpan is not null)
        {
            End(state.DecisionSpan);
            state.DecisionSpan = null;
        }

        End(state.RootSpan);
        _callStates.TryRemove(e.CallId, out _);
    }

    private void OnErrorCore(TelemetryErrorEvent e)
    {
        if (!TryGetCallState(e.CallId, out var state) || state.RootSpan is null)
        {
            return;
        }

        if (state.StepSpan is not null)
        {
            RecordSpanError(state.StepSpan, e.Error);
            End(state.StepSpan);
        }

        foreach (var embedSpan in state.EmbedSpans.Values)
        {
            RecordSpanError(embedSpan, e.Error);
            End(embedSpan);
        }

        state.EmbedSpans.Clear();

        if (state.RerankSpan is not null)
        {
            RecordSpanError(state.RerankSpan, e.Error);
            End(state.RerankSpan);
            state.RerankSpan = null;
        }

        if (state.DecisionSpan is not null)
        {
            RecordSpanError(state.DecisionSpan, e.Error);
            End(state.DecisionSpan);
            state.DecisionSpan = null;
        }

        RecordSpanError(state.RootSpan, e.Error);

        End(state.RootSpan);
        _callStates.TryRemove(e.CallId!, out _);
    }

    // Runs a call with the span as the active one, like context.with, so spans a nested call starts become its children.
    private static async Task<T> RunInSpanAsync<T>(Activity? span, Func<Task<T>> execute)
    {
        if (span is null)
        {
            return await execute().ConfigureAwait(false);
        }

        var previous = Activity.Current;
        Activity.Current = span;
        try
        {
            return await execute().ConfigureAwait(false);
        }
        finally
        {
            Activity.Current = previous;
        }
    }

    /// <summary>Maps to <c>executeLanguageModelCall</c>. Runs the provider call with the active step span.</summary>
    private sealed class ModelCallContext(LegacyOpenTelemetry owner) : IExecuteLanguageModelCall
    {
        public Task<T> ExecuteAsync<T>(
            ExecuteLanguageModelCallOptions<T> options,
            CancellationToken cancellationToken
        )
        {
            var span = owner.TryGetCallState(options.CallId, out var state) ? state.StepSpan : null;
            return RunInSpanAsync(span, options.Execute);
        }
    }

    /// <summary>Maps to <c>executeTool</c>. Runs the tool with its <c>ai.toolCall</c> span active.</summary>
    private sealed class ToolContext(LegacyOpenTelemetry owner) : IExecuteTool
    {
        public Task<T> ExecuteAsync<T>(
            ExecuteToolOptions<T> options,
            CancellationToken cancellationToken
        )
        {
            Activity? span = null;
            if (owner.TryGetCallState(options.CallId, out var state))
            {
                state.ToolSpans.TryGetValue(options.ToolCallId, out span);
            }

            return RunInSpanAsync(span, options.Execute);
        }
    }

    private sealed class CallState(
        string operationId,
        TelemetrySelection telemetry,
        string? functionId
    )
    {
        public string OperationId { get; } = operationId;

        public TelemetrySelection Telemetry { get; } = telemetry;

        public string? FunctionId { get; } = functionId;

        public Activity? RootSpan { get; init; }

        public Activity? StepSpan { get; set; }

        public ConcurrentDictionary<string, Activity> EmbedSpans { get; } =
            new(StringComparer.Ordinal);

        public Activity? RerankSpan { get; set; }

        public Activity? DecisionSpan { get; set; }

        public Dictionary<string, Activity> ToolSpans { get; } = new(StringComparer.Ordinal);

        public Dictionary<string, object?> BaseTelemetryAttributes { get; init; } = [];

        public Dictionary<string, object?> Settings { get; init; } = [];
    }
}
