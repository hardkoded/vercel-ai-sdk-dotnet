// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.OpenResponses;

namespace Vercel.AI.Meta;

/// <summary>Maps to <c>MetaResponsesProviderMetadata</c>: <c>{ meta: OpenResponsesProviderMetadata }</c>.</summary>
public sealed class MetaResponsesProviderMetadata
{
    /// <summary>The <c>meta</c> entry.</summary>
    public OpenResponsesProviderMetadata Meta { get; init; } = new();

    /// <summary>Reads the entry of a result's provider metadata. Returns null when there is none.</summary>
    public static MetaResponsesProviderMetadata? From(JsonElement? providerMetadata) =>
        OpenResponsesProviderMetadata.From(providerMetadata, MetaProvider.ProviderId) is { } entry
            ? new() { Meta = entry }
            : null;
}

/// <summary>Maps to <c>MetaResponsesReasoningProviderMetadata</c>.</summary>
public sealed class MetaResponsesReasoningProviderMetadata
{
    /// <summary>The <c>meta</c> entry.</summary>
    public OpenResponsesReasoningProviderMetadata Meta { get; init; } = new();

    /// <summary>Reads the entry of a part's provider metadata. Returns null when there is none.</summary>
    public static MetaResponsesReasoningProviderMetadata? From(JsonElement? providerMetadata) =>
        OpenResponsesReasoningProviderMetadata.From(providerMetadata, MetaProvider.ProviderId)
            is { } entry
            ? new() { Meta = entry }
            : null;
}

/// <summary>Maps to <c>MetaResponsesTextProviderMetadata</c>.</summary>
public sealed class MetaResponsesTextProviderMetadata
{
    /// <summary>The <c>meta</c> entry.</summary>
    public OpenResponsesTextProviderMetadata Meta { get; init; } = new();

    /// <summary>Reads the entry of a part's provider metadata. Returns null when there is none.</summary>
    public static MetaResponsesTextProviderMetadata? From(JsonElement? providerMetadata) =>
        OpenResponsesTextProviderMetadata.From(providerMetadata, MetaProvider.ProviderId)
            is { } entry
            ? new() { Meta = entry }
            : null;
}

/// <summary>
/// Maps to <c>MetaResponsesSourceDocumentProviderMetadata</c>, which upstream deprecates: Meta does not emit document
/// source provider metadata.
/// </summary>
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
