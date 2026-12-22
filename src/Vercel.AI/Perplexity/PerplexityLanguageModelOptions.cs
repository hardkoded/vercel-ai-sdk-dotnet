// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Perplexity;

/// <summary>A native Agent API tool. Maps to <c>nativeToolSchema</c>.</summary>
public abstract class PerplexityNativeTool
{
    /// <summary>Other keys, sent as they are. A typed property wins over a key of the same name.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    private protected PerplexityNativeTool() { }

    internal abstract JsonObject ToJson();
}

/// <summary>Search recency filter of the Perplexity web search tool.</summary>
public enum PerplexitySearchRecency
{
    /// <summary><c>hour</c>.</summary>
    Hour,

    /// <summary><c>day</c>.</summary>
    Day,

    /// <summary><c>week</c>.</summary>
    Week,

    /// <summary><c>month</c>.</summary>
    Month,

    /// <summary><c>year</c>.</summary>
    Year,
}

/// <summary>Amount of search context.</summary>
public enum PerplexitySearchContextSize
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,
}

/// <summary>Filters of the Perplexity web search tool.</summary>
public sealed class PerplexityWebSearchFilters
{
    /// <summary>Other keys, sent as they are. A typed property wins over a key of the same name.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Domains to include or exclude. Maps to <c>search_domain_filter</c>.</summary>
    public IReadOnlyList<string>? SearchDomainFilter { get; set; }

    /// <summary>Recency of the results. Maps to <c>search_recency_filter</c>.</summary>
    public PerplexitySearchRecency? SearchRecencyFilter { get; set; }

    /// <summary>Maps to <c>search_after_date_filter</c>.</summary>
    public string? SearchAfterDateFilter { get; set; }

    /// <summary>Maps to <c>search_before_date_filter</c>.</summary>
    public string? SearchBeforeDateFilter { get; set; }

    /// <summary>Maps to <c>last_updated_after_filter</c>.</summary>
    public string? LastUpdatedAfterFilter { get; set; }

    /// <summary>Maps to <c>last_updated_before_filter</c>.</summary>
    public string? LastUpdatedBeforeFilter { get; set; }

    internal JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        if (SearchDomainFilter is { } domains)
        {
            json["search_domain_filter"] = ProviderOptionsJson.Strings(domains);
        }

        if (SearchRecencyFilter is { } recency)
        {
            json["search_recency_filter"] = ProviderOptionsJson.Lower(recency);
        }

        ProviderOptionsJson.Set(json, "search_after_date_filter", SearchAfterDateFilter);
        ProviderOptionsJson.Set(json, "search_before_date_filter", SearchBeforeDateFilter);
        ProviderOptionsJson.Set(json, "last_updated_after_filter", LastUpdatedAfterFilter);
        ProviderOptionsJson.Set(json, "last_updated_before_filter", LastUpdatedBeforeFilter);
        return json;
    }
}

/// <summary>Approximate location of the user of the Perplexity web search tool.</summary>
public sealed class PerplexityUserLocation
{
    /// <summary>Other keys, sent as they are. A typed property wins over a key of the same name.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Latitude.</summary>
    public double? Latitude { get; set; }

    /// <summary>Longitude.</summary>
    public double? Longitude { get; set; }

    /// <summary>Country.</summary>
    public string? Country { get; set; }

    /// <summary>City.</summary>
    public string? City { get; set; }

    /// <summary>Region.</summary>
    public string? Region { get; set; }

    internal JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        ProviderOptionsJson.Set(json, "latitude", Latitude);
        ProviderOptionsJson.Set(json, "longitude", Longitude);
        ProviderOptionsJson.Set(json, "country", Country);
        ProviderOptionsJson.Set(json, "city", City);
        ProviderOptionsJson.Set(json, "region", Region);
        return json;
    }
}

/// <summary>The <c>web_search</c> native tool.</summary>
public sealed class PerplexityWebSearchTool : PerplexityNativeTool
{
    /// <summary>Search filters.</summary>
    public PerplexityWebSearchFilters? Filters { get; set; }

    /// <summary>Maps to <c>max_results</c>.</summary>
    public int? MaxResults { get; set; }

    /// <summary>Maps to <c>max_tokens</c>.</summary>
    public double? MaxTokens { get; set; }

    /// <summary>Maps to <c>max_tokens_per_page</c>.</summary>
    public double? MaxTokensPerPage { get; set; }

    /// <summary>Maps to <c>search_context_size</c>.</summary>
    public PerplexitySearchContextSize? SearchContextSize { get; set; }

    /// <summary>Maps to <c>user_location</c>.</summary>
    public PerplexityUserLocation? UserLocation { get; set; }

