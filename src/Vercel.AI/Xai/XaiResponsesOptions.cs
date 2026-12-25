// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Xai;

/// <summary>How hard a reasoning model thinks before it responds.</summary>
public enum XaiResponsesReasoningEffort
{
    /// <summary><c>none</c>.</summary>
    None,

    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>xhigh</c>.</summary>
    Xhigh,
}

/// <summary>Requested reasoning summary level.</summary>
public enum XaiReasoningSummary
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>concise</c>.</summary>
    Concise,

    /// <summary><c>detailed</c>.</summary>
    Detailed,
}

/// <summary>Service tier of an xAI request.</summary>
public enum XaiResponsesServiceTier
{
    /// <summary><c>default</c>.</summary>
    Default,

    /// <summary><c>priority</c>.</summary>
    Priority,
}

/// <summary>Additional output data of an xAI response.</summary>
public enum XaiResponsesInclude
{
    /// <summary><c>file_search_call.results</c>.</summary>
    FileSearchCallResults,

    /// <summary><c>web_search_call.action.sources</c>.</summary>
    WebSearchCallActionSources,

    /// <summary><c>code_interpreter_call.outputs</c>.</summary>
    CodeInterpreterCallOutputs,

    /// <summary><c>reasoning.encrypted_content</c>.</summary>
    ReasoningEncryptedContent,

    /// <summary><c>no_inline_citations</c>.</summary>
    NoInlineCitations,
}

/// <summary>
/// xAI Responses options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>XaiLanguageModelResponsesOptions</c> and
/// the <c>xaiLanguageModelResponsesOptions</c> schema.
/// </summary>
public sealed class XaiLanguageModelResponsesOptions : SharedProviderOptions
{
    private static readonly string[] ReasoningEfforts =
    {
        "none",
        "low",
        "medium",
        "high",
        "xhigh",
    };
    private static readonly string[] ReasoningSummaries = { "auto", "concise", "detailed" };
    private static readonly string[] ServiceTiers = { "default", "priority" };
    private static readonly string[] IncludeValues =
    {
        "file_search_call.results",
        "web_search_call.action.sources",
        "code_interpreter_call.outputs",
        "reasoning.encrypted_content",
        "no_inline_citations",
    };

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(XaiProvider.ProviderId, ToJson());

    /// <summary>How hard a reasoning model thinks.</summary>
    public XaiResponsesReasoningEffort? ReasoningEffort { get; set; }

    /// <summary>Deprecated: xAI ignores it and always returns a detailed reasoning summary.</summary>
    public XaiReasoningSummary? ReasoningSummary { get; set; }

    /// <summary>Whether to return log probabilities.</summary>
    public bool? Logprobs { get; set; }

    /// <summary>Number of top log probabilities, 0 to 8.</summary>
    public int? TopLogprobs { get; set; }

    /// <summary>Min-p sampling threshold between 0 and 1.</summary>
    public double? MinP { get; set; }

    /// <summary>Maximum number of agentic tool-calling turns.</summary>
    public int? MaxTurns { get; set; }

    /// <summary>Whether the model may call tools in parallel.</summary>
    public bool? ParallelToolCalls { get; set; }

    /// <summary>Cache key that routes requests with shared prompt prefixes.</summary>
    public string? PromptCacheKey { get; set; }

    /// <summary>Stable identifier of the end user, used to attribute policy violations.</summary>
    public string? SafetyIdentifier { get; set; }

    /// <summary>Service tier.</summary>
    public XaiResponsesServiceTier? ServiceTier { get; set; }

    /// <summary>Whether to store the input and the response. Must be false for Zero Data Retention teams.</summary>
    public bool? Store { get; set; }

    /// <summary>ID of the previous response.</summary>
    public string? PreviousResponseId { get; set; }

    /// <summary>Identifier of the end user, used for abuse monitoring.</summary>
    public string? User { get; set; }

    /// <summary>Additional output data to include.</summary>
    public IReadOnlyList<XaiResponsesInclude>? Include { get; set; }

    private JsonObject ToJson()
    {
        var json = new JsonObject();
        if (ReasoningEffort is { } reasoningEffortValue)
        {
            json["reasoningEffort"] = ProviderOptionsJson.Lower(reasoningEffortValue);
        }

        if (ReasoningSummary is { } reasoningSummaryValue)
        {
            json["reasoningSummary"] = ProviderOptionsJson.Lower(reasoningSummaryValue);
        }

        if (Logprobs is { } logprobsValue)
        {
            json["logprobs"] = logprobsValue;
        }

        if (TopLogprobs is { } topLogprobsValue)
        {
            json["topLogprobs"] = topLogprobsValue;
        }

        if (MinP is { } minPValue)
        {
            json["minP"] = minPValue;
        }

        if (MaxTurns is { } maxTurnsValue)
        {
            json["maxTurns"] = maxTurnsValue;
        }

        if (ParallelToolCalls is { } parallelToolCallsValue)
        {
            json["parallelToolCalls"] = parallelToolCallsValue;
        }

        if (PromptCacheKey is { } promptCacheKeyValue)
        {
            json["promptCacheKey"] = promptCacheKeyValue;
        }

        if (SafetyIdentifier is { } safetyIdentifierValue)
        {
            json["safetyIdentifier"] = safetyIdentifierValue;
        }

        if (ServiceTier is { } serviceTierValue)
        {
            json["serviceTier"] = ProviderOptionsJson.Lower(serviceTierValue);
        }

        if (Store is { } storeValue)
        {
            json["store"] = storeValue;
        }

        if (PreviousResponseId is { } previousResponseIdValue)
        {
            json["previousResponseId"] = previousResponseIdValue;
        }

        if (User is { } userValue)
        {
            json["user"] = userValue;
        }

        if (Include is { } includeValue)
        {
            json["include"] = ProviderOptionsJson.Strings(includeValue.Select(IncludeValue));
        }

        return json;
    }

