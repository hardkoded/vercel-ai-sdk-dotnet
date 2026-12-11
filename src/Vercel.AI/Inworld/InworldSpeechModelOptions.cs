// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Inworld;

/// <summary>Inworld speech provider options. Maps to <c>inworld-speech-model-options.ts</c>.</summary>
internal static class InworldSpeechModelOptions
{
    /// <summary>
    /// Shape of the <c>inworld</c> speech provider options. Maps to <c>inworldSpeechModelOptionsSchema</c>.
    /// Source of truth: https://docs.inworld.ai/api-reference/ttsAPI/texttospeech/synthesize-speech.
    /// </summary>
    public static Dictionary<string, OptionValidator> InworldSpeechModelOptionsShape()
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
