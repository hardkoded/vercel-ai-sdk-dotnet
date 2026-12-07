// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.AssemblyAI;

/// <summary>Public model capability lookup. Upstream <c>assemblyaiModelCapabilities</c>.</summary>
public static class AssemblyAIModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Speech = AssemblyAIProviderOptions.Speech,
        Transcription = AssemblyAIProviderOptions.Transcription,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "assemblyai",
            modelId,
            AssemblyAIModelCatalog.AssemblyaiModelCatalog,
            s_providerOptions
        );
}
