// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.RegularExpressions;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAI;

/// <summary>A language model catalog entry. Maps to <c>OpenAILanguageModelEntry</c>.</summary>
internal sealed class OpenAILanguageModelEntry
{
    public bool Discontinued { get; init; }

    /// <summary>The matrix row the entry was created from.</summary>
    public OpenAILanguageModelRow Row { get; init; } = new();

    /// <summary>Video input support. Maps to <c>capabilities.language.inputs.video</c>.</summary>
    public ModelCapability VideoInput { get; init; } = ModelCapability.Unknown;

    /// <summary>Audio input support. Maps to <c>capabilities.language.inputs.audio</c>.</summary>
    public ModelCapability AudioInput { get; init; } = ModelCapability.Unknown;

    /// <summary>
    /// Whether the Responses API accepts <c>input_audio</c>. Maps to
    /// <c>capabilities.language.endpoints.responses.audioUnderstanding</c>. A dated snapshot does not inherit it.
    /// </summary>
    public bool AudioUnderstanding { get; init; }

    /// <summary>Per-option support. Maps to <c>providerOptions.language</c>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; init; } =
        new Dictionary<string, ModelCapability>();
}

/// <summary>One entry of the combined catalog. Maps to <c>OpenAIModelEntry</c>.</summary>
internal sealed class OpenAIModelEntry
{
    public bool Discontinued { get; set; }

    public OpenAILanguageModelEntry? Language { get; set; }

    public EmbeddingCapabilities? Embedding { get; set; }

    public OpenAIImageCapabilities? Image { get; set; }

    public TranscriptionCapabilities? Transcription { get; set; }

    public SpeechTranslationCapabilities? SpeechTranslation { get; set; }

    public SpeechCapabilities? Speech { get; set; }

    public DecisionCapabilities? Decision { get; set; }

    public OpenAIRealtimeModelEntry? Realtime { get; set; }
}

internal static partial class OpenAIModelCatalog
{
    private static readonly Lazy<IReadOnlyDictionary<string, OpenAIModelEntry>> s_catalog = new(
        CreateCatalog
    );

    private static readonly IReadOnlyList<string> s_gptImageSizes =
    [
        "1024x1024",
        "1536x1024",
        "1024x1536",
    ];

    private static readonly IReadOnlyDictionary<string, OpenAIModelEntry> s_imageEntries =
        CreateImageEntries();

    private static readonly IReadOnlyDictionary<string, OpenAIModelEntry> s_imageModelAliases =
        CreateImageModelAliases();

    /// <summary>The catalog consumed by the lookup. Maps to <c>openaiModelCatalog</c>.</summary>
    public static IReadOnlyDictionary<string, OpenAIModelEntry> Catalog => s_catalog.Value;

    /// <summary>The endpoints a listed language model declares. Maps to <c>openaiModelDefinitions[modelId].endpoints</c>.</summary>
    public static IReadOnlyList<string> DeclaredEndpoints(string modelId) =>
        OpenAIModelDefinitions.Rows.TryGetValue(modelId, out var row) ? row.Endpoints : [];

    /// <summary>Finds a catalog entry, falling back to the image aliases. Maps to <c>findModelEntry</c>.</summary>
    public static OpenAIModelEntry? FindModelEntry(string modelId)
    {
        if (Catalog.TryGetValue(modelId, out var entry))
        {
            return entry;
        }

        return s_imageModelAliases.TryGetValue(modelId, out var alias) ? alias : null;
    }

    /// <summary>Creates the entry of a language model row. Maps to <c>createOpenAILanguageModelEntry</c>.</summary>
    public static OpenAILanguageModelEntry CreateOpenAILanguageModelEntry(
        OpenAILanguageModelRow row
    )
    {
        var support = row.Documented ? ModelCapability.Supported : ModelCapability.Unknown;
        var toolsUsage = row.Tools is { } tools ? ModelCapability.From(tools.Usage) : support;
        var reasoning = ModelCapability.From(row.ReasoningEfforts is not null);
        var exceptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
        {
            ["logprobs"] = row.Logprobs,
            ["maxToolCalls"] = toolsUsage,
            ["parallelToolCalls"] = toolsUsage,
            ["allowedTools"] = toolsUsage,
            ["reasoningEffort"] = reasoning,
            ["reasoningSummary"] = reasoning,
            ["reasoningMode"] = reasoning,
            ["reasoningContext"] = reasoning,
            ["reasoningEffortUpdate"] = ModelCapability.From(row.ConfigurationUpdates),
            ["promptCacheOptions"] = ModelCapability.From(row.PromptCacheOptions),
            ["promptCacheRetention"] = ModelCapability.From(row.PromptCacheRetention),
        };
        if (row.ProviderOptions is not null)
        {
            foreach (var pair in row.ProviderOptions)
            {
                exceptions[pair.Key] = pair.Value;
            }
        }

        var providerOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal);
        foreach (var option in OpenAIProviderOptions.Language.Keys)
        {
            providerOptions[option] = exceptions.TryGetValue(option, out var value)
                ? value
                : support;
        }

