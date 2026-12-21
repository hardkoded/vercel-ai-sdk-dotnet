// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Inworld;

/// <summary>How varied the speech is. Maps to the <c>deliveryMode</c> enum.</summary>
public enum InworldDeliveryMode
{
    /// <summary><c>STABLE</c>.</summary>
    Stable,

    /// <summary><c>BALANCED</c>.</summary>
    Balanced,

    /// <summary><c>CREATIVE</c>.</summary>
    Creative,
}

/// <summary>The timestamp alignment returned with the audio. Maps to the <c>timestampType</c> enum.</summary>
public enum InworldTimestampType
{
    /// <summary><c>WORD</c>.</summary>
    Word,

    /// <summary><c>CHARACTER</c>.</summary>
    Character,
}

/// <summary>Automatic text normalization. Maps to the <c>applyTextNormalization</c> enum.</summary>
public enum InworldTextNormalization
{
    /// <summary><c>ON</c>.</summary>
    On,

    /// <summary><c>OFF</c>.</summary>
    Off,
}

/// <summary>Steering reasoning before synthesis. Maps to the <c>reasoning</c> enum.</summary>
public enum InworldReasoning
{
    /// <summary><c>REASONING_ON</c>.</summary>
    ReasoningOn,
}

/// <summary>The viseme set of lip-sync. Maps to the <c>visemeSet</c> enum.</summary>
public enum InworldVisemeSet
{
    /// <summary><c>OPENXR</c>.</summary>
    OpenXr,
}

/// <summary>A request from earlier in the session. Maps to an entry of <c>previousRequests</c>.</summary>
public sealed class InworldPreviousRequest
{
    /// <summary>The text of the request.</summary>
    public string Text { get; set; } = string.Empty;
}

/// <summary>Context from earlier requests in the session. Maps to <c>synthesisContext</c>.</summary>
public sealed class InworldSynthesisContext
{
    /// <summary>Previous requests from the same session in synthesis order, up to 5 with at most 2000 characters in all.</summary>
    public IReadOnlyList<InworldPreviousRequest>? PreviousRequests { get; set; }

    /// <summary>Enables steering reasoning before synthesis. Supported by <c>inworld-tts-2</c>.</summary>
    public InworldReasoning? Reasoning { get; set; }

    /// <summary>Additional scene or character notes for reasoning, up to 600 characters. Read only when reasoning runs.</summary>
    public string? ReasoningContext { get; set; }
}

/// <summary>A saved pronunciation dictionary. Maps to an entry of <c>dictionaries</c>.</summary>
public sealed class InworldPronunciationDictionary
{
    /// <summary>The resource name of the dictionary.</summary>
    public string Dictionary { get; set; } = string.Empty;
}

/// <summary>Saved pronunciation dictionaries in priority order. Maps to <c>pronunciationDictionarySettings</c>.</summary>
public sealed class InworldPronunciationDictionarySettings
{
    /// <summary>The dictionaries to apply.</summary>
    public IReadOnlyList<InworldPronunciationDictionary> Dictionaries { get; set; } = [];
}

/// <summary>Lip-sync settings. An empty object enables lip-sync with the default <c>OPENXR</c> viseme set. Maps to <c>lipsyncConfig</c>.</summary>
public sealed class InworldLipsyncConfig
{
    /// <summary>The viseme set.</summary>
    public InworldVisemeSet? VisemeSet { get; set; }
}

