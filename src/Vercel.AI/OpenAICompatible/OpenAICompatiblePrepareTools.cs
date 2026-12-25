// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAICompatible;

/// <summary>Tools and tool choice ready for a chat request.</summary>
internal sealed class OpenAICompatiblePreparedTools
{
    /// <summary>Creates a result.</summary>
    public OpenAICompatiblePreparedTools(
        JsonArray? tools,
        JsonNode? toolChoice,
        IReadOnlyList<CallWarning> toolWarnings
    )
    {
        Tools = tools;
        ToolChoice = toolChoice;
        ToolWarnings = toolWarnings;
    }

    /// <summary>The <c>tools</c> array. Null when there are no tools.</summary>
    public JsonArray? Tools { get; }

    /// <summary>The <c>tool_choice</c> value: <c>auto</c>, <c>none</c>, <c>required</c>, or a function selection.</summary>
    public JsonNode? ToolChoice { get; }

    /// <summary>Warnings for tools the provider does not support.</summary>
    public IReadOnlyList<CallWarning> ToolWarnings { get; }
}

/// <summary>Prepares chat tools. Maps to <c>openai-compatible-prepare-tools.ts</c>.</summary>
internal static class OpenAICompatiblePrepareTools
{
    /// <summary>
    /// Prepares the tools and tool choice. Maps to <c>prepareTools</c>.
    /// <paramref name="normalizeSchema"/> is the provider's request-schema hook, which only .NET providers set.
    /// </summary>
    public static OpenAICompatiblePreparedTools PrepareTools(
        IReadOnlyList<LanguageModelTool>? tools,
        ToolChoice? toolChoice = null,
        Func<JsonNode?, JsonNode?>? normalizeSchema = null
    )
    {
        // When the tools array is empty, treat it as undefined to prevent errors.
        if (tools is not { Count: > 0 })
        {
            return new OpenAICompatiblePreparedTools(null, null, Array.Empty<CallWarning>());
        }

        var toolWarnings = new List<CallWarning>();
        var openaiCompatTools = new JsonArray();
        foreach (var tool in tools)
        {
            if (tool.IsProviderDefined)
            {
                toolWarnings.Add(
                    new CallWarning(
                        "unsupported",
                        "provider-defined tool " + tool.ProviderToolId,
                        null
                    )
                );
                continue;
            }

            var schema = tool.InputSchema.ToNode();
            var function = new JsonObject
            {
                ["name"] = tool.Name,
                ["parameters"] = normalizeSchema == null ? schema : normalizeSchema(schema),
            };
            if (tool.Description != null)
            {
                function["description"] = tool.Description;
            }

            if (tool.Strict is { } strict)
            {
                function["strict"] = strict;
            }

            openaiCompatTools.Add(
                new JsonObject { ["type"] = "function", ["function"] = function }
            );
        }

        if (toolChoice == null)
        {
            return new OpenAICompatiblePreparedTools(openaiCompatTools, null, toolWarnings);
        }

        switch (toolChoice.Type)
        {
            case "auto":
            case "none":
            case "required":
                return new OpenAICompatiblePreparedTools(
                    openaiCompatTools,
                    toolChoice.Type,
                    toolWarnings
                );
            case "tool":
                return new OpenAICompatiblePreparedTools(
                    openaiCompatTools,
                    new JsonObject
                    {
                        ["type"] = "function",
                        ["function"] = new JsonObject
                        {
                            ["name"] = ((ToolChoice.NamedChoice)toolChoice).ToolName,
                        },
                    },
                    toolWarnings
                );
            default:
                throw new UnsupportedFunctionalityException(
                    "tool choice type: " + toolChoice.Type,
                    "'tool choice type: " + toolChoice.Type + "' functionality not supported."
                );
        }
    }
}
