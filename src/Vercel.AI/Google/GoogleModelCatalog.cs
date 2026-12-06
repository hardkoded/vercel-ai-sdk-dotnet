// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Google;

/// <summary>The Interactions-only features of a Google model. Maps to the return type of <c>getGoogleInteractionsModelCapabilities</c>.</summary>
public sealed class GoogleInteractionsModelCapabilities
{
    /// <summary>Whether the model accepts <c>system_input</c> steps.</summary>
    public bool SystemInput { get; init; }
}

/// <summary>Model ids and what they support. Maps to <c>google-model-catalog.ts</c>.</summary>
public static class GoogleModelCatalog
{
    // The models documented to accept system_input. Maps to the `interactions: { systemInput: true }` rows of modelDefinitions.
    private static readonly HashSet<string> SystemInputModels = new(StringComparer.Ordinal)
    {
        "gemini-4-carbon",
        "gemini-4-hydrogen",
        "gemini-4-neon",
    };

    /// <summary>Only the models documented to accept <c>system_input</c> enable this preview. Maps to <c>getGoogleInteractionsModelCapabilities</c>.</summary>
    public static GoogleInteractionsModelCapabilities GetGoogleInteractionsModelCapabilities(
        string modelId
    )
    {
        return new GoogleInteractionsModelCapabilities
        {
            SystemInput = modelId != null && SystemInputModels.Contains(modelId),
        };
    }
}
