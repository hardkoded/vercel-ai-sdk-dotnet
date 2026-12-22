// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Google;

/// <summary>
/// Vertex image options of Gemini image models: the language model options, written under <c>googleVertex</c>.
/// <see cref="GoogleLanguageModelOptions.ResponseModalities"/> is ignored. Assign it to <c>ProviderOptions</c> as it
/// is. Maps to <c>GoogleVertexImageModelOptions</c>.
/// </summary>
public sealed class GoogleVertexImageModelOptions : GoogleLanguageModelOptions
{
    private protected override string ProviderOptionsName => "googleVertex";
}
