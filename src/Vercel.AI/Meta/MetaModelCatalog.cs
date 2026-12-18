// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Meta;

/// <summary>Known options accepted under <c>providerOptions.meta</c>. Maps to <c>metaProviderOptions</c>.</summary>
internal static class MetaProviderOptions
{
    /// <summary>Maps to <c>metaProviderOptions.language</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["include"] = new(
                "Additional output to include, such as encrypted reasoning for stored responses."
            ),
            ["instructions"] = new("Developer-level instructions for the request."),
            ["maxToolCalls"] = new("Maximum number of built-in tool calls."),
            ["metadata"] = new("Metadata to store with the response."),
            ["parallelToolCalls"] = new("Allow multiple tool calls in a single turn."),
            ["previousResponseId"] = new("Previous response ID to continue from."),
            ["promptCacheKey"] = new("Groups similar requests to improve cache hit rates."),
            ["promptCacheRetention"] = new("Prompt cache retention policy."),
            ["reasoningEffort"] = new(
                "Reasoning effort. Reasoning cannot be disabled; `none` is sent as `minimal`."
            ),
            ["reasoningSummary"] = new("Reasoning summary level. Defaults to `detailed`."),
            ["safetyIdentifier"] = new("Stable end-user identifier for abuse detection."),
            ["store"] = new("Store the response for later retrieval. Defaults to `false`."),
            ["strictJsonSchema"] = new("Use strict JSON schema validation."),
            ["systemMessageMode"] = new("Role used for system messages."),
        };

    /// <summary>Maps to <c>metaProviderOptions.image</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["outputFormat"] = new("File type of the generated images."),
            ["reasoningStrength"] = new("How much the image generator refines its output."),
            ["moderation"] = new("Moderation level."),
            ["temperature"] = new("Sampling temperature for the planning step."),
            ["user"] = new("End-user identifier for abuse detection."),
            ["toolEnablement"] = new("Tools the image generator may use before it renders."),
        };

    /// <summary>Maps to <c>metaProviderOptions.video</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Video =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["referenceImages"] = new(
                "Up to 20 reference images (`fileId` or `imageUrl`), named `@Image1`, `@Image2`, ... in the prompt."
            ),
            ["referenceVideos"] = new(
                "Up to 5 reference videos (`videoUrl`, `fileId`, or `videoId`), named `@Video1`, `@Video2`, ... in the prompt."
            ),
            ["referenceAudios"] = new(
                "Up to 5 reference voice or music clips (`audioUrl` or `fileId`), named `@Audio1`, `@Audio2`, ... in the prompt."
            ),
            ["previousVideo"] = new(
                "A clip to continue from its final frame (`videoUrl`, `fileId`, or `videoId`)."
            ),
            ["ratio"] = new(
                "Output aspect ratio (`16:9`, `9:16`, `4:3`, `3:4`, `1:1`, or `21:9`). Overrides `aspectRatio`."
            ),
            ["resolution"] = new("Output resolution tier (`720p`). Overrides `resolution`."),
            ["safetyIdentifier"] = new(
                "Stable end-user identifier, up to 64 characters, for abuse detection."
            ),
        };

    /// <summary>Maps to <c>metaProviderOptions.realtime</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Realtime =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["createResponse"] = new(
                "Reply as soon as a user turn ends. Set to `false` to wait for `response-create`."
            ),
            ["delegation"] = new(
                "Who handles delegated work: `client` (your agent) or `responses` (a Muse model, with `web_search`)."
            ),
            ["delegationInstructions"] = new("What the delegated backend can do."),
            ["maxOutputTokens"] = new("Maximum tokens in each reply."),
            ["preseededHistory"] = new("Earlier turns to start the conversation from."),
            ["safetyIdentifier"] = new(
                "Stable end-user identifier for abuse detection. Meta rejects `responses` delegation without it."
            ),
        };
}

/// <summary>A catalog entry of a Meta language model. Maps to the result of <c>getMetaLanguageModelEntry</c>.</summary>
internal sealed class MetaLanguageModelEntry
{
    internal MetaLanguageModelEntry(
        LanguageCapabilities capabilities,
        IReadOnlyDictionary<string, ModelCapability> providerOptions
    )
    {
        Capabilities = capabilities;
        ProviderOptions = providerOptions;
    }

    /// <summary>Maps to <c>capabilities.language</c>.</summary>
    public LanguageCapabilities Capabilities { get; }

    /// <summary>Maps to <c>providerOptions.language</c>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; }
}

/// <summary>A catalog entry of a Meta image model. Maps to the result of <c>getMetaImageModelEntry</c>.</summary>
internal sealed class MetaImageModelEntry
{
    internal MetaImageModelEntry(
        ImageCapabilities capabilities,
        IReadOnlyDictionary<string, ModelCapability> providerOptions
    )
    {
        Capabilities = capabilities;
        ProviderOptions = providerOptions;
    }

