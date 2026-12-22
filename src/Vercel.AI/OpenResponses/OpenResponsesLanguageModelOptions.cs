// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenResponses;

/// <summary>Reasoning summary output of the model.</summary>
public enum OpenResponsesReasoningSummary
{
    /// <summary><c>concise</c>.</summary>
    Concise,

    /// <summary><c>detailed</c>.</summary>
    Detailed,

    /// <summary><c>auto</c>.</summary>
    Auto,
}

/// <summary>
/// Open Responses options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>OpenResponsesLanguageModelOptions</c> of
/// <c>open-responses-language-model-options.ts</c>. The options are sent under the name of the provider.
/// </summary>
public sealed class OpenResponsesLanguageModelOptions : SharedProviderOptions
{
    private readonly string _providerName;

    /// <summary>Creates options for the provider named <paramref name="providerName"/>.</summary>
    public OpenResponsesLanguageModelOptions(
        string providerName = OpenResponsesProvider.ProviderName
    )
    {
        _providerName = providerName ?? throw new ArgumentNullException(nameof(providerName));
    }

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(_providerName, ToJson());

    /// <summary>
    /// Provider-native reasoning effort. It takes precedence over the call's <c>Reasoning</c> setting.
    /// </summary>
    public string? ReasoningEffort { get; set; }

    /// <summary>Controls reasoning summary output.</summary>
    public OpenResponsesReasoningSummary? ReasoningSummary { get; set; }

    private JsonObject ToJson()
    {
        var json = new JsonObject();
        if (ReasoningEffort is { } reasoningEffortValue)
        {
            json["reasoningEffort"] = reasoningEffortValue;
        }

        if (ReasoningSummary is { } reasoningSummaryValue)
        {
            json["reasoningSummary"] = ProviderOptionsJson.Lower(reasoningSummaryValue);
        }

        return json;
    }
}