        return new OpenAILanguageModelEntry
        {
            Discontinued = row.Discontinued,
            Row = row,
            VideoInput =
                row.VideoUnderstanding ? OpenAIModelConditions.ResponsesApiOnly
                : row.Documented ? ModelCapability.Unsupported
                : ModelCapability.Unknown,
            AudioInput =
                row.AudioUnderstanding ? OpenAIModelConditions.ResponsesApiOnly
                : row.Documented ? ModelCapability.Unsupported
                : ModelCapability.Unknown,
            AudioUnderstanding = row.AudioUnderstanding,
            ProviderOptions = providerOptions,
        };
    }

    /// <summary>
    /// Generic row for model ids that are not in the matrix: fine-tunes, custom deployments, and any other id. Maps to
    /// <c>unknownModel</c>.
    /// </summary>
    private static readonly OpenAILanguageModelRow s_unknownModel = new()
    {
        Endpoints = [],
        Documented = false,
        ReasoningEfforts = null,
        SamplingAtReasoningEffortNone = false,
        Temperature = ModelCapability.Unknown,
        TopP = ModelCapability.Unknown,
        Logprobs = ModelCapability.Unknown,
        AsyncTools = false,
        FlexProcessing = false,
        PriorityProcessing = false,
        ConfigurationUpdates = false,
        PromptCacheRetention = true,
        PromptCacheOptions = false,
        // Custom deployments and models of other providers can support breakpoints, so they are sent as before.
        PromptCacheBreakpoints = ModelCapability.Unknown,
        ChatTemperature = true,
        ChatFunctionToolsWithReasoning = true,
        ResponsesLogprobsRequireNonReasoning = false,
        SystemMessageMode = "system",
    };

    /// <summary>
    /// Generic row for new OpenAI reasoning models that are not listed yet. It has the capabilities of the newest listed
    /// reasoning models. Maps to <c>unknownReasoningModel</c>.
    /// </summary>
    private static readonly OpenAILanguageModelRow s_unknownReasoningModel = new()
    {
        Endpoints = [],
        Documented = false,
        ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
        SamplingAtReasoningEffortNone = false,
        Temperature = ModelCapability.Unsupported,
        TopP = ModelCapability.Unsupported,
        Logprobs = ModelCapability.Unsupported,
        AsyncTools = true,
        FlexProcessing = true,
        PriorityProcessing = true,
        ConfigurationUpdates = true,
        PromptCacheRetention = false,
        PromptCacheOptions = true,
        PromptCacheBreakpoints = ModelCapability.Supported,
        ChatTemperature = true,
        ChatFunctionToolsWithReasoning = true,
        ResponsesLogprobsRequireNonReasoning = true,
        SystemMessageMode = "developer",
    };

    private static readonly Lazy<
        IReadOnlyDictionary<string, OpenAILanguageModelEntry>
    > s_listedLanguageModelEntries = new(() =>
        OpenAIModelDefinitions.Rows.ToDictionary(
            pair => pair.Key,
            pair => CreateOpenAILanguageModelEntry(pair.Value),
            StringComparer.Ordinal
        )
    );

    private static readonly Lazy<OpenAILanguageModelEntry> s_unknownReasoningModelEntry = new(() =>
        CreateOpenAILanguageModelEntry(s_unknownReasoningModel)
    );

    private static readonly Lazy<OpenAILanguageModelEntry> s_unknownModelEntry = new(() =>
        CreateOpenAILanguageModelEntry(s_unknownModel)
    );

    private static readonly Regex s_bedrockPrefix = new(
        "^(?:(?:global|us|eu|apac|us-gov|jp|au|ca)\\.)?openai\\.",
        RegexOptions.CultureInvariant,
        TimeSpan.FromMilliseconds(100)
    );

    private static readonly Regex s_datedSnapshotSuffix = new(
        "-[0-9]{4}-[0-9]{2}-[0-9]{2}\\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromMilliseconds(100)
    );

    private static readonly Regex s_oSeriesModelId = new(
        "^o[0-9]+(?:-|\\z)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromMilliseconds(100)
    );

    private static readonly Regex s_gptModelId = new(
        "^gpt-([0-9]+)(\\.[0-9]+)?(?:-(.+))?\\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromMilliseconds(100)
    );

    /// <summary>
    /// Finds the language model entry of a model id: the listed row, the row of the base model for a dated snapshot, or
    /// one of the generic rows. Maps to <c>getOpenAILanguageModelEntry</c>.
    /// </summary>
    public static OpenAILanguageModelEntry GetOpenAILanguageModelEntry(string requestedModelId)
    {
        // Bedrock prefixes OpenAI model IDs with the provider and optionally a region.
        var modelId = s_bedrockPrefix.Replace(requestedModelId, "");

        if (s_listedLanguageModelEntries.Value.TryGetValue(modelId, out var listed))
        {
            return listed;
        }

        // A dated snapshot of a listed model uses that model's row, except for capabilities gated to an exact model id.
        var baseModelId = s_datedSnapshotSuffix.Replace(modelId, "");
        if (
            baseModelId != modelId
            && s_listedLanguageModelEntries.Value.TryGetValue(baseModelId, out var entry)
        )
        {
            if (!entry.AudioUnderstanding && !entry.Row.VideoUnderstanding)
            {
                return entry;
            }

            var row = entry.Row.WithoutVideoUnderstanding();
            return new OpenAILanguageModelEntry
            {
                Discontinued = entry.Discontinued,
                Row = row,
                AudioUnderstanding = false,
                AudioInput = row.Documented ? ModelCapability.Unsupported : ModelCapability.Unknown,
                VideoInput = row.Documented ? ModelCapability.Unsupported : ModelCapability.Unknown,
                ProviderOptions = entry.ProviderOptions,
            };
        }

        return IsUnlistedReasoningModelId(modelId)
            ? s_unknownReasoningModelEntry.Value
            : s_unknownModelEntry.Value;
    }

    /// <summary>
    /// The only capability decision made from a model id: whether an unlisted id is an OpenAI reasoning model (o-series,
    /// or GPT-5 and later except the GPT-5 chat models). Maps to <c>isUnlistedReasoningModelId</c>.
    /// </summary>
    private static bool IsUnlistedReasoningModelId(string modelId)
    {
        if (s_oSeriesModelId.IsMatch(modelId))
        {
            return true;
        }

        var gpt = s_gptModelId.Match(modelId);
        return gpt.Success
            && double.Parse(gpt.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture)
                >= 5
            && !(
                !gpt.Groups[2].Success
                && gpt.Groups[3].Value.StartsWith("chat", StringComparison.Ordinal)
            );
    }

    private static IReadOnlyDictionary<string, OpenAIModelEntry> CreateCatalog()
    {
        var entries = new Dictionary<string, OpenAIModelEntry>(StringComparer.Ordinal);

        OpenAIModelEntry Get(string modelId)
        {
            if (!entries.TryGetValue(modelId, out var entry))
            {
                entries[modelId] = entry = new OpenAIModelEntry();
            }

            return entry;
        }

        foreach (var pair in OpenAIModelDefinitions.Rows)
        {
            var modelId = pair.Key;
            var row = pair.Value;
            if (!row.Documented)
            {
                continue;
            }

            var entry = Get(modelId);
            entry.Language = CreateOpenAILanguageModelEntry(row);
            entry.Discontinued |= row.Discontinued;
            if (row.Endpoints.Contains("decision"))
            {
                // Decision models use the same row. Boolean, choice and score questions are supported.
                entry.Decision = new DecisionCapabilities
                {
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
                };
            }
        }

        Get("text-embedding-3-large").Embedding = new EmbeddingCapabilities
        {
            DefaultDimensions = 3072,
            CustomDimensions = ModelCapability.Supported,
        };
        Get("text-embedding-3-small").Embedding = new EmbeddingCapabilities
        {
            DefaultDimensions = 1536,
            CustomDimensions = ModelCapability.Supported,
        };
        Get("text-embedding-ada-002").Embedding = new EmbeddingCapabilities
        {
            DefaultDimensions = 1536,
            CustomDimensions = ModelCapability.Unsupported,
        };

        foreach (var pair in s_imageEntries)
        {
            var modelId = pair.Key;
            var image = pair.Value;
            var entry = Get(modelId);
            entry.Image = image.Image;
            entry.Discontinued |= image.Discontinued;
        }

        foreach (var pair in TranscriptionEntries)
        {
            var modelId = pair.Key;
            var c = pair.Value.Capabilities;
            Get(modelId).Transcription = new TranscriptionCapabilities
            {
                Transcription = ToCapability(c.Transcription),
                Streaming = ToCapability(c.Streaming),
                StreamingDelay = ToCapability(c.StreamingDelay),
                Duration = ToCapability(c.Duration),
                Segments = ToCapability(c.Segments),
                Language = ToCapability(c.Language),
            };
        }

        Get("gpt-realtime-translate").SpeechTranslation = new SpeechTranslationCapabilities
        {
            TranslatedAudio = ModelCapability.Supported,
            TranslatedText = ModelCapability.Supported,
            SourceTranscript = ModelCapability.Supported,
        };

        Get("tts-1").Speech = new SpeechCapabilities { Instructions = ModelCapability.Unsupported };
        Get("tts-1-hd").Speech = new SpeechCapabilities
        {
            Instructions = ModelCapability.Unsupported,
        };
        Get("gpt-4o-mini-tts").Speech = new SpeechCapabilities
        {
            Instructions = ModelCapability.Supported,
        };

        foreach (var pair in RealtimeEntries)
        {
            Get(pair.Key).Realtime = pair.Value;
        }

        return entries;
    }

    private static ModelCapability ToCapability(bool? value) =>
        value is { } known ? ModelCapability.From(known) : ModelCapability.Unknown;

    private static IReadOnlyDictionary<string, OpenAIModelEntry> CreateImageEntries()
    {
        var customSizes = "Standard presets and custom dimensions";

        string[] dallEOutputFormats = ["png"];
        string[] gptImageOutputFormats = ["png", "jpeg", "webp"];
        string[] gptImage26OutputFormats = [.. gptImageOutputFormats, "gif", "svg"];

        OpenAIModelEntry Entry(
            IReadOnlyList<string>? sizes,
            string? sizesDescription,
            bool fileInput,
            int maxImagesPerCall,
            bool discontinued = true,
            IReadOnlyList<string>? outputFormats = null,
            bool complexity = false
        ) =>
            new()
            {
                Discontinued = discontinued,
                Image = new OpenAIImageCapabilities
                {
                    OutputFormats = outputFormats ?? gptImageOutputFormats,
                    Complexity = complexity,
                    Sizes = sizes,
                    SizesDescription = sizesDescription,
                    FileInput = ModelCapability.From(fileInput),
                    MaskInput = ModelCapability.From(fileInput),
                    MaxImagesPerCall = maxImagesPerCall,
                },
            };

        return new Dictionary<string, OpenAIModelEntry>(StringComparer.Ordinal)
        {
            ["gpt-image-2.6-flare"] = Entry(
                null,
                customSizes,
                true,
                10,
                false,
                gptImage26OutputFormats,
                true
            ),
            ["gpt-image-2.6-sunburst"] = Entry(
                null,
                customSizes,
                true,
                10,
                false,
                gptImage26OutputFormats,
                true
            ),
            ["gpt-image-2.5-flare"] = Entry(null, customSizes, true, 10, false),
            ["gpt-image-2.5-sunburst"] = Entry(null, customSizes, true, 10, false),
            ["gpt-image-2"] = Entry(null, customSizes, true, 10, false),
            // API audit: model-not-found. Historical capabilities are retained.
            ["gpt-image-1.5"] = Entry(s_gptImageSizes, null, true, 10),
            ["gpt-image-1-mini"] = Entry(s_gptImageSizes, null, true, 10),
            ["gpt-image-1"] = Entry(s_gptImageSizes, null, true, 10),
            ["dall-e-3"] = Entry(
                ["1024x1024", "1792x1024", "1024x1792"],
                null,
                false,
                1,
                true,
                dallEOutputFormats
            ),
            ["dall-e-2"] = Entry(
                ["256x256", "512x512", "1024x1024"],
                null,
                true,
                10,
                true,
                dallEOutputFormats
            ),
        };
    }

    private static IReadOnlyDictionary<string, OpenAIModelEntry> CreateImageModelAliases() =>
        new Dictionary<string, OpenAIModelEntry>(StringComparer.Ordinal)
        {
            ["gpt-image-2.5-flare-2026-09-08"] = s_imageEntries["gpt-image-2.5-flare"],
            ["gpt-image-2.5-sunburst-2026-09-08"] = s_imageEntries["gpt-image-2.5-sunburst"],
            ["chatgpt-image-latest"] = new OpenAIModelEntry
            {
                Image = new OpenAIImageCapabilities
                {
                    OutputFormats = ["png", "jpeg", "webp"],
                    Complexity = false,
                    SizesDescription = "Unknown",
                    FileInput = ModelCapability.Supported,
                    MaskInput = ModelCapability.Supported,
                    MaxImagesPerCall = 10,
                },
            },
        };
}