    /// <summary>Maps to <c>capabilities.image</c>.</summary>
    public ImageCapabilities Capabilities { get; }

    /// <summary>Maps to <c>providerOptions.image</c>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; }
}

/// <summary>A catalog entry of a Meta video model. Maps to the result of <c>getMetaVideoModelEntry</c>.</summary>
internal sealed class MetaVideoModelEntry
{
    internal MetaVideoModelEntry(
        VideoCapabilities capabilities,
        IReadOnlyDictionary<string, ModelCapability> providerOptions
    )
    {
        Capabilities = capabilities;
        ProviderOptions = providerOptions;
    }

    /// <summary>Maps to <c>capabilities.video</c>.</summary>
    public VideoCapabilities Capabilities { get; }

    /// <summary>Maps to <c>providerOptions.video</c>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; }
}

/// <summary>A catalog entry of a Meta realtime model. Maps to an entry of <c>realtimeModelEntries</c>.</summary>
internal sealed class MetaRealtimeModelEntry
{
    internal MetaRealtimeModelEntry(
        RealtimeCapabilities capabilities,
        IReadOnlyDictionary<string, ModelCapability> providerOptions
    )
    {
        Capabilities = capabilities;
        ProviderOptions = providerOptions;
    }

    /// <summary>Maps to <c>capabilities.realtime</c>.</summary>
    public RealtimeCapabilities Capabilities { get; }

    /// <summary>Maps to <c>providerOptions.realtime</c>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; }
}

/// <summary>Known Meta model ids and their capabilities. Maps to <c>meta-model-catalog.ts</c>.</summary>
internal static class MetaModelCatalog
{
    // Reasoning cannot be disabled, so `none` is not an accepted effort.
    private static readonly string[] ReasoningEfforts =
    [
        "minimal",
        "low",
        "medium",
        "high",
        "xhigh",
    ];

    private static readonly string[] ReasoningEffortsWithMax =
    [
        "minimal",
        "low",
        "medium",
        "high",
        "xhigh",
        "max",
    ];

