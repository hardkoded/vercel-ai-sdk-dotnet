// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.RegularExpressions;

namespace Vercel.AI.Alibaba;

/// <summary>
/// One row of the video model matrix. The protocol and the mode together decide which inputs and
/// provider options a model accepts. Maps to <c>AlibabaVideoModelRow</c>.
/// </summary>
/// <param name="Protocol">
/// Request protocol: <c>legacy</c> (wan2.6 and earlier: <c>parameters.size</c>, <c>input.img_url</c>, and
/// <c>input.reference_urls</c>), <c>wan27</c> (resolution tiers and <c>ratio</c>, <c>input.media</c>, no
/// <c>shot_type</c>, audio always on), or <c>wan3</c> (like <c>wan27</c>, plus a real <c>last_frame</c> slot, an
/// <c>audio</c> toggle, a 480P tier, and one model ID covering every mode).
/// </param>
/// <param name="Mode">
/// <c>t2v</c>, <c>i2v</c>, or <c>r2v</c>: the mode a model ID is fixed to. A <c>wan3</c> model takes its mode
/// from the media of the request instead, and its row uses <c>t2v</c>.
/// </param>
/// <param name="AudioMode">Documented audio generation. Null: not documented.</param>
/// <param name="ResolutionTiers">Documented resolution tiers. Null: not documented.</param>
/// <param name="DurationRange">Documented duration range. Null: not documented.</param>
internal sealed record AlibabaVideoModelRow(
    string Protocol,
    string Mode,
    string? AudioMode,
    IReadOnlyList<string>? ResolutionTiers,
    string? DurationRange
);

/// <summary>One row of the language model matrix. Maps to <c>AlibabaLanguageModelRow</c>.</summary>
/// <param name="Documented"><c>false</c> keeps a known model ID out of the exported catalog and the generated documentation.</param>
/// <param name="PreservedThinking">Supports preserved thinking (<c>preserve_thinking</c>), which replays the <c>reasoning_content</c> of previous assistant turns.</param>
/// <param name="JsonSchema">Supports JSON schema structured output.</param>
/// <param name="ReasoningEfforts">
/// The <c>reasoning_effort</c> values the model accepts. The top-level <c>reasoning</c> option is sent as
/// <c>reasoning_effort</c>, mapped to the nearest listed value. Empty: the model ignores <c>reasoning_effort</c>, so
/// <c>reasoning</c> is sent as <c>enable_thinking</c> and <c>thinking_budget</c>. Null: not documented, and
/// <c>reasoning</c> is sent as <c>reasoning_effort</c> unchanged.
/// </param>
internal sealed record AlibabaLanguageModelRow(
    bool Documented,
    bool PreservedThinking,
    bool JsonSchema,
    IReadOnlyList<string>? ReasoningEfforts
);

/// <summary>Language capabilities of an Alibaba model. Upstream <c>capabilities.language</c>.</summary>
public sealed class AlibabaLanguageCapabilities : LanguageCapabilities
{
    /// <summary>Creates the capabilities with empty sections.</summary>
    public AlibabaLanguageCapabilities()
    {
        base.Reasoning = new AlibabaReasoningCapabilities();
    }

    /// <summary>Upstream <c>reasoning</c>.</summary>
    public new AlibabaReasoningCapabilities Reasoning
    {
        get =>
            base.Reasoning as AlibabaReasoningCapabilities
            ?? new AlibabaReasoningCapabilities
            {
                Support = base.Reasoning.Support,
                Efforts = base.Reasoning.Efforts,
            };
        init => base.Reasoning = value;
    }

    /// <summary>Upstream <c>structuredOutput</c>.</summary>
    public AlibabaStructuredOutputCapabilities StructuredOutput { get; init; } = new();
}

/// <summary>Reasoning capabilities of an Alibaba model. Upstream <c>capabilities.language.reasoning</c>.</summary>
public sealed class AlibabaReasoningCapabilities : LanguageReasoningCapabilities
{
    /// <summary>
    /// Upstream <c>preserved</c>: the model replays the <c>reasoning_content</c> of previous assistant turns.
    /// </summary>
    public bool Preserved { get; init; }

