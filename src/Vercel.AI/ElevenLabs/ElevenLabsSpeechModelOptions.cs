// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.ElevenLabs;

/// <summary>Whether the text is normalized before it is spoken. Maps to the <c>applyTextNormalization</c> enum.</summary>
public enum ElevenLabsTextNormalization
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>on</c>.</summary>
    On,

    /// <summary><c>off</c>.</summary>
    Off,
}

/// <summary>Voice settings of a speech request. Maps to <c>voiceSettings</c>.</summary>
public sealed class ElevenLabsVoiceSettings
{
    /// <summary>Stability of the voice, between 0 and 1.</summary>
    public double? Stability { get; set; }

    /// <summary>Similarity boost, between 0 and 1.</summary>
    public double? SimilarityBoost { get; set; }

    /// <summary>Style exaggeration, between 0 and 1.</summary>
    public double? Style { get; set; }

    /// <summary>Whether to boost the similarity to the speaker.</summary>
    public bool? UseSpeakerBoost { get; set; }
}

/// <summary>A pronunciation dictionary to apply. Maps to an entry of <c>pronunciationDictionaryLocators</c>.</summary>
public sealed class ElevenLabsPronunciationDictionaryLocator
{
    /// <summary>The ID of the pronunciation dictionary.</summary>
    public string PronunciationDictionaryId { get; set; } = string.Empty;

    /// <summary>The version of the dictionary. The latest version is used when it is not set.</summary>
    public string? VersionId { get; set; }
}

/// <summary>Options for streaming speech over the WebSocket. Maps to <c>streaming</c> of <c>ElevenLabsSpeechModelOptions</c>.</summary>
public sealed class ElevenLabsSpeechStreamingOptions
{
    /// <summary>Whether the server decides when to generate audio.</summary>
    public bool? AutoMode { get; set; }

    /// <summary>The number of characters to buffer before each audio chunk. Each value is between 50 and 500.</summary>
    public IReadOnlyList<double>? ChunkLengthSchedule { get; set; }

    /// <summary>Whether SSML is parsed.</summary>
    public bool? EnableSsmlParsing { get; set; }

    /// <summary>Seconds of inactivity (1 to 180) before the socket closes.</summary>
    public int? InactivityTimeout { get; set; }

    /// <summary>A native <c>output_format</c> such as <c>mp3_44100_192</c>, overriding the output format of the request.</summary>
    public string? OutputFormat { get; set; }

    /// <summary>Whether to sync the alignment with the audio.</summary>
    public bool? SyncAlignment { get; set; }
}

/// <summary>Voice settings of a dialogue. Maps to <c>dialogue.voiceSettings</c>.</summary>
public sealed class ElevenLabsDialogueVoiceSettings
{
    /// <summary>Stability of the voices, between 0 and 1.</summary>
    public double? Stability { get; set; }
}

/// <summary>Options for streaming a dialogue between several voices. Maps to <c>dialogue</c>.</summary>
public sealed class ElevenLabsDialogueOptions
{
    /// <summary>The voice IDs of the speakers, one to ten.</summary>
    public IReadOnlyList<string> Voices { get; set; } = [];

    /// <summary>Voice settings shared by the speakers.</summary>
    public ElevenLabsDialogueVoiceSettings? VoiceSettings { get; set; }
}

/// <summary>One line of a dialogue. Maps to an entry of <c>inputs</c>.</summary>
public sealed class ElevenLabsDialogueInput
{
    /// <summary>The text of the line.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>The voice that speaks the line.</summary>
    public string VoiceId { get; set; } = string.Empty;
}

/// <summary>A range of a song in milliseconds. Maps to a time range of <c>compositionPlan</c>.</summary>
public sealed class ElevenLabsTimeRange
{
    /// <summary>The start in milliseconds. Maps to <c>start_ms</c>.</summary>
    public int StartMs { get; set; }

    /// <summary>The end in milliseconds. Maps to <c>end_ms</c>.</summary>
    public int EndMs { get; set; }

