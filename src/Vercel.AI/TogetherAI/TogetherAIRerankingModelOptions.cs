// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.TogetherAI;

/// <summary>
/// Together AI reranking options. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>TogetherAIRerankingModelOptions</c> of <c>togetherai-reranking-model-options.ts</c>.
/// </summary>
public sealed class TogetherAIRerankingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(TogetherAIProvider.ProviderId, ToJson());

    /// <summary>Keys of a JSON document to rank by. All keys are used when not set.</summary>
    public IReadOnlyList<string>? RankFields { get; set; }

    private JsonObject ToJson()
    {
        var json = new JsonObject();
        if (RankFields is { } rankFieldsValue)
        {
            json["rankFields"] = ProviderOptionsJson.Strings(rankFieldsValue);
        }

        return json;
    }
}
