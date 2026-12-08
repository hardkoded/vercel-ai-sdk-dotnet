// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Topaz;

/// <summary>
/// Known Topaz video model ids. Maps to <c>TopazVideoModelId</c> (<c>TopazModelIds['video'] | (string &amp; {})</c>);
/// any other string is accepted too and forwarded to the Topaz API unchanged.
/// </summary>
public static class TopazVideoModelId
{
    /// <summary><c>proteus</c>.</summary>
    public const string Proteus = "proteus";

    /// <summary><c>starlight-precise-2.6</c>.</summary>
    public const string StarlightPrecise26 = "starlight-precise-2.6";
}