    /// <summary>
    /// Upstream <c>portableEfforts</c>: how the SDK sends the top-level <c>reasoning</c> option. Unlike
    /// <see cref="LanguageReasoningCapabilities.Efforts"/>, an empty list is kept: it selects <c>enable_thinking</c>
    /// and <c>thinking_budget</c>. Null: not documented.
    /// </summary>
    public IReadOnlyList<string>? PortableEfforts { get; init; }
}

/// <summary>Structured output support of an Alibaba model. Upstream <c>capabilities.language.structuredOutput</c>.</summary>
public sealed class AlibabaStructuredOutputCapabilities
{
    /// <summary>Upstream <c>jsonSchema</c>.</summary>
    public bool JsonSchema { get; init; }
}

/// <summary>The entry <c>createLanguageModelEntry</c> builds.</summary>
/// <param name="Capabilities"><c>capabilities.language</c>.</param>
/// <param name="ProviderOptions"><c>providerOptions.language</c>, keyed by the option names of <see cref="AlibabaProviderOptions.Language"/>.</param>
internal sealed record AlibabaLanguageModelEntry(
    AlibabaLanguageCapabilities Capabilities,
    IReadOnlyDictionary<string, ModelCapability> ProviderOptions
)
{
    /// <summary><c>capabilities.language.reasoning.preserved</c>.</summary>
    public bool PreservedReasoning => Capabilities.Reasoning.Preserved;

    /// <summary><c>capabilities.language.structuredOutput.jsonSchema</c>.</summary>
    public bool JsonSchema => Capabilities.StructuredOutput.JsonSchema;

    /// <summary><c>capabilities.language.reasoning.portableEfforts</c>.</summary>
    public IReadOnlyList<string>? PortableEfforts => Capabilities.Reasoning.PortableEfforts;
}

/// <summary>One row of the embedding model matrix. Maps to <c>AlibabaEmbeddingModelRow</c>.</summary>
/// <param name="Dimensions">The output dimensions the model accepts.</param>
internal sealed record AlibabaEmbeddingModelRow(IReadOnlyList<int> Dimensions);

/// <summary>Embedding capabilities of an Alibaba model. Upstream <c>capabilities.embedding</c>.</summary>
public sealed class AlibabaEmbeddingCapabilities : EmbeddingCapabilities
{
    /// <summary>Upstream <c>dimensions</c>: the output dimensions the model accepts.</summary>
    public IReadOnlyList<int> Dimensions { get; init; } = [];

    /// <summary>Upstream <c>maxEmbeddingsPerCall</c>.</summary>
    public int MaxEmbeddingsPerCall { get; init; }

    /// <summary>Upstream <c>supportsParallelCalls</c>.</summary>
    public bool SupportsParallelCalls { get; init; }
}

/// <summary>The <c>requestConfig.embedding</c> of an embedding model entry.</summary>
internal sealed record AlibabaEmbeddingRequestConfig(
    int MaxEmbeddingsPerCall,
    bool SupportsParallelCalls
);

/// <summary>The entry <c>createEmbeddingModelEntry</c> builds.</summary>
/// <param name="Capabilities"><c>capabilities.embedding</c>. Null when the model ID is not listed.</param>
/// <param name="ProviderOptions"><c>providerOptions.embedding</c>.</param>
/// <param name="RequestConfig"><c>requestConfig.embedding</c>.</param>
internal sealed record AlibabaEmbeddingModelEntry(
    AlibabaEmbeddingCapabilities? Capabilities,
    IReadOnlyDictionary<string, ModelCapability> ProviderOptions,
    AlibabaEmbeddingRequestConfig RequestConfig
);

/// <summary>The <c>requestConfig.video</c> of a video model entry.</summary>
internal sealed record AlibabaVideoRequestConfig(string Mode, string Protocol);

/// <summary>Video capabilities of an Alibaba model. Upstream <c>capabilities.video</c>.</summary>
public sealed class AlibabaVideoCapabilities : VideoCapabilities
{
    /// <summary>Upstream <c>audioMode</c>: documented audio generation. Null: not declared.</summary>
    public string? AudioMode { get; init; }

    /// <summary>Upstream <c>resolutionTiers</c>: documented resolution tiers. Null: not declared.</summary>
    public IReadOnlyList<string>? ResolutionTiers { get; init; }

    /// <summary>Upstream <c>durationRange</c>: documented duration range. Null: not declared.</summary>
    public string? DurationRange { get; init; }
}

