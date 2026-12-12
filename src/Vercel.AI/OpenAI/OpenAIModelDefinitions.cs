// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.OpenAI;

/// <summary>Tool support of a language model row. Maps to the <c>tools</c> column of <c>OpenAILanguageModelRow</c>.</summary>
internal sealed record OpenAIRowTools(bool Usage, bool Streaming);

/// <summary>
/// One row of the language model matrix. Maps to <c>OpenAILanguageModelRow</c>. Every capability that differs between
/// models is its own column, and nothing is derived from the model id or from another column.
/// </summary>
internal sealed class OpenAILanguageModelRow
{
    /// <summary>APIs that suggest this model id: <c>chat</c>, <c>responses</c>, <c>completion</c>, <c>decision</c>.</summary>
    public IReadOnlyList<string> Endpoints { get; init; } = [];

    /// <summary><see langword="false"/> keeps a known model id out of the exported catalog.</summary>
    public bool Documented { get; init; }

    public bool Discontinued { get; init; }

    /// <summary>Reasoning efforts the model accepts. Null means the model does not reason.</summary>
    public IReadOnlyList<string>? ReasoningEfforts { get; init; }

    public bool SamplingAtReasoningEffortNone { get; init; }

    public ModelCapability Temperature { get; init; } = ModelCapability.Unknown;

    public ModelCapability TopP { get; init; } = ModelCapability.Unknown;

    public ModelCapability Logprobs { get; init; } = ModelCapability.Unknown;

    public bool AsyncTools { get; init; }

    public bool FlexProcessing { get; init; }

    public bool PriorityProcessing { get; init; }

    public bool ConfigurationUpdates { get; init; }

    public bool PromptCacheRetention { get; init; }

    public bool PromptCacheOptions { get; init; }

    /// <summary>Chat Completions accepts temperature when the model is not reasoning.</summary>
    public bool ChatTemperature { get; init; }

    /// <summary>Chat Completions accepts function tools together with reasoning.</summary>
    public bool ChatFunctionToolsWithReasoning { get; init; }

    /// <summary>Responses only accepts logprobs when the model is not reasoning.</summary>
    public bool ResponsesLogprobsRequireNonReasoning { get; init; }

    /// <summary>Responses API supports video understanding via the <c>video_read</c> tool.</summary>
    public bool VideoUnderstanding { get; set; }

    /// <summary>Responses API supports direct audio understanding via <c>input_audio</c>.</summary>
    public bool AudioUnderstanding { get; init; }

    /// <summary><c>remove</c>, <c>system</c>, or <c>developer</c>.</summary>
    public string SystemMessageMode { get; init; } = "system";

    public bool? ObjectGeneration { get; init; }

    public OpenAIRowTools? Tools { get; init; }

    /// <summary>Model-specific restrictions on accepted provider option values.</summary>
    public IReadOnlyDictionary<string, ModelCapability>? ProviderOptions { get; init; }

    /// <summary>A copy of the row without video understanding, for a dated snapshot of an exact-ID gated model. .NET-only helper for the inline exact-ID branch of <c>getOpenAILanguageModelEntry</c>, which builds the same copy with object spreads.</summary>
    public OpenAILanguageModelRow WithoutVideoUnderstanding()
    {
        var copy = (OpenAILanguageModelRow)MemberwiseClone();
        copy.VideoUnderstanding = false;
        return copy;
    }
}

/// <summary>Conditional support cells of the language model matrix. Maps to the constants above <c>openaiModelDefinitions</c>.</summary>
internal static class OpenAIModelConditions
{
    public static readonly ModelCapability AtReasoningEffortNone = ModelCapability.When(
        "Only when reasoning effort is none."
    );

    public static readonly ModelCapability ExceptSearchPreviewChat = ModelCapability.When(
        "Not supported by Chat Completions search preview models."
    );

    public static readonly ModelCapability LogprobsAtReasoningEffortNoneInChat =
        ModelCapability.When(
            "Chat Completions requires reasoning effort none; Responses support is model-dependent."
        );

