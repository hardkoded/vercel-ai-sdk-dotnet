// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Subquadratic;

/// <summary>Language capabilities of a SubQ model. Maps to the catalog's <c>capabilities.language</c>.</summary>
public sealed class SubquadraticLanguageCapabilities : LanguageCapabilities
{
    /// <summary>Upstream <c>structuredOutput</c>.</summary>
    public SubquadraticStructuredOutputCapabilities StructuredOutput { get; init; } = new();
}

/// <summary>Structured output support of a SubQ language model. Upstream <c>LanguageCapabilities.structuredOutput</c>.</summary>
public sealed class SubquadraticStructuredOutputCapabilities
{
    /// <summary>Upstream <c>jsonSchema</c>.</summary>
    public bool JsonSchema { get; init; }
}

/// <summary>
/// Decision capabilities of a SubQ model: the shared ones and the adapter limits. Upstream
/// <c>subquadraticDecisionModelLimits</c> spread into <c>capabilities.decision</c>.
/// </summary>
public sealed class SubquadraticDecisionCapabilities : DecisionCapabilities
{
    /// <summary>Upstream <c>supportedQuestionTypes</c>.</summary>
    public IReadOnlyList<string> SupportedQuestionTypes { get; init; } = [];

    /// <summary>Upstream <c>maxQuestions</c>.</summary>
    public int MaxQuestions { get; init; }

    /// <summary>Upstream <c>minChoiceOptions</c>.</summary>
    public int MinChoiceOptions { get; init; }

    /// <summary>Upstream <c>maxChoiceOptions</c>.</summary>
    public int MaxChoiceOptions { get; init; }

    /// <summary>Upstream <c>minScoreLevels</c>.</summary>
    public int MinScoreLevels { get; init; }

    /// <summary>Upstream <c>maxScoreLevels</c>.</summary>
    public int MaxScoreLevels { get; init; }
}

/// <summary>Known SubQ model ids, the adapter limits, the request defaults and the capability catalog. Upstream <c>subquadratic-model-catalog.ts</c>.</summary>
public static class SubquadraticModelCatalog
{
    /// <summary>Known language model ids. Other ids are passed through unchanged. Upstream <c>languageModelIds</c>.</summary>
    public static readonly IReadOnlyList<string> LanguageModelIds =
    [
        SubquadraticChatModelId.Savant14,
        SubquadraticChatModelId.SavantLatest,
    ];

    /// <summary>Known decision model ids. Other ids are passed through unchanged. Upstream <c>decisionModelIds</c>.</summary>
    public static readonly IReadOnlyList<string> DecisionModelIds =
    [
        SubquadraticDecisionModelId.Snap12,
        SubquadraticDecisionModelId.SnapLatest,
    ];

    /// <summary>Whether SubQ chat completions accept structured outputs. Upstream <c>subquadraticRequestDefaults.language.supportsStructuredOutputs</c>.</summary>
    public const bool SupportsStructuredOutputs = true;

    /// <summary>
    /// SubQ runs <c>minimal</c>, <c>medium</c> and <c>xhigh</c> as <c>low</c>, <c>high</c> and <c>max</c>, and rejects <c>none</c>
    /// because reasoning cannot be disabled. Upstream <c>subquadraticRequestDefaults.language.reasoningEffortMap</c>.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> ReasoningEffortMap = new Dictionary<
        string,
        string
    >(StringComparer.Ordinal)
    {
        ["minimal"] = "low",
        ["low"] = "low",
        ["medium"] = "high",
        ["high"] = "high",
        ["xhigh"] = "max",
        ["max"] = "max",
    };

    /// <summary>Question types SubQ Decisions supports. Upstream <c>subquadraticDecisionModelLimits.supportedQuestionTypes</c>.</summary>
    public static readonly IReadOnlyList<string> DecisionSupportedQuestionTypes =
    [
        "choice",
        "score",
        "boolean",
    ];

    /// <summary>Most questions per request. Upstream <c>subquadraticDecisionModelLimits.maxQuestions</c>.</summary>
    public const int DecisionMaxQuestions = 128;

    /// <summary>Fewest options of a choice question. Upstream <c>subquadraticDecisionModelLimits.minChoiceOptions</c>.</summary>
    public const int DecisionMinChoiceOptions = 2;

