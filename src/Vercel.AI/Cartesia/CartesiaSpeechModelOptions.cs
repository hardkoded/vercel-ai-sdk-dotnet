// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Cartesia;

/// <summary>Container format of the speech output. Maps to the <c>container</c> enum.</summary>
public enum CartesiaSpeechContainer
{
    /// <summary><c>raw</c>.</summary>
    Raw,

    /// <summary><c>wav</c>.</summary>
    Wav,

    /// <summary><c>mp3</c>.</summary>
    Mp3,
}

/// <summary>Encoding of the speech output. Maps to the <c>encoding</c> enum.</summary>
public enum CartesiaSpeechEncoding
{
    /// <summary><c>pcm_f32le</c>.</summary>
    PcmF32le,

    /// <summary><c>pcm_s16le</c>.</summary>
    PcmS16le,

    /// <summary><c>pcm_mulaw</c>.</summary>
    PcmMulaw,

    /// <summary><c>pcm_alaw</c>.</summary>
    PcmAlaw,
}

/// <summary>Emotion of the generated speech. Maps to <c>cartesiaSpeechEmotions</c>.</summary>
public enum CartesiaSpeechEmotion
{
    /// <summary><c>neutral</c>.</summary>
    Neutral,

    /// <summary><c>happy</c>.</summary>
    Happy,

    /// <summary><c>excited</c>.</summary>
    Excited,

    /// <summary><c>enthusiastic</c>.</summary>
    Enthusiastic,

    /// <summary><c>elated</c>.</summary>
    Elated,

    /// <summary><c>euphoric</c>.</summary>
    Euphoric,

    /// <summary><c>triumphant</c>.</summary>
    Triumphant,

    /// <summary><c>amazed</c>.</summary>
    Amazed,

    /// <summary><c>surprised</c>.</summary>
    Surprised,

    /// <summary><c>flirtatious</c>.</summary>
    Flirtatious,

    /// <summary><c>curious</c>.</summary>
    Curious,

    /// <summary><c>content</c>.</summary>
    Content,

    /// <summary><c>peaceful</c>.</summary>
    Peaceful,

    /// <summary><c>serene</c>.</summary>
    Serene,

    /// <summary><c>calm</c>.</summary>
    Calm,

    /// <summary><c>grateful</c>.</summary>
    Grateful,

    /// <summary><c>affectionate</c>.</summary>
    Affectionate,

    /// <summary><c>trust</c>.</summary>
    Trust,

    /// <summary><c>sympathetic</c>.</summary>
    Sympathetic,

    /// <summary><c>anticipation</c>.</summary>
    Anticipation,

    /// <summary><c>mysterious</c>.</summary>
    Mysterious,

    /// <summary><c>angry</c>.</summary>
    Angry,

    /// <summary><c>mad</c>.</summary>
    Mad,

    /// <summary><c>outraged</c>.</summary>
    Outraged,

    /// <summary><c>frustrated</c>.</summary>
    Frustrated,

    /// <summary><c>agitated</c>.</summary>
    Agitated,

    /// <summary><c>threatened</c>.</summary>
    Threatened,

    /// <summary><c>disgusted</c>.</summary>
    Disgusted,

    /// <summary><c>contempt</c>.</summary>
    Contempt,

    /// <summary><c>envious</c>.</summary>
    Envious,

    /// <summary><c>sarcastic</c>.</summary>
    Sarcastic,

    /// <summary><c>ironic</c>.</summary>
    Ironic,

    /// <summary><c>sad</c>.</summary>
    Sad,

    /// <summary><c>dejected</c>.</summary>
    Dejected,

    /// <summary><c>melancholic</c>.</summary>
    Melancholic,

    /// <summary><c>disappointed</c>.</summary>
    Disappointed,

    /// <summary><c>hurt</c>.</summary>
    Hurt,

    /// <summary><c>guilty</c>.</summary>
    Guilty,

    /// <summary><c>bored</c>.</summary>
    Bored,

    /// <summary><c>tired</c>.</summary>
    Tired,

    /// <summary><c>rejected</c>.</summary>
    Rejected,

    /// <summary><c>nostalgic</c>.</summary>
    Nostalgic,

    /// <summary><c>wistful</c>.</summary>
    Wistful,

    /// <summary><c>apologetic</c>.</summary>
    Apologetic,

    /// <summary><c>hesitant</c>.</summary>
    Hesitant,

    /// <summary><c>insecure</c>.</summary>
    Insecure,

    /// <summary><c>confused</c>.</summary>
    Confused,

    /// <summary><c>resigned</c>.</summary>
    Resigned,

    /// <summary><c>anxious</c>.</summary>
    Anxious,

