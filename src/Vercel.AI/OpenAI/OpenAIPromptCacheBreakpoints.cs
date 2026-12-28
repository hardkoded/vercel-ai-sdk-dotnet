// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>Maps to <c>remove-unsupported-prompt-cache-breakpoints.ts</c>.</summary>
internal static class OpenAIPromptCacheBreakpoints
{
    private const string BreakpointKey = "promptCacheBreakpoint";

    /// <summary>
    /// Returns the prompt without prompt cache breakpoints when the model does not support them, and adds a warning when it
    /// removed one. A model without support rejects a request that contains a breakpoint. The prompt is returned as is when
    /// support is <c>true</c>, conditional, or <c>unknown</c>. Maps to <c>removeUnsupportedPromptCacheBreakpoints</c>.
    /// </summary>
    /// <param name="prompt">The prompt. It is left untouched.</param>
    /// <param name="providerOptionsNames"><c>providerOptions</c> keys that the model reads breakpoints from.</param>
    /// <param name="support">Whether the model supports breakpoints.</param>
    /// <param name="warnings">Receives the <c>unsupported</c> warning.</param>
    public static IReadOnlyList<ModelMessage> RemoveUnsupportedPromptCacheBreakpoints(
        IReadOnlyList<ModelMessage> prompt,
        IReadOnlyList<string> providerOptionsNames,
        ModelCapability support,
        List<OpenAICallWarning> warnings
    )
    {
        if (support.IsSupported || support.IsUnknown || support.Condition is not null)
        {
            return prompt;
        }

        var rewriter = new Rewriter(providerOptionsNames);
        var promptWithoutBreakpoints = new List<ModelMessage>(prompt.Count);
        foreach (var message in prompt)
        {
            promptWithoutBreakpoints.Add(WithoutBreakpoints(message, rewriter));
        }

        if (!rewriter.Removed)
        {
            return prompt;
        }

        warnings.Add(
            new OpenAICallWarning(
                "unsupported",
                "promptCacheBreakpoint",
                "This model does not support prompt cache breakpoints, so they were not sent."
            )
        );
        return promptWithoutBreakpoints;
    }

    private static ModelMessage WithoutBreakpoints(ModelMessage message, Rewriter rewriter)
    {
        switch (message)
        {
            case SystemModelMessage system:
                var systemOptions = WithoutBreakpoint(system.ProviderOptions, rewriter);
                return ReferenceEquals(systemOptions, system.ProviderOptions)
                    ? system
                    : system.CopyWithProviderOptions(systemOptions);
            case UserModelMessage user:
                var userOptions = WithoutBreakpoint(user.ProviderOptions, rewriter);
                var userContent = Map(
                    user.Content,
                    part => WithoutBreakpoint(part, rewriter),
                    out var userChanged
                );
                return userChanged || !ReferenceEquals(userOptions, user.ProviderOptions)
                    ? user.CopyWithProviderOptions(userOptions, userContent)
                    : user;
            case AssistantModelMessage assistant:
                var assistantOptions = WithoutBreakpoint(assistant.ProviderOptions, rewriter);
                var assistantParts = Map(
                    assistant.Parts,
                    part => WithoutBreakpoint(part, rewriter),
                    out var assistantChanged
                );
                return
                    assistantChanged
                    || !ReferenceEquals(assistantOptions, assistant.ProviderOptions)
                    ? assistant.CopyWithProviderOptions(assistantOptions, assistantParts)
                    : assistant;
            case ToolModelMessage tool:
                return WithoutBreakpoints(tool, rewriter);
            default:
                return message;
        }
    }

    private static ToolModelMessage WithoutBreakpoints(ToolModelMessage tool, Rewriter rewriter)
    {
        var results = tool.Results;
        var changed = false;
        var resultsWithout = new List<ToolModelMessage>(results.Count);
        foreach (var result in results)
        {
            var resultWithout = WithoutResultBreakpoints(result, rewriter);
            changed |= !ReferenceEquals(resultWithout, result);
            resultsWithout.Add(resultWithout);
        }

        var messageOptions = WithoutBreakpoint(tool.MessageProviderOptions, rewriter);
        var messageChanged = !ReferenceEquals(messageOptions, tool.MessageProviderOptions);
        if (!changed && !messageChanged)
        {
            return tool;
        }

        // A message with approval responses only has no result to mirror.
        if (results.Count == 0)
        {
            return tool.CopyWithProviderOptions(
                tool.ProviderMetadata,
                tool.ProviderOptions,
                tool.OutputProviderOptions,
                messageOptions
            );
        }

        // A single result is the message itself. A group mirrors the options of its first result.
        var copy =
            results.Count == 1 && ReferenceEquals(results[0], tool)
                ? resultsWithout[0]
                : tool.CopyWithResults(resultsWithout);
        var first = resultsWithout[0];
        return copy.CopyWithProviderOptions(
            first.ProviderMetadata,
            first.ProviderOptions,
            first.OutputProviderOptions,
            messageOptions
        );
    }

