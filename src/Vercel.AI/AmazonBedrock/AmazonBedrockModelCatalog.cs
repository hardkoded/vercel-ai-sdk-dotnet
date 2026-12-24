// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;
using Vercel.AI.Anthropic;
using Effort = Vercel.AI.AmazonBedrock.AmazonBedrockReasoningEffortField;
using FunctionTools = Vercel.AI.AmazonBedrock.AmazonBedrockFunctionTools;
using IdFormat = Vercel.AI.AmazonBedrock.AmazonBedrockToolCallIdFormat;
using Rejected = Vercel.AI.AmazonBedrock.AmazonBedrockRejectedSetting;

namespace Vercel.AI.AmazonBedrock;

/// <summary>
/// The request field that carries a reasoning effort. Maps to <c>AmazonBedrockReasoningEffortField</c>.
/// </summary>
internal enum AmazonBedrockReasoningEffortField
{
    /// <summary>It is not known whether the model reasons. Upstream <c>'unknown'</c>.</summary>
    Unknown,

    /// <summary>Sent as a nested <c>reasoning.effort</c>, with any effort. Upstream <c>'reasoning.effort'</c>.</summary>
    ReasoningEffort,

    /// <summary>
    /// Sent as a nested <c>reasoning.effort</c> of low, medium, high, xhigh, or max. Reasoning cannot be turned off.
    /// Upstream <c>'reasoning.effort:low-max'</c>.
    /// </summary>
    ReasoningEffortLowMax,

    /// <summary>Sent as a flat <c>reasoning_effort</c> of low, medium, or high. Upstream <c>'reasoning_effort'</c>.</summary>
    ReasoningEffortFlat,

    /// <summary>
    /// Sent as <c>reasoningConfig.maxReasoningEffort</c> of low, medium, or high. Reasoning is off unless an effort
    /// is sent. Upstream <c>'reasoningConfig'</c>.
    /// </summary>
    ReasoningConfig,
}

/// <summary>A call setting that a model rejects on the Converse API. Maps to <c>AmazonBedrockRejectedSetting</c>.</summary>
[Flags]
internal enum AmazonBedrockRejectedSetting
{
    None = 0,
    Temperature = 1,
    TopP = 2,
    StopSequences = 4,
    All = Temperature | TopP | StopSequences,
}

/// <summary>Whether a model is a Claude model. Maps to the <c>claude</c> cell of a language model row.</summary>
internal enum AmazonBedrockClaude
{
    /// <summary>Not a Claude model.</summary>
    No,

    /// <summary>A Claude model.</summary>
    Yes,

    /// <summary>
    /// An application inference profile, which does not name its model. It is treated as a Claude model when a
    /// reasoning budget is set.
    /// </summary>
    Unknown,
}

/// <summary>Tool call id format of a model. Maps to <c>toolCallIdFormat</c>.</summary>
internal enum AmazonBedrockToolCallIdFormat
{
    /// <summary>Upstream <c>'any'</c>.</summary>
    Any,

    /// <summary>Tool call ids must be 9 alphanumeric characters. Upstream <c>'mistral'</c>.</summary>
    Mistral,
}

/// <summary>What a model supports for function tools. Maps to <c>functionTools</c>.</summary>
internal enum AmazonBedrockFunctionTools
{
    /// <summary>Not documented. Upstream <c>'unknown'</c>.</summary>
    Unknown,

    /// <summary>The model does not call function tools. Upstream <c>false</c>.</summary>
    None,

    /// <summary>The model calls function tools. Upstream <c>[]</c>.</summary>
    Tools,

    /// <summary>The model also calls tools in a streamed response. Upstream <c>['streaming']</c>.</summary>
    Streaming,
}

/// <summary>
/// One row of the language model matrix. A row is either a Claude model or another model, and has the cells of that
/// kind only. Maps to <c>AmazonBedrockLanguageModelRow</c>.
/// </summary>
internal sealed class AmazonBedrockLanguageModelRow
{
    public ModelCapability Image { get; init; } = default!;

    public ModelCapability ObjectGeneration { get; init; } = default!;

    public AmazonBedrockFunctionTools FunctionTools { get; init; } = default!;

    public AmazonBedrockClaude Claude { get; init; } = default!;

    /// <summary>Model ID in the Anthropic provider that this model extends. Claude cells.</summary>
    public string? AnthropicModelId { get; init; }

    /// <summary>Bedrock accepts <c>strict</c> on the tools of this model. Claude cells.</summary>
    public bool StrictTools { get; init; }

    /// <summary>Bedrock accepts native structured output for this model. Claude cells.</summary>
    public bool NativeStructuredOutput { get; init; }

    /// <summary>Accepts the <c>thinking</c> field. Claude 3.5 and earlier reject it. Claude cells.</summary>
    public bool ThinkingField { get; init; }

    public AmazonBedrockReasoningEffortField ReasoningEffort { get; init; }

    /// <summary>Call settings that the model rejects. They are removed from the request with a warning.</summary>
    public AmazonBedrockRejectedSetting RejectedSettings { get; init; }

    public AmazonBedrockToolCallIdFormat ToolCallIdFormat { get; init; }
}

/// <summary>Request behavior of a language model. Maps to <c>LanguageRequestConfig</c>.</summary>
internal sealed class AmazonBedrockLanguageRequestConfig
{
    public AmazonBedrockClaude Claude { get; init; } = default!;

    public string AnthropicModelId { get; init; } = default!;

    public bool ThinkingField { get; init; } = default!;

    public AmazonBedrockReasoningEffortField ReasoningEffort { get; init; } = default!;

    public AmazonBedrockRejectedSetting RejectedSettings { get; init; } = default!;

    public AmazonBedrockToolCallIdFormat ToolCallIdFormat { get; init; } = default!;
}

/// <summary>An entry of a language model. Maps to <c>LanguageEntry</c>.</summary>
internal sealed class AmazonBedrockLanguageModelEntry
{
    public LanguageCapabilities Language { get; init; } = default!;

    /// <summary>Upstream <c>capabilities.language.tools.strict</c>.</summary>
    public bool StrictTools { get; init; } = default!;

    /// <summary>Upstream <c>capabilities.language.structuredOutput.native</c>.</summary>
    public bool NativeStructuredOutput { get; init; } = default!;

    /// <summary>Upstream <c>requestConfig.language</c>.</summary>
    public AmazonBedrockLanguageRequestConfig RequestConfig { get; init; } = default!;
}

/// <summary>The capabilities of an Amazon Bedrock image model. Maps to the <c>image</c> capabilities of a <c>ModelEntry</c>.</summary>
internal sealed class AmazonBedrockImageModelEntry
{
    public AmazonBedrockImageModelEntry(
        int? maxImagesPerCall,
        ModelCapability fileInput,
        ModelCapability maskInput
    )
    {
        MaxImagesPerCall = maxImagesPerCall;
        FileInput = fileInput;
        MaskInput = maskInput;
    }

