// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Deepgram;

/// <summary>Whether Deepgram summarizes the transcript. Maps to the <c>summarize</c> union <c>'v2' | false</c>.</summary>
public enum DeepgramSummarize
{
    /// <summary><c>"v2"</c>: the latest summarization version.</summary>
    V2,

    /// <summary><c>false</c>: no summary.</summary>
    Off,
}

/// <summary>
/// Options for live transcription. Nova models use the <c>/v1/listen</c> WebSocket and Flux models the turn-based
/// <c>/v2/listen</c> WebSocket; each option applies to one of the two and is ignored with a warning on the other. Maps
/// to <c>streaming</c> of <c>DeepgramTranscriptionModelOptions</c>.
/// </summary>
public sealed class DeepgramStreamingOptions
{
    /// <summary>Returns revisable transcripts before a segment is finalized.</summary>
    public bool? InterimResults { get; set; }

    /// <summary>Silence duration in milliseconds that ends a segment. Maps to <c>endpointing</c> as a number.</summary>
    public int? Endpointing { get; set; }

    /// <summary>Disables endpointing. Maps to <c>endpointing: false</c>. Cannot be combined with <see cref="Endpointing"/>.</summary>
    public bool? DisableEndpointing { get; set; }

    /// <summary>Number of interleaved input audio channels. Defaults to one.</summary>
    public int? Channels { get; set; }

    /// <summary>Transcribes each input channel independently.</summary>
    public bool? Multichannel { get; set; }

    /// <summary>Emits speech-start events in raw chunks.</summary>
    public bool? VadEvents { get; set; }

    /// <summary>Silence duration in milliseconds (at least 1000) before an utterance-end event.</summary>
    public int? UtteranceEndMs { get; set; }

    /// <summary>Flux: confidence required to end a turn (0.5 to 1, default 0.7).</summary>
    public double? EotThreshold { get; set; }

    /// <summary>
    /// Flux: confidence required for an early <c>EagerEndOfTurn</c> event (0.3 to 0.9). Enables <c>EagerEndOfTurn</c>
    /// and <c>TurnResumed</c> events.
    /// </summary>
    public double? EagerEotThreshold { get; set; }

    /// <summary>Flux: silence in milliseconds (500 to 60000) that forces the end of a turn.</summary>
    public int? EotTimeoutMs { get; set; }

    /// <summary>
    /// Flux Multilingual (<c>flux-general-multi</c>): language codes that bias detection. Without hints the language
    /// is auto-detected.
    /// </summary>
    public IReadOnlyList<string>? LanguageHints { get; set; }

    internal JsonObject ToJson()
    {
        if (Endpointing is not null && DisableEndpointing == true)
        {
            throw AudioProviderOptionsJson.Invalid(
                "streaming.endpointing",
                "endpointing and disableEndpointing cannot both be set."
            );
        }

        if (Endpointing is < 0)
        {
            throw AudioProviderOptionsJson.Invalid(
                "streaming.endpointing",
                "endpointing must not be negative."
            );
        }

        if (Channels is <= 0)
        {
            throw AudioProviderOptionsJson.Invalid(
                "streaming.channels",
                "channels must be positive."
            );
        }

        if (UtteranceEndMs is < 1000)
        {
            throw AudioProviderOptionsJson.Invalid(
                "streaming.utteranceEndMs",
                "utteranceEndMs must be at least 1000."
            );
        }

        AudioProviderOptionsJson.CheckRange("streaming.eotThreshold", EotThreshold, 0.5, 1);
        AudioProviderOptionsJson.CheckRange(
            "streaming.eagerEotThreshold",
            EagerEotThreshold,
            0.3,
            0.9
        );
        AudioProviderOptionsJson.CheckRange("streaming.eotTimeoutMs", EotTimeoutMs, 500, 60000);
        if (LanguageHints is not null && LanguageHints.Any(hint => hint.Length == 0))
        {
            throw AudioProviderOptionsJson.Invalid(
                "streaming.languageHints",
                "languageHints must not contain an empty code."
            );
        }

        var json = new JsonObject();
        if (InterimResults is { } interimResults)
        {
            json["interimResults"] = interimResults;
        }

        if (Endpointing is { } endpointing)
        {
            json["endpointing"] = endpointing;
        }
        else if (DisableEndpointing == true)
        {
            json["endpointing"] = false;
        }

        if (Channels is { } channels)
        {
            json["channels"] = channels;
        }

        if (Multichannel is { } multichannel)
        {
            json["multichannel"] = multichannel;
        }

        if (VadEvents is { } vadEvents)
        {
            json["vadEvents"] = vadEvents;
        }

        if (UtteranceEndMs is { } utteranceEndMs)
        {
            json["utteranceEndMs"] = utteranceEndMs;
        }

        if (EotThreshold is { } eotThreshold)
        {
            json["eotThreshold"] = eotThreshold;
        }

        if (EagerEotThreshold is { } eagerEotThreshold)
        {
            json["eagerEotThreshold"] = eagerEotThreshold;
        }

        if (EotTimeoutMs is { } eotTimeoutMs)
        {
            json["eotTimeoutMs"] = eotTimeoutMs;
        }

        if (LanguageHints is not null)
        {
            json["languageHints"] = AudioProviderOptionsJson.Strings(LanguageHints);
        }

        return json;
    }
}

