// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>Maps to <c>googleVertexProviderOptions</c>.</summary>
internal static class GoogleVertexProviderOptions
{
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        GoogleProviderOptions.Language;

    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image = Language
        .Where(pair => pair.Key != "responseModalities")
        .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);

    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Embedding =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["outputDimensionality"] = new("Reduced output dimensions."),
            ["taskType"] = new("Task for which embeddings are optimized."),
            ["title"] = new("Document title; requires RETRIEVAL_DOCUMENT."),
            ["autoTruncate"] = new("Truncate inputs exceeding the model context."),
            ["content"] = new("Per-value multimodal parts; embedContent models only."),
        };

    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Speech =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["speechMetadata"] = new("Directions for Gemini 3.8 speech."),
            ["turns"] = new("Structured transcript for Gemini 3.8 speech."),
            ["multiSpeakerVoiceConfig"] = new("Voice configuration for dialogue speakers."),
        };

    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Transcription =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["languageCodes"] = new("Language hints or automatic language detection."),
            ["enableAutomaticPunctuation"] = new(
                "Include punctuation in Cloud Speech transcripts."
            ),
            ["enableWordTimeOffsets"] = new("Include Cloud Speech word timestamps."),
            ["region"] = new("Cloud Speech region."),
            ["customVocabulary"] = new("Vocabulary hints for Gemini transcription."),
            ["wordTimestamp"] = new("Include Gemini word timestamps."),
            ["diarization"] = new("Enable Gemini speaker diarization."),
            ["mode"] = new("Verbatim or smart Gemini transcription formatting."),
            ["streaming"] = new("Live Gemini voice activity detection."),
        };

    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Video =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["pollIntervalMs"] = new("Polling interval."),
            ["pollTimeoutMs"] = new("Polling timeout."),
            ["personGeneration"] = new("Policy for generating people."),
            ["negativePrompt"] = new("Content to avoid."),
            ["generateAudio"] = new("Generate synchronized audio."),
            ["gcsOutputDirectory"] = new("Cloud Storage output directory."),
            ["referenceImages"] = new("Reference images for video generation."),
        };
}

/// <summary>Upstream <c>capabilities.embedding</c> of a Vertex AI entry.</summary>
internal sealed class GoogleVertexEmbeddingCapabilities : EmbeddingCapabilities
{
    public int MaxEmbeddingsPerCall { get; init; }

    public bool SupportsParallelCalls { get; init; }

    public bool Multimodal { get; init; }
}

/// <summary>Upstream <c>capabilities.image</c> of a Vertex AI entry. Null when undocumented.</summary>
internal sealed class GoogleVertexImageCapabilities : ImageCapabilities
{
    public bool? ImageGeneration { get; init; }

    public IReadOnlyList<string>? AspectRatios { get; init; }
}

/// <summary>Upstream <c>capabilities.speech</c> of a Vertex AI entry.</summary>
internal sealed class GoogleVertexSpeechCapabilities : SpeechCapabilities
{
    public bool MultiSpeaker { get; init; }
}

/// <summary>Upstream <c>capabilities.transcription</c> of a Vertex AI entry.</summary>
internal sealed class GoogleVertexTranscriptionCapabilities : TranscriptionCapabilities
{
    public string? WordTimestampDescription { get; init; }

    public string? LanguageDetectionDescription { get; init; }
}

/// <summary>Upstream <c>capabilities.language.tools</c> of an Anthropic entry on Vertex AI.</summary>
internal sealed class GoogleVertexAnthropicToolCapabilities : LanguageToolCapabilities
{
    public ModelCapability ComputerUse { get; init; } = ModelCapability.Unknown;
}

/// <summary>Upstream <c>capabilities.language</c> of a MaaS entry.</summary>
internal sealed class GoogleVertexMaasLanguageCapabilities : LanguageCapabilities
{
    public string Publisher { get; init; } = string.Empty;
}

/// <summary>
/// The builders that turn a row of a model matrix into a catalog entry, and the catalogs built from them. Nothing here
/// inspects the model id. Maps to <c>google-vertex-model-catalog.ts</c>.
/// </summary>
internal static class GoogleVertexModelCatalog
{
    private static readonly ModelCapability Yes = ModelCapability.Supported;
    private static readonly ModelCapability No = ModelCapability.Unsupported;
    private static readonly ModelCapability Unknown = ModelCapability.Unknown;

    /// <summary>
    /// Vertex AI restrictions on a Google language model. They hold for every model, so they are applied here instead of
    /// being a column. Maps to <c>vertexLanguageProviderOptionOverrides</c>.
    /// </summary>
    private static readonly IReadOnlyDictionary<
        string,
        ModelCapability
    > VertexLanguageProviderOptionOverrides = new Dictionary<string, ModelCapability>(
        StringComparer.Ordinal
    )
    {
        ["serviceTier"] = ModelCapability.Unsupported,
    };

