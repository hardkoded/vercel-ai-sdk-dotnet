// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Cartesia;

/// <summary>Raw audio encoding sent to Ink 2. Maps to <c>cartesiaStreamingEncodingSchema</c>.</summary>
public enum CartesiaStreamingEncoding
{
    /// <summary><c>pcm_alaw</c>.</summary>
    PcmAlaw,

    /// <summary><c>pcm_f16le</c>.</summary>
    PcmF16le,

    /// <summary><c>pcm_f32le</c>.</summary>
    PcmF32le,

    /// <summary><c>pcm_mulaw</c>.</summary>
    PcmMulaw,

    /// <summary><c>pcm_s16le</c>.</summary>
    PcmS16le,

    /// <summary><c>pcm_s32le</c>.</summary>
    PcmS32le,
}

/// <summary>Timestamp granularity of a transcript. Maps to the <c>timestampGranularities</c> enum.</summary>
public enum CartesiaTimestampGranularity
{
    /// <summary><c>word</c>.</summary>
    Word,
}

/// <summary>Options for realtime Ink 2 transcription over WebSocket. Maps to <c>streaming</c> of <c>CartesiaTranscriptionModelOptions</c>.</summary>
public sealed class CartesiaStreamingTranscriptionOptions
{
    /// <summary>Raw audio encoding sent to Ink 2. Defaults to the encoding inferred from the input audio format.</summary>
    public CartesiaStreamingEncoding? Encoding { get; set; }

    /// <summary>
    /// Uses Cartesia's native turn detection endpoint. Defaults to true. Disable it to finalize the transcript only
    /// when the audio stream ends.
    /// </summary>
    public bool? TurnDetection { get; set; }

    /// <summary>
    /// Words or phrases the model should favor, such as product names or jargon. Up to 100 terms and 1200 characters
    /// in total.
    /// </summary>
    public IReadOnlyList<string>? Keyterms { get; set; }

    /// <summary>Turn detection: the turn starts when the likelihood that the user is speaking rises above this value.</summary>
    public double? TurnStartThreshold { get; set; }

    /// <summary>Turn detection: an early end of turn is signaled when the likelihood that the user is speaking falls below this value.</summary>
    public double? TurnEagerEndThreshold { get; set; }

    /// <summary>Turn detection: the turn ends when the likelihood that the user is speaking falls below this value.</summary>
    public double? TurnEndThreshold { get; set; }

    /// <summary>Turn detection: the longest time in milliseconds to wait after the user stops speaking before the turn ends.</summary>
    public int? TurnEndTimeoutMs { get; set; }

    internal JsonObject ToJson()
    {
        if (Keyterms is { Count: > 100 })
        {
            throw AudioProviderOptionsJson.Invalid(
                "streaming.keyterms",
                "keyterms must not have more than 100 entries."
            );
        }

        var json = new JsonObject();
        json.Set(
            "encoding",
            Encoding switch
            {
                CartesiaStreamingEncoding.PcmAlaw => "pcm_alaw",
                CartesiaStreamingEncoding.PcmF16le => "pcm_f16le",
                CartesiaStreamingEncoding.PcmF32le => "pcm_f32le",
                CartesiaStreamingEncoding.PcmMulaw => "pcm_mulaw",
                CartesiaStreamingEncoding.PcmS16le => "pcm_s16le",
                CartesiaStreamingEncoding.PcmS32le => "pcm_s32le",
                _ => null,
            }
        );
        json.Set("turnDetection", TurnDetection);
        json.Set("keyterms", Keyterms);
        json.Set("turnStartThreshold", TurnStartThreshold);
        json.Set("turnEagerEndThreshold", TurnEagerEndThreshold);
        json.Set("turnEndThreshold", TurnEndThreshold);
        json.Set("turnEndTimeoutMs", TurnEndTimeoutMs);
        return json;
    }
}

/// <summary>
/// Cartesia transcription options. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>CartesiaTranscriptionModelOptions</c> of <c>cartesia-transcription-model-options.ts</c>.
/// </summary>
public sealed class CartesiaTranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The language of the audio, as an ISO 639-1 code. Defaults to English.</summary>
    public string? Language { get; set; }

    /// <summary>The timestamp granularities to populate. Currently only <c>word</c> is supported.</summary>
    public IReadOnlyList<CartesiaTimestampGranularity>? TimestampGranularities { get; set; }

    /// <summary>Options for realtime Ink 2 transcription over WebSocket.</summary>
    public CartesiaStreamingTranscriptionOptions? Streaming { get; set; }

    /// <summary>Validates the options and returns them under <c>cartesia</c>. Options that are not set are omitted.</summary>
    /// <exception cref="Vercel.AI.Operations.InvalidArgumentException">An option has a value Cartesia does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        json.Set("language", Language);
        if (TimestampGranularities is not null)
        {
            json["timestampGranularities"] = AudioProviderOptionsJson.Strings(
                TimestampGranularities.Select(granularity =>
                    granularity.ToString().ToLowerInvariant()
                )
            );
        }

        if (Streaming is { } streaming)
        {
            json["streaming"] = streaming.ToJson();
        }

        return AudioProviderOptionsJson.Under("cartesia", json);
    }
}
