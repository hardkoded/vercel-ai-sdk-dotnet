// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>A timestamp granularity of a transcript. Maps to the <c>timestampGranularities</c> enum.</summary>
public enum OpenAITimestampGranularity
{
    /// <summary><c>word</c>.</summary>
    Word,

    /// <summary><c>segment</c>.</summary>
    Segment,
}

/// <summary>The format of the transcription response. Maps to the <c>responseFormat</c> enum.</summary>
public enum OpenAITranscriptionResponseFormat
{
    /// <summary><c>json</c>.</summary>
    Json,

    /// <summary><c>verbose_json</c>.</summary>
    VerboseJson,

    /// <summary><c>diarized_json</c>.</summary>
    DiarizedJson,
}

/// <summary>
/// Controls how the audio is split into chunks before transcription. Leave the properties unset to send <c>auto</c>;
/// set any of them to send a <c>server_vad</c> object. Maps to <c>chunkingStrategy</c>.
/// </summary>
public sealed class OpenAIChunkingStrategy
{
    /// <summary>Automatic chunking: sends <c>auto</c>.</summary>
    public static OpenAIChunkingStrategy Auto => new();

    /// <summary>Server-side voice activity detection chunking with the default settings.</summary>
    public static OpenAIChunkingStrategy ServerVad => new() { UseServerVad = true };

    /// <summary>Sends <c>{ "type": "server_vad" }</c> even when no other option is set.</summary>
    public bool UseServerVad { get; set; }

    /// <summary>The activation threshold of voice activity detection, between 0 and 1.</summary>
    public double? Threshold { get; set; }

    /// <summary>Milliseconds of audio to keep before detected speech.</summary>
    public int? PrefixPaddingMs { get; set; }

    /// <summary>Milliseconds of silence that end a chunk.</summary>
    public int? SilenceDurationMs { get; set; }
}

/// <summary>Latency and accuracy tradeoff of realtime transcription. Maps to the <c>delay</c> enum.</summary>
public enum OpenAITranscriptionDelay
{
    /// <summary><c>minimal</c>.</summary>
    Minimal,

    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>xhigh</c>.</summary>
    Xhigh,
}

/// <summary>Options for streaming transcription models such as <c>gpt-live-transcribe</c>. Maps to <c>streaming</c>.</summary>
public sealed class OpenAIStreamingTranscriptionOptions
{
    /// <summary>Latency and accuracy tradeoff for realtime transcription.</summary>
    public OpenAITranscriptionDelay? Delay { get; set; }

    /// <summary>Additional fields to include in realtime transcription events.</summary>
    public IReadOnlyList<string>? Include { get; set; }
}

