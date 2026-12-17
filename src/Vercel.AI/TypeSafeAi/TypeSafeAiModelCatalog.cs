// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.TypeSafeAi;

/// <summary>Known options accepted under <c>providerOptions.typesafe-ai</c>. Maps to <c>typeSafeAiProviderOptions</c>.</summary>
internal static class TypeSafeAiProviderOptions
{
    /// <summary>Maps to <c>typeSafeAiProviderOptions.decision</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Decision =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["longContext"] = new(
                "Enable experimental long context mode with 262k tokens per request and per question; slower and less accurate than default mode."
            ),
            ["reference"] = new(
                "Image file parts only: asset reference used to place the image in state, instructions, or criteria. Defaults to a generated unique ID."
            ),
            ["insertReference"] = new(
                "Image file parts only: whether to insert the asset reference into state. False requires an explicit reference."
            ),
        };
}

/// <summary>TypeSafe AI model catalog. Maps to <c>typesafe-ai-model-catalog.ts</c>.</summary>
internal static class TypeSafeAiModelCatalog
{
    /// <summary>Maps to <c>typeSafeAiDecisionModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> TypeSafeAiDecisionModelIds =
    [
        "jev-1.13.0",
        "jev-1.14.0",
        "jev-1.16.0",
        "jev-latest",
        "jev-preview",
    ];

    /// <summary>Maps to <c>typeSafeAiSupportedQuestionTypes</c>.</summary>
    internal static readonly IReadOnlyList<string> TypeSafeAiSupportedQuestionTypes =
    [
        "choice",
        "score",
        "boolean",
        "box",
    ];

    private static readonly IReadOnlyDictionary<string, string> s_modelDescriptions =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["jev-1.13.0"] = "Jev 1.13 release.",
            ["jev-1.14.0"] = "Jev 1.14 release.",
            ["jev-1.16.0"] = "Jev 1.16 long-term support (LTSafe) release.",
            ["jev-latest"] = "Alias for the latest stable release.",
            ["jev-preview"] = "Alias for the latest release, including previews.",
        };

    /// <summary>Entries of every known model id. Maps to <c>typeSafeAiModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries =
        TypeSafeAiDecisionModelIds.ToDictionary(
            id => id,
            GetTypeSafeAiDecisionModelEntry,
            StringComparer.Ordinal
        );

    /// <summary>Returns the entry of a decision model. An unknown model id has unknown <c>longContext</c> support. Maps to <c>getTypeSafeAiDecisionModelEntry</c>.</summary>
    internal static ModelEntry<object> GetTypeSafeAiDecisionModelEntry(string modelId)
    {
        var known = TypeSafeAiDecisionModelIds.Contains(modelId);
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Decision = new DecisionCapabilities
                {
                    Description = s_modelDescriptions.TryGetValue(modelId, out var description)
                        ? description
                        : null,
                    QuestionTypes = new DecisionQuestionTypeCapabilities
                    {
                        Boolean = ModelCapability.Supported,
                        Choice = ModelCapability.Supported,
                        Score = ModelCapability.Supported,
                        Box = ModelCapability.Supported,
                    },
                    Inputs = new DecisionInputCapabilities { Image = ModelCapability.Supported },
                    Reasoning = ModelCapability.Unsupported,
                    MaxOutputTokens = ModelCapability.Unsupported,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Decision = new Dictionary<string, ModelCapability>
                {
                    ["longContext"] = known ? ModelCapability.Supported : ModelCapability.Unknown,
                    ["reference"] = ModelCapability.When(
                        "Image file parts only; references must be nonempty and unique within a request."
                    ),
                    ["insertReference"] = ModelCapability.When(
                        "Image file parts only; false requires an explicit reference."
                    ),
                },
            },
        };
    }
}
