// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>Call-level options for Gemini decision models. Maps to <c>GoogleDecisionModelOptions</c>.</summary>
public sealed class GoogleDecisionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Default visual resolution for image, PDF, and video state: <c>low</c>, <c>medium</c>, <c>high</c>, or <c>ultra_high</c>.
    /// A file's own <see cref="GoogleDecisionFileOptions.Resolution"/> takes precedence. Audio is not affected.
    /// </summary>
    public string? MediaResolution { get; init; }

    /// <summary>Builds the <c>google</c> provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (MediaResolution is not null)
        {
            json["mediaResolution"] = MediaResolution;
        }

        return new Dictionary<string, JsonElement>
        {
            ["google"] = JsonSerializer.SerializeToElement(json),
        };
    }
}

/// <summary>Per-file options for Gemini decision model state. Maps to <c>GoogleDecisionFileOptions</c>.</summary>
public sealed class GoogleDecisionFileOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Visual resolution for this image, PDF, or video: <c>low</c>, <c>medium</c>, <c>high</c>, or <c>ultra_high</c>.
    /// <c>ultra_high</c> is supported for images only.
    /// </summary>
    public string? Resolution { get; init; }

    /// <summary>Builds the <c>google</c> provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Resolution is not null)
        {
            json["resolution"] = Resolution;
        }

        return new Dictionary<string, JsonElement>
        {
            ["google"] = JsonSerializer.SerializeToElement(json),
        };
    }
}
