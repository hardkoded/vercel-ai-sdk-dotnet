// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Deepgram;

/// <summary>
/// Usage that Deepgram reports for one audio intelligence feature (<c>metadata.summary_info</c>,
/// <c>topics_info</c>, <c>intents_info</c>, <c>sentiment_info</c>). Counts are copied as Deepgram reports them; a
/// count Deepgram does not report as a non-negative integer is left out. Maps to <c>DeepgramFeatureUsage</c>.
/// </summary>
public sealed class DeepgramFeatureUsage
{
    /// <summary>The model that ran the feature.</summary>
    public string? ModelUuid { get; set; }

    /// <summary>Input tokens.</summary>
    public long? InputTokens { get; set; }

    /// <summary>Output tokens.</summary>
    public long? OutputTokens { get; set; }
}

/// <summary>One word with the speaker Deepgram assigned to it (<c>diarize</c>). Maps to <c>DeepgramSpeakerLabel</c>.</summary>
public sealed class DeepgramSpeakerLabel
{
    /// <summary>Index of the audio channel.</summary>
    public int ChannelIndex { get; set; }

    /// <summary>The word.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Start of the word, in seconds.</summary>
    public double StartSecond { get; set; }

    /// <summary>End of the word, in seconds.</summary>
    public double EndSecond { get; set; }

    /// <summary>The speaker.</summary>
    public double Speaker { get; set; }

    /// <summary>Confidence of the speaker assignment.</summary>
    public double? SpeakerConfidence { get; set; }
}

/// <summary>
/// One entity Deepgram detected (<c>detect_entities</c>). <see cref="StartWord"/> and <see cref="EndWord"/> index the
/// channel's words. <see cref="RawValue"/> is the entity as spoken, before formatting, when Deepgram returns it. Maps
/// to <c>DeepgramEntity</c>.
/// </summary>
public sealed class DeepgramEntity
{
    /// <summary>Index of the audio channel.</summary>
    public int ChannelIndex { get; set; }

    /// <summary>Entity label.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Entity value.</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>The entity as spoken.</summary>
    public string? RawValue { get; set; }

    /// <summary>Confidence of the detection.</summary>
    public double? Confidence { get; set; }

    /// <summary>Index of the first word.</summary>
    public double StartWord { get; set; }

    /// <summary>Index of the last word.</summary>
    public double EndWord { get; set; }
}

/// <summary>The summary of a transcription (<c>summarize: 'v2'</c>).</summary>
public sealed class DeepgramSummary
{
    /// <summary>The short summary.</summary>
    public string? Short { get; set; }

    /// <summary>Deepgram's status (<c>success</c> or <c>failure</c>).</summary>
    public string? Result { get; set; }
}

/// <summary>A topic of a segment.</summary>
public sealed class DeepgramTopic
{
    /// <summary>The topic.</summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>Confidence of the topic.</summary>
    public double ConfidenceScore { get; set; }
}

/// <summary>A segment with its topics.</summary>
public sealed class DeepgramTopicSegment
{
    /// <summary>Text of the segment.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Index of the first word.</summary>
    public double StartWord { get; set; }

    /// <summary>Index of the last word.</summary>
    public double EndWord { get; set; }

    /// <summary>The topics of the segment.</summary>
    public List<DeepgramTopic> Topics { get; set; } = [];
}

/// <summary>Topics of a transcription (<c>topics: true</c>).</summary>
public sealed class DeepgramTopics
{
    /// <summary>The segments.</summary>
    public List<DeepgramTopicSegment> Segments { get; set; } = [];
}

/// <summary>An intent of a segment.</summary>
public sealed class DeepgramIntent
{
    /// <summary>The intent.</summary>
    public string Intent { get; set; } = string.Empty;

    /// <summary>Confidence of the intent.</summary>
    public double ConfidenceScore { get; set; }
}

/// <summary>A segment with its intents.</summary>
public sealed class DeepgramIntentSegment
{
    /// <summary>Text of the segment.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Index of the first word.</summary>
    public double StartWord { get; set; }

    /// <summary>Index of the last word.</summary>
    public double EndWord { get; set; }

