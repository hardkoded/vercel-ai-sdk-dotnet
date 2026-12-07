// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.ScaleDown;

/// <summary>ScaleDown model ids. Maps to <c>scaledown-model-catalog.ts</c>.</summary>
internal static class ScaleDownModelCatalog
{
    /// <summary>Maps to <c>scaleDownModelIds.decision</c>.</summary>
    internal static readonly IReadOnlyList<string> DecisionModelIds = ["classify", "classify-1"];

    /// <summary>Maps to <c>scaleDownModelIds.extraction</c>.</summary>
    internal static readonly IReadOnlyList<string> ExtractionModelIds = ["extract", "extract-1"];
}
