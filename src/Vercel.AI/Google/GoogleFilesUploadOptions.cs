// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>
/// Google file upload options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>googleFilesUploadOptionsSchema</c>.
/// </summary>
public sealed class GoogleFilesUploadOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The display name of the file.</summary>
    public string? DisplayName { get; set; }

    /// <summary>Interval of the processing status checks in milliseconds. Positive.</summary>
    public double? PollIntervalMs { get; set; }

    /// <summary>Time to wait for processing in milliseconds. Positive.</summary>
    public double? PollTimeoutMs { get; set; }

    /// <summary>Other properties. The schema is loose and accepts them.</summary>
    public Dictionary<string, JsonElement> AdditionalProperties { get; } =
        new(StringComparer.Ordinal);

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        foreach (var pair in AdditionalProperties)
        {
            json[pair.Key] = pair.Value.ToNode();
        }

        ProviderOptionsJson.Set(json, "displayName", DisplayName);
        ProviderOptionsJson.Set(json, "pollIntervalMs", PollIntervalMs);
        ProviderOptionsJson.Set(json, "pollTimeoutMs", PollTimeoutMs);

        return ProviderOptionsJson.Wrap(GoogleProvider.ProviderName, json);
    }
}