/// <summary>The entry <c>createVideoModelEntry</c> builds.</summary>
/// <param name="Capabilities"><c>capabilities.video</c>.</param>
/// <param name="ProviderOptions"><c>providerOptions.video</c>, keyed by the option names of <see cref="AlibabaProviderOptions.Video"/>.</param>
/// <param name="RequestConfig"><c>requestConfig.video</c>.</param>
internal sealed record AlibabaVideoModelEntry(
    AlibabaVideoCapabilities Capabilities,
    IReadOnlyDictionary<string, ModelCapability> ProviderOptions,
    AlibabaVideoRequestConfig RequestConfig
);

/// <summary>An entry of <see cref="AlibabaModelCatalog.Entries"/>. Exactly the sections the model declares are set.</summary>
internal sealed record AlibabaModelEntry
{
    /// <summary>Language section, or null.</summary>
    public AlibabaLanguageModelEntry? Language { get; init; }

    /// <summary>Embedding section, or null.</summary>
    public AlibabaEmbeddingModelEntry? Embedding { get; init; }

    /// <summary>Video section, or null.</summary>
    public AlibabaVideoModelEntry? Video { get; init; }
}

/// <summary>
/// Known options accepted under <c>providerOptions.alibaba</c>; open-ended extension keys remain undeclared. Maps to
/// <c>alibabaProviderOptions</c>.
/// </summary>
internal static class AlibabaProviderOptions
{
    /// <summary>Maps to <c>alibabaProviderOptions.language</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["enableThinking"] = new(
                "Enable thinking/reasoning mode for supported models. When enabled, the model generates reasoning content before the response."
            ),
            ["thinkingBudget"] = new("Maximum number of reasoning tokens to generate."),
            ["reasoningEffort"] = new(
                "Reasoning effort level, sent as `reasoning_effort` as given: `none`, `minimal`, `low`, `medium`, `high`, `xhigh`, or `max`. Some models reject values they do not support, and some reject it together with `thinkingBudget`. `none` disables thinking on models that can turn it off."
            ),
            ["promptCacheOptions"] = new(
                "Request-level prompt cache settings, sent as `prompt_cache_options`. `mode: implicit` places an automatic cache breakpoint at the end of the input; `mode: explicit` caches only at `cacheControl` breakpoints. `ttl` (`5m` or `1h`, default `5m`) applies to every breakpoint in the request."
            ),
            ["preserveThinking"] = new(
                "Whether to preserve reasoning from previous assistant messages. When enabled, historical reasoning is sent separately as `reasoning_content` and Alibaba receives `preserve_thinking: true`. Defaults to `true` for models that support preserved thinking; set to `false` to opt out."
            ),
            ["parallelToolCalls"] = new(
                "Whether to enable parallel function calling during tool use."
            ),
        };

    /// <summary>Maps to <c>alibabaProviderOptions.embedding</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Embedding =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["textType"] = new(
                "Differentiates query text from document text for asymmetric retrieval tasks. Defaults to `document`."
            ),
            ["dimension"] = new(
                "The dimension of the output embedding vectors. Defaults to 1024. `text-embedding-v4` also supports 1536 and 2048 dimensions."
            ),
            ["outputType"] = new(
                "The output vector type. Defaults to `dense`. Sparse-only output is not supported by the AI SDK embedding interface, which requires dense number arrays."
            ),
        };

    /// <summary>Maps to <c>alibabaProviderOptions.video</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Video =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["negativePrompt"] = new("Negative prompt to specify what to avoid (max 500 chars)."),
            ["audioUrl"] = new(
                "URL to audio file for audio-video sync (WAV/MP3, 3-30s, max 15MB)."
            ),
            ["promptExtend"] = new(
                "Enable prompt extension/rewriting for better generation. Defaults to true."
            ),
            ["shotType"] = new(
                "Shot type: 'single' for single-shot or 'multi' for multi-shot narrative (wan2.6 and earlier; wan2.7 models describe shot structure in the prompt)."
            ),
            ["watermark"] = new("Whether to add watermark to generated video. Defaults to false."),
            ["audio"] = new(
                "Enable audio generation (wan2.6 I2V/R2V and wan3 models; wan2.7 models always generate audio). Defaults to true on wan3."
            ),
            ["referenceUrls"] = new(
                "Reference URLs for reference-to-video mode (wan2.6 models). Array of URLs to images (0-5) and/or videos (0-3), max 5 total. Use character identifiers (character1, character2) in prompts to reference them."
            ),
            ["media"] = new(
                "Explicit media array (wan2.7 and wan3 models). Overrides the automatic mapping from `inputReferences` and `frameImages`. Use `Image 1`, `Video 1`, etc. in prompts to reference media items (images, videos, and audio are counted separately, in array order). `reference_audio`, `file`, and `link` are wan3-only. `file` and `link` have no top-level call option, so they can only be passed here; audio references can also be passed as `inputReferences` with an `audio/*` media type. wan3 also rejects mixing `reference_*`/`file`/`link` with `first_frame`/`last_frame`."
            ),
            ["ratio"] = new(
                "Aspect ratio (wan2.7 text-to-video and reference-to-video models, and every wan3 generation). `adaptive` and `21:9` are wan3-only, and `adaptive` is its default."
            ),
            ["referenceTaskType"] = new(
                "Task type for wan3 models such as HappyWan. `auto` (the default) infers the task from the media. `edit` changes an input video and requires `ratio: 'adaptive'` and `duration: -1`. `extend` continues an input video and requires `ratio: 'adaptive'`. Text-to-video and image-to-video requests must use `auto`."
            ),
            ["returnLastFrame"] = new(
                "Return the last frame of the generated video as a JPEG (wan3 models such as HappyWan). Its URL is returned as `providerMetadata.alibaba.lastFrameUrl`. Defaults to false."
            ),
            ["outputFormat"] = new(
                "Output container for wan3 models such as HappyWan. Defaults to `mp4`."
            ),
            ["pollIntervalMs"] = new(
                "Polling interval in milliseconds. Defaults to 5000 (5 seconds)."
            ),
            ["pollTimeoutMs"] = new(
                "Maximum wait time in milliseconds for video generation. Defaults to 600000 (10 minutes)."
            ),
        };
}

