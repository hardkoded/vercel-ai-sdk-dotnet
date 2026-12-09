// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Cohere;

/// <summary>Known options accepted under <c>providerOptions.cohere</c>. Upstream <c>cohereProviderOptions</c>.</summary>
public static class CohereProviderOptions
{
    /// <summary>Language options (upstream <c>cohereProviderOptions.language</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["thinking"] = new("Enable or disable reasoning and set its token budget."),
            ["safetyMode"] = new("Safety instruction that is inserted into the prompt."),
            ["citationOptions"] = new("How citations are generated for documents."),
            ["strictTools"] = new("Force tool calls to follow the tool definitions strictly."),
            ["logprobs"] = new("Return the log probabilities of the generated tokens."),
            ["priority"] = new("Request processing priority."),
        };

    /// <summary>Embedding options (upstream <c>cohereProviderOptions.embedding</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Embedding =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["embeddingType"] = new("Embedding format returned by the API."),
            ["inputType"] = new("Intended use of the input embeddings."),
            ["truncate"] = new("How to truncate inputs exceeding the token limit."),
            ["outputDimension"] = new("Output embedding dimensions."),
            ["content"] = new("Per-value image content for image and mixed inputs."),
        };

    /// <summary>Reranking options (upstream <c>cohereProviderOptions.reranking</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Reranking =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["maxTokensPerDoc"] = new("Token limit for each document."),
            ["priority"] = new("Request processing priority."),
            ["relevantSpans"] = new("Return the most relevant spans of each document."),
        };

    /// <summary>Transcription options (upstream <c>cohereProviderOptions.transcription</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Transcription =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["language"] = new("Input audio language in ISO-639-1 format, or 'auto' to detect it."),
            ["temperature"] = new("Sampling temperature, between zero and one."),
            ["transcriptMode"] = new("Verbatim transcript, or a clean one without disfluencies."),
        };
}

/// <summary>Reranking capabilities of a Cohere model. Upstream <c>RerankingCapabilities</c> of <c>cohere-model-catalog.ts</c>.</summary>
public sealed class CohereRerankingCapabilities : RerankingCapabilities
{
    /// <summary>Upstream <c>relevantSpans</c>: returns the spans of each document that are most relevant to the query.</summary>
    public ModelCapability RelevantSpans { get; init; } = ModelCapability.Unknown;
}

/// <summary>The reasoning capabilities of a Cohere model: the shared <see cref="LanguageReasoningCapabilities"/> plus the token budget.</summary>
public sealed class CohereReasoningCapabilities : LanguageReasoningCapabilities
{
    /// <summary>Upstream <c>reasoning.maxBudget</c>.</summary>
    public int MaxBudget { get; init; }
}

/// <summary>Embedding capabilities of a Cohere model. Upstream <c>EmbeddingCapabilities</c> of <c>cohere-model-catalog.ts</c>.</summary>
public sealed class CohereEmbeddingCapabilities : EmbeddingCapabilities
{
    /// <summary>Upstream <c>dimensions</c>: the output dimensions the model accepts.</summary>
    public IReadOnlyList<int> Dimensions { get; init; } = [];

    /// <summary>Upstream <c>embeddingTypes</c>: the embedding formats the model returns.</summary>
    public IReadOnlyList<string> EmbeddingTypes { get; init; } = [];

