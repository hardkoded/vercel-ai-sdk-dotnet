// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.GenerateText;

/// <summary>Prepares the tools of one step, for both text APIs. Maps to <c>prepare-step-tools.ts</c>.</summary>
internal static class StepToolPreparation
{
    /// <summary>
    /// Resolves the tool callers and the tool search state once per call. The returned function prepares one step from
    /// the options of that step. Maps to <c>createStepToolPreparer</c>.
    /// </summary>
    internal static Func<
        GenerateTextOptions,
        PrepareStepUpdate?,
        IReadOnlyList<Tool>?,
        IReadOnlyList<ModelMessage>,
        StepTools
    > CreateStepToolPreparer(
        IReadOnlyList<Tool>? tools,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? toolCallers
    )
    {
        var callers = ToolCallerConfiguration.ResolveToolCallerConfiguration(tools, toolCallers);
        // Null when no tool is deferred or searches.
        var search = Vercel.AI.Operations.PrepareToolSearch.UsesToolSearch(tools)
            ? Vercel.AI.Operations.PrepareToolSearch.CreateToolSearchState(tools, callers)
            : null;
        return (options, update, historyTools, messages) =>
        {
            // activeTools from prepareStep applies to this step only.
            var activeTools = update?.ActiveTools ?? options.ActiveTools;
            // Keep declarations needed for history without enabling new calls.
            var history = activeTools != null ? historyTools : null;
            var stepOptions = StepOptions(options, update, history);
            var callerTools = PrepareToolCallerTools(stepOptions, callers, search, messages);
            var modelOptions = callerTools?.ModelOptions ?? stepOptions;
            var choice =
                history != null && activeTools!.Count == 0
                    ? ToolChoice.None
                    : update?.ToolChoice ?? options.ToolChoice;
            var executionOptions = callerTools?.ExecutionOptions ?? stepOptions;
            return new StepTools(
                choice,
                modelOptions,
                WithHistoryTools(modelOptions, history),
                executionOptions,
                // Disable new calls without skipping collection of earlier results.
                choice?.Type == "none"
                    ? []
                    : ActiveTools(executionOptions),
                callerTools?.Messages ?? []
            );
        };
    }

    private static GenerateTextOptions WithActiveTools(
        GenerateTextOptions options,
        PrepareStepUpdate? update,
        IReadOnlyList<Tool>? historyTools = null
    )
    {
        var activeTools = update?.ActiveTools ?? options.ActiveTools;
        if (activeTools != null && historyTools != null)
        {
            activeTools = ActiveToolFilter.FilterActiveTools(
                options.Tools,
                activeTools,
                historyTools
            );
        }

        if (ReferenceEquals(activeTools, options.ActiveTools))
        {
            return options;
        }

        var stepOptions = options.ShallowCopy();
        stepOptions.ActiveTools = activeTools;
        return stepOptions;
    }

    // Maps to `{ ...historyTools, ...stepModelTools }`: the model also sees the declarations that the history needs.
    private static GenerateTextOptions WithHistoryTools(
        GenerateTextOptions options,
        IReadOnlyList<Tool>? historyTools
    )
    {
        if (historyTools == null)
        {
            return options;
        }

        var tools = historyTools.ToList();
        foreach (var tool in ActiveTools(options) ?? [])
        {
            var index = tools.FindIndex(known => known.Name == tool.Name);
            if (index < 0)
            {
                tools.Add(tool);
            }
            else
            {
                tools[index] = tool;
            }
        }

        var stepOptions = options.ShallowCopy();
        stepOptions.Tools = tools;
        stepOptions.ActiveTools = null;
        return stepOptions;
    }

    /// <summary>The options of one step after tool callers route its tools. Maps to the result of <c>prepareToolsForToolCallers</c>.</summary>
    private sealed record ToolCallerStepTools(
        GenerateTextOptions ModelOptions,
        GenerateTextOptions ExecutionOptions,
        IReadOnlyList<UserModelMessage> Messages
    );

    // Maps to `prepareToolsForToolCallers({ tools: activeTools, toolCallers })`. Null when the call routes no tools.
    private static ToolCallerStepTools? PrepareToolCallerTools(
        GenerateTextOptions stepOptions,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? resolvedToolCallers,
        Vercel.AI.Operations.PrepareToolSearchStep? prepareToolSearch,
        IReadOnlyList<ModelMessage> messages
    )
    {
        if (resolvedToolCallers == null && prepareToolSearch == null)
        {
            return null;
        }

        // Maps to `prepareToolSearch(stepActiveTools, { toolsContext, experimental_sandbox, messages })`, which runs before prepareToolsForToolCallers.
        var stepTools = ActiveTools(stepOptions);
        if (prepareToolSearch != null)
        {
            stepTools = prepareToolSearch(
                stepTools,
                stepOptions.ToolsContext,
                stepOptions.ExperimentalSandbox,
                messages
            );
        }

        var prepared = ToolCallerConfiguration.PrepareToolsForToolCallers(
            stepTools,
            resolvedToolCallers
        );
        var modelOptions = stepOptions.ShallowCopy();
        modelOptions.Tools = prepared.ModelTools;
        // the active tools are applied already:
        modelOptions.ActiveTools = null;
        var executionOptions = stepOptions.ShallowCopy();
        executionOptions.Tools = prepared.ExecutionTools;
        executionOptions.ActiveTools = null;
        return new ToolCallerStepTools(modelOptions, executionOptions, prepared.ToolCallerMessages);
    }

    // Maps to `stepSandbox = prepareStepResult?.experimental_sandbox ?? sandbox`. The sandbox from prepareStep applies to tool execution in this step only.
    private static GenerateTextOptions StepOptions(
        GenerateTextOptions options,
        PrepareStepUpdate? update,
        IReadOnlyList<Tool>? historyTools = null
    )
    {
        options = WithActiveTools(options, update, historyTools);
        if (update?.ExperimentalSandbox == null)
        {
            return options;
        }

        var stepOptions = options.ShallowCopy();
        stepOptions.ExperimentalSandbox = update.ExperimentalSandbox;
        return stepOptions;
    }

    // The tools the model was offered: the call's tools narrowed to its active tools.
    internal static IReadOnlyList<Tool>? ActiveTools(GenerateTextOptions options)
    {
        if (options.Tools == null || options.ActiveTools == null)
        {
            return options.Tools;
        }

        var tools = new List<Tool>();
        foreach (var tool in options.Tools)
        {
            if (options.ActiveTools.Contains(tool.Name, StringComparer.Ordinal))
            {
                tools.Add(tool);
            }
        }

        return tools;
    }
}

/// <summary>The tools of one step. Maps to the result of <c>prepareStepTools</c>.</summary>
/// <param name="Choice">The tool choice sent to the model. Null means the default.</param>
/// <param name="ModelOptions">The options whose tools the model can call.</param>
/// <param name="DeclaredOptions">The options whose tools are declared to the provider, including those the history needs.</param>
/// <param name="ExecutionOptions">The options of tool execution and of the step result.</param>
/// <param name="ExecutionTools">The tools that may run in this step.</param>
/// <param name="ToolCallerMessages">The messages that tool callers add to the prompt.</param>
internal sealed record StepTools(
    ToolChoice? Choice,
    GenerateTextOptions ModelOptions,
    GenerateTextOptions DeclaredOptions,
    GenerateTextOptions ExecutionOptions,
    IReadOnlyList<Tool>? ExecutionTools,
    IReadOnlyList<UserModelMessage> ToolCallerMessages
);
