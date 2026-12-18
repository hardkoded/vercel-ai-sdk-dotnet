// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Perplexity;

/// <summary>Known options accepted under <c>providerOptions.perplexity</c>. Upstream <c>perplexityProviderOptions</c>.</summary>
public static class PerplexityProviderOptions
{
    /// <summary>Language options (upstream <c>perplexityProviderOptions.language</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["instructions"] = new("Top-level Agent API instructions."),
            ["tools"] = new("Native Agent API tools."),
            ["models"] = new("Fallback models for Agent API routing."),
            ["max_steps"] = new("Maximum number of agentic steps."),
            ["max_tool_calls"] = new("Maximum number of native tool calls."),
            ["previous_response_id"] = new("Continue an earlier Agent API response."),
            ["store"] = new("Allow later retrieval of the response."),
            ["language_preference"] = new("Preferred response language."),
            ["reasoning"] = new("Agent API reasoning configuration."),
            ["skills"] = new("Agent API skill configuration."),
        };

    /// <summary>Embedding options (upstream <c>perplexityProviderOptions.embedding</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Embedding =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["dimensions"] = new("Output dimensions through Matryoshka truncation."),
            ["encodingFormat"] = new("Quantized embedding encoding format."),
        };

    /// <summary>Decision options (upstream <c>perplexityProviderOptions.decision</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Decision =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["mode"] = new("Ground decisions in web search results."),
            ["maxStaleness"] = new("Maximum fetched-page age in seconds."),
        };
}

/// <summary>Sampling capabilities of a Perplexity language model. Upstream <c>LanguageCapabilities.sampling</c>, which also declares the options the Agent API does not take.</summary>
public sealed class PerplexityLanguageSamplingCapabilities : LanguageSamplingCapabilities
{
    /// <summary>Upstream <c>topK</c>.</summary>
    public ModelCapability TopK { get; init; } = ModelCapability.Unsupported;

    /// <summary>Upstream <c>frequencyPenalty</c>.</summary>
    public ModelCapability FrequencyPenalty { get; init; } = ModelCapability.Unsupported;

    /// <summary>Upstream <c>presencePenalty</c>.</summary>
    public ModelCapability PresencePenalty { get; init; } = ModelCapability.Unsupported;

    /// <summary>Upstream <c>stopSequences</c>.</summary>
    public ModelCapability StopSequences { get; init; } = ModelCapability.Unsupported;

    /// <summary>Upstream <c>seed</c>.</summary>
    public ModelCapability Seed { get; init; } = ModelCapability.Unsupported;
}

/// <summary>Embedding capabilities of a Perplexity model. Upstream <c>EmbeddingCapabilities</c> of <c>perplexity-model-catalog.ts</c>.</summary>
public sealed class PerplexityEmbeddingCapabilities : EmbeddingCapabilities
{
    /// <summary>Upstream <c>minimumDimensions</c>.</summary>
    public int MinimumDimensions { get; init; }

    /// <summary>Upstream <c>encodingFormats</c>.</summary>
    public IReadOnlyList<string> EncodingFormats { get; init; } = [];

    /// <summary>Upstream <c>maxEmbeddingsPerCall</c>.</summary>
    public int MaxEmbeddingsPerCall { get; init; }

    /// <summary>Upstream <c>supportsParallelCalls</c>.</summary>
    public bool SupportsParallelCalls { get; init; }
}

/// <summary>Decision capabilities of a Perplexity model. Upstream <c>DecisionCapabilities</c> of <c>perplexity-model-catalog.ts</c>.</summary>
public sealed class PerplexityDecisionCapabilities : DecisionCapabilities
{
    /// <summary>Upstream <c>supportedQuestionTypes</c>.</summary>
    public IReadOnlyList<string> SupportedQuestionTypes { get; init; } = [];

    /// <summary>Upstream <c>maxQuestions</c>.</summary>
    public int MaxQuestions { get; init; }

    /// <summary>Upstream <c>maxChoiceOptions</c>.</summary>
    public int MaxChoiceOptions { get; init; }

    /// <summary>Upstream <c>maxScoreLevels</c>.</summary>
    public int MaxScoreLevels { get; init; }

    /// <summary>Upstream <c>maxImages</c>.</summary>
    public int MaxImages { get; init; }

    /// <summary>Upstream <c>supportedMediaTypes</c>.</summary>
    public IReadOnlyList<string> SupportedMediaTypes { get; init; } = [];
}

/// <summary>Maps to the language <c>requestConfig</c> of a Perplexity model entry. Exactly one of <see cref="Preset"/> and <see cref="Model"/> is set (upstream <c>selection</c>).</summary>
internal sealed class PerplexityLanguageRequestConfig
{
    /// <summary>Upstream <c>selection.preset</c>: the Agent API preset sent as <c>preset</c>.</summary>
    public string? Preset { get; init; }

    /// <summary>Upstream <c>selection.model</c>: the model id sent as a direct model selection.</summary>
    public string? Model { get; init; }

