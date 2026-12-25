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

/// <summary>
/// The model catalog of the adapter. This protocol accepts arbitrary model ids, so undeclared backend capabilities
/// remain unknown. Maps to <c>open-responses-model-catalog.ts</c>.
/// </summary>
internal static class OpenResponsesModelCatalog
{
    /// <summary>
    /// An arbitrary configured model; this adapter does not own a hosted inventory. Maps to
    /// <c>openResponsesModelCatalog</c>.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries = new Dictionary<
        string,
        ModelEntry<object>
    >(StringComparer.Ordinal)
    {
        ["*"] = GetOpenResponsesModelEntry("*"),
    };

    /// <summary>Returns the entry of any model id. Maps to <c>getOpenResponsesModelEntry</c>.</summary>
    public static ModelEntry<object> GetOpenResponsesModelEntry(string modelId) =>
        new()
        {
            Capabilities = new ModelCapabilities { Language = new LanguageCapabilities() },
            ProviderOptions = new ModelProviderOptions
            {
                Language = OpenResponsesProviderOptions.Language.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
        };
}
