// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;

namespace Vercel.AI;

/// <summary>
/// Converts a tool set into realtime session tool definitions.
/// Maps to <c>experimental_getRealtimeToolDefinitions</c>.
/// </summary>
public static class RealtimeToolDefinitions
{
    private static readonly JsonElement EmptyParameters = CreateEmptyParameters();

    /// <summary>
    /// The function tool definitions of <paramref name="tools"/>, in entry order.
    /// Provider-defined tools are skipped. A tool's description comes from its
    /// <see cref="Tool.DescriptionFactory"/> when set, resolved with its entry in
    /// <paramref name="toolsContext"/>, else from <see cref="Tool.Description"/>.
    /// </summary>
    public static IReadOnlyList<RealtimeModelV4ToolDefinition> GetRealtimeToolDefinitions(
        IReadOnlyDictionary<string, Tool> tools,
        IReadOnlyDictionary<string, object?>? toolsContext = null
    )
    {
        if (tools is null)
        {
            throw new ArgumentNullException(nameof(tools));
        }

        var definitions = new List<RealtimeModelV4ToolDefinition>();
        foreach (var entry in tools)
        {
            var tool = entry.Value
                ?? throw new ArgumentNullException(nameof(tools), "A tool must not be null.");
            if (tool.IsProviderDefined)
            {
                continue;
            }

            object? context = null;
            toolsContext?.TryGetValue(entry.Key, out context);
            var description =
                tool.DescriptionFactory != null
                    ? tool.DescriptionFactory(new ToolDescriptionContext(context, null))
                    : tool.Description;
            var parameters =
                tool.InputSchema.ValueKind == JsonValueKind.Undefined
                    ? EmptyParameters
                    : tool.InputSchema.Clone();
            definitions.Add(new RealtimeModelV4ToolDefinition(entry.Key, description, parameters));
        }

        return definitions;
    }

    private static JsonElement CreateEmptyParameters()
    {
        using var document = JsonDocument.Parse("{}");
        return document.RootElement.Clone();
    }
}