/// <summary>
/// Deepgram transcription options. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>DeepgramTranscriptionModelOptions</c> of <c>deepgram-transcription-model-options.ts</c>.
/// </summary>
public sealed class DeepgramTranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Language of the audio. If not set, Deepgram defaults to English. Use <see cref="DetectLanguage"/> to detect it.
    /// </summary>
    public string? Language { get; set; }

    /// <summary>Whether Deepgram detects the language of the audio.</summary>
    public bool? DetectLanguage { get; set; }

    /// <summary>Whether to format written-out numbers, dates and times.</summary>
    public bool? SmartFormat { get; set; }

    /// <summary>Whether to add punctuation to the transcript.</summary>
    public bool? Punctuate { get; set; }

    /// <summary>Whether to format the transcript into paragraphs.</summary>
    public bool? Paragraphs { get; set; }

    /// <summary>Whether to generate a summary of the transcript.</summary>
    public DeepgramSummarize? Summarize { get; set; }

    /// <summary>Whether to identify topics in the transcript.</summary>
    public bool? Topics { get; set; }

    /// <summary>Whether to identify intents in the transcript.</summary>
    public bool? Intents { get; set; }

    /// <summary>Whether to analyze sentiment in the transcript.</summary>
    public bool? Sentiment { get; set; }

    /// <summary>Whether to detect and tag named entities in the transcript.</summary>
    public bool? DetectEntities { get; set; }

    /// <summary>Terms or patterns to redact from the transcript.</summary>
    public IReadOnlyList<string>? Redact { get; set; }

    /// <summary>Find and replace terms in the transcript, as <c>find:replacement</c>.</summary>
    public string? Replace { get; set; }

    /// <summary>Term or phrase to search for in the transcript.</summary>
    public string? Search { get; set; }

    /// <summary>
    /// Key terms to boost recognition of. Each entry is sent as a separate <c>keyterm</c> parameter. Empty entries are
    /// skipped.
    /// </summary>
    public IReadOnlyList<string>? Keyterm { get; set; }

    /// <summary>Whether to identify different speakers in the audio.</summary>
    public bool? Diarize { get; set; }

    /// <summary>Whether to segment the transcript into utterances.</summary>
    public bool? Utterances { get; set; }

    /// <summary>Minimum duration of silence in seconds that triggers a new utterance.</summary>
    public double? UttSplit { get; set; }

    /// <summary>Whether to include filler words such as um and uh in the transcript.</summary>
    public bool? FillerWords { get; set; }

    /// <summary>Opts out requests from the Deepgram Model Improvement Program.</summary>
    public bool? MipOptOut { get; set; }

    /// <summary>
    /// Stores <c>[REDACTED]</c> in Deepgram's usage records in place of the user-supplied text parameters such as
    /// <c>keyterm</c>, <c>replace</c> and <c>search</c>. Does not change the transcription or the response.
    /// </summary>
    public bool? RedactUsage { get; set; }

    /// <summary>Options for live transcription.</summary>
    public DeepgramStreamingOptions? Streaming { get; set; }

    /// <summary>Validates the options and returns them under <c>deepgram</c>. Options that are not set are omitted.</summary>
    /// <exception cref="Vercel.AI.Operations.InvalidArgumentException">An option has a value Deepgram does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Language is not null)
        {
            json["language"] = Language;
        }

        if (DetectLanguage is { } detectLanguage)
        {
            json["detectLanguage"] = detectLanguage;
        }

        if (SmartFormat is { } smartFormat)
        {
            json["smartFormat"] = smartFormat;
        }

        if (Punctuate is { } punctuate)
        {
            json["punctuate"] = punctuate;
        }

        if (Paragraphs is { } paragraphs)
        {
            json["paragraphs"] = paragraphs;
        }

        if (Summarize is { } summarize)
        {
            json["summarize"] = summarize == DeepgramSummarize.V2 ? "v2" : false;
        }

        if (Topics is { } topics)
        {
            json["topics"] = topics;
        }

        if (Intents is { } intents)
        {
            json["intents"] = intents;
        }

        if (Sentiment is { } sentiment)
        {
            json["sentiment"] = sentiment;
        }

        if (DetectEntities is { } detectEntities)
        {
            json["detectEntities"] = detectEntities;
        }

        if (Redact is not null)
        {
            json["redact"] = AudioProviderOptionsJson.Strings(Redact);
        }

        if (Replace is not null)
        {
            json["replace"] = Replace;
        }

        if (Search is not null)
        {
            json["search"] = Search;
        }

        if (Keyterm is not null)
        {
            json["keyterm"] = AudioProviderOptionsJson.Strings(Keyterm);
        }

        if (Diarize is { } diarize)
        {
            json["diarize"] = diarize;
        }

        if (Utterances is { } utterances)
        {
            json["utterances"] = utterances;
        }

        if (UttSplit is { } uttSplit)
        {
            json["uttSplit"] = uttSplit;
        }

        if (FillerWords is { } fillerWords)
        {
            json["fillerWords"] = fillerWords;
        }

        if (MipOptOut is { } mipOptOut)
        {
            json["mipOptOut"] = mipOptOut;
        }

        if (RedactUsage is { } redactUsage)
        {
            json["redactUsage"] = redactUsage;
        }

        if (Streaming is { } streaming)
        {
            json["streaming"] = streaming.ToJson();
        }

        return AudioProviderOptionsJson.Under("deepgram", json);
    }
}
