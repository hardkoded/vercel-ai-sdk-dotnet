// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Inworld;

/// <summary>The audio encoding of the transcription request. Maps to the <c>audioEncoding</c> enum.</summary>
public enum InworldAudioEncoding
{
    /// <summary><c>AUTO_DETECT</c>.</summary>
    AutoDetect,

    /// <summary><c>LINEAR16</c>.</summary>
    Linear16,

    /// <summary><c>MP3</c>.</summary>
    Mp3,

    /// <summary><c>OGG_OPUS</c>.</summary>
    OggOpus,

    /// <summary><c>FLAC</c>.</summary>
    Flac,

    /// <summary><c>MP4</c>.</summary>
    Mp4,

    /// <summary><c>MXF</c>.</summary>
    Mxf,

    /// <summary><c>WEBM</c>.</summary>
    Webm,
}

/// <summary>The voice profile labels to allow. Maps to <c>allowedLabels</c>.</summary>
public sealed class InworldVoiceProfileAllowedLabels
{
    /// <summary>Allowed age labels.</summary>
    public IReadOnlyList<string>? Age { get; set; }

    /// <summary>Allowed gender labels.</summary>
    public IReadOnlyList<string>? Gender { get; set; }

    /// <summary>Allowed emotion labels.</summary>
    public IReadOnlyList<string>? Emotion { get; set; }

    /// <summary>Allowed vocal style labels.</summary>
    public IReadOnlyList<string>? VocalStyle { get; set; }

    /// <summary>Allowed accent labels.</summary>
    public IReadOnlyList<string>? Accent { get; set; }
}

/// <summary>Voice profile detection. Mapped to <c>transcribeConfig.voiceProfileConfig</c>. Maps to <c>voiceProfile</c>.</summary>
public sealed class InworldVoiceProfileOptions
{
    /// <summary>Whether voice profile detection is on.</summary>
    public bool? EnableVoiceProfile { get; set; }

    /// <summary>The number of top labels to return. Must be positive.</summary>
    public int? TopN { get; set; }

    /// <summary>The labels to allow.</summary>
    public InworldVoiceProfileAllowedLabels? AllowedLabels { get; set; }
}

/// <summary>
/// Inworld transcription options. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>InworldTranscriptionModelOptions</c> of <c>inworld-transcription-model-options.ts</c>.
/// </summary>
public sealed class InworldTranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Audio encoding sent in <c>transcribeConfig.audioEncoding</c>. Defaults to <c>AUTO_DETECT</c>. The synchronous
    /// endpoint requires a container format; wrap headerless PCM in a WAV header.
    /// </summary>
    public InworldAudioEncoding? AudioEncoding { get; set; }

    /// <summary>Language hint in ISO 639-1 or BCP-47 format, such as <c>en</c> or <c>en-US</c>.</summary>
    public string? Language { get; set; }

    /// <summary>Sample rate of the audio in Hz. Optional for container formats that carry it in the header.</summary>
    public int? SampleRate { get; set; }

    /// <summary>Number of audio channels. Optional for container formats that carry it in the header.</summary>
    public int? NumberOfChannels { get; set; }

    /// <summary>Custom vocabulary terms (names, jargon, acronyms) that softly bias recognition, up to 100 per request.</summary>
    public IReadOnlyList<string>? Prompts { get; set; }

    /// <summary>Whether to include per-word timing. Defaults to true in this provider so that segments are populated.</summary>
    public bool? IncludeWordTimestamps { get; set; }

    /// <summary>Voice profile detection configuration.</summary>
    public InworldVoiceProfileOptions? VoiceProfile { get; set; }

    /// <summary>Validates the options and returns them under <c>inworld</c>. Options that are not set are omitted.</summary>
    /// <exception cref="Vercel.AI.Util.InvalidArgumentError">An option has a value Inworld does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        json.Set(
            "audioEncoding",
            AudioEncoding switch
            {
                InworldAudioEncoding.AutoDetect => "AUTO_DETECT",
                InworldAudioEncoding.Linear16 => "LINEAR16",
                InworldAudioEncoding.Mp3 => "MP3",
                InworldAudioEncoding.OggOpus => "OGG_OPUS",
                InworldAudioEncoding.Flac => "FLAC",
                InworldAudioEncoding.Mp4 => "MP4",
                InworldAudioEncoding.Mxf => "MXF",
                InworldAudioEncoding.Webm => "WEBM",
                _ => null,
            }
        );
        json.Set("language", Language);
        json.Set("sampleRate", SampleRate);
        json.Set("numberOfChannels", NumberOfChannels);
        json.Set("prompts", Prompts);
        json.Set("includeWordTimestamps", IncludeWordTimestamps);
        if (VoiceProfile is { } profile)
        {
            var profileJson = new JsonObject();
            profileJson.Set("enableVoiceProfile", profile.EnableVoiceProfile);
            profileJson.Set("topN", profile.TopN);
            if (profile.AllowedLabels is { } labels)
            {
                var labelsJson = new JsonObject();
                labelsJson.Set("age", labels.Age);
                labelsJson.Set("gender", labels.Gender);
                labelsJson.Set("emotion", labels.Emotion);
                labelsJson.Set("vocalStyle", labels.VocalStyle);
                labelsJson.Set("accent", labels.Accent);
                profileJson["allowedLabels"] = labelsJson;
            }

            json["voiceProfile"] = profileJson;
        }

        var options = AudioProviderOptionsJson.Under(InworldProvider.ProviderOptionsKey, json);
        _ = InworldProvider.ParseInworldOptions(
            JsonSerializer.SerializeToElement(options),
            InworldTranscriptionModelOptionsShape()
        );
        return options;
    }

    /// <summary>
    /// Shape of the <c>inworld</c> transcription provider options. Maps to <c>inworldTranscriptionModelOptionsSchema</c>.
    /// Source of truth: https://docs.inworld.ai/api-reference/sttAPI/speechtotext/transcribe.
    /// </summary>
    internal static Dictionary<string, OptionValidator> InworldTranscriptionModelOptionsShape()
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