    /// <summary>Upstream <c>strictJsonSchema</c>.</summary>
    public bool StrictJsonSchema { get; init; }
}

/// <summary>Maps to the embedding <c>requestConfig</c> of a Perplexity model entry.</summary>
internal sealed class PerplexityEmbeddingRequestConfig
{
    /// <summary>Upstream <c>encodingFormat</c>.</summary>
    public string EncodingFormat { get; init; } = "base64_int8";
}

/// <summary>Maps to <c>requestConfig</c> of a Perplexity model entry.</summary>
internal sealed class PerplexityRequestConfig
{
    /// <summary>Upstream <c>requestConfig.language</c>.</summary>
    public PerplexityLanguageRequestConfig? Language { get; init; }

    /// <summary>Upstream <c>requestConfig.embedding</c>.</summary>
    public PerplexityEmbeddingRequestConfig? Embedding { get; init; }
}

/// <summary>Perplexity model catalog. Upstream <c>perplexity-model-catalog.ts</c>.</summary>
internal static class PerplexityModelCatalog
{
    /// <summary>Maps to <c>perplexityEmbeddingModelLimits.maxEmbeddingsPerCall</c>. These adapter limits apply to custom IDs as well as catalog models.</summary>
    internal const int MaxEmbeddingsPerCall = 512;

    /// <summary>Maps to <c>perplexityEmbeddingModelLimits.supportsParallelCalls</c>.</summary>
    internal const bool SupportsParallelCalls = true;

    // Maps to languageModelDefinitions: model id and the Agent API preset it selects (null: a direct model selection).
    // A row that is not documented stays out of the catalog; upstream lists only `perplexity/sonar` that way.
    private static readonly (
        string ModelId,
        bool Documented,
        string? Preset
    )[] s_languageModelDefinitions =
    [
        ("fast", true, "fast"),
        ("low", true, "low"),
        ("medium", true, "medium"),
        ("high", true, "high"),
        ("xhigh", true, "xhigh"),
        ("perplexity/sonar", false, null),
    ];

    // Maps to perplexityEmbeddingModelEntries: id and default dimensions.
    private static readonly (string ModelId, int DefaultDimensions)[] s_embeddingModelDefinitions =
    [
        ("pplx-embed-v1-0.6b", 1024),
        ("pplx-embed-v1-4b", 2560),
    ];

    // Maps to perplexityDecisionModelEntries.
    private static readonly string[] s_decisionModelIds =
    [
        "pplx-decider-v1.3",
        "pplx-decider-flash-v1.3",
        "pplx-decider-v1.2",
        "pplx-decider-flash-v1.2",
        "pplx-decider-latest",
        "pplx-decider-flash-latest",
        "perplexity/pplx-decider-latest",
        "perplexity/pplx-decider-flash-latest",
        "pplx-decider-v1.1-27b",
        "pplx-decider-v1-27b",
    ];

    private static readonly PerplexityEmbeddingRequestConfig s_embeddingRequestConfig = new();

    /// <summary>Entries of every listed model id. Upstream <c>perplexityModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<
        string,
        ModelEntry<PerplexityRequestConfig>
    > Entries = CreateEntries();

    /// <summary>Returns the entry of a language model. Every id that is not listed uses an undocumented row. Upstream <c>getPerplexityLanguageModelEntry</c>.</summary>
    internal static ModelEntry<PerplexityRequestConfig> GetPerplexityLanguageModelEntry(
        string modelId
    )
    {
        foreach (var row in s_languageModelDefinitions)
        {
            if (string.Equals(row.ModelId, modelId, StringComparison.Ordinal))
            {
                return CreateLanguageModelEntry(modelId, row.Documented, row.Preset);
            }
        }

        return CreateLanguageModelEntry(modelId, false, null);
    }

    /// <summary>Returns the entry of an embedding model. An unlisted id does not invent a default dimension or gain new validation. Upstream <c>getPerplexityEmbeddingModelEntry</c>.</summary>
    internal static ModelEntry<PerplexityRequestConfig> GetPerplexityEmbeddingModelEntry(
        string modelId
    )
    {
        foreach (var row in s_embeddingModelDefinitions)
        {
            if (string.Equals(row.ModelId, modelId, StringComparison.Ordinal))
            {
                return CreateEmbeddingModelEntry(row.DefaultDimensions);
            }
        }

        return new ModelEntry<PerplexityRequestConfig>
        {
            ProviderOptions = new ModelProviderOptions
            {
                Embedding = DeclareProviderOptions(
                    PerplexityProviderOptions.Embedding,
                    ModelCapability.Unknown,
                    null
                ),
            },
            RequestConfig = new PerplexityRequestConfig { Embedding = s_embeddingRequestConfig },
        };
    }

    /// <summary>Returns the entry of a decision model. An unlisted id resolves to an entry with unknown support. Upstream <c>getPerplexityDecisionModelEntry</c>.</summary>
    internal static ModelEntry<PerplexityRequestConfig> GetPerplexityDecisionModelEntry(
        string modelId
    ) =>
        CreateDecisionModelEntry(
            Array.Exists(s_decisionModelIds, id =>
                string.Equals(id, modelId, StringComparison.Ordinal)
            )
        );

