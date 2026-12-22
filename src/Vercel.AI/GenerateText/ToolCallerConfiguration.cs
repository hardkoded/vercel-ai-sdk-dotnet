// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.GenerateText;

/// <summary>The tools of one step, split by who sees them. Maps to the result of <c>prepareToolsForToolCallers</c>.</summary>
public sealed class PreparedToolCallerTools
{
    /// <summary>Creates the result.</summary>
    public PreparedToolCallerTools(
        IReadOnlyList<Tool>? executionTools,
        IReadOnlyList<Tool>? modelTools,
        IReadOnlyList<UserModelMessage> toolCallerMessages
    )
    {
        ExecutionTools = executionTools;
        ModelTools = modelTools;
        ToolCallerMessages = toolCallerMessages;
    }

    /// <summary>Tools available to the runtime for execution. Maps to <c>executionTools</c>.</summary>
    public IReadOnlyList<Tool>? ExecutionTools { get; }

    /// <summary>Tools exposed directly to the model. Maps to <c>modelTools</c>.</summary>
    public IReadOnlyList<Tool>? ModelTools { get; }

    /// <summary>User messages that describe the tools a caller can reach. Maps to <c>toolCallerMessages</c>.</summary>
    public IReadOnlyList<UserModelMessage> ToolCallerMessages { get; }
}

/// <summary>Routes tools through tool callers. Maps to <c>tool-caller-configuration.ts</c>.</summary>
public static class ToolCallerConfiguration
{
    /// <summary>Lets the model call the tool directly. Maps to <c>DIRECT_TOOL_CALL</c>.</summary>
    public const string DirectToolCall = "AI_SDK_DIRECT_TOOL_CALL";

    /// <summary>
    /// Checks that every routed tool exists. Returns null when there are no tools or no routing.
    /// Maps to <c>resolveToolCallerConfiguration</c>.
    /// </summary>
    public static IReadOnlyDictionary<
        string,
        IReadOnlyList<string>
    >? ResolveToolCallerConfiguration(
        IReadOnlyList<Tool>? tools,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? toolCallers
    )
    {
        if (tools == null || toolCallers == null)
        {
            return null;
        }

        var resolved = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (var pair in toolCallers)
        {
            if (!tools.Any(tool => string.Equals(tool.Name, pair.Key, StringComparison.Ordinal)))
            {
                throw new InvalidArgumentException(
                    "experimental_toolCallers",
                    toolCallers,
                    "unknown tool \"" + pair.Key + "\"."
                );
            }

            if (pair.Value != null)
            {
                resolved[pair.Key] = pair.Value;
            }
        }

        return resolved;
    }

    /// <summary>
    /// Splits the tools of a step into the ones the runtime can execute and the ones the model sees, and binds local callers.
    /// Maps to <c>prepareToolsForToolCallers</c>.
    /// </summary>
    public static PreparedToolCallerTools PrepareToolsForToolCallers(
        IReadOnlyList<Tool>? tools,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? toolCallers
    )
    {
        if (tools == null || toolCallers == null)
        {
            return new PreparedToolCallerTools(tools, tools, []);
        }

        var executionTools = tools.ToList();
        var modelTools = tools.ToList();
        var localToolsByCaller = new Dictionary<string, List<Tool>>(StringComparer.Ordinal);
        var toolCallerMessages = new List<UserModelMessage>();

        static int IndexOf(List<Tool> list, string name) =>
            list.FindIndex(tool => string.Equals(tool.Name, name, StringComparison.Ordinal));

        foreach (var pair in toolCallers)
        {
            var toolName = pair.Key;
            var index = IndexOf(executionTools, toolName);
            if (index < 0)
            {
                continue;
            }

            var availableDirectly = false;
            var availableToProvider = false;
            var preparedTool = executionTools[index];
            foreach (var callerName in pair.Value)
            {
                if (callerName == DirectToolCall)
                {
                    availableDirectly = true;
                    continue;
                }

                var callerIndex = IndexOf(executionTools, callerName);
                var caller =
                    callerIndex < 0
                        ? null
                        : ToolCallerUtils.GetToolCaller(executionTools[callerIndex]);
                if (caller == null)
                {
                    continue;
                }

                if (caller.Type == ToolCallerType.Provider)
                {
                    availableToProvider = true;
                    preparedTool = preparedTool.WithProviderOptions(
                        caller.PrepareProviderOptions!(preparedTool.ProviderOptionsElement)
                    );
                }
                else
                {
                    if (!localToolsByCaller.TryGetValue(callerName, out var localTools))
                    {
                        localTools = [];
                        localToolsByCaller[callerName] = localTools;
                    }

                    var existing = IndexOf(localTools, toolName);
                    if (existing >= 0)
                    {
                        localTools[existing] = preparedTool;
                    }
                    else
                    {
                        localTools.Add(preparedTool);
                    }
                }
            }

            executionTools[index] = preparedTool;
            var modelIndex = IndexOf(modelTools, toolName);
            if (availableDirectly || availableToProvider)
            {
                modelTools[modelIndex] = preparedTool;
            }
            else
            {
                modelTools.RemoveAt(modelIndex);
            }
        }

        foreach (var callerTool in executionTools.ToList())
        {
            var caller = ToolCallerUtils.GetToolCaller(callerTool);
            if (caller?.Type != ToolCallerType.Local)
            {
                continue;
            }

            var callerName = callerTool.Name;
            var callerTools = localToolsByCaller.TryGetValue(callerName, out var found)
                ? found
                : [];
            var boundCaller = caller.Bind!(callerTools);
            executionTools[IndexOf(executionTools, callerName)] = boundCaller;

            var modelIndex = IndexOf(modelTools, callerName);
            if (modelIndex < 0)
            {
                continue;
            }

            if (caller.PrepareModelMessage == null)
            {
                modelTools[modelIndex] = boundCaller;
            }
            else
            {
                var content = caller.PrepareModelMessage(callerTools);
                if (content != null)
                {
                    toolCallerMessages.Add(new UserModelMessage(content));
                }
            }
        }

        return new PreparedToolCallerTools(executionTools, modelTools, toolCallerMessages);
    }

    /// <summary>
    /// Adds the caller messages that the conversation has not announced yet. Maps to <c>appendToolCallerMessages</c>.
    /// </summary>
    public static IReadOnlyList<ModelMessage> AppendToolCallerMessages(
        IReadOnlyList<ModelMessage> messages,
        IReadOnlyList<UserModelMessage> toolCallerMessages
    )
    {
        if (toolCallerMessages.Count == 0)
        {
            return messages;
        }

        var existingUserText = new HashSet<string>(StringComparer.Ordinal);
        for (var i = messages.Count - 1; i >= 0; i--)
        {
            if (messages[i] is UserModelMessage user && TextOf(user) is { } text)
            {
                existingUserText.Add(text);
                break;
            }
        }

        var additions = new List<ModelMessage>();
        foreach (var message in toolCallerMessages)
        {
            if (TextOf(message) is { } text && existingUserText.Add(text))
            {
                additions.Add(message);
            }
        }

        return additions.Count == 0 ? messages : [.. messages, .. additions];
    }

    // A user message with a single text part is the port's form of a message with string content.
    private static string? TextOf(UserModelMessage message) =>
        message.Content.Count == 1 && message.Content[0] is TextContentPart part ? part.Text : null;
}
