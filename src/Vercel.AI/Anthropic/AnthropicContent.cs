// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.Anthropic;

/// <summary>Generated text that also carries Anthropic provider metadata, such as citations.</summary>
public sealed class AnthropicText : GeneratedText
{
    /// <summary>Creates text content.</summary>
    public AnthropicText(
        string text,
        JsonElement? providerMetadata,
        IReadOnlyList<Citation>? citations = null
    )
        : base(text ?? string.Empty, citations, providerMetadata) { }
}