    /// <summary>The intents of the segment.</summary>
    public List<DeepgramIntent> Intents { get; set; } = [];
}

/// <summary>Intents of a transcription (<c>intents: true</c>).</summary>
public sealed class DeepgramIntents
{
    /// <summary>The segments.</summary>
    public List<DeepgramIntentSegment> Segments { get; set; } = [];
}

/// <summary>A sentiment of a segment.</summary>
public sealed class DeepgramSentimentSegment
{
    /// <summary>Text of the segment.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Index of the first word.</summary>
    public double StartWord { get; set; }

    /// <summary>Index of the last word.</summary>
    public double EndWord { get; set; }

    /// <summary>The sentiment.</summary>
    public string Sentiment { get; set; } = string.Empty;

    /// <summary>Score of the sentiment.</summary>
    public double SentimentScore { get; set; }
}

/// <summary>The average sentiment.</summary>
public sealed class DeepgramSentimentAverage
{
    /// <summary>The sentiment.</summary>
    public string Sentiment { get; set; } = string.Empty;

    /// <summary>Score of the sentiment.</summary>
    public double SentimentScore { get; set; }
}

/// <summary>
/// Sentiments of a transcription (<c>sentiment: true</c>). <see cref="Segments"/> is empty both when Deepgram returned
/// none and when none was readable but the average was.
/// </summary>
public sealed class DeepgramSentiments
{
    /// <summary>The segments.</summary>
    public List<DeepgramSentimentSegment> Segments { get; set; } = [];

    /// <summary>The average sentiment.</summary>
    public DeepgramSentimentAverage? Average { get; set; }
}

/// <summary>An utterance (<c>utterances: true</c>).</summary>
public sealed class DeepgramUtterance
{
    /// <summary>Index of the audio channel.</summary>
    public int ChannelIndex { get; set; }

    /// <summary>Text of the utterance.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Start of the utterance, in seconds.</summary>
    public double StartSecond { get; set; }

    /// <summary>End of the utterance, in seconds.</summary>
    public double EndSecond { get; set; }

    /// <summary>The speaker.</summary>
    public double? Speaker { get; set; }

    /// <summary>Confidence of the utterance.</summary>
    public double? Confidence { get; set; }
}

/// <summary>Per-feature usage of the audio intelligence features.</summary>
public sealed class DeepgramUsage
{
    /// <summary>Usage of the summary.</summary>
    public DeepgramFeatureUsage? Summary { get; set; }

    /// <summary>Usage of the topics.</summary>
    public DeepgramFeatureUsage? Topics { get; set; }

    /// <summary>Usage of the intents.</summary>
    public DeepgramFeatureUsage? Intents { get; set; }

    /// <summary>Usage of the sentiment.</summary>
    public DeepgramFeatureUsage? Sentiment { get; set; }
}

/// <summary>
/// The <c>providerMetadata.deepgram</c> of a transcription result. Each member is set only when Deepgram returned the
/// matching feature. Maps to <c>DeepgramTranscriptionProviderMetadata['deepgram']</c>.
/// </summary>
public sealed class DeepgramTranscriptionProviderMetadata
{
    /// <summary><c>summarize: 'v2'</c>. Either field may be missing.</summary>
    public DeepgramSummary? Summary { get; set; }

    /// <summary><c>topics: true</c>.</summary>
    public DeepgramTopics? Topics { get; set; }

    /// <summary><c>intents: true</c>.</summary>
    public DeepgramIntents? Intents { get; set; }

    /// <summary><c>sentiment: true</c>.</summary>
    public DeepgramSentiments? Sentiments { get; set; }

    /// <summary>
    /// <c>detectEntities: true</c>, for every channel. Empty when a channel returned an empty list and no channel
    /// returned a readable entity.
    /// </summary>
    public List<DeepgramEntity>? Entities { get; set; }

    /// <summary>
    /// <c>diarize: true</c>: every word that carries a speaker, for every channel. Never empty: null both when no
    /// word carries a speaker and when no such word is readable.
    /// </summary>
    public List<DeepgramSpeakerLabel>? SpeakerLabels { get; set; }

