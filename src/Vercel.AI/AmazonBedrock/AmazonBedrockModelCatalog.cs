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

/// <summary>Model catalog of the Amazon Bedrock provider. Maps to <c>amazon-bedrock-model-catalog.ts</c>.</summary>
internal static class AmazonBedrockModelCatalog
{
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
        ["claude-opus-5-5"] = StrictToolsAndNativeOutput,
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
}
