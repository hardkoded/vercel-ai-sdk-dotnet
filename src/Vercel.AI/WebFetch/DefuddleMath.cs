// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using AngleSharp.Dom;

namespace Vercel.AI.WebFetch;

/// <summary>
/// Entry point for math functionality. Maps to <c>defuddle/src/elements/math.ts</c>, which exports the full build in the
/// Node.js build. The port has no MathML-to-LaTeX or LaTeX-to-MathML converter, so it uses the behavior of
/// <c>math.core.ts</c>: LaTeX-only math is kept as text.
/// </summary>
internal static class DefuddleMath
{
    /// <summary>The math standardization rules. Maps to <c>mathRules</c>.</summary>
    public static readonly IReadOnlyList<ElementStandardizationRule> MathRules =
        DefuddleMathBase.CreateMathRules(DefuddleMathBase.GetBasicLatexFromElement);

    /// <summary>Creates the clean math element. Maps to <c>createCleanMathEl</c>.</summary>
    public static IElement CreateCleanMathEl(
        MathData? mathData,
        string? latex,
        bool isBlock,
        IDocument doc
    ) => DefuddleMathBase.CreateMathElement(mathData, latex, isBlock, doc);
}
