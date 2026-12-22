// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Voyage;

/// <summary>
/// Voyage reranking options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>VoyageRerankingModelOptions</c> of
/// <c>voyage-reranking-model-options.ts</c>.
/// </summary>
public sealed class VoyageRerankingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(VoyageProvider.ProviderId, ToJson());

    /// <summary>Whether the response includes the documents.</summary>
    public bool? ReturnDocuments { get; set; }

    /// <summary>Whether over-length inputs are truncated.</summary>
    public bool? Truncation { get; set; }

    private JsonObject ToJson()
    {
        var json = new JsonObject();
        if (ReturnDocuments is { } returnDocumentsValue)
        {
            json["returnDocuments"] = returnDocumentsValue;
        }

        if (Truncation is { } truncationValue)
        {
            json["truncation"] = truncationValue;
        }

        return json;
    }
}