    /// <summary><c>utterances: true</c>.</summary>
    public List<DeepgramUtterance>? Utterances { get; set; }

    /// <summary>Per-feature usage of the audio intelligence features.</summary>
    public DeepgramUsage? Usage { get; set; }

    internal bool IsEmpty =>
        Summary is null
        && Topics is null
        && Intents is null
        && Sentiments is null
        && Entities is null
        && SpeakerLabels is null
        && Utterances is null
        && Usage is null;
}

/// <summary>
/// The <c>providerMetadata.deepgram</c> of a live Nova <c>transcript-partial</c> or <c>transcript-final</c> part.
/// <see cref="SpeechFinal"/> is Deepgram's <c>speech_final</c> flag (an utterance boundary). Final parts also carry
/// the <see cref="SpeakerLabels"/> and <see cref="Entities"/> of their <c>Results</c> message, when Deepgram returned
/// them. Maps to <c>DeepgramStreamingTranscriptionProviderMetadata['deepgram']</c>.
/// </summary>
public sealed class DeepgramStreamingTranscriptionProviderMetadata
{
    /// <summary>Deepgram's <c>speech_final</c> flag.</summary>
    public bool SpeechFinal { get; set; }

    /// <summary>The entities of the message.</summary>
    public List<DeepgramEntity>? Entities { get; set; }

    /// <summary>The speaker labels of the message.</summary>
    public List<DeepgramSpeakerLabel>? SpeakerLabels { get; set; }
}