    /// <summary>A model may expose more than one operation (for example Gemini image models). Maps to <c>googleVertexModelCatalog</c>.</summary>
    public static IReadOnlyDictionary<
        string,
        ModelEntry<VertexRequestConfig>
    > GoogleVertexModelCatalogEntries { get; } = CreateModelCatalog();

    /// <summary>Maps to <c>googleVertexAnthropicModelCatalog</c>.</summary>
    public static IReadOnlyDictionary<
        string,
        ModelEntry<VertexRequestConfig>
    > GoogleVertexAnthropicModelCatalog { get; } =
        GoogleVertexModelMatrix
            .AnthropicModelDefinitions.Where(pair => pair.Value.Documented)
            .ToDictionary(
                pair => pair.Key,
                pair => CreateAnthropicModelEntry(pair.Value),
                StringComparer.Ordinal
            );

    /// <summary>Maps to <c>googleVertexXaiModelCatalog</c>.</summary>
    public static IReadOnlyDictionary<
        string,
        ModelEntry<VertexRequestConfig>
    > GoogleVertexXaiModelCatalog { get; } =
        GoogleVertexModelMatrix.XaiModelDefinitions.ToDictionary(
            pair => pair.Key,
            pair => CreateXaiModelEntry(pair.Value),
            StringComparer.Ordinal
        );

    /// <summary>Maps to <c>googleVertexMaasModelCatalog</c>.</summary>
    public static IReadOnlyDictionary<
        string,
        ModelEntry<VertexRequestConfig>
    > GoogleVertexMaasModelCatalog { get; } =
        GoogleVertexModelMatrix.MaasModelDefinitions.ToDictionary(
            pair => pair.Key,
            pair => CreateMaasModelEntry(pair.Key, pair.Value),
            StringComparer.Ordinal
        );

    /// <summary>Maps to <c>getGoogleVertexImageModelEntry</c>.</summary>
    public static ModelEntry<VertexRequestConfig> GetGoogleVertexImageModelEntry(string modelId)
    {
        modelId ??= string.Empty;
        return CreateImageModelEntry(
            GoogleVertexModelMatrix.FindRow(GoogleVertexModelMatrix.ImageModelDefinitions, modelId)
                ?? GoogleVertexModelMatrix.GetUnlistedImageModelRow(modelId)
        );
    }

    private static Dictionary<string, ModelEntry<VertexRequestConfig>> CreateModelCatalog()
    {
        var entries = GoogleVertexModelMatrix
            .LanguageModelDefinitions.Select(pair =>
                (pair.Key, Entry: CreateLanguageModelEntry(pair.Value))
            )
            .Concat(
                GoogleVertexModelMatrix.ImageModelDefinitions.Select(pair =>
                    (pair.Key, Entry: CreateImageModelEntry(pair.Value))
                )
            )
            .Concat(
                GoogleVertexModelMatrix.EmbeddingModelDefinitions.Select(pair =>
                    (pair.Key, Entry: CreateEmbeddingModelEntry(pair.Value))
                )
            )
            .Concat(
                GoogleVertexModelMatrix.VideoModelDefinitions.Select(pair =>
                    (pair.Key, Entry: CreateVideoModelEntry(pair.Value))
                )
            )
            .Concat(
                GoogleVertexModelMatrix.SpeechModelDefinitions.Select(pair =>
                    (pair.Key, Entry: CreateSpeechModelEntry(pair.Value))
                )
            )
            .Concat(
                GoogleVertexModelMatrix.TranscriptionModelDefinitions.Select(pair =>
                    (pair.Key, Entry: CreateTranscriptionModelEntry(pair.Value))
                )
            );

        var catalog = new Dictionary<string, ModelEntry<VertexRequestConfig>>(
            StringComparer.Ordinal
        );
        foreach (var (id, entry) in entries)
        {
            catalog[id] = catalog.TryGetValue(id, out var previous)
                ? Merge(previous, entry)
                : entry;
        }

        return catalog;
    }