/// <summary>Known model IDs, derived from the matrices used to build the catalog. Maps to <c>AlibabaModelIds</c>.</summary>
internal static class AlibabaModelIds
{
    /// <summary>Maps to <c>AlibabaModelIds['language']</c>: the documented language model IDs.</summary>
    public static IReadOnlyList<string> Language { get; } =
        AlibabaModelCatalog.DocumentedLanguageModelIds();

    /// <summary>Maps to <c>AlibabaModelIds['embedding']</c>.</summary>
    public static IReadOnlyList<string> Embedding { get; } =
        AlibabaModelCatalog.EmbeddingModelIds();

    /// <summary>Maps to <c>AlibabaModelIds['video']</c>.</summary>
    public static IReadOnlyList<string> Video { get; } = AlibabaModelCatalog.VideoModelIds();
}

/// <summary>Maps to <c>alibabaEmbeddingLimits</c>.</summary>
internal static class AlibabaEmbeddingLimits
{
    /// <summary>Maximum values in one call.</summary>
    public const int MaxEmbeddingsPerCall = 10;

    /// <summary>Alibaba text embedding calls run one after the other.</summary>
    public const bool SupportsParallelCalls = false;
}

/// <summary>Maps to <c>alibaba-model-catalog.ts</c>.</summary>
internal static class AlibabaModelCatalog
{
    private static readonly Regex VersionPattern = new(
        @"^wanx?(\d+)(?:\.(\d+))?(?=[.-]|\z)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private static readonly string[] AllReasoningEfforts =
    [
        "none",
        "minimal",
        "low",
        "medium",
        "high",
        "xhigh",
        "max",
    ];

    private static readonly string[] ReasoningEffortsUpToXhigh =
    [
        "none",
        "minimal",
        "low",
        "medium",
        "high",
        "xhigh",
    ];

    // Older Qwen families that take a thinking budget and ignore `reasoning_effort`. Used only for model IDs that are
    // not listed in the matrix; every other unlisted model is sent `reasoning_effort`.
    private static readonly string[] UnlistedThinkingBudgetModelPrefixes =
    [
        "qwen-",
        "qwen2",
        "qwen3-",
        "qwq",
    ];

    // Model families that reject a `max` effort, so unlisted IDs such as dated snapshots map `max` to `xhigh` instead
    // of passing it through.
    private static readonly string[] UnlistedReasoningEffortsUpToXhighModelPrefixes =
    [
        "qwen3.5",
        "qwen3.6",
        "qwen3.7",
    ];

    // Model families with JSON schema structured output. Used only for model IDs that are not listed in the matrix,
    // such as dated snapshots.
    private static readonly string[] UnlistedJsonSchemaModelPrefixes =
    [
        "qwen3.7-plus",
        "qwen3.7-flash",
        "qwen3.7-max",
        "qwen3.8-max",
        "qwen3.8-flash",
        "qwen4-max",
    ];

    /// <summary>
    /// The documented models of the catalog: documented language models, then the embedding and video models. Maps to
    /// <c>alibabaModelCatalog</c>.
    /// </summary>
    public static IReadOnlyDictionary<string, AlibabaModelEntry> Entries => s_entries.Value;

    private static readonly Lazy<IReadOnlyDictionary<string, AlibabaModelEntry>> s_entries = new(
        BuildEntries
    );

    // Language model matrix: model IDs by capability. To add a model, add a row and fill in every column.
    private static readonly Dictionary<string, AlibabaLanguageModelRow> LanguageModelDefinitions =
        new(StringComparer.Ordinal)
        {
            ["qwen4-max"] = new(true, true, true, AllReasoningEfforts),
            ["qwen3.7-max"] = new(true, true, true, ReasoningEffortsUpToXhigh),
            ["qwen3-max"] = new(true, false, false, []),
            ["qwen3-max-preview"] = new(true, false, false, []),
            ["qwen-plus"] = new(true, false, false, []),
            ["qwen-plus-latest"] = new(true, false, false, []),
            ["qwen-flash"] = new(true, false, false, []),
            ["qwen-turbo"] = new(true, false, false, []),
            ["qwen-turbo-latest"] = new(true, false, false, []),
            ["qwen3-235b-a22b"] = new(true, false, false, []),
            ["qwen3-32b"] = new(true, false, false, []),
            ["qwen3-30b-a3b"] = new(true, false, false, []),
            ["qwen3-14b"] = new(true, false, false, []),
            ["qwen3-next-80b-a3b-thinking"] = new(true, false, false, []),
            ["qwen3-235b-a22b-thinking-2507"] = new(true, false, false, []),
            ["qwen3-30b-a3b-thinking-2507"] = new(true, false, false, []),
            ["qwq-plus"] = new(true, false, false, []),
            ["qwq-plus-latest"] = new(true, false, false, []),
            ["qwq-32b"] = new(true, false, false, []),
            ["qwen-coder"] = new(true, false, false, []),
            ["qwen3-coder-plus"] = new(true, false, false, []),
            ["qwen3-coder-flash"] = new(true, false, false, []),
            ["kimi-k2.7-code"] = new(false, true, false, []),
            ["qwen3.6-max-preview"] = new(false, true, false, ReasoningEffortsUpToXhigh),
            ["qwen3.6-plus"] = new(false, true, false, ReasoningEffortsUpToXhigh),
            ["qwen3.6-plus-2026-04-02"] = new(false, true, false, ReasoningEffortsUpToXhigh),
            ["qwen3.7-flash"] = new(false, true, true, ReasoningEffortsUpToXhigh),
            ["qwen3.7-flash-2026-07-15"] = new(false, true, true, ReasoningEffortsUpToXhigh),
            ["qwen3.7-max-2026-05-17"] = new(false, true, true, ReasoningEffortsUpToXhigh),
            ["qwen3.7-max-2026-05-20"] = new(false, true, true, ReasoningEffortsUpToXhigh),
            ["qwen3.7-max-2026-06-08"] = new(false, true, true, ReasoningEffortsUpToXhigh),
            ["qwen3.7-max-preview"] = new(false, true, true, ReasoningEffortsUpToXhigh),
            ["qwen3.7-plus"] = new(false, true, true, ReasoningEffortsUpToXhigh),
            ["qwen3.7-plus-2026-05-26"] = new(false, true, true, ReasoningEffortsUpToXhigh),
            ["qwen3.8-flash"] = new(false, true, true, AllReasoningEfforts),
            ["qwen3.8-max"] = new(false, true, true, AllReasoningEfforts),
            ["qwen3.8-max-0902"] = new(false, true, true, AllReasoningEfforts),
            ["glm-5.3"] = new(false, false, false, ["low", "high", "max"]),
        };

    private static readonly Dictionary<string, AlibabaEmbeddingModelRow> EmbeddingModelDefinitions =
        new(StringComparer.Ordinal)
        {
            ["text-embedding-v4"] = new([64, 128, 256, 512, 768, 1024, 1536, 2048]),
            ["text-embedding-v3"] = new([512, 768, 1024]),
        };

    private static readonly Dictionary<string, AlibabaVideoModelRow> VideoModelDefinitions = new(
        StringComparer.Ordinal
    )
    {
        ["wan2.6-t2v"] = new("legacy", "t2v", "Yes", ["720P", "1080P"], "2-15s"),
        ["wan2.5-t2v-preview"] = new("legacy", "t2v", "Yes", ["480P", "720P", "1080P"], "5s, 10s"),
        ["wan2.7-t2v"] = new("wan27", "t2v", "Yes", ["720P", "1080P"], "2-15s"),
        ["wan2.7-t2v-2026-06-12"] = new("wan27", "t2v", "Yes", ["720P", "1080P"], "2-15s"),
        ["wan2.6-i2v"] = new("legacy", "i2v", "Yes", ["720P", "1080P"], "2-15s"),
        ["wan2.6-i2v-flash"] = new("legacy", "i2v", "Optional", ["720P", "1080P"], "2-15s"),
        ["wan2.6-r2v"] = new("legacy", "r2v", "Yes", ["720P", "1080P"], "2-10s"),
        ["wan2.6-r2v-flash"] = new("legacy", "r2v", "Optional", ["720P", "1080P"], "2-10s"),
        ["wan2.7-r2v"] = new(
            "wan27",
            "r2v",
            "Yes",
            ["720P", "1080P"],
            "2-10s (with video ref), 2-15s"
        ),
        ["wan2.7-r2v-2026-06-12"] = new(
            "wan27",
            "r2v",
            "Yes",
            ["720P", "1080P"],
            "2-10s (with video ref), 2-15s"
        ),
        ["wan3.0-video"] = new("wan3", "t2v", null, null, null),
        ["happywan"] = new("wan3", "t2v", "Optional", ["480P", "720P", "1080P"], "2-45s"),
        ["happywan-prime"] = new("wan3", "t2v", "Optional", ["480P", "720P", "1080P"], "2-45s"),
        ["happywan-prime-us"] = new("wan3", "t2v", "Optional", ["480P", "720P", "1080P"], "2-45s"),
    };

    /// <summary>
    /// Returns the entry of a listed language model ID from its row. Every other model ID uses the fallback for
    /// unlisted IDs. Maps to <c>getAlibabaLanguageModelEntry</c>.
    /// </summary>
    public static AlibabaLanguageModelEntry GetAlibabaLanguageModelEntry(string modelId)
    {
        return CreateLanguageModelEntry(
            LanguageModelDefinitions.TryGetValue(modelId, out var row)
                ? row
                : GetUnlistedLanguageModelRow(modelId)
        );
    }

    /// <summary>Maps to <c>getAlibabaEmbeddingModelEntry</c>.</summary>
    public static AlibabaEmbeddingModelEntry GetAlibabaEmbeddingModelEntry(string modelId)
    {
        return CreateEmbeddingModelEntry(
            EmbeddingModelDefinitions.TryGetValue(modelId, out var row) ? row : null
        );
    }

    /// <summary>Maps to <c>getAlibabaVideoModelEntry</c>.</summary>
    public static AlibabaVideoModelEntry GetAlibabaVideoModelEntry(string modelId)
    {
        return CreateVideoModelEntry(
            VideoModelDefinitions.TryGetValue(modelId, out var row)
                ? row
                : GetUnlistedVideoModelRow(modelId)
        );
    }

    // Maps a matrix row to its entry. Nothing here inspects the model ID.
    private static AlibabaLanguageModelEntry CreateLanguageModelEntry(AlibabaLanguageModelRow row)
    {
        var preserved = ModelCapability.From(row.PreservedThinking);
        return new AlibabaLanguageModelEntry(
            new AlibabaLanguageCapabilities
            {
                Inputs = new LanguageInputCapabilities
                {
                    Image = ModelCapability.Unknown,
                    Audio = ModelCapability.Unsupported,
                },
                ObjectGeneration = ModelCapability.Supported,
                Tools = new LanguageToolCapabilities
                {
                    Usage = ModelCapability.Supported,
                    Streaming = ModelCapability.Supported,
                },
                Reasoning = new AlibabaReasoningCapabilities
                {
                    Support = ModelCapability.Unknown,
                    Efforts = row.ReasoningEfforts is { Count: > 0 } ? row.ReasoningEfforts : null,
                    Preserved = row.PreservedThinking,
                    PortableEfforts = row.ReasoningEfforts,
                },
                Sampling = new LanguageSamplingCapabilities
                {
                    Temperature = ModelCapability.Supported,
                    TopP = ModelCapability.Supported,
                    Logprobs = ModelCapability.Unsupported,
                },
                StructuredOutput = new() { JsonSchema = row.JsonSchema },
            },
            new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
            {
                ["enableThinking"] = ModelCapability.Unknown,
                ["thinkingBudget"] = ModelCapability.Unknown,
                ["preserveThinking"] = preserved,
                ["parallelToolCalls"] = ModelCapability.Supported,
            }
        );
    }

    // Maps a matrix row to its entry. Without a row (the model ID is not listed) no embedding capabilities are
    // declared.
    private static AlibabaEmbeddingModelEntry CreateEmbeddingModelEntry(
        AlibabaEmbeddingModelRow? row
    )
    {
        var limits = new AlibabaEmbeddingRequestConfig(
            AlibabaEmbeddingLimits.MaxEmbeddingsPerCall,
            AlibabaEmbeddingLimits.SupportsParallelCalls
        );
        var providerOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal);
        foreach (var key in AlibabaProviderOptions.Embedding.Keys)
        {
            providerOptions[key] = ModelCapability.Supported;
        }

        return new AlibabaEmbeddingModelEntry(
            row is null
                ? null
                : new AlibabaEmbeddingCapabilities
                {
                    DefaultDimensions = 1024,
                    MaxEmbeddingsPerCall = limits.MaxEmbeddingsPerCall,
                    SupportsParallelCalls = limits.SupportsParallelCalls,
                    CustomDimensions = ModelCapability.Supported,
                    Dimensions = row.Dimensions,
                },
            providerOptions,
            limits
        );
    }

