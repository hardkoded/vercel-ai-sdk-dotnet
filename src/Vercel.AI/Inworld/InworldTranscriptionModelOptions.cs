// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Inworld;

/// <summary>Inworld transcription provider options. Maps to <c>inworld-transcription-model-options.ts</c>.</summary>
internal static class InworldTranscriptionModelOptions
{
    /// <summary>
    /// Shape of the <c>inworld</c> transcription provider options. Maps to <c>inworldTranscriptionModelOptionsSchema</c>.
    /// Source of truth: https://docs.inworld.ai/api-reference/sttAPI/speechtotext/transcribe.
    /// </summary>
    public static Dictionary<string, OptionValidator> InworldTranscriptionModelOptionsShape()
    {
        var text = ProviderOptionShape.String();
        var positiveInt = ProviderOptionShape.Number(1, null, true);
        var strings = ProviderOptionShape.ArrayOf(text);
        return new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["audioEncoding"] = ProviderOptionShape.Enum(
                "AUTO_DETECT",
                "LINEAR16",
                "MP3",
                "OGG_OPUS",
                "FLAC",
                "MP4",
                "MXF",
                "WEBM"
            ),
            ["language"] = text,
            ["sampleRate"] = positiveInt,
            ["numberOfChannels"] = positiveInt,
            ["prompts"] = strings,
            ["includeWordTimestamps"] = ProviderOptionShape.Boolean(),
            ["voiceProfile"] = ProviderOptionShape.ObjectOf(
                new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                {
                    ["enableVoiceProfile"] = ProviderOptionShape.Boolean(),
                    ["topN"] = positiveInt,
                    ["allowedLabels"] = ProviderOptionShape.ObjectOf(
                        new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                        {
                            ["age"] = strings,
                            ["gender"] = strings,
                            ["emotion"] = strings,
                            ["vocalStyle"] = strings,
                            ["accent"] = strings,
                        }
                    ),
                }
            ),
        };
    }
}
