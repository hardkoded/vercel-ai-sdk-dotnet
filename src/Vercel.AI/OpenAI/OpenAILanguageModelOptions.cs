// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAI;

/// <summary>Whether OpenAI also places an implicit prompt cache breakpoint. Maps to the <c>promptCacheOptions.mode</c> enum.</summary>
public enum OpenAIPromptCacheMode
{
    /// <summary><c>implicit</c>.</summary>
    Implicit,

    /// <summary><c>explicit</c>.</summary>
    Explicit,
}

/// <summary>Minimum lifetime of a prompt cache entry. Maps to the <c>promptCacheOptions.ttl</c> enum.</summary>
public enum OpenAIPromptCacheTtl
{
    /// <summary><c>30m</c>, the default.</summary>
    Minutes30,

    /// <summary><c>12h</c>. Responses only.</summary>
    Hours12,
}

/// <summary>Retention policy of the prompt cache. Maps to the <c>promptCacheRetention</c> enum.</summary>
public enum OpenAIPromptCacheRetention
{
    /// <summary><c>in_memory</c>, the default.</summary>
    InMemory,

    /// <summary><c>24h</c>: keeps cached prefixes active for up to 24 hours.</summary>
    Hours24,
}

/// <summary>Service tier of a request. Maps to the <c>serviceTier</c> enum.</summary>
public enum OpenAIServiceTier
{
    /// <summary><c>auto</c>, the default.</summary>
    Auto,

    /// <summary><c>flex</c>: 50% cheaper processing at the cost of increased latency.</summary>
    Flex,

    /// <summary><c>priority</c>: faster processing for Enterprise customers.</summary>
    Priority,

    /// <summary><c>fast</c>: OpenAI's newer name for <c>priority</c>.</summary>
    Fast,

    /// <summary><c>ultrafast</c>: access-controlled Ultrafast processing.</summary>
    Ultrafast,

    /// <summary><c>default</c>: standard pricing and performance for the model.</summary>
    Default,
}

/// <summary>Verbosity of the responses. Maps to the <c>textVerbosity</c> enum.</summary>
public enum OpenAITextVerbosity
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,
}

/// <summary>Role used for system messages. Maps to the <c>systemMessageMode</c> enum.</summary>
public enum OpenAISystemMessageMode
{
    /// <summary><c>system</c>.</summary>
    System,

    /// <summary><c>developer</c>.</summary>
    Developer,

    /// <summary><c>remove</c>: removes system messages entirely.</summary>
    Remove,
}

/// <summary>Reasoning effort of a request. Maps to the <c>reasoningEffort</c> enum of the Chat options and to <c>reasoningEffortUpdate</c> of the Responses options.</summary>
public enum OpenAIReasoningEffort
{
    /// <summary><c>none</c>.</summary>
    None,

    /// <summary><c>minimal</c>. Chat only.</summary>
    Minimal,

    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>xhigh</c>.</summary>
    Xhigh,

    /// <summary><c>max</c>.</summary>
    Max,
}

/// <summary>Extra fields of a Responses response. Maps to the <c>include</c> enum.</summary>
public enum OpenAIResponsesInclude
{
    /// <summary><c>reasoning.encrypted_content</c>.</summary>
    ReasoningEncryptedContent,

    /// <summary><c>file_search_call.results</c>.</summary>
    FileSearchCallResults,

    /// <summary><c>web_search_call.results</c>.</summary>
    WebSearchCallResults,

    /// <summary><c>message.output_text.logprobs</c>.</summary>
    MessageOutputTextLogprobs,
}

/// <summary>How much model work GPT-5.6 performs before it returns a final answer. Maps to the <c>reasoningMode</c> enum.</summary>
public enum OpenAIReasoningMode
{
    /// <summary><c>standard</c>, the default.</summary>
    Standard,

    /// <summary><c>pro</c>: increases quality, latency, and token usage.</summary>
    Pro,
}

/// <summary>Which available reasoning items GPT-5.6 can use. Maps to the <c>reasoningContext</c> enum.</summary>
public enum OpenAIReasoningContext
{
    /// <summary><c>auto</c>: the model default.</summary>
    Auto,

    /// <summary><c>current_turn</c>: excludes reasoning from earlier turns.</summary>
    CurrentTurn,

