// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>The speaker and style of a turn. Maps to <c>speechMetadata</c>.</summary>
public sealed class GoogleSpeechMetadata
{
    /// <summary>The speaker.</summary>
    public string? Speaker { get; set; }

    /// <summary>The style.</summary>
    public string? Style { get; set; }

    internal JsonObject ToJson()
    {
        if (Speaker is { Length: 0 })
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "speaker",
                "speaker must not be empty."
            );
        }

        var json = new JsonObject();
        ProviderOptionsJson.Set(json, "speaker", Speaker);
        ProviderOptionsJson.Set(json, "style", Style);
        return json;
    }
}

/// <summary>A turn of a structured transcript. Maps to an item of <c>turns</c>.</summary>
public sealed class GoogleSpeechTurn
{
    /// <summary>The text of the turn.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>The speaker and style of the turn.</summary>
    public GoogleSpeechMetadata? SpeechMetadata { get; set; }
}

/// <summary>A speaker and its prebuilt voice. Maps to an item of <c>speakerVoiceConfigs</c>.</summary>
public sealed class GoogleSpeechSpeakerVoiceConfig
{
    /// <summary>The speaker.</summary>
    public string Speaker { get; set; } = string.Empty;

    /// <summary>The prebuilt voice. Maps to <c>voiceConfig.prebuiltVoiceConfig.voiceName</c>.</summary>
    public string VoiceName { get; set; } = string.Empty;
}

/// <summary>Multi-speaker configuration of dialogue audio. Maps to <c>multiSpeakerVoiceConfig</c>.</summary>
public sealed class GoogleSpeechMultiSpeakerVoiceConfig
{
    /// <summary>The speakers. Gemini supports up to two.</summary>
    public IReadOnlyList<GoogleSpeechSpeakerVoiceConfig> SpeakerVoiceConfigs { get; set; } = [];
}

/// <summary>
/// Google speech options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>GoogleSpeechModelOptions</c>.
/// </summary>
public sealed class GoogleSpeechModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Turn-level directions for the top-level text, for Gemini 3.8 TTS.</summary>
    public GoogleSpeechMetadata? SpeechMetadata { get; set; }

    /// <summary>Structured transcript for Gemini 3.8 TTS. It replaces the top-level text.</summary>
    public IReadOnlyList<GoogleSpeechTurn>? Turns { get; set; }

    /// <summary>Multi-speaker configuration. It overrides the voice.</summary>
    public GoogleSpeechMultiSpeakerVoiceConfig? MultiSpeakerVoiceConfig { get; set; }

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException">A speaker or the turns are empty.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (SpeechMetadata is { } speechMetadata)
        {
            json["speechMetadata"] = speechMetadata.ToJson();
        }

        if (Turns is { } turns)
        {
            if (turns.Count == 0)
            {
                throw new InvalidArgumentException(
                    "providerOptions",
                    "turns",
                    "turns must have at least one item."
                );
            }

            json["turns"] = ProviderOptionsJson.Array(turns, turn =>
            {
                var node = new JsonObject { ["text"] = turn.Text };
                ProviderOptionsJson.Set(node, "speechMetadata", turn.SpeechMetadata?.ToJson());
                return node;
            });
        }

        if (MultiSpeakerVoiceConfig is { } multi)
        {
            json["multiSpeakerVoiceConfig"] = new JsonObject
            {
                ["speakerVoiceConfigs"] = ProviderOptionsJson.Array(
                    multi.SpeakerVoiceConfigs,
                    speaker => new JsonObject
                    {
                        ["speaker"] = speaker.Speaker,
                        ["voiceConfig"] = new JsonObject
                        {
                            ["prebuiltVoiceConfig"] = new JsonObject
                            {
                                ["voiceName"] = speaker.VoiceName,
                            },
                        },
                    }
                ),
            };
        }

        return ProviderOptionsJson.Wrap(GoogleProvider.ProviderName, json);
    }
}