    /// <summary>Upstream <c>imageInput</c>: embeds images that are passed with the <c>content</c> provider option.</summary>
    public ModelCapability ImageInput { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>maxEmbeddingsPerCall</c>.</summary>
    public int MaxEmbeddingsPerCall { get; init; }

    /// <summary>Upstream <c>supportsParallelCalls</c>.</summary>
    public bool SupportsParallelCalls { get; init; }
}

/// <summary>Transcription capabilities of a Cohere model. Upstream <c>TranscriptionCapabilities</c> of <c>cohere-model-catalog.ts</c>.</summary>
public sealed class CohereTranscriptionCapabilities : TranscriptionCapabilities
{
    /// <summary>Upstream <c>languageDetection</c>: detects the spoken language when <c>language</c> is <c>auto</c>.</summary>
    public ModelCapability LanguageDetection { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>wordTimestamps</c>.</summary>
    public ModelCapability WordTimestamps { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>cleanTranscripts</c>: removes disfluencies when <c>transcriptMode</c> is <c>clean</c>.</summary>
    public ModelCapability CleanTranscripts { get; init; } = ModelCapability.Unknown;
}

/// <summary>Maps to the transcription <c>requestConfig</c> of a Cohere model entry. Upstream <c>TranscriptionRequestConfig</c>.</summary>
internal sealed class CohereTranscriptionRequestConfig
{
    /// <summary>
    /// Upstream <c>language</c>. Sent when the <c>language</c> provider option is omitted. The API requires a language for
    /// every request, so a model without a default needs the option.
    /// </summary>
    public string? Language { get; init; }

    /// <summary>
    /// Upstream <c>responseFormat</c>. Sent with every request. Without it, the format is only requested when a call asks
    /// for word timestamps.
    /// </summary>
    public string? ResponseFormat { get; init; }
}

/// <summary>Maps to the language <c>requestConfig</c> of a Cohere model entry.</summary>
internal sealed class CohereLanguageRequestConfig
{
    /// <summary>Upstream <c>thinkingType</c>.</summary>
    public string ThinkingType { get; init; } = "enabled";

    /// <summary>Upstream <c>reasoningMaxOutputTokens</c>.</summary>
    public int ReasoningMaxOutputTokens { get; init; }
}

/// <summary>Maps to the embedding <c>requestConfig</c> of a Cohere model entry.</summary>
internal sealed class CohereEmbeddingRequestConfig
{
    /// <summary>Upstream <c>embeddingType</c>.</summary>
    public string EmbeddingType { get; init; } = "float";

    /// <summary>Upstream <c>inputType</c>.</summary>
    public string InputType { get; init; } = "search_query";
}

/// <summary>Maps to <c>requestConfig</c> of a Cohere model entry.</summary>
internal sealed class CohereRequestConfig
{
    /// <summary>Upstream <c>requestConfig.language</c>.</summary>
    public CohereLanguageRequestConfig? Language { get; init; }

    /// <summary>Upstream <c>requestConfig.embedding</c>.</summary>
    public CohereEmbeddingRequestConfig? Embedding { get; init; }

    /// <summary>Upstream <c>requestConfig.transcription</c>.</summary>
    public CohereTranscriptionRequestConfig? Transcription { get; init; }
}

/// <summary>What a Cohere language model does with function tools. Upstream <c>functionTools</c> cell.</summary>
internal enum FunctionTools
{
    /// <summary>Upstream <c>'unknown'</c>.</summary>
    Unknown,

    /// <summary>Upstream <c>false</c>.</summary>
    None,

    /// <summary>Upstream <c>['streaming']</c>.</summary>
    Streaming,
}

/// <summary>Cohere model catalog. Upstream <c>cohere-model-catalog.ts</c>.</summary>
internal static class CohereModelCatalog
{
    /// <summary>Maps to <c>cohereEmbeddingModelLimits</c>: SDK limits that apply to custom model IDs too.</summary>
    internal const int MaxEmbeddingsPerCall = 96;

    /// <summary>Maps to <c>cohereEmbeddingModelLimits</c>.</summary>
    internal const bool SupportsParallelCalls = true;

    // Language model matrix. Upstream languageModelDefinitions: id, image, objectGeneration, function tools, reasoning,
    // safetyModes, citations, strictTools, logprobs.
    private static readonly ModelCapability s_withoutSafetyModeOff = ModelCapability.When(
        "'OFF' is not supported."
    );

    private static readonly (
        string ModelId,
        ModelCapability Image,
        ModelCapability ObjectGeneration,
        FunctionTools Tools,
        ModelCapability Reasoning,
        ModelCapability SafetyModes,
        ModelCapability Citations,
        ModelCapability StrictTools,
        ModelCapability Logprobs
    )[] s_languageModelDefinitions =
    [
        (
            "command-a-plus-05-2026",
            ModelCapability.Supported,
            ModelCapability.Supported,
            FunctionTools.Streaming,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Supported
        ),
        (
            "command-a-03-2025",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming,
            ModelCapability.Unsupported,
            s_withoutSafetyModeOff,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Unsupported
        ),
        (
            "command-a-reasoning-08-2025",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming,
            ModelCapability.Supported,
            s_withoutSafetyModeOff,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Unsupported
        ),
        (
            "command-a-vision-07-2025",
            ModelCapability.Supported,
            ModelCapability.Supported,
            FunctionTools.None,
            ModelCapability.Unsupported,
            s_withoutSafetyModeOff,
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            ModelCapability.Supported
        ),
        (
            "command-a-translate-08-2025",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming,
            ModelCapability.Unsupported,
            s_withoutSafetyModeOff,
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            ModelCapability.Unsupported
        ),
        (
            "command-r7b-12-2024",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming,
            ModelCapability.Unsupported,
            s_withoutSafetyModeOff,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Supported
        ),
        (
            "command-r7b-arabic-02-2025",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming,
            ModelCapability.Unsupported,
            s_withoutSafetyModeOff,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Supported
        ),
        (
            "command-r-plus-08-2024",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming,
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Supported
        ),
        (
            "command-r-08-2024",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming,
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Supported
        ),
        (
            "command-nightly",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming,
            ModelCapability.Unsupported,
            s_withoutSafetyModeOff,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Unsupported
        ),
        (
            "north-mini-code-1.0",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.Streaming,
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            ModelCapability.Supported
        ),
        (
            "north-small-translate-1.0",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.None,
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            ModelCapability.Supported
        ),
        (
            "c4ai-aya-expanse-32b",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.None,
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            ModelCapability.Unsupported
        ),
        (
            "c4ai-aya-vision-32b",
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            FunctionTools.None,
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            ModelCapability.Supported
        ),
        (
            "tiny-aya-global",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.Unknown,
            ModelCapability.Unsupported,
            s_withoutSafetyModeOff,
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            ModelCapability.Supported
        ),
        (
            "tiny-aya-earth",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.Unknown,
            ModelCapability.Unsupported,
            s_withoutSafetyModeOff,
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            ModelCapability.Supported
        ),
        (
            "tiny-aya-fire",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.Unknown,
            ModelCapability.Unsupported,
            s_withoutSafetyModeOff,
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            ModelCapability.Supported
        ),
        (
            "tiny-aya-water",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.Unknown,
            ModelCapability.Unsupported,
            s_withoutSafetyModeOff,
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            ModelCapability.Supported
        ),
    ];

    // Upstream singleImageWithoutText: the Embed v3.0 restriction on image input.
    private static readonly ModelCapability s_singleImageWithoutText = ModelCapability.When(
        "One image per call, without text, and with inputType: 'image'."
    );

    // Embedding model matrix. Upstream embeddingModelDefinitions: id, default dimensions, dimensions, embedding types.
    private static readonly (
        string ModelId,
        int DefaultDimensions,
        int[] Dimensions,
        string[] EmbeddingTypes,
        ModelCapability Images
    )[] s_embeddingModelDefinitions =
    [
        (
            "embed-v5.0-pro",
            2048,
            [256, 512, 768, 1024, 1536, 2048],
            ["float", "int8", "uint8", "binary", "ubinary"],
            ModelCapability.Supported
        ),
        (
            "embed-v5.0-fast",
            2048,
            [256, 512, 768, 1024, 1536, 2048],
            ["float", "int8", "uint8", "binary", "ubinary"],
            ModelCapability.Supported
        ),
        (
            "embed-v4.0",
            1536,
            [256, 512, 1024, 1536],
            ["float", "int8", "uint8", "binary", "ubinary"],
            ModelCapability.Supported
        ),
        (
            "embed-english-v3.0",
            1024,
            [1024],
            ["float", "int8", "uint8", "binary", "ubinary"],
            s_singleImageWithoutText
        ),
        (
            "embed-multilingual-v3.0",
            1024,
            [1024],
            ["float", "int8", "uint8", "binary", "ubinary"],
            s_singleImageWithoutText
        ),
        (
            "embed-english-light-v3.0",
            384,
            [384],
            ["float", "int8", "uint8", "binary", "ubinary"],
            s_singleImageWithoutText
        ),
        (
            "embed-multilingual-light-v3.0",
            384,
            [384],
            ["float", "int8", "uint8", "binary", "ubinary"],
            s_singleImageWithoutText
        ),
    ];

    // Maps to cohereRerankingModelEntries.
    private static readonly (
        string ModelId,
        ModelCapability RelevantSpans
    )[] s_rerankingModelDefinitions =
    [
        ("rerank-v5.0-pro", ModelCapability.Supported),
        ("rerank-v5.0-fast", ModelCapability.Supported),
        ("rerank-v4.0-pro", ModelCapability.Unsupported),
        ("rerank-v4.0-fast", ModelCapability.Unsupported),
        ("rerank-v3.5", ModelCapability.Unsupported),
        ("rerank-english-v3.0", ModelCapability.Unsupported),
        ("rerank-multilingual-v3.0", ModelCapability.Unsupported),
    ];

    // Transcription model matrix: model IDs by capability. Upstream transcriptionModelDefinitions. To add a model, add a
    // row and fill in every column. Nothing is derived from the model ID.
    private static readonly (
        string ModelId,
        ModelCapability LanguageDetection,
        ModelCapability VerboseJson,
        ModelCapability CleanTranscripts
    )[] s_transcriptionModelDefinitions =
    [
        (
            "cohere-transcribe-2.0",
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Supported
        ),
        (
            "cohere-transcribe-2.0-nano",
            ModelCapability.Supported,
            ModelCapability.Supported,
            ModelCapability.Supported
        ),
        (
            "cohere-transcribe-03-2026",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            ModelCapability.Unsupported
        ),
        (
            "cohere-transcribe-arabic-07-2026",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            ModelCapability.Unsupported
        ),
    ];

    private static readonly CohereEmbeddingRequestConfig s_embeddingRequestConfig = new();

    /// <summary>Entries of every listed model id. Upstream <c>cohereModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<CohereRequestConfig>> Entries =
        CreateEntries();

    /// <summary>Returns the entry of a language model. An unlisted id resolves to an entry with unknown support. Upstream <c>getCohereLanguageModelEntry</c>.</summary>
    internal static ModelEntry<CohereRequestConfig> GetCohereLanguageModelEntry(string modelId)
    {
        foreach (var row in s_languageModelDefinitions)
        {
            if (string.Equals(row.ModelId, modelId, StringComparison.Ordinal))
            {
                return CreateLanguageModelEntry(
                    row.Image,
                    row.ObjectGeneration,
                    row.Tools,
                    row.Reasoning,
                    row.SafetyModes,
                    row.Citations,
                    row.StrictTools,
                    row.Logprobs,
                    ModelCapability.Supported
                );
            }
        }

        return CreateLanguageModelEntry(
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown,
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            ModelCapability.Unknown
        );
    }

    /// <summary>Returns the entry of an embedding model. An unlisted id does not invent a default dimension. Upstream <c>getCohereEmbeddingModelEntry</c>.</summary>
    internal static ModelEntry<CohereRequestConfig> GetCohereEmbeddingModelEntry(string modelId)
    {
        foreach (var row in s_embeddingModelDefinitions)
        {
            if (string.Equals(row.ModelId, modelId, StringComparison.Ordinal))
            {
                return CreateEmbeddingModelEntry(
                    row.DefaultDimensions,
                    row.Dimensions,
                    row.EmbeddingTypes,
                    row.Images
                );
            }
        }

        return new ModelEntry<CohereRequestConfig>
        {
            ProviderOptions = new ModelProviderOptions
            {
                Embedding = DeclareProviderOptions(
                    CohereProviderOptions.Embedding,
                    ModelCapability.Unknown,
                    null
                ),
            },
            RequestConfig = new CohereRequestConfig { Embedding = s_embeddingRequestConfig },
        };
    }

    /// <summary>Returns the entry of a reranking model. An unlisted id resolves to an entry with unknown support. Upstream <c>getCohereRerankingModelEntry</c>.</summary>
    internal static ModelEntry<CohereRequestConfig> GetCohereRerankingModelEntry(string modelId) =>
        Array.FindIndex(s_rerankingModelDefinitions, row =>
            string.Equals(row.ModelId, modelId, StringComparison.Ordinal)
        )
            is >= 0
                and var index
            ? CreateRerankingModelEntry(s_rerankingModelDefinitions[index].RelevantSpans, true)
            : CreateRerankingModelEntry(ModelCapability.Unknown, false);

    /// <summary>
    /// Returns the entry of a listed transcription model ID from its row. Every other model ID uses the row for unlisted
    /// IDs: it detects the language by default and only uses <c>verbose_json</c> when a call asks for word timestamps.
    /// Upstream <c>getCohereTranscriptionModelEntry</c>.
    /// </summary>
    internal static ModelEntry<CohereRequestConfig> GetCohereTranscriptionModelEntry(string modelId)
    {
        foreach (var row in s_transcriptionModelDefinitions)
        {
            if (string.Equals(row.ModelId, modelId, StringComparison.Ordinal))
            {
                return CreateTranscriptionModelEntry(
                    row.LanguageDetection,
                    row.VerboseJson,
                    row.CleanTranscripts,
                    ModelCapability.Supported
                );
            }
        }

        return CreateTranscriptionModelEntry(
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            ModelCapability.Unknown
        );
    }

    private static Dictionary<string, ModelEntry<CohereRequestConfig>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<CohereRequestConfig>>(
            StringComparer.Ordinal
        );
        foreach (var row in s_languageModelDefinitions)
        {
            entries[row.ModelId] = GetCohereLanguageModelEntry(row.ModelId);
        }

        foreach (var row in s_embeddingModelDefinitions)
        {
            entries[row.ModelId] = GetCohereEmbeddingModelEntry(row.ModelId);
        }

        foreach (var row in s_rerankingModelDefinitions)
        {
            entries[row.ModelId] = CreateRerankingModelEntry(row.RelevantSpans, true);
        }

        foreach (var row in s_transcriptionModelDefinitions)
        {
            entries[row.ModelId] = GetCohereTranscriptionModelEntry(row.ModelId);
        }

        return entries;
    }

    /// <summary>
    /// Maps a matrix row to its entry. Nothing here inspects the model ID. <paramref name="support"/> is what the entry
    /// reports for the provider options that the row does not decide: supported for a listed model ID, unknown for every
    /// other ID.
    /// </summary>
    private static ModelEntry<CohereRequestConfig> CreateLanguageModelEntry(
        ModelCapability image,
        ModelCapability objectGeneration,
        FunctionTools tools,
        ModelCapability reasoning,
        ModelCapability safetyModes,
        ModelCapability citations,
        ModelCapability strictTools,
        ModelCapability logprobs,
        ModelCapability support
    ) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Language = new LanguageCapabilities
                {
                    Inputs = new LanguageInputCapabilities
                    {
                        Image = image,
                        Audio = ModelCapability.Unsupported,
                    },
                    ObjectGeneration = objectGeneration,
                    Tools = new LanguageToolCapabilities
                    {
                        Usage = tools switch
                        {
                            FunctionTools.Unknown => ModelCapability.Unknown,
                            FunctionTools.None => ModelCapability.Unsupported,
                            _ => ModelCapability.Supported,
                        },
                        Streaming = tools switch
                        {
                            FunctionTools.Unknown => ModelCapability.Unknown,
                            FunctionTools.Streaming => ModelCapability.Supported,
                            _ => ModelCapability.Unsupported,
                        },
                    },
                    Reasoning = new CohereReasoningCapabilities
                    {
                        Support = reasoning,
                        MaxBudget = 32768,
                    },
                    Sampling = new LanguageSamplingCapabilities
                    {
                        Temperature = ModelCapability.Unknown,
                        TopP = ModelCapability.Unknown,
                        Logprobs = logprobs,
                    },
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["thinking"] = reasoning,
                    ["safetyMode"] = safetyModes,
                    ["citationOptions"] = citations,
                    ["strictTools"] = strictTools,
                    ["logprobs"] = logprobs,
                    ["priority"] = support,
                },
            },
            RequestConfig = new CohereRequestConfig
            {
                Language = new CohereLanguageRequestConfig
                {
                    ThinkingType = "enabled",
                    ReasoningMaxOutputTokens = 32768,
                },
            },
        };