    // Resolves a language model ID that is not listed in the matrix to a row.
    private static AlibabaLanguageModelRow GetUnlistedLanguageModelRow(string modelId)
    {
        var jsonSchema = false;
        foreach (var prefix in UnlistedJsonSchemaModelPrefixes)
        {
            if (modelId == prefix || modelId.StartsWith(prefix + "-", StringComparison.Ordinal))
            {
                jsonSchema = true;
                break;
            }
        }

        IReadOnlyList<string>? efforts = null;
        if (
            UnlistedThinkingBudgetModelPrefixes.Any(prefix =>
                modelId.StartsWith(prefix, StringComparison.Ordinal)
            )
        )
        {
            efforts = [];
        }
        else if (
            UnlistedReasoningEffortsUpToXhighModelPrefixes.Any(prefix =>
                modelId == prefix || modelId.StartsWith(prefix + "-", StringComparison.Ordinal)
            )
        )
        {
            efforts = ReasoningEffortsUpToXhigh;
        }

        return new AlibabaLanguageModelRow(false, false, jsonSchema, efforts);
    }

    // Maps a matrix row to its entry. Nothing here inspects the model ID.
    private static AlibabaVideoModelEntry CreateVideoModelEntry(AlibabaVideoModelRow row)
    {
        var mode = row.Mode;
        var protocol = row.Protocol;
        var latest = protocol == "wan3";
        var tiered = protocol != "legacy";
        var wan27 = protocol == "wan27";
        var aspectRatio = latest || (wan27 && mode != "i2v");

        var providerOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal);
        foreach (var key in AlibabaProviderOptions.Video.Keys)
        {
            providerOptions[key] = ModelCapability.Supported;
        }

