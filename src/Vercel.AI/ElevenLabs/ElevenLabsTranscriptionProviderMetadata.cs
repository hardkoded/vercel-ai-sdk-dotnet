// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Vercel.AI.ElevenLabs;

/// <summary>
/// A word of a realtime transcript, with ElevenLabs' field names (as in the batch <c>words</c> metadata). ElevenLabs sends
/// no per-character timing on diarized words, so the field is not kept. Maps to
/// <c>ElevenLabsRealtimeTranscriptionWord</c>.
/// </summary>
public sealed class ElevenLabsRealtimeTranscriptionWord
{
    /// <summary>The word.</summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>Start, in seconds.</summary>
    [JsonPropertyName("start")]
    public double? Start { get; set; }

    /// <summary>End, in seconds.</summary>
    [JsonPropertyName("end")]
    public double? End { get; set; }

    /// <summary>The kind of token, such as <c>word</c> or <c>spacing</c>.</summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary><c>speaker_0</c>, <c>speaker_1</c> and so on, or null when no speaker is identified.</summary>
    [JsonPropertyName("speaker_id")]
    public string? SpeakerId { get; set; }

    /// <summary>The log of the probability with which the token was predicted.</summary>
    [JsonPropertyName("logprob")]
    public double? Logprob { get; set; }
}

/// <summary>The language of one committed transcript. An entry of <c>committedTranscriptsWithTimestamps</c>.</summary>
public sealed class ElevenLabsCommittedTranscriptLanguage
{
    /// <summary>The committed text.</summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>The detected language, or null.</summary>
    [JsonPropertyName("language_code")]
    public string? LanguageCode { get; set; }
}

/// <summary>The speaker labels of one committed transcript. An entry of <c>diarizedTranscripts</c>.</summary>
public sealed class ElevenLabsDiarizedTranscript
{
    /// <summary>Matches <c>segmentIndex</c> of the <c>transcript-final</c> part.</summary>
    [JsonPropertyName("segment_index")]
    public int? SegmentIndex { get; set; }

    /// <summary>The committed text.</summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>The words with their final speaker ids.</summary>
    [JsonPropertyName("words")]
    public IReadOnlyList<ElevenLabsRealtimeTranscriptionWord> Words { get; set; } = [];
}

/// <summary>One detected entity.</summary>
public sealed class ElevenLabsTranscriptEntity
{
    /// <summary>The text of the entity.</summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>The kind of entity, such as <c>phone_number</c>.</summary>
    [JsonPropertyName("entity_type")]
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Where the entity starts in the transcript.</summary>
    [JsonPropertyName("start_char")]
    public int StartChar { get; set; }

    /// <summary>Where the entity ends in the transcript.</summary>
    [JsonPropertyName("end_char")]
    public int EndChar { get; set; }
}

/// <summary>The entities of one committed transcript. An entry of <c>committedTranscriptEntities</c>.</summary>
public sealed class ElevenLabsCommittedTranscriptEntities
{
    /// <summary>The committed text, as ElevenLabs sent it.</summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>The detected entities.</summary>
    [JsonPropertyName("entities")]
    public IReadOnlyList<ElevenLabsTranscriptEntity> Entities { get; set; } = [];
}

/// <summary>The redaction of one committed transcript. An entry of <c>redactedTranscripts</c>.</summary>
public sealed class ElevenLabsRedactedTranscript
{
    /// <summary>The committed text, as ElevenLabs sent it.</summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>The text with entities redacted.</summary>
    [JsonPropertyName("redacted_text")]
    public string RedactedText { get; set; } = string.Empty;
}

/// <summary>The edit of one committed transcript. An entry of <c>editedTranscripts</c>.</summary>
public sealed class ElevenLabsEditedTranscript
{
    /// <summary>The committed text, as ElevenLabs sent it.</summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>The edited text.</summary>
    [JsonPropertyName("edited_text")]
    public string EditedText { get; set; } = string.Empty;
}

/// <summary>
/// The <c>providerMetadata.elevenlabs</c> object of the <c>finish</c> part of a realtime transcription stream. Each list is
/// present only when its option was requested, and entries for commits without text are omitted. Maps to
/// <c>ElevenLabsStreamingTranscriptionProviderMetadata</c>.
/// </summary>
public sealed class ElevenLabsStreamingTranscriptionProviderMetadata
{
    /// <summary>The ElevenLabs session id.</summary>
    [JsonPropertyName("sessionId")]
    public string? SessionId { get; set; }

    /// <summary>The <c>warning</c> events ElevenLabs sent during the session.</summary>
    [JsonPropertyName("warnings")]
    public IReadOnlyList<string>? Warnings { get; set; }

    /// <summary>With <c>includeLanguageDetection</c>: the language of each commit.</summary>
    [JsonPropertyName("committedTranscriptsWithTimestamps")]
    public IReadOnlyList<ElevenLabsCommittedTranscriptLanguage>? CommittedTranscriptsWithTimestamps { get; set; }

    /// <summary>With <c>diarize</c>: the words of each commit.</summary>
    [JsonPropertyName("diarizedTranscripts")]
    public IReadOnlyList<ElevenLabsDiarizedTranscript>? DiarizedTranscripts { get; set; }

    /// <summary>With <c>entityDetection</c>.</summary>
    [JsonPropertyName("committedTranscriptEntities")]
    public IReadOnlyList<ElevenLabsCommittedTranscriptEntities>? CommittedTranscriptEntities { get; set; }

    /// <summary>With <c>entityRedaction</c>.</summary>
    [JsonPropertyName("redactedTranscripts")]
    public IReadOnlyList<ElevenLabsRedactedTranscript>? RedactedTranscripts { get; set; }

    /// <summary>With <c>transcriptEdit</c>.</summary>
    [JsonPropertyName("editedTranscripts")]
    public IReadOnlyList<ElevenLabsEditedTranscript>? EditedTranscripts { get; set; }

    /// <summary>Reads the <c>elevenlabs</c> entry of a provider metadata value, or returns null when it has none.</summary>
    /// <exception cref="JsonException">The entry does not have the shape of this type.</exception>
    public static ElevenLabsStreamingTranscriptionProviderMetadata? From(
        JsonElement? providerMetadata
    ) =>
        providerMetadata is { ValueKind: JsonValueKind.Object } root
        && root.TryGetProperty("elevenlabs", out var elevenlabs)
        && elevenlabs.ValueKind == JsonValueKind.Object
            ? elevenlabs.Deserialize<ElevenLabsStreamingTranscriptionProviderMetadata>()
            : null;
}