    private static ModelEntry<VertexRequestConfig> Merge(
        ModelEntry<VertexRequestConfig> previous,
        ModelEntry<VertexRequestConfig> entry
    )
    {
        ModelCapabilities a = previous.Capabilities,
            b = entry.Capabilities;
        ModelProviderOptions? c = previous.ProviderOptions,
            d = entry.ProviderOptions;
        VertexRequestConfig? e = previous.RequestConfig,
            f = entry.RequestConfig;
        return new()
        {
            Capabilities = new()
            {
                Language = b.Language ?? a.Language,
                Embedding = b.Embedding ?? a.Embedding,
                Image = b.Image ?? a.Image,
                Video = b.Video ?? a.Video,
                Speech = b.Speech ?? a.Speech,
                Transcription = b.Transcription ?? a.Transcription,
            },
            ProviderOptions = new()
            {
                Language = d?.Language ?? c?.Language,
                Embedding = d?.Embedding ?? c?.Embedding,
                Image = d?.Image ?? c?.Image,
                Video = d?.Video ?? c?.Video,
                Speech = d?.Speech ?? c?.Speech,
                Transcription = d?.Transcription ?? c?.Transcription,
            },
            RequestConfig = new()
            {
                Language = f?.Language ?? e?.Language,
                Image = f?.Image ?? e?.Image,
                Embedding = f?.Embedding ?? e?.Embedding,
                Speech = f?.Speech ?? e?.Speech,
                Transcription = f?.Transcription ?? e?.Transcription,
            },
        };
    }

    private static ModelEntry<VertexRequestConfig> CreateLanguageModelEntry(
        GoogleVertexLanguageModelRow row
    )
    {
        var google = GoogleModelCatalog.GetGoogleLanguageModelEntry(row.GoogleModelId);

        var providerOptions = google.ProviderOptions.ToDictionary(
            pair => pair.Key,
            pair => pair.Value,
            StringComparer.Ordinal
        );
        foreach (var pair in VertexLanguageProviderOptionOverrides)
        {
            providerOptions[pair.Key] = pair.Value;
        }

        return new()
        {
            Capabilities = new() { Language = google.Capabilities },
            ProviderOptions = new() { Language = providerOptions },
            RequestConfig = new()
            {
                Language = GoogleVertexModelMatrix.ListedLanguageRequestConfig,
            },
        };
    }

    private static ModelEntry<VertexRequestConfig> CreateImageModelEntry(
        GoogleVertexImageModelRow row
    )
    {
        var condition = ModelCapability.When(
            "Support follows the Gemini language model and image configuration."
        );
        return new()
        {
            Capabilities = new()
            {
                Image = new GoogleVertexImageCapabilities
                {
                    SizesDescription = "Use aspectRatio; the size option is unsupported.",
                    FileInput = row.Documented ? Yes : Unknown,
                    MaskInput = row.Documented ? No : Unknown,
                    MaxImagesPerCall = 1,
                    ImageGeneration = row.Documented ? true : null,
                    AspectRatios = row.Documented ? row.AspectRatios : null,
                },
            },
            ProviderOptions = new()
            {
                Image = GoogleVertexProviderOptions.Image.Keys.ToDictionary(
                    key => key,
                    key => key == "serviceTier" ? No : condition,
                    StringComparer.Ordinal
                ),
            },
            RequestConfig = new() { Image = new(row.Api == GoogleVertexModelApi.Gemini) },
        };
    }