    internal JsonObject ToJson() => new() { ["start_ms"] = StartMs, ["end_ms"] = EndMs };
}

/// <summary>A chunk of a chunked composition plan. It is either an <see cref="ElevenLabsGenerationChunk"/> or an <see cref="ElevenLabsAudioRefChunk"/>.</summary>
public abstract class ElevenLabsCompositionChunk
{
    internal ElevenLabsCompositionChunk() { }

    internal abstract JsonObject ToJson();
}

/// <summary>A chunk that reuses a range of an existing song. Maps to <c>audioRefChunk</c>.</summary>
public sealed class ElevenLabsAudioRefChunk : ElevenLabsCompositionChunk
{
    /// <summary>The ID of the song. Maps to <c>song_id</c>.</summary>
    public string SongId { get; set; } = string.Empty;

    /// <summary>The range of the song.</summary>
    public ElevenLabsTimeRange Range { get; set; } = new();

    internal override JsonObject ToJson() =>
        new() { ["song_id"] = SongId, ["range"] = Range.ToJson() };
}

/// <summary>How closely a chunk follows its context. Maps to the <c>context_adherence</c> enum.</summary>
public enum ElevenLabsContextAdherence
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,
}

/// <summary>How strongly a chunk follows its conditioning reference. Maps to the <c>condition_strength</c> enum.</summary>
public enum ElevenLabsConditionStrength
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>xhigh</c>.</summary>
    Xhigh,
}

/// <summary>A chunk of generated music. Maps to <c>generationChunk</c>.</summary>
public sealed class ElevenLabsGenerationChunk : ElevenLabsCompositionChunk
{
    /// <summary>The prompt of the chunk.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>The duration in milliseconds, between 3000 and 120000. Maps to <c>duration_ms</c>.</summary>
    public int DurationMs { get; set; }

    /// <summary>Styles to include. Maps to <c>positive_styles</c>.</summary>
    public IReadOnlyList<string> PositiveStyles { get; set; } = [];

    /// <summary>Styles to avoid. Maps to <c>negative_styles</c>.</summary>
    public IReadOnlyList<string>? NegativeStyles { get; set; }

    /// <summary>How closely the chunk follows its context. Maps to <c>context_adherence</c>.</summary>
    public ElevenLabsContextAdherence? ContextAdherence { get; set; }

    /// <summary>A range of a song that conditions the chunk. Maps to <c>conditioning_ref</c>.</summary>
    public ElevenLabsAudioRefChunk? ConditioningRef { get; set; }

    /// <summary>How strongly the chunk follows <see cref="ConditioningRef"/>. Maps to <c>condition_strength</c>.</summary>
    public ElevenLabsConditionStrength? ConditionStrength { get; set; }

    internal override JsonObject ToJson()
    {
        var json = new JsonObject
        {
            ["text"] = Text,
            ["duration_ms"] = DurationMs,
            ["positive_styles"] = AudioProviderOptionsJson.Strings(PositiveStyles),
        };
        json.Set("negative_styles", NegativeStyles);
        json.Set("context_adherence", ContextAdherence?.ToString().ToLowerInvariant());
        if (ConditioningRef is { } reference)
        {
            json["conditioning_ref"] = reference.ToJson();
        }

        json.Set("condition_strength", ConditionStrength?.ToString().ToLowerInvariant());
        return json;
    }
}

/// <summary>The part of a song a section is derived from. Maps to <c>source_from</c>.</summary>
public sealed class ElevenLabsSectionSource
{
    /// <summary>The ID of the song. Maps to <c>song_id</c>.</summary>
    public string SongId { get; set; } = string.Empty;

    /// <summary>The range to use.</summary>
    public ElevenLabsTimeRange Range { get; set; } = new();

    /// <summary>Ranges to leave out. Maps to <c>negative_ranges</c>.</summary>
    public IReadOnlyList<ElevenLabsTimeRange>? NegativeRanges { get; set; }
}