    /// <summary><c>panicked</c>.</summary>
    Panicked,

    /// <summary><c>alarmed</c>.</summary>
    Alarmed,

    /// <summary><c>scared</c>.</summary>
    Scared,

    /// <summary><c>proud</c>.</summary>
    Proud,

    /// <summary><c>confident</c>.</summary>
    Confident,

    /// <summary><c>distant</c>.</summary>
    Distant,

    /// <summary><c>skeptical</c>.</summary>
    Skeptical,

    /// <summary><c>contemplative</c>.</summary>
    Contemplative,

    /// <summary><c>determined</c>.</summary>
    Determined,
}

/// <summary>
/// Cartesia speech options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>CartesiaSpeechModelOptions</c> of
/// <c>cartesia-speech-model-options.ts</c>.
/// </summary>
public sealed class CartesiaSpeechModelOptions : SharedProviderOptions
{
    private static readonly int[] SampleRates = [8000, 16000, 22050, 24000, 44100, 48000];

    private static readonly int[] BitRates = [32000, 64000, 96000, 128000, 192000];

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Container format of the output audio.</summary>
    public CartesiaSpeechContainer? Container { get; set; }

    /// <summary>Encoding of the audio output.</summary>
    public CartesiaSpeechEncoding? Encoding { get; set; }

    /// <summary>Sample rate of the output audio in Hz: 8000, 16000, 22050, 24000, 44100 or 48000.</summary>
    public int? SampleRate { get; set; }

    /// <summary>Bit rate of mp3 output in bits per second: 32000, 64000, 96000, 128000 or 192000.</summary>
    public int? BitRate { get; set; }

    /// <summary>The speed of the generated speech, between 0.6 and 1.5.</summary>
    public double? Speed { get; set; }

    /// <summary>The volume of the generated speech, between 0.5 and 2. Sonic 3 and newer.</summary>
    public double? Volume { get; set; }

    /// <summary>Emotion of the generated speech. Beta, works best with English. Sonic 3 and newer.</summary>
    public CartesiaSpeechEmotion? Emotion { get; set; }

    /// <summary>The language to generate speech in, as an ISO 639-1 code.</summary>
    public string? Language { get; set; }

    /// <summary>The regional locale code to generate speech in, such as <c>en-GB</c>. Sonic 3.6 and later.</summary>
    public string? Locale { get; set; }

    /// <summary>Controls text normalization: <c>auto</c>, <c>off</c>, or a language or locale code.</summary>
    public string? Normalization { get; set; }

    /// <summary>ID of a pronunciation dictionary created with the Cartesia API. Sonic 3 and newer.</summary>
    public string? PronunciationDictionaryId { get; set; }

    /// <summary>Validates the options and returns them under <c>cartesia</c>. Options that are not set are omitted.</summary>
    /// <exception cref="Vercel.AI.Operations.InvalidArgumentException">An option has a value Cartesia does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (SampleRate is { } sampleRate && Array.IndexOf(SampleRates, sampleRate) < 0)
        {
            throw AudioProviderOptionsJson.Invalid(
                "sampleRate",
                "sampleRate must be one of 8000, 16000, 22050, 24000, 44100, 48000."
            );
        }

        if (BitRate is { } bitRate && Array.IndexOf(BitRates, bitRate) < 0)
        {
            throw AudioProviderOptionsJson.Invalid(
                "bitRate",
                "bitRate must be one of 32000, 64000, 96000, 128000, 192000."
            );
        }

        AudioProviderOptionsJson.CheckRange("speed", Speed, 0.6, 1.5);
        AudioProviderOptionsJson.CheckRange("volume", Volume, 0.5, 2);

        var json = new JsonObject();
        json.Set("container", Container?.ToString().ToLowerInvariant());
        json.Set(
            "encoding",
            Encoding switch
            {
                CartesiaSpeechEncoding.PcmF32le => "pcm_f32le",
                CartesiaSpeechEncoding.PcmS16le => "pcm_s16le",
                CartesiaSpeechEncoding.PcmMulaw => "pcm_mulaw",
                CartesiaSpeechEncoding.PcmAlaw => "pcm_alaw",
                _ => null,
            }
        );
        json.Set("sampleRate", SampleRate);
        json.Set("bitRate", BitRate);
        json.Set("speed", Speed);
        json.Set("volume", Volume);
        json.Set("emotion", Emotion?.ToString().ToLowerInvariant());
        json.Set("language", Language);
        json.Set("locale", Locale);
        json.Set("normalization", Normalization);
        json.Set("pronunciationDictionaryId", PronunciationDictionaryId);
        return AudioProviderOptionsJson.Under("cartesia", json);
    }
}
