// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Azure;

/// <summary>A word of a transcribed phrase. Maps to <c>words</c> items of <c>AzureTranscriptionProviderMetadata</c>.</summary>
public sealed class AzureTranscriptionWord
{
    /// <summary>The word.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Start of the word in milliseconds.</summary>
    public double? OffsetMilliseconds { get; set; }

    /// <summary>Length of the word in milliseconds.</summary>
    public double? DurationMilliseconds { get; set; }
}

/// <summary>A transcribed phrase. Maps to <c>phrases</c> items of <c>AzureTranscriptionProviderMetadata</c>.</summary>
public sealed class AzureTranscriptionPhrase
{
    /// <summary>The phrase text.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Start of the phrase in milliseconds.</summary>
    public double? OffsetMilliseconds { get; set; }

    /// <summary>Length of the phrase in milliseconds.</summary>
    public double? DurationMilliseconds { get; set; }

    /// <summary>Locale of the phrase, for example <c>en-US</c>.</summary>
    public string? Locale { get; set; }

    /// <summary>Speaker ID, when diarization is enabled.</summary>
    public double? Speaker { get; set; }

    /// <summary>Recognition confidence.</summary>
    public double? Confidence { get; set; }

    /// <summary>Word timing, when requested with <c>timestamps: word</c>.</summary>
    public IReadOnlyList<AzureTranscriptionWord>? Words { get; set; }
}

/// <summary>The <c>azure</c> entry of the provider metadata of a transcription. Maps to the <c>azure</c> key of <c>AzureTranscriptionProviderMetadata</c>.</summary>
public sealed class AzureTranscriptionProviderMetadataAzure
{
    /// <summary>The transcribed phrases.</summary>
    public IReadOnlyList<AzureTranscriptionPhrase> Phrases { get; set; } = [];
}

/// <summary>
/// Typed view of <c>providerMetadata.azure</c> of a transcription result: speaker IDs, locales and word timing. Maps to
/// <c>AzureTranscriptionProviderMetadata</c>.
/// </summary>
public sealed class AzureTranscriptionProviderMetadata
{
    /// <summary>The <c>azure</c> metadata.</summary>
    public AzureTranscriptionProviderMetadataAzure Azure { get; set; } = new();

    /// <summary>
    /// Reads the typed metadata from a result's provider metadata, for example <c>TranscribeResult.ProviderMetadata</c>.
    /// Returns null when there is no <c>azure.phrases</c> entry. .NET-only.
    /// </summary>
    public static AzureTranscriptionProviderMetadata? FromProviderMetadata(
        JsonElement? providerMetadata
    )
    {
        if (
            providerMetadata is not { ValueKind: JsonValueKind.Object } root
            || !root.TryGetProperty("azure", out var azure)
            || azure.ValueKind != JsonValueKind.Object
            || !azure.TryGetProperty("phrases", out var phrases)
            || phrases.ValueKind != JsonValueKind.Array
        )
        {
            return null;
        }

        var result = new List<AzureTranscriptionPhrase>();
        foreach (var phrase in phrases.EnumerateArray())
        {
            result.Add(
                new AzureTranscriptionPhrase
                {
                    Text = String(phrase, "text") ?? string.Empty,
                    OffsetMilliseconds = Number(phrase, "offsetMilliseconds"),
                    DurationMilliseconds = Number(phrase, "durationMilliseconds"),
                    Locale = String(phrase, "locale"),
                    Speaker = Number(phrase, "speaker"),
                    Confidence = Number(phrase, "confidence"),
                    Words =
                        phrase.TryGetProperty("words", out var words)
                        && words.ValueKind == JsonValueKind.Array
                            ? words
                                .EnumerateArray()
                                .Select(word => new AzureTranscriptionWord
                                {
                                    Text = String(word, "text") ?? string.Empty,
                                    OffsetMilliseconds = Number(word, "offsetMilliseconds"),
                                    DurationMilliseconds = Number(word, "durationMilliseconds"),
                                })
                                .ToList()
                            : null,
                }
            );
        }

        return new AzureTranscriptionProviderMetadata
        {
            Azure = new AzureTranscriptionProviderMetadataAzure { Phrases = result },
        };
    }

    private static string? String(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;

    private static double? Number(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetDouble()
            : null;
}
