// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Moonshot;

/// <summary>
/// Moonshot AI options of a user message. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>MoonshotAIMessageProviderOptions</c> in <c>moonshotai-chat-options.ts</c>.
/// </summary>
public class MoonshotAIMessageProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(MoonshotProvider.ProviderId, ToJson());

    /// <summary>The name of the participant represented by the message.</summary>
    public string? Name { get; set; }

    private protected virtual JsonObject ToJson()
    {
        var json = new JsonObject();
        ProviderOptionsJson.Set(json, "name", Name);
        return json;
    }
}

/// <summary>
/// Moonshot AI options of an assistant message. Maps to <c>MoonshotAIAssistantMessageProviderOptions</c>.
/// </summary>
public sealed class MoonshotAIAssistantMessageProviderOptions : MoonshotAIMessageProviderOptions
{
    /// <summary>
    /// Whether the message is a partial response that Moonshot continues. Only <c>true</c> is sent. Only the final
    /// assistant message accepts it.
    /// </summary>
    public bool? Partial { get; set; }

    private protected override JsonObject ToJson()
    {
        var json = base.ToJson();
        if (Partial == true)
        {
            json["partial"] = true;
        }

        return json;
    }
}

/// <summary>
/// Moonshot AI options of a system message. Maps to <c>MoonshotAISystemMessageProviderOptions</c>.
/// </summary>
public sealed class MoonshotAISystemMessageProviderOptions : MoonshotAIMessageProviderOptions
{
    /// <summary>Function tools to load at this point in a Kimi K3 conversation.</summary>
    public IReadOnlyList<LanguageModelTool>? Tools { get; set; }

    private protected override JsonObject ToJson()
    {
        var json = base.ToJson();
        if (Tools is { } tools)
        {
            json["tools"] = ProviderOptionsJson.Array(tools, ToolJson);
        }

        return json;
    }

    private static JsonNode ToolJson(LanguageModelTool tool)
    {
        var json = new JsonObject { ["type"] = "function", ["name"] = tool.Name };
        ProviderOptionsJson.Set(json, "description", tool.Description);
        json["inputSchema"] = tool.InputSchema.ToNode();
        ProviderOptionsJson.Set(json, "strict", tool.Strict);
        return json;
    }
}

/// <summary>
/// The parsed message options of any role. Maps to <c>moonshotaiAllMessageProviderOptions</c>.
/// </summary>
internal sealed class MoonshotAIAllMessageProviderOptions
{
    public string? Name { get; init; }

    public bool? Partial { get; init; }

    public IReadOnlyList<LanguageModelTool>? Tools { get; init; }
}

/// <summary>Reasoning effort of Kimi K3.</summary>
public enum MoonshotAIReasoningEffort
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>max</c>.</summary>
    Max,
}

/// <summary>Whether thinking is enabled.</summary>
public enum MoonshotAIThinkingType
{
    /// <summary><c>enabled</c>.</summary>
    Enabled,

    /// <summary><c>disabled</c>.</summary>
    Disabled,
}

/// <summary>Preserved reasoning behavior in multi-turn conversations.</summary>
public enum MoonshotAIReasoningHistory
{
    /// <summary><c>disabled</c>.</summary>
    Disabled,

    /// <summary><c>interleaved</c>.</summary>
    Interleaved,

    /// <summary><c>preserved</c>.</summary>
    Preserved,
}

/// <summary>Context cache mode.</summary>
public enum MoonshotAIPromptCacheMode
{
    /// <summary><c>implicit</c>.</summary>
    Implicit,
}

/// <summary>Cache write tier of Moonshot context caching.</summary>
public enum MoonshotAIPromptCacheTtl
{
    /// <summary><c>5m</c>.</summary>
    FiveMinutes,

    /// <summary><c>1h</c>.</summary>
    OneHour,
}

