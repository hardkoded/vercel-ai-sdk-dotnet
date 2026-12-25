// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.WebFetch;

/// <summary>Maps to <c>align-to-code-point.ts</c>.</summary>
internal static class WebFetchAlignToCodePoint
{
    /// <summary>Move a UTF-16 boundary back only if it splits a surrogate pair.</summary>
    public static int AlignToCodePoint(string text, int index) =>
        index > 0
        && index < text.Length
        && char.IsHighSurrogate(text[index - 1])
        && char.IsLowSurrogate(text[index])
            ? index - 1
            : index;
}
