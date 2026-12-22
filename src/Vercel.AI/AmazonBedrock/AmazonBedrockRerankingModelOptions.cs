// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.AmazonBedrock;

/// <summary>
/// Amazon Bedrock reranking options. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>AmazonBedrockRerankingModelOptions</c>.
/// </summary>
public sealed class AmazonBedrockRerankingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            ProviderOptionsJson.Set(json, "nextToken", NextToken);
            if (AdditionalModelRequestFields is { } fields)
            {
                json["additionalModelRequestFields"] = AmazonBedrockOptionsJson.Object(fields);
            }

            return ProviderOptionsJson.Wrap("amazonBedrock", json);
        }
    }

    /// <summary>Token that returns the next batch of results.</summary>
    public string? NextToken { get; set; }

    /// <summary>Additional model request fields.</summary>
    public IReadOnlyDictionary<string, JsonNode?>? AdditionalModelRequestFields { get; set; }
}