    public int? MaxImagesPerCall { get; }

    public ModelCapability FileInput { get; }

    public ModelCapability MaskInput { get; }
}

/// <summary>One row of the embedding model matrix. Maps to <c>AmazonBedrockEmbeddingModelRow</c>.</summary>
internal sealed record AmazonBedrockEmbeddingModelRow(
    AmazonBedrockEmbeddingModelFamily Family,
    int DefaultDimensions,
    bool CustomDimensions
);

/// <summary>
/// One row of the matrix for the native Anthropic endpoint, whose capabilities are distinct from those of the
/// Converse API. <c>Documented</c> false keeps a known model ID out of the catalog. Maps to
/// <c>AmazonBedrockAnthropicModelRow</c>.
/// </summary>
internal sealed record AmazonBedrockAnthropicModelRow(
    bool Documented,
    ModelCapability ComputerUse,
    ModelCapability Reasoning
);

/// <summary>Path of the Mantle endpoint that serves a model. Maps to <c>AmazonBedrockMantleRoute</c>.</summary>
internal enum AmazonBedrockMantleRoute
{
    /// <summary>Upstream <c>'openai/v1'</c>.</summary>
    OpenAiV1,

    /// <summary>Upstream <c>'v1'</c>.</summary>
    V1,
}

/// <summary>One row of the Mantle model matrix. Every model has Chat Completions. Maps to <c>AmazonBedrockMantleModelRow</c>.</summary>
internal sealed record AmazonBedrockMantleModelRow(bool Responses, AmazonBedrockMantleRoute Route);

/// <summary>Tool capabilities of a Claude model on the native Anthropic endpoint.</summary>
internal sealed class AmazonBedrockToolCapabilities : LanguageToolCapabilities
{
    /// <summary>Upstream <c>tools.computerUse</c>.</summary>
    public ModelCapability ComputerUse { get; init; } = ModelCapability.Unknown;
}

/// <summary>Upstream <c>language.endpoints</c> of a Mantle model.</summary>
internal sealed class AmazonBedrockMantleEndpoints
{
    /// <summary>Upstream <c>chatCompletions</c>.</summary>
    public ModelCapability ChatCompletions { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>responses</c>.</summary>
    public ModelCapability Responses { get; init; } = ModelCapability.Unknown;
}

/// <summary>Language capabilities of a Mantle model, with the endpoints that serve it.</summary>
internal sealed class AmazonBedrockMantleLanguageCapabilities : LanguageCapabilities
{
    /// <summary>Upstream <c>endpoints</c>.</summary>
    public AmazonBedrockMantleEndpoints Endpoints { get; init; } = new();
}

/// <summary>Options under <c>amazonBedrock</c>. Maps to <c>amazonBedrockProviderOptions</c>.</summary>
internal static class AmazonBedrockProviderOptions
{
    /// <summary>Language options, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["structuredOutputMode"] = new("Select native structured output or JSON tools."),
            ["additionalModelRequestFields"] = new("Additional model-specific inference fields."),
            ["reasoningConfig"] = new("Thinking mode, budget, effort, and display."),
            ["anthropicBeta"] = new("Anthropic beta features to enable."),
            ["serviceTier"] = new("Request service tier."),
            ["requestMetadata"] = new("Invocation logging and cost attribution metadata."),
        };

    /// <summary>Embedding options, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Embedding =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["dimensions"] = new("Titan v2 output dimensions."),
            ["normalize"] = new("Normalize Titan v2 embeddings."),
            ["embeddingDimension"] = new("Nova output dimensions."),
            ["embeddingPurpose"] = new("Nova embedding purpose."),
            ["inputType"] = new("Cohere embedding input type."),
            ["truncate"] = new("Cohere or Nova truncation mode."),
            ["outputDimension"] = new("Cohere v4 output dimensions."),
        };

    /// <summary>Image options, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["quality"] = new("Image quality."),
            ["negativeText"] = new("Content to avoid."),
            ["cfgScale"] = new("Prompt adherence scale."),
            ["style"] = new("Image generation style."),
            ["taskType"] = new(
                "Generation, variation, inpainting, outpainting, or background removal."
            ),
            ["maskPrompt"] = new("Text describing the region to mask."),
            ["outPaintingMode"] = new("Outpainting mode."),
            ["similarityStrength"] = new("Similarity to reference images."),
        };

    /// <summary>Reranking options, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Reranking =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["nextToken"] = new("Pagination token."),
            ["additionalModelRequestFields"] = new("Additional model-specific reranking fields."),
        };
}

/// <summary>Known Amazon Bedrock model IDs, derived from the matrices used to build the catalog. Maps to <c>AmazonBedrockModelIds</c>.</summary>
public static class AmazonBedrockModelIds
{
    /// <summary>Known language model IDs. Maps to <c>AmazonBedrockModelIds['language']</c>.</summary>
    public static IReadOnlyList<string> Language { get; } =
    [.. AmazonBedrockModelCatalog.ListedLanguageModelIds];

    /// <summary>Known embedding model IDs. Maps to <c>AmazonBedrockModelIds['embedding']</c>.</summary>
    public static IReadOnlyList<string> Embedding { get; } =
    [.. AmazonBedrockModelCatalog.ListedEmbeddingModelIds];

    /// <summary>Known reranking model IDs. Maps to <c>AmazonBedrockModelIds['reranking']</c>.</summary>
    public static IReadOnlyList<string> Reranking { get; } =
    [.. AmazonBedrockModelCatalog.ListedRerankingModelIds];

    /// <summary>Known image model IDs. Maps to <c>AmazonBedrockModelIds['image']</c>.</summary>
    public static IReadOnlyList<string> Image { get; } = ["amazon.nova-canvas-v1:0"];

    /// <summary>Known models of the native Anthropic endpoint. Maps to <c>AmazonBedrockModelIds['anthropic']</c>.</summary>
    public static IReadOnlyList<string> Anthropic { get; } =
    [.. AmazonBedrockModelCatalog.ListedAnthropicModelIds];

    /// <summary>Known Mantle chat model IDs. Maps to <c>AmazonBedrockModelIds['mantleChat']</c>.</summary>
    public static IReadOnlyList<string> MantleChat { get; } =
    [.. AmazonBedrockModelCatalog.ListedMantleModelIds];

    /// <summary>Known Mantle Responses model IDs. Maps to <c>AmazonBedrockModelIds['mantleResponses']</c>.</summary>
    public static IReadOnlyList<string> MantleResponses { get; } =
    [.. AmazonBedrockModelCatalog.ListedMantleResponsesModelIds];
}