    /// <summary><c>all_turns</c>: makes compatible earlier reasoning available.</summary>
    AllTurns,
}

/// <summary>Output truncation. Maps to the <c>truncation</c> enum.</summary>
public enum OpenAITruncation
{
    /// <summary><c>auto</c>: truncates automatically.</summary>
    Auto,

    /// <summary><c>disabled</c>.</summary>
    Disabled,
}

/// <summary>Prompt cache behavior for GPT-5.6 and later models. Maps to <c>promptCacheOptions</c>.</summary>
public sealed class OpenAIPromptCacheOptions
{
    /// <summary>Whether OpenAI also places an implicit breakpoint.</summary>
    public OpenAIPromptCacheMode? Mode { get; set; }

    /// <summary>The minimum cache lifetime. The Chat API supports only <see cref="OpenAIPromptCacheTtl.Minutes30"/>.</summary>
    public OpenAIPromptCacheTtl? Ttl { get; set; }

    /// <summary>Writes the prompt to the cache without generating output. Responses only.</summary>
    public bool? Prewarm { get; set; }

    /// <summary>The id of a response to compare the cache behavior with. Responses only.</summary>
    public string? ComparisonResponseId { get; set; }

    internal JsonObject ToJson(bool chat)
    {
        var json = new JsonObject();
        if (Mode is { } mode)
        {
            json["mode"] = ProviderOptionsJson.Lower(mode);
        }

        if (Ttl is { } ttl)
        {
            json["ttl"] =
                ttl == OpenAIPromptCacheTtl.Minutes30 ? "30m"
                : chat
                    ? throw new InvalidArgumentException(
                        "providerOptions",
                        "12h",
                        "The Chat API supports only a 30m promptCacheOptions.ttl."
                    )
                : "12h";
        }

        if (!chat)
        {
            if (Prewarm is { } prewarm)
            {
                json["prewarm"] = prewarm;
            }

            ProviderOptionsJson.Set(json, "comparisonResponseId", ComparisonResponseId);
        }

        return json;
    }
}

/// <summary>Server-side compaction. Maps to an entry of <c>contextManagement</c> of the Responses options.</summary>
public sealed class OpenAIResponsesContextManagement
{
    /// <summary>The input token count from which the server compacts the context.</summary>
    public double CompactThreshold { get; set; }
}

/// <summary>
/// Prompt cache breakpoint options of a message or a message part, such as a text part. Assign it to the
/// <c>ProviderOptions</c> of the message or the part as it is. Maps to the <c>promptCacheBreakpoint</c> option that
/// <c>getPromptCacheBreakpoint</c> of <c>convert-to-openai-chat-messages.ts</c> reads.
/// </summary>
public sealed class OpenAIPromptCacheBreakpointOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Marks the exact end of a reusable prompt prefix.</summary>
    public OpenAIResponsesPromptCacheBreakpoint? PromptCacheBreakpoint { get; set; }

    /// <summary>
    /// Returns the options as provider options under <paramref name="providerOptionsName"/> (<c>openai</c> by
    /// default).
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(
        string providerOptionsName = "openai"
    )
    {
        var json = new JsonObject();
        if (PromptCacheBreakpoint is { } breakpoint)
        {
            var node = new JsonObject { ["mode"] = "explicit" };
            ProviderOptionsJson.Set(node, "ttl", breakpoint.Ttl);
            json["promptCacheBreakpoint"] = node;
        }

        return ProviderOptionsJson.Wrap(providerOptionsName, json);
    }
}

