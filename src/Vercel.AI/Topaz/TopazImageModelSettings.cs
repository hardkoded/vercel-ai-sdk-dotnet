// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Topaz;

/// <summary>
/// Known Topaz image model ids. Maps to upstream <c>TopazImageModelId</c> (<c>TopazModelIds['image'] | (string &amp; {})</c>):
/// any other string is accepted too, and a raw Topaz name such as <c>Wonder 3.5</c> also works because unknown ids are
/// forwarded to the API unchanged (see <see cref="TopazImageModel.ResolveTopazImageApiModelId"/>).
/// </summary>
public static class TopazImageModelId
{
    /// <summary><c>wonder-3.5</c>. Sent to the API as <c>Wonder 3.5</c>.</summary>
    public const string Wonder35 = "wonder-3.5";
}
