// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using Vercel.AI.GenerateObject;
using Vercel.AI.GenerateText;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.Util;
using JsonStrings = Vercel.AI.ProviderUtils.JsonStrings;

namespace Vercel.AI;

// Maps to the eventProcessor TransformStream of streamText. It reads the parts that the stream transforms produced, forwards them to
// the consumers, and records the steps, the results, and the callbacks from them. The step loop reads the recorded steps.
internal sealed class StreamTextEventProcessor
{
    // Stands in for upstream's `vi.spyOn(notifyModule, 'notify')`: a test sets it to see each completion event this builds.
    internal static readonly AsyncLocal<Action<GenerateTextEndEvent>?> s_endEventObserver = new();

    private readonly StreamTextOptions _options;
    private readonly StreamAbort _abort;
    private readonly CancellationToken _abortToken;
    private readonly SteeringRun? _steeringRun;
    private readonly TaskCompletionSource<string> _textSource;
    private readonly TaskCompletionSource<FinishReason> _finishSource;
    private readonly TaskCompletionSource<LanguageModelUsage> _usageSource;
    private readonly TaskCompletionSource<IReadOnlyList<StepResult>> _stepsSource;
    private readonly TaskCompletionSource<JsonElement?> _outputSource;
    private readonly StreamTextErrorHandling _errors;
    private readonly bool _collectContent;
    private readonly object _gate = new();
    private readonly List<StepResult> _steps = [];

    // The response messages of each step as the step loop continues with them. OnStepEnd cannot reach them, unlike StepResponse.Messages.
    private readonly List<IReadOnlyList<ModelMessage>> _continuationMessages = [];
    private readonly Dictionary<int, TaskCompletionSource<bool>> _stepWaiters = [];
    private readonly TaskCompletionSource<bool> _ended = new(
        TaskCreationOptions.RunContinuationsAsynchronously
    );

    // the data of the step that is being recorded:
    private readonly StreamContentAccumulator _stepContentAccumulator;
    private List<ExecutedTool> _executedResults = [];
    private LanguageModelRequestMetadata _recordedRequest = LanguageModelRequestMetadata.Empty;
    private IReadOnlyList<CallWarning> _recordedWarnings = [];
    private FinishReason? _recordedFinishReason;
    private StoppedBy? _recordedStoppedBy;
    private readonly StoppedByRecord _stoppedByRecord;
    private LanguageModelUsage? _recordedTotalUsage;
    private NoOutputGeneratedException? _recordedNoOutputError;

    // the step that has started but not ended and its last error that a stream retry did not handle, reported to onStepError
    // when the stream ends before the step produces a result:
    private GenerateTextStepStartEvent? _openStep;
    private Exception? _openStepError;
    private Exception? _openStepRawError;

    public StreamTextEventProcessor(
        StreamTextOptions options,
        StreamAbort abort,
        SteeringRun? steeringRun,
        TaskCompletionSource<string> textSource,
        TaskCompletionSource<FinishReason> finishSource,
        TaskCompletionSource<LanguageModelUsage> usageSource,
        TaskCompletionSource<IReadOnlyList<StepResult>> stepsSource,
        TaskCompletionSource<JsonElement?> outputSource,
        StreamTextErrorHandling errors,
        bool collectContent,
        StoppedByRecord stoppedByRecord
    )
    {
        _stoppedByRecord = stoppedByRecord;
        _options = options;
        _abort = abort;
        _abortToken = abort.Token;
        _steeringRun = steeringRun;
        _textSource = textSource;
        _finishSource = finishSource;
        _usageSource = usageSource;
        _stepsSource = stepsSource;
        _outputSource = outputSource;
        _errors = errors;
        _collectContent = collectContent;
        _stepContentAccumulator = new StreamContentAccumulator(
            collectContent,
            strictPartLifecycle: true
        );
    }

    // A transform that stopped the stream cancelled the abort token, but the results still settle, so the callbacks get no token then.
    private CancellationToken Token =>
        _abort.StoppedByTransform ? CancellationToken.None : _abortToken;

