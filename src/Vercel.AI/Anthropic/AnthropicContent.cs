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

/// <summary>Reasoning content with a thinking signature or redacted payload.</summary>
public sealed class AnthropicReasoningContent : GeneratedContent
{
    /// <summary>Creates reasoning content.</summary>
    public AnthropicReasoningContent(string text, JsonElement providerMetadata)
        : base("reasoning")
    {
        Text = text ?? string.Empty;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Thinking text. Empty for redacted thinking.</summary>
    public string Text { get; }

    /// <summary>Signature or redacted data.</summary>
    public JsonElement ProviderMetadata { get; }
}

/// <summary>A provider block the V4 content list has no dedicated type for.</summary>
public sealed class AnthropicCustomContent : GeneratedContent
{
    /// <summary>Creates custom content.</summary>
    public AnthropicCustomContent(string kind, JsonElement? providerMetadata)
        : base("custom")
    {
        Kind = kind ?? string.Empty;
        ProviderMetadata = providerMetadata;
    }

    /// <summary>Custom kind, such as <c>anthropic.container_upload</c>.</summary>
    public string Kind { get; }

    /// <summary>Provider metadata for the custom block.</summary>
    public JsonElement? ProviderMetadata { get; }
}