    /// <summary>Maps to <c>languageModelDefinitions</c>.</summary>
    private static readonly IReadOnlyDictionary<string, string[]> LanguageModelDefinitions =
        new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["muse-wonder-1.0"] = ReasoningEffortsWithMax,
            ["muse-spark-1.3"] = ReasoningEffortsWithMax,
            ["muse-spark-1.3-contributor"] = ReasoningEffortsWithMax,
            ["muse-spark-1.2"] = ReasoningEfforts,
            ["muse-spark-1.2-contributor"] = ReasoningEfforts,
            ["muse-spark-1.1"] = ReasoningEfforts,
            ["muse-ember-1.1"] = ReasoningEffortsWithMax,
            ["muse-ember-1.0"] = ReasoningEffortsWithMax,
        };

    private static readonly string[] ImageModelIds = ["muse-image-1.0"];

    private static readonly string[] VideoModelIds = ["muse-video-2.0"];

    private static readonly IReadOnlyDictionary<
        string,
        MetaLanguageModelEntry
    > ListedLanguageModelEntries = LanguageModelDefinitions.ToDictionary(
        pair => pair.Key,
        pair => CreateLanguageModelEntry(pair.Value),
        StringComparer.Ordinal
    );

    // Unlisted IDs accept every effort, so new models work before they are listed.
    private static readonly MetaLanguageModelEntry UnlistedLanguageModelEntry =
        CreateLanguageModelEntry(ReasoningEffortsWithMax);

    // These limits apply to custom IDs as well as catalog models.
    private static readonly MetaImageModelEntry ImageModelEntry = new(
        new ImageCapabilities
        {
            SizesDescription =
                "A `WxH` string that sets the aspect ratio. The output resolution is fixed.",
            FileInput = ModelCapability.Supported,
            MaskInput = ModelCapability.Unsupported,
            MaxImagesPerCall = 10,
        },
        new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
        {
            ["outputFormat"] = ModelCapability.Supported,
            ["reasoningStrength"] = ModelCapability.Supported,
            ["moderation"] = ModelCapability.When("Only on models that enable moderation."),
            ["temperature"] = ModelCapability.Supported,
            ["user"] = ModelCapability.Supported,
            ["toolEnablement"] = ModelCapability.Supported,
        }
    );

    private static readonly MetaVideoModelEntry VideoModelEntry = new(
        new VideoCapabilities
        {
            Inputs = new VideoInputCapabilities
            {
                Text = ModelCapability.Supported,
                Image = ModelCapability.Supported,
                FirstFrame = ModelCapability.When(
                    "Sent as an ordinary reference image; steer its role in the prompt."
                ),
                LastFrame = ModelCapability.Unsupported,
                ReferenceImage = ModelCapability.Supported,
                ReferenceVideo = ModelCapability.Supported,
            },
            GenerateAudio = ModelCapability.When(
                "Audio is always generated; disabling it is unsupported."
            ),
            AspectRatio = ModelCapability.Supported,
            Resolution = ModelCapability.Supported,
            Duration = ModelCapability.Supported,
            Fps = ModelCapability.When("Fixed at 24 fps."),
            Seed = ModelCapability.Unsupported,
            MaxVideosPerCall = 1,
        },
        new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
        {
            ["referenceImages"] = ModelCapability.Supported,
            ["referenceVideos"] = ModelCapability.Supported,
            ["referenceAudios"] = ModelCapability.Supported,
            ["previousVideo"] = ModelCapability.Supported,
            ["ratio"] = ModelCapability.Supported,
            ["resolution"] = ModelCapability.Supported,
            ["safetyIdentifier"] = ModelCapability.Supported,
        }
    );

    /// <summary>Maps to <c>realtimeModelEntries</c>.</summary>
    private static readonly IReadOnlyDictionary<
        string,
        MetaRealtimeModelEntry
    > RealtimeModelEntries = new Dictionary<string, MetaRealtimeModelEntry>(StringComparer.Ordinal)
    {
        ["muse-realtime-voice-1.0"] = new(
            new RealtimeCapabilities
            {
                Conversation = "turn-based",
                Transports = ["websocket"],
                Connections = ["server-websocket"],
            },
            MetaProviderOptions.Realtime.Keys.ToDictionary(
                name => name,
                _ => ModelCapability.Supported,
                StringComparer.Ordinal
            )
        ),
    };

    /// <summary>
    /// Entries of every known model id. Maps to <c>metaModelCatalog</c>; renamed because C# does not allow a member
    /// named like its class.
    /// </summary>
    public static IReadOnlyDictionary<string, ModelEntry<object>> Entries { get; } =
        CreateEntries();

    /// <summary>Returns the entry of a language model. Any other model id resolves to the unlisted entry. Maps to <c>getMetaLanguageModelEntry</c>.</summary>
    internal static MetaLanguageModelEntry GetMetaLanguageModelEntry(string modelId) =>
        ListedLanguageModelEntries.TryGetValue(modelId, out var entry)
            ? entry
            : UnlistedLanguageModelEntry;

    /// <summary>Returns the entry of an image model. Maps to <c>getMetaImageModelEntry</c>.</summary>
    internal static MetaImageModelEntry GetMetaImageModelEntry(string modelId) => ImageModelEntry;

    /// <summary>Returns the entry of a video model. Maps to <c>getMetaVideoModelEntry</c>.</summary>
    internal static MetaVideoModelEntry GetMetaVideoModelEntry(string modelId) => VideoModelEntry;

    private static MetaLanguageModelEntry CreateLanguageModelEntry(IReadOnlyList<string> efforts)
    {
        var language = new LanguageCapabilities
        {
            // The API also reads audio and video, which the provider does not send.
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
                Efforts = efforts,
            },
            // Models are sent as reasoning models, which omits sampling settings.
            Sampling = new LanguageSamplingCapabilities
            {
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = ModelCapability.Unsupported,
            },
        };

        return new MetaLanguageModelEntry(
            language,
            MetaProviderOptions.Language.Keys.ToDictionary(
                name => name,
                _ => ModelCapability.Supported,
                StringComparer.Ordinal
            )
        );
    }

    private static Dictionary<string, ModelEntry<object>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal);
        foreach (var pair in ListedLanguageModelEntries)
        {
            entries[pair.Key] = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities { Language = pair.Value.Capabilities },
                ProviderOptions = new ModelProviderOptions
                {
                    Language = pair.Value.ProviderOptions,
                },
            };
        }

        foreach (var id in ImageModelIds)
        {
            entries[id] = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities { Image = ImageModelEntry.Capabilities },
                ProviderOptions = new ModelProviderOptions
                {
                    Image = ImageModelEntry.ProviderOptions,
                },
            };
        }

        foreach (var id in VideoModelIds)
        {
            entries[id] = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities { Video = VideoModelEntry.Capabilities },
                ProviderOptions = new ModelProviderOptions
                {
                    Video = VideoModelEntry.ProviderOptions,
                },
            };
        }

        foreach (var pair in RealtimeModelEntries)
        {
            entries[pair.Key] = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities { Realtime = pair.Value.Capabilities },
                ProviderOptions = new ModelProviderOptions
                {
                    Realtime = pair.Value.ProviderOptions,
                },
            };
        }

        return entries;
    }
}
