// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.GenerateText;

/// <summary>Executes the tool calls of a step. Maps to <c>execute-tools.ts</c>.</summary>
internal static class ToolsExecution
{
    /// <summary>
    /// Whether a call of a step has no result, running result, or denial. A late result of an earlier step can arrive
    /// alongside a new call, so counting results would skip a pending approval. Maps to <c>hasUnansweredToolCalls</c>.
    /// </summary>
    internal static bool HasUnansweredToolCalls(
        IEnumerable<string> calls,
        IEnumerable<string> outputs,
        IEnumerable<string> running,
        IEnumerable<string> denied
    )
    {
        var answered = new HashSet<string>(outputs, StringComparer.Ordinal);
        answered.UnionWith(running);
        answered.UnionWith(denied);
        return calls.Any(call => !answered.Contains(call));
    }

    /// <summary>Executes approved calls and collects the results that are ready for this step. Maps to <c>executeTools</c>.</summary>
    internal static async Task<(
        IReadOnlyList<ToolModelMessage> Running,
        IReadOnlyList<(ExecutedTool Output, double ToolExecutionMs)> Results
    )> ExecuteTools(
        IReadOnlyList<GeneratedToolCall> toolCalls,
        IReadOnlyList<GeneratedToolCall> allToolCalls,
        IReadOnlyList<Tool>? tools,
        AsyncToolExecution? asyncTools,
        string? rawFinishReason,
        bool lastStep,
        int? toolCallConcurrency,
        Func<
            GeneratedToolCall,
            IReadOnlyList<Tool>?,
            CancellationToken,
            bool,
            Task<(ExecutedTool Output, double ToolExecutionMs)?>
        > executeToolCall,
        CancellationToken abortSignal,
        Action<(ExecutedTool Output, double ToolExecutionMs)>? onResult = null,
        Action<Exception>? onError = null,
        CancellationToken? runSignal = null
    )
    {
        // .NET-only: a streamed step has its own token, which ends with the step. Background calls use the token of the run.
        var backgroundSignal = runSignal ?? abortSignal;
        var step =
            asyncTools == null
                ? null
                : await asyncTools
                    .PrepareStepAsync(
                        tools,
                        toolCalls,
                        allToolCalls,
                        rawFinishReason,
                        lastStep,
                        abortSignal
                    )
                    .ConfigureAwait(false);
        var running = step?.Running ?? [];
        var late = step?.Late ?? [];
        var results = await ToolCallConcurrencyScheduler
            .MapWithConcurrency(
                toolCalls,
                toolCallConcurrency,
                async (toolCall, index) =>
                {
                    var background = running.Any(part => part.ToolCallId == toolCall.ToolCallId);

                    async Task<(ExecutedTool Output, double ToolExecutionMs)?> Execute()
                    {
                        if (!background)
                        {
                            // A foreground stream error belongs to this call. Handle it before the scheduler treats an
                            // escaping exception as fatal to the queue.
                            try
                            {
                                return await executeToolCall(
                                        toolCall,
                                        step?.Tools ?? tools,
                                        abortSignal,
                                        false
                                    )
                                    .ConfigureAwait(false);
                            }
                            catch (Exception error)
                                when (onError != null && !abortSignal.IsCancellationRequested)
                            {
                                onError(error);
                                return null;
                            }
                        }

                        using var linked = CancellationTokenSource.CreateLinkedTokenSource(
                            backgroundSignal,
                            asyncTools!.Signal
                        );
                        return await executeToolCall(
                                toolCall,
                                step?.Tools ?? tools,
                                linked.Token,
                                true
                            )
                            .ConfigureAwait(false);
                    }

                    // A synthetic wait answer doesn't execute user work and must not queue
                    // behind the very calls it is waiting for.
                    Task<(ExecutedTool Output, double ToolExecutionMs)?> Run(
                        Func<Task<(ExecutedTool Output, double ToolExecutionMs)?>> call
                    ) =>
                        asyncTools != null
                        && toolCallConcurrency != null
                        && toolCall.ToolName != step?.WaitName
                            ? asyncTools.RunWithSlotAsync(
                                toolCallConcurrency.Value,
                                call,
                                background ? backgroundSignal : abortSignal
                            )
                            : call();

                    if (background)
                    {
                        _ = asyncTools!.StartAsync(Execute, Run);
                        return null;
                    }

                    // The result is reported while the call holds its slot, so the next call cannot report first.
                    return await Run(async () =>
                        {
                            var result = await Execute().ConfigureAwait(false);
                            if (result != null)
                            {
                                onResult?.Invoke(result.Value);
                            }

                            return result;
                        })
                        .ConfigureAwait(false);
                },
                abortSignal
            )
            .ConfigureAwait(false);
        foreach (var result in late)
        {
            onResult?.Invoke(result);
        }

        return (
            running,
            results
                .Where(result => result != null)
                .Select(result => result!.Value)
                .Concat(late)
                .ToArray()
        );
    }
}