/// <summary>
/// Inworld speech options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>InworldSpeechModelOptions</c> of
/// <c>inworld-speech-model-options.ts</c>.
/// </summary>
public sealed class InworldSpeechModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Synthesis sample rate in Hz, from 8000 to 48000. Mapped to <c>audioConfig.sampleRateHertz</c>.</summary>
    public int? SampleRate { get; set; }

    /// <summary>Bit rate in bits per second for compressed formats (<c>MP3</c>, <c>OGG_OPUS</c>). Defaults to 128000.</summary>
    public int? BitRate { get; set; }

    /// <summary>How varied the output is. Only supported by <c>inworld-tts-2</c>; ignored on other models.</summary>
    public InworldDeliveryMode? DeliveryMode { get; set; }

    /// <summary>Sampling temperature between 0 and 2 (default 1.0). Ignored on <c>inworld-tts-2</c>, use <see cref="DeliveryMode"/>.</summary>
    public double? Temperature { get; set; }

    /// <summary>The timestamp alignment metadata returned with the audio.</summary>
    public InworldTimestampType? TimestampType { get; set; }

    /// <summary>Automatic text normalization for numbers, dates, times and abbreviations.</summary>
    public InworldTextNormalization? ApplyTextNormalization { get; set; }

    /// <summary>Applies denoising to the synthesized audio to reduce background noise and artifacts.</summary>
    public bool? EnhanceGeneration { get; set; }

    /// <summary>Context from earlier requests in the session and optional reasoning configuration for <c>inworld-tts-2</c>.</summary>
    public InworldSynthesisContext? SynthesisContext { get; set; }

    /// <summary>
    /// Applies workspace pronunciations saved on the Portal Custom Pronunciations page. Requires <c>inworld-tts-2</c>
    /// and a matching language. Do not combine with <see cref="PronunciationDictionarySettings"/>.
    /// </summary>
    public bool? EnableCustomPronunciation { get; set; }

    /// <summary>
    /// Selects saved pronunciation dictionaries in priority order. Requires <c>inworld-tts-2</c> and an explicit
    /// language. Do not combine with <see cref="EnableCustomPronunciation"/>.
    /// </summary>
    public InworldPronunciationDictionarySettings? PronunciationDictionarySettings { get; set; }

    /// <summary>Requests viseme timing for lip-sync in <c>timestampInfo.lipsyncAlignment</c>.</summary>
    public InworldLipsyncConfig? LipsyncConfig { get; set; }

    /// <summary>Validates the options and returns them under <c>inworld</c>. Options that are not set are omitted.</summary>
    /// <exception cref="Vercel.AI.Util.InvalidArgumentError">An option has a value Inworld does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        json.Set("sampleRate", SampleRate);
        json.Set("bitRate", BitRate);
        json.Set("deliveryMode", DeliveryMode?.ToString().ToUpperInvariant());
        json.Set("temperature", Temperature);
        json.Set("timestampType", TimestampType?.ToString().ToUpperInvariant());
        json.Set("applyTextNormalization", ApplyTextNormalization?.ToString().ToUpperInvariant());
        json.Set("enhanceGeneration", EnhanceGeneration);
        if (SynthesisContext is { } context)
        {
            var contextJson = new JsonObject();
            if (context.PreviousRequests is not null)
            {
                var requests = new JsonArray();
                foreach (var request in context.PreviousRequests)
                {
                    requests.Add(new JsonObject { ["text"] = request.Text });
                }

                contextJson["previousRequests"] = requests;
            }

            contextJson.Set("reasoning", context.Reasoning is null ? null : "REASONING_ON");
            contextJson.Set("reasoningContext", context.ReasoningContext);
            json["synthesisContext"] = contextJson;
        }

        json.Set("enableCustomPronunciation", EnableCustomPronunciation);
        if (PronunciationDictionarySettings is { } settings)
        {
            var dictionaries = new JsonArray();
            foreach (var entry in settings.Dictionaries)
            {
                dictionaries.Add(new JsonObject { ["dictionary"] = entry.Dictionary });
            }

            json["pronunciationDictionarySettings"] = new JsonObject
            {
                ["dictionaries"] = dictionaries,
            };
        }

        if (LipsyncConfig is { } lipsync)
        {
            var lipsyncJson = new JsonObject();
            lipsyncJson.Set("visemeSet", lipsync.VisemeSet is null ? null : "OPENXR");
            json["lipsyncConfig"] = lipsyncJson;
        }

        var options = AudioProviderOptionsJson.Under(InworldProvider.ProviderOptionsKey, json);
        _ = InworldProvider.ParseInworldOptions(
            JsonSerializer.SerializeToElement(options),
            InworldSpeechModelOptionsShape()
        );
        return options;
    }

    /// <summary>
    /// Shape of the <c>inworld</c> speech provider options. Maps to <c>inworldSpeechModelOptionsSchema</c>.
    /// Source of truth: https://docs.inworld.ai/api-reference/ttsAPI/texttospeech/synthesize-speech.
    /// </summary>
    internal static Dictionary<string, OptionValidator> InworldSpeechModelOptionsShape()
    {
        var text = ProviderOptionShape.String();
        return new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["sampleRate"] = ProviderOptionShape.Number(8000, 48000, true),
            ["bitRate"] = ProviderOptionShape.Number(1, null, true),
            ["deliveryMode"] = ProviderOptionShape.Enum("STABLE", "BALANCED", "CREATIVE"),
            ["temperature"] = ProviderOptionShape.Number(0, 2),
            ["timestampType"] = ProviderOptionShape.Enum("WORD", "CHARACTER"),
            ["applyTextNormalization"] = ProviderOptionShape.Enum("ON", "OFF"),
            ["enhanceGeneration"] = ProviderOptionShape.Boolean(),
            ["synthesisContext"] = ProviderOptionShape.ObjectOf(
                new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                {
                    ["previousRequests"] = ProviderOptionShape.ArrayOf(
                        ProviderOptionShape.ObjectOf(
                            new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                            {
                                ["text"] = text,
                            },
                            false,
                            "text"
                        )
                    ),
                    ["reasoning"] = ProviderOptionShape.Enum("REASONING_ON"),
                    ["reasoningContext"] = text,
                }
            ),
            ["enableCustomPronunciation"] = ProviderOptionShape.Boolean(),
            ["pronunciationDictionarySettings"] = ProviderOptionShape.ObjectOf(
                new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                {
                    ["dictionaries"] = ProviderOptionShape.ArrayOf(
                        ProviderOptionShape.ObjectOf(
                            new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                            {
                                ["dictionary"] = text,
                            },
                            false,
                            "dictionary"
                        )
                    ),
                },
                false,
                "dictionaries"
            ),
            ["lipsyncConfig"] = ProviderOptionShape.ObjectOf(
                new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                {
                    ["visemeSet"] = ProviderOptionShape.Enum("OPENXR"),
                }
            ),
        };
    }
}