    public static readonly ModelCapability LogprobsNotWhileReasoningInChat = ModelCapability.When(
        "Not supported by Chat Completions while reasoning; Responses support is model-dependent."
    );

    public static readonly ModelCapability StandardReasoningMode = ModelCapability.When(
        "Only standard mode."
    );

    public static readonly ModelCapability ProReasoningMode = ModelCapability.When(
        "Only pro mode."
    );

    public static readonly ModelCapability CurrentTurnReasoningContext = ModelCapability.When(
        "Only auto and current_turn."
    );

    public static readonly ModelCapability ExtendedPromptCacheRetention = ModelCapability.When(
        "Only 24h retention."
    );

    public static readonly ModelCapability MediumTextVerbosity = ModelCapability.When(
        "Only medium verbosity."
    );

    public static readonly ModelCapability WithoutUltrafast = ModelCapability.When(
        "ultrafast is not supported."
    );

    public static readonly ModelCapability ResponsesApiOnly = ModelCapability.When(
        "Responses API only."
    );
}

/// <summary>Maps to <c>openaiProviderOptions</c>.</summary>
internal static class OpenAIProviderOptions
{
    /// <summary>Options accepted under <c>providerOptions.openai</c>. Language options are the Responses API options.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["conversation"] = new("OpenAI Conversation ID to continue."),
            ["include"] = new("Extra fields to include in the response."),
            ["includeWebSearchSources"] = new("Include web search action sources."),
            ["instructions"] = new("Instructions for the model."),
            ["logprobs"] = new("Return token log probabilities."),
            ["maxToolCalls"] = new("Maximum number of built-in tool calls."),
            ["metadata"] = new("Metadata to store with the generation."),
            ["parallelToolCalls"] = new("Whether to use parallel tool calls."),
            ["previousResponseId"] = new("Previous response ID to continue."),
            ["promptCacheKey"] = new("Cache key for prompt caching."),
            ["promptCacheOptions"] = new("Prompt cache mode, TTL, prewarm, and diagnostics."),
            ["promptCacheRetention"] = new("Prompt cache retention policy."),
            ["reasoningEffort"] = new("Reasoning effort."),
            ["reasoningEffortUpdate"] = new("Reasoning effort update from this response onward."),
            ["reasoningMode"] = new("Standard or pro reasoning mode."),
            ["reasoningContext"] = new("Which reasoning items can be used."),
            ["reasoningSummary"] = new("Reasoning summary output."),
            ["safetyIdentifier"] = new("Identifier for safety monitoring."),
            ["serviceTier"] = new("Service tier for the request."),
            ["store"] = new("Whether to store the generation."),
            ["passThroughUnsupportedFiles"] = new(
                "Send non-image file types as generic input files."
            ),
            ["strictJsonSchema"] = new("Use strict JSON schema validation."),
            ["textVerbosity"] = new("Verbosity of text responses."),
            ["textFormat"] = new("Stable request-level text format."),
            ["truncation"] = new("Output truncation behavior."),
            ["user"] = new("End-user identifier for abuse monitoring."),
            ["systemMessageMode"] = new("System message role override."),
            ["forceReasoning"] = new("Treat the model as a reasoning model."),
            ["contextManagement"] = new("Server-side context compaction."),
            ["compactionTrigger"] = new("Request explicit compaction."),
            ["allowedTools"] = new("Restrict callable tools to a subset."),
        };
}