/// <summary>
/// Provider options of the OpenAI Responses API. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>OpenAILanguageModelResponsesOptions</c> of <c>openai-responses-language-model-options.ts</c>.
/// </summary>
public sealed class OpenAILanguageModelResponsesOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The id of the OpenAI Conversation to continue. Cannot be used with <see cref="PreviousResponseId"/>.</summary>
    public string? Conversation { get; set; }

    /// <summary>Extra fields to include in the response.</summary>
    public IReadOnlyList<OpenAIResponsesInclude>? Include { get; set; }

    /// <summary>Whether to include web search action sources in the response. The default is true.</summary>
    public bool? IncludeWebSearchSources { get; set; }

    /// <summary>Instructions for the model. They change the system or developer message when you continue a conversation with <see cref="PreviousResponseId"/>.</summary>
    public string? Instructions { get; set; }

    /// <summary>Whether the response includes token log probabilities. Use <see cref="TopLogprobs"/> for the top n tokens.</summary>
    public bool? Logprobs { get; set; }

    /// <summary>The number of most likely tokens to return log probabilities for, from 1 to 20. It takes precedence over <see cref="Logprobs"/>.</summary>
    public int? TopLogprobs { get; set; }

    /// <summary>The maximum number of calls to built-in tools in a response.</summary>
    public double? MaxToolCalls { get; set; }

    /// <summary>Metadata to store with the generation.</summary>
    public IReadOnlyDictionary<string, string>? Metadata { get; set; }

    /// <summary>Whether to use parallel tool calls. The default is true.</summary>
    public bool? ParallelToolCalls { get; set; }

    /// <summary>The id of the previous response, to continue a conversation.</summary>
    public string? PreviousResponseId { get; set; }

    /// <summary>A cache key that ties this prompt to cached prefixes.</summary>
    public string? PromptCacheKey { get; set; }

    /// <summary>Prompt cache behavior for GPT-5.6 and later models.</summary>
    public OpenAIPromptCacheOptions? PromptCacheOptions { get; set; }

    /// <summary>The retention policy of the prompt cache. Deprecated upstream for GPT-5.6 and later models: use <see cref="PromptCacheOptions"/>.</summary>
    public OpenAIPromptCacheRetention? PromptCacheRetention { get; set; }

    /// <summary>The reasoning effort of reasoning models, such as <c>low</c>, <c>medium</c> or <c>xhigh</c>. The supported values vary by model.</summary>
    public string? ReasoningEffort { get; set; }

    /// <summary>
    /// Updates the reasoning effort of GPT-6 and later models from this response on, without changing the request-level
    /// effort, which preserves the request prefix for prompt caching.
    /// </summary>
    public OpenAIReasoningEffort? ReasoningEffortUpdate { get; set; }

    /// <summary>How much model work GPT-5.6 performs before it returns a final answer.</summary>
    public OpenAIReasoningMode? ReasoningMode { get; set; }

    /// <summary>Which available reasoning items GPT-5.6 can use.</summary>
    public OpenAIReasoningContext? ReasoningContext { get; set; }

    /// <summary>The reasoning summary output: <c>auto</c> or <c>detailed</c>.</summary>
    public string? ReasoningSummary { get; set; }

    /// <summary>The identifier for safety monitoring and tracking.</summary>
    public string? SafetyIdentifier { get; set; }

    /// <summary>The service tier of the request.</summary>
    public OpenAIServiceTier? ServiceTier { get; set; }

    /// <summary>Whether to store the generation. The default is true.</summary>
    public bool? Store { get; set; }

    /// <summary>Whether to pass through non-image file types as generic input files, such as <c>text/csv</c>.</summary>
    public bool? PassThroughUnsupportedFiles { get; set; }

    /// <summary>Whether to use strict JSON schema validation. The default is true.</summary>
    public bool? StrictJsonSchema { get; set; }

    /// <summary>The verbosity of the responses.</summary>
    public OpenAITextVerbosity? TextVerbosity { get; set; }

    /// <summary>Overrides the request-level text format without changing output parsing.</summary>
    public OpenAIResponsesTextFormat? TextFormat { get; set; }

    /// <summary>Controls output truncation.</summary>
    public OpenAITruncation? Truncation { get; set; }

    /// <summary>A unique identifier of your end-user, which helps OpenAI to detect abuse.</summary>
    public string? User { get; set; }

    /// <summary>Overrides the system message mode of the model.</summary>
    public OpenAISystemMessageMode? SystemMessageMode { get; set; }

    /// <summary>Forces treating the model as a reasoning model, for stealth reasoning models.</summary>
    public bool? ForceReasoning { get; set; }

    /// <summary>Enables server-side context management (compaction).</summary>
    public IReadOnlyList<OpenAIResponsesContextManagement>? ContextManagement { get; set; }

    /// <summary>Requests explicit server-side compaction by appending a <c>compaction_trigger</c> item to the input.</summary>
    public bool? CompactionTrigger { get; set; }

    /// <summary>Restricts the callable tools to a subset while the tools list stays intact, which preserves prompt caching.</summary>
    public OpenAIResponsesAllowedTools? AllowedTools { get; set; }

    /// <summary>
    /// Validates the options and builds the provider options entry under <paramref name="providerOptionsName"/>
    /// (<c>openai</c> by default). Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value OpenAI does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(
        string providerOptionsName = "openai"
    )
    {
        if (TopLogprobs is < 1 or > 20)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                TopLogprobs,
                "topLogprobs must be between 1 and 20."
            );
        }

        var json = new JsonObject();
        ProviderOptionsJson.Set(json, "conversation", Conversation);
        if (Include is { } include)
        {
            json["include"] = ProviderOptionsJson.Array(include, value =>
                (JsonNode?)IncludeWire(value)
            );
        }

        if (IncludeWebSearchSources is { } includeWebSearchSources)
        {
            json["includeWebSearchSources"] = includeWebSearchSources;
        }

        ProviderOptionsJson.Set(json, "instructions", Instructions);
        if (TopLogprobs is { } topLogprobs)
        {
            json["logprobs"] = topLogprobs;
        }
        else if (Logprobs is { } logprobs)
        {
            json["logprobs"] = logprobs;
        }

        if (MaxToolCalls is { } maxToolCalls)
        {
            json["maxToolCalls"] = ProviderOptionsJson.Number(maxToolCalls);
        }

        if (Metadata is { } metadata)
        {
            json["metadata"] = ProviderOptionsJson.StringMap(metadata);
        }

        if (ParallelToolCalls is { } parallelToolCalls)
        {
            json["parallelToolCalls"] = parallelToolCalls;
        }

        ProviderOptionsJson.Set(json, "previousResponseId", PreviousResponseId);
        ProviderOptionsJson.Set(json, "promptCacheKey", PromptCacheKey);
        if (PromptCacheOptions is { } promptCacheOptions)
        {
            json["promptCacheOptions"] = promptCacheOptions.ToJson(chat: false);
        }

        if (PromptCacheRetention is { } promptCacheRetention)
        {
            json["promptCacheRetention"] =
                promptCacheRetention == OpenAIPromptCacheRetention.InMemory ? "in_memory" : "24h";
        }

        ProviderOptionsJson.Set(json, "reasoningEffort", ReasoningEffort);
        if (ReasoningEffortUpdate is { } reasoningEffortUpdate)
        {
            json["reasoningEffortUpdate"] =
                reasoningEffortUpdate == OpenAIReasoningEffort.Minimal
                    ? throw new InvalidArgumentException(
                        "providerOptions",
                        "minimal",
                        "reasoningEffortUpdate must be none, low, medium, high, xhigh or max."
                    )
                    : ProviderOptionsJson.Lower(reasoningEffortUpdate);
        }

        if (ReasoningMode is { } reasoningMode)
        {
            json["reasoningMode"] = ProviderOptionsJson.Lower(reasoningMode);
        }

        if (ReasoningContext is { } reasoningContext)
        {
            json["reasoningContext"] = ProviderOptionsJson.Lower(reasoningContext);
        }

        ProviderOptionsJson.Set(json, "reasoningSummary", ReasoningSummary);
        ProviderOptionsJson.Set(json, "safetyIdentifier", SafetyIdentifier);
        if (ServiceTier is { } serviceTier)
        {
            json["serviceTier"] = ProviderOptionsJson.Lower(serviceTier);
        }

        if (Store is { } store)
        {
            json["store"] = store;
        }

        if (PassThroughUnsupportedFiles is { } passThroughUnsupportedFiles)
        {
            json["passThroughUnsupportedFiles"] = passThroughUnsupportedFiles;
        }

        if (StrictJsonSchema is { } strictJsonSchema)
        {
            json["strictJsonSchema"] = strictJsonSchema;
        }

        if (TextVerbosity is { } textVerbosity)
        {
            json["textVerbosity"] = ProviderOptionsJson.Lower(textVerbosity);
        }

        if (TextFormat is { } textFormat)
        {
            json["textFormat"] = textFormat.ToJson();
        }

        if (Truncation is { } truncation)
        {
            json["truncation"] = ProviderOptionsJson.Lower(truncation);
        }

        ProviderOptionsJson.Set(json, "user", User);
        if (SystemMessageMode is { } systemMessageMode)
        {
            json["systemMessageMode"] = ProviderOptionsJson.Lower(systemMessageMode);
        }

        if (ForceReasoning is { } forceReasoning)
        {
            json["forceReasoning"] = forceReasoning;
        }

        if (ContextManagement is { } contextManagement)
        {
            json["contextManagement"] = ProviderOptionsJson.Array(
                contextManagement,
                entry => new JsonObject
                {
                    ["type"] = "compaction",
                    ["compactThreshold"] = ProviderOptionsJson.Number(entry.CompactThreshold),
                }
            );
        }

        if (CompactionTrigger is { } compactionTrigger)
        {
            json["compactionTrigger"] = compactionTrigger;
        }

        if (AllowedTools is { } allowedTools)
        {
            var node = new JsonObject
            {
                ["toolNames"] = ProviderOptionsJson.Strings(allowedTools.ToolNames),
            };
            if (allowedTools.Mode is { } toolsMode)
            {
                node["mode"] = ProviderOptionsJson.Lower(toolsMode);
            }
            json["allowedTools"] = node;
        }

        return ProviderOptionsJson.Wrap(providerOptionsName, json);
    }

    private static string IncludeWire(OpenAIResponsesInclude value) =>
        value switch
        {
            OpenAIResponsesInclude.ReasoningEncryptedContent => "reasoning.encrypted_content",
            OpenAIResponsesInclude.FileSearchCallResults => "file_search_call.results",
            OpenAIResponsesInclude.WebSearchCallResults => "web_search_call.results",
            _ => "message.output_text.logprobs",
        };
}