/// <summary>Model catalog of the Amazon Bedrock provider. Maps to <c>amazon-bedrock-model-catalog.ts</c>.</summary>
internal static class AmazonBedrockModelCatalog
{
    internal static IEnumerable<string> ListedLanguageModelIds => LanguageModelDefinitions.Keys;

    internal static IEnumerable<string> ListedEmbeddingModelIds => EmbeddingModelDefinitions.Keys;

    internal static IEnumerable<string> ListedRerankingModelIds => RerankingModelIds;

    internal static IEnumerable<string> ListedAnthropicModelIds => AnthropicModelDefinitions.Keys;

    internal static IEnumerable<string> ListedMantleModelIds => MantleModelDefinitions.Keys;

    internal static IEnumerable<string> ListedMantleResponsesModelIds =>
        MantleModelDefinitions.Where(p => p.Value.Responses).Select(p => p.Key);

    private static readonly ModelCapability Yes = ModelCapability.Supported;
    private static readonly ModelCapability No = ModelCapability.Unsupported;
    private static readonly ModelCapability Unk = ModelCapability.Unknown;

    private static readonly AmazonBedrockImageModelEntry NovaCanvas = new(
        5,
        ModelCapability.Supported,
        ModelCapability.Supported
    );

    private static readonly AmazonBedrockImageModelEntry UnknownImageModel = new(
        null,
        ModelCapability.Unknown,
        ModelCapability.Unknown
    );