    internal override JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        json["type"] = "web_search";
        ProviderOptionsJson.Set(json, "filters", Filters?.ToJson());
        ProviderOptionsJson.Set(json, "max_results", MaxResults);
        if (MaxTokens is { } maxTokens)
        {
            json["max_tokens"] = ProviderOptionsJson.Number(maxTokens);
        }

        if (MaxTokensPerPage is { } perPage)
        {
            json["max_tokens_per_page"] = ProviderOptionsJson.Number(perPage);
        }

        if (SearchContextSize is { } size)
        {
            json["search_context_size"] = ProviderOptionsJson.Lower(size);
        }

        ProviderOptionsJson.Set(json, "user_location", UserLocation?.ToJson());
        return json;
    }
}

/// <summary>The <c>fetch_url</c> native tool.</summary>
public sealed class PerplexityFetchUrlTool : PerplexityNativeTool
{
    /// <summary>Maps to <c>max_urls</c>.</summary>
    public double? MaxUrls { get; set; }

    internal override JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        json["type"] = "fetch_url";
        if (MaxUrls is { } maxUrls)
        {
            json["max_urls"] = ProviderOptionsJson.Number(maxUrls);
        }

        return json;
    }
}

/// <summary>The <c>people_search</c> native tool.</summary>
public sealed class PerplexityPeopleSearchTool : PerplexityNativeTool
{
    internal override JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        json["type"] = "people_search";
        return json;
    }
}

/// <summary>The <c>finance_search</c> native tool.</summary>
public sealed class PerplexityFinanceSearchTool : PerplexityNativeTool
{
    internal override JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        json["type"] = "finance_search";
        return json;
    }
}

/// <summary>The <c>sandbox</c> native tool.</summary>
public sealed class PerplexitySandboxTool : PerplexityNativeTool
{
    internal override JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        json["type"] = "sandbox";
        return json;
    }
}

/// <summary>The <c>mcp</c> native tool.</summary>
public sealed class PerplexityMcpTool : PerplexityNativeTool
{
    /// <summary>Maps to <c>server_label</c>.</summary>
    public string ServerLabel { get; set; } = string.Empty;

    /// <summary>Maps to <c>server_url</c>.</summary>
    public string ServerUrl { get; set; } = string.Empty;

    /// <summary>Maps to <c>allowed_tools</c>.</summary>
    public IReadOnlyList<string>? AllowedTools { get; set; }

    /// <summary>Authorization of the server.</summary>
    public string? Authorization { get; set; }

    /// <summary>Maps to <c>defer_loading</c>.</summary>
    public bool? DeferLoading { get; set; }

    /// <summary>Headers sent to the server.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; set; }

    internal override JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        json["type"] = "mcp";
        json["server_label"] = ServerLabel;
        json["server_url"] = ServerUrl;
        if (AllowedTools is { } allowedToolsValue)
        {
            json["allowed_tools"] = ProviderOptionsJson.Strings(allowedToolsValue);
        }

        ProviderOptionsJson.Set(json, "authorization", Authorization);
        ProviderOptionsJson.Set(json, "defer_loading", DeferLoading);
        if (Headers is { } headers)
        {
            json["headers"] = ProviderOptionsJson.StringMap(headers);
        }

        return json;
    }
}

/// <summary>The <c>connector</c> native tool.</summary>
public sealed class PerplexityConnectorTool : PerplexityNativeTool
{
    /// <summary>Connector id.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Maps to <c>server_label</c>.</summary>
    public string ServerLabel { get; set; } = string.Empty;

    /// <summary>Maps to <c>server_description</c>.</summary>
    public string? ServerDescription { get; set; }

    /// <summary>Maps to <c>allowed_tools</c>.</summary>
    public IReadOnlyList<string>? AllowedTools { get; set; }

    internal override JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        json["type"] = "connector";
        json["id"] = Id;
        json["server_label"] = ServerLabel;
        ProviderOptionsJson.Set(json, "server_description", ServerDescription);
        if (AllowedTools is { } allowedToolsValue)
        {
            json["allowed_tools"] = ProviderOptionsJson.Strings(allowedToolsValue);
        }

        return json;
    }
}

/// <summary>An Agent API skill.</summary>
public abstract class PerplexitySkill
{
    /// <summary>Other keys, sent as they are. A typed property wins over a key of the same name.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    private protected PerplexitySkill() { }

    internal abstract JsonObject ToJson();
}

/// <summary>Name of a built-in Perplexity skill.</summary>
public enum PerplexityBuiltinSkillName
{
    /// <summary><c>office</c>.</summary>
    Office,

    /// <summary><c>office/docx</c>.</summary>
    OfficeDocx,

    /// <summary><c>office/pdf</c>.</summary>
    OfficePdf,

    /// <summary><c>office/pptx</c>.</summary>
    OfficePptx,

    /// <summary><c>office/xlsx</c>.</summary>
    OfficeXlsx,
}

