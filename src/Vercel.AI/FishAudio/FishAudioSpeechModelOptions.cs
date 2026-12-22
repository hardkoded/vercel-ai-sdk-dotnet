// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.FishAudio;

/// <summary>Latency and quality tradeoff.</summary>
public enum FishAudioLatency
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>normal</c>.</summary>
    Normal,

    /// <summary><c>balanced</c>.</summary>
    Balanced,
}

/// <summary>
/// Fish Audio speech options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>FishAudioSpeechModelOptions</c>.
/// </summary>
public sealed class FishAudioSpeechModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Voice model ids. One id is one speaker; several enable multi-speaker dialogue. Wins over the top-level voice.</summary>
    public IReadOnlyList<string>? ReferenceId { get; set; }

    /// <summary>Output sample rate in Hz.</summary>
    public int? SampleRate { get; set; }

    /// <summary>mp3 bitrate in kbps: 64, 128 or 192.</summary>
    public int? Mp3Bitrate { get; set; }

    /// <summary>opus bitrate in bps: -1000 (automatic), 24000, 32000, 48000 or 64000.</summary>
    public int? OpusBitrate { get; set; }

    /// <summary>Latency and quality tradeoff.</summary>
    public FishAudioLatency? Latency { get; set; }

    /// <summary>Volume offset in dB.</summary>
    public double? Volume { get; set; }

    /// <summary>Loudness normalization of the S2 family.</summary>
    public bool? NormalizeLoudness { get; set; }

    /// <summary>Expressiveness, 0 to 1.</summary>
    public double? Temperature { get; set; }

    /// <summary>Nucleus sampling, 0 to 1.</summary>
    public double? TopP { get; set; }

    /// <summary>Text segment size, 100 to 300.</summary>
    public int? ChunkLength { get; set; }

    /// <summary>Minimum characters of a chunk, 0 to 100.</summary>
    public int? MinChunkLength { get; set; }

    /// <summary>Text normalization for English and Chinese.</summary>
    public bool? Normalize { get; set; }

    /// <summary>Maximum audio tokens per chunk.</summary>
    public int? MaxNewTokens { get; set; }

    /// <summary>Values above 1 discourage repetition.</summary>
    public double? RepetitionPenalty { get; set; }

    /// <summary>Reuses earlier audio as context.</summary>
    public bool? ConditionOnPreviousChunks { get; set; }

    /// <summary>Early-stop threshold of batch processing, 0 to 1.</summary>
    public double? EarlyStopThreshold { get; set; }

    /// <summary>Flags passed to the inference backend.</summary>
    public IReadOnlyList<string>? Features { get; set; }

    /// <summary>Returns the options under <c>fishAudio</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (ReferenceId is { } referenceIdValue)
        {
            json["referenceId"] =
                referenceIdValue.Count == 1
                    ? (JsonNode?)JsonValue.Create(referenceIdValue[0])
                    : ProviderOptionsJson.Strings(referenceIdValue);
        }

        if (SampleRate is { } sampleRateValue)
        {
            json["sampleRate"] = sampleRateValue;
        }

        if (Mp3Bitrate is { } mp3BitrateValue)
        {
            json["mp3Bitrate"] = mp3BitrateValue;
        }

        if (OpusBitrate is { } opusBitrateValue)
        {
            json["opusBitrate"] = opusBitrateValue;
        }

        if (Latency is { } latencyValue)
        {
            json["latency"] = ProviderOptionsJson.Lower(latencyValue);
        }

        if (Volume is { } volumeValue)
        {
            json["volume"] = volumeValue;
        }

        if (NormalizeLoudness is { } normalizeLoudnessValue)
        {
            json["normalizeLoudness"] = normalizeLoudnessValue;
        }

        if (Temperature is { } temperatureValue)
        {
            json["temperature"] = temperatureValue;
        }

        if (TopP is { } topPValue)
        {
            json["topP"] = topPValue;
        }

        if (ChunkLength is { } chunkLengthValue)
        {
            json["chunkLength"] = chunkLengthValue;
        }

        if (MinChunkLength is { } minChunkLengthValue)
        {
            json["minChunkLength"] = minChunkLengthValue;
        }

        if (Normalize is { } normalizeValue)
        {
            json["normalize"] = normalizeValue;
        }

        if (MaxNewTokens is { } maxNewTokensValue)
        {
            json["maxNewTokens"] = maxNewTokensValue;
        }

        if (RepetitionPenalty is { } repetitionPenaltyValue)
        {
            json["repetitionPenalty"] = repetitionPenaltyValue;
        }

        if (ConditionOnPreviousChunks is { } conditionOnPreviousChunksValue)
        {
            json["conditionOnPreviousChunks"] = conditionOnPreviousChunksValue;
        }

        if (EarlyStopThreshold is { } earlyStopThresholdValue)
        {
            json["earlyStopThreshold"] = earlyStopThresholdValue;
        }

        if (Features is { } featuresValue)
        {
            json["features"] = ProviderOptionsJson.Strings(featuresValue);
        }

        return ProviderOptionsJson.Wrap(FishAudioProvider.ProviderOptionsKey, json);
    }
}
