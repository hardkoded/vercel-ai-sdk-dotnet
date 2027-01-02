// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.ExceptionServices;
using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.GenerateText;

/// <summary>
/// Runs client tools across steps. There is one queue per generation, and only results from previous steps can be
/// delivered. Maps to <c>AsyncToolExecution</c> in <c>async-tool-execution.ts</c>.
/// </summary>
internal sealed class AsyncToolExecution
{
    private readonly object _gate = new();
    private readonly SteeringRun? _steering;

    // Not disposed: it has no timer, and background calls can outlive the run and still read it.
    private readonly CancellationTokenSource _controller = new();
    private readonly List<(ExecutedTool Output, double ToolExecutionMs)> _ready = [];
    private readonly LinkedList<TaskCompletionSource<bool>> _waiting = new();
    private IAsyncToolExecutionProtocol? _protocol;
    private TaskCompletionSource<bool>? _wake;
    private Exception? _abortReason;
    private int _pending;
    private int _active;

    internal AsyncToolExecution(SteeringRun? steering = null)
    {
        _steering = steering;
        Signal = _controller.Token;
    }

    /// <summary>Cancels when the run ends or a background call fails.</summary>
    internal CancellationToken Signal { get; }

    /// <summary>Historical results require both the custom tool and wait declarations.</summary>
    internal List<Tool>? HistoryTools { get; private set; }

    internal void Stop()
    {
        Abort(null);
        lock (_gate)
        {
            _wake?.TrySetResult(true);
        }
    }

    // The per-step workers return after submitting a background call. Keep its
    // slot until execution settles, including across subsequent model steps.
    internal async Task<T> RunWithSlotAsync<T>(
        int limit,
        Func<Task<T>> execute,
        CancellationToken abortSignal
    )
    {
        LinkedListNode<TaskCompletionSource<bool>>? turn = null;
        lock (_gate)
        {
            if (_active < limit)
            {
                _active++;
            }
            else
            {
                turn = _waiting.AddLast(
                    new TaskCompletionSource<bool>(
                        TaskCreationOptions.RunContinuationsAsynchronously
                    )
                );
            }
        }

        if (turn != null)
        {
            void Cancel()
            {
                lock (_gate)
                {
                    if (turn.List != null)
                    {
                        _waiting.Remove(turn);
                        turn.Value.TrySetCanceled();
                    }
                }
            }

            using var stopped = Signal.Register(Cancel);
            using var aborted = abortSignal.Register(Cancel);
            try
            {
                await turn.Value.Task.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                ThrowIfAborted();
                abortSignal.ThrowIfCancellationRequested();
                throw;
            }
        }

        try
        {
            ThrowIfAborted();
            abortSignal.ThrowIfCancellationRequested();
            return await execute().ConfigureAwait(false);
        }
        catch (Exception error)
        {
            // Abort before handing off the slot: the caller sees the failure later.
            Abort(error);
            throw;
        }
        finally
        {
            // Hand the slot directly to the oldest queued call.
            lock (_gate)
            {
                if (_waiting.First is { } next)
                {
                    _waiting.RemoveFirst();
                    next.Value.TrySetResult(true);
                }
                else
                {
                    _active--;
                }
            }
        }
    }

    // `run` is the slot of the call, or a direct call without a limit. The call settles inside it, before the slot goes
    // to the next call: .NET can resume that call on another thread and finish it first.
    internal async Task StartAsync(
        Func<Task<(ExecutedTool Output, double ToolExecutionMs)?>> execute,
        Func<
            Func<Task<(ExecutedTool Output, double ToolExecutionMs)?>>,
            Task<(ExecutedTool Output, double ToolExecutionMs)?>
        > run
    )
    {
        lock (_gate)
        {
            _pending++;
        }

        var settled = false;

        // The result and the count change together, as in upstream's single thread.
        void Settle((ExecutedTool Output, double ToolExecutionMs)? result)
        {
            lock (_gate)
            {
                if (settled)
                {
                    return;
                }

                settled = true;
                if (result != null)
                {
                    _ready.Add(result.Value);
                }

                _pending--;
                _wake?.TrySetResult(true);
            }
        }

        try
        {
            await run(async () =>
                {
                    var result = await execute().ConfigureAwait(false);
                    Settle(result);
                    return result;
                })
                .ConfigureAwait(false);
        }
        catch (Exception error)
        {
            // Context validation and other failures outside the tool fail the run.
            Abort(error);
        }
        finally
        {
            Settle(null);
        }
    }

