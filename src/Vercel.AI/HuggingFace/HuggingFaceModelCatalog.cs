// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.HuggingFace;

/// <summary>Known options accepted under <c>providerOptions.huggingface</c>. Maps to <c>huggingFaceProviderOptions</c>.</summary>
internal static class HuggingFaceProviderOptions
{
    /// <summary>Maps to <c>huggingFaceProviderOptions.language</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["metadata"] = new("metadata"),
            ["instructions"] = new("instructions"),
            ["strictJsonSchema"] = new("strictJsonSchema"),
            ["reasoningEffort"] = new("reasoningEffort"),
        };
}

/// <summary>Maps to <c>FunctionTools</c>: what a model does with function tools.</summary>
internal enum HuggingFaceFunctionTools
{
    /// <summary>Upstream <c>'unknown'</c>: not documented.</summary>
    Unknown,

    /// <summary>Upstream <c>false</c>: the model does not call function tools.</summary>
    None,

    /// <summary>Upstream <c>['streaming']</c>: the model calls tools, also in a streamed response.</summary>
    Streaming,
}

/// <summary>
/// One row of the language model matrix. Maps to <c>HuggingFaceLanguageModelRow</c>. Every listed model fills in every
/// cell. Nothing is derived from the model id. A null cell is upstream <c>'unknown'</c>.
/// </summary>
internal readonly record struct HuggingFaceLanguageModelRow(
    bool? Image,
    bool? ObjectGeneration,
    HuggingFaceFunctionTools FunctionTools
);