/// <summary>A section of a <c>music_v1</c> composition plan. Maps to an entry of <c>sections</c>.</summary>
public sealed class ElevenLabsCompositionSection
{
    /// <summary>The name of the section, 1 to 100 characters. Maps to <c>section_name</c>.</summary>
    public string SectionName { get; set; } = string.Empty;

    /// <summary>Styles to include in the section. Maps to <c>positive_local_styles</c>.</summary>
    public IReadOnlyList<string> PositiveLocalStyles { get; set; } = [];

    /// <summary>Styles to avoid in the section. Maps to <c>negative_local_styles</c>.</summary>
    public IReadOnlyList<string> NegativeLocalStyles { get; set; } = [];

    /// <summary>The duration in milliseconds, between 3000 and 120000. Maps to <c>duration_ms</c>.</summary>
    public int DurationMs { get; set; }

    /// <summary>The lyric lines, up to 30 of at most 200 characters.</summary>
    public IReadOnlyList<string> Lines { get; set; } = [];

    /// <summary>The part of a song the section is derived from. Maps to <c>source_from</c>.</summary>
    public ElevenLabsSectionSource? SourceFrom { get; set; }
}

/// <summary>
/// A composition plan sent in place of the prompt: either a <c>music_v1</c> plan (global styles and
/// <see cref="Sections"/>) or a chunked plan (<see cref="Chunks"/>). Maps to <c>compositionPlanSchema</c>.
/// </summary>
public sealed class ElevenLabsCompositionPlan
{
    /// <summary>Styles to include in the whole song. Maps to <c>positive_global_styles</c>.</summary>
    public IReadOnlyList<string> PositiveGlobalStyles { get; set; } = [];

    /// <summary>Styles to avoid in the whole song. Maps to <c>negative_global_styles</c>.</summary>
    public IReadOnlyList<string> NegativeGlobalStyles { get; set; } = [];

    /// <summary>The sections of a <c>music_v1</c> plan.</summary>
    public IReadOnlyList<ElevenLabsCompositionSection>? Sections { get; set; }

    /// <summary>The chunks of a <c>music_v2</c> and later plan. Cannot be combined with <see cref="Sections"/>.</summary>
    public IReadOnlyList<ElevenLabsCompositionChunk>? Chunks { get; set; }

    internal JsonObject ToJson()
    {
        if (Sections is not null && Chunks is not null)
        {
            throw AudioProviderOptionsJson.Invalid(
                "compositionPlan",
                "a composition plan has sections or chunks, not both."
            );
        }

        var json = new JsonObject();
        if (Chunks is not null)
        {
            var chunks = new JsonArray();
            foreach (var chunk in Chunks)
            {
                chunks.Add(chunk.ToJson());
            }

            json["chunks"] = chunks;
            return json;
        }

        json["positive_global_styles"] = AudioProviderOptionsJson.Strings(PositiveGlobalStyles);
        json["negative_global_styles"] = AudioProviderOptionsJson.Strings(NegativeGlobalStyles);
        var sections = new JsonArray();
        foreach (var section in Sections ?? [])
        {
            var sectionJson = new JsonObject
            {
                ["section_name"] = section.SectionName,
                ["positive_local_styles"] = AudioProviderOptionsJson.Strings(
                    section.PositiveLocalStyles
                ),
                ["negative_local_styles"] = AudioProviderOptionsJson.Strings(
                    section.NegativeLocalStyles
                ),
                ["duration_ms"] = section.DurationMs,
                ["lines"] = AudioProviderOptionsJson.Strings(section.Lines),
            };
            if (section.SourceFrom is { } source)
            {
                var sourceJson = new JsonObject
                {
                    ["song_id"] = source.SongId,
                    ["range"] = source.Range.ToJson(),
                };
                if (source.NegativeRanges is not null)
                {
                    var negatives = new JsonArray();
                    foreach (var range in source.NegativeRanges)
                    {
                        negatives.Add(range.ToJson());
                    }

                    sourceJson["negative_ranges"] = negatives;
                }

                sectionJson["source_from"] = sourceJson;
            }

            sections.Add(sectionJson);
        }

        json["sections"] = sections;
        return json;
    }
}

