// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Azure;

/// <summary>
/// Backing-model metadata for documented Azure OpenAI deployments and MAI IDs. Deployment names remain opaque at
/// runtime; OpenAI adapters own their policies. Maps to <c>azure-deployment-model-catalog.ts</c>.
/// </summary>
internal static class AzureDeploymentModelCatalog
{
    private static readonly string[] OpenAIModelIds =
    [
        "dall-e-3",
        "dall-e-2",
        "tts-1",
        "tts-1-hd",
        "gpt-4o-mini-tts",
        "whisper-1",
        "gpt-4o-mini-transcribe",
        "gpt-4o-transcribe",
    ];

    /// <summary>Maps to <c>azureDeploymentModelCatalog</c>.</summary>
    public static IReadOnlyList<KeyValuePair<string, ModelCapabilities>> Entries =>
        [
            .. OpenAIModelIds.Select(id => new KeyValuePair<string, ModelCapabilities>(
                id,
                new ModelCapabilities
                {
                    Image = OpenAIModelCatalog.Catalog[id].Image,
                    Transcription = OpenAIModelCatalog.Catalog[id].Transcription,
                    Speech = OpenAIModelCatalog.Catalog[id].Speech,
                }
            )),
            .. AzureModelCatalog.Capabilities,
        ];
}