/// <summary>
/// Builds <c>providerMetadata.deepgram</c> from Deepgram responses. Every feature block, and every item of a list, is
/// validated on its own: a missing, null or differently shaped one is left out and never fails the transcription.
/// Maps to <c>deepgram-transcription-provider-metadata.ts</c>.
/// </summary>
internal static class DeepgramTranscriptionProviderMetadataParser
{
    private static readonly JsonSerializerOptions s_json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private static readonly Regex s_underscoreLetter = new(
        "_([a-z])",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    /// <summary>Serializes metadata to the camelCase JSON of <c>providerMetadata.deepgram</c>.</summary>
    internal static JsonElement ToProviderMetadata<T>(T deepgram)
    {
        var inner = JsonSerializer.SerializeToElement(deepgram, s_json);
        return JsonSerializer.SerializeToElement(
            new Dictionary<string, JsonElement> { ["deepgram"] = inner }
        );
    }

    /// <summary>
    /// Builds <c>providerMetadata.deepgram</c> from a pre-recorded <c>/v1/listen</c> response. Null when Deepgram
    /// returned none of the features. Maps to <c>extractDeepgramTranscriptionProviderMetadata</c>.
    /// </summary>
    internal static DeepgramTranscriptionProviderMetadata? ExtractDeepgramTranscriptionProviderMetadata(
        JsonElement rawResponse
    )
    {
        if (!IsRecord(rawResponse))
        {
            return null;
        }

        var results = Prop(rawResponse, "results") is { } r && IsRecord(r) ? r : (JsonElement?)null;
        var metadata =
            Prop(rawResponse, "metadata") is { } m && IsRecord(m) ? m : (JsonElement?)null;
        var content = new DeepgramTranscriptionProviderMetadata();

        // A failed summary can come back with only `result` (or with an explanation in `short`); keep whatever is there.
        var summary = ParseBlock(Prop(results, "summary"), ParseSummary);
        if (summary is not null && (summary.Short is not null || summary.Result is not null))
        {
            content.Summary = summary;
        }

        var topicSegments = ParseSegments(Prop(results, "topics"), ParseTopicSegment);
        if (topicSegments is not null)
        {
            content.Topics = new DeepgramTopics { Segments = topicSegments };
        }

        var intentSegments = ParseSegments(Prop(results, "intents"), ParseIntentSegment);
        if (intentSegments is not null)
        {
            content.Intents = new DeepgramIntents { Segments = intentSegments };
        }

        // A malformed average is left out on its own, and so are malformed segments. A readable average is kept when
        // no segment is, with an empty segment list.
        var sentimentsBlock = Prop(results, "sentiments");
        var sentimentSegments = ParseSegments(sentimentsBlock, ParseSentimentSegment);
        var sentimentAverage =
            sentimentsBlock is { } block && IsRecord(block)
                ? ParseBlock(Prop(block, "average"), ParseSentimentAverage)
                : null;
        if (sentimentSegments is not null || sentimentAverage is not null)
        {
            content.Sentiments = new DeepgramSentiments
            {
                Segments = sentimentSegments ?? [],
                Average = sentimentAverage,
            };
        }

        // Entities and speakers are per channel; the channel is kept on each entry.
        var entities = new List<DeepgramEntity>();
        var entitiesReturned = false;
        var speakerLabels = new List<DeepgramSpeakerLabel>();
        if (Prop(results, "channels") is { ValueKind: JsonValueKind.Array } channels)
        {
            var channelIndex = 0;
            foreach (var channel in channels.EnumerateArray())
            {
                var current = channelIndex++;
                if (
                    !IsRecord(channel)
                    || Prop(channel, "alternatives") is not { ValueKind: JsonValueKind.Array } alts
                    || alts.GetArrayLength() == 0
                    || !IsRecord(alts[0])
                )
                {
                    continue;
                }

                var alternative = alts[0];
                var channelEntities = ParseEntities(Prop(alternative, "entities"), current);
                if (channelEntities is not null)
                {
                    entitiesReturned = true;
                    entities.AddRange(channelEntities);
                }

                var labels = ParseSpeakerLabels(Prop(alternative, "words"), current, word =>
                    Str(word, "word")!
                );
                if (labels is not null)
                {
                    speakerLabels.AddRange(labels);
                }
            }
        }

        if (entitiesReturned)
        {
            content.Entities = entities;
        }

        if (speakerLabels.Count > 0)
        {
            content.SpeakerLabels = speakerLabels;
        }

        var utterances = ParseItems(Prop(results, "utterances"), ParseUtterance);
        if (utterances is not null)
        {
            content.Utterances = utterances;
        }

        var usage = new DeepgramUsage
        {
            Summary = ParseFeatureUsage(Prop(metadata, "summary_info")),
            Topics = ParseFeatureUsage(Prop(metadata, "topics_info")),
            Intents = ParseFeatureUsage(Prop(metadata, "intents_info")),
            Sentiment = ParseFeatureUsage(Prop(metadata, "sentiment_info")),
        };
        if (
            usage.Summary is not null
            || usage.Topics is not null
            || usage.Intents is not null
            || usage.Sentiment is not null
        )
        {
            content.Usage = usage;
        }

        return content.IsEmpty ? null : content;
    }

    /// <summary>
    /// The speaker labels and entities of one live <c>Results</c> message, for the <c>providerMetadata.deepgram</c>
    /// of its transcript part. Fails open like the pre-recorded parser. Maps to
    /// <c>extractDeepgramStreamingResultMetadata</c>.
    /// </summary>
    internal static (
        List<DeepgramEntity>? Entities,
        List<DeepgramSpeakerLabel>? SpeakerLabels
    ) ExtractDeepgramStreamingResultMetadata(JsonElement rawResult, int channelIndex)
    {
        if (!IsRecord(rawResult))
        {
            return (null, null);
        }

        JsonElement? alternative =
            Prop(rawResult, "channel") is { } channel
            && IsRecord(channel)
            && Prop(channel, "alternatives") is { ValueKind: JsonValueKind.Array } alts
            && alts.GetArrayLength() > 0
                ? alts[0]
                : null;
        var words = Prop(alternative, "words");
        // Live results list entities on the message; accept the alternative too.
        var rawEntities = Prop(rawResult, "entities");
        if (rawEntities is null or { ValueKind: JsonValueKind.Null })
        {
            rawEntities = alternative is { } alt && IsRecord(alt) ? Prop(alt, "entities") : null;
        }

        var speakerLabels = ParseSpeakerLabels(words, channelIndex, word =>
            Str(word, "punctuated_word") ?? Str(word, "word")!
        );
        var entities = ParseEntities(rawEntities, channelIndex);
        return (entities, speakerLabels);
    }

    /// <summary>
    /// Deepgram reports features it accepted but did not run (for example an unsupported language) in
    /// <c>metadata.warnings</c>. An <c>unsupported_*</c> entry that names a parameter is kept even without a message,
    /// so a consumer learns the feature did not run. Other entries without a string <c>message</c> are skipped. Maps
    /// to <c>extractDeepgramResponseWarnings</c>.
    /// </summary>
    internal static List<OperationWarning> ExtractDeepgramResponseWarnings(JsonElement rawResponse)
    {
        var result = new List<OperationWarning>();
        if (
            !IsRecord(rawResponse)
            || Prop(rawResponse, "metadata") is not { } metadata
            || !IsRecord(metadata)
            || Prop(metadata, "warnings") is not { ValueKind: JsonValueKind.Array } warnings
        )
        {
            return result;
        }

        foreach (var warning in warnings.EnumerateArray())
        {
            if (!IsRecord(warning))
            {
                continue;
            }

            var message = Str(warning, "message") is { } text
                ? DeepgramWarningText.SanitizeWarningText(text)
                : null;
            var parameter =
                Str(warning, "parameter") is { } name && name.Trim() != string.Empty
                    ? name.Trim()
                    : null;
            if (
                parameter is not null
                && Str(warning, "type") is { } type
                && type.StartsWith("unsupported", StringComparison.Ordinal)
            )
            {
                result.Add(
                    OperationWarning.Unsupported(
                        "providerOptions.deepgram."
                            + DeepgramWarningText.SanitizeWarningText(ToOptionName(parameter)),
                        message
                    )
                );
                continue;
            }

            if (message is null)
            {
                continue;
            }

            result.Add(
                OperationWarning.Other(
                    parameter is not null
                        ? "Deepgram "
                            + DeepgramWarningText.SanitizeWarningText(parameter)
                            + ": "
                            + message
                        : "Deepgram: " + message
                )
            );
        }

        return result;
    }

    private static string ToOptionName(string parameter) =>
        s_underscoreLetter.Replace(parameter, match => match.Groups[1].Value.ToUpperInvariant());

    private static bool IsRecord(JsonElement? value) =>
        value is { ValueKind: JsonValueKind.Object };

    private static JsonElement? Prop(JsonElement? parent, string name) =>
        parent is { ValueKind: JsonValueKind.Object } element
        && element.TryGetProperty(name, out var value)
            ? value
            : null;

    private static string? Str(JsonElement element, string name) =>
        Prop(element, name) is { ValueKind: JsonValueKind.String } value
            ? value.GetStringValue()
            : null;

    // A required string: absent, null or another kind fails.
    private static bool TryStr(JsonElement element, string name, out string value)
    {
        value = Str(element, name)!;
        return value is not null;
    }

    private static bool TryNum(JsonElement element, string name, out double value)
    {
        value = 0;
        return Prop(element, name) is { ValueKind: JsonValueKind.Number } number
            && number.TryGetDouble(out value);
    }

    // `nullish` fields: absent or null is fine, another kind is not.
    private static bool TryNullishNum(JsonElement element, string name, out double? value)
    {
        value = null;
        switch (Prop(element, name))
        {
            case null:
            case { ValueKind: JsonValueKind.Null }:
                return true;
            case { ValueKind: JsonValueKind.Number } number when number.TryGetDouble(out var d):
                value = d;
                return true;
            default:
                return false;
        }
    }

    private static bool TryNullishStr(JsonElement element, string name, out string? value)
    {
        value = null;
        switch (Prop(element, name))
        {
            case null:
            case { ValueKind: JsonValueKind.Null }:
                return true;
            case { ValueKind: JsonValueKind.String } text:
                value = text.GetStringValue();
                return true;
            default:
                return false;
        }
    }

    private static T? ParseBlock<T>(JsonElement? value, Func<JsonElement, T?> parse)
        where T : class =>
        value is null or { ValueKind: JsonValueKind.Null } ? null : parse(value.Value);

    /// <summary>
    /// The well-formed items of a list, each validated on its own so that one malformed item never drops the others.
    /// Null when the value is not a list, or when it has items and none is well formed; an empty list stays empty.
    /// </summary>
    private static List<T>? ParseItems<T>(JsonElement? value, Func<JsonElement, T?> parse)
        where T : class
    {
        if (value is not { ValueKind: JsonValueKind.Array } array)
        {
            return null;
        }

        var items = new List<T>();
        foreach (var item in array.EnumerateArray())
        {
            if (parse(item) is { } parsed)
            {
                items.Add(parsed);
            }
        }

        return array.GetArrayLength() > 0 && items.Count == 0 ? null : items;
    }

    /// <summary>
    /// The segments of a topics, intents or sentiment block. A segment whose inner list has no well-formed item is
    /// dropped with it.
    /// </summary>
    private static List<TSegment>? ParseSegments<TSegment>(
        JsonElement? block,
        Func<JsonElement, TSegment?> read
    )
        where TSegment : class
    {
        if (!IsRecord(block))
        {
            return null;
        }

        var segments = ParseItems(Prop(block, "segments"), read);
        return segments;
    }

    private static DeepgramSummary? ParseSummary(JsonElement value)
    {
        if (
            !IsRecord(value)
            || !TryNullishStr(value, "short", out var shortText)
            || !TryNullishStr(value, "result", out var result)
        )
        {
            return null;
        }

        return new DeepgramSummary { Short = shortText, Result = result };
    }

    private static bool TrySegmentFields(
        JsonElement value,
        out string text,
        out double startWord,
        out double endWord
    )
    {
        startWord = 0;
        endWord = 0;
        text = string.Empty;
        return IsRecord(value)
            && TryStr(value, "text", out text)
            && TryNum(value, "start_word", out startWord)
            && TryNum(value, "end_word", out endWord);
    }

    private static DeepgramTopicSegment? ParseTopicSegment(JsonElement value)
    {
        if (
            !TrySegmentFields(value, out var text, out var start, out var end)
            || Prop(value, "topics") is not { ValueKind: JsonValueKind.Array } rawTopics
        )
        {
            return null;
        }

        // A segment whose own list has items and none well formed is dropped.
        var topics = ParseItems(rawTopics, item =>
            IsRecord(item)
            && TryStr(item, "topic", out var topic)
            && TryNum(item, "confidence_score", out var score)
                ? new DeepgramTopic { Topic = topic, ConfidenceScore = score }
                : null
        );
        return topics is null
            ? null
            : new DeepgramTopicSegment
            {
                Text = text,
                StartWord = start,
                EndWord = end,
                Topics = topics,
            };
    }

    private static DeepgramIntentSegment? ParseIntentSegment(JsonElement value)
    {
        if (
            !TrySegmentFields(value, out var text, out var start, out var end)
            || Prop(value, "intents") is not { ValueKind: JsonValueKind.Array } rawIntents
        )
        {
            return null;
        }

        var intents = ParseItems(rawIntents, item =>
            IsRecord(item)
            && TryStr(item, "intent", out var intent)
            && TryNum(item, "confidence_score", out var score)
                ? new DeepgramIntent { Intent = intent, ConfidenceScore = score }
                : null
        );
        return intents is null
            ? null
            : new DeepgramIntentSegment
            {
                Text = text,
                StartWord = start,
                EndWord = end,
                Intents = intents,
            };
    }

    private static DeepgramSentimentSegment? ParseSentimentSegment(JsonElement value) =>
        TrySegmentFields(value, out var text, out var start, out var end)
        && TryStr(value, "sentiment", out var sentiment)
        && TryNum(value, "sentiment_score", out var score)
            ? new DeepgramSentimentSegment
            {
                Text = text,
                StartWord = start,
                EndWord = end,
                Sentiment = sentiment,
                SentimentScore = score,
            }
            : null;

    private static DeepgramSentimentAverage? ParseSentimentAverage(JsonElement value) =>
        IsRecord(value)
        && TryStr(value, "sentiment", out var sentiment)
        && TryNum(value, "sentiment_score", out var score)
            ? new DeepgramSentimentAverage { Sentiment = sentiment, SentimentScore = score }
            : null;

    private static DeepgramUtterance? ParseUtterance(JsonElement value)
    {
        if (
            !IsRecord(value)
            || !TryStr(value, "transcript", out var transcript)
            || !TryNum(value, "start", out var start)
            || !TryNum(value, "end", out var end)
            || !TryNullishNum(value, "channel", out var channel)
            || !TryNullishNum(value, "speaker", out var speaker)
            || !TryNullishNum(value, "confidence", out var confidence)
        )
        {
            return null;
        }

        return new DeepgramUtterance
        {
            ChannelIndex = (int)(channel ?? 0),
            Text = transcript,
            StartSecond = start,
            EndSecond = end,
            Speaker = speaker,
            Confidence = confidence,
        };
    }

    private static bool IsTokenCount(JsonElement? value, out long count)
    {
        count = 0;
        if (
            value is not { ValueKind: JsonValueKind.Number } number
            || !number.TryGetDouble(out var d)
            || d < 0
            || d != Math.Floor(d)
            || d > 9007199254740991d
        )
        {
            return false;
        }

        count = (long)d;
        return true;
    }

    private static DeepgramFeatureUsage? ParseFeatureUsage(JsonElement? value)
    {
        if (!IsRecord(value))
        {
            return null;
        }

        var usage = new DeepgramFeatureUsage();
        var any = false;
        if (Str(value!.Value, "model_uuid") is { } uuid)
        {
            usage.ModelUuid = uuid;
            any = true;
        }

        if (IsTokenCount(Prop(value, "input_tokens"), out var input))
        {
            usage.InputTokens = input;
            any = true;
        }

        if (IsTokenCount(Prop(value, "output_tokens"), out var output))
        {
            usage.OutputTokens = output;
            any = true;
        }

        return any ? usage : null;
    }

    private static List<DeepgramSpeakerLabel>? ParseSpeakerLabels(
        JsonElement? words,
        int channelIndex,
        Func<JsonElement, string> text
    )
    {
        if (words is not { ValueKind: JsonValueKind.Array } array)
        {
            return null;
        }

        // Only a word with a speaker becomes a label, so the others (every word of a response without diarization)
        // are not validated.
        var carrying = new List<JsonElement>();
        foreach (var word in array.EnumerateArray())
        {
            if (
                IsRecord(word)
                && Prop(word, "speaker") is { } speaker
                && speaker.ValueKind != JsonValueKind.Null
            )
            {
                carrying.Add(word);
            }
        }

        var parsed = new List<DeepgramSpeakerLabel>();
        foreach (var word in carrying)
        {
            if (
                TryStr(word, "word", out _)
                && TryNullishStr(word, "punctuated_word", out _)
                && TryNum(word, "start", out var start)
                && TryNum(word, "end", out var end)
                && TryNum(word, "speaker", out var speakerValue)
                && TryNullishNum(word, "speaker_confidence", out var confidence)
            )
            {
                parsed.Add(
                    new DeepgramSpeakerLabel
                    {
                        ChannelIndex = channelIndex,
                        Text = text(word),
                        StartSecond = start,
                        EndSecond = end,
                        Speaker = speakerValue,
                        SpeakerConfidence = confidence,
                    }
                );
            }
        }

        return parsed.Count > 0 ? parsed : null;
    }

    private static List<DeepgramEntity>? ParseEntities(JsonElement? entities, int channelIndex) =>
        ParseItems(entities, item =>
        {
            // `raw_value` is read apart from the schema, so a malformed one never drops the entity.
            if (
                !IsRecord(item)
                || !TryStr(item, "label", out var label)
                || !TryStr(item, "value", out var value)
                || !TryNullishNum(item, "confidence", out var confidence)
                || !TryNum(item, "start_word", out var startWord)
                || !TryNum(item, "end_word", out var endWord)
            )
            {
                return null;
            }

            return new DeepgramEntity
            {
                ChannelIndex = channelIndex,
                Label = label,
                Value = value,
                RawValue = Str(item, "raw_value"),
                Confidence = confidence,
                StartWord = startWord,
                EndWord = endWord,
            };
        });
}
