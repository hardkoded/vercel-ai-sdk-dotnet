// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Azure;

/// <summary>Azure Speech transcription provider options. Maps to <c>azure-speech-transcription-model-options.ts</c>.</summary>
internal static class AzureSpeechTranscriptionModelOptions
{
    /// <summary>
    /// Shape of the Speech options. Strict objects reject unknown keys, such as <c>diarization.maxSpeakers</c>, which
    /// MAI-Transcribe-2 does not support, instead of silently dropping them. Maps to <c>azureSpeechTranscriptionModelOptionsShape</c>.
    /// </summary>
    public static Dictionary<string, OptionValidator> AzureSpeechTranscriptionModelOptionsShape()
    {
        return new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["timestamps"] = ProviderOptionShape.Enum("word", "segment", "none"),
            ["transcribeStyle"] = ProviderOptionShape.Enum("verbatim", "clean"),
            ["locales"] = ProviderOptionShape.ArrayOf(ProviderOptionShape.String(), length: 1),
            ["diarization"] = ProviderOptionShape.ObjectOf(
                new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                {
                    ["enabled"] = ProviderOptionShape.Boolean(),
                },
                true,
                "enabled"
            ),
            ["phraseList"] = ProviderOptionShape.ObjectOf(
                new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                {
                    ["phrases"] = ProviderOptionShape.ArrayOf(ProviderOptionShape.String()),
                },
                true,
                "phrases"
            ),
        };
    }
}

/// <summary>Timing granularity of Azure Speech transcription. Maps to the <c>timestamps</c> enum.</summary>
public enum AzureTranscriptionTimestamps
{
    /// <summary><c>word</c>.</summary>
    Word,

    /// <summary><c>segment</c>.</summary>
    Segment,

    /// <summary><c>none</c>.</summary>
    None,
}

/// <summary>Transcription style of Azure Speech. Maps to the <c>transcribeStyle</c> enum.</summary>
public enum AzureTranscriptionStyle
{
    /// <summary><c>verbatim</c>.</summary>
    Verbatim,

    /// <summary><c>clean</c>.</summary>
    Clean,
}

/// <summary>Speaker diarization of Azure Speech transcription. Maps to the <c>diarization</c> option.</summary>
public sealed class AzureTranscriptionDiarization
{
    /// <summary>Turns diarization on or off.</summary>
    public bool Enabled { get; set; }
}

/// <summary>Keyword biasing of Azure Speech transcription. Maps to the <c>phraseList</c> option.</summary>
public sealed class AzureTranscriptionPhraseList
{
    /// <summary>Names and domain terms to favor.</summary>
    public IReadOnlyList<string> Phrases { get; set; } = [];
}

/// <summary>Options of the Azure Speech transcription API. Maps to <c>AzureTranscriptionModelSpeechOptions</c>.</summary>
public sealed class AzureTranscriptionModelSpeechOptions
{
    /// <summary>Timing granularity. Defaults to <c>segment</c> so results include timed segments (Azure's own default is <c>none</c>).</summary>
    public AzureTranscriptionTimestamps? Timestamps { get; set; }

    /// <summary><c>verbatim</c> keeps fillers and false starts, <c>clean</c> removes them. Azure defaults to <c>verbatim</c>.</summary>
    public AzureTranscriptionStyle? TranscribeStyle { get; set; }

    /// <summary>Forces a single language, for example <c>["en"]</c>. Omit for automatic language detection and code switching. Exactly one code.</summary>
    public IReadOnlyList<string>? Locales { get; set; }

    /// <summary>Speaker diarization. Speaker IDs are available in provider metadata.</summary>
    public AzureTranscriptionDiarization? Diarization { get; set; }

    /// <summary>Keyword biasing for names and domain terminology.</summary>
    public AzureTranscriptionPhraseList? PhraseList { get; set; }

    /// <summary>Reads the Speech options out of the picked <c>azure</c> options.</summary>
    internal static AzureTranscriptionModelSpeechOptions From(JsonObject options)
    {
        return new AzureTranscriptionModelSpeechOptions
        {
            Timestamps = options["timestamps"]?.GetValue<string>() switch
            {
                "word" => AzureTranscriptionTimestamps.Word,
                "segment" => AzureTranscriptionTimestamps.Segment,
                "none" => AzureTranscriptionTimestamps.None,
                _ => null,
            },
            TranscribeStyle = options["transcribeStyle"]?.GetValue<string>() switch
            {
                "verbatim" => AzureTranscriptionStyle.Verbatim,
                "clean" => AzureTranscriptionStyle.Clean,
                _ => null,
            },
            Locales = options["locales"] is JsonArray locales
                ? locales.Select(item => item!.GetValue<string>()).ToList()
                : null,
            Diarization = options["diarization"] is JsonObject diarization
                ? new AzureTranscriptionDiarization
                {
                    Enabled = diarization["enabled"]?.GetValue<bool>() ?? false,
                }
                : null,
            PhraseList = options["phraseList"] is JsonObject phraseList
                ? new AzureTranscriptionPhraseList
                {
                    Phrases = (phraseList["phrases"] as JsonArray)
                        ?.Select(item => item!.GetValue<string>())
                        .ToList()
                        ?? [],
                }
                : null,
        };
    }

    /// <summary>Writes the set options into <paramref name="json"/> under their wire names.</summary>
    internal void WriteTo(JsonObject json)
    {
        if (Timestamps is { } timestamps)
        {
            json["timestamps"] = timestamps switch
            {
                AzureTranscriptionTimestamps.Word => "word",
                AzureTranscriptionTimestamps.Segment => "segment",
                _ => "none",
            };
        }

        if (TranscribeStyle is { } style)
        {
            json["transcribeStyle"] = style == AzureTranscriptionStyle.Clean ? "clean" : "verbatim";
        }

        if (Locales is { } locales)
        {
            json["locales"] = new JsonArray(locales.Select(item => (JsonNode?)item).ToArray());
        }

        if (Diarization is { } diarization)
        {
            json["diarization"] = new JsonObject { ["enabled"] = diarization.Enabled };
        }

        if (PhraseList is { } phraseList)
        {
            json["phraseList"] = new JsonObject
            {
                ["phrases"] = new JsonArray(
                    phraseList.Phrases.Select(item => (JsonNode?)item).ToArray()
                ),
            };
        }
    }
}