/// <summary>
/// Static predicted content. Sent as <c>{ type: "content", content }</c>. Set <see cref="Content"/> or
/// <see cref="ContentParts"/>.
/// </summary>
public sealed class MoonshotAIPredictionOptions
{
    /// <summary>The predicted content as one string.</summary>
    public string? Content { get; set; }

    /// <summary>The predicted content as text parts. Used when <see cref="Content"/> is not set.</summary>
    public IReadOnlyList<string>? ContentParts { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "content" };
        if (Content is not null)
        {
            json["content"] = Content;
        }
        else if (ContentParts is { } parts)
        {
            json["content"] = ProviderOptionsJson.Array(parts, text => new JsonObject
            {
                ["type"] = "text",
                ["text"] = text,
            });
        }

        return json;
    }
}

/// <summary>Thinking configuration of Kimi K2.x models.</summary>
public sealed class MoonshotAIThinkingOptions
{
    /// <summary>Whether thinking is enabled.</summary>
    public MoonshotAIThinkingType? Type { get; set; }

    /// <summary>Deprecated thinking budget, at least 1024. Accepted, then omitted with a warning.</summary>
    public int? BudgetTokens { get; set; }
}

/// <summary>Context caching options of Kimi K3 models.</summary>
public sealed class MoonshotAIPromptCacheOptions
{
    /// <summary>The cache mode.</summary>
    public MoonshotAIPromptCacheMode? Mode { get; set; }

    /// <summary>The cache write tier.</summary>
    public MoonshotAIPromptCacheTtl? Ttl { get; set; }
}

/// <summary>
/// Moonshot AI language model options. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>MoonshotAILanguageModelOptions</c> and the <c>moonshotaiLanguageModelOptions</c> schema in
/// <c>moonshotai-chat-options.ts</c>.
/// </summary>
public sealed class MoonshotAILanguageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(MoonshotProvider.ProviderId, ToJson());

    /// <summary>Whether to use strict JSON schema validation for structured outputs.</summary>
    public bool? StrictJsonSchema { get; set; }

    /// <summary>Whether to return log probabilities for generated tokens.</summary>
    public bool? Logprobs { get; set; }

    /// <summary>Number of most likely tokens to return at each position, 0 to 20.</summary>
    public int? TopLogprobs { get; set; }

    /// <summary>Reasoning effort for Kimi K3.</summary>
    public MoonshotAIReasoningEffort? ReasoningEffort { get; set; }

    /// <summary>Static predicted content.</summary>
    public MoonshotAIPredictionOptions? Prediction { get; set; }

    /// <summary>Thinking configuration for Kimi K2.x models.</summary>
    public MoonshotAIThinkingOptions? Thinking { get; set; }

    /// <summary>Preserved reasoning behavior.</summary>
    public MoonshotAIReasoningHistory? ReasoningHistory { get; set; }

    /// <summary>Key used to cache responses for similar requests.</summary>
    public string? PromptCacheKey { get; set; }

    /// <summary>Context caching options for Kimi K3 models.</summary>
    public MoonshotAIPromptCacheOptions? PromptCacheOptions { get; set; }

    /// <summary>A stable identifier used to detect users violating usage policies.</summary>
    public string? SafetyIdentifier { get; set; }

    private JsonObject ToJson()
    {
        var json = new JsonObject();
        if (StrictJsonSchema is { } strictJsonSchemaValue)
        {
            json["strictJsonSchema"] = strictJsonSchemaValue;
        }

        if (Logprobs is { } logprobsValue)
        {
            json["logprobs"] = logprobsValue;
        }

        if (TopLogprobs is { } topLogprobsValue)
        {
            json["topLogprobs"] = topLogprobsValue;
        }

        if (ReasoningEffort is { } reasoningEffortValue)
        {
            json["reasoningEffort"] = ProviderOptionsJson.Lower(reasoningEffortValue);
        }

        if (Prediction is { } predictionValue)
        {
            json["prediction"] = predictionValue.ToJson();
        }

        if (Thinking is { } thinking)
        {
            var thinkingJson = new JsonObject();
            if (thinking.Type is { } type)
            {
                thinkingJson["type"] = ProviderOptionsJson.Lower(type);
            }

            ProviderOptionsJson.Set(thinkingJson, "budgetTokens", thinking.BudgetTokens);
            json["thinking"] = thinkingJson;
        }

        if (ReasoningHistory is { } reasoningHistoryValue)
        {
            json["reasoningHistory"] = ProviderOptionsJson.Lower(reasoningHistoryValue);
        }

        if (PromptCacheKey is { } promptCacheKeyValue)
        {
            json["promptCacheKey"] = promptCacheKeyValue;
        }

        if (PromptCacheOptions is { } cache)
        {
            var cacheJson = new JsonObject();
            if (cache.Mode is { } mode)
            {
                cacheJson["mode"] = ProviderOptionsJson.Lower(mode);
            }

            if (cache.Ttl is { } ttl)
            {
                cacheJson["ttl"] = ttl == MoonshotAIPromptCacheTtl.OneHour ? "1h" : "5m";
            }

            json["promptCacheOptions"] = cacheJson;
        }

        if (SafetyIdentifier is { } safetyIdentifierValue)
        {
            json["safetyIdentifier"] = safetyIdentifierValue;
        }

        return json;
    }
}