    // The id of the call, set by the step loop. It is the id of the steps the processor records.
    public string CallId { get; set; } = string.Empty;

    // The response messages of the initial approvals, set by the step loop. Maps to initialResponseMessages.
    public IReadOnlyList<ModelMessage> InitialResponseMessages { get; set; } = [];

    // The steps that the processor recorded. The step loop reads them after WaitForStepAsync returned.
    public List<StepResult> Steps => _steps;

    // The messages that the step loop adds to the history after the step at stepIndex.
    public IReadOnlyList<ModelMessage> ContinuationMessages(int stepIndex)
    {
        lock (_gate)
        {
            return _continuationMessages[stepIndex];
        }
    }

    // Set by the step loop when a step starts. Maps to `openStep = { event: stepStartEvent }`.
    public GenerateTextStepStartEvent? OpenStep
    {
        get => Volatile.Read(ref _openStep);
        set => Volatile.Write(ref _openStep, value);
    }

    public StepResult[] SnapshotSteps()
    {
        lock (_gate)
        {
            return _steps.ToArray();
        }
    }

    // Maps to awaiting stepFinish. It is false when the stream ended before the step was recorded.
    public async Task<bool> WaitForStepAsync(int stepCount)
    {
        TaskCompletionSource<bool> waiter;
        lock (_gate)
        {
            if (_steps.Count >= stepCount)
            {
                return true;
            }

            if (!_stepWaiters.TryGetValue(stepCount, out waiter!))
            {
                waiter = new TaskCompletionSource<bool>(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                _stepWaiters[stepCount] = waiter;
            }
        }

        var raced = await Task.WhenAny(waiter.Task, _ended.Task).ConfigureAwait(false);
        lock (_gate)
        {
            return _steps.Count >= stepCount;
        }
    }

    public async Task RunAsync(
        PartBuffer source,
        PartBuffer target,
        CancellationToken cancellationToken
    )
    {
        var nextChunkStartsRetry = false;
        try
        {
            await foreach (var part in source.Read(cancellationToken).ConfigureAwait(false))
            {
                if (part is StreamRetryBoundaryPart boundary)
                {
                    // The boundary replaces what the step recorded for the cancelled model call. It is not sent on.
                    _stepContentAccumulator.Reset();
                    _executedResults = [];
                    _recordedRequest = boundary.Request;
                    _recordedWarnings = boundary.Warnings;
                    nextChunkStartsRetry = true;
                    continue;
                }

                if (nextChunkStartsRetry)
                {
                    // A provider can reuse a part instance, so the marking must not fail when the key exists.
                    if (!Util.ArrayOutputStream.ArrayRetryStarts.TryGetValue(part, out _))
                    {
                        Util.ArrayOutputStream.ArrayRetryStarts.Add(part, part);
                    }
                    nextChunkStartsRetry = false;
                }

                // A slow consumer pauses the processor, like upstream's pull model.
                await target.WaitForRoomAsync(cancellationToken).ConfigureAwait(false);
                // Maps to stepContentAccumulator.addPart: the part was forwarded and reported to OnChunk already. A part
                // that breaks the lifecycle is followed by an error part and is not processed any further.
                var contentError = _stepContentAccumulator.AddPart(part);
                if (contentError != null)
                {
                    target.Add(part);
                    await StreamTextErrorHandling
                        .NotifyChunkAsync(_options, part, cancellationToken)
                        .ConfigureAwait(false);
                    target.Add(new ErrorPart(contentError));
                    continue;
                }

                target.Add(part);
                await ProcessAsync(part, target).ConfigureAwait(false);
            }

            await FlushAsync(target).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // The consumers stopped reading. Nobody waits for the stream, so there is nothing to report.
            _textSource.TrySetCanceled();
            _finishSource.TrySetCanceled();
            _usageSource.TrySetCanceled();
            _stepsSource.TrySetCanceled();
            target.Complete();
        }
        catch (Exception exception)
        {
            _steeringRun?.End(SteeringNotDeliveredReason.Error);
            _textSource.TrySetException(exception);
            _finishSource.TrySetException(exception);
            _usageSource.TrySetException(exception);
            _stepsSource.TrySetException(exception);
            var streamError = exception;
            // an erroring stream skips the flush: report the failed step, then the error to telemetry:
            var wrappedError = GatewayErrorWrappers.WrapGatewayError(exception);
            if (!_abort.Stopped && _abort.Error == null)
            {
                await Generation
                    .NotifyStepErrorAsync(_options, _openStep, wrappedError)
                    .ConfigureAwait(false);
            }

            try
            {
                await StreamTextErrorHandling
                    .InvokeOnErrorAsync(
                        _options,
                        wrappedError,
                        CancellationToken.None,
                        swallow: false,
                        callId: CallId,
                        telemetryError: exception
                    )
                    .ConfigureAwait(false);
            }
            catch (Exception callback)
            {
                streamError = callback;
            }

            target.Fail(streamError);
        }
        finally
        {
            _ended.TrySetResult(true);
        }
    }

    private async Task ProcessAsync(TextStreamPart part, PartBuffer target)
    {
        var cancellationToken = Token;
        // The stream retry reported the error parts it saw already.
        var handledForRetry = part is ErrorPart errorPart && _errors.TakeHandled(errorPart);
        if (!handledForRetry)
        {
            await StreamTextErrorHandling
                .NotifyChunkAsync(_options, part, cancellationToken)
                .ConfigureAwait(false);
        }

        switch (part)
        {
            case ErrorPart error:
                if (error.Error is NoOutputGeneratedException noOutput)
                {
                    _recordedNoOutputError = noOutput;
                }

                if (!handledForRetry)
                {
                    // The part on the stream and telemetry keep the raw error. The step and onError get the wrapped one.
                    _openStepRawError = error.Error;
                    var wrappedError = GatewayErrorWrappers.WrapGatewayError(
                        error.Error ?? new AiSdkException(error.Message)
                    );
                    _openStepError = wrappedError;

                    await NotifyErrorAsync(wrappedError).ConfigureAwait(false);
                }

                break;
            case StartStepPart start:
                // reset the recorded data when a new step starts:
                _openStepError = null;
                _openStepRawError = null;
                _stepContentAccumulator.Reset();
                _executedResults = [];
                _recordedRequest = start.Request;
                _recordedWarnings = start.Warnings;
                break;
            case ReasoningFilePart reasoningFilePart:
                _stepContentAccumulator.AddContent(
                    new ReasoningFileOutput(
                        reasoningFilePart.File,
                        reasoningFilePart.ProviderMetadata
                    )
                );
                break;
            case ToolCallPart toolCallPart:
                _stepContentAccumulator.AddContent(toolCallPart.ToolCall);
                break;
            case ToolApprovalRequestPart approvalRequest:
                _stepContentAccumulator.AddContent(
                    new GeneratedToolApprovalRequest(
                        approvalRequest.ApprovalId,
                        approvalRequest.ToolCall.ToolCallId
                    )
                    {
                        ToolCall = approvalRequest.ToolCall,
                        Reason = approvalRequest.Reason,
                        IsAutomatic = approvalRequest.IsAutomatic,
                        Signature = approvalRequest.Signature,
                    }
                );
                break;
            case ToolApprovalResponsePart approvalResponse:
                _stepContentAccumulator.AddContent(
                    new GeneratedToolApprovalResponse(
                        approvalResponse.ApprovalId,
                        approvalResponse.ToolCall,
                        approvalResponse.Approved,
                        approvalResponse.Reason,
                        approvalResponse.ProviderExecuted
                    )
                );
                break;
            // The accumulator adds the tool results and errors as content; the processor keeps the client ones for the step.
            case ToolResultPart
            {
                Result: { Preliminary: not true, ProviderExecuted: false }
            } clientResult:
                _executedResults.Add(clientResult.Result);
                break;
            case ToolErrorPart { Result.ProviderExecuted: false } clientError:
                _executedResults.Add(clientError.Result);
                break;
            case StepFinishPart stepFinish:
                await FinishStepAsync(stepFinish).ConfigureAwait(false);
                break;
            case FinishPart finish:
                _recordedTotalUsage = finish.Usage;
                _recordedFinishReason = finish.FinishReason;
                _recordedStoppedBy = finish.StoppedBy;
                break;
        }
    }

    private async Task NotifyErrorAsync(Exception error)
    {
        await StreamTextErrorHandling
            .InvokeOnErrorAsync(_options, error, Token, swallow: false, reportToTelemetry: false)
            .ConfigureAwait(false);
    }

    // Maps to the finish-step branch of the event processor.
    private async Task FinishStepAsync(StepFinishPart part)
    {
        var baseStep = part.Step;
        var content = new List<GeneratedContent>();
        foreach (var entry in _stepContentAccumulator.Entries)
        {
            switch (entry)
            {
                case Block block:
                    content.Add(block.ToContent());
                    break;
                case GeneratedToolCall call:
                    content.Add(Generation.ParseProviderExecutedInput(_options, call));
                    break;
                case GeneratedFileUrl remote:
                    content.Add(
                        new GeneratedFileContent(
                            await Generation
                                .ResolveGeneratedFileDataAsync(
                                    remote,
                                    _options.ExperimentalDownload,
                                    Token
                                )
                                .ConfigureAwait(false),
                            remote.ProviderMetadata
                        )
                    );
                    break;
                case GeneratedReasoningFileUrl remote:
                    content.Add(
                        await Generation
                            .ResolveGeneratedReasoningFileAsync(
                                remote,
                                _options.ExperimentalDownload,
                                Token
                            )
                            .ConfigureAwait(false)
                    );
                    break;
                case GeneratedContent other:
                    content.Add(other);
                    break;
            }
        }

        var toolCalls = new List<GeneratedToolCall>();
        var sources = new List<Source>();
        var files = new List<GeneratedFile>();
        var text = new StringBuilder();
        var reasoningText = new StringBuilder();
        var toolResults = new List<ExecutedTool>();
        foreach (var item in content)
        {
            switch (item)
            {
                case GeneratedText generatedText:
                    text.Append(generatedText.Text);
                    break;
                case GeneratedToolCall call:
                    toolCalls.Add(call);
                    break;
                case Source source:
                    sources.Add(source);
                    break;
                case GeneratedReasoning generatedReasoning:
                    reasoningText.Append(generatedReasoning.Text);
                    break;
                case GeneratedFileContent file:
                    files.Add(file.File);
                    break;
            }
        }

        // Upstream lists the provider's own results beside the client's; an error result is left out.
        foreach (var item in content)
        {
            if (
                item is GeneratedToolResult
                {
                    IsError: false,
                    ProviderExecuted: true
                } providerResult
            )
            {
                toolResults.Add(Generation.ProviderExecutedResult(providerResult, toolCalls));
            }
        }

        toolResults.AddRange(_executedResults);

        // The assistant message and the tool message are built from the recorded content, as upstream does.
        var stepMessages = ToResponseMessages.Convert(
            content,
            _options.Tools,
            part.RunningToolResults
        );
        if (!ToolExecution.IsToolExecutionAllowedFinishReason(baseStep.FinishReason))
        {
            // The results are dropped, but the approval responses stay.
            for (var index = stepMessages.Count - 1; index >= 0; index--)
            {
                if (stepMessages[index] is not ToolModelMessage tool)
                {
                    continue;
                }

                if (tool.ApprovalResponses.Count > 0)
                {
                    stepMessages[index] = new ToolModelMessage(tool.ApprovalResponses);
                }
                else
                {
                    stepMessages.RemoveAt(index);
                }
            }
        }

        if (stepMessages.Count == 0 || stepMessages[0] is not AssistantModelMessage)
        {
            stepMessages.Insert(0, new AssistantModelMessage(Array.Empty<AssistantContentPart>()));
        }

        var response = new StepResponse(
            part.Response.Id,
            part.Response.Timestamp,
            part.Response.ModelId,
            part.Response.Headers,
            CloneModelMessage.CloneModelMessages(stepMessages),
            baseStep.Response.Body
        );
        var step = new StepResult(
            text.ToString(),
            reasoningText.Length == 0 ? null : reasoningText.ToString(),
            toolCalls,
            toolResults,
            baseStep.FinishReason,
            baseStep.Usage,
            sources,
            baseStep.ProviderMetadata,
            baseStep.Warnings,
            files,
            baseStep.Provider,
            baseStep.ModelId,
            content,
            baseStep.Performance,
            baseStep.Request,
            response,
            part.RawFinishReason
        )
        {
            CallId = CallId,
            StepNumber = SnapshotCount(),
            ToolsContext = _options.ToolsContext ?? StepResult.EmptyToolsContext,
            RuntimeContext = _options.RuntimeContext ?? StepResult.EmptyRuntimeContext,
            StructuredOutputText = baseStep.StructuredOutputText,
            ExperimentalSteeringMessages = baseStep.ExperimentalSteeringMessages,
        };

        OpenStep = null;
        _openStepError = null;

        if (Generation.ResolveOnStepEnd(_options) is { } onStepEnd)
        {
            await onStepEnd(step, Token).ConfigureAwait(false);
        }

        if (
            GenerateTextRestrictedTelemetryDispatcher
                .CreateRestrictedTelemetryDispatcher(_options)
                .OnStepEnd is
            { } telemetryOnStepEnd
        )
        {
            await telemetryOnStepEnd(step, Token).ConfigureAwait(false);
        }

        LogWarnings.Log(
            new LogWarningsOptions(
                _recordedWarnings.Select(Generation.ToModelWarning).ToArray(),
                baseStep.Provider,
                baseStep.ModelId
            )
        );

        TaskCompletionSource<bool>? waiter;
        lock (_gate)
        {
            _steps.Add(step);
            _continuationMessages.Add(stepMessages.ToArray());
            _stepWaiters.TryGetValue(_steps.Count, out waiter);
        }

        // resolve the promise to signal that the step has been fully processed by the event processor:
        waiter?.TrySetResult(true);
    }

    private int SnapshotCount()
    {
        lock (_gate)
        {
            return _steps.Count;
        }
    }

    // Maps to notifyStepError of streamText. An abort or a timeout ends the step with onAbort, so the flush never reaches it then.
    private async Task<Exception> NotifyStepErrorAsync()
    {
        var error = _openStepError
            ?? new NoOutputGeneratedException("No output generated. Check the stream for errors.");
        var openStep = _openStep;
        _openStep = null;
        await Generation.NotifyStepErrorAsync(_options, openStep, error).ConfigureAwait(false);
        return error;
    }

    // Maps to the flush of the event processor.
    private async Task FlushAsync(PartBuffer target)
    {
        var steps = SnapshotSteps();
        if (_abort.Stopped && !_abort.StoppedByTransform)
        {
            _textSource.TrySetCanceled();
            _finishSource.TrySetCanceled();
            _usageSource.TrySetCanceled();
            _stepsSource.TrySetCanceled();
            target.Complete();
            return;
        }

        if (_abort.Error != null)
        {
            // The abort settled the results already.
            target.Complete();
            return;
        }

        // steering messages that are still waiting cannot be delivered anymore:
        _steeringRun?.End(
            steps.Length == 0 || _recordedNoOutputError != null
                ? SteeringNotDeliveredReason.Error
                : SteeringNotDeliveredReason.Finished
        );

        // a step that started without producing a result has failed:
        var stepError = await NotifyStepErrorAsync().ConfigureAwait(false);

        // reject when no output was generated or an incomplete model stream ended a continuation step:
        if (steps.Length == 0 || _recordedNoOutputError != null)
        {
            var noOutput = _recordedNoOutputError
                ?? new NoOutputGeneratedException(
                    "No output generated. Check the stream for errors."
                );
            // The stream itself does not report an error part to telemetry, so report here to close open spans:
            if (
                GenerateTextRestrictedTelemetryDispatcher
                    .CreateRestrictedTelemetryDispatcher(_options)
                    .OnError is
                { } telemetryOnError
            )
            {
                await Generation
                    .NotifyAsync(
                        () =>
                            telemetryOnError(
                                new TelemetryErrorEvent(
                                    CallId,
                                    _recordedNoOutputError ?? _openStepRawError ?? stepError
                                ),
                                Token
                            ),
                        Token
                    )
                    .ConfigureAwait(false);
            }

            _textSource.TrySetException(noOutput);
            _finishSource.TrySetException(noOutput);
            _usageSource.TrySetException(noOutput);
            _stepsSource.TrySetException(noOutput);
            target.Complete();
            return;
        }

        var cancellationToken = Token;
        var responseMessages = new List<ModelMessage>(InitialResponseMessages);
        foreach (var step in steps)
        {
            responseMessages.AddRange(step.Response.Messages);
        }

        // A model answer that does not parse into the output fails the output promise only, not the stream.
        Exception? outputError = null;
        GenerateTextResult result;
        var totalUsage = _recordedTotalUsage ?? LanguageModelUsage.Null;
        try
        {
            result = await Generation
                .ToResultAsync(
                    [.. steps],
                    responseMessages,
                    _options,
                    cancellationToken,
                    totalUsage: totalUsage,
                    stoppedBy: _recordedStoppedBy
                )
                .ConfigureAwait(false);
        }
        catch (NoObjectGeneratedException error)
        {
            outputError = error;
            result = await Generation
                .ToResultAsync(
                    [.. steps],
                    responseMessages,
                    _options,
                    cancellationToken,
                    parseOutput: false,
                    totalUsage: totalUsage,
                    stoppedBy: _recordedStoppedBy
                )
                .ConfigureAwait(false);
        }

        _textSource.TrySetResult(result.Text);
        _stoppedByRecord.Value = _recordedStoppedBy;
        _finishSource.TrySetResult(_recordedFinishReason ?? FinishReason.Other);
        _usageSource.TrySetResult(totalUsage);
        // Without a JSON output, the output is the text. Maps to `output ?? text()`.
        var parsedOutput =
            outputError != null
                ? null
                : result.Output
                    ?? (
                        _options.Output is { IsJson: true }
                            ? null
                            : JsonStrings.SerializeToElement(result.Text)
                    );
        if (outputError != null)
        {
            _outputSource.TrySetException(outputError);
        }
        else
        {
            _outputSource.TrySetResult(parsedOutput);
        }

        _stepsSource.TrySetResult(result.Steps);
        var onEnd = _options.OnEnd;
        if (onEnd != null)
        {
            try
            {
                var endEvent = CreateEndEvent(
                    result,
                    _options.Output == null ? null : parsedOutput
                );
                await onEnd(endEvent, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception) when (!cancellationToken.IsCancellationRequested)
            {
                // Errors in callbacks do not break the generation flow (upstream notify).
            }
        }

        if (
            GenerateTextRestrictedTelemetryDispatcher
                .CreateRestrictedTelemetryDispatcher(_options)
                .OnEnd is
            { } telemetryOnEnd
        )
        {
            await telemetryOnEnd(CreateEndEvent(result, null), cancellationToken)
                .ConfigureAwait(false);
        }

        target.Complete();
    }

    private static GenerateTextEndEvent CreateEndEvent(
        GenerateTextResult result,
        JsonElement? output
    )
    {
        var endEvent = new GenerateTextEndEvent(result) { Output = output };
        s_endEventObserver.Value?.Invoke(endEvent);
        return endEvent;
    }
}

// Maps to StreamRetryBoundaryPart: a marker between two model calls of one step. It is internal and never reaches a consumer.
internal sealed class StreamRetryBoundaryPart : TextStreamPart
{
    public StreamRetryBoundaryPart(
        LanguageModelRequestMetadata request,
        IReadOnlyList<CallWarning>? warnings
    )
        : base("stream-retry-boundary")
    {
        Request = request;
        Warnings = warnings ?? [];
    }

    public LanguageModelRequestMetadata Request { get; }

    public IReadOnlyList<CallWarning> Warnings { get; }
}