/// <summary>A built-in skill.</summary>
public sealed class PerplexityBuiltinSkill : PerplexitySkill
{
    /// <summary>The skill.</summary>
    public PerplexityBuiltinSkillName Name { get; set; }

    internal override JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        json["type"] = "builtin";
        json["name"] = Name switch
        {
            PerplexityBuiltinSkillName.OfficeDocx => "office/docx",
            PerplexityBuiltinSkillName.OfficePdf => "office/pdf",
            PerplexityBuiltinSkillName.OfficePptx => "office/pptx",
            PerplexityBuiltinSkillName.OfficeXlsx => "office/xlsx",
            _ => "office",
        };
        return json;
    }
}

/// <summary>A skill defined in the request.</summary>
public sealed class PerplexityInlineSkill : PerplexitySkill
{
    /// <summary>Skill name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>What the skill does.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Instructions of the skill.</summary>
    public string Instructions { get; set; } = string.Empty;

    internal override JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        json["type"] = "inline";
        json["name"] = Name;
        json["description"] = Description;
        json["instructions"] = Instructions;
        return json;
    }
}

/// <summary>Agent API reasoning effort.</summary>
public enum PerplexityReasoningEffort
{
    /// <summary><c>minimal</c>.</summary>
    Minimal,

    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>xhigh</c>.</summary>
    Xhigh,
}

/// <summary>Agent API reasoning configuration.</summary>
public sealed class PerplexityReasoningOptions
{
    /// <summary>Other keys, sent as they are. A typed property wins over a key of the same name.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Reasoning effort.</summary>
    public PerplexityReasoningEffort? Effort { get; set; }
}

/// <summary>
/// Perplexity Agent API options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>PerplexityLanguageModelOptions</c>
/// of <c>perplexity-language-model-options.ts</c>.
/// </summary>
public sealed class PerplexityLanguageModelOptions : SharedProviderOptions
{
    /// <summary>Other keys, sent as they are. A typed property wins over a key of the same name.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(PerplexityProvider.ProviderId, ToJson());

    /// <summary>Top-level Agent API instructions.</summary>
    public string? Instructions { get; set; }

    /// <summary>Native Agent API tools.</summary>
    public IReadOnlyList<PerplexityNativeTool>? Tools { get; set; }

    /// <summary>Fallback model list for Agent API routing.</summary>
    public IReadOnlyList<string>? Models { get; set; }

    /// <summary>Maximum number of agentic steps. Maps to <c>max_steps</c>.</summary>
    public int? MaxSteps { get; set; }

    /// <summary>Maximum number of native tool calls. Maps to <c>max_tool_calls</c>.</summary>
    public int? MaxToolCalls { get; set; }

    /// <summary>Response to continue. Maps to <c>previous_response_id</c>.</summary>
    public string? PreviousResponseId { get; set; }

    /// <summary>Whether the response can be retrieved later.</summary>
    public bool? Store { get; set; }

    /// <summary>Preferred response language as an ISO 639-1 code. Maps to <c>language_preference</c>.</summary>
    public string? LanguagePreference { get; set; }

    /// <summary>Reasoning configuration.</summary>
    public PerplexityReasoningOptions? Reasoning { get; set; }

    /// <summary>Skill configuration.</summary>
    public IReadOnlyList<PerplexitySkill>? Skills { get; set; }

    private JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        if (Instructions is { } instructionsValue)
        {
            json["instructions"] = instructionsValue;
        }

        if (Tools is { } toolsValue)
        {
            json["tools"] = ProviderOptionsJson.Array(toolsValue, tool => tool.ToJson());
        }

        if (Models is { } modelsValue)
        {
            json["models"] = ProviderOptionsJson.Strings(modelsValue);
        }

        if (MaxSteps is { } maxStepsValue)
        {
            json["max_steps"] = maxStepsValue;
        }

        if (MaxToolCalls is { } maxToolCallsValue)
        {
            json["max_tool_calls"] = maxToolCallsValue;
        }

        if (PreviousResponseId is { } previousResponseIdValue)
        {
            json["previous_response_id"] = previousResponseIdValue;
        }

        if (Store is { } storeValue)
        {
            json["store"] = storeValue;
        }

        if (LanguagePreference is { } languagePreferenceValue)
        {
            json["language_preference"] = languagePreferenceValue;
        }

        if (Reasoning is { } reasoning)
        {
            var reasoningJson = PassthroughProviderOptionsJson.Start(
                reasoning.AdditionalProperties
            );
            if (reasoning.Effort is { } effort)
            {
                reasoningJson["effort"] = ProviderOptionsJson.Lower(effort);
            }

            json["reasoning"] = reasoningJson;
        }

        if (Skills is { } skillsValue)
        {
            json["skills"] = ProviderOptionsJson.Array(skillsValue, skill => skill.ToJson());
        }

        return json;
    }
}