    // Legacy Claude models do not accept the thinking field.
    private static readonly Regex LegacyThinkingClaude = new(
        @"claude-(?:instant|v?2|3-(?:5-)?(?:haiku|sonnet|opus))(?=[-.:]|\z)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private static readonly Regex LegacyClaude = new(
        @"claude-(?:instant|v?2|3)(?=[-.:]|\z)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    // Claude 4 minor-version ids historically accept additional suffixes.
    private static readonly Regex Claude4MinorVersion = new(
        @"claude-[a-z]+-4-\d{1,2}(?=[-.:]|\z)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    // Other aliases must end at a version, release date, or Bedrock revision.
    private static readonly Regex ClaudeAlias = new(
        @"(claude-[a-z]+-\d+(?:-\d{1,2})?)(?:-\d{8})?(?:-v\d+)?(?=[:.]|\z)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    // Mantle model IDs served on the OpenAI route.
    private static readonly Regex OpenAiRouteModelId = new(
        @"^(?:openai\.gpt-(?!oss-)|google\.gemma-4|xai\.)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private static readonly Regex OpenAiModelId = new(
        @"^(?:[^.]+\.)?(openai\..+)\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    // Claude models by name, for unlisted ids that name one of them with another regional prefix, release date, or
    // Bedrock revision.
    private static readonly Dictionary<
        string,
        (bool StrictTools, bool NativeStructuredOutput)
    > UnlistedClaudeStructuredOutput = new(StringComparer.Ordinal)
    {
        ["claude-opus-4"] = StrictToolsAndNativeOutput,
        ["claude-sonnet-4"] = StrictToolsAndNativeOutput,
        ["claude-opus-4-1"] = StrictToolsAndNativeOutput,
        ["claude-opus-4-5"] = StrictToolsAndNativeOutput,
        ["claude-sonnet-4-5"] = StrictToolsAndNativeOutput,
        ["claude-haiku-4-5"] = StrictToolsOnly,
        ["claude-opus-4-6"] = StrictToolsAndNativeOutput,
        ["claude-sonnet-4-6"] = StrictToolsOnly,
        ["claude-opus-4-7"] = NoStrictToolsOrNativeOutput,
        ["claude-opus-4-8"] = NoStrictToolsOrNativeOutput,
        ["claude-opus-5"] = StrictToolsAndNativeOutput,
        ["claude-sonnet-5"] = StrictToolsAndNativeOutput,
        ["claude-opus-5-6"] = StrictToolsAndNativeOutput,
        ["claude-opus-5-5"] = StrictToolsAndNativeOutput,
        ["claude-sonnet-5-6"] = StrictToolsAndNativeOutput,
        ["claude-sonnet-5-5"] = StrictToolsAndNativeOutput,
        ["claude-haiku-5-5"] = StrictToolsAndNativeOutput,
        ["claude-fable-5"] = NoStrictToolsOrNativeOutput,
        ["claude-fable-5-1"] = NoStrictToolsOrNativeOutput,
        ["claude-fable-5-2"] = NoStrictToolsOrNativeOutput,
    };

    /// <summary>
    /// Language model matrix: model IDs by capability. To add a model, add a row and fill in every column. Maps to
    /// <c>languageModelDefinitions</c>.
    /// </summary>
    private static readonly Dictionary<
        string,
        AmazonBedrockLanguageModelRow
    > LanguageModelDefinitions = new(StringComparer.Ordinal)
    {
        ["amazon.titan-tg1-large"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["amazon.titan-text-express-v1"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["anthropic.claude-v2"] = Claude(
            No,
            No,
            FunctionTools.None,
            "claude-2.0",
            true,
            true,
            false
        ),
        ["anthropic.claude-v2:1"] = Claude(
            No,
            No,
            FunctionTools.None,
            "claude-2.1",
            true,
            true,
            false
        ),
        ["anthropic.claude-instant-v1"] = Claude(
            No,
            No,
            FunctionTools.None,
            "claude-instant-1.2",
            true,
            true,
            false
        ),
        ["anthropic.claude-sonnet-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-sonnet-5",
            true,
            true,
            true
        ),
        ["anthropic.claude-sonnet-5-6"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-sonnet-5-6",
            true,
            true,
            true
        ),
        ["anthropic.claude-sonnet-5-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-sonnet-5-5",
            true,
            true,
            true
        ),
        ["anthropic.claude-haiku-5-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-haiku-5-5",
            true,
            true,
            true
        ),
        ["anthropic.claude-fable-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-fable-5",
            false,
            false,
            true
        ),
        ["anthropic.claude-fable-5-1"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-fable-5-1",
            false,
            false,
            true
        ),
        ["anthropic.claude-fable-5-2"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-fable-5-2",
            false,
            false,
            true
        ),
        ["anthropic.claude-opus-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-5",
            true,
            true,
            true
        ),
        ["anthropic.claude-opus-5-6"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-5-6",
            true,
            true,
            true
        ),
        ["anthropic.claude-opus-5-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-5-5",
            true,
            true,
            true
        ),
        ["anthropic.claude-opus-4-8"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-4-8",
            false,
            false,
            true
        ),
        ["anthropic.claude-opus-4-7"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-4-7",
            false,
            false,
            true
        ),
        ["anthropic.claude-opus-4-6-v1"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-4-6",
            true,
            true,
            true
        ),
        ["anthropic.claude-sonnet-4-6-v1"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-sonnet-4-6",
            true,
            false,
            true
        ),
        ["anthropic.claude-opus-4-5-20251101-v1:0"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-4-5-20251101",
            true,
            true,
            true
        ),
        ["anthropic.claude-haiku-4-5-20251001-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-haiku-4-5-20251001",
            true,
            false,
            true
        ),
        ["anthropic.claude-sonnet-4-5-20250929-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-sonnet-4-5-20250929",
            true,
            true,
            true
        ),
        ["anthropic.claude-sonnet-4-20250514-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-sonnet-4-20250514",
            true,
            true,
            true
        ),
        ["anthropic.claude-opus-4-20250514-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-opus-4-20250514",
            true,
            true,
            true
        ),
        ["anthropic.claude-opus-4-1-20250805-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-opus-4-1-20250805",
            true,
            true,
            true
        ),
        ["anthropic.claude-3-7-sonnet-20250219-v1:0"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-3-7-sonnet-20250219",
            true,
            true,
            true
        ),
        ["anthropic.claude-3-5-sonnet-20240620-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-3-5-sonnet-20240620",
            true,
            true,
            false
        ),
        ["anthropic.claude-3-5-sonnet-20241022-v2:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-3-5-sonnet-20241022",
            true,
            true,
            false
        ),
        ["anthropic.claude-3-5-haiku-20241022-v1:0"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-3-5-haiku-20241022",
            true,
            true,
            false
        ),
        ["anthropic.claude-3-sonnet-20240229-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-3-sonnet-20240229",
            true,
            true,
            false
        ),
        ["anthropic.claude-3-haiku-20240307-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-3-haiku-20240307",
            true,
            true,
            false
        ),
        ["anthropic.claude-3-opus-20240229-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-3-opus-20240229",
            true,
            true,
            false
        ),
        ["cohere.command-text-v14"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["cohere.command-light-text-v14"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["cohere.command-r-v1:0"] = Converse(
            No,
            No,
            FunctionTools.Tools,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["cohere.command-r-plus-v1:0"] = Converse(
            No,
            No,
            FunctionTools.Tools,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["meta.llama3-70b-instruct-v1:0"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["meta.llama3-8b-instruct-v1:0"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["meta.llama3-1-405b-instruct-v1:0"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["meta.llama3-1-70b-instruct-v1:0"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["meta.llama3-1-8b-instruct-v1:0"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["meta.llama3-2-11b-instruct-v1:0"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["meta.llama3-2-1b-instruct-v1:0"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["meta.llama3-2-3b-instruct-v1:0"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["meta.llama3-2-90b-instruct-v1:0"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["mistral.mistral-7b-instruct-v0:2"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Mistral
        ),
        ["mistral.mixtral-8x7b-instruct-v0:1"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Mistral
        ),
        ["mistral.mistral-large-2402-v1:0"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Mistral
        ),
        ["mistral.mistral-small-2402-v1:0"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Mistral
        ),
        ["openai.gpt-oss-120b-1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.ReasoningEffortFlat,
            Rejected.StopSequences,
            IdFormat.Any
        ),
        ["openai.gpt-oss-20b-1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.ReasoningEffortFlat,
            Rejected.StopSequences,
            IdFormat.Any
        ),
        ["amazon.titan-text-lite-v1"] = Converse(
            No,
            No,
            FunctionTools.None,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.amazon.nova-premier-v1:0"] = Converse(
            Yes,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.amazon.nova-pro-v1:0"] = Converse(
            Yes,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.amazon.nova-micro-v1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.amazon.nova-lite-v1:0"] = Converse(
            Yes,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.anthropic.claude-3-sonnet-20240229-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-3-sonnet-20240229",
            true,
            true,
            false
        ),
        ["us.anthropic.claude-3-opus-20240229-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-3-opus-20240229",
            true,
            true,
            false
        ),
        ["us.anthropic.claude-3-haiku-20240307-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-3-haiku-20240307",
            true,
            true,
            false
        ),
        ["us.anthropic.claude-3-5-sonnet-20240620-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-3-5-sonnet-20240620",
            true,
            true,
            false
        ),
        ["us.anthropic.claude-3-5-haiku-20241022-v1:0"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-3-5-haiku-20241022",
            true,
            true,
            false
        ),
        ["us.anthropic.claude-3-5-sonnet-20241022-v2:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-3-5-sonnet-20241022",
            true,
            true,
            false
        ),
        ["us.anthropic.claude-3-7-sonnet-20250219-v1:0"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-3-7-sonnet-20250219",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-sonnet-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-sonnet-5",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-sonnet-5-6"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-sonnet-5-6",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-sonnet-5-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-sonnet-5-5",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-haiku-5-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-haiku-5-5",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-fable-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-fable-5",
            false,
            false,
            true
        ),
        ["us.anthropic.claude-fable-5-1"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-fable-5-1",
            false,
            false,
            true
        ),
        ["us.anthropic.claude-fable-5-2"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-fable-5-2",
            false,
            false,
            true
        ),
        ["us.anthropic.claude-opus-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-5",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-opus-5-6"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-5-6",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-opus-5-5"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-5-5",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-opus-4-8"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-4-8",
            false,
            false,
            true
        ),
        ["us.anthropic.claude-opus-4-7"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-4-7",
            false,
            false,
            true
        ),
        ["us.anthropic.claude-opus-4-6-v1"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-4-6",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-sonnet-4-6-v1"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-sonnet-4-6",
            true,
            false,
            true
        ),
        ["us.anthropic.claude-opus-4-5-20251101-v1:0"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-opus-4-5-20251101",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-sonnet-4-5-20250929-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-sonnet-4-5-20250929",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-sonnet-4-20250514-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-sonnet-4-20250514",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-opus-4-20250514-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-opus-4-20250514",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-opus-4-1-20250805-v1:0"] = Claude(
            Yes,
            Yes,
            FunctionTools.Streaming,
            "claude-opus-4-1-20250805",
            true,
            true,
            true
        ),
        ["us.anthropic.claude-haiku-4-5-20251001-v1:0"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-haiku-4-5-20251001",
            true,
            false,
            true
        ),
        ["global.anthropic.claude-fable-5-1"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-fable-5-1",
            false,
            false,
            true
        ),
        ["global.anthropic.claude-fable-5-2"] = Claude(
            Unk,
            Unk,
            FunctionTools.Unknown,
            "claude-fable-5-2",
            false,
            false,
            true
        ),
        ["us.meta.llama3-2-11b-instruct-v1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.meta.llama3-2-3b-instruct-v1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.meta.llama3-2-90b-instruct-v1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.meta.llama3-2-1b-instruct-v1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.meta.llama3-1-8b-instruct-v1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.meta.llama3-1-70b-instruct-v1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.meta.llama3-3-70b-instruct-v1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.deepseek.r1-v1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.mistral.pixtral-large-2502-v1:0"] = Converse(
            Yes,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Mistral
        ),
        ["us.meta.llama4-scout-17b-instruct-v1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.meta.llama4-maverick-17b-instruct-v1:0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.Unknown,
            Rejected.None,
            IdFormat.Any
        ),
        ["amazon.nova-2-lite-v1:0"] = Converse(
            Unk,
            Unk,
            FunctionTools.Unknown,
            Effort.ReasoningConfig,
            Rejected.None,
            IdFormat.Any
        ),
        ["us.amazon.ergo-1.0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.ReasoningEffortLowMax,
            Rejected.All,
            IdFormat.Any
        ),
        ["global.amazon.ergo-1.0"] = Converse(
            No,
            Yes,
            FunctionTools.Streaming,
            Effort.ReasoningEffortLowMax,
            Rejected.All,
            IdFormat.Any
        ),
    };

    // Language model entries. A row of another model resolves its Claude cells with the fallback.
    private static readonly Dictionary<
        string,
        AmazonBedrockLanguageModelEntry
    > ListedLanguageModelEntries = LanguageModelDefinitions.ToDictionary(
        pair => pair.Key,
        pair => CreateLanguageModelEntry(pair.Key, pair.Value),
        StringComparer.Ordinal
    );

    private static (bool StrictTools, bool NativeStructuredOutput) StrictToolsAndNativeOutput =>
        (true, true);

    private static (bool StrictTools, bool NativeStructuredOutput) StrictToolsOnly => (true, false);

    private static (bool StrictTools, bool NativeStructuredOutput) NoStrictToolsOrNativeOutput =>
        (false, false);

    /// <summary>
    /// Returns the entry of a listed language model ID from its row. Every other model ID uses the fallback for
    /// unlisted IDs. Maps to <c>getAmazonBedrockLanguageModelEntry</c>.
    /// </summary>
    public static AmazonBedrockLanguageModelEntry GetAmazonBedrockLanguageModelEntry(string modelId)
    {
        return ListedLanguageModelEntries.TryGetValue(modelId, out var entry)
            ? entry
            : CreateLanguageModelEntry(modelId, GetUnlistedLanguageModelRow(modelId));
    }

    /// <summary>Returns the entry of an image model. Maps to <c>getAmazonBedrockImageModelEntry</c>.</summary>
    public static AmazonBedrockImageModelEntry GetAmazonBedrockImageModelEntry(string modelId)
    {
        return modelId == "amazon.nova-canvas-v1:0" ? NovaCanvas : UnknownImageModel;
    }

    private static AmazonBedrockLanguageModelRow Claude(
        ModelCapability image,
        ModelCapability objectGeneration,
        AmazonBedrockFunctionTools functionTools,
        string anthropicModelId,
        bool strictTools,
        bool nativeStructuredOutput,
        bool thinkingField
    ) =>
        new()
        {
            Image = image,
            ObjectGeneration = objectGeneration,
            FunctionTools = functionTools,
            Claude = AmazonBedrockClaude.Yes,
            AnthropicModelId = anthropicModelId,
            StrictTools = strictTools,
            NativeStructuredOutput = nativeStructuredOutput,
            ThinkingField = thinkingField,
        };

    private static AmazonBedrockLanguageModelRow Converse(
        ModelCapability image,
        ModelCapability objectGeneration,
        AmazonBedrockFunctionTools functionTools,
        AmazonBedrockReasoningEffortField reasoningEffort,
        AmazonBedrockRejectedSetting rejectedSettings,
        AmazonBedrockToolCallIdFormat toolCallIdFormat
    ) =>
        new()
        {
            Image = image,
            ObjectGeneration = objectGeneration,
            FunctionTools = functionTools,
            Claude = AmazonBedrockClaude.No,
            ReasoningEffort = reasoningEffort,
            RejectedSettings = rejectedSettings,
            ToolCallIdFormat = toolCallIdFormat,
        };

    /// <summary>
    /// Maps a matrix row to its entry. The capabilities of a Claude model come from the Anthropic model that the
    /// row extends. Maps to <c>createLanguageModelEntry</c>.
    /// </summary>
    private static AmazonBedrockLanguageModelEntry CreateLanguageModelEntry(
        string modelId,
        AmazonBedrockLanguageModelRow row
    )
    {
        // A row of another model has no Claude cells. They are still needed when the Anthropic model family
        // setting treats the model as a Claude model, and are then resolved like those of an unlisted model ID.
        var isClaude = row.Claude == AmazonBedrockClaude.Yes;
        var claude = isClaude ? row : GetUnlistedClaudeCells(modelId);
        // A Claude model has nothing rejected or normalized.
        var reasoningEffort = isClaude
            ? AmazonBedrockReasoningEffortField.Unknown
            : row.ReasoningEffort;
        var rejectedSettings = isClaude ? AmazonBedrockRejectedSetting.None : row.RejectedSettings;
        var toolCallIdFormat = isClaude ? AmazonBedrockToolCallIdFormat.Any : row.ToolCallIdFormat;
        var anthropic = AnthropicModelCapabilities.Get(claude.AnthropicModelId!);
        var sampling = ModelCapability.From(!anthropic.RejectsSamplingParameters);
        var hasTools = row.FunctionTools != AmazonBedrockFunctionTools.Unknown;
        return new AmazonBedrockLanguageModelEntry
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
                    Usage = hasTools
                        ? ModelCapability.From(row.FunctionTools != AmazonBedrockFunctionTools.None)
                        : ModelCapability.Unknown,
                    Streaming = hasTools
                        ? ModelCapability.From(
                            row.FunctionTools == AmazonBedrockFunctionTools.Streaming
                        )
                        : ModelCapability.Unknown,
                },
                Reasoning = new LanguageReasoningCapabilities
                {
                    Support =
                        reasoningEffort == AmazonBedrockReasoningEffortField.Unknown
                            ? ModelCapability.Unknown
                            : ModelCapability.Supported,
                },
                Sampling = new LanguageSamplingCapabilities
                {
                    Temperature = rejectedSettings.HasFlag(AmazonBedrockRejectedSetting.Temperature)
                        ? ModelCapability.Unsupported
                        : sampling,
                    TopP = rejectedSettings.HasFlag(AmazonBedrockRejectedSetting.TopP)
                        ? ModelCapability.Unsupported
                        : sampling,
                    Logprobs = ModelCapability.Unsupported,
                },
            },
            StrictTools = claude.StrictTools,
            NativeStructuredOutput = claude.NativeStructuredOutput,
            RequestConfig = new AmazonBedrockLanguageRequestConfig
            {
                Claude = row.Claude,
                AnthropicModelId = claude.AnthropicModelId!,
                ThinkingField = claude.ThinkingField,
                ReasoningEffort = reasoningEffort,
                RejectedSettings = rejectedSettings,
                ToolCallIdFormat = toolCallIdFormat,
            },
        };
    }

    /// <summary>
    /// Fallback for language model IDs that are not listed in the matrix, such as regional and global inference
    /// profiles, ARNs, and new models. It derives the cells from the model ID, so that those models keep working
    /// before they are listed. Maps to <c>getUnlistedLanguageModelRow</c>.
    /// </summary>
    internal static AmazonBedrockLanguageModelRow GetUnlistedLanguageModelRow(string modelId)
    {
        if (modelId.Contains("anthropic", StringComparison.Ordinal))
        {
            return GetUnlistedClaudeCells(modelId);
        }

        var openAiMatch = OpenAiModelId.Match(modelId);
        var isOpenAi = openAiMatch.Success;
        var openAiGptOss =
            isOpenAi
            && openAiMatch.Groups[1].Value.StartsWith("openai.gpt-oss-", StringComparison.Ordinal);
        // Covers IDs that are not listed, such as inference profile ARNs.
        var amazonErgo = modelId.Contains("amazon.ergo-1.0", StringComparison.Ordinal);
        return new AmazonBedrockLanguageModelRow
        {
            Image = Unk,
            ObjectGeneration = Unk,
            FunctionTools = AmazonBedrockFunctionTools.Unknown,
            Claude = modelId.Contains(":application-inference-profile/", StringComparison.Ordinal)
                ? AmazonBedrockClaude.Unknown
                : AmazonBedrockClaude.No,
            ReasoningEffort =
                isOpenAi
                    ? (
                        openAiGptOss
                            ? AmazonBedrockReasoningEffortField.ReasoningEffortFlat
                            : AmazonBedrockReasoningEffortField.ReasoningEffort
                    )
                : amazonErgo ? AmazonBedrockReasoningEffortField.ReasoningEffortLowMax
                : modelId.Contains("amazon.nova-2-lite-v1:0", StringComparison.Ordinal)
                    ? AmazonBedrockReasoningEffortField.ReasoningConfig
                : AmazonBedrockReasoningEffortField.Unknown,
            RejectedSettings =
                !isOpenAi
                    ? (
                        amazonErgo
                            ? AmazonBedrockRejectedSetting.All
                            : AmazonBedrockRejectedSetting.None
                    )
                : openAiGptOss ? AmazonBedrockRejectedSetting.StopSequences
                : AmazonBedrockRejectedSetting.All,
            ToolCallIdFormat = modelId.Contains("mistral.", StringComparison.Ordinal)
                ? AmazonBedrockToolCallIdFormat.Mistral
                : AmazonBedrockToolCallIdFormat.Any,
        };
    }

    private static AmazonBedrockLanguageModelRow GetUnlistedClaudeCells(string modelId)
    {
        var (strictTools, nativeStructuredOutput) = GetUnlistedClaudeStructuredOutput(modelId);
        return new AmazonBedrockLanguageModelRow
        {
            Image = Unk,
            ObjectGeneration = Unk,
            FunctionTools = AmazonBedrockFunctionTools.Unknown,
            Claude = AmazonBedrockClaude.Yes,
            // The Anthropic provider resolves the Bedrock model ID with its own fallback for unlisted model IDs.
            AnthropicModelId = modelId,
            StrictTools = strictTools,
            NativeStructuredOutput = nativeStructuredOutput,
            ThinkingField = !LegacyThinkingClaude.IsMatch(modelId),
        };
    }

    private static (
        bool StrictTools,
        bool NativeStructuredOutput
    ) GetUnlistedClaudeStructuredOutput(string modelId)
    {
        // Bedrock does not restrict non-Claude models, opaque inference profiles, and legacy Claude IDs.
        if (!modelId.Contains("claude-", StringComparison.Ordinal) || LegacyClaude.IsMatch(modelId))
        {
            return StrictToolsAndNativeOutput;
        }

        // Normalize regional/provider prefixes, release dates, and Bedrock revisions.
        var canonicalModelId =
            Claude4MinorVersion.Match(modelId) is { Success: true } minor ? minor.Value
            : ClaudeAlias.Match(modelId) is { Success: true } alias ? alias.Groups[1].Value
            : null;

        return
            canonicalModelId != null
            && UnlistedClaudeStructuredOutput.TryGetValue(canonicalModelId, out var capabilities)
            ? capabilities
            : NoStrictToolsOrNativeOutput;
    }

    // Embedding models

    private static readonly IReadOnlyDictionary<
        string,
        AmazonBedrockEmbeddingModelRow
    > EmbeddingModelDefinitions = new Dictionary<string, AmazonBedrockEmbeddingModelRow>(
        StringComparer.Ordinal
    )
    {
        ["amazon.titan-embed-text-v1"] = new(AmazonBedrockEmbeddingModelFamily.Titan, 1536, false),
        ["amazon.titan-embed-text-v2:0"] = new(AmazonBedrockEmbeddingModelFamily.Titan, 1024, true),
        ["amazon.nova-embed-text-v2:0"] = new(AmazonBedrockEmbeddingModelFamily.Nova, 1024, true),
        ["cohere.embed-english-v3"] = new(AmazonBedrockEmbeddingModelFamily.Cohere, 1024, false),
        ["cohere.embed-multilingual-v3"] = new(
            AmazonBedrockEmbeddingModelFamily.Cohere,
            1024,
            false
        ),
        ["cohere.embed-v4:0"] = new(AmazonBedrockEmbeddingModelFamily.Cohere, 1536, true),
    };

    private static ModelEntry<AmazonBedrockLanguageRequestConfig> CreateEmbeddingModelEntry(
        AmazonBedrockEmbeddingModelRow row
    )
    {
        var family = row.Family;
        var custom = row.CustomDimensions;
        var titanCustom = family == AmazonBedrockEmbeddingModelFamily.Titan && custom;
        var cohere = family == AmazonBedrockEmbeddingModelFamily.Cohere;
        return new ModelEntry<AmazonBedrockLanguageRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Embedding = new EmbeddingCapabilities
                {
                    DefaultDimensions = row.DefaultDimensions,
                    CustomDimensions = ModelCapability.From(custom),
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Embedding = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["dimensions"] = ModelCapability.From(titanCustom),
                    ["normalize"] = ModelCapability.From(titanCustom),
                    ["embeddingDimension"] = ModelCapability.From(
                        family == AmazonBedrockEmbeddingModelFamily.Nova
                    ),
                    ["embeddingPurpose"] = ModelCapability.From(
                        family == AmazonBedrockEmbeddingModelFamily.Nova
                    ),
                    ["inputType"] = ModelCapability.From(cohere),
                    ["truncate"] = ModelCapability.From(
                        family != AmazonBedrockEmbeddingModelFamily.Titan
                    ),
                    ["outputDimension"] = ModelCapability.From(cohere && custom),
                },
            },
        };
    }

    /// <summary>
    /// Returns the family of a listed embedding model ID from its row. For every other model ID, the family is
    /// derived from the model ID. Maps to <c>getAmazonBedrockEmbeddingModelFamily</c>.
    /// </summary>
    public static AmazonBedrockEmbeddingModelFamily GetAmazonBedrockEmbeddingModelFamily(
        string modelId
    )
    {
        if (EmbeddingModelDefinitions.TryGetValue(modelId, out var row))
        {
            return row.Family;
        }

        return modelId.Contains("amazon.nova-", StringComparison.Ordinal)
            && modelId.Contains("embed", StringComparison.Ordinal)
                ? AmazonBedrockEmbeddingModelFamily.Nova
            : modelId.Contains("cohere.embed-", StringComparison.Ordinal)
                ? AmazonBedrockEmbeddingModelFamily.Cohere
            : AmazonBedrockEmbeddingModelFamily.Titan;
    }

    // Reranking models. No capability differs between them, so there is no matrix.

    private static readonly string[] RerankingModelIds =
    [
        "amazon.rerank-v1:0",
        "cohere.rerank-v3-5:0",
    ];

    private static readonly ModelEntry<AmazonBedrockLanguageRequestConfig> RerankingEntry = new()
    {
        Capabilities = new ModelCapabilities
        {
            Reranking = new RerankingCapabilities
            {
                Documents = new RerankingDocumentCapabilities
                {
                    Text = ModelCapability.Supported,
                    Object = ModelCapability.Supported,
                },
                TopN = ModelCapability.Supported,
            },
        },
        ProviderOptions = new ModelProviderOptions
        {
            Reranking = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
            {
                ["nextToken"] = ModelCapability.Supported,
                ["additionalModelRequestFields"] = ModelCapability.Supported,
            },
        },
    };

    // Model catalog (Converse API and the other model types)

    /// <summary>
    /// Entries of every listed model ID. Maps to <c>amazonBedrockModelCatalog</c>; renamed because C# does not
    /// allow a member named like its class.
    /// </summary>
    public static IReadOnlyDictionary<
        string,
        ModelEntry<AmazonBedrockLanguageRequestConfig>
    > Entries { get; } = CreateEntries();

    private static Dictionary<
        string,
        ModelEntry<AmazonBedrockLanguageRequestConfig>
    > CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<AmazonBedrockLanguageRequestConfig>>(
            StringComparer.Ordinal
        );
        foreach (var pair in ListedLanguageModelEntries)
        {
            entries[pair.Key] = ToModelEntry(pair.Value);
        }

        foreach (var pair in EmbeddingModelDefinitions)
        {
            entries[pair.Key] = CreateEmbeddingModelEntry(pair.Value);
        }

        foreach (var id in RerankingModelIds)
        {
            entries[id] = RerankingEntry;
        }

        entries["amazon.nova-canvas-v1:0"] = new ModelEntry<AmazonBedrockLanguageRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Image = new ImageCapabilities
                {
                    SizesDescription =
                        "320–4096 pixels per side, divisible by 16; aspect ratio 1:4 to 4:1; fewer than 4,194,304 pixels.",
                    FileInput = ModelCapability.Supported,
                    MaskInput = ModelCapability.Supported,
                    MaxImagesPerCall = 5,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Image = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["quality"] = ModelCapability.Supported,
                    ["negativeText"] = ModelCapability.Supported,
                    ["cfgScale"] = ModelCapability.Supported,
                    ["style"] = ModelCapability.Supported,
                    ["taskType"] = ModelCapability.Supported,
                    ["maskPrompt"] = ModelCapability.Supported,
                    ["outPaintingMode"] = ModelCapability.Supported,
                    ["similarityStrength"] = ModelCapability.Supported,
                },
            },
        };
        return entries;
    }

    private static ModelEntry<AmazonBedrockLanguageRequestConfig> ToModelEntry(
        AmazonBedrockLanguageModelEntry entry
    ) =>
        new()
        {
            Capabilities = new ModelCapabilities { Language = entry.Language },
            ProviderOptions = new ModelProviderOptions { Language = LanguageProviderOptions },
            RequestConfig = entry.RequestConfig,
        };

    private static readonly IReadOnlyDictionary<string, ModelCapability> LanguageProviderOptions =
        new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
        {
            ["structuredOutputMode"] = ModelCapability.When(
                "Applies to Anthropic models; auto preserves each model’s native-output policy."
            ),
            ["additionalModelRequestFields"] = ModelCapability.Supported,
            ["reasoningConfig"] = ModelCapability.When(
                "Supported reasoning configuration depends on the underlying model."
            ),
            ["anthropicBeta"] = ModelCapability.When(
                "Requires an Anthropic model and a supported beta."
            ),
            ["serviceTier"] = ModelCapability.When(
                "Requires a model and region supporting the selected tier."
            ),
            ["requestMetadata"] = ModelCapability.Supported,
        };

    // Claude models on the native Anthropic endpoint

    private static readonly IReadOnlyDictionary<
        string,
        AmazonBedrockAnthropicModelRow
    > AnthropicModelDefinitions = new Dictionary<string, AmazonBedrockAnthropicModelRow>(
        StringComparer.Ordinal
    )
    {
        ["us.anthropic.claude-fable-5-1"] = new(true, Yes, Yes),
        ["us.anthropic.claude-fable-5-2"] = new(true, Yes, Yes),
        ["us.anthropic.claude-sonnet-5-5"] = new(true, Yes, Yes),
        ["us.anthropic.claude-sonnet-5-6"] = new(true, Yes, Yes),
        ["us.anthropic.claude-sonnet-5"] = new(true, Yes, Yes),
        ["us.anthropic.claude-haiku-5-5"] = new(true, Yes, Yes),
        ["us.anthropic.claude-fable-5"] = new(true, Yes, Yes),
        ["us.anthropic.claude-opus-4-8"] = new(true, Yes, Yes),
        ["us.anthropic.claude-opus-4-7"] = new(true, Yes, Yes),
        ["us.anthropic.claude-opus-4-6-v1"] = new(true, Yes, Yes),
        ["us.anthropic.claude-opus-4-5-20251101-v1:0"] = new(true, Yes, Yes),
        ["us.anthropic.claude-sonnet-4-5-20250929-v1:0"] = new(true, Yes, Yes),
        ["us.anthropic.claude-opus-4-20250514-v1:0"] = new(true, Yes, Yes),
        ["us.anthropic.claude-sonnet-4-20250514-v1:0"] = new(true, Yes, Yes),
        ["us.anthropic.claude-opus-4-1-20250805-v1:0"] = new(true, Yes, Yes),
        ["us.anthropic.claude-haiku-4-5-20251001-v1:0"] = new(true, Yes, Yes),
        ["us.anthropic.claude-3-5-sonnet-20241022-v2:0"] = new(true, No, No),
        ["anthropic.claude-3-5-haiku-20241022-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-3-5-sonnet-20240620-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-3-5-sonnet-20241022-v2:0"] = new(false, Unk, Unk),
        ["anthropic.claude-3-7-sonnet-20250219-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-3-haiku-20240307-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-3-opus-20240229-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-3-sonnet-20240229-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-fable-5"] = new(false, Unk, Unk),
        ["anthropic.claude-fable-5-1"] = new(false, Unk, Unk),
        ["anthropic.claude-fable-5-2"] = new(false, Unk, Unk),
        ["anthropic.claude-haiku-4-5-20251001-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-haiku-5-5"] = new(false, Unk, Unk),
        ["anthropic.claude-opus-4-1-20250805-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-opus-4-20250514-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-opus-4-5-20251101-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-opus-4-6-v1"] = new(false, Unk, Unk),
        ["anthropic.claude-opus-4-7"] = new(false, Unk, Unk),
        ["anthropic.claude-opus-4-8"] = new(false, Unk, Unk),
        ["anthropic.claude-opus-5"] = new(false, Unk, Unk),
        ["anthropic.claude-opus-5-6"] = new(false, Unk, Unk),
        ["anthropic.claude-opus-5-5"] = new(false, Unk, Unk),
        ["anthropic.claude-sonnet-4-20250514-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-sonnet-4-5-20250929-v1:0"] = new(false, Unk, Unk),
        ["anthropic.claude-sonnet-4-6-v1"] = new(false, Unk, Unk),
        ["anthropic.claude-sonnet-5"] = new(false, Unk, Unk),
        ["anthropic.claude-sonnet-5-6"] = new(false, Unk, Unk),
        ["anthropic.claude-sonnet-5-5"] = new(false, Unk, Unk),
        ["global.anthropic.claude-fable-5-1"] = new(false, Unk, Unk),
        ["global.anthropic.claude-fable-5-2"] = new(false, Unk, Unk),
        ["us.anthropic.claude-3-5-haiku-20241022-v1:0"] = new(false, Unk, Unk),
        ["us.anthropic.claude-3-5-sonnet-20240620-v1:0"] = new(false, Unk, Unk),
        ["us.anthropic.claude-3-7-sonnet-20250219-v1:0"] = new(false, Unk, Unk),
        ["us.anthropic.claude-3-haiku-20240307-v1:0"] = new(false, Unk, Unk),
        ["us.anthropic.claude-3-opus-20240229-v1:0"] = new(false, Unk, Unk),
        ["us.anthropic.claude-3-sonnet-20240229-v1:0"] = new(false, Unk, Unk),
        ["us.anthropic.claude-opus-5"] = new(false, Unk, Unk),
        ["us.anthropic.claude-opus-5-6"] = new(false, Unk, Unk),
        ["us.anthropic.claude-opus-5-5"] = new(false, Unk, Unk),
        ["us.anthropic.claude-sonnet-4-6-v1"] = new(false, Unk, Unk),
    };

    /// <summary>
    /// Entries of the documented Claude models on the native Anthropic endpoint. Maps to
    /// <c>amazonBedrockAnthropicModelCatalog</c>.
    /// </summary>
    public static IReadOnlyDictionary<string, ModelEntry<object>> AnthropicEntries { get; } =
        CreateAnthropicEntries();

    private static Dictionary<string, ModelEntry<object>> CreateAnthropicEntries()
    {
        var entries = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal);
        foreach (var pair in AnthropicModelDefinitions)
        {
            if (!pair.Value.Documented)
            {
                continue;
            }

            var baseLanguage = GetAmazonBedrockLanguageModelEntry(pair.Key).Language;
            entries[pair.Key] = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities
                {
                    Language = new LanguageCapabilities
                    {
                        Inputs = new LanguageInputCapabilities
                        {
                            Image = ModelCapability.Supported,
                            Audio = ModelCapability.Unsupported,
                        },
                        ObjectGeneration = ModelCapability.Supported,
                        Tools = new AmazonBedrockToolCapabilities
                        {
                            Usage = ModelCapability.Supported,
                            Streaming = ModelCapability.Supported,
                            ComputerUse = pair.Value.ComputerUse,
                        },
                        Reasoning = new LanguageReasoningCapabilities
                        {
                            Support = pair.Value.Reasoning,
                        },
                        Sampling = baseLanguage.Sampling,
                    },
                },
            };
        }

        return entries;
    }

    // Models on Bedrock Mantle (OpenAI-compatible endpoints)

    private static readonly IReadOnlyDictionary<
        string,
        AmazonBedrockMantleModelRow
    > MantleModelDefinitions = new Dictionary<string, AmazonBedrockMantleModelRow>(
        StringComparer.Ordinal
    )
    {
        ["openai.gpt-oss-20b"] = new(true, AmazonBedrockMantleRoute.V1),
        ["openai.gpt-oss-120b"] = new(true, AmazonBedrockMantleRoute.V1),
        ["openai.gpt-oss-safeguard-20b"] = new(false, AmazonBedrockMantleRoute.V1),
        ["openai.gpt-oss-safeguard-120b"] = new(false, AmazonBedrockMantleRoute.V1),
    };

    /// <summary>Entries of the listed Mantle models. Maps to <c>amazonBedrockMantleModelCatalog</c>.</summary>
    public static IReadOnlyDictionary<string, ModelEntry<object>> MantleEntries { get; } =
        CreateMantleEntries();

    private static Dictionary<string, ModelEntry<object>> CreateMantleEntries()
    {
        var entries = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal);
        foreach (var pair in MantleModelDefinitions)
        {
            var language = GetAmazonBedrockLanguageModelEntry(pair.Key).Language;
            entries[pair.Key] = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities
                {
                    Language = new AmazonBedrockMantleLanguageCapabilities
                    {
                        Inputs = language.Inputs,
                        ObjectGeneration = language.ObjectGeneration,
                        Tools = language.Tools,
                        Reasoning = language.Reasoning,
                        Sampling = language.Sampling,
                        Endpoints = new AmazonBedrockMantleEndpoints
                        {
                            ChatCompletions = ModelCapability.Supported,
                            Responses = ModelCapability.From(pair.Value.Responses),
                        },
                    },
                },
            };
        }

        return entries;
    }

    /// <summary>
    /// Returns the route of a listed Mantle model ID from its row. For every other model ID, the route is derived
    /// from the model ID. Maps to <c>getAmazonBedrockMantleRoute</c>.
    /// </summary>
    public static AmazonBedrockMantleRoute GetAmazonBedrockMantleRoute(string modelId)
    {
        if (MantleModelDefinitions.TryGetValue(modelId, out var row))
        {
            return row.Route;
        }

        return OpenAiRouteModelId.IsMatch(modelId)
            ? AmazonBedrockMantleRoute.OpenAiV1
            : AmazonBedrockMantleRoute.V1;
    }
}
