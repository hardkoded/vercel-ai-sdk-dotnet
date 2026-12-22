// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Cohere;

/// <summary>Image fidelity level. Maps to the <c>detail</c> enum.</summary>
public enum CohereImageDetail
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>high</c>.</summary>
    High,
}

/// <summary>
/// Options of an image part. Assign it to <c>ProviderOptions</c> of an image file part as it is. Maps to
/// <c>CohereImagePartProviderOptions</c>.
/// </summary>
public sealed class CohereImagePartProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            if (Detail is { } detail)
            {
                json["detail"] = ProviderOptionsJson.Lower(detail);
            }

            return ProviderOptionsJson.Wrap(CohereProvider.ProviderName, json);
        }
    }

    /// <summary>Passed through as <c>image_url.detail</c>.</summary>
    public CohereImageDetail? Detail { get; set; }
}
