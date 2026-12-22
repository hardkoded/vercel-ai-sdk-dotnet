// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Prodia;

/// <summary>
/// Prodia video options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>ProdiaVideoModelOptions</c>.
/// </summary>
public sealed class ProdiaVideoModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Video resolution, such as <c>480p</c> or <c>720p</c>.</summary>
    public string? Resolution { get; set; }

    /// <summary>Returns the options under <c>prodia</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Resolution is { } resolutionValue)
        {
            json["resolution"] = resolutionValue;
        }

        return ProviderOptionsJson.Wrap(ProdiaProvider.ProviderId, json);
    }
}