/// <summary>Hugging Face model catalog. Maps to <c>huggingface-model-catalog.ts</c>.</summary>
internal static class HuggingFaceModelCatalog
{
    /// <summary>
    /// Language model matrix: model ids by capability. Maps to <c>languageModelDefinitions</c>. To add a model, add a
    /// row and fill in every column.
    /// </summary>
    internal static readonly IReadOnlyDictionary<
        string,
        HuggingFaceLanguageModelRow
    > LanguageModelDefinitions = new Dictionary<string, HuggingFaceLanguageModelRow>(
        StringComparer.Ordinal
    )
    {
        ["meta-llama/Llama-3.1-8B-Instruct"] = new(false, true, HuggingFaceFunctionTools.Streaming),
        ["meta-llama/Llama-3.1-70B-Instruct"] = new(
            false,
            true,
            HuggingFaceFunctionTools.Streaming
        ),
        ["meta-llama/Llama-3.1-405B-Instruct"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["meta-llama/Llama-3.3-70B-Instruct"] = new(
            false,
            true,
            HuggingFaceFunctionTools.Streaming
        ),
        ["meta-llama/Meta-Llama-3-8B-Instruct"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["meta-llama/Meta-Llama-3-70B-Instruct"] = new(
            null,
            null,
            HuggingFaceFunctionTools.Unknown
        ),
        ["meta-llama/Llama-3.2-3B-Instruct"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["meta-llama/Llama-4-Maverick-17B-128E-Instruct"] = new(
            false,
            true,
            HuggingFaceFunctionTools.Streaming
        ),
        ["meta-llama/Llama-4-Maverick-17B-128E-Instruct-FP8"] = new(
            null,
            null,
            HuggingFaceFunctionTools.Unknown
        ),
        ["meta-llama/Llama-Guard-4-12B"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["deepseek-ai/DeepSeek-V3.1"] = new(false, true, HuggingFaceFunctionTools.Streaming),
        ["deepseek-ai/DeepSeek-V3-0324"] = new(false, true, HuggingFaceFunctionTools.Streaming),
        ["deepseek-ai/DeepSeek-R1"] = new(false, true, HuggingFaceFunctionTools.Streaming),
        ["deepseek-ai/DeepSeek-R1-0528"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["deepseek-ai/DeepSeek-R1-Distill-Qwen-1.5B"] = new(
            null,
            null,
            HuggingFaceFunctionTools.Unknown
        ),
        ["deepseek-ai/DeepSeek-R1-Distill-Qwen-7B"] = new(
            null,
            null,
            HuggingFaceFunctionTools.Unknown
        ),
        ["deepseek-ai/DeepSeek-R1-Distill-Qwen-14B"] = new(
            null,
            null,
            HuggingFaceFunctionTools.Unknown
        ),
        ["deepseek-ai/DeepSeek-R1-Distill-Qwen-32B"] = new(
            null,
            null,
            HuggingFaceFunctionTools.Unknown
        ),
        ["deepseek-ai/DeepSeek-R1-Distill-Llama-8B"] = new(
            null,
            null,
            HuggingFaceFunctionTools.Unknown
        ),
        ["deepseek-ai/DeepSeek-R1-Distill-Llama-70B"] = new(
            false,
            true,
            HuggingFaceFunctionTools.Streaming
        ),
        ["deepseek-ai/DeepSeek-Prover-V2-671B"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["Qwen/Qwen3-32B"] = new(false, true, HuggingFaceFunctionTools.Streaming),
        ["Qwen/Qwen3-14B"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["Qwen/Qwen3-8B"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["Qwen/Qwen3-4B"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["Qwen/Qwen3-Coder-480B-A35B-Instruct"] = new(
            false,
            true,
            HuggingFaceFunctionTools.Streaming
        ),
        ["Qwen/Qwen3-Coder-480B-A35B-Instruct-FP8"] = new(
            null,
            null,
            HuggingFaceFunctionTools.Unknown
        ),
        ["Qwen/Qwen3-30B-A3B"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["Qwen/Qwen2.5-VL-7B-Instruct"] = new(true, true, HuggingFaceFunctionTools.Streaming),
        ["Qwen/Qwen2.5-7B-Instruct"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["Qwen/Qwen2.5-Coder-7B-Instruct"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["Qwen/Qwen2.5-Coder-32B-Instruct"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["google/gemma-2-9b-it"] = new(null, null, HuggingFaceFunctionTools.Unknown),
        ["google/gemma-3-27b-it"] = new(false, true, HuggingFaceFunctionTools.Streaming),
        ["moonshotai/Kimi-K2-Instruct"] = new(false, true, HuggingFaceFunctionTools.Streaming),
    };

    /// <summary>Row for every language model id that is not listed in the matrix. Maps to <c>unlistedLanguageModelRow</c>.</summary>
    private static readonly HuggingFaceLanguageModelRow s_unlistedLanguageModelRow = new(
        null,
        null,
        HuggingFaceFunctionTools.Unknown
    );

    /// <summary>Entries of every listed model id. Maps to <c>huggingFaceModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries =
        LanguageModelDefinitions.ToDictionary(
            pair => pair.Key,
            pair => CreateLanguageModelEntry(pair.Value),
            StringComparer.Ordinal
        );

    /// <summary>Returns the entry of a language model. Maps to <c>getHuggingFaceLanguageModelEntry</c>.</summary>
    internal static ModelEntry<object> GetHuggingFaceLanguageModelEntry(string modelId) =>
        Entries.TryGetValue(modelId, out var entry)
            ? entry
            : CreateLanguageModelEntry(s_unlistedLanguageModelRow);

    /// <summary>Maps a matrix row to its entry. Nothing here inspects the model id. Maps to <c>createLanguageModelEntry</c>.</summary>
    private static ModelEntry<object> CreateLanguageModelEntry(HuggingFaceLanguageModelRow row)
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
                        Image = ToCapability(row.Image),
                        Audio = ModelCapability.Unknown,
                    },
                    ObjectGeneration = ToCapability(row.ObjectGeneration),
                    Tools = new LanguageToolCapabilities
                    {
                        Usage =
                            tools == HuggingFaceFunctionTools.Unknown
                                ? ModelCapability.Unknown
                                : ModelCapability.From(tools != HuggingFaceFunctionTools.None),
                        Streaming =
                            tools == HuggingFaceFunctionTools.Unknown
                                ? ModelCapability.Unknown
                                : ModelCapability.From(tools == HuggingFaceFunctionTools.Streaming),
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
                Language = HuggingFaceProviderOptions.Language.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
        };
    }

    private static ModelCapability ToCapability(bool? value) =>
        value is { } supported ? ModelCapability.From(supported) : ModelCapability.Unknown;
}
