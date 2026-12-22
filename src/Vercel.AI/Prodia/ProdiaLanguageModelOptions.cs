// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Prodia;

/// <summary>
/// Prodia language model options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>ProdiaLanguageModelOptions</c>.
/// </summary>
public sealed class ProdiaLanguageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Aspect ratio of the output image: <c>1:1</c>, <c>2:3</c>, <c>3:2</c>, <c>4:5</c>, <c>5:4</c>, <c>4:7</c>, <c>7:4</c>, <c>9:16</c>, <c>16:9</c>, <c>9:21</c> or <c>21:9</c>.</summary>
    public string? AspectRatio { get; set; }

    /// <summary>Returns the options under <c>prodia</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (AspectRatio is { } aspectRatioValue)
        {
            json["aspectRatio"] = aspectRatioValue;
        }

        return ProviderOptionsJson.Wrap(ProdiaProvider.ProviderId, json);
    }
}
