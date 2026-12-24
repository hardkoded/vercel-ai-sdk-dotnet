// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Fal;

/// <summary>Level of the returned chunks.</summary>
public enum FalChunkLevel
{
    /// <summary><c>segment</c>.</summary>
    Segment,

    /// <summary><c>word</c>.</summary>
    Word,
}

/// <summary>
/// fal transcription options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>FalTranscriptionModelOptions</c>.
/// </summary>
public sealed class FalTranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Language of the audio. Defaults to <c>en</c>. Set <see cref="LanguageIsNull"/> to detect the language automatically.
    /// </summary>
    public string? Language { get; set; }

    /// <summary>
    /// Sends <c>language: null</c> (upstream's nullable), which detects the language automatically, when
    /// <see cref="Language"/> is not set.
    /// </summary>
    public bool LanguageIsNull { get; set; }

    /// <summary>Diarizes the audio. Defaults to <c>true</c>.</summary>
    public bool? Diarize { get; set; }

    /// <summary>Level of the chunks. Defaults to <c>segment</c>. Set <see cref="ChunkLevelIsNull"/> to send an explicit null.</summary>
    public FalChunkLevel? ChunkLevel { get; set; }

    /// <summary>
    /// Sends <c>chunkLevel: null</c> (upstream's nullable), which returns <c>word</c> chunks, when
    /// <see cref="ChunkLevel"/> is not set.
    /// </summary>
    public bool ChunkLevelIsNull { get; set; }

    /// <summary>Version of the model. Only <c>3</c>, the default. Set <see cref="VersionIsNull"/> to leave it out of the request.</summary>
    public string? Version { get; set; }

    /// <summary>
    /// Sends <c>version: null</c> (upstream's nullable), which leaves the version out of the request, when
    /// <see cref="Version"/> is not set.
    /// </summary>
    public bool VersionIsNull { get; set; }

    /// <summary>Batch size. Defaults to 64. Set <see cref="BatchSizeIsNull"/> to leave it out of the request.</summary>
    public int? BatchSize { get; set; }

    /// <summary>
    /// Sends <c>batchSize: null</c> (upstream's nullable), which leaves the batch size out of the request, when
    /// <see cref="BatchSize"/> is not set.
    /// </summary>
    public bool BatchSizeIsNull { get; set; }

    /// <summary>Number of speakers. Detected when not set.</summary>
    public int? NumSpeakers { get; set; }

    /// <summary>Returns the options under <c>fal</c>. Options that are not set are omitted, except those whose <c>IsNull</c> property is set, which are written as null.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Language is { } languageValue)
        {
            json["language"] = languageValue;
        }
        else if (LanguageIsNull)
        {
            json["language"] = null;
        }

        if (Diarize is { } diarizeValue)
        {
            json["diarize"] = diarizeValue;
        }

        if (ChunkLevel is { } chunkLevelValue)
        {
            json["chunkLevel"] = ProviderOptionsJson.Lower(chunkLevelValue);
        }
        else if (ChunkLevelIsNull)
        {
            json["chunkLevel"] = null;
        }

        if (Version is { } versionValue)
        {
            json["version"] = versionValue;
        }
        else if (VersionIsNull)
        {
            json["version"] = null;
        }

        if (BatchSize is { } batchSizeValue)
        {
            json["batchSize"] = batchSizeValue;
        }
        else if (BatchSizeIsNull)
        {
            json["batchSize"] = null;
        }

        if (NumSpeakers is { } numSpeakersValue)
        {
            json["numSpeakers"] = numSpeakersValue;
        }

        return ProviderOptionsJson.Wrap(FalProvider.ProviderId, json);
    }
}
