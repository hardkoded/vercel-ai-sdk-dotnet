// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Cohere;

/// <summary>
/// Typed view of <c>providerMetadata.cohere</c> of a chat result. Maps to <c>CohereLanguageModelChatProviderMetadata</c>
/// in <c>cohere-chat-provider-metadata.ts</c>.
/// </summary>
public sealed class CohereLanguageModelChatProviderMetadata
{
    /// <summary>
    /// The units Cohere bills for the call, as reported in <c>usage.billed_units</c>. They can be lower than the token usage,
    /// since Cohere does not bill the tokens it adds to the prompt itself. Keys that Cohere omits are null.
    /// </summary>
    public CohereBilledUnits? BilledUnits { get; init; }

    /// <summary>
    /// The log probabilities of the generated tokens, in Cohere's shape. Returned when the <c>logprobs</c> provider option is set.
    /// </summary>
    public IReadOnlyList<JsonElement>? Logprobs { get; init; }

    /// <summary>Reads the Cohere entry of a chat <paramref name="providerMetadata"/>. Returns null when there is none.</summary>
    public static CohereLanguageModelChatProviderMetadata? From(JsonElement? providerMetadata)
    {
        if (
            providerMetadata is not { ValueKind: JsonValueKind.Object } root
            || !root.TryGetProperty(CohereProvider.ProviderName, out var cohere)
            || cohere.ValueKind != JsonValueKind.Object
        )
        {
            return null;
        }

        CohereBilledUnits? billedUnits = null;
        if (
            cohere.TryGetProperty("billedUnits", out var units)
            && units.ValueKind == JsonValueKind.Object
        )
        {
            billedUnits = new CohereBilledUnits
            {
                InputTokens = Number(units, "inputTokens"),
                OutputTokens = Number(units, "outputTokens"),
                SearchUnits = Number(units, "searchUnits"),
                Classifications = Number(units, "classifications"),
            };
        }

        IReadOnlyList<JsonElement>? logprobs = null;
        if (
            cohere.TryGetProperty("logprobs", out var entries)
            && entries.ValueKind == JsonValueKind.Array
        )
        {
            logprobs = entries.EnumerateArray().Select(entry => entry.Clone()).ToList();
        }

        return new CohereLanguageModelChatProviderMetadata
        {
            BilledUnits = billedUnits,
            Logprobs = logprobs,
        };
    }

    private static double? Number(JsonElement owner, string name) =>
        owner.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetDouble()
            : null;
}

/// <summary>The billed units of a Cohere chat call. Maps to <c>CohereBilledUnits</c>.</summary>
public sealed class CohereBilledUnits
{
    /// <summary>Billed input tokens.</summary>
    public double? InputTokens { get; init; }

    /// <summary>Billed output tokens.</summary>
    public double? OutputTokens { get; init; }

    /// <summary>Billed search units.</summary>
    public double? SearchUnits { get; init; }

    /// <summary>Billed classifications.</summary>
    public double? Classifications { get; init; }
}

/// <summary>Maps to <c>cohere-chat-provider-metadata.ts</c>.</summary>
internal static class CohereChatProviderMetadata
{
    /// <summary>Maps to <c>getCohereChatProviderMetadata</c>.</summary>
    internal static JsonElement? GetCohereChatProviderMetadata(
        IEnumerable<JsonElement>? logprobs,
        JsonElement? usage
    )
    {
        var billedUnits = GetBilledUnits(usage);
        if (billedUnits is null && logprobs is null)
        {
            return null;
        }

        var cohere = new Dictionary<string, object>();
        if (billedUnits is not null)
        {
            cohere["billedUnits"] = billedUnits;
        }

        if (logprobs is not null)
        {
            cohere["logprobs"] = logprobs.ToList();
        }

        return JsonStrings.SerializeToElement(
            new Dictionary<string, object> { [CohereProvider.ProviderName] = cohere }
        );
    }

    // Keys that Cohere omits or sets to null are absent.
    private static Dictionary<string, double>? GetBilledUnits(JsonElement? usage)
    {
        if (
            usage is not { ValueKind: JsonValueKind.Object } owner
            || !owner.TryGetProperty("billed_units", out var units)
            || units.ValueKind != JsonValueKind.Object
        )
        {
            return null;
        }

        var billedUnits = new Dictionary<string, double>();
        foreach (
            var (key, name) in new[]
            {
                ("inputTokens", "input_tokens"),
                ("outputTokens", "output_tokens"),
                ("searchUnits", "search_units"),
                ("classifications", "classifications"),
            }
        )
        {
            if (CohereLanguageModel.Count(units, name, owner) is { } count)
            {
                billedUnits[key] = count;
            }
        }

        return billedUnits.Count > 0 ? billedUnits : null;
    }
}