    internal async Task<AsyncToolStep> PrepareStepAsync(
        IReadOnlyList<Tool>? tools,
        IReadOnlyList<GeneratedToolCall> toolCalls,
        IReadOnlyList<GeneratedToolCall> allToolCalls,
        string? rawFinishReason,
        bool lastStep,
        CancellationToken abortSignal
    )
    {
        var running = new List<ToolModelMessage>();
        var waitTool = tools?.FirstOrDefault(tool => GetAsyncToolExecutionProtocol(tool) != null);
        // A later step can disable tools. Keep the protocol for delivering
        // existing results, but only an active wait tool may start new work.
        if (waitTool != null)
        {
            _protocol = waitTool.AsyncToolExecution;
        }

        if (_protocol is not { } protocol)
        {
            return new AsyncToolStep(null, tools, running, []);
        }

        var startedAt = Generation.DefaultNowMs();
        var canSend = protocol.CanSendResults(rawFinishReason);

        // The queue cannot outlive the run. At a step limit, approval or
        // client-side call, collect earlier results and run new calls inline.
        var pausing =
            lastStep
            || waitTool == null
            || allToolCalls.Any(call =>
                !call.ProviderExecuted
                && !call.Invalid
                && (
                    !toolCalls.Contains(call)
                    || (
                        call.ToolName != waitTool.Name
                        && !Generation.HasExecutor(Generation.FindTool(tools, call.ToolName))
                    )
                )
            );
        if (pausing && canSend)
        {
            while (Volatile.Read(ref _pending) > 0)
            {
                await WaitForResultAsync(
                        null,
                        () => _pending == 0,
                        abortSignal,
                        allowSteering: false
                    )
                    .ConfigureAwait(false);
            }
        }

        // Never hold up another call's first result. An empty turn also waits,
        // but without adding a synthetic wait call to the conversation.
        bool idle;
        lock (_gate)
        {
            idle = _pending > 0 && _ready.Count == 0;
        }

        if (
            waitTool != null
            && canSend
            && idle
            && allToolCalls.All(call => call.ToolName == waitTool.Name)
            && allToolCalls.Count == toolCalls.Count
        )
        {
            var timeout = toolCalls
                .Select(call => waitTool.AsyncToolExecution!.GetWaitTimeoutMs(ParseInput(call)))
                .Min();
            await WaitForResultAsync(timeout, () => _pending == 0 || _ready.Count > 0, abortSignal)
                .ConfigureAwait(false);
        }

        ThrowIfAborted();
        var late = new List<(ExecutedTool Output, double ToolExecutionMs)>();
        if (canSend)
        {
            lock (_gate)
            {
                late.AddRange(_ready);
                _ready.Clear();
            }
        }

        if (waitTool == null)
        {
            return new AsyncToolStep(null, tools, running, late);
        }

        var waitProtocol = waitTool.AsyncToolExecution!;
        foreach (var call in pausing ? [] : toolCalls)
        {
            var tool = Generation.FindTool(tools, call.ToolName);
            if (tool == null || tool.IsProviderDefined || !Generation.HasExecutor(tool))
            {
                continue;
            }

            var result = waitProtocol.GetRunningResult(
                new AsyncToolRunningResultOptions
                {
                    ToolCallId = call.ToolCallId,
                    ToolName = call.ToolName,
                    ProviderOptions = tool.ProviderOptions,
                    ProviderMetadata = Operations.OperationJson.ToDictionary(call.ProviderMetadata),
                }
            );
            if (result == null)
            {
                continue;
            }

            HistoryTools ??= [waitTool];
            var index = HistoryTools.FindIndex(known => known.Name == tool.Name);
            if (index < 0)
            {
                HistoryTools.Add(tool);
            }
            else
            {
                HistoryTools[index] = tool;
            }

            running.Add(
                new ToolModelMessage(call.ToolCallId, call.ToolName, result.Text, false, "text")
                {
                    ProviderOptions = result.ProviderOptions,
                }
            );
        }

        if (!toolCalls.Any(call => call.ToolName == waitTool.Name))
        {
            return new AsyncToolStep(null, tools, running, late);
        }

        bool hasRunningCalls;
        lock (_gate)
        {
            hasRunningCalls = _pending > 0 || running.Count > 0;
        }

        var answer = JsonStrings.Serialize(
            waitProtocol.GetWaitResult(
                new AsyncToolWaitResultOptions
                {
                    HasResults = late.Count > 0,
                    HasRunningCalls = hasRunningCalls,
                    ElapsedMs = Generation.DefaultNowMs() - startedAt,
                }
            )
        );
        var answering = waitTool.Copy();
        answering.ExecuteWithOptions = (_, _) => Task.FromResult(answer);
        return new AsyncToolStep(
            waitTool.Name,
            tools!.Select(tool => ReferenceEquals(tool, waitTool) ? answering : tool).ToArray(),
            running,
            late
        );
    }

