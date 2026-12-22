// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;

namespace Vercel.AI.Anthropic;

/// <summary>Known options accepted under <c>providerOptions.anthropic</c>. Maps to <c>anthropicProviderOptions</c>.</summary>
internal static class AnthropicProviderOptions
{
    /// <summary>Language options (<c>anthropicProviderOptions.language</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["thread"] = new("Create or continue a short-lived message thread."),
            ["sendReasoning"] = new("Whether to send reasoning to the model."),
            ["includePings"] = new("Include transient ping events in streams."),
            ["midConversationSystemMessages"] = new(
                "Keep later system messages in the conversation."
            ),
            ["structuredOutputMode"] = new("How structured outputs are generated."),
            ["thinking"] = new("Extended thinking configuration."),
            ["disableParallelToolUse"] = new("Use at most one tool per response."),
            ["cacheControl"] = new("Prompt cache control settings."),
            ["metadata"] = new("Request metadata, such as a user ID."),
            ["mcpServers"] = new("MCP servers to use in the request."),
            ["container"] = new("Container and Agent Skills configuration."),
            ["toolStreaming"] = new("Fine-grained streaming of tool inputs and outputs."),
            ["effort"] = new("Effort spent on thinking, text, and tool calls."),
            ["taskBudget"] = new("Advisory token budget for an agentic task."),
            ["speed"] = new("Fast mode for faster output token speeds."),
            ["serviceTier"] = new("Service tier for the request."),
            ["inferenceGeo"] = new("Where model inference runs."),
            ["fallbacks"] = new("Server-side fallback models."),
            ["anthropicBeta"] = new("Additional beta features to enable."),
            ["safeguards"] = new("Server-side safeguards to run."),
            ["compaction"] = new("On-demand conversation summary."),
            ["contextManagement"] = new("Server-side context management."),
        };
}

/// <summary>When thinking can be turned off. Maps to <c>canBeDisabled</c>.</summary>
internal enum AnthropicCanBeDisabled
{
    /// <summary>Upstream <c>false</c>.</summary>
    None,

    /// <summary>Upstream <c>'up-to-high-effort'</c>.</summary>
    UpToHighEffort,

    /// <summary>Upstream <c>'always'</c>.</summary>
    Always,
}

/// <summary>Extended thinking of a model row. Maps to the <c>thinking</c> cell of <c>AnthropicLanguageModelRow</c>.</summary>
internal sealed record AnthropicThinking(
    IReadOnlyList<string> Modes,
    AnthropicCanBeDisabled CanBeDisabled
);

/// <summary>Shared cell values of the matrix. Maps to the condition constants of <c>anthropic-model-catalog.ts</c>.</summary>
internal static class Cap
{
    public static readonly ModelCapability Yes = ModelCapability.Supported;
    public static readonly ModelCapability No = ModelCapability.Unsupported;
    public static readonly ModelCapability Unknown = ModelCapability.Unknown;
    public static readonly ModelCapability OnlyWithoutThinking = ModelCapability.When(
        "Only supported when thinking is disabled."
    );
    public static readonly ModelCapability ComputerToolsetOnly = ModelCapability.When(
        "Requires computer_toolset_20260801."
    );
    public static readonly ModelCapability RecentComputerProtocols = ModelCapability.When(
        "Requires computer_20251124 or computer_toolset_20260801."
    );
    public static readonly ModelCapability Computer20250124Only = ModelCapability.When(
        "Requires computer_20250124."
    );
    public static readonly ModelCapability Computer20251124Only = ModelCapability.When(
        "Requires computer_20251124."
    );
    public static readonly ModelCapability Computer2025Protocols = ModelCapability.When(
        "Requires computer_20250124 or computer_20251124."
    );
    public static readonly ModelCapability ContextManagementWithoutCompaction =
        ModelCapability.When("Use clear_tool_uses_20250919; compaction edits are unsupported.");
}

/// <summary>
/// One row of the language model matrix. Maps to <c>AnthropicLanguageModelRow</c>. Every capability that differs
/// between models is its own column. Nothing is derived from the model id or from another column.
/// </summary>
internal sealed record AnthropicLanguageModelRow
{
    /// <summary>False keeps a known id out of the catalog; its documented capabilities are then unknown.</summary>
    public bool Documented { get; init; }

    /// <summary>Default maximum output tokens.</summary>
    public int MaxOutputTokens { get; init; }

    /// <summary>Whether the id belongs to a known model family.</summary>
    public bool KnownModel { get; init; }

    /// <summary>Recovery policy for models that enforce preserved thinking prefixes.</summary>
    public AnthropicPrefixMismatchBehavior? DefaultPrefixMismatchBehavior { get; init; }