        providerOptions["shotType"] = ModelCapability.From(!tiered);
        providerOptions["audio"] = ModelCapability.From(!wan27);
        providerOptions["media"] = ModelCapability.From(tiered);
        providerOptions["ratio"] = ModelCapability.From(aspectRatio);
        providerOptions["referenceTaskType"] = ModelCapability.From(latest);
        providerOptions["returnLastFrame"] = ModelCapability.From(latest);
        providerOptions["outputFormat"] = ModelCapability.From(latest);
        providerOptions["referenceUrls"] = ModelCapability.When(
            "Reference-to-video generation using the legacy media protocol."
        );

        return new AlibabaVideoModelEntry(
            new AlibabaVideoCapabilities
            {
                Inputs = new VideoInputCapabilities
                {
                    Text = ModelCapability.Supported,
                    Image = ModelCapability.From(latest || mode == "i2v"),
                    FirstFrame = ModelCapability.From(
                        latest || mode == "i2v" || (wan27 && mode == "r2v")
                    ),
                    LastFrame = ModelCapability.From(latest),
                    ReferenceImage = ModelCapability.From(latest || mode == "r2v"),
                    ReferenceVideo = ModelCapability.From(latest || mode == "r2v"),
                },
                GenerateAudio = ModelCapability.Supported,
                AspectRatio = ModelCapability.From(aspectRatio),
                Resolution = ModelCapability.Supported,
                Duration = ModelCapability.Supported,
                Fps = ModelCapability.Unsupported,
                Seed = ModelCapability.Supported,
                MaxVideosPerCall = 1,
                AudioMode = row.AudioMode,
                ResolutionTiers = row.ResolutionTiers,
                DurationRange = row.DurationRange,
            },
            providerOptions,
            new AlibabaVideoRequestConfig(mode, protocol)
        );
    }

    /// <summary>The documented language model IDs. Maps to <c>DocumentedLanguageModelId</c>.</summary>
    internal static IReadOnlyList<string> DocumentedLanguageModelIds()
    {
        var ids = new List<string>();
        foreach (var pair in LanguageModelDefinitions)
        {
            if (pair.Value.Documented)
            {
                ids.Add(pair.Key);
            }
        }

        return ids;
    }

    /// <summary>The embedding model IDs. Maps to <c>keyof typeof embeddingModelDefinitions</c>.</summary>
    internal static IReadOnlyList<string> EmbeddingModelIds()
    {
        return [.. EmbeddingModelDefinitions.Keys];
    }

    /// <summary>The video model IDs. Maps to <c>keyof typeof videoModelDefinitions</c>.</summary>
    internal static IReadOnlyList<string> VideoModelIds()
    {
        return [.. VideoModelDefinitions.Keys];
    }

    private static IReadOnlyDictionary<string, AlibabaModelEntry> BuildEntries()
    {
        var entries = new Dictionary<string, AlibabaModelEntry>(StringComparer.Ordinal);
        foreach (var id in AlibabaModelIds.Language)
        {
            entries[id] = new AlibabaModelEntry { Language = GetAlibabaLanguageModelEntry(id) };
        }

        foreach (var id in EmbeddingModelDefinitions.Keys)
        {
            entries[id] = new AlibabaModelEntry { Embedding = GetAlibabaEmbeddingModelEntry(id) };
        }

        foreach (var id in VideoModelDefinitions.Keys)
        {
            entries[id] = new AlibabaModelEntry { Video = GetAlibabaVideoModelEntry(id) };
        }

        return entries;
    }

    // Resolves a video model ID that is not listed in the matrix to a row, from the mode and the
    // version that the model ID names.
    private static AlibabaVideoModelRow GetUnlistedVideoModelRow(string modelId)
    {
        return new AlibabaVideoModelRow(
            GetUnlistedVideoProtocol(modelId),
            modelId.Contains("-i2v") ? "i2v"
                : modelId.Contains("-r2v") ? "r2v"
                : "t2v",
            null,
            null,
            null
        );
    }

    private static string GetUnlistedVideoProtocol(string modelId)
    {
        // `wanx` is the older id prefix (e.g. `wanx2.1-t2v-turbo`).
        var version = VersionPattern.Match(modelId);
        if (version.Success)
        {
            var major = double.Parse(version.Groups[1].Value, CultureInfo.InvariantCulture);
            var minor = version.Groups[2].Success
                ? double.Parse(version.Groups[2].Value, CultureInfo.InvariantCulture)
                : 0;
            if (major < 2 || (major == 2 && minor < 7))
            {
                return "legacy";
            }

            if (major == 2)
            {
                return "wan27";
            }
        }

        // Unrecognized IDs inherit the latest all-in-one media protocol.
        return "wan3";
    }
}
