// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>Visual resolution of decision state. Maps to the <c>resolutionSchema</c> enum of <c>google-decision-model-options.ts</c>.</summary>
public enum GoogleDecisionResolution
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>ultra_high</c>, supported for images only.</summary>
    UltraHigh,
}

/// <summary>Call-level options for Gemini decision models. Maps to <c>GoogleDecisionModelOptions</c>.</summary>
public sealed class GoogleDecisionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Default visual resolution for image, PDF, and video state. A file's own
    /// <see cref="GoogleDecisionFileOptions.Resolution"/> takes precedence. Audio is not affected.
    /// </summary>
    public GoogleDecisionResolution? MediaResolution { get; init; }

    /// <summary>Builds the <c>google</c> provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (MediaResolution is { } mediaResolution)
        {
            json["mediaResolution"] = ProviderOptionsJson.Lower(mediaResolution);
        }

        return new Dictionary<string, JsonElement>
        {
            ["google"] = JsonStrings.SerializeToElement(json),
        };
    }
}

/// <summary>Per-file options for Gemini decision model state. Maps to <c>GoogleDecisionFileOptions</c>.</summary>
public sealed class GoogleDecisionFileOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Visual resolution for this image, PDF, or video. <see cref="GoogleDecisionResolution.UltraHigh"/> is supported
    /// for images only.
    /// </summary>
    public GoogleDecisionResolution? Resolution { get; init; }

    /// <summary>Builds the <c>google</c> provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Resolution is { } resolution)
        {
            json["resolution"] = ProviderOptionsJson.Lower(resolution);
        }

        return new Dictionary<string, JsonElement>
        {
            ["google"] = JsonStrings.SerializeToElement(json),
        };
    }
}