    /// <summary>Strict tools share native schema restrictions and can fail at message end.</summary>
    public bool StrictSchemaEnforcement { get; init; }

    /// <summary>Native structured output.</summary>
    public bool NativeStructuredOutput { get; init; }

    /// <summary>Extended thinking. Null means the model does not think.</summary>
    public AnthropicThinking? Thinking { get; init; }

    /// <summary>Native effort levels. Empty means unsupported; null means no exhaustive list is verified.</summary>
    public IReadOnlyList<string>? ReasoningEfforts { get; init; }

    /// <summary>Configurable temperature, topP, and topK support.</summary>
    public ModelCapability Sampling { get; init; } = ModelCapability.Unknown;

    /// <summary>Forced tool choice.</summary>
    public bool ForcedToolUse { get; init; }

    /// <summary>Computer use.</summary>
    public ModelCapability ComputerUse { get; init; } = ModelCapability.Unknown;

    /// <summary>Async client tools and the wait tool.</summary>
    public ModelCapability AsyncTools { get; init; } = ModelCapability.Unknown;

    /// <summary>Tool search.</summary>
    public ModelCapability ToolSearch { get; init; } = ModelCapability.Unknown;

    /// <summary>Compaction.</summary>
    public ModelCapability Compaction { get; init; } = ModelCapability.Unknown;

    /// <summary>Context management.</summary>
    public ModelCapability ContextManagement { get; init; } = ModelCapability.Unknown;

    /// <summary>Mid-conversation system messages.</summary>
    public ModelCapability MidConversationSystemMessages { get; init; } = ModelCapability.Unknown;

    /// <summary>Inference geo.</summary>
    public ModelCapability InferenceGeo { get; init; } = ModelCapability.Unknown;

    /// <summary>The <c>effort</c> provider option.</summary>
    public ModelCapability Effort { get; init; } = ModelCapability.Unknown;

    /// <summary>The <c>speed</c> provider option (fast mode).</summary>
    public ModelCapability Speed { get; init; } = ModelCapability.Unknown;

    /// <summary>The <c>taskBudget</c> provider option.</summary>
    public ModelCapability TaskBudget { get; init; } = ModelCapability.Unknown;
}

/// <summary>Language model entry of the Anthropic catalog. Maps to <c>AnthropicLanguageModelEntry</c>.</summary>
internal sealed class AnthropicLanguageModelEntry
{
    /// <summary>Upstream <c>capabilities.language</c>.</summary>
    public AnthropicLanguageCapabilities Capabilities { get; init; } = new();

    /// <summary>Upstream <c>providerOptions.language</c>: support of each option in <see cref="AnthropicProviderOptions.Language"/>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; init; } =
        new Dictionary<string, ModelCapability>();

    /// <summary>Upstream <c>requestConfig.language</c>.</summary>
    public int MaxOutputTokens { get; init; }

    /// <summary>Upstream <c>requestConfig.language.knownModel</c>.</summary>
    public bool KnownModel { get; init; }

    /// <summary>Upstream <c>requestConfig.language.defaultPrefixMismatchBehavior</c>.</summary>
    public AnthropicPrefixMismatchBehavior? DefaultPrefixMismatchBehavior { get; init; }

    /// <summary>Upstream <c>requestConfig.language.strictSchemaEnforcement</c>.</summary>
    public bool StrictSchemaEnforcement { get; init; }
}

/// <summary>Maps to <c>AnthropicLanguageCapabilities</c>.</summary>
public sealed class AnthropicLanguageCapabilities : LanguageCapabilities
{
    /// <summary>Creates the capabilities with empty sections.</summary>
    public AnthropicLanguageCapabilities()
    {
        base.Tools = new AnthropicToolCapabilities();
        base.Reasoning = new AnthropicReasoningCapabilities();
        base.Sampling = new AnthropicSamplingCapabilities();
    }

    /// <summary>Upstream <c>tools</c>.</summary>
    public new AnthropicToolCapabilities Tools
    {
        get =>
            base.Tools as AnthropicToolCapabilities
            ?? new AnthropicToolCapabilities
            {
                Usage = base.Tools.Usage,
                Streaming = base.Tools.Streaming,
            };
        init => base.Tools = value;
    }

    /// <summary>Upstream <c>reasoning</c>.</summary>
    public new AnthropicReasoningCapabilities Reasoning
    {
        get =>
            base.Reasoning as AnthropicReasoningCapabilities
            ?? new AnthropicReasoningCapabilities
            {
                Support = base.Reasoning.Support,
                Efforts = base.Reasoning.Efforts,
            };
        init => base.Reasoning = value;
    }

