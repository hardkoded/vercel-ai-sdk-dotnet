// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.CompilerServices;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;

namespace Vercel.AI.GenerateText;

/// <summary>
/// The transformer that decides the approval of each tool call as it arrives in the model stream and runs the approved tools
/// at <c>model-call-end</c>. Maps to <c>execute-tools-from-stream.ts</c>.
/// </summary>
internal static class ExecuteToolsFromStream
{
    /// <summary>
    /// Forwards every part of <paramref name="stream"/>. A tool call gets its approval parts as it arrives. At the end of a model call
    /// that allows tool execution, the approved tools run and the stream carries <c>tool-execution-end</c> and the result of
    /// each call as its execution completes, in completion order. A failing execution is an <see cref="ErrorPart"/>.
    /// Maps to <c>executeToolsFromStream</c>. <paramref name="now"/> stands for upstream's module-level <c>now</c>.
    /// <paramref name="instructionCount"/> is .NET-only: the number of leading instruction messages that
    /// <paramref name="messages"/> holds and the approval does not get.
    /// </summary>
    internal static async IAsyncEnumerable<TextStreamPart> Execute(
        IAsyncEnumerable<TextStreamPart> stream,
        GenerateTextOptions options,
        string callId,
        IReadOnlyList<ModelMessage> messages,
        Func<double> now,
        int instructionCount = 0,
        AsyncToolExecution? asyncTools = null,
        bool lastStep = false,
        Action<IReadOnlyList<ToolModelMessage>>? onRunningToolResults = null,
        CancellationToken? runSignal = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        var allToolCalls = new List<GeneratedToolCall>();
        var toolCallsToExecute = new List<GeneratedToolCall>();
        var approvalMessages = messages.Skip(instructionCount).ToArray();

        await foreach (
            var chunk in stream.WithCancellation(cancellationToken).ConfigureAwait(false)
        )
        {
            // immediately forward all chunks
            yield return chunk;

            if (StreamRetryAttemptBoundaryPart.IsStreamRetryAttemptBoundaryPart(chunk))
            {
                allToolCalls.Clear();
                toolCallsToExecute.Clear();
                continue;
            }

            switch (chunk)
            {
                case ToolCallPart toolCallPart:
                    var toolCall = toolCallPart.ToolCall;
                    allToolCalls.Add(toolCall);
                    var approval = await ResolveToolCallApprovalAsync(
                            options,
                            toolCall,
                            approvalMessages
                        )
                        .ConfigureAwait(false);
                    if (approval.Request != null)
                    {
                        yield return new ToolApprovalRequestPart(approval.Request);
                    }

                    if (approval.Response != null)
                    {
                        yield return new ToolApprovalResponsePart(approval.Response);
                        if (!approval.Response.Approved)
                        {
                            yield return new ToolOutputDeniedPart(
                                toolCall.ToolCallId,
                                toolCall.ToolName
                            );
                        }
                    }

                    // An invalid call or a call to an unknown tool is ignored, e.g. a provider-executed dynamic tool.
                    // An approved call and a call that needs no approval run unless the provider executes it.
                    var tool = toolCall.Invalid
                        ? null
                        : Generation.FindTool(options, toolCall.ToolName);
                    if (
                        tool != null
                        && !approval.Blocked
                        && !toolCall.ProviderExecuted
                        && (
                            Generation.HasExecutor(tool)
                            || AsyncToolExecution.GetAsyncToolExecutionProtocol(tool) != null
                        )
                    )
                    {
                        toolCallsToExecute.Add(toolCall);
                    }

                    break;
                case ModelCallEndPart modelCallEnd
                    when ToolExecution.IsToolExecutionAllowedFinishReason(
                        modelCallEnd.FinishReason
                    ):
                    if (options.Tools == null)
                    {
                        break;
                    }

                    // The stream transforms may change a call, so the tools run after they have seen it.
                    foreach (var call in toolCallsToExecute)
                    {
                        if (call.TransformSettled is { } settled)
                        {
                            await WaitForTransformAsync(settled.Task, cancellationToken)
                                .ConfigureAwait(false);
                        }
                    }

                    // Consume both queues so another finish event cannot replay these calls.
                    var queuedToolCalls = toolCallsToExecute.ToList();
                    var seenToolCalls = allToolCalls.ToList();
                    toolCallsToExecute.Clear();
                    allToolCalls.Clear();

                    await foreach (
                        var part in RunToolCalls(
                                queuedToolCalls,
                                seenToolCalls,
                                options,
                                callId,
                                messages,
                                now,
                                asyncTools,
                                modelCallEnd.RawFinishReason,
                                lastStep,
                                onRunningToolResults,
                                runSignal ?? cancellationToken,
                                cancellationToken
                            )
                            .ConfigureAwait(false)
                    )
                    {
                        yield return part;
                    }

                    break;
            }
        }
    }