    /// <summary>Reads and validates the options under <paramref name="providerOptions"/>["xai"].</summary>
    /// <exception cref="InvalidArgumentError">An option has the wrong type or value.</exception>
    internal static XaiLanguageModelResponsesOptions Parse(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var options = new XaiLanguageModelResponsesOptions();
        if (
            providerOptions == null
            || !providerOptions.TryGetValue(XaiProvider.ProviderId, out var source)
            || source.ValueKind == JsonValueKind.Null
        )
        {
            return options;
        }

        if (source.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("xai", "expected an object.");
        }

        foreach (var property in source.EnumerateObject())
        {
            var value = property.Value;
            if (value.ValueKind == JsonValueKind.Null)
            {
                continue;
            }

            switch (property.Name)
            {
                case "reasoningEffort":
                    options.ReasoningEffort = Member<XaiResponsesReasoningEffort>(
                        property,
                        ReasoningEfforts
                    );
                    break;
                case "reasoningSummary":
                    // xAI ignores the requested summary level, so the model does not send it.
                    options.ReasoningSummary = Member<XaiReasoningSummary>(
                        property,
                        ReasoningSummaries
                    );
                    break;
                case "logprobs":
                    options.Logprobs = Bool(property);
                    break;
                case "topLogprobs":
                    options.TopLogprobs = Int(property, 0, 8);
                    break;
                case "minP":
                    options.MinP = Number(property, 0, 1);
                    break;
                case "maxTurns":
                    options.MaxTurns = Int(property, int.MinValue, int.MaxValue);
                    break;
                case "parallelToolCalls":
                    options.ParallelToolCalls = Bool(property);
                    break;
                case "promptCacheKey":
                    options.PromptCacheKey = Text(property);
                    break;
                case "safetyIdentifier":
                    options.SafetyIdentifier = Text(property);
                    break;
                case "serviceTier":
                    options.ServiceTier = Member<XaiResponsesServiceTier>(property, ServiceTiers);
                    break;
                case "store":
                    options.Store = Bool(property);
                    break;
                case "previousResponseId":
                    options.PreviousResponseId = Text(property);
                    break;
                case "user":
                    options.User = Text(property);
                    break;
                case "include":
                    options.Include = IncludeList(property);
                    break;
            }
        }

        return options;
    }

    internal static string IncludeValue(XaiResponsesInclude value) => IncludeValues[(int)value];

    private static string Text(JsonProperty property)
    {
        if (property.Value.ValueKind != JsonValueKind.String)
        {
            throw Invalid(property.Name, "expected a string.");
        }

        return property.Value.GetStringValue()!;
    }

    private static string OneOf(JsonProperty property, string[] allowed)
    {
        var value = Text(property);
        if (Array.IndexOf(allowed, value) < 0)
        {
            throw Invalid(property.Name, "expected one of " + string.Join(", ", allowed) + ".");
        }

        return value;
    }

    // The allowed values are listed in the order of the enum members.
    private static T Member<T>(JsonProperty property, string[] allowed)
        where T : struct, Enum
    {
        var value = OneOf(property, allowed);
        return (T)Enum.ToObject(typeof(T), Array.IndexOf(allowed, value));
    }

    private static bool Bool(JsonProperty property)
    {
        if (
            property.Value.ValueKind != JsonValueKind.True
            && property.Value.ValueKind != JsonValueKind.False
        )
        {
            throw Invalid(property.Name, "expected a boolean.");
        }

        return property.Value.GetBoolean();
    }

    private static int Int(JsonProperty property, int minimum, int maximum)
    {
        if (
            property.Value.ValueKind != JsonValueKind.Number
            || !property.Value.TryGetInt32(out var number)
            || number < minimum
            || number > maximum
        )
        {
            throw Invalid(property.Name, "expected an integer" + Range(minimum, maximum) + ".");
        }

        return number;
    }

    private static double Number(JsonProperty property, double minimum, double maximum)
    {
        if (
            property.Value.ValueKind != JsonValueKind.Number
            || !property.Value.TryGetDouble(out var number)
            || number < minimum
            || number > maximum
        )
        {
            throw Invalid(
                property.Name,
                "expected a number between "
                    + minimum.ToString(CultureInfo.InvariantCulture)
                    + " and "
                    + maximum.ToString(CultureInfo.InvariantCulture)
                    + "."
            );
        }

        return number;
    }

    private static List<XaiResponsesInclude> IncludeList(JsonProperty property)
    {
        if (property.Value.ValueKind != JsonValueKind.Array)
        {
            throw Invalid(property.Name, "expected an array.");
        }

        var values = new List<XaiResponsesInclude>();
        foreach (var item in property.Value.EnumerateArray())
        {
            if (
                item.ValueKind != JsonValueKind.String
                || Array.IndexOf(IncludeValues, item.GetStringValue()) < 0
            )
            {
                throw Invalid(
                    property.Name,
                    "expected values from " + string.Join(", ", IncludeValues) + "."
                );
            }

            values.Add((XaiResponsesInclude)Array.IndexOf(IncludeValues, item.GetStringValue()));
        }

        return values;
    }

    private static string Range(int minimum, int maximum)
    {
        return minimum == int.MinValue && maximum == int.MaxValue
            ? string.Empty
            : " between "
                + minimum.ToString(CultureInfo.InvariantCulture)
                + " and "
                + maximum.ToString(CultureInfo.InvariantCulture);
    }

    private static InvalidArgumentError Invalid(string name, string message)
    {
        return new InvalidArgumentError("providerOptions.xai." + name, null, message);
    }
}
