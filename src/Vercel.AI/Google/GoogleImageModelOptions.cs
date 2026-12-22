// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>
/// Google image options of Gemini image models: the language model options and <see cref="GoogleSearch"/>.
/// <see cref="GoogleLanguageModelOptions.ResponseModalities"/> is ignored. Assign it to <c>ProviderOptions</c> as it
/// is. Maps to <c>GoogleImageModelOptions</c>.
/// </summary>
public sealed class GoogleImageModelOptions : GoogleLanguageModelOptions
{
    /// <summary>Grounds image generation with Google Search. Empty arguments use the defaults.</summary>
    public GoogleSearchOptions? GoogleSearch { get; set; }

    private protected override void AddOptions(JsonObject json)
    {
        if (GoogleSearch is not { } search)
        {
            return;
        }

        var args = new JsonObject();
        ProviderOptionsJson.Set(args, "searchTypes", search.SearchTypes?.DeepClone());
        ProviderOptionsJson.Set(args, "timeRangeFilter", search.TimeRangeFilter?.DeepClone());
        json["googleSearch"] = args;
    }
}
