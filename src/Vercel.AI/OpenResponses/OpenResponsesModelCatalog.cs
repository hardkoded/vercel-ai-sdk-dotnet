// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.OpenResponses;

/// <summary>
/// Options are declared by the adapter; support depends on the configured backend. Maps to <c>openResponsesProviderOptions</c> in
/// <c>open-responses-model-catalog.ts</c>.
/// </summary>
internal static class OpenResponsesProviderOptions
{
    /// <summary>Upstream <c>openResponsesProviderOptions.language</c>.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["reasoningEffort"] = new(
                "Provider-native reasoning effort. The value is passed through to the endpoint and takes precedence over the top-level `reasoning` setting."
            ),
            ["reasoningSummary"] = new(
                "Controls reasoning summary output from the model. Valid values: 'concise', 'detailed', 'auto'."
            ),
        };
}
