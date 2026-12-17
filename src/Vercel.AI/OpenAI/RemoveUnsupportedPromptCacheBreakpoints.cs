// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAI;

/// <summary>
/// Leaves prompt cache breakpoints out of the request when the model does not support them, and adds a warning when
/// one was left out. A model without support rejects a request that contains a breakpoint. Maps to
/// <c>removeUnsupportedPromptCacheBreakpoints</c> of <c>remove-unsupported-prompt-cache-breakpoints.ts</c>.
/// </summary>
/// <remarks>
/// Upstream rebuilds the prompt without the breakpoints before it converts it. The <see cref="ModelMessage"/> types
/// are immutable, so the converters read every breakpoint through <see cref="Read"/>, which returns null instead.
/// The request is the same as if no breakpoint had been set. The breakpoints are kept when support is
/// <c>true</c>, conditional, or <c>unknown</c>.
/// </remarks>
internal sealed class RemoveUnsupportedPromptCacheBreakpoints(ModelCapability support)
{
    private bool _removed;

    private bool Removes => !support.IsSupported && !support.IsUnknown && support.Condition is null;

    /// <summary>Reads the breakpoint of a provider options object, or null when it is absent or removed.</summary>
    public JsonObject? Read(JsonElement? providerOptions)
    {
        var breakpoint = OpenAIJson.PromptCacheBreakpoint(providerOptions);
        if (breakpoint is null || !Removes)
        {
            return breakpoint;
        }

        _removed = true;
        return null;
    }

    /// <summary>Adds the <c>unsupported</c> warning when a breakpoint was removed.</summary>
    public void AddWarning(List<OpenAICallWarning> warnings)
    {
        if (_removed)
        {
            warnings.Add(
                new OpenAICallWarning(
                    "unsupported",
                    "promptCacheBreakpoint",
                    "This model does not support prompt cache breakpoints, so they were not sent."
                )
            );
        }
    }
}
