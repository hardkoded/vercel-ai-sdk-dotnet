// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Xai;

/// <summary>
/// xAI file upload options. Assign it to <c>ProviderOptions</c> of an upload as it is. Maps to
/// <c>XaiFilesOptions</c> of <c>xai-files-options.ts</c>.
/// </summary>
public sealed class XaiFilesOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            ProviderOptionsJson.Set(json, "teamId", TeamId);
            ProviderOptionsJson.Set(json, "filePath", FilePath);
            if (ExpiresAfter is { } expiresAfter)
            {
                json["expiresAfter"] = expiresAfter;
            }

            return ProviderOptionsJson.Wrap("xai", json);
        }
    }

    /// <summary>Team that owns the file. Sent as <c>team_id</c>.</summary>
    public string? TeamId { get; set; }

    /// <summary>Accepted and checked, but not sent, as upstream does.</summary>
    public string? FilePath { get; set; }

    /// <summary>
    /// Seconds after upload before the file expires, from 3600 (1 hour) to 2592000 (30 days).
    /// Leave it unset to keep the file until it is deleted.
    /// </summary>
    public int? ExpiresAfter { get; set; }
}