    // .NET-only: stands in for the pull of the generator that upstream's transforms drive.
    private static async Task WaitForTransformAsync(Task task, CancellationToken cancellationToken)
    {
        if (task.IsCompleted)
        {
            return;
        }

        var cancelled = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        using var registration = cancellationToken.Register(() => cancelled.TrySetResult(true));
        if (await Task.WhenAny(task, cancelled.Task).ConfigureAwait(false) != task)
        {
            cancellationToken.ThrowIfCancellationRequested();
        }
    }

    // .NET-only: a queue and a semaphore take the place of upstream's stream controller. Runs `executeTools`, and
    // forwards the parts of the executions as they are produced.
    private static async IAsyncEnumerable<TextStreamPart> RunToolCalls(
        IReadOnlyList<GeneratedToolCall> toolCalls,
        IReadOnlyList<GeneratedToolCall> allToolCalls,
        GenerateTextOptions options,
        string callId,
        IReadOnlyList<ModelMessage> messages,
        Func<double> now,
        AsyncToolExecution? asyncTools,
        string? rawFinishReason,
        bool lastStep,
        Action<IReadOnlyList<ToolModelMessage>>? onRunningToolResults,
        CancellationToken runSignal,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var concurrency = ToolCallConcurrencyScheduler.PrepareToolCallConcurrency(
            options.ToolCallConcurrency
        );
        // The executions add their parts, and the reader forwards them in order. The extra permit at the end wakes the reader.
        var parts = new ConcurrentQueue<TextStreamPart>();
        using var signal = new SemaphoreSlim(0);
        var finished = false;
        void Enqueue(TextStreamPart part)
        {
            parts.Enqueue(part);
            signal.Release();
        }

        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var run = Task.Run(
            async () =>
            {
                try
                {
                    var (running, _) = await ToolsExecution
                        .ExecuteTools(
                            toolCalls,
                            allToolCalls,
                            options.Tools,
                            asyncTools,
                            rawFinishReason,
                            lastStep,
                            concurrency,
                            (toolCall, tools, abortSignal, background) =>
                                ToolCallExecution.ExecuteToolCall(
                                    toolCall,
                                    tools,
                                    options.ToolsContext,
                                    callId,
                                    messages,
                                    abortSignal,
                                    now,
                                    options.Timeout,
                                    options.ExperimentalSandbox,
                                    // A background call outlives this step's stream.
                                    background
                                        ? null
                                        : preliminary => Enqueue(new ToolResultPart(preliminary)),
                                    ToolExecutionCallbacks.Start(options),
                                    ToolExecutionCallbacks.End(options),
                                    ToolExecutionCallbacks.ExecuteInTelemetryContext(
                                        options,
                                        abortSignal
                                    ),
                                    ToolExecutionCallbacks.RunInTracingChannelSpan(options)
                                ),
                            cancellation.Token,
                            executed =>
                            {
                                Enqueue(
                                    new ToolExecutionEndPart(
                                        executed.Output.ToolCallId,
                                        executed.ToolExecutionMs
                                    )
                                );
                                Enqueue(
                                    executed.Output.IsError
                                        ? new ToolErrorPart(executed.Output)
                                        : new ToolResultPart(executed.Output)
                                );
                            },
                            error => Enqueue(new ErrorPart(error.Message) { Error = error }),
                            runSignal
                        )
                        .ConfigureAwait(false);
                    onRunningToolResults?.Invoke(running);
                }
                finally
                {
                    Volatile.Write(ref finished, true);
                    signal.Release();
                }
            },
            CancellationToken.None
        );

        try
        {
            while (true)
            {
                await signal.WaitAsync(cancellationToken).ConfigureAwait(false);
                if (parts.TryDequeue(out var part))
                {
                    yield return part;
                }
                else if (Volatile.Read(ref finished))
                {
                    break;
                }
            }

            // An error of the scheduler, or the cancellation of the caller, surfaces here.
            await run.ConfigureAwait(false);
        }
        finally
        {
            // A consumer that stops early cancels the tools that still run.
            cancellation.Cancel();
            try
            {
                await run.ConfigureAwait(false);
            }
            catch
            {
                // The error is thrown to the reader when it still reads.
            }
        }
    }

