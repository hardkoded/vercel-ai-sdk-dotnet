// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Subquadratic;

/// <summary>Known SubQ decision model ids. Maps to <c>SubquadraticDecisionModelId</c>; any other string is accepted too.</summary>
public static class SubquadraticDecisionModelId
{
    /// <summary><c>subq-snap-1.2</c>.</summary>
    public const string Snap12 = "subq-snap-1.2";

    /// <summary><c>subq-snap-latest</c>.</summary>
    public const string SnapLatest = "subq-snap-latest";
}

/// <summary>SubQ decision models do not support provider-specific options. Maps to <c>SubquadraticDecisionModelOptions</c>.</summary>
public sealed class SubquadraticDecisionModelOptions { }