    internal static IAsyncToolExecutionProtocol? GetAsyncToolExecutionProtocol(Tool tool) =>
        tool.IsProviderDefined && !tool.IsProviderExecuted ? tool.AsyncToolExecution : null;

    private static JsonElement ParseInput(GeneratedToolCall call)
    {
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
        using var document = JsonStrings.ParseDocument(
            string.IsNullOrWhiteSpace(call.ArgumentsJson) ? "{}" : call.ArgumentsJson
        );
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }

    // `done` is checked under the lock, so a call that settles before the wake-up is installed is not missed.
    private async Task WaitForResultAsync(
        double? timeoutMs,
        Func<bool> done,
        CancellationToken abortSignal,
        bool allowSteering = true
    )
    {
        ThrowIfAborted();
        abortSignal.ThrowIfCancellationRequested();
        if (allowSteering && _steering?.HasPendingMessages() == true)
        {
            return;
        }

        var wake = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        lock (_gate)
        {
            if (done() || Signal.IsCancellationRequested)
            {
                return;
            }

            _wake = wake;
        }

        using var timer = new CancellationTokenSource();
        using var timedOut = timer.Token.Register(() => wake.TrySetResult(true));
        using var aborted = abortSignal.Register(() => wake.TrySetResult(true));
        Action? unsubscribe = null;
        try
        {
            if (timeoutMs is { } timeout)
            {
                timer.CancelAfter((int)Math.Min(Math.Max(timeout, 0), int.MaxValue));
            }

            if (allowSteering)
            {
                unsubscribe = _steering?.WatchMessage(() => wake.TrySetResult(true));
            }

            await wake.Task.ConfigureAwait(false);
            abortSignal.ThrowIfCancellationRequested();
        }
        finally
        {
            lock (_gate)
            {
                _wake = null;
            }

            unsubscribe?.Invoke();
        }
    }

    // The first abort wins, as with an AbortController.
    private void Abort(Exception? reason)
    {
        lock (_gate)
        {
            if (_controller.IsCancellationRequested || _abortReason != null)
            {
                return;
            }

            _abortReason = reason ?? new OperationCanceledException(Signal);
        }

        try
        {
            _controller.Cancel();
        }
        catch (AggregateException)
        {
            // A cancellation callback of a tool must not replace the outcome of the run.
        }
    }

    private void ThrowIfAborted()
    {
        Exception? reason;
        lock (_gate)
        {
            reason = _abortReason;
        }

        if (reason != null)
        {
            ExceptionDispatchInfo.Capture(reason).Throw();
        }
    }
}

/// <summary>What the queue does in one step. Maps to the return value of <c>prepareStep</c> of <c>AsyncToolExecution</c>.</summary>
internal sealed record AsyncToolStep(
    string? WaitName,
    IReadOnlyList<Tool>? Tools,
    IReadOnlyList<ToolModelMessage> Running,
    IReadOnlyList<(ExecutedTool Output, double ToolExecutionMs)> Late
);