/// <summary>Moonshot AI chat options. Maps to <c>moonshotai-chat-options.ts</c>.</summary>
internal static class MoonshotChatOptions
{
    /// <summary>
    /// Parses and validates <paramref name="providerOptions"/> under <paramref name="providerOptionsName"/> with the
    /// <c>moonshotaiLanguageModelOptions</c> schema. Unknown properties are dropped. Maps to <c>parseProviderOptions</c>.
    /// </summary>
    /// <exception cref="InvalidArgumentException">The options do not match the schema.</exception>
    public static MoonshotAILanguageModelOptions? ParseLanguageModelOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string providerOptionsName
    )
    {
        if (
            providerOptions == null
            || !providerOptions.TryGetValue(providerOptionsName, out var bag)
            || bag.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        )
        {
            return null;
        }

        var invalid = new InvalidArgumentException(
            "providerOptions",
            bag.GetRawText(),
            $"invalid {providerOptionsName} provider options"
        );
        if (bag.ValueKind != JsonValueKind.Object)
        {
            throw invalid;
        }

        bool? strictJsonSchema = null;
        bool? logprobs = null;
        int? topLogprobs = null;
        MoonshotAIReasoningEffort? reasoningEffort = null;
        MoonshotAIPredictionOptions? prediction = null;
        MoonshotAIThinkingOptions? thinking = null;
        MoonshotAIReasoningHistory? reasoningHistory = null;
        string? promptCacheKey = null;
        MoonshotAIPromptCacheOptions? promptCacheOptions = null;
        string? safetyIdentifier = null;
        foreach (var property in bag.EnumerateObject())
        {
            var value = property.Value;
            switch (property.Name)
            {
                case "strictJsonSchema":
                    strictJsonSchema = AsBool(value, invalid);
                    break;
                case "logprobs":
                    logprobs = AsBool(value, invalid);
                    break;
                case "topLogprobs":
                    topLogprobs = AsInt(value, 0, 20, invalid);
                    break;
                case "reasoningEffort":
                    reasoningEffort = AsMember<MoonshotAIReasoningEffort>(
                        value,
                        invalid,
                        "low",
                        "high",
                        "max"
                    );
                    break;
                case "prediction":
                    prediction = ParsePrediction(value, invalid);
                    break;
                case "thinking":
                    thinking = ParseThinking(value, invalid);
                    break;
                case "reasoningHistory":
                    reasoningHistory = AsMember<MoonshotAIReasoningHistory>(
                        value,
                        invalid,
                        "disabled",
                        "interleaved",
                        "preserved"
                    );
                    break;
                case "promptCacheKey":
                    promptCacheKey = AsString(value, invalid);
                    break;
                case "promptCacheOptions":
                    promptCacheOptions = ParsePromptCacheOptions(value, invalid);
                    break;
                case "safetyIdentifier":
                    safetyIdentifier = AsString(value, invalid);
                    break;
            }
        }

        return new MoonshotAILanguageModelOptions
        {
            StrictJsonSchema = strictJsonSchema,
            Logprobs = logprobs,
            TopLogprobs = topLogprobs,
            ReasoningEffort = reasoningEffort,
            Prediction = prediction,
            Thinking = thinking,
            ReasoningHistory = reasoningHistory,
            PromptCacheKey = promptCacheKey,
            PromptCacheOptions = promptCacheOptions,
            SafetyIdentifier = safetyIdentifier,
        };
    }

    private static bool AsBool(JsonElement value, InvalidArgumentException invalid)
    {
        return value.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => throw invalid,
        };
    }

    private static string AsString(JsonElement value, InvalidArgumentException invalid)
    {
        return value.ValueKind == JsonValueKind.String ? value.GetStringValue()! : throw invalid;
    }

    // The allowed values are listed in the order of the enum members.
    private static T AsMember<T>(
        JsonElement value,
        InvalidArgumentException invalid,
        params string[] allowed
    )
        where T : struct, Enum
    {
        var index = Array.IndexOf(allowed, AsString(value, invalid));
        return index >= 0 ? (T)Enum.ToObject(typeof(T), index) : throw invalid;
    }

    private static int AsInt(JsonElement value, int min, int max, InvalidArgumentException invalid)
    {
        if (
            value.ValueKind != JsonValueKind.Number
            || !value.TryGetDouble(out var number)
            || number != Math.Floor(number)
            || number < min
            || number > max
        )
        {
            throw invalid;
        }

        return (int)number;
    }

    private static MoonshotAIPredictionOptions ParsePrediction(
        JsonElement value,
        InvalidArgumentException invalid
    )
    {
        if (
            value.ValueKind != JsonValueKind.Object
            || !value.TryGetProperty("type", out var type)
            || type.ValueKind != JsonValueKind.String
            || type.GetStringValue() != "content"
            || !value.TryGetProperty("content", out var content)
        )
        {
            throw invalid;
        }

        if (content.ValueKind == JsonValueKind.String)
        {
            return new MoonshotAIPredictionOptions { Content = content.GetStringValue() };
        }
        if (content.ValueKind == JsonValueKind.Array)
        {
            var parts = new List<string>();
            foreach (var part in content.EnumerateArray())
            {
                if (
                    part.ValueKind != JsonValueKind.Object
                    || !part.TryGetProperty("type", out var partType)
                    || partType.ValueKind != JsonValueKind.String
                    || partType.GetStringValue() != "text"
                    || !part.TryGetProperty("text", out var text)
                    || text.ValueKind != JsonValueKind.String
                )
                {
                    throw invalid;
                }

                parts.Add(text.GetStringValue()!);
            }

            return new MoonshotAIPredictionOptions { ContentParts = parts };
        }

        throw invalid;
    }

    private static MoonshotAIThinkingOptions ParseThinking(
        JsonElement value,
        InvalidArgumentException invalid
    )
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            throw invalid;
        }

        MoonshotAIThinkingType? type = null;
        int? budgetTokens = null;
        foreach (var property in value.EnumerateObject())
        {
            switch (property.Name)
            {
                case "type":
                    type = AsMember<MoonshotAIThinkingType>(
                        property.Value,
                        invalid,
                        "enabled",
                        "disabled"
                    );
                    break;
                case "budgetTokens":
                    budgetTokens = AsInt(property.Value, 1024, int.MaxValue, invalid);
                    break;
            }
        }

        return new MoonshotAIThinkingOptions { Type = type, BudgetTokens = budgetTokens };
    }

    private static MoonshotAIPromptCacheOptions ParsePromptCacheOptions(
        JsonElement value,
        InvalidArgumentException invalid
    )
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            throw invalid;
        }

        MoonshotAIPromptCacheMode? mode = null;
        MoonshotAIPromptCacheTtl? ttl = null;
        foreach (var property in value.EnumerateObject())
        {
            switch (property.Name)
            {
                case "mode":
                    mode = AsMember<MoonshotAIPromptCacheMode>(property.Value, invalid, "implicit");
                    break;
                case "ttl":
                    ttl = AsMember<MoonshotAIPromptCacheTtl>(property.Value, invalid, "5m", "1h");
                    break;
            }
        }

        return new MoonshotAIPromptCacheOptions { Mode = mode, Ttl = ttl };
    }

    /// <summary>
    /// Parses and validates <paramref name="providerOptions"/> under <paramref name="providerOptionsName"/> with the
    /// <c>moonshotaiAllMessageProviderOptions</c> schema. Maps to <c>parseProviderOptions</c>.
    /// </summary>
    /// <exception cref="InvalidArgumentException">The options do not match the schema.</exception>
    public static MoonshotAIAllMessageProviderOptions? ParseMessageProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string providerOptionsName
    )
    {
        if (
            providerOptions == null
            || !providerOptions.TryGetValue(providerOptionsName, out var bag)
            || bag.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        )
        {
            return null;
        }

        var invalid = new InvalidArgumentException(
            "providerOptions",
            bag.GetRawText(),
            $"invalid {providerOptionsName} provider options"
        );
        if (bag.ValueKind != JsonValueKind.Object)
        {
            throw invalid;
        }

        string? name = null;
        bool? partial = null;
        List<LanguageModelTool>? tools = null;
        foreach (var property in bag.EnumerateObject())
        {
            switch (property.Name)
            {
                case "name":
                    name =
                        property.Value.ValueKind == JsonValueKind.String
                            ? property.Value.GetStringValue()
                            : throw invalid;
                    break;
                case "partial":
                    partial = property.Value.ValueKind == JsonValueKind.True ? true : throw invalid;
                    break;
                case "tools":
                    tools = ParseTools(property.Value, invalid);
                    break;
            }
        }

        return new MoonshotAIAllMessageProviderOptions
        {
            Name = name,
            Partial = partial,
            Tools = tools,
        };
    }

    /// <summary>Maps to <c>moonshotaiDynamicToolSchema</c>.</summary>
    private static List<LanguageModelTool> ParseTools(
        JsonElement value,
        InvalidArgumentException invalid
    )
    {
        if (value.ValueKind != JsonValueKind.Array)
        {
            throw invalid;
        }

        var tools = new List<LanguageModelTool>();
        foreach (var tool in value.EnumerateArray())
        {
            if (
                tool.ValueKind != JsonValueKind.Object
                || !tool.TryGetProperty("type", out var type)
                || type.ValueKind != JsonValueKind.String
                || type.GetStringValue() != "function"
                || !tool.TryGetProperty("name", out var name)
                || name.ValueKind != JsonValueKind.String
                || !tool.TryGetProperty("inputSchema", out var inputSchema)
                || inputSchema.ValueKind != JsonValueKind.Object
            )
            {
                throw invalid;
            }

            string? description = null;
            if (tool.TryGetProperty("description", out var descriptionElement))
            {
                description =
                    descriptionElement.ValueKind == JsonValueKind.String
                        ? descriptionElement.GetStringValue()
                        : throw invalid;
            }

            bool? strict = null;
            if (tool.TryGetProperty("strict", out var strictElement))
            {
                strict = strictElement.ValueKind switch
                {
                    JsonValueKind.True => true,
                    JsonValueKind.False => false,
                    _ => throw invalid,
                };
            }

            tools.Add(
                new LanguageModelTool(
                    name.GetStringValue()!,
                    description,
                    inputSchema.Clone(),
                    strict
                )
            );
        }

        return tools;
    }
}
