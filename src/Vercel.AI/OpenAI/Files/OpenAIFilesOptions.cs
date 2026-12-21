// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAI;

/// <summary>
/// Provider options of an OpenAI file upload. Maps to <c>OpenAIFilesOptions</c> of <c>openai-files-options.ts</c>.
/// </summary>
public sealed class OpenAIFilesOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The purpose of the uploaded file, such as <c>user_data</c>. The default is <c>assistants</c>.</summary>
    public string? Purpose { get; set; }

    /// <summary>The number of seconds after which the file expires.</summary>
    public double? ExpiresAfter { get; set; }

    /// <summary>Builds the <c>openai</c> provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        ProviderOptionsJson.Set(json, "purpose", Purpose);
        if (ExpiresAfter is { } expiresAfter)
        {
            json["expiresAfter"] = ProviderOptionsJson.Number(expiresAfter);
        }

        return ProviderOptionsJson.Wrap("openai", json);
    }
}
