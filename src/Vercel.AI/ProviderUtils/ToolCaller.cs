// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;

namespace Vercel.AI.ProviderUtils;

/// <summary>Where a tool caller runs. Maps to the <c>type</c> of <c>ToolCallerDefinition</c>.</summary>
public enum ToolCallerType
{
    /// <summary>The caller runs in this process and binds the tools routed through it.</summary>
    Local,

    /// <summary>The provider runs the caller and receives the routed tools through provider options.</summary>
    Provider,
}

/// <summary>Describes how a tool calls other tools. Maps to <c>ToolCallerDefinition</c>.</summary>
public sealed class ToolCallerDefinition
{
    private ToolCallerDefinition(ToolCallerType type) => Type = type;

    /// <summary>Whether the caller is local or provider-owned. Maps to <c>type</c>.</summary>
    public ToolCallerType Type { get; }

    /// <summary>For a local caller: binds the tools routed through it and returns the tool to execute. Maps to <c>bind</c>.</summary>
    public Func<IReadOnlyList<Tool>, Tool>? Bind { get; private init; }

    /// <summary>
    /// For a local caller: creates a provider-agnostic user message that describes the tools available through this caller. When present,
    /// the unbound caller tool remains model-visible so its definition stays stable, while the returned message is added to the
    /// conversation when its content has not already been announced. Maps to <c>prepareModelMessage</c>.
    /// </summary>
    public Func<IReadOnlyList<Tool>, string?>? PrepareModelMessage { get; private init; }

    /// <summary>For a provider caller: adds the caller to the provider options of a routed tool. Maps to <c>prepareProviderOptions</c>.</summary>
    public Func<JsonElement?, JsonElement>? PrepareProviderOptions { get; private init; }

    /// <summary>Creates a local caller definition.</summary>
    public static ToolCallerDefinition CreateLocal(
        Func<IReadOnlyList<Tool>, Tool> bind,
        Func<IReadOnlyList<Tool>, string?>? prepareModelMessage = null
    ) =>
        new(ToolCallerType.Local)
        {
            Bind = bind ?? throw new ArgumentNullException(nameof(bind)),
            PrepareModelMessage = prepareModelMessage,
        };

    /// <summary>Creates a provider caller definition.</summary>
    public static ToolCallerDefinition CreateProvider(
        Func<JsonElement?, JsonElement> prepareProviderOptions
    ) =>
        new(ToolCallerType.Provider)
        {
            PrepareProviderOptions =
                prepareProviderOptions
                ?? throw new ArgumentNullException(nameof(prepareProviderOptions)),
        };
}

/// <summary>Marks a tool as a tool caller. Maps to <c>toolCaller</c> and <c>getToolCaller</c> of <c>tool-caller.ts</c>.</summary>
public static class ToolCallerUtils
{
    /// <summary>Returns a copy of the tool that carries the caller definition. Maps to <c>toolCaller</c> (<c>experimental_toolCaller</c>).</summary>
    public static Tool ToolCaller(Tool tool, ToolCallerDefinition definition)
    {
        var copy = tool.Copy();
        copy.ExperimentalToolCaller = definition ?? throw new ArgumentNullException(nameof(definition));
        return copy;
    }

    /// <summary>Returns the caller definition of a tool, or null. Maps to <c>getToolCaller</c> (<c>experimental_getToolCaller</c>).</summary>
    public static ToolCallerDefinition? GetToolCaller(Tool? tool) => tool?.ExperimentalToolCaller;
}