    private static ToolModelMessage WithoutResultBreakpoints(
        ToolModelMessage result,
        Rewriter rewriter
    )
    {
        var metadata = WithoutBreakpoint(result.ProviderMetadata, rewriter);
        var options = WithoutBreakpoint(result.ProviderOptions, rewriter);
        var outputOptions = WithoutBreakpoint(result.OutputProviderOptions, rewriter);
        var content = result.OutputContent is null
            ? null
            : Map(result.OutputContent, part => WithoutBreakpoint(part, rewriter), out _);
        var contentChanged = content is not null && !ReferenceEquals(content, result.OutputContent);
        if (
            !contentChanged
            && metadata.Equals(result.ProviderMetadata)
            && ReferenceEquals(options, result.ProviderOptions)
            && Equals(outputOptions, result.OutputProviderOptions)
        )
        {
            return result;
        }

        var copy = contentChanged ? result.CopyWithOutputContent(content!) : result;
        return copy.CopyWithProviderOptions(
            metadata,
            options,
            outputOptions,
            result.MessageProviderOptions
        );
    }

    private static UserContentPart WithoutBreakpoint(UserContentPart part, Rewriter rewriter)
    {
        var options = part.ProviderOptionsOfPart;
        var without = WithoutBreakpoint(options, rewriter);
        return ReferenceEquals(without, options) ? part : part.WithProviderOptions(without);
    }

    private static AssistantContentPart WithoutBreakpoint(
        AssistantContentPart part,
        Rewriter rewriter
    )
    {
        var options = WithoutBreakpoint(part.ProviderOptions, rewriter);
        if (part is AssistantToolResultPart toolResult)
        {
            var output = WithoutResultBreakpoints(toolResult.Output, rewriter);
            return
                ReferenceEquals(options, part.ProviderOptions)
                && ReferenceEquals(output, toolResult.Output)
                ? part
                : toolResult.CopyWithProviderOptions(options, output);
        }

        return ReferenceEquals(options, part.ProviderOptions)
            ? part
            : part.CopyWithProviderOptions(options);
    }

    // The list itself when no item changed, so a caller can tell that nothing was removed.
    private static IReadOnlyList<T> Map<T>(IReadOnlyList<T> items, Func<T, T> map, out bool changed)
        where T : class
    {
        List<T>? mapped = null;
        for (var i = 0; i < items.Count; i++)
        {
            var item = map(items[i]);
            if (mapped is null && !ReferenceEquals(item, items[i]))
            {
                mapped = new List<T>(items.Count);
                for (var j = 0; j < i; j++)
                {
                    mapped.Add(items[j]);
                }
            }

            mapped?.Add(item);
        }

        changed = mapped is not null;
        return mapped ?? items;
    }

    // The same dictionary when none of the names holds a breakpoint.
    private static IReadOnlyDictionary<string, JsonElement>? WithoutBreakpoint(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        Rewriter rewriter
    )
    {
        if (providerOptions is null)
        {
            return null;
        }

        Dictionary<string, JsonElement>? copy = null;
        foreach (var name in rewriter.Names)
        {
            if (
                providerOptions.TryGetValue(name, out var options)
                && TryRemoveBreakpoint(options, out var rest)
            )
            {
                copy ??= new Dictionary<string, JsonElement>(
                    providerOptions as IDictionary<string, JsonElement>
                        ?? providerOptions.ToDictionary(pair => pair.Key, pair => pair.Value)
                );
                copy[name] = rest;
            }
        }

        rewriter.Removed |= copy is not null;
        return copy ?? providerOptions;
    }

    // The same object form, keyed by provider name, when none of the names holds a breakpoint.
    private static JsonElement? WithoutBreakpoint(JsonElement? providerOptions, Rewriter rewriter)
    {
        if (providerOptions is not { ValueKind: JsonValueKind.Object } value)
        {
            return providerOptions;
        }

        JsonObject? copy = null;
        foreach (var name in rewriter.Names)
        {
            if (
                value.TryGetProperty(name, out var options)
                && TryRemoveBreakpoint(options, out var rest)
            )
            {
                copy ??= (JsonObject)value.ToNode()!;
                copy[name] = rest.ToNode();
            }
        }

        if (copy is null)
        {
            return providerOptions;
        }

        rewriter.Removed = true;
        return JsonStrings.SerializeToElement(copy);
    }

    private static bool TryRemoveBreakpoint(JsonElement options, out JsonElement rest)
    {
        rest = default;
        if (
            options.ValueKind != JsonValueKind.Object
            || !options.TryGetProperty(BreakpointKey, out var breakpoint)
            || breakpoint.ValueKind == JsonValueKind.Null
        )
        {
            return false;
        }

        var node = (JsonObject)options.ToNode()!;
        node.Remove(BreakpointKey);
        rest = JsonStrings.SerializeToElement(node);
        return true;
    }

    private sealed class Rewriter(IReadOnlyList<string> names)
    {
        public IReadOnlyList<string> Names { get; } = names;

        public bool Removed { get; set; }
    }
}