/// <summary>A predicted output of the Chat API. Maps to the <c>prediction</c> option.</summary>
public sealed class OpenAIChatPrediction
{
    /// <summary>The predicted content.</summary>
    public string Content { get; set; } = string.Empty;
}

/// <summary>
/// Provider options of the OpenAI Chat Completions API. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>OpenAILanguageModelChatOptions</c> of <c>openai-chat-language-model-options.ts</c>.
/// </summary>
public sealed class OpenAILanguageModelChatOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Modifies the likelihood of tokens, keyed by token id, with a bias from -100 to 100.</summary>
    public IReadOnlyDictionary<int, double>? LogitBias { get; set; }

    /// <summary>Whether the response includes token log probabilities. Use <see cref="TopLogprobs"/> for the top n tokens.</summary>
    public bool? Logprobs { get; set; }

    /// <summary>The number of most likely tokens to return log probabilities for. It takes precedence over <see cref="Logprobs"/>.</summary>
    public int? TopLogprobs { get; set; }

    /// <summary>Whether to enable parallel function calling during tool use. The default is true.</summary>
    public bool? ParallelToolCalls { get; set; }

    /// <summary>A unique identifier of your end-user, which helps OpenAI to detect abuse.</summary>
    public string? User { get; set; }

    /// <summary>The reasoning effort of reasoning models. The default is <c>medium</c>.</summary>
    public OpenAIReasoningEffort? ReasoningEffort { get; set; }

    /// <summary>The maximum number of completion tokens to generate. Useful for reasoning models.</summary>
    public double? MaxCompletionTokens { get; set; }

    /// <summary>Whether to enable persistence in the Responses API.</summary>
    public bool? Store { get; set; }

    /// <summary>Metadata to associate with the request. Keys have at most 64 characters, values at most 512.</summary>
    public IReadOnlyDictionary<string, string>? Metadata { get; set; }

    /// <summary>The predicted output, for prediction mode.</summary>
    public OpenAIChatPrediction? Prediction { get; set; }

    /// <summary>The service tier of the request.</summary>
    public OpenAIServiceTier? ServiceTier { get; set; }

    /// <summary>Whether to use strict JSON schema validation. The default is true.</summary>
    public bool? StrictJsonSchema { get; set; }

    /// <summary>The verbosity of the responses.</summary>
    public OpenAITextVerbosity? TextVerbosity { get; set; }

    /// <summary>A cache key for prompt caching.</summary>
    public string? PromptCacheKey { get; set; }

    /// <summary>Prompt cache behavior for GPT-5.6 and later models.</summary>
    public OpenAIPromptCacheOptions? PromptCacheOptions { get; set; }

    /// <summary>The retention policy of the prompt cache. Deprecated upstream for GPT-5.6 and later models: use <see cref="PromptCacheOptions"/>.</summary>
    public OpenAIPromptCacheRetention? PromptCacheRetention { get; set; }

    /// <summary>A stable identifier that helps detect users who violate OpenAI's usage policies.</summary>
    public string? SafetyIdentifier { get; set; }

    /// <summary>Overrides the system message mode of the model.</summary>
    public OpenAISystemMessageMode? SystemMessageMode { get; set; }

    /// <summary>Forces treating the model as a reasoning model, for stealth reasoning models.</summary>
    public bool? ForceReasoning { get; set; }

    /// <summary>
    /// Validates the options and builds the provider options entry under <paramref name="providerOptionsName"/>
    /// (<c>openai</c> by default). Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value OpenAI does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(
        string providerOptionsName = "openai"
    )
    {
        var json = new JsonObject();
        if (LogitBias is { } logitBias)
        {
            var node = new JsonObject();
            foreach (var pair in logitBias)
            {
                node[pair.Key.ToString(System.Globalization.CultureInfo.InvariantCulture)] =
                    ProviderOptionsJson.Number(pair.Value);
            }

            json["logitBias"] = node;
        }

        if (TopLogprobs is { } topLogprobs)
        {
            json["logprobs"] = topLogprobs;
        }
        else if (Logprobs is { } logprobs)
        {
            json["logprobs"] = logprobs;
        }

        if (ParallelToolCalls is { } parallelToolCalls)
        {
            json["parallelToolCalls"] = parallelToolCalls;
        }

        ProviderOptionsJson.Set(json, "user", User);
        if (ReasoningEffort is { } reasoningEffort)
        {
            json["reasoningEffort"] = ProviderOptionsJson.Lower(reasoningEffort);
        }

        if (MaxCompletionTokens is { } maxCompletionTokens)
        {
            json["maxCompletionTokens"] = ProviderOptionsJson.Number(maxCompletionTokens);
        }

        if (Store is { } store)
        {
            json["store"] = store;
        }

        if (Metadata is { } metadata)
        {
            foreach (var pair in metadata)
            {
                if (pair.Key.Length > 64 || pair.Value.Length > 512)
                {
                    throw new InvalidArgumentException(
                        "providerOptions",
                        pair.Key,
                        "metadata keys have at most 64 characters and values at most 512."
                    );
                }
            }

            json["metadata"] = ProviderOptionsJson.StringMap(metadata);
        }

        if (Prediction is { } prediction)
        {
            json["prediction"] = new JsonObject
            {
                ["type"] = "content",
                ["content"] = prediction.Content,
            };
        }

        if (ServiceTier is { } serviceTier)
        {
            json["serviceTier"] = ProviderOptionsJson.Lower(serviceTier);
        }

        if (StrictJsonSchema is { } strictJsonSchema)
        {
            json["strictJsonSchema"] = strictJsonSchema;
        }

        if (TextVerbosity is { } textVerbosity)
        {
            json["textVerbosity"] = ProviderOptionsJson.Lower(textVerbosity);
        }

        ProviderOptionsJson.Set(json, "promptCacheKey", PromptCacheKey);
        if (PromptCacheOptions is { } promptCacheOptions)
        {
            json["promptCacheOptions"] = promptCacheOptions.ToJson(chat: true);
        }

        if (PromptCacheRetention is { } promptCacheRetention)
        {
            json["promptCacheRetention"] =
                promptCacheRetention == OpenAIPromptCacheRetention.InMemory ? "in_memory" : "24h";
        }

        ProviderOptionsJson.Set(json, "safetyIdentifier", SafetyIdentifier);
        if (SystemMessageMode is { } systemMessageMode)
        {
            json["systemMessageMode"] = ProviderOptionsJson.Lower(systemMessageMode);
        }

        if (ForceReasoning is { } forceReasoning)
        {
            json["forceReasoning"] = forceReasoning;
        }

        return ProviderOptionsJson.Wrap(providerOptionsName, json);
    }
}