    private static ModelEntry<VertexRequestConfig> CreateEmbeddingModelEntry(
        GoogleVertexEmbeddingModelRow row
    )
    {
        return new()
        {
            Capabilities = new()
            {
                Embedding = new GoogleVertexEmbeddingCapabilities
                {
                    DefaultDimensions = row.DefaultDimensions,
                    CustomDimensions = Unknown,
                    MaxEmbeddingsPerCall = row.MaxEmbeddingsPerCall,
                    SupportsParallelCalls = true,
                    Multimodal = row.Multimodal,
                },
            },
            ProviderOptions = new()
            {
                Embedding = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["outputDimensionality"] = Unknown,
                    ["taskType"] = Unknown,
                    ["title"] = ModelCapability.When("Requires RETRIEVAL_DOCUMENT."),
                    ["autoTruncate"] = Yes,
                },
            },
            RequestConfig = new() { Embedding = new(row.Endpoint, row.MaxEmbeddingsPerCall) },
        };
    }

    private static ModelEntry<VertexRequestConfig> CreateVideoModelEntry(
        GoogleVertexVideoModelRow row
    )
    {
        return new()
        {
            Capabilities = new()
            {
                Video = new()
                {
                    Inputs = new()
                    {
                        Text = Yes,
                        Image = Yes,
                        FirstFrame = Yes,
                        LastFrame = ModelCapability.When(
                            "Requires a Veo model supporting frame interpolation."
                        ),
                        ReferenceImage = ModelCapability.When(
                            "Requires a Veo model supporting reference images."
                        ),
                        ReferenceVideo = No,
                    },
                    GenerateAudio = ModelCapability.From(row.GenerateAudio),
                    AspectRatio = Yes,
                    Resolution = Yes,
                    Duration = Yes,
                    Fps = No,
                    Seed = Yes,
                    MaxVideosPerCall = 4,
                },
            },
            ProviderOptions = new()
            {
                Video = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["pollIntervalMs"] = Yes,
                    ["pollTimeoutMs"] = Yes,
                    ["personGeneration"] = Yes,
                    ["negativePrompt"] = Yes,
                    ["generateAudio"] = ModelCapability.From(row.GenerateAudio),
                    ["gcsOutputDirectory"] = Yes,
                    ["referenceImages"] = ModelCapability.When(
                        "Requires a Veo model supporting reference images."
                    ),
                },
            },
        };
    }

    private static ModelEntry<VertexRequestConfig> CreateSpeechModelEntry(
        GoogleVertexSpeechModelRow row
    )
    {
        return new()
        {
            Capabilities = new()
            {
                Speech = new GoogleVertexSpeechCapabilities
                {
                    Instructions = ModelCapability.From(row.Instructions),
                    MultiSpeaker = row.MultiSpeaker,
                },
            },
            ProviderOptions = new()
            {
                Speech = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["multiSpeakerVoiceConfig"] = ModelCapability.From(row.MultiSpeaker),
                    ["speechMetadata"] = row.SpeechMetadata,
                    ["turns"] = row.Turns,
                },
            },
            RequestConfig = new() { Speech = new(row.Api) },
        };
    }

    private static ModelEntry<VertexRequestConfig> CreateTranscriptionModelEntry(
        GoogleVertexTranscriptionModelRow row
    )
    {
        var gemini = row.Api == GoogleVertexModelApi.Gemini;
        var forGemini = ModelCapability.From(gemini);
        var forCloudSpeech = ModelCapability.From(!gemini);
        return new()
        {
            Capabilities = new()
            {
                Transcription = new GoogleVertexTranscriptionCapabilities
                {
                    Transcription = ModelCapability.From(!row.Live),
                    Streaming = ModelCapability.From(row.Live),
                    Duration = ModelCapability.From(row.Duration),
                    Segments = row.Segments,
                    Language = Yes,
                    WordTimestampDescription = row.WordTimestamps,
                    LanguageDetectionDescription = row.LanguageDetection,
                },
            },
            ProviderOptions = new()
            {
                Transcription = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    // Cloud Speech-to-Text options
                    ["languageCodes"] = Yes,
                    ["enableAutomaticPunctuation"] = forCloudSpeech,
                    ["enableWordTimeOffsets"] = forCloudSpeech,
                    ["region"] = forCloudSpeech,
                    // Gemini options
                    ["customVocabulary"] = forGemini,
                    ["wordTimestamp"] = forGemini,
                    ["diarization"] = forGemini,
                    ["mode"] = forGemini,
                },
            },
            RequestConfig = new() { Transcription = new(row.Api, row.Live) },
        };
    }

    private static ModelEntry<VertexRequestConfig> CreateAnthropicModelEntry(
        GoogleVertexAnthropicModelRow row
    )
    {
        return new()
        {
            Capabilities = new()
            {
                Language = new()
                {
                    Inputs = new() { Image = row.Image, Audio = No },
                    ObjectGeneration = row.ObjectGeneration,
                    Tools = new GoogleVertexAnthropicToolCapabilities
                    {
                        Usage = row.Tools,
                        Streaming = row.ToolStreaming,
                        ComputerUse = row.ComputerUse,
                    },
                    Reasoning = new() { Support = Unknown },
                    Sampling = new()
                    {
                        Temperature = Unknown,
                        TopP = Unknown,
                        Logprobs = No,
                    },
                },
            },
        };
    }

    private static ModelEntry<VertexRequestConfig> CreateXaiModelEntry(GoogleVertexXaiModelRow row)
    {
        return new()
        {
            Capabilities = new()
            {
                Language = new()
                {
                    Inputs = new() { Image = Unknown, Audio = Unknown },
                    ObjectGeneration = Unknown,
                    Tools = new() { Usage = Unknown, Streaming = Unknown },
                    Reasoning = new() { Support = ModelCapability.From(row.Reasoning) },
                    Sampling = new()
                    {
                        Temperature = Unknown,
                        TopP = Unknown,
                        Logprobs = Unknown,
                    },
                },
            },
        };
    }

    private static ModelEntry<VertexRequestConfig> CreateMaasModelEntry(
        string modelId,
        GoogleVertexMaasModelRow row
    )
    {
        return new()
        {
            Capabilities = new()
            {
                Language = new GoogleVertexMaasLanguageCapabilities
                {
                    Inputs = new() { Image = Unknown, Audio = Unknown },
                    ObjectGeneration = Unknown,
                    Tools = new() { Usage = Unknown, Streaming = Unknown },
                    Reasoning = new() { Support = Unknown },
                    Sampling = new()
                    {
                        Temperature = Unknown,
                        TopP = Unknown,
                        Logprobs = Unknown,
                    },
                    Publisher = row.Publisher,
                },
            },
            RequestConfig = GoogleVertexModelMatrix.GetGoogleVertexRequestConfig(modelId),
        };
    }
}
