// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.DeepSeek;

/// <summary>
/// DeepSeek file upload options. Assign it to <c>ProviderOptions</c> of an upload as it is. Maps to
/// <c>DeepSeekFilesOptions</c>.
/// </summary>
public sealed class DeepSeekFilesOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            if (ExpiresAfter is { } expiresAfter)
            {
                json["expiresAfter"] = expiresAfter;
            }

            return ProviderOptionsJson.Wrap("deepseek", json);
        }
    }

    /// <summary>Seconds after creation before the file expires, from 1 hour to 30 days.</summary>
    public int? ExpiresAfter { get; set; }
}
