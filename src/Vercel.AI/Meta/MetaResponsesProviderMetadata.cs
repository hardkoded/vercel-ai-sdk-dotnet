// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;

namespace Vercel.AI.Meta;

/// <summary>Maps to <c>MetaResponsesProviderMetadata</c>: <c>{ meta: ResponsesProviderMetadata }</c>.</summary>
public sealed class MetaResponsesProviderMetadata
{
    /// <summary>The <c>meta</c> entry.</summary>
    public ResponsesProviderMetadata Meta { get; init; } = new();

    /// <summary>Reads the entry of a result's provider metadata. Returns null when there is none.</summary>
    public static MetaResponsesProviderMetadata? From(JsonElement? providerMetadata) =>
        ResponsesProviderMetadata.Entry(providerMetadata, MetaProvider.ProviderId) is { } entry
            ? new() { Meta = ResponsesProviderMetadata.Read(entry) }
            : null;
}

/// <summary>Maps to <c>MetaResponsesReasoningProviderMetadata</c>.</summary>
public sealed class MetaResponsesReasoningProviderMetadata
{
    /// <summary>The <c>meta</c> entry.</summary>
    public ResponsesReasoningProviderMetadata Meta { get; init; } = new();

    /// <summary>Reads the entry of a part's provider metadata. Returns null when there is none.</summary>
    public static MetaResponsesReasoningProviderMetadata? From(JsonElement? providerMetadata) =>
        ResponsesProviderMetadata.Entry(providerMetadata, MetaProvider.ProviderId) is { } entry
            ? new() { Meta = ResponsesReasoningProviderMetadata.Read(entry) }
            : null;
}

/// <summary>Maps to <c>MetaResponsesTextProviderMetadata</c>.</summary>
public sealed class MetaResponsesTextProviderMetadata
{
    /// <summary>The <c>meta</c> entry.</summary>
    public ResponsesTextProviderMetadata Meta { get; init; } = new();

    /// <summary>Reads the entry of a part's provider metadata. Returns null when there is none.</summary>
    public static MetaResponsesTextProviderMetadata? From(JsonElement? providerMetadata) =>
        ResponsesProviderMetadata.Entry(providerMetadata, MetaProvider.ProviderId) is { } entry
            ? new() { Meta = ResponsesTextProviderMetadata.Read(entry) }
            : null;
}

/// <summary>Maps to <c>MetaResponsesSourceDocumentProviderMetadata</c>.</summary>
public sealed class MetaResponsesSourceDocumentProviderMetadata
{
    /// <summary>The <c>meta</c> entry.</summary>
    public ResponsesSourceDocumentProviderMetadata Meta { get; init; } = new();

    /// <summary>Reads the entry of a source's provider metadata. Returns null when there is none.</summary>
    public static MetaResponsesSourceDocumentProviderMetadata? From(
        JsonElement? providerMetadata
    ) =>
        ResponsesProviderMetadata.Entry(providerMetadata, MetaProvider.ProviderId) is { } entry
            ? new() { Meta = ResponsesSourceDocumentProviderMetadata.Read(entry) }
            : null;
}
