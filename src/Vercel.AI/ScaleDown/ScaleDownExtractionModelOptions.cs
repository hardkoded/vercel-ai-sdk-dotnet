// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.ScaleDown;

/// <summary>
/// Provider options of a ScaleDown extraction model, sent under <c>providerOptions.scaledown</c>. Assign it to
/// <c>ProviderOptions</c> as it is. Maps to <c>ScaleDownExtractionModelOptions</c> of
/// <c>scaledown-extraction-model-options.ts</c>.
/// </summary>
public sealed class ScaleDownExtractionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Minimum confidence for returned matches, from 0 to 1. Defaults to 0.</summary>
    public double? Threshold { get; set; }

    /// <summary>Validates the options and returns them under <c>scaledown</c>. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException"><see cref="Threshold"/> is outside 0 to 1.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (Threshold is { } threshold && !(threshold >= 0 && threshold <= 1))
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "threshold",
                "threshold must be a number from 0 to 1."
            );
        }

        var json = new JsonObject();
        if (Threshold is { } value)
        {
            json["threshold"] = value;
        }

        return new Dictionary<string, JsonElement>
        {
            ["scaledown"] = JsonStrings.SerializeToElement(json),
        };
    }
}

/// <summary>Known extraction model ids. Maps to <c>ScaleDownExtractionModelId</c>. Any other string is accepted.</summary>
public static class ScaleDownExtractionModelId
{
    /// <summary>The latest extraction model.</summary>
    public const string Extract = "extract";

    /// <summary>Version 1 of the extraction model.</summary>
    public const string Extract1 = "extract-1";
}