/// <summary>
/// Language model matrix: model ids by capability. To add a model, add a row and fill in every column.
/// Maps to <c>openaiModelDefinitions</c>.
/// </summary>
internal static class OpenAIModelDefinitions
{
    public static readonly IReadOnlyDictionary<string, OpenAILanguageModelRow> Rows =
        new Dictionary<string, OpenAILanguageModelRow>(StringComparer.Ordinal)
        {
            ["gpt-6.3-astra"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = ModelCapability.Unsupported,
                AsyncTools = true,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = true,
                PromptCacheRetention = false,
                PromptCacheOptions = true,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                VideoUnderstanding = true,
                AudioUnderstanding = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-6.2-astra"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = ModelCapability.Unsupported,
                AsyncTools = true,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = true,
                PromptCacheRetention = false,
                PromptCacheOptions = true,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
            },
            ["gpt-6.2-sol"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["low", "medium", "high", "xhigh", "max"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = ModelCapability.Unsupported,
                AsyncTools = true,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = true,
                PromptCacheRetention = false,
                PromptCacheOptions = true,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
            },
            ["gpt-6-astra"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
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
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
            },
            ["gpt-6.1-sol"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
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
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
            },
            ["gpt-6.1-terra"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh", "max"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = true,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = true,
                PromptCacheRetention = false,
                PromptCacheOptions = true,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-6-luna"] = new()
            {
                Endpoints = ["chat", "responses", "decision"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh", "max"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = true,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = true,
                PromptCacheRetention = false,
                PromptCacheOptions = true,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-6-sol"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh", "max"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = true,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = true,
                PromptCacheRetention = false,
                PromptCacheOptions = true,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5.6"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh", "max"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = true,
                PromptCacheRetention = true,
                PromptCacheOptions = true,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs requires reasoning effort none."
                    ),
                    ["promptCacheRetention"] = OpenAIModelConditions.ExtendedPromptCacheRetention,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5.6-luna"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh", "max"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = true,
                PromptCacheRetention = true,
                PromptCacheOptions = true,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs requires reasoning effort none."
                    ),
                    ["promptCacheRetention"] = OpenAIModelConditions.ExtendedPromptCacheRetention,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5.6-sol"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh", "max"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = true,
                PromptCacheRetention = true,
                PromptCacheOptions = true,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs requires reasoning effort none."
                    ),
                    ["promptCacheRetention"] = OpenAIModelConditions.ExtendedPromptCacheRetention,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5.6-terra"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh", "max"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = true,
                PromptCacheRetention = true,
                PromptCacheOptions = true,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs requires reasoning effort none."
                    ),
                    ["promptCacheRetention"] = OpenAIModelConditions.ExtendedPromptCacheRetention,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5.5"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs requires reasoning effort none."
                    ),
                    ["reasoningMode"] = OpenAIModelConditions.StandardReasoningMode,
                    ["promptCacheRetention"] = OpenAIModelConditions.ExtendedPromptCacheRetention,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5.4-pro"] = new()
            {
                Endpoints = ["responses"],
                Documented = true,
                ReasoningEfforts = ["medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = ModelCapability.Unsupported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs is not supported."
                    ),
                    ["reasoningMode"] = OpenAIModelConditions.ProReasoningMode,
                    ["serviceTier"] = ModelCapability.When("flex and ultrafast are not supported."),
                },
            },
            ["gpt-5.4"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs requires reasoning effort none."
                    ),
                    ["reasoningMode"] = OpenAIModelConditions.StandardReasoningMode,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5.4-mini"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs requires reasoning effort none."
                    ),
                    ["reasoningMode"] = OpenAIModelConditions.StandardReasoningMode,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5.4-nano"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = false,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs requires reasoning effort none."
                    ),
                    ["reasoningMode"] = OpenAIModelConditions.StandardReasoningMode,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5.3-chat-latest"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                Discontinued = true,
                ReasoningEfforts = ["medium"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.2-pro"] = new()
            {
                Endpoints = ["responses"],
                Documented = true,
                ReasoningEfforts = ["medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = ModelCapability.Unsupported,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs is not supported."
                    ),
                    ["reasoningMode"] = OpenAIModelConditions.ProReasoningMode,
                    ["reasoningContext"] = OpenAIModelConditions.CurrentTurnReasoningContext,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5.2-chat-latest"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                Discontinued = true,
                ReasoningEfforts = ["medium"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.2"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs requires reasoning effort none."
                    ),
                    ["reasoningMode"] = OpenAIModelConditions.StandardReasoningMode,
                    ["reasoningContext"] = OpenAIModelConditions.CurrentTurnReasoningContext,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5.1-codex-mini"] = new()
            {
                Endpoints = ["responses"],
                Documented = true,
                Discontinued = true,
                ReasoningEfforts = ["none", "low", "medium", "high"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.LogprobsAtReasoningEffortNoneInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.1-codex"] = new()
            {
                Endpoints = ["responses"],
                Documented = true,
                Discontinued = true,
                ReasoningEfforts = ["none", "low", "medium", "high"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.LogprobsAtReasoningEffortNoneInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.1-chat-latest"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                Discontinued = true,
                ReasoningEfforts = ["medium"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.1"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["none", "low", "medium", "high"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.AtReasoningEffortNone,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs requires reasoning effort none."
                    ),
                    ["reasoningMode"] = OpenAIModelConditions.StandardReasoningMode,
                    ["reasoningContext"] = OpenAIModelConditions.CurrentTurnReasoningContext,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5-pro"] = new()
            {
                Endpoints = ["responses"],
                Documented = true,
                ReasoningEfforts = ["high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = ModelCapability.Unsupported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs is not supported."
                    ),
                    ["serviceTier"] = ModelCapability.When("flex is not supported."),
                },
            },
            ["gpt-5"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["minimal", "low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = ModelCapability.Unsupported,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs is not supported."
                    ),
                    ["reasoningMode"] = OpenAIModelConditions.StandardReasoningMode,
                    ["reasoningContext"] = OpenAIModelConditions.CurrentTurnReasoningContext,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5-mini"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["minimal", "low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = ModelCapability.Unsupported,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs is not supported."
                    ),
                    ["reasoningMode"] = OpenAIModelConditions.StandardReasoningMode,
                    ["reasoningContext"] = OpenAIModelConditions.CurrentTurnReasoningContext,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5-nano"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                ReasoningEfforts = ["minimal", "low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = ModelCapability.Unsupported,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = true,
                SystemMessageMode = "developer",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["include"] = ModelCapability.When(
                        "message.output_text.logprobs is not supported."
                    ),
                    ["reasoningMode"] = OpenAIModelConditions.StandardReasoningMode,
                    ["reasoningContext"] = OpenAIModelConditions.CurrentTurnReasoningContext,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-5-codex"] = new()
            {
                Endpoints = ["responses"],
                Documented = true,
                Discontinued = true,
                ReasoningEfforts = ["low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5-chat-latest"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                Discontinued = true,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = false,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
                ObjectGeneration = false,
                Tools = new(false, false),
            },
            ["gpt-4.1"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["textVerbosity"] = OpenAIModelConditions.MediumTextVerbosity,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-4.1-mini"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["textVerbosity"] = OpenAIModelConditions.MediumTextVerbosity,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-4.1-nano"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                Discontinued = true,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["textVerbosity"] = OpenAIModelConditions.MediumTextVerbosity,
                },
            },
            ["gpt-4o"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["textVerbosity"] = OpenAIModelConditions.MediumTextVerbosity,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-4o-mini"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = true,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["textVerbosity"] = OpenAIModelConditions.MediumTextVerbosity,
                    ["serviceTier"] = OpenAIModelConditions.WithoutUltrafast,
                },
            },
            ["gpt-3.5-turbo"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = false,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-3.5-turbo-0125"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = false,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-3.5-turbo-1106"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = false,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-3.5-turbo-16k"] = new()
            {
                Endpoints = ["chat"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = false,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4.1-2025-04-14"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4.1-mini-2025-04-14"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4.1-nano-2025-04-14"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-2024-05-13"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-2024-08-06"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-2024-11-20"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-audio-preview"] = new()
            {
                Endpoints = ["chat"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-audio-preview-2024-12-17"] = new()
            {
                Endpoints = ["chat"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-audio-preview-2025-06-03"] = new()
            {
                Endpoints = ["chat"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-mini-2024-07-18"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-mini-audio-preview"] = new()
            {
                Endpoints = ["chat"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-mini-audio-preview-2024-12-17"] = new()
            {
                Endpoints = ["chat"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-mini-search-preview"] = new()
            {
                Endpoints = ["chat"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = OpenAIModelConditions.ExceptSearchPreviewChat,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = false,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-mini-search-preview-2025-03-11"] = new()
            {
                Endpoints = ["chat"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = OpenAIModelConditions.ExceptSearchPreviewChat,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = false,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-search-preview"] = new()
            {
                Endpoints = ["chat"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = OpenAIModelConditions.ExceptSearchPreviewChat,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = false,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-4o-search-preview-2025-03-11"] = new()
            {
                Endpoints = ["chat"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = OpenAIModelConditions.ExceptSearchPreviewChat,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = false,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-5-2025-08-07"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["minimal", "low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5-mini-2025-08-07"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["minimal", "low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5-nano-2025-08-07"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["minimal", "low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = false,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.1-2025-11-13"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["none", "low", "medium", "high"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.LogprobsAtReasoningEffortNoneInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.2-2025-12-11"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.LogprobsAtReasoningEffortNoneInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.2-pro-2025-12-11"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.4-2026-03-05"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.LogprobsAtReasoningEffortNoneInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.4-mini-2026-03-17"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.LogprobsAtReasoningEffortNoneInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.4-nano-2026-03-17"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.LogprobsAtReasoningEffortNoneInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = false,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.4-pro-2026-03-05"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.5-2026-04-23"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.LogprobsAtReasoningEffortNoneInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["o1"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = false,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["o1-2024-12-17"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = false,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["o3"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["o3-2025-04-16"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["o3-mini"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["o3-mini-2025-01-31"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["o4-mini"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["o4-mini-2025-04-16"] = new()
            {
                Endpoints = ["chat", "responses"],
                Documented = false,
                ReasoningEfforts = ["low", "medium", "high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5-pro-2025-10-06"] = new()
            {
                Endpoints = ["responses"],
                Documented = false,
                ReasoningEfforts = ["high"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.1-codex-max"] = new()
            {
                Endpoints = ["responses"],
                Documented = false,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.LogprobsAtReasoningEffortNoneInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.2-codex"] = new()
            {
                Endpoints = ["responses"],
                Documented = false,
                ReasoningEfforts = ["low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Unsupported,
                TopP = ModelCapability.Unsupported,
                Logprobs = OpenAIModelConditions.LogprobsNotWhileReasoningInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-5.3-codex"] = new()
            {
                Endpoints = ["responses"],
                Documented = false,
                ReasoningEfforts = ["none", "low", "medium", "high", "xhigh"],
                SamplingAtReasoningEffortNone = true,
                Temperature = OpenAIModelConditions.AtReasoningEffortNone,
                TopP = OpenAIModelConditions.AtReasoningEffortNone,
                Logprobs = OpenAIModelConditions.LogprobsAtReasoningEffortNoneInChat,
                AsyncTools = false,
                FlexProcessing = true,
                PriorityProcessing = true,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "developer",
            },
            ["gpt-3.5-turbo-instruct"] = new()
            {
                Endpoints = ["completion"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = false,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
            ["gpt-3.5-turbo-instruct-0914"] = new()
            {
                Endpoints = ["completion"],
                Documented = false,
                SamplingAtReasoningEffortNone = false,
                Temperature = ModelCapability.Supported,
                TopP = ModelCapability.Supported,
                Logprobs = ModelCapability.Supported,
                AsyncTools = false,
                FlexProcessing = false,
                PriorityProcessing = false,
                ConfigurationUpdates = false,
                PromptCacheRetention = true,
                PromptCacheOptions = false,
                ChatTemperature = true,
                ChatFunctionToolsWithReasoning = true,
                ResponsesLogprobsRequireNonReasoning = false,
                SystemMessageMode = "system",
            },
        };
}
