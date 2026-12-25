// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Baseten;

/// <summary>
/// One row of the language model matrix. Every capability that differs between models is one flat cell, and every
/// listed model fills in every cell. Nothing is derived from the model id. Maps to <c>BasetenLanguageModelRow</c>.
/// </summary>
internal sealed class BasetenLanguageModelRow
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

/// <summary>Language capabilities of a Baseten model. Adds the catalog's <c>structuredOutput</c> cell.</summary>
public sealed class BasetenLanguageCapabilities : LanguageCapabilities
{
    /// <summary>Upstream <c>structuredOutput</c>.</summary>
    public BasetenStructuredOutputCapabilities StructuredOutput { get; init; } = new();
}

/// <summary>Structured output support of a Baseten language model. Upstream <c>LanguageCapabilities.structuredOutput</c>.</summary>
public sealed class BasetenStructuredOutputCapabilities
{
    /// <summary>Upstream <c>jsonSchema</c>.</summary>
    public ModelCapability JsonSchema { get; init; } = ModelCapability.Unknown;
}

/// <summary>
/// Decision capabilities of a Baseten model: the shared ones and the adapter limits. Upstream
/// <c>basetenDecisionModelLimits</c> spread into <c>capabilities.decision</c>.
/// </summary>
public sealed class BasetenDecisionCapabilities : DecisionCapabilities
{
    /// <summary>Upstream <c>supportedQuestionTypes</c>.</summary>
    public IReadOnlyList<string> SupportedQuestionTypes { get; init; } = [];

    /// <summary>Upstream <c>minChoiceOptions</c>.</summary>
    public int MinChoiceOptions { get; init; }

    /// <summary>Upstream <c>maxChoiceOptions</c>.</summary>
    public int MaxChoiceOptions { get; init; }

    /// <summary>Upstream <c>minScoreLevels</c>.</summary>
    public int MinScoreLevels { get; init; }

    /// <summary>Upstream <c>maxScoreLevels</c>.</summary>
    public int MaxScoreLevels { get; init; }

    /// <summary>Upstream <c>maxOptions</c>. Each boolean question counts as two options.</summary>
    public int MaxOptions { get; init; }

    /// <summary>Upstream <c>maxImages</c>.</summary>
    public int MaxImages { get; init; }
}

/// <summary>Maps to <c>requestConfig</c> of a Baseten model entry.</summary>
internal sealed class BasetenRequestConfig
{
    /// <summary>Upstream <c>requestConfig.language</c>.</summary>
    public BasetenLanguageRequestDefaults? Language { get; init; }

    /// <summary>Upstream <c>requestConfig.embedding</c>.</summary>
    public BasetenEmbeddingRequestDefaults? Embedding { get; init; }
}

/// <summary>Upstream <c>basetenRequestDefaults.language</c>.</summary>
internal sealed class BasetenLanguageRequestDefaults
{
    /// <summary>Upstream <c>supportsStructuredOutputs</c>.</summary>
    public bool SupportsStructuredOutputs { get; init; }
}

/// <summary>Upstream <c>basetenRequestDefaults.embedding</c>.</summary>
internal sealed class BasetenEmbeddingRequestDefaults
{
    /// <summary>Upstream <c>maxEmbeddingsPerCall</c>.</summary>
    public int MaxEmbeddingsPerCall { get; init; }

    /// <summary>Upstream <c>supportsParallelCalls</c>.</summary>
    public bool SupportsParallelCalls { get; init; }
}

/// <summary>Known options accepted under <c>providerOptions.baseten</c>. Maps to <c>basetenProviderOptions</c>.</summary>
internal static class BasetenProviderOptions
{
    /// <summary>Maps to <c>basetenProviderOptions.language</c>, keyed by option name.</summary>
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

    /// <summary>Maps to <c>basetenProviderOptions.embedding</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Embedding =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["dimensions"] = new(
                "The number of dimensions the resulting output embeddings should have.\nOnly supported in text-embedding-3 and later models."
            ),
            ["user"] = new(
                "A unique identifier representing your end-user, which can help providers to\nmonitor and detect abuse."
            ),
        };
}

/// <summary>Baseten model catalog. Maps to <c>baseten-model-catalog.ts</c>.</summary>
internal static class BasetenModelCatalog
{
    /// <summary>Maps to <c>basetenRequestDefaults.language</c>.</summary>
    internal static readonly BasetenLanguageRequestDefaults LanguageRequestDefaults = new()
    {
        SupportsStructuredOutputs = true,
    };

    /// <summary>Maps to <c>basetenRequestDefaults.embedding</c>.</summary>
    internal static readonly BasetenEmbeddingRequestDefaults EmbeddingRequestDefaults = new()
    {
        MaxEmbeddingsPerCall = 128,
        SupportsParallelCalls = true,
    };

    /// <summary>These adapter limits apply to custom ids as well as catalog models. Maps to <c>basetenDecisionModelLimits.supportedQuestionTypes</c>.</summary>
    internal static readonly IReadOnlyList<string> DecisionSupportedQuestionTypes =
    [
        "choice",
        "score",
        "boolean",
    ];

    /// <summary>Maps to <c>basetenDecisionModelLimits.minChoiceOptions</c>.</summary>
    internal const int DecisionMinChoiceOptions = 1;

    /// <summary>Maps to <c>basetenDecisionModelLimits.maxChoiceOptions</c>.</summary>
    internal const int DecisionMaxChoiceOptions = 255;

    /// <summary>Maps to <c>basetenDecisionModelLimits.minScoreLevels</c>.</summary>
    internal const int DecisionMinScoreLevels = 1;