    /// <summary>Upstream <c>sampling</c>.</summary>
    public new AnthropicSamplingCapabilities Sampling
    {
        get =>
            base.Sampling as AnthropicSamplingCapabilities
            ?? new AnthropicSamplingCapabilities
            {
                Temperature = base.Sampling.Temperature,
                TopP = base.Sampling.TopP,
                Logprobs = base.Sampling.Logprobs,
            };
        init => base.Sampling = value;
    }

    /// <summary>Upstream <c>structuredOutput.native</c>.</summary>
    public bool NativeStructuredOutput { get; init; }

    /// <summary>Upstream <c>compaction</c>.</summary>
    public ModelCapability Compaction { get; init; } = ModelCapability.Unknown;
}

/// <summary>Maps to the <c>tools</c> section of <c>AnthropicLanguageCapabilities</c>.</summary>
public sealed class AnthropicToolCapabilities : LanguageToolCapabilities
{
    /// <summary>Upstream <c>forcedChoice</c>.</summary>
    public bool ForcedChoice { get; init; }

    /// <summary>Upstream <c>computerUse</c>.</summary>
    public ModelCapability ComputerUse { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>webSearch</c>.</summary>
    public ModelCapability WebSearch { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>async</c>: async client tools and the wait tool.</summary>
    public ModelCapability Async { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>toolSearch</c>.</summary>
    public ModelCapability ToolSearch { get; init; } = ModelCapability.Unknown;
}

/// <summary>Maps to the <c>reasoning</c> section of <c>AnthropicLanguageCapabilities</c>.</summary>
public sealed class AnthropicReasoningCapabilities : LanguageReasoningCapabilities
{
    /// <summary>Upstream <c>adaptive</c>.</summary>
    public bool Adaptive { get; init; }

    /// <summary>Upstream <c>budget</c>.</summary>
    public bool Budget { get; init; }

    /// <summary>Upstream <c>canDisable</c>.</summary>
    public bool CanDisable { get; init; }

    /// <summary>Upstream <c>canDisableAboveHighEffort</c>.</summary>
    public bool CanDisableAboveHighEffort { get; init; }

    /// <summary>Upstream <c>supportsXhighEffort</c>.</summary>
    internal bool SupportsXhighEffort { get; init; }

    /// <summary>Upstream <c>betweenTools</c>.</summary>
    public bool BetweenTools { get; init; }
}

/// <summary>Maps to the <c>sampling</c> section of <c>AnthropicLanguageCapabilities</c>.</summary>
public sealed class AnthropicSamplingCapabilities : LanguageSamplingCapabilities
{
    /// <summary>Upstream <c>topK</c>.</summary>
    public ModelCapability TopK { get; init; } = ModelCapability.Unknown;
}

/// <summary>Anthropic model catalog. Maps to <c>anthropic-model-catalog.ts</c>.</summary>
internal static class AnthropicModelCatalog
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(100);

    private static readonly Regex ClaudeSonnet4 = new(
        "claude-sonnet-4(?:-|@)",
        RegexOptions.CultureInvariant,
        RegexTimeout
    );

    private static readonly Regex ClaudeOpus4 = new(
        "claude-opus-4(?:-|@)",
        RegexOptions.CultureInvariant,
        RegexTimeout
    );

    private static readonly Regex LegacyClaude = new(
        "claude-(?:instant(?:-|\\z)|v?2(?=\\z|[-.:])|3(?=\\z|[-.]))",
        RegexOptions.CultureInvariant,
        RegexTimeout
    );

    // Language model matrix: model ids by capability. To add a model, add a row and fill in every column.
    // Maps to `languageModelDefinitions`. Hidden rows keep request compatibility for ids the 2026-11-30 audit returned 404 for.
    private static readonly Dictionary<string, AnthropicLanguageModelRow> LanguageModelDefinitions =
        new(StringComparer.Ordinal)
        {
            ["claude-opus-5-6"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive"], AnthropicCanBeDisabled.None),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                DefaultPrefixMismatchBehavior = AnthropicPrefixMismatchBehavior.DropBlock,
                StrictSchemaEnforcement = true,
                Sampling = Cap.No,
                ForcedToolUse = false,
                ComputerUse = Cap.ComputerToolsetOnly,
                AsyncTools = Cap.Yes,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.Yes,
                TaskBudget = Cap.Unknown,
            },
            ["claude-opus-5-5"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive"], AnthropicCanBeDisabled.None),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                Sampling = Cap.No,
                ForcedToolUse = false,
                ComputerUse = Cap.ComputerToolsetOnly,
                AsyncTools = Cap.Yes,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.Yes,
                TaskBudget = Cap.Unknown,
            },
            ["claude-opus-5"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive"], AnthropicCanBeDisabled.UpToHighEffort),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                Sampling = Cap.No,
                ForcedToolUse = true,
                ComputerUse = Cap.RecentComputerProtocols,
                AsyncTools = Cap.Yes,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.Yes,
                TaskBudget = Cap.Unknown,
            },
            ["claude-sonnet-5-6"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive"], AnthropicCanBeDisabled.None),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                DefaultPrefixMismatchBehavior = AnthropicPrefixMismatchBehavior.DropBlock,
                StrictSchemaEnforcement = true,
                Sampling = Cap.No,
                ForcedToolUse = false,
                ComputerUse = Cap.ComputerToolsetOnly,
                AsyncTools = Cap.Yes,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.No,
                TaskBudget = Cap.Unknown,
            },
            ["claude-sonnet-5-5"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive", "between-tools"], AnthropicCanBeDisabled.None),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                Sampling = Cap.No,
                ForcedToolUse = false,
                ComputerUse = Cap.ComputerToolsetOnly,
                AsyncTools = Cap.Yes,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.No,
                TaskBudget = Cap.Unknown,
            },
            ["claude-sonnet-5"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                Sampling = Cap.No,
                ForcedToolUse = true,
                ComputerUse = Cap.RecentComputerProtocols,
                AsyncTools = Cap.Yes,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.No,
                TaskBudget = Cap.Unknown,
            },
            ["claude-haiku-5-5"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive"], AnthropicCanBeDisabled.UpToHighEffort),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                Sampling = Cap.No,
                ForcedToolUse = true,
                ComputerUse = Cap.ComputerToolsetOnly,
                AsyncTools = Cap.Yes,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.No,
                TaskBudget = Cap.Unknown,
            },
            ["claude-fable-5-2"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive"], AnthropicCanBeDisabled.None),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                Sampling = Cap.No,
                ForcedToolUse = false,
                ComputerUse = Cap.ComputerToolsetOnly,
                AsyncTools = Cap.Yes,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.Yes,
                TaskBudget = Cap.Unknown,
            },
            ["claude-fable-5-1"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive"], AnthropicCanBeDisabled.None),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                Sampling = Cap.No,
                ForcedToolUse = false,
                ComputerUse = Cap.RecentComputerProtocols,
                AsyncTools = Cap.Yes,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.No,
                TaskBudget = Cap.Unknown,
            },
            ["claude-fable-5"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive"], AnthropicCanBeDisabled.None),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                Sampling = Cap.No,
                ForcedToolUse = true,
                ComputerUse = Cap.RecentComputerProtocols,
                AsyncTools = Cap.Yes,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.No,
                TaskBudget = Cap.Unknown,
            },
            ["claude-opus-4-8"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                Sampling = Cap.No,
                ForcedToolUse = true,
                ComputerUse = Cap.RecentComputerProtocols,
                AsyncTools = Cap.Yes,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.Yes,
                TaskBudget = Cap.Unknown,
            },
            ["claude-opus-4-7"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                Sampling = Cap.No,
                ForcedToolUse = true,
                ComputerUse = Cap.Computer20251124Only,
                AsyncTools = Cap.No,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.No,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.No,
                TaskBudget = Cap.Yes,
            },
            ["claude-opus-4-6"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive", "budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = ["low", "medium", "high", "max"],
                Sampling = Cap.OnlyWithoutThinking,
                ForcedToolUse = true,
                ComputerUse = Cap.Computer20251124Only,
                AsyncTools = Cap.No,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.No,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.Yes,
                TaskBudget = Cap.No,
            },
            ["claude-sonnet-4-6"] = new()
            {
                Documented = true,
                MaxOutputTokens = 128000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["adaptive", "budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = ["low", "medium", "high", "max"],
                Sampling = Cap.OnlyWithoutThinking,
                ForcedToolUse = true,
                ComputerUse = Cap.Computer20251124Only,
                AsyncTools = Cap.No,
                ToolSearch = Cap.Yes,
                Compaction = Cap.Yes,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.No,
                InferenceGeo = Cap.Yes,
                Effort = Cap.Yes,
                Speed = Cap.No,
                TaskBudget = Cap.No,
            },
            ["claude-opus-4-5"] = new()
            {
                Documented = true,
                MaxOutputTokens = 64000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = ["low", "medium", "high"],
                Sampling = Cap.OnlyWithoutThinking,
                ForcedToolUse = true,
                ComputerUse = Cap.Computer2025Protocols,
                AsyncTools = Cap.No,
                ToolSearch = Cap.Yes,
                Compaction = Cap.No,
                ContextManagement = Cap.ContextManagementWithoutCompaction,
                MidConversationSystemMessages = Cap.No,
                InferenceGeo = Cap.No,
                Effort = Cap.Yes,
                Speed = Cap.No,
                TaskBudget = Cap.No,
            },
            ["claude-haiku-4-5"] = new()
            {
                Documented = true,
                MaxOutputTokens = 64000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = [],
                Sampling = Cap.OnlyWithoutThinking,
                ForcedToolUse = true,
                ComputerUse = Cap.Computer20250124Only,
                AsyncTools = Cap.No,
                ToolSearch = Cap.Yes,
                Compaction = Cap.No,
                ContextManagement = Cap.ContextManagementWithoutCompaction,
                MidConversationSystemMessages = Cap.No,
                InferenceGeo = Cap.No,
                Effort = Cap.No,
                Speed = Cap.No,
                TaskBudget = Cap.No,
            },
            ["claude-sonnet-4-5"] = new()
            {
                Documented = true,
                MaxOutputTokens = 64000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = [],
                Sampling = Cap.OnlyWithoutThinking,
                ForcedToolUse = true,
                ComputerUse = Cap.Computer20250124Only,
                AsyncTools = Cap.No,
                ToolSearch = Cap.Yes,
                Compaction = Cap.No,
                ContextManagement = Cap.ContextManagementWithoutCompaction,
                MidConversationSystemMessages = Cap.No,
                InferenceGeo = Cap.No,
                Effort = Cap.No,
                Speed = Cap.No,
                TaskBudget = Cap.No,
            },
            ["claude-opus-4-1"] = new()
            {
                Documented = false,
                MaxOutputTokens = 32000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = null,
                Sampling = Cap.Yes,
                ForcedToolUse = true,
                ComputerUse = Cap.Yes,
                AsyncTools = Cap.No,
                ToolSearch = Cap.No,
                Compaction = Cap.No,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.No,
                Speed = Cap.No,
                TaskBudget = Cap.Unknown,
            },
            ["claude-opus-4-0"] = new()
            {
                Documented = false,
                MaxOutputTokens = 32000,
                KnownModel = true,
                NativeStructuredOutput = false,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = null,
                Sampling = Cap.Yes,
                ForcedToolUse = true,
                ComputerUse = Cap.Yes,
                AsyncTools = Cap.No,
                ToolSearch = Cap.No,
                Compaction = Cap.No,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.No,
                Speed = Cap.No,
                TaskBudget = Cap.Unknown,
            },
            ["claude-sonnet-4-0"] = new()
            {
                Documented = false,
                MaxOutputTokens = 64000,
                KnownModel = true,
                NativeStructuredOutput = false,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = null,
                Sampling = Cap.Yes,
                ForcedToolUse = true,
                ComputerUse = Cap.Yes,
                AsyncTools = Cap.No,
                ToolSearch = Cap.No,
                Compaction = Cap.No,
                ContextManagement = Cap.Yes,
                MidConversationSystemMessages = Cap.Yes,
                InferenceGeo = Cap.Yes,
                Effort = Cap.No,
                Speed = Cap.No,
                TaskBudget = Cap.Unknown,
            },
            ["claude-3-haiku-20240307"] = new()
            {
                Documented = false,
                MaxOutputTokens = 4096,
                KnownModel = true,
                NativeStructuredOutput = false,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = null,
                Sampling = Cap.Yes,
                ForcedToolUse = true,
                ComputerUse = Cap.Unknown,
                AsyncTools = Cap.Unknown,
                ToolSearch = Cap.Unknown,
                Compaction = Cap.Unknown,
                ContextManagement = Cap.Unknown,
                MidConversationSystemMessages = Cap.Unknown,
                InferenceGeo = Cap.Unknown,
                Effort = Cap.Unknown,
                Speed = Cap.Unknown,
                TaskBudget = Cap.Unknown,
            },
            ["claude-haiku-4-5-20251001"] = new()
            {
                Documented = false,
                MaxOutputTokens = 64000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = [],
                Sampling = Cap.OnlyWithoutThinking,
                ForcedToolUse = true,
                ComputerUse = Cap.Unknown,
                AsyncTools = Cap.Unknown,
                ToolSearch = Cap.Unknown,
                Compaction = Cap.Unknown,
                ContextManagement = Cap.Unknown,
                MidConversationSystemMessages = Cap.Unknown,
                InferenceGeo = Cap.Unknown,
                Effort = Cap.Unknown,
                Speed = Cap.Unknown,
                TaskBudget = Cap.Unknown,
            },
            ["claude-opus-4-1-20250805"] = new()
            {
                Documented = false,
                MaxOutputTokens = 32000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = null,
                Sampling = Cap.Yes,
                ForcedToolUse = true,
                ComputerUse = Cap.Unknown,
                AsyncTools = Cap.Unknown,
                ToolSearch = Cap.Unknown,
                Compaction = Cap.Unknown,
                ContextManagement = Cap.Unknown,
                MidConversationSystemMessages = Cap.Unknown,
                InferenceGeo = Cap.Unknown,
                Effort = Cap.Unknown,
                Speed = Cap.Unknown,
                TaskBudget = Cap.Unknown,
            },
            ["claude-opus-4-20250514"] = new()
            {
                Documented = false,
                MaxOutputTokens = 32000,
                KnownModel = true,
                NativeStructuredOutput = false,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = null,
                Sampling = Cap.Yes,
                ForcedToolUse = true,
                ComputerUse = Cap.Unknown,
                AsyncTools = Cap.Unknown,
                ToolSearch = Cap.Unknown,
                Compaction = Cap.Unknown,
                ContextManagement = Cap.Unknown,
                MidConversationSystemMessages = Cap.Unknown,
                InferenceGeo = Cap.Unknown,
                Effort = Cap.Unknown,
                Speed = Cap.Unknown,
                TaskBudget = Cap.Unknown,
            },
            ["claude-opus-4-5-20251101"] = new()
            {
                Documented = false,
                MaxOutputTokens = 64000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = ["low", "medium", "high"],
                Sampling = Cap.OnlyWithoutThinking,
                ForcedToolUse = true,
                ComputerUse = Cap.Unknown,
                AsyncTools = Cap.Unknown,
                ToolSearch = Cap.Unknown,
                Compaction = Cap.Unknown,
                ContextManagement = Cap.Unknown,
                MidConversationSystemMessages = Cap.Unknown,
                InferenceGeo = Cap.Unknown,
                Effort = Cap.Unknown,
                Speed = Cap.Unknown,
                TaskBudget = Cap.Unknown,
            },
            ["claude-sonnet-4-20250514"] = new()
            {
                Documented = false,
                MaxOutputTokens = 64000,
                KnownModel = true,
                NativeStructuredOutput = false,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = null,
                Sampling = Cap.Yes,
                ForcedToolUse = true,
                ComputerUse = Cap.Unknown,
                AsyncTools = Cap.Unknown,
                ToolSearch = Cap.Unknown,
                Compaction = Cap.Unknown,
                ContextManagement = Cap.Unknown,
                MidConversationSystemMessages = Cap.Unknown,
                InferenceGeo = Cap.Unknown,
                Effort = Cap.Unknown,
                Speed = Cap.Unknown,
                TaskBudget = Cap.Unknown,
            },
            ["claude-sonnet-4-5-20250929"] = new()
            {
                Documented = false,
                MaxOutputTokens = 64000,
                KnownModel = true,
                NativeStructuredOutput = true,
                Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
                ReasoningEfforts = [],
                Sampling = Cap.OnlyWithoutThinking,
                ForcedToolUse = true,
                ComputerUse = Cap.Unknown,
                AsyncTools = Cap.Unknown,
                ToolSearch = Cap.Unknown,
                Compaction = Cap.Unknown,
                ContextManagement = Cap.Unknown,
                MidConversationSystemMessages = Cap.Unknown,
                InferenceGeo = Cap.Unknown,
                Effort = Cap.Unknown,
                Speed = Cap.Unknown,
                TaskBudget = Cap.Unknown,
            },
        };

    private static readonly AnthropicLanguageModelRow UnknownClaudeModel = new()
    {
        Documented = false,
        MaxOutputTokens = 128000,
        KnownModel = false,
        NativeStructuredOutput = true,
        Thinking = new(["adaptive", "budget"], AnthropicCanBeDisabled.UpToHighEffort),
        ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
        Sampling = Cap.Unknown,
        ForcedToolUse = true,
    };

    // Legacy Claude models (Claude Instant, 2, and 3) and non-Claude model ids.
    private static readonly AnthropicLanguageModelRow UnknownLegacyModel = new()
    {
        Documented = false,
        MaxOutputTokens = 4096,
        KnownModel = false,
        NativeStructuredOutput = false,
        Thinking = new(["budget"], AnthropicCanBeDisabled.Always),
        ReasoningEfforts = null,
        Sampling = Cap.Yes,
        ForcedToolUse = true,
    };

    // Family rules, used only for model ids that are not listed in the matrix. The first match decides which listed
    // row's request behavior the model id uses. Maps to `unlistedModelFamilies`.
    private static readonly (
        Func<string, bool> Matches,
        AnthropicLanguageModelRow Row
    )[] UnlistedModelFamilies =
    [
        (Has("claude-sonnet-5-6"), LanguageModelDefinitions["claude-sonnet-5-6"]),
        (Has("claude-sonnet-5-5"), LanguageModelDefinitions["claude-sonnet-5-5"]),
        (Has("claude-opus-5-6"), LanguageModelDefinitions["claude-opus-5-6"]),
        (Has("claude-opus-5-5"), LanguageModelDefinitions["claude-opus-5-5"]),
        (Has("claude-haiku-5-5"), LanguageModelDefinitions["claude-haiku-5-5"]),
        (Has("claude-opus-5"), LanguageModelDefinitions["claude-opus-5"]),
        (Has("claude-fable-5-2"), LanguageModelDefinitions["claude-fable-5-2"]),
        (Has("claude-fable-5-1"), LanguageModelDefinitions["claude-fable-5-1"]),
        (Has("claude-fable-5"), LanguageModelDefinitions["claude-fable-5"]),
        (Has("claude-opus-4-8"), LanguageModelDefinitions["claude-opus-4-8"]),
        (Has("claude-opus-4-7"), LanguageModelDefinitions["claude-opus-4-7"]),
        (Has("claude-sonnet-5"), LanguageModelDefinitions["claude-sonnet-5"]),
        (Has("claude-sonnet-4-6"), LanguageModelDefinitions["claude-sonnet-4-6"]),
        (Has("claude-opus-4-6"), LanguageModelDefinitions["claude-opus-4-6"]),
        (Has("claude-sonnet-4-5"), LanguageModelDefinitions["claude-sonnet-4-5"]),
        (Has("claude-opus-4-5"), LanguageModelDefinitions["claude-opus-4-5"]),
        (Has("claude-haiku-4-5"), LanguageModelDefinitions["claude-haiku-4-5"]),
        (Has("claude-opus-4-1"), LanguageModelDefinitions["claude-opus-4-1"]),
        (id => ClaudeSonnet4.IsMatch(id), LanguageModelDefinitions["claude-sonnet-4-0"]),
        (id => ClaudeOpus4.IsMatch(id), LanguageModelDefinitions["claude-opus-4-0"]),
        (Has("claude-3-haiku"), LanguageModelDefinitions["claude-3-haiku-20240307"]),
        (id => LegacyClaude.IsMatch(id), UnknownLegacyModel),
        (Has("claude-"), UnknownClaudeModel),
    ];

    /// <summary>Entries for every listed model id, documented or not.</summary>
    private static readonly Dictionary<
        string,
        AnthropicLanguageModelEntry
    > ListedLanguageModelEntries = LanguageModelDefinitions.ToDictionary(
        pair => pair.Key,
        pair => CreateAnthropicLanguageModelEntry(pair.Value),
        StringComparer.Ordinal
    );

    /// <summary>Entries of the documented language models. Maps to <c>anthropicModelCatalog</c>.</summary>
    internal static IReadOnlyDictionary<
        string,
        AnthropicLanguageModelEntry
    > LanguageModelEntries { get; } =
        LanguageModelDefinitions
            .Where(pair => pair.Value.Documented)
            .ToDictionary(
                pair => pair.Key,
                pair => ListedLanguageModelEntries[pair.Key],
                StringComparer.Ordinal
            );

    /// <summary>
    /// Returns the entry of a language model. An id the matrix does not list resolves through the family rules, with
    /// nothing documented. Maps to <c>getAnthropicLanguageModelEntry</c>.
    /// </summary>
    internal static AnthropicLanguageModelEntry GetAnthropicLanguageModelEntry(string modelId)
    {
        return ListedLanguageModelEntries.TryGetValue(modelId, out var entry)
            ? entry
            : CreateAnthropicLanguageModelEntry(GetUnlistedModelRow(modelId));
    }

    /// <summary>The compatibility projection for request preparation. Maps to <c>getAnthropicModelCapabilities</c>.</summary>
    internal static AnthropicModelCapabilities GetAnthropicModelCapabilities(string modelId)
    {
        var entry = GetAnthropicLanguageModelEntry(modelId);
        var language = entry.Capabilities;
        return new AnthropicModelCapabilities(
            entry.MaxOutputTokens,
            language.NativeStructuredOutput,
            language.Reasoning.Adaptive,
            // Conditional support is enforced by the thinking-specific request checks.
            language.Sampling.Temperature
                is { IsSupported: false, Condition: null },
            language.Reasoning.SupportsXhighEffort,
            !language.Reasoning.CanDisableAboveHighEffort,
            !language.Reasoning.CanDisable,
            !language.Reasoning.Budget,
            !language.Tools.ForcedChoice,
            entry.KnownModel,
            language.Reasoning.BetweenTools,
            entry.DefaultPrefixMismatchBehavior,
            entry.StrictSchemaEnforcement
        );
    }

    private static Func<string, bool> Has(string fragment) =>
        id => id.IndexOf(fragment, StringComparison.Ordinal) >= 0;

    private static AnthropicLanguageModelRow GetUnlistedModelRow(string modelId)
    {
        var row = UnknownLegacyModel;
        foreach (var family in UnlistedModelFamilies)
        {
            if (family.Matches(modelId))
            {
                row = family.Row;
                break;
            }
        }

        return row with
        {
            Documented = false,
            ComputerUse = Cap.Unknown,
            AsyncTools = Cap.Unknown,
            ToolSearch = Cap.Unknown,
            Compaction = Cap.Unknown,
            ContextManagement = Cap.Unknown,
            MidConversationSystemMessages = Cap.Unknown,
            InferenceGeo = Cap.Unknown,
            Effort = Cap.Unknown,
            Speed = Cap.Unknown,
            TaskBudget = Cap.Unknown,
        };
    }

    private static AnthropicLanguageModelEntry CreateAnthropicLanguageModelEntry(
        AnthropicLanguageModelRow row
    )
    {
        var documentedOrUnknown = row.Documented
            ? ModelCapability.Supported
            : ModelCapability.Unknown;
        var modes = row.Thinking?.Modes ?? [];
        var canBeDisabled = row.Thinking?.CanBeDisabled ?? AnthropicCanBeDisabled.None;
        var efforts = row.ReasoningEfforts;
        var exceptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
        {
            ["structuredOutputMode"] =
                row.Documented && !row.ForcedToolUse
                    ? ModelCapability.When(
                        "Use auto or outputFormat; jsonTool is converted to outputFormat."
                    )
                    : documentedOrUnknown,
            ["compaction"] = row.Compaction,
            ["contextManagement"] = row.ContextManagement,
            ["midConversationSystemMessages"] = row.MidConversationSystemMessages,
            ["inferenceGeo"] = row.InferenceGeo,
            ["includePings"] = ModelCapability.Supported,
            ["thinking"] = ModelCapability.From(row.Thinking is not null),
            ["effort"] = row.Effort,
            ["speed"] = row.Speed,
            ["taskBudget"] = row.TaskBudget,
        };

        var providerOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal);
        foreach (var option in AnthropicProviderOptions.Language.Keys)
        {
            providerOptions[option] = exceptions.TryGetValue(option, out var value)
                ? value
                : documentedOrUnknown;
        }

        return new AnthropicLanguageModelEntry
        {
            DefaultPrefixMismatchBehavior = row.DefaultPrefixMismatchBehavior,
            StrictSchemaEnforcement = row.StrictSchemaEnforcement,
            Capabilities = new AnthropicLanguageCapabilities
            {
                Inputs = new LanguageInputCapabilities
                {
                    Image = documentedOrUnknown,
                    Audio = row.Documented ? ModelCapability.Unsupported : ModelCapability.Unknown,
                },
                ObjectGeneration = documentedOrUnknown,
                Tools = new AnthropicToolCapabilities
                {
                    Usage = documentedOrUnknown,
                    Streaming = documentedOrUnknown,
                    ForcedChoice = row.ForcedToolUse,
                    ComputerUse = row.ComputerUse,
                    WebSearch = documentedOrUnknown,
                    Async = row.AsyncTools,
                    ToolSearch = row.ToolSearch,
                },
                Reasoning = new AnthropicReasoningCapabilities
                {
                    Support = ModelCapability.From(row.Thinking is not null),
                    Efforts = efforts,
                    Adaptive = modes.Contains("adaptive"),
                    Budget = modes.Contains("budget"),
                    CanDisable = canBeDisabled != AnthropicCanBeDisabled.None,
                    CanDisableAboveHighEffort = canBeDisabled == AnthropicCanBeDisabled.Always,
                    SupportsXhighEffort = efforts?.Contains("xhigh") ?? false,
                    BetweenTools = modes.Contains("between-tools"),
                },
                Sampling = new AnthropicSamplingCapabilities
                {
                    Temperature = row.Sampling,
                    TopP = row.Sampling,
                    TopK = row.Sampling,
                    Logprobs = ModelCapability.Unsupported,
                },
                NativeStructuredOutput = row.NativeStructuredOutput,
                Compaction = row.Compaction,
            },
            ProviderOptions = providerOptions,
            MaxOutputTokens = row.MaxOutputTokens,
            KnownModel = row.KnownModel,
        };
    }
}