    /// <summary>Most options of a choice question. Upstream <c>subquadraticDecisionModelLimits.maxChoiceOptions</c>.</summary>
    public const int DecisionMaxChoiceOptions = 255;

    /// <summary>Fewest levels of a score question. Upstream <c>subquadraticDecisionModelLimits.minScoreLevels</c>.</summary>
    public const int DecisionMinScoreLevels = 2;

    /// <summary>Most levels of a score question. Upstream <c>subquadraticDecisionModelLimits.maxScoreLevels</c>.</summary>
    public const int DecisionMaxScoreLevels = 10;

    /// <summary>Known options accepted under providerOptions. Upstream <c>subquadraticProviderOptions</c>.</summary>
    public static readonly ProviderOptionDefinitions ProviderOptions = new()
    {
        Language = new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["user"] = new(
                "A unique identifier representing your end-user, which can help providers to\nmonitor and detect abuse."
            ),
            ["reasoningEffort"] = new(
                "Reasoning effort sent as `reasoning_effort`, unchanged. SubQ accepts `low`, `high`, and `max`; `minimal`, `medium`, and `xhigh` run as `low`, `high`, and `max`. Reasoning cannot be disabled."
            ),
            ["textVerbosity"] = new(
                "Controls the verbosity of the generated text. Defaults to `medium`."
            ),
            ["strictJsonSchema"] = new(
                "Whether to use strict JSON schema validation.\nWhen true, the model uses constrained decoding to guarantee schema compliance.\nOnly used when a schema is provided."
            ),
        },
    };

    /// <summary>
    /// Entries of every known model id. Upstream <c>subquadraticModelCatalog</c>; renamed because C# does not allow a member named like its class.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries = BuildEntries();

    /// <summary>Returns the catalog entry of a language model. Upstream <c>getSubquadraticLanguageModelEntry</c>.</summary>
    public static ModelEntry<object> GetSubquadraticLanguageModelEntry(string modelId)
    {
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Language = new SubquadraticLanguageCapabilities
                {
                    Inputs = new LanguageInputCapabilities
                    {
                        Image = ModelCapability.Supported,
                        Audio = ModelCapability.Unsupported,
                    },
                    ObjectGeneration = ModelCapability.Supported,
                    Tools = new LanguageToolCapabilities
                    {
                        Usage = ModelCapability.Supported,
                        Streaming = ModelCapability.Supported,
                    },
                    Reasoning = new LanguageReasoningCapabilities
                    {
                        Support = ModelCapability.Supported,
                        Efforts = ["low", "high", "max"],
                    },
                    Sampling = new LanguageSamplingCapabilities
                    {
                        Temperature = ModelCapability.When("Only 1; other values are omitted."),
                        TopP = ModelCapability.Supported,
                        Logprobs = ModelCapability.Unsupported,
                    },
                    StructuredOutput = new() { JsonSchema = true },
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["user"] = ModelCapability.Supported,
                    ["reasoningEffort"] = ModelCapability.When("`none` and `null` are rejected."),
                    ["textVerbosity"] = ModelCapability.Supported,
                    ["strictJsonSchema"] = ModelCapability.Supported,
                },
            },
        };
    }

    /// <summary>Returns the catalog entry of a decision model. Upstream <c>getSubquadraticDecisionModelEntry</c>.</summary>
    public static ModelEntry<object> GetSubquadraticDecisionModelEntry(string modelId)
    {
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Decision = new SubquadraticDecisionCapabilities
                {
                    SupportedQuestionTypes = DecisionSupportedQuestionTypes,
                    MaxQuestions = DecisionMaxQuestions,
                    MinChoiceOptions = DecisionMinChoiceOptions,
                    MaxChoiceOptions = DecisionMaxChoiceOptions,
                    MinScoreLevels = DecisionMinScoreLevels,
                    MaxScoreLevels = DecisionMaxScoreLevels,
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
    }

    private static Dictionary<string, ModelEntry<object>> BuildEntries()
    {
        var entries = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal);
        foreach (var id in LanguageModelIds)
        {
            entries[id] = GetSubquadraticLanguageModelEntry(id);
        }

        foreach (var id in DecisionModelIds)
        {
            entries[id] = GetSubquadraticDecisionModelEntry(id);
        }

        return entries;
    }
}
