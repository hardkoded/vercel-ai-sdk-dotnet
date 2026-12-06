// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Google;

/// <summary>Maps the shared reasoning option onto Gemini thinking configuration.</summary>
public static class GoogleThinking
{
    /// <summary>
    /// Returns a <c>thinkingConfig</c> object, or null when reasoning is unset or <c>provider-default</c>.
    /// Provider options are applied later and override these fields. Maps to <c>resolveThinkingConfig</c>.
    /// </summary>
    public static JsonObject? Resolve(
        string? reasoning,
        string modelId,
        IList<GoogleWarning> warnings
    )
    {
        if (string.IsNullOrEmpty(reasoning) || reasoning == "provider-default")
        {
            return null;
        }

        var entry = GoogleModelCatalog.GetGoogleLanguageModelEntry(modelId);
        if (entry.RequestConfig.ThinkingFormat == GoogleThinkingFormat.Level)
        {
            var level = ResolveThinkingLevelConfig(reasoning!, entry, warnings);
            return level == null ? null : new JsonObject { ["thinkingLevel"] = level };
        }

        return new JsonObject
        {
            ["thinkingBudget"] = ResolveThinkingBudgetConfig(reasoning!, entry, warnings),
        };
    }

    /// <summary>The reasoning efforts of the model catalog entry. Empty when the entry declares none.</summary>
    internal static IReadOnlyList<string> ReasoningEfforts(string modelId)
    {
        return GoogleModelCatalog
            .GetGoogleLanguageModelEntry(modelId)
            .Capabilities.Reasoning.Efforts
            ?? [];
    }

    private static void AddWarnings(
        IList<GoogleWarning> warnings,
        IEnumerable<ModelWarning> modelWarnings
    )
    {
        foreach (var warning in modelWarnings)
        {
            switch (warning)
            {
                case UnsupportedWarning unsupported:
                    warnings.Add(
                        GoogleWarning.Unsupported(unsupported.Feature, unsupported.Details)
                    );
                    break;
                case CompatibilityWarning compatibility:
                    warnings.Add(
                        GoogleWarning.Compatibility(
                            compatibility.Feature,
                            compatibility.Details ?? string.Empty
                        )
                    );
                    break;
            }
        }
    }

    // It's not possible to fully disable thinking with Gemini 3, so reasoning 'none' maps to the lowest supported
    // thinking level. Maps to `resolveThinkingLevelConfig`.
    private static string? ResolveThinkingLevelConfig(
        string reasoning,
        GoogleLanguageModelEntry entry,
        IList<GoogleWarning> warnings
    )
    {
        var modelWarnings = new List<ModelWarning>();
        var effort = ReasoningMap.MapReasoningToProviderEffort(
            reasoning,
            (entry.Capabilities.Reasoning.Efforts ?? []).ToDictionary(
                level => level,
                level => level
            ),
            modelWarnings
        );
        AddWarnings(warnings, modelWarnings);
        return effort;
    }

    // Maps to `resolveThinkingBudgetConfig`.
    private static int ResolveThinkingBudgetConfig(
        string reasoning,
        GoogleLanguageModelEntry entry,
        IList<GoogleWarning> warnings
    )
    {
        var reasoningCapabilities = entry.Capabilities.Reasoning;
        var minThinkingBudget = reasoningCapabilities.MinBudget;
        if (reasoning == "none" && minThinkingBudget == 0)
        {
            return 0;
        }

        var modelWarnings = new List<ModelWarning>();
        var budget = ReasoningMap.MapReasoningToProviderBudget(
            reasoning,
            entry.RequestConfig.ReasoningMaxOutputTokens,
            reasoningCapabilities.MaxBudget,
            modelWarnings,
            minThinkingBudget ?? 1024
        );
        AddWarnings(warnings, modelWarnings);
        return budget;
    }
}