    private static Dictionary<string, ModelEntry<PerplexityRequestConfig>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<PerplexityRequestConfig>>(
            StringComparer.Ordinal
        );
        foreach (var row in s_languageModelDefinitions)
        {
            if (row.Documented)
            {
                entries[row.ModelId] = CreateLanguageModelEntry(row.ModelId, true, row.Preset);
            }
        }

        foreach (var row in s_embeddingModelDefinitions)
        {
            entries[row.ModelId] = CreateEmbeddingModelEntry(row.DefaultDimensions);
        }

        foreach (var id in s_decisionModelIds)
        {
            entries[id] = CreateDecisionModelEntry(true);
        }

        return entries;
    }

    /// <summary>Maps a matrix row to its entry. The model ID is only forwarded as the <c>model</c> of a direct model selection; nothing here inspects it.</summary>
    private static ModelEntry<PerplexityRequestConfig> CreateLanguageModelEntry(
        string modelId,
        bool documented,
        string? preset
    )
    {
        var support = documented ? ModelCapability.Supported : ModelCapability.Unknown;
        var reasoning = documented
            ? ModelCapability.When("Availability and effort levels depend on the routed model.")
            : ModelCapability.Unknown;
        return new ModelEntry<PerplexityRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Language = new LanguageCapabilities
                {
                    Inputs = new LanguageInputCapabilities
                    {
                        Image = support,
                        Audio = ModelCapability.Unsupported,
                    },
                    ObjectGeneration = support,
                    Tools = new LanguageToolCapabilities { Usage = support, Streaming = support },
                    Reasoning = new LanguageReasoningCapabilities { Support = reasoning },
                    Sampling = new PerplexityLanguageSamplingCapabilities
                    {
                        Temperature = ModelCapability.Unknown,
                        TopP = ModelCapability.Unknown,
                        Logprobs = ModelCapability.Unsupported,
                    },
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = DeclareProviderOptions(
                    PerplexityProviderOptions.Language,
                    support,
                    new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                    {
                        ["reasoning"] = reasoning,
                    }
                ),
            },
            RequestConfig = new PerplexityRequestConfig
            {
                Language = new PerplexityLanguageRequestConfig
                {
                    Preset = preset,
                    Model = preset is null ? modelId : null,
                    StrictJsonSchema = true,
                },
            },
        };
    }

    private static ModelEntry<PerplexityRequestConfig> CreateEmbeddingModelEntry(
        int defaultDimensions
    ) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Embedding = new PerplexityEmbeddingCapabilities
                {
                    DefaultDimensions = defaultDimensions,
                    CustomDimensions = ModelCapability.Supported,
                    MinimumDimensions = 128,
                    EncodingFormats = ["base64_int8", "base64_binary"],
                    MaxEmbeddingsPerCall = MaxEmbeddingsPerCall,
                    SupportsParallelCalls = SupportsParallelCalls,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Embedding = DeclareProviderOptions(
                    PerplexityProviderOptions.Embedding,
                    ModelCapability.Supported,
                    null
                ),
            },
            RequestConfig = new PerplexityRequestConfig { Embedding = s_embeddingRequestConfig },
        };

    private static ModelEntry<PerplexityRequestConfig> CreateDecisionModelEntry(bool declared)
    {
        var support = declared ? ModelCapability.Supported : ModelCapability.Unknown;
        return new ModelEntry<PerplexityRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Decision = new PerplexityDecisionCapabilities
                {
                    QuestionTypes = new DecisionQuestionTypeCapabilities
                    {
                        Boolean = support,
                        Choice = support,
                        Score = support,
                        Box = ModelCapability.Unsupported,
                    },
                    Inputs = new DecisionInputCapabilities { Image = support },
                    Reasoning = ModelCapability.Unsupported,
                    MaxOutputTokens = ModelCapability.Unsupported,
                    SupportedQuestionTypes = ["choice", "score", "boolean"],
                    MaxQuestions = 128,
                    MaxChoiceOptions = 255,
                    MaxScoreLevels = 10,
                    MaxImages = 8,
                    SupportedMediaTypes = ["image/png", "image/jpeg", "image/webp"],
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Decision = DeclareProviderOptions(
                    PerplexityProviderOptions.Decision,
                    support,
                    null
                ),
            },
        };
    }

    private static Dictionary<string, ModelCapability> DeclareProviderOptions(
        IReadOnlyDictionary<string, ProviderOptionDefinition> definitions,
        ModelCapability support,
        IReadOnlyDictionary<string, ModelCapability>? exceptions
    ) =>
        definitions.Keys.ToDictionary(
            option => option,
            option =>
                exceptions is not null && exceptions.TryGetValue(option, out var exception)
                    ? exception
                    : support,
            StringComparer.Ordinal
        );
}
