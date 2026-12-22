// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Fal;

/// <summary>Emotion of the voice.</summary>
public enum FalEmotion
{
    /// <summary><c>happy</c>.</summary>
    Happy,

    /// <summary><c>sad</c>.</summary>
    Sad,

    /// <summary><c>angry</c>.</summary>
    Angry,

    /// <summary><c>fearful</c>.</summary>
    Fearful,

    /// <summary><c>disgusted</c>.</summary>
    Disgusted,

    /// <summary><c>surprised</c>.</summary>
    Surprised,

    /// <summary><c>neutral</c>.</summary>
    Neutral,
}

/// <summary>Language to boost.</summary>
public enum FalLanguageBoost
{
    /// <summary><c>Chinese</c>.</summary>
    Chinese,

    /// <summary><c>Chinese,Yue</c>.</summary>
    ChineseYue,

    /// <summary><c>English</c>.</summary>
    English,

    /// <summary><c>Arabic</c>.</summary>
    Arabic,

    /// <summary><c>Russian</c>.</summary>
    Russian,

    /// <summary><c>Spanish</c>.</summary>
    Spanish,

    /// <summary><c>French</c>.</summary>
    French,

    /// <summary><c>Portuguese</c>.</summary>
    Portuguese,

    /// <summary><c>German</c>.</summary>
    German,

    /// <summary><c>Turkish</c>.</summary>
    Turkish,

    /// <summary><c>Dutch</c>.</summary>
    Dutch,

    /// <summary><c>Ukrainian</c>.</summary>
    Ukrainian,

    /// <summary><c>Vietnamese</c>.</summary>
    Vietnamese,

    /// <summary><c>Indonesian</c>.</summary>
    Indonesian,

    /// <summary><c>Japanese</c>.</summary>
    Japanese,

    /// <summary><c>Italian</c>.</summary>
    Italian,

    /// <summary><c>Korean</c>.</summary>
    Korean,

    /// <summary><c>Thai</c>.</summary>
    Thai,

    /// <summary><c>Polish</c>.</summary>
    Polish,

    /// <summary><c>Romanian</c>.</summary>
    Romanian,

    /// <summary><c>Greek</c>.</summary>
    Greek,

    /// <summary><c>Czech</c>.</summary>
    Czech,

    /// <summary><c>Finnish</c>.</summary>
    Finnish,

    /// <summary><c>Hindi</c>.</summary>
    Hindi,

    /// <summary><c>auto</c>.</summary>
    Auto,
}

/// <summary>Voice settings of a fal speech request. Maps to <c>voice_setting</c>.</summary>
public sealed class FalVoiceSettingOptions
{
    /// <summary>Speed of the voice.</summary>
    public double? Speed { get; set; }

    /// <summary>Volume of the voice.</summary>
    public double? Vol { get; set; }

    /// <summary>Id of the voice.</summary>
    public string? VoiceId { get; set; }

    /// <summary>Pitch of the voice.</summary>
    public double? Pitch { get; set; }

    /// <summary>Normalizes English text.</summary>
    public bool? EnglishNormalization { get; set; }

    /// <summary>Emotion of the voice.</summary>
    public FalEmotion? Emotion { get; set; }
}

/// <summary>
/// fal speech options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>FalSpeechModelOptions</c>.
/// </summary>
public sealed class FalSpeechModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Voice settings.</summary>
    public FalVoiceSettingOptions? VoiceSetting { get; set; }

    /// <summary>Audio settings.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AudioSetting { get; set; }

    /// <summary>Language to boost.</summary>
    public FalLanguageBoost? LanguageBoost { get; set; }

    /// <summary>Pronunciations by phrase.</summary>
    public IReadOnlyDictionary<string, string>? PronunciationDict { get; set; }

    /// <summary>Options this class does not model, sent as they are. A typed property wins over the same key.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Returns the options under <c>fal</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        if (VoiceSetting is { } voiceSettingValue)
        {
            json["voice_setting"] = VoiceJson(voiceSettingValue);
        }

        if (AudioSetting is { } audioSettingValue)
        {
            json["audio_setting"] = PassthroughProviderOptionsJson.Object(audioSettingValue);
        }

        if (LanguageBoost is { } languageBoostValue)
        {
            json["language_boost"] = Wire(languageBoostValue);
        }

        if (PronunciationDict is { } pronunciationDictValue)
        {
            json["pronunciation_dict"] = ProviderOptionsJson.StringMap(pronunciationDictValue);
        }

        return ProviderOptionsJson.Wrap(FalProvider.ProviderId, json);
    }

    private static JsonObject VoiceJson(FalVoiceSettingOptions voice)
    {
        var json = new JsonObject();
        if (voice.Speed is { } speed)
        {
            json["speed"] = speed;
        }

        if (voice.Vol is { } vol)
        {
            json["vol"] = vol;
        }

        if (voice.VoiceId is { } voiceId)
        {
            json["voice_id"] = voiceId;
        }

        if (voice.Pitch is { } pitch)
        {
            json["pitch"] = pitch;
        }

        if (voice.EnglishNormalization is { } englishNormalization)
        {
            json["english_normalization"] = englishNormalization;
        }

        if (voice.Emotion is { } emotion)
        {
            json["emotion"] = ProviderOptionsJson.Lower(emotion);
        }

        return json;
    }

    private static string Wire(FalLanguageBoost value) =>
        value switch
        {
            FalLanguageBoost.Chinese => "Chinese",
            FalLanguageBoost.ChineseYue => "Chinese,Yue",
            FalLanguageBoost.English => "English",
            FalLanguageBoost.Arabic => "Arabic",
            FalLanguageBoost.Russian => "Russian",
            FalLanguageBoost.Spanish => "Spanish",
            FalLanguageBoost.French => "French",
            FalLanguageBoost.Portuguese => "Portuguese",
            FalLanguageBoost.German => "German",
            FalLanguageBoost.Turkish => "Turkish",
            FalLanguageBoost.Dutch => "Dutch",
            FalLanguageBoost.Ukrainian => "Ukrainian",
            FalLanguageBoost.Vietnamese => "Vietnamese",
            FalLanguageBoost.Indonesian => "Indonesian",
            FalLanguageBoost.Japanese => "Japanese",
            FalLanguageBoost.Italian => "Italian",
            FalLanguageBoost.Korean => "Korean",
            FalLanguageBoost.Thai => "Thai",
            FalLanguageBoost.Polish => "Polish",
            FalLanguageBoost.Romanian => "Romanian",
            FalLanguageBoost.Greek => "Greek",
            FalLanguageBoost.Czech => "Czech",
            FalLanguageBoost.Finnish => "Finnish",
            FalLanguageBoost.Hindi => "Hindi",
            FalLanguageBoost.Auto => "auto",
            _ => throw new ArgumentOutOfRangeException(nameof(value)),
        };
}