    /// <summary>Maps a matrix row to its entry. Nothing here inspects the model ID.</summary>
    private static ModelEntry<CohereRequestConfig> CreateEmbeddingModelEntry(
        int defaultDimensions,
        int[] dimensions,
        string[] embeddingTypes,
        ModelCapability images
    )
    {
        var customDimensions = dimensions.Length > 1;
        return new ModelEntry<CohereRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Embedding = new CohereEmbeddingCapabilities
                {
                    DefaultDimensions = defaultDimensions,
                    CustomDimensions = ModelCapability.From(customDimensions),
                    Dimensions = dimensions,
                    EmbeddingTypes = embeddingTypes,
                    ImageInput = images,
                    MaxEmbeddingsPerCall = MaxEmbeddingsPerCall,
                    SupportsParallelCalls = SupportsParallelCalls,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Embedding = DeclareProviderOptions(
                    CohereProviderOptions.Embedding,
                    ModelCapability.Supported,
                    new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                    {
                        ["outputDimension"] = ModelCapability.From(customDimensions),
                        ["embeddingType"] =
                            embeddingTypes.Length == 1
                                ? ModelCapability.When("Only embeddingType: 'float' is supported.")
                                : ModelCapability.Supported,
                        ["content"] = images,
                    }
                ),
            },
            RequestConfig = new CohereRequestConfig { Embedding = s_embeddingRequestConfig },
        };
    }

    private static bool IsUnsupported(ModelCapability capability) =>
        !capability.IsSupported && !capability.IsUnknown && capability.Condition is null;

    /// <summary>
    /// Maps a matrix row to its entry. Nothing here inspects the model ID. <paramref name="support"/> is what the entry
    /// reports for everything the row does not decide: supported for a listed model ID, unknown for every other ID.
    /// </summary>
    private static ModelEntry<CohereRequestConfig> CreateTranscriptionModelEntry(
        ModelCapability languageDetection,
        ModelCapability verboseJson,
        ModelCapability cleanTranscripts,
        ModelCapability support
    )
    {
        var exceptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
        {
            ["transcriptMode"] = IsUnsupported(cleanTranscripts)
                ? ModelCapability.When("Only 'verbatim' is supported.")
                : cleanTranscripts,
        };
        if (IsUnsupported(languageDetection))
        {
            exceptions["language"] = ModelCapability.When(
                "Required: the model does not detect the language automatically."
            );
        }

        return new ModelEntry<CohereRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Transcription = new CohereTranscriptionCapabilities
                {
                    Transcription = support,
                    Streaming = ModelCapability.Unsupported,
                    Duration = verboseJson,
                    Segments = ModelCapability.Unsupported,
                    Language = verboseJson.IsSupported
                        ? ModelCapability.When(
                            "Returned when a language code is requested. A language detected with 'auto' is not reported."
                        )
                        : verboseJson,
                    LanguageDetection = languageDetection,
                    WordTimestamps = verboseJson,
                    CleanTranscripts = cleanTranscripts,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Transcription = DeclareProviderOptions(
                    CohereProviderOptions.Transcription,
                    support,
                    exceptions
                ),
            },
            RequestConfig = new CohereRequestConfig
            {
                // A language is always required. Only a model that is known not to detect it has no default.
                Transcription = new CohereTranscriptionRequestConfig
                {
                    Language = IsUnsupported(languageDetection) ? null : "auto",
                    ResponseFormat = verboseJson.IsSupported ? "verbose_json" : null,
                },
            },
        };
    }

    private static ModelEntry<CohereRequestConfig> CreateRerankingModelEntry(
        ModelCapability relevantSpans,
        bool declared
    )
    {
        var support = declared ? ModelCapability.Supported : ModelCapability.Unknown;
        return new ModelEntry<CohereRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Reranking = new CohereRerankingCapabilities
                {
                    Documents = new RerankingDocumentCapabilities
                    {
                        Text = support,
                        Object = declared
                            ? ModelCapability.When(
                                "Objects are converted to JSON strings with a compatibility warning."
                            )
                            : ModelCapability.Unknown,
                    },
                    TopN = support,
                    RelevantSpans = relevantSpans,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Reranking = DeclareProviderOptions(
                    CohereProviderOptions.Reranking,
                    support,
                    new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                    {
                        ["relevantSpans"] = relevantSpans,
                    }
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
