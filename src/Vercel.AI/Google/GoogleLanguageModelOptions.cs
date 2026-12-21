// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>Request-level context caching control of Gemini GenerateContent. Maps to the <c>cacheControl</c> object of <c>GoogleLanguageModelOptions</c>.</summary>
public sealed class GoogleCacheControl
{
    /// <summary>The only mode is <c>OFF</c>, which opts out of implicit cache writes for the request.</summary>
    public string Mode { get; set; } = "OFF";
}

/// <summary>
/// Provider options of Gemini GenerateContent, set under <c>providerOptions.google</c>. Only <see cref="CacheControl"/> is
/// typed so far. Maps to <c>GoogleLanguageModelOptions</c>.
/// </summary>
public sealed class GoogleLanguageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Controls request-level context caching. <c>Mode = "OFF"</c> opts out of implicit cache writes for the request.</summary>
    public GoogleCacheControl? CacheControl { get; set; }

    /// <summary>Validates the options and builds the <c>google</c> provider options entry. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException"><see cref="CacheControl"/> has a mode other than <c>OFF</c>.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (CacheControl is { } cacheControl)
        {
            json["cacheControl"] =
                cacheControl.Mode == "OFF"
                    ? new JsonObject { ["mode"] = cacheControl.Mode }
                    : throw new InvalidArgumentException(
                        "providerOptions.google.cacheControl",
                        cacheControl.Mode,
                        "Invalid 'cacheControl' provider option: 'mode' must be 'OFF'."
                    );
        }

        return new Dictionary<string, JsonElement>
        {
            [GoogleProvider.ProviderName] = JsonSerializer.SerializeToElement(json),
        };
    }
}
