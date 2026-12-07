// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Xai;

/// <summary>Public model capability lookup. Upstream <c>xaiModelCapabilities</c>.</summary>
public static class XaiModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = XaiProviderOptions.Language,
        Image = XaiProviderOptions.Image,
        Speech = XaiProviderOptions.Speech,
        Transcription = XaiProviderOptions.Transcription,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["responses"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        ModelEntry<object> entry;
        if (XaiModelCatalog.Entries.TryGetValue(modelId, out var catalogEntry))
        {
            entry = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities
                {
                    Language = catalogEntry.Language,
                    Image = catalogEntry.Image,
                    Speech = catalogEntry.Speech,
                    Transcription = catalogEntry.Transcription,
                    Realtime = catalogEntry.Realtime,
                },
                ProviderOptions = catalogEntry.ProviderOptions,
            };
        }
        else if (Array.IndexOf(XaiModelCatalog.VideoModelIds.ToArray(), modelId) >= 0)
        {
            entry = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities { Video = new VideoCapabilities() },
            };
        }
        else
        {
            return null;
        }

        return GetModelCapabilities.Invoke(
            "xai",
            modelId,
            new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal)
            {
                [modelId] = entry,
            },
            s_providerOptions,
            s_endpoints
        );
    }
}