/// <summary>
/// ElevenLabs speech options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>ElevenLabsSpeechModelOptions</c> of
/// <c>elevenlabs-speech-model-options.ts</c>. Unknown keys of a raw dictionary are ignored when validating, like zod.
/// </summary>
public sealed class ElevenLabsSpeechModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Returns speech character alignment or music lyric word timestamps.</summary>
    public bool? WithTimestamps { get; set; }

    /// <summary>The language of the text, as an ISO 639-1 code.</summary>
    public string? LanguageCode { get; set; }

    /// <summary>Voice settings of the request.</summary>
    public ElevenLabsVoiceSettings? VoiceSettings { get; set; }

    /// <summary>Up to three pronunciation dictionaries to apply.</summary>
    public IReadOnlyList<ElevenLabsPronunciationDictionaryLocator>? PronunciationDictionaryLocators { get; set; }

    /// <summary>The seed for deterministic output, between 0 and 4294967295.</summary>
    public long? Seed { get; set; }

    /// <summary>The text that came before this request.</summary>
    public string? PreviousText { get; set; }

    /// <summary>The text that comes after this request.</summary>
    public string? NextText { get; set; }

    /// <summary>Up to three request IDs of the audio that came before.</summary>
    public IReadOnlyList<string>? PreviousRequestIds { get; set; }

    /// <summary>Up to three request IDs of the audio that comes after.</summary>
    public IReadOnlyList<string>? NextRequestIds { get; set; }

    /// <summary>Whether the text is normalized before it is spoken.</summary>
    public ElevenLabsTextNormalization? ApplyTextNormalization { get; set; }

    /// <summary>Whether the text is normalized for its language.</summary>
    public bool? ApplyLanguageTextNormalization { get; set; }

    /// <summary>Whether ElevenLabs logs the request. Disable it for zero retention.</summary>
    public bool? EnableLogging { get; set; }

    /// <summary>Options for streaming speech over the WebSocket.</summary>
    public ElevenLabsSpeechStreamingOptions? Streaming { get; set; }

    /// <summary>Options for streaming a dialogue between several voices.</summary>
    public ElevenLabsDialogueOptions? Dialogue { get; set; }

    /// <summary>The lines of a dialogue, each with its own voice.</summary>
    public IReadOnlyList<ElevenLabsDialogueInput>? Inputs { get; set; }

    /// <summary>The length of generated music in milliseconds, between 3000 and 600000.</summary>
    public int? MusicLengthMs { get; set; }

    /// <summary>Whether generated music has no vocals.</summary>
    public bool? ForceInstrumental { get; set; }

    /// <summary>A composition plan sent in place of the prompt.</summary>
    public ElevenLabsCompositionPlan? CompositionPlan { get; set; }

    /// <summary>The duration of a sound effect in seconds, between 0.5 and 30.</summary>
    public double? DurationSeconds { get; set; }

    /// <summary>How closely a sound effect follows the prompt, between 0 and 1.</summary>
    public double? PromptInfluence { get; set; }

    /// <summary>Whether a sound effect loops smoothly.</summary>
    public bool? Loop { get; set; }

    /// <summary>Validates the options and returns them under <c>elevenlabs</c>. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentError">An option has the wrong shape or is out of range.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        json.Set("withTimestamps", WithTimestamps);
        json.Set("languageCode", LanguageCode);
        if (VoiceSettings is { } voice)
        {
            var voiceJson = new JsonObject();
            voiceJson.Set("stability", voice.Stability);
            voiceJson.Set("similarityBoost", voice.SimilarityBoost);
            voiceJson.Set("style", voice.Style);
            voiceJson.Set("useSpeakerBoost", voice.UseSpeakerBoost);
            json["voiceSettings"] = voiceJson;
        }

        if (PronunciationDictionaryLocators is not null)
        {
            var locators = new JsonArray();
            foreach (var locator in PronunciationDictionaryLocators)
            {
                var locatorJson = new JsonObject
                {
                    ["pronunciationDictionaryId"] = locator.PronunciationDictionaryId,
                };
                locatorJson.Set("versionId", locator.VersionId);
                locators.Add(locatorJson);
            }

            json["pronunciationDictionaryLocators"] = locators;
        }

        if (Seed is { } seed)
        {
            json["seed"] = seed;
        }

        json.Set("previousText", PreviousText);
        json.Set("nextText", NextText);
        json.Set("previousRequestIds", PreviousRequestIds);
        json.Set("nextRequestIds", NextRequestIds);
        json.Set("applyTextNormalization", ApplyTextNormalization?.ToString().ToLowerInvariant());
        json.Set("applyLanguageTextNormalization", ApplyLanguageTextNormalization);
        json.Set("enableLogging", EnableLogging);
        if (Streaming is { } streaming)
        {
            var streamingJson = new JsonObject();
            streamingJson.Set("autoMode", streaming.AutoMode);
            if (streaming.ChunkLengthSchedule is not null)
            {
                var schedule = new JsonArray();
                foreach (var length in streaming.ChunkLengthSchedule)
                {
                    schedule.Add(JsonValue.Create(length));
                }

                streamingJson["chunkLengthSchedule"] = schedule;
            }

            streamingJson.Set("enableSsmlParsing", streaming.EnableSsmlParsing);
            streamingJson.Set("inactivityTimeout", streaming.InactivityTimeout);
            streamingJson.Set("outputFormat", streaming.OutputFormat);
            streamingJson.Set("syncAlignment", streaming.SyncAlignment);
            json["streaming"] = streamingJson;
        }

        if (Dialogue is { } dialogue)
        {
            var dialogueJson = new JsonObject
            {
                ["voices"] = AudioProviderOptionsJson.Strings(dialogue.Voices),
            };
            if (dialogue.VoiceSettings is { } dialogueVoice)
            {
                var settings = new JsonObject();
                settings.Set("stability", dialogueVoice.Stability);
                dialogueJson["voiceSettings"] = settings;
            }

            json["dialogue"] = dialogueJson;
        }

        if (Inputs is not null)
        {
            var inputs = new JsonArray();
            foreach (var input in Inputs)
            {
                inputs.Add(new JsonObject { ["text"] = input.Text, ["voiceId"] = input.VoiceId });
            }

            json["inputs"] = inputs;
        }

        json.Set("musicLengthMs", MusicLengthMs);
        json.Set("forceInstrumental", ForceInstrumental);
        if (CompositionPlan is { } plan)
        {
            json["compositionPlan"] = plan.ToJson();
        }

        json.Set("durationSeconds", DurationSeconds);
        json.Set("promptInfluence", PromptInfluence);
        json.Set("loop", Loop);

        var options = AudioProviderOptionsJson.Under("elevenlabs", json);
        Validate(JsonSerializer.SerializeToElement(options));
        return options;
    }

    private const string Parameter = "providerOptions.elevenlabs";

    private static readonly string[] Levels = ["low", "medium", "high"];

    private static readonly string[] ConditionStrengths = ["low", "medium", "high", "xhigh"];

    private static readonly string[] TextNormalizations = ["auto", "on", "off"];

    /// <summary>Validates the <c>elevenlabs</c> entry of the provider options. Maps to <c>parseProviderOptions</c> with <c>elevenLabsSpeechModelOptionsSchema</c>.</summary>
    /// <exception cref="InvalidArgumentError">An option has the wrong shape or is out of range.</exception>
    internal static void Validate(JsonElement? providerOptions)
    {
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } bag
            || !bag.TryGetProperty("elevenlabs", out var options)
            || options.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        )
        {
            return;
        }

        if (options.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("elevenlabs", "expected an object");
        }

        Boolean(options, "withTimestamps");
        Text(options, "languageCode", 0);
        if (Optional(options, "voiceSettings", out var voiceSettings))
        {
            Object(voiceSettings, "voiceSettings");
            Number(voiceSettings, "stability", "voiceSettings.stability", 0, 1);
            Number(voiceSettings, "similarityBoost", "voiceSettings.similarityBoost", 0, 1);
            Number(voiceSettings, "style", "voiceSettings.style", 0, 1);
            Boolean(voiceSettings, "useSpeakerBoost", "voiceSettings.useSpeakerBoost");
        }

        if (Optional(options, "pronunciationDictionaryLocators", out var locators))
        {
            foreach (var locator in Array(locators, "pronunciationDictionaryLocators", 0, 3))
            {
                Object(locator, "pronunciationDictionaryLocators[]");
                Required(locator, "pronunciationDictionaryId", "pronunciationDictionaryLocators[]");
                Text(locator, "pronunciationDictionaryId", 0, "pronunciationDictionaryLocators[]");
                Text(locator, "versionId", 0, "pronunciationDictionaryLocators[]");
            }
        }

        Number(options, "seed", "seed", 0, 4294967295);
        Text(options, "previousText", 0);
        Text(options, "nextText", 0);
        Strings(options, "previousRequestIds", 3);
        Strings(options, "nextRequestIds", 3);
        if (Optional(options, "applyTextNormalization", out var normalization))
        {
            OneOf(normalization, "applyTextNormalization", TextNormalizations);
        }

        Boolean(options, "applyLanguageTextNormalization");
        Boolean(options, "enableLogging");
        ValidateStreaming(options);
        ValidateDialogue(options);
        ValidateInputs(options);
        Integer(options, "musicLengthMs", "musicLengthMs", 3000, 600000);
        Boolean(options, "forceInstrumental");
        if (Optional(options, "compositionPlan", out var plan))
        {
            ValidateCompositionPlan(plan);
        }

        Number(options, "durationSeconds", "durationSeconds", 0.5, 30);
        Number(options, "promptInfluence", "promptInfluence", 0, 1);
        Boolean(options, "loop");
    }

    private static void ValidateStreaming(JsonElement options)
    {
        if (!Optional(options, "streaming", out var streaming))
        {
            return;
        }

        Object(streaming, "streaming");
        Boolean(streaming, "autoMode", "streaming.autoMode");
        if (Optional(streaming, "chunkLengthSchedule", out var schedule))
        {
            foreach (var item in Array(schedule, "streaming.chunkLengthSchedule", 1, null))
            {
                InRange(item, "streaming.chunkLengthSchedule[]", 50, 500, false);
            }
        }

        Boolean(streaming, "enableSsmlParsing", "streaming.enableSsmlParsing");
        Integer(streaming, "inactivityTimeout", "streaming.inactivityTimeout", 1, 180);
        Text(streaming, "outputFormat", 1, "streaming");
        Boolean(streaming, "syncAlignment", "streaming.syncAlignment");
    }

    private static void ValidateDialogue(JsonElement options)
    {
        if (!Optional(options, "dialogue", out var dialogue))
        {
            return;
        }

        Object(dialogue, "dialogue");
        Required(dialogue, "voices", "dialogue");
        foreach (var voice in Array(dialogue.GetProperty("voices"), "dialogue.voices", 1, 10))
        {
            if (voice.ValueKind != JsonValueKind.String || voice.GetStringValue()!.Length == 0)
            {
                throw Invalid("dialogue.voices[]", "expected a non-empty string");
            }
        }

        if (Optional(dialogue, "voiceSettings", out var voiceSettings))
        {
            Object(voiceSettings, "dialogue.voiceSettings");
            Number(voiceSettings, "stability", "dialogue.voiceSettings.stability", 0, 1);
        }
    }

    private static void ValidateInputs(JsonElement options)
    {
        if (!Optional(options, "inputs", out var inputs))
        {
            return;
        }

        foreach (var input in Array(inputs, "inputs", 1, null))
        {
            Object(input, "inputs[]");
            Required(input, "text", "inputs[]");
            Required(input, "voiceId", "inputs[]");
            Text(input, "text", 1, "inputs[]");
            Text(input, "voiceId", 1, "inputs[]");
        }
    }

    /// <summary>Maps to <c>compositionPlanSchema</c>: a <c>music_v1</c> prompt plan or a chunked plan.</summary>
    private static void ValidateCompositionPlan(JsonElement plan)
    {
        Object(plan, "compositionPlan");
        if (plan.TryGetProperty("sections", out _) || !plan.TryGetProperty("chunks", out _))
        {
            ValidateMusicPrompt(plan);
        }
        else
        {
            ValidateChunkedPlan(plan);
        }
    }

    private static void ValidateMusicPrompt(JsonElement plan)
    {
        Styles(plan, "positive_global_styles", true);
        Styles(plan, "negative_global_styles", true);
        Required(plan, "sections", "compositionPlan");
        foreach (
            var section in Array(plan.GetProperty("sections"), "compositionPlan.sections", 0, null)
        )
        {
            const string at = "compositionPlan.sections[]";
            Object(section, at);
            Required(section, "section_name", at);
            Text(section, "section_name", 1, at, 100);
            Styles(section, "positive_local_styles", true);
            Styles(section, "negative_local_styles", true);
            Required(section, "duration_ms", at);
            Integer(section, "duration_ms", at + ".duration_ms", 3000, 120000);
            Required(section, "lines", at);
            var lines = Array(section.GetProperty("lines"), at + ".lines", 0, 30);
            foreach (var line in lines)
            {
                if (line.ValueKind != JsonValueKind.String || line.GetStringValue()!.Length > 200)
                {
                    throw Invalid(at + ".lines[]", "expected a string of at most 200 characters");
                }
            }

            if (Optional(section, "source_from", out var source))
            {
                Object(source, at + ".source_from");
                Required(source, "song_id", at + ".source_from");
                Text(source, "song_id", 0, at + ".source_from");
                Required(source, "range", at + ".source_from");
                TimeRange(source.GetProperty("range"), at + ".source_from.range");
                if (Optional(source, "negative_ranges", out var negatives))
                {
                    foreach (
                        var range in Array(negatives, at + ".source_from.negative_ranges", 0, null)
                    )
                    {
                        TimeRange(range, at + ".source_from.negative_ranges[]");
                    }
                }
            }
        }
    }

    private static void ValidateChunkedPlan(JsonElement plan)
    {
        foreach (var chunk in Array(plan.GetProperty("chunks"), "compositionPlan.chunks", 0, null))
        {
            const string at = "compositionPlan.chunks[]";
            Object(chunk, at);

            // z.union([generationChunk, audioRefChunk]): a chunk is one or the other.
            if (chunk.TryGetProperty("song_id", out _) && !chunk.TryGetProperty("text", out _))
            {
                AudioRefChunk(chunk, at);
                continue;
            }

            Required(chunk, "text", at);
            Text(chunk, "text", 0, at);
            Required(chunk, "duration_ms", at);
            Integer(chunk, "duration_ms", at + ".duration_ms", 3000, 120000);
            Styles(chunk, "positive_styles", true);
            Styles(chunk, "negative_styles", false);
            if (Optional(chunk, "context_adherence", out var adherence))
            {
                OneOf(adherence, at + ".context_adherence", Levels);
            }

            if (Optional(chunk, "conditioning_ref", out var reference))
            {
                AudioRefChunk(reference, at + ".conditioning_ref");
            }

            if (Optional(chunk, "condition_strength", out var strength))
            {
                OneOf(strength, at + ".condition_strength", ConditionStrengths);
            }
        }
    }

    private static void AudioRefChunk(JsonElement chunk, string at)
    {
        Object(chunk, at);
        Required(chunk, "song_id", at);
        Text(chunk, "song_id", 0, at);
        Required(chunk, "range", at);
        TimeRange(chunk.GetProperty("range"), at + ".range");
    }

    private static void TimeRange(JsonElement range, string at)
    {
        Object(range, at);
        Required(range, "start_ms", at);
        Required(range, "end_ms", at);
        Integer(range, "start_ms", at + ".start_ms", 0, null);
        Integer(range, "end_ms", at + ".end_ms", 0, null);
    }

    private static void Styles(JsonElement parent, string name, bool required)
    {
        if (required)
        {
            Required(parent, name, "compositionPlan");
        }

        if (!Optional(parent, name, out var styles))
        {
            return;
        }

        foreach (var style in Array(styles, name, 0, null))
        {
            if (style.ValueKind != JsonValueKind.String)
            {
                throw Invalid(name + "[]", "expected a string");
            }
        }
    }

    private static void Strings(JsonElement parent, string name, int max)
    {
        if (!Optional(parent, name, out var value))
        {
            return;
        }

        foreach (var item in Array(value, name, 0, max))
        {
            if (item.ValueKind != JsonValueKind.String)
            {
                throw Invalid(name + "[]", "expected a string");
            }
        }
    }

    private static bool Optional(JsonElement parent, string name, out JsonElement value)
    {
        if (!parent.TryGetProperty(name, out value) || value.ValueKind == JsonValueKind.Undefined)
        {
            return false;
        }

        if (value.ValueKind == JsonValueKind.Null)
        {
            throw Invalid(name, "expected a value, received null");
        }

        return true;
    }

    private static void Required(JsonElement parent, string name, string at)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            throw Invalid(at + "." + name, "required");
        }
    }

    private static void Object(JsonElement value, string at)
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            throw Invalid(at, "expected an object");
        }
    }

    private static IEnumerable<JsonElement> Array(JsonElement value, string at, int min, int? max)
    {
        if (value.ValueKind != JsonValueKind.Array)
        {
            throw Invalid(at, "expected an array");
        }

        var length = value.GetArrayLength();
        if (length < min || (max != null && length > max))
        {
            throw Invalid(
                at,
                max == null
                    ? $"expected at least {min} item(s)"
                    : $"expected {min} to {max} item(s)"
            );
        }

        return value.EnumerateArray();
    }

    private static void Boolean(JsonElement parent, string name, string? at = null)
    {
        if (
            Optional(parent, name, out var value)
            && value.ValueKind is not (JsonValueKind.True or JsonValueKind.False)
        )
        {
            throw Invalid(at ?? name, "expected a boolean");
        }
    }

    private static void Text(
        JsonElement parent,
        string name,
        int minLength,
        string? at = null,
        int? maxLength = null
    )
    {
        if (!Optional(parent, name, out var value))
        {
            return;
        }

        var path = at == null ? name : at + "." + name;
        if (value.ValueKind != JsonValueKind.String)
        {
            throw Invalid(path, "expected a string");
        }

        var length = value.GetStringValue()!.Length;
        if (length < minLength || (maxLength != null && length > maxLength))
        {
            throw Invalid(path, "string length out of range");
        }
    }

    private static void Number(JsonElement parent, string name, string at, double min, double max)
    {
        if (Optional(parent, name, out var value))
        {
            InRange(value, at, min, max, false);
        }
    }

    private static void Integer(JsonElement parent, string name, string at, double min, double? max)
    {
        if (Optional(parent, name, out var value))
        {
            InRange(value, at, min, max, true);
        }
    }

    private static void InRange(JsonElement value, string at, double min, double? max, bool integer)
    {
        if (value.ValueKind != JsonValueKind.Number)
        {
            throw Invalid(at, "expected a number");
        }

        var number = value.GetDouble();
        if (integer && number != System.Math.Floor(number))
        {
            throw Invalid(at, "expected an integer");
        }

        if (number < min || (max != null && number > max))
        {
            throw Invalid(
                at,
                max == null ? $"expected at least {min}" : $"expected {min} to {max}"
            );
        }
    }

    private static void OneOf(JsonElement value, string at, string[] allowed)
    {
        if (
            value.ValueKind != JsonValueKind.String
            || System.Array.IndexOf(allowed, value.GetStringValue()) < 0
        )
        {
            throw Invalid(at, "expected one of " + string.Join(", ", allowed));
        }
    }

    private static InvalidArgumentError Invalid(string at, string reason) =>
        new(Parameter, null, "invalid elevenlabs speech options: " + at + ": " + reason);
}