    /// <summary>
    /// Resolves the approval of one tool call. A call that is invalid or has no known tool, and a call that does not need approval,
    /// has no request and does not use an approval id. A user approval or an automatic denial blocks the call.
    /// </summary>
    internal static async Task<ToolCallApproval> ResolveToolCallApprovalAsync(
        GenerateTextOptions options,
        GeneratedToolCall toolCall,
        IReadOnlyList<ModelMessage> messages
    )
    {
        if (toolCall.Invalid || Generation.FindTool(options, toolCall.ToolName) == null)
        {
            return ToolCallApproval.None;
        }

        var status = await ToolApprovalResolution
            .ResolveToolApprovalAsync(
                options.Tools,
                toolCall,
                options.ToolApproval,
                messages,
                options.ToolsContext,
                options.RuntimeContext
            )
            .ConfigureAwait(false);
        if (status.Type == ToolApprovalStatus.NotApplicableType)
        {
            return ToolCallApproval.None;
        }

        var approvalId = Generation.NewApprovalId(options);

        // A signature lets a later request execute this tool call by replaying the approval from
        // client-supplied history, so a denied tool call must not get one.
        var signature =
            status.Type == ToolApprovalStatus.DeniedType
                ? null
                : Generation.SignApproval(options, approvalId, toolCall);
        switch (status.Type)
        {
            case ToolApprovalStatus.UserApprovalType:
                return new ToolCallApproval(
                    new GeneratedToolApprovalRequest(approvalId, toolCall.ToolCallId)
                    {
                        ToolCall = toolCall,
                        Reason = status.Reason,
                        Signature = signature,
                    },
                    null,
                    true
                );
            case ToolApprovalStatus.ApprovedType:
            case ToolApprovalStatus.DeniedType:
                var approved = status.Type == ToolApprovalStatus.ApprovedType;
                return new ToolCallApproval(
                    new GeneratedToolApprovalRequest(approvalId, toolCall.ToolCallId)
                    {
                        ToolCall = toolCall,
                        IsAutomatic = true,
                        Signature = signature,
                    },
                    new GeneratedToolApprovalResponse(
                        approvalId,
                        toolCall,
                        approved,
                        status.Reason,
                        toolCall.ProviderExecuted
                    ),
                    !approved
                );
            default:
                return ToolCallApproval.None;
        }
    }

    /// <summary>The end of one tool execution. Maps to <c>ToolExecutionEndStreamPart</c>.</summary>
    internal sealed class ToolExecutionEndPart(string toolCallId, double toolExecutionMs)
        : TextStreamPart("tool-execution-end")
    {
        internal string ToolCallId { get; } = toolCallId;

        internal double ToolExecutionMs { get; } = toolExecutionMs;
    }

    /// <summary>The approval of one tool call. .NET-only: upstream enqueues these parts inside the transformer.</summary>
    internal sealed record ToolCallApproval(
        GeneratedToolApprovalRequest? Request,
        GeneratedToolApprovalResponse? Response,
        bool Blocked
    )
    {
        internal static readonly ToolCallApproval None = new(null, null, false);
    }
}
