// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Zai;

/// <summary>
/// One row of the language model matrix. Every capability that differs between models is one flat cell, and every
/// listed model fills in every cell. Nothing is derived from the model id. Maps to <c>ZaiLanguageModelRow</c>.
/// </summary>
internal sealed class ZaiLanguageModelRow
{
    /// <summary>Upstream <c>image</c>.</summary>
    public ModelCapability Image { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>objectGeneration</c>.</summary>
    public ModelCapability ObjectGeneration { get; init; } = ModelCapability.Unknown;

    /// <summary>
    /// Upstream <c>functionTools</c>. Null: the model does not call function tools. Otherwise it does, and the list
    /// holds what it supports on top of that: <c>streaming</c> means it also calls tools in a streamed response.
    /// <see cref="FunctionToolsUnknown"/>: not documented.
    /// </summary>
    public IReadOnlyList<string>? FunctionTools { get; init; }

    /// <summary>Upstream <c>functionTools: 'unknown'</c>.</summary>
    public bool FunctionToolsUnknown { get; init; } = true;
}

/// <summary>Known options accepted under <c>providerOptions.zai</c>. Maps to <c>zaiProviderOptions</c>.</summary>
internal static class ZaiProviderOptions
{
    /// <summary>Maps to <c>zaiProviderOptions.language</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["doSample"] = new(
                "Enables or disables sampling. When disabled, temperature and topP do not take effect."
            ),
            ["thinking"] = new(
                "Controls model thinking and whether reasoning from earlier turns is kept."
            ),
            ["reasoningEffort"] = new("Controls reasoning effort for GLM-5.2 and later models."),
            ["toolStream"] = new(
                "Enables incremental function-call argument streaming on supported models."
            ),
            ["requestId"] = new(
                "A caller-provided request identifier between 6 and 64 characters."
            ),
            ["userId"] = new("A non-sensitive end-user identifier between 6 and 128 characters."),
        };
}

/// <summary>Z.ai model catalog. Maps to <c>zai-model-catalog.ts</c>.</summary>
internal static class ZaiModelCatalog
{
    /// <summary>Language model matrix: model ids by capability. To add a model, add a row and fill in every column.</summary>
    private static readonly IReadOnlyDictionary<
        string,
        ZaiLanguageModelRow
    > s_languageModelDefinitions = new Dictionary<string, ZaiLanguageModelRow>(
        StringComparer.Ordinal
    )
    {
        ["glm-5.3"] = new(),
        ["glm-5.2"] = new(),
        ["glm-5.1"] = new(),
        ["glm-5-turbo"] = new(),
        ["glm-5"] = new(),
        ["glm-4.7"] = new(),
        ["glm-4.7-flash"] = new(),
        ["glm-4.7-flashx"] = new(),
        ["glm-4.6"] = new(),
        ["glm-4.5"] = new(),
        ["glm-4.5-air"] = new(),
        ["glm-4.5-x"] = new(),
        ["glm-4.5-airx"] = new(),
        ["glm-4.5-flash"] = new(),
        ["glm-4-32b-0414-128k"] = new(),
        ["glm-5.3-flash"] = new(),
        ["glm-5v-turbo"] = new(),
        ["glm-4.6v"] = new(),
        ["glm-4.6v-flash"] = new(),
        ["glm-4.6v-flashx"] = new(),
        ["glm-4.5v"] = new(),
        ["autoglm-phone-multilingual"] = new(),
    };

    /// <summary>Row for every language model id that is not listed in the matrix.</summary>
    private static readonly ZaiLanguageModelRow s_unlistedLanguageModelRow = new();

    /// <summary>Entries of every listed model id. Maps to <c>zaiModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries =
        s_languageModelDefinitions.ToDictionary(
            pair => pair.Key,
            pair => CreateLanguageModelEntry(pair.Value),
            StringComparer.Ordinal
        );

    /// <summary>Returns the entry of a language model, listed or not. Maps to <c>getZaiLanguageModelEntry</c>.</summary>
    internal static ModelEntry<object> GetZaiLanguageModelEntry(string modelId) =>
        Entries.TryGetValue(modelId, out var entry)
            ? entry
            : CreateLanguageModelEntry(s_unlistedLanguageModelRow);

    /// <summary>Maps a matrix row to its entry. Nothing here inspects the model id.</summary>
    private static ModelEntry<object> CreateLanguageModelEntry(ZaiLanguageModelRow row) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Language = new LanguageCapabilities
                {
                    Inputs = new LanguageInputCapabilities
                    {
                        Image = row.Image,
                        Audio = ModelCapability.Unknown,
                    },
                    ObjectGeneration = row.ObjectGeneration,
                    Tools = new LanguageToolCapabilities
                    {
                        Usage = row.FunctionToolsUnknown
                            ? ModelCapability.Unknown
                            : ModelCapability.From(row.FunctionTools is not null),
                        Streaming = row.FunctionToolsUnknown
                            ? ModelCapability.Unknown
                            : ModelCapability.From(
                                row.FunctionTools?.Contains("streaming") == true
                            ),
                    },
                    Reasoning = new LanguageReasoningCapabilities
                    {
                        Support = ModelCapability.Unknown,
                    },
                    Sampling = new LanguageSamplingCapabilities
                    {
                        Temperature = ModelCapability.Unknown,
                        TopP = ModelCapability.Unknown,
                        Logprobs = ModelCapability.Unknown,
                    },
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = ZaiProviderOptions.Language.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
        };
}
