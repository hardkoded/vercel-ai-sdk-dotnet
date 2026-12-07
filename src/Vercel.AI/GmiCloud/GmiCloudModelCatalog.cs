// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.GmiCloud;

/// <summary>What a language model row says about function tools. Maps to <c>FunctionTools</c>.</summary>
internal enum GmiCloudFunctionTools
{
    /// <summary>Upstream <c>'unknown'</c>: not documented.</summary>
    Unknown,

    /// <summary>Upstream <c>false</c>: the model does not call function tools.</summary>
    None,

    /// <summary>Upstream <c>[]</c>: the model calls tools.</summary>
    Tools,

    /// <summary>Upstream <c>['streaming']</c>: the model also calls tools in a streamed response.</summary>
    ToolsWithStreaming,
}

/// <summary>
/// One row of the language model matrix. Every listed model fills in every cell. Nothing is derived from the model id.
/// Maps to <c>GmicloudLanguageModelRow</c>.
/// </summary>
internal sealed record GmiCloudLanguageModelRow(
    ModelCapability Image,
    ModelCapability ObjectGeneration,
    GmiCloudFunctionTools FunctionTools
);

/// <summary>Known options accepted under <c>providerOptions.gmicloud</c>. Maps to <c>gmicloudProviderOptions</c>.</summary>
internal static class GmiCloudProviderOptions
{
    /// <summary>Maps to <c>gmicloudProviderOptions.language</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["user"] = new(
                "A unique identifier representing your end-user, which can help providers to\nmonitor and detect abuse."
            ),
            ["reasoningEffort"] = new(
                "Reasoning effort for reasoning models. Defaults to `medium`.\n\nSet to `null` to send `\"reasoning_effort\": null`, for providers that treat\nan explicit `null` differently from an omitted field."
            ),
            ["textVerbosity"] = new(
                "Controls the verbosity of the generated text. Defaults to `medium`."
            ),
            ["strictJsonSchema"] = new(
                "Whether to use strict JSON schema validation.\nWhen true, the model uses constrained decoding to guarantee schema compliance.\nOnly used when the provider supports structured outputs and a schema is provided."
            ),
            ["echo"] = new("Echo back the prompt in addition to the completion."),
            ["logitBias"] = new(
                "Modify the likelihood of specified tokens appearing in the completion.\n\nAccepts a JSON object that maps tokens (specified by their token ID in\nthe GPT tokenizer) to an associated bias value from -100 to 100."
            ),
            ["suffix"] = new("The suffix that comes after a completion of inserted text."),
        };
}

/// <summary>GMI Cloud model catalog. Maps to <c>gmicloud-model-catalog.ts</c>.</summary>
internal static class GmiCloudModelCatalog
{
    private static readonly GmiCloudLanguageModelRow s_unknownRow = new(
        ModelCapability.Unknown,
        ModelCapability.Unknown,
        GmiCloudFunctionTools.Unknown
    );

    /// <summary>Language model matrix: model ids by capability. Maps to <c>languageModelDefinitions</c>.</summary>
    internal static readonly IReadOnlyDictionary<
        string,
        GmiCloudLanguageModelRow
    > LanguageModelDefinitions = new Dictionary<string, GmiCloudLanguageModelRow>(
        StringComparer.Ordinal
    )
    {
        ["deepseek-ai/DeepSeek-V4-Flash-0731"] = s_unknownRow,
        ["Qwen/Qwen3.8-Max"] = s_unknownRow,
        ["moonshotai/kimi-k3"] = s_unknownRow,
        ["zai-org/GLM-5.2-FP8"] = s_unknownRow,
        ["MiniMaxAI/MiniMax-M3"] = s_unknownRow,
    };

    /// <summary>Entries of every known model id. Maps to <c>gmicloudModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries =
        LanguageModelDefinitions.ToDictionary(
            pair => pair.Key,
            pair => CreateLanguageModelEntry(pair.Value),
            StringComparer.Ordinal
        );

    /// <summary>Returns the entry of a language model. Maps to <c>getGmicloudLanguageModelEntry</c>.</summary>
    internal static ModelEntry<object> GetGmiCloudLanguageModelEntry(string modelId) =>
        Entries.TryGetValue(modelId, out var entry)
            ? entry
            : CreateLanguageModelEntry(s_unknownRow);

    /// <summary>Maps a matrix row to its entry. Nothing here inspects the model id.</summary>
    private static ModelEntry<object> CreateLanguageModelEntry(GmiCloudLanguageModelRow row)
    {
        var tools = row.FunctionTools;
        return new ModelEntry<object>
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
                        Usage =
                            tools == GmiCloudFunctionTools.Unknown
                                ? ModelCapability.Unknown
                                : ModelCapability.From(tools != GmiCloudFunctionTools.None),
                        Streaming =
                            tools == GmiCloudFunctionTools.Unknown
                                ? ModelCapability.Unknown
                                : ModelCapability.From(
                                    tools == GmiCloudFunctionTools.ToolsWithStreaming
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
                Language = GmiCloudProviderOptions.Language.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
        };
    }
}
