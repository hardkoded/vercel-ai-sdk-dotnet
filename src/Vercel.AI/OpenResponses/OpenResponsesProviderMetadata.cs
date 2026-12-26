// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenResponses;

/// <summary>A <c>url_citation</c> annotation of an output text. Maps to <c>Annotation</c>.</summary>
public sealed class OpenResponsesUrlCitationAnnotation
{
    /// <summary>Start offset in the text (<c>start_index</c>).</summary>
    public double StartIndex { get; init; }

    /// <summary>End offset in the text (<c>end_index</c>).</summary>
    public double EndIndex { get; init; }

    /// <summary>The cited URL.</summary>
    public string Url { get; init; } = "";

    /// <summary>The title of the cited page.</summary>
    public string? Title { get; init; }
}

/// <summary>The provider's entry of the metadata of a result. Maps to <c>OpenResponsesProviderMetadata</c>.</summary>
public sealed class OpenResponsesProviderMetadata
{
    /// <summary>The id of the response.</summary>
    public string? ResponseId { get; init; }

    /// <summary>The service tier that handled the request.</summary>
    public string? ServiceTier { get; init; }

    /// <summary>The log probabilities, one list per output text. Set only when they were requested.</summary>
    public IReadOnlyList<IReadOnlyList<OpenAIResponsesTokenLogprob>?>? Logprobs { get; init; }

    /// <summary>Reads the entry of <paramref name="providerName"/>. Returns null when there is none.</summary>
    public static OpenResponsesProviderMetadata? From(
        JsonElement? providerMetadata,
        string providerName = OpenResponsesProvider.ProviderName
    )
    {
        if (ResponsesProviderMetadata.Entry(providerMetadata, providerName) is not { } entry)
        {
            return null;
        }

        var read = ResponsesProviderMetadata.Read(entry);
        return new OpenResponsesProviderMetadata
        {
            ResponseId = read.ResponseId,
            ServiceTier = read.ServiceTier,
            Logprobs = read.Logprobs,
        };
    }
}

/// <summary>The provider's entry of the metadata of a text part. Maps to <c>OpenResponsesTextProviderMetadata</c>.</summary>
public sealed class OpenResponsesTextProviderMetadata
{
    /// <summary>The id of the message item.</summary>
    public string ItemId { get; init; } = "";

    /// <summary>The phase of the message: <c>commentary</c> or <c>final_answer</c>.</summary>
    public string? Phase { get; init; }

    /// <summary>The URL citations of the text.</summary>
    public IReadOnlyList<OpenResponsesUrlCitationAnnotation>? Annotations { get; init; }

    /// <summary>Reads the entry of <paramref name="providerName"/>. Returns null when there is none.</summary>
    public static OpenResponsesTextProviderMetadata? From(
        JsonElement? providerMetadata,
        string providerName = OpenResponsesProvider.ProviderName
    )
    {
        if (ResponsesProviderMetadata.Entry(providerMetadata, providerName) is not { } entry)
        {
            return null;
        }

        return new OpenResponsesTextProviderMetadata
        {
            ItemId = ResponsesProviderMetadata.String(entry, "itemId") ?? "",
            Phase = ResponsesProviderMetadata.String(entry, "phase"),
            Annotations = ResponsesProviderMetadata
                .Array(entry, "annotations")
                ?.Select(annotation => new OpenResponsesUrlCitationAnnotation
                {
                    StartIndex = ResponsesProviderMetadata.Double(annotation, "start_index") ?? 0,
                    EndIndex = ResponsesProviderMetadata.Double(annotation, "end_index") ?? 0,
                    Url = ResponsesProviderMetadata.String(annotation, "url") ?? "",
                    Title = ResponsesProviderMetadata.String(annotation, "title"),
                })
                .ToList(),
        };
    }
}

/// <summary>A part of a reasoning summary or of reasoning content.</summary>
public sealed class OpenResponsesReasoningText
{
    /// <summary><c>summary_text</c> or <c>reasoning_text</c>.</summary>
    public string Type { get; init; } = "";

    /// <summary>The text.</summary>
    public string Text { get; init; } = "";
}

/// <summary>The provider's entry of the metadata of a reasoning part. Maps to <c>OpenResponsesReasoningProviderMetadata</c>.</summary>
public sealed class OpenResponsesReasoningProviderMetadata
{
    /// <summary>The id of the reasoning item.</summary>
    public string ItemId { get; init; } = "";

    /// <summary>The reasoning summary.</summary>
    public IReadOnlyList<OpenResponsesReasoningText> ReasoningSummary { get; init; } = [];

    /// <summary>The reasoning content, or null when the item has none.</summary>
    public IReadOnlyList<OpenResponsesReasoningText>? ReasoningContent { get; init; }

    /// <summary>The encrypted reasoning content.</summary>
    public string? ReasoningEncryptedContent { get; init; }

    /// <summary>Reads the entry of <paramref name="providerName"/>. Returns null when there is none.</summary>
    public static OpenResponsesReasoningProviderMetadata? From(
        JsonElement? providerMetadata,
        string providerName = OpenResponsesProvider.ProviderName
    )
    {
        if (ResponsesProviderMetadata.Entry(providerMetadata, providerName) is not { } entry)
        {
            return null;
        }

        return new OpenResponsesReasoningProviderMetadata
        {
            ItemId = ResponsesProviderMetadata.String(entry, "itemId") ?? "",
            ReasoningSummary = Texts(entry, "reasoningSummary") ?? [],
            ReasoningContent = Texts(entry, "reasoningContent"),
            ReasoningEncryptedContent = ResponsesProviderMetadata.String(
                entry,
                "reasoningEncryptedContent"
            ),
        };
    }

    private static List<OpenResponsesReasoningText>? Texts(JsonElement entry, string name) =>
        ResponsesProviderMetadata
            .Array(entry, name)
            ?.Select(part => new OpenResponsesReasoningText
            {
                Type = ResponsesProviderMetadata.String(part, "type") ?? "",
                Text = ResponsesProviderMetadata.String(part, "text") ?? "",
            })
            .ToList();
}

/// <summary>The provider's entry of the metadata of a tool call. Maps to <c>OpenResponsesToolCallProviderMetadata</c>.</summary>
public sealed class OpenResponsesToolCallProviderMetadata
{
    /// <summary>The id of the tool call item.</summary>
    public string ItemId { get; init; } = "";

    /// <summary>Reads the entry of <paramref name="providerName"/>. Returns null when there is none.</summary>
    public static OpenResponsesToolCallProviderMetadata? From(
        JsonElement? providerMetadata,
        string providerName = OpenResponsesProvider.ProviderName
    )
    {
        return ResponsesProviderMetadata.Entry(providerMetadata, providerName) is { } entry
            ? new() { ItemId = ResponsesProviderMetadata.String(entry, "itemId") ?? "" }
            : null;
    }
}