    /// <summary>Maps to <c>basetenDecisionModelLimits.maxScoreLevels</c>.</summary>
    internal const int DecisionMaxScoreLevels = 10;

    /// <summary>Each boolean question counts as two options. Maps to <c>basetenDecisionModelLimits.maxOptions</c>.</summary>
    internal const int DecisionMaxOptions = 512;

    /// <summary>Maps to <c>basetenDecisionModelLimits.maxImages</c>.</summary>
    internal const int DecisionMaxImages = 16;

    /// <summary>Language model matrix: model ids by capability. To add a model, add a row and fill in every column.</summary>
    private static readonly IReadOnlyDictionary<
        string,
        BasetenLanguageModelRow
    > s_languageModelDefinitions = new Dictionary<string, BasetenLanguageModelRow>(
        StringComparer.Ordinal
    )
    {
        ["deepseek-ai/DeepSeek-R1-0528"] = new(),
        ["deepseek-ai/DeepSeek-V3-0324"] = new(),
        ["deepseek-ai/DeepSeek-V3.1"] = new(),
        ["moonshotai/Kimi-K2-Instruct-0905"] = new(),
        ["moonshotai/Kimi-K2-Thinking"] = new(),
        ["Qwen/Qwen3-235B-A22B-Instruct-2507"] = new(),
        ["Qwen/Qwen3-Coder-480B-A35B-Instruct"] = new(),
        ["openai/gpt-oss-120b"] = new(),
        ["zai-org/GLM-4.6"] = new(),
        ["zai-org/GLM-4.7"] = new(),
    };

    /// <summary>Row for every language model id that is not listed in the matrix.</summary>
    private static readonly BasetenLanguageModelRow s_unlistedLanguageModelRow = new();

    private static readonly IReadOnlyList<string> s_decisionModelIds =
    [
        "decision-models/baseten-bison-latest",
        "decision-models/baseten-groundhog-latest",
        "decision-models/baseten-mammoth-27b-latest",
        "decision-models/baseten-elephant-9b-latest",
        "decision-models/baseten-joey-2b-latest",
    ];

    /// <summary>Entries of every known model id. Maps to <c>basetenModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<BasetenRequestConfig>> Entries =
        CreateEntries();

    /// <summary>Returns the entry of a language model, listed or not. Maps to <c>getBasetenLanguageModelEntry</c>.</summary>
    internal static ModelEntry<BasetenRequestConfig> GetBasetenLanguageModelEntry(string modelId) =>
        s_languageModelDefinitions.TryGetValue(modelId, out var row)
            ? CreateLanguageModelEntry(row)
            : CreateLanguageModelEntry(s_unlistedLanguageModelRow);

    /// <summary>Embedding deployments are selected by URL, so a model id declares no fixed dimensions. Maps to <c>getBasetenEmbeddingModelEntry</c>.</summary>
    internal static ModelEntry<BasetenRequestConfig> GetBasetenEmbeddingModelEntry(
        string modelId
    ) =>
        new()
        {
            Capabilities = new ModelCapabilities(),
            ProviderOptions = new ModelProviderOptions
            {
                Embedding = BasetenProviderOptions.Embedding.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
            RequestConfig = new BasetenRequestConfig { Embedding = EmbeddingRequestDefaults },
        };

    /// <summary>Returns the entry of a decision model. Maps to <c>getBasetenDecisionModelEntry</c>.</summary>
    internal static ModelEntry<BasetenRequestConfig> GetBasetenDecisionModelEntry(string modelId) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Decision = new BasetenDecisionCapabilities
                {
                    SupportedQuestionTypes = DecisionSupportedQuestionTypes,
                    MinChoiceOptions = DecisionMinChoiceOptions,
                    MaxChoiceOptions = DecisionMaxChoiceOptions,
                    MinScoreLevels = DecisionMinScoreLevels,
                    MaxScoreLevels = DecisionMaxScoreLevels,
                    MaxOptions = DecisionMaxOptions,
                    MaxImages = DecisionMaxImages,
                    QuestionTypes = new DecisionQuestionTypeCapabilities
                    {
                        Boolean = ModelCapability.Supported,
                        Choice = ModelCapability.Supported,
                        Score = ModelCapability.Supported,
                        Box = ModelCapability.Unsupported,
                    },
                    Inputs = new DecisionInputCapabilities { Image = ModelCapability.Supported },
                    Reasoning = ModelCapability.Unsupported,
                    MaxOutputTokens = ModelCapability.Unsupported,
                },
            },
        };

    /// <summary>Maps a matrix row to its entry. Nothing here inspects the model id.</summary>
    private static ModelEntry<BasetenRequestConfig> CreateLanguageModelEntry(
        BasetenLanguageModelRow row
    ) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Language = new BasetenLanguageCapabilities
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
                    StructuredOutput = new() { JsonSchema = ModelCapability.Supported },
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = BasetenProviderOptions.Language.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
            RequestConfig = new BasetenRequestConfig { Language = LanguageRequestDefaults },
        };

    private static Dictionary<string, ModelEntry<BasetenRequestConfig>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<BasetenRequestConfig>>(
            StringComparer.Ordinal
        );
        foreach (var pair in s_languageModelDefinitions)
        {
            entries[pair.Key] = CreateLanguageModelEntry(pair.Value);
        }

        foreach (var id in s_decisionModelIds)
        {
            entries[id] = GetBasetenDecisionModelEntry(id);
        }

        return entries;
    }
}