/// <summary>
/// OpenAI transcription options. Assign it to <c>ProviderOptions</c> as it is. Routers that also call the OpenAI
/// transcription API, such as Azure, accept these options under their own providerOptions key. Maps to
/// <c>OpenAITranscriptionModelOptions</c> of <c>openai-transcription-model-options.ts</c>.
/// </summary>
public sealed class OpenAITranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Additional information to include in the transcription response.</summary>
    public IReadOnlyList<string>? Include { get; set; }

    /// <summary>The language of the input audio in ISO-639-1 format.</summary>
    public string? Language { get; set; }

    /// <summary>Expected languages for REST transcription, for example with <c>gpt-transcribe</c>. Use this instead of <see cref="Language"/>.</summary>
    public IReadOnlyList<string>? Languages { get; set; }

    /// <summary>Vocabulary hints such as names or technical terms. For streaming, supported by <c>gpt-live-transcribe</c> and <c>gpt-transcribe</c>.</summary>
    public IReadOnlyList<string>? Keywords { get; set; }

    /// <summary>Context about the audio, the desired style, or a previous segment. Not supported by <c>gpt-realtime-whisper</c>.</summary>
    public string? Prompt { get; set; }

    /// <summary>The sampling temperature, between 0 and 1. Defaults to 0.</summary>
    public double? Temperature { get; set; }

    /// <summary>The timestamp granularities to populate. Defaults to <c>segment</c> when the response format is <c>verbose_json</c>.</summary>
    public IReadOnlyList<OpenAITimestampGranularity>? TimestampGranularities { get; set; }

    /// <summary>The format of the transcription response.</summary>
    public OpenAITranscriptionResponseFormat? ResponseFormat { get; set; }

    /// <summary>Controls how the audio is split into chunks before transcription.</summary>
    public OpenAIChunkingStrategy? ChunkingStrategy { get; set; }

    /// <summary>Options for streaming transcription models such as <c>gpt-live-transcribe</c>.</summary>
    public OpenAIStreamingTranscriptionOptions? Streaming { get; set; }

    /// <summary>Validates the options and returns them under <c>openai</c>. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException">An option has a value OpenAI does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        AudioProviderOptionsJson.CheckRange("temperature", Temperature, 0, 1);
        var json = new JsonObject();
        json.Set("include", Include);
        json.Set("language", Language);
        json.Set("languages", Languages);
        json.Set("keywords", Keywords);
        json.Set("prompt", Prompt);
        json.Set("temperature", Temperature);
        if (TimestampGranularities is not null)
        {
            json["timestampGranularities"] = AudioProviderOptionsJson.Strings(
                TimestampGranularities.Select(granularity =>
                    granularity.ToString().ToLowerInvariant()
                )
            );
        }

        json.Set(
            "responseFormat",
            ResponseFormat switch
            {
                OpenAITranscriptionResponseFormat.Json => "json",
                OpenAITranscriptionResponseFormat.VerboseJson => "verbose_json",
                OpenAITranscriptionResponseFormat.DiarizedJson => "diarized_json",
                _ => null,
            }
        );
        if (ChunkingStrategy is { } chunking)
        {
            if (
                !chunking.UseServerVad
                && chunking.Threshold is null
                && chunking.PrefixPaddingMs is null
                && chunking.SilenceDurationMs is null
            )
            {
                json["chunkingStrategy"] = "auto";
            }
            else
            {
                AudioProviderOptionsJson.CheckRange(
                    "chunkingStrategy.threshold",
                    chunking.Threshold,
                    0,
                    1
                );
                if (chunking.PrefixPaddingMs is < 0 || chunking.SilenceDurationMs is < 0)
                {
                    throw AudioProviderOptionsJson.Invalid(
                        "chunkingStrategy",
                        "prefixPaddingMs and silenceDurationMs must not be negative."
                    );
                }

                var chunkingJson = new JsonObject { ["type"] = "server_vad" };
                chunkingJson.Set("threshold", chunking.Threshold);
                chunkingJson.Set("prefixPaddingMs", chunking.PrefixPaddingMs);
                chunkingJson.Set("silenceDurationMs", chunking.SilenceDurationMs);
                json["chunkingStrategy"] = chunkingJson;
            }
        }

        if (Streaming is { } streaming)
        {
            var streamingJson = new JsonObject();
            streamingJson.Set("delay", streaming.Delay?.ToString().ToLowerInvariant());
            streamingJson.Set("include", streaming.Include);
            json["streaming"] = streamingJson;
        }

        return AudioProviderOptionsJson.Under("openai", json);
    }

    /// <summary>
    /// Shape of the OpenAI transcription model options. Routers that also call the OpenAI transcription API, such as
    /// Azure, accept these options under their own providerOptions key. Maps to <c>openAITranscriptionModelOptionsShape</c>.
    /// </summary>
    internal static Dictionary<string, OptionValidator> OpenAITranscriptionModelOptionsShape()
    {
        var strings = ProviderOptionShape.ArrayOf(ProviderOptionShape.String());
        return new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["include"] = strings,
            ["language"] = ProviderOptionShape.String(),
            ["languages"] = strings,
            ["keywords"] = strings,
            ["prompt"] = ProviderOptionShape.String(),
            ["temperature"] = ProviderOptionShape.Number(min: 0, max: 1),
            ["timestampGranularities"] = ProviderOptionShape.ArrayOf(
                ProviderOptionShape.Enum("word", "segment")
            ),
            ["responseFormat"] = ProviderOptionShape.Enum("json", "verbose_json", "diarized_json"),
            ["chunkingStrategy"] = ProviderOptionShape.Union(
                ProviderOptionShape.Literal("auto"),
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        ["type"] = ProviderOptionShape.Literal("server_vad"),
                        ["threshold"] = ProviderOptionShape.Number(min: 0, max: 1),
                        ["prefixPaddingMs"] = ProviderOptionShape.Number(min: 0, integer: true),
                        ["silenceDurationMs"] = ProviderOptionShape.Number(min: 0, integer: true),
                    },
                    false,
                    "type"
                )
            ),
            ["streaming"] = ProviderOptionShape.ObjectOf(
                new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                {
                    ["delay"] = ProviderOptionShape.Enum(
                        "minimal",
                        "low",
                        "medium",
                        "high",
                        "xhigh"
                    ),
                    ["include"] = strings,
                }
            ),
        };
    }
}
