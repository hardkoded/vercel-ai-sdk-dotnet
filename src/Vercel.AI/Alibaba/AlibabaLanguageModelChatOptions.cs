// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Alibaba;

/// <summary>Request-level prompt cache settings. Maps to the <c>promptCacheOptions</c> object of <c>AlibabaLanguageModelChatOptions</c>.</summary>
public sealed class AlibabaPromptCacheOptions
{
    /// <summary>
    /// <see cref="AlibabaPromptCacheMode.Implicit"/> places an automatic cache breakpoint at the end of the input;
    /// <see cref="AlibabaPromptCacheMode.Explicit"/> caches only at <c>cacheControl</c> breakpoints.
    /// </summary>
    public AlibabaPromptCacheMode? Mode { get; set; }

    /// <summary>The cache lifetime of every breakpoint in the request. Defaults to five minutes.</summary>
    public AlibabaPromptCacheTtl? Ttl { get; set; }
}

/// <summary>
/// Alibaba chat options, sent under <c>providerOptions.alibaba</c>. Assign it to <c>ProviderOptions</c> as it is. Maps
/// to <c>AlibabaLanguageModelChatOptions</c> of <c>alibaba-chat-language-model-options.ts</c>.
/// </summary>
public sealed class AlibabaLanguageModelChatOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Enables thinking/reasoning mode for supported models. When enabled, the model generates reasoning content before
    /// the response. Defaults to false.
    /// </summary>
    public bool? EnableThinking { get; set; }

    /// <summary>Maximum number of reasoning tokens to generate. Must be positive.</summary>
    public double? ThinkingBudget { get; set; }

    /// <summary>
    /// Reasoning effort level, sent as <c>reasoning_effort</c> as given. Some models reject values they do not support
    /// (for example, <c>glm-5.3</c> accepts only low, high, and max), and some reject <c>reasoning_effort</c> together
    /// with <see cref="ThinkingBudget"/>. <see cref="AlibabaReasoningEffort.None"/> disables thinking on models that can
    /// turn it off.
    /// </summary>
    public AlibabaReasoningEffort? ReasoningEffort { get; set; }

    /// <summary>Request-level prompt cache settings, sent as <c>prompt_cache_options</c>.</summary>
    public AlibabaPromptCacheOptions? PromptCacheOptions { get; set; }

    /// <summary>
    /// Whether to preserve reasoning from previous assistant messages. When enabled, historical reasoning is sent
    /// separately as <c>reasoning_content</c> and Alibaba receives <c>preserve_thinking: true</c>. Defaults to true for
    /// models that support preserved thinking; set to false to opt out.
    /// </summary>
    public bool? PreserveThinking { get; set; }

    /// <summary>Whether to enable parallel function calling during tool use. Defaults to true.</summary>
    public bool? ParallelToolCalls { get; set; }

    /// <summary>Validates the options and returns them under <c>alibaba</c>. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException"><see cref="ThinkingBudget"/> is not positive.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (ThinkingBudget is { } budget && !(budget > 0))
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "thinkingBudget",
                "thinkingBudget must be a positive number."
            );
        }

        var json = new JsonObject();
        if (EnableThinking is { } enableThinking)
        {
            json["enableThinking"] = enableThinking;
        }

        if (ThinkingBudget is { } thinkingBudget)
        {
            json["thinkingBudget"] = thinkingBudget;
        }

        if (ReasoningEffort is { } reasoningEffort)
        {
            json["reasoningEffort"] = reasoningEffort.ToWire();
        }

        if (PromptCacheOptions is { } promptCacheOptions)
        {
            var cache = new JsonObject();
            if (promptCacheOptions.Mode is { } mode)
            {
                cache["mode"] = mode.ToWire();
            }

            if (promptCacheOptions.Ttl is { } ttl)
            {
                cache["ttl"] = ttl.ToWire();
            }

            json["promptCacheOptions"] = cache;
        }

        if (PreserveThinking is { } preserveThinking)
        {
            json["preserveThinking"] = preserveThinking;
        }

        if (ParallelToolCalls is { } parallelToolCalls)
        {
            json["parallelToolCalls"] = parallelToolCalls;
        }

        return new Dictionary<string, JsonElement>
        {
            [AlibabaProvider.ProviderId] = JsonStrings.SerializeToElement(json),
        };
    }
}

/// <summary>A cache breakpoint. Maps to <c>AlibabaCacheControl</c> of <c>alibaba-chat-prompt.ts</c>.</summary>
public sealed class AlibabaCacheControl
{
    /// <summary>The cache type. Defaults to <c>ephemeral</c>.</summary>
    public string Type { get; set; } = "ephemeral";

    /// <summary>The cache lifetime, such as <c>5m</c> or <c>1h</c>. The Alibaba API validates it.</summary>
    public string? Ttl { get; set; }
}

/// <summary>
/// Alibaba provider options of a message or a content part: a cache breakpoint. Assign it to the
/// <c>ProviderOptions</c> of the message or part as it is. A .NET-only type that types the <c>cacheControl</c> entry that
/// upstream reads from <c>providerOptions.alibaba</c> of a message (<c>get-cache-control.ts</c>).
/// </summary>
public sealed class AlibabaCacheControlOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The cache breakpoint of the message or part. Alibaba allows at most 4 breakpoints per request.</summary>
    public AlibabaCacheControl? CacheControl { get; set; }

    /// <summary>Returns the options under <c>alibaba</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (CacheControl is { } cacheControl)
        {
            var node = new JsonObject { ["type"] = cacheControl.Type };
            if (cacheControl.Ttl is not null)
            {
                node["ttl"] = cacheControl.Ttl;
            }

            json["cacheControl"] = node;
        }

        return new Dictionary<string, JsonElement>
        {
            [AlibabaProvider.ProviderId] = JsonStrings.SerializeToElement(json),
        };
    }
}
