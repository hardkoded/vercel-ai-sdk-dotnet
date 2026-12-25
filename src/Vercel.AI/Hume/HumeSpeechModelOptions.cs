// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Hume;

/// <summary>Provider of a voice.</summary>
public enum HumeVoiceProvider
{
    /// <summary><c>HUME_AI</c>.</summary>
    HumeAI,

    /// <summary><c>CUSTOM_VOICE</c>.</summary>
    CustomVoice,
}

/// <summary>Voice of an utterance, given by <see cref="Id"/> or by <see cref="Name"/>.</summary>
public sealed class HumeVoiceOptions
{
    /// <summary>Id of the voice. Wins over <see cref="Name"/>.</summary>
    public string? Id { get; set; }

    /// <summary>Name of the voice.</summary>
    public string? Name { get; set; }

    /// <summary>Provider of the voice.</summary>
    public HumeVoiceProvider? Provider { get; set; }

    internal JsonNode ToJson()
    {
        var json = new JsonObject();
        if (Id is not null)
        {
            json["id"] = Id;
        }
        else if (Name is not null)
        {
            json["name"] = Name;
        }

        if (Provider is { } provider)
        {
            json["provider"] = provider == HumeVoiceProvider.HumeAI ? "HUME_AI" : "CUSTOM_VOICE";
        }

        return json;
    }
}

/// <summary>One utterance of the context.</summary>
public sealed class HumeUtteranceOptions
{
    /// <summary>The text to speak. Required.</summary>
    public string? Text { get; set; }

    /// <summary>How the text is spoken.</summary>
    public string? Description { get; set; }

    /// <summary>Speech rate multiplier.</summary>
    public double? Speed { get; set; }

    /// <summary>Silence added after the utterance, in seconds.</summary>
    public double? TrailingSilence { get; set; }

    /// <summary>Voice of the utterance.</summary>
    public HumeVoiceOptions? Voice { get; set; }

    internal JsonNode ToJson()
    {
        var json = new JsonObject();
        if (Text is { } textValue)
        {
            json["text"] = textValue;
        }

        if (Description is { } descriptionValue)
        {
            json["description"] = descriptionValue;
        }

        if (Speed is { } speedValue)
        {
            json["speed"] = speedValue;
        }

        if (TrailingSilence is { } trailingSilenceValue)
        {
            json["trailingSilence"] = trailingSilenceValue;
        }

        if (Voice is { } voiceValue)
        {
            json["voice"] = voiceValue.ToJson();
        }

        return json;
    }
}

/// <summary>
/// Context of a Hume speech request: a previous generation (<see cref="GenerationId"/>) or a list of utterances.
/// </summary>
public sealed class HumeSpeechContextOptions
{
    /// <summary>Id of a previously generated speech. Wins over <see cref="Utterances"/>.</summary>
    public string? GenerationId { get; set; }

    /// <summary>Utterances that give the context.</summary>
    public IReadOnlyList<HumeUtteranceOptions>? Utterances { get; set; }
}

/// <summary>
/// Hume speech options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>HumeSpeechModelOptions</c>.
/// </summary>
public sealed class HumeSpeechModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Context of the synthesis.</summary>
    public HumeSpeechContextOptions? Context { get; set; }

    /// <summary>Returns the options under <c>hume</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Context is { GenerationId: { } generationId })
        {
            json["context"] = new JsonObject { ["generationId"] = generationId };
        }
        else if (Context is { Utterances: { } utterances })
        {
            json["context"] = new JsonObject
            {
                ["utterances"] = ProviderOptionsJson.Array(utterances, entry => entry.ToJson()),
            };
        }

        return ProviderOptionsJson.Wrap(HumeProvider.ProviderId, json);
    }

    // Maps the `context` of `providerOptions.hume` to the request body, as `hume-speech-model.ts` does.
    internal static JsonObject? ReadContext(JsonElement providerOptions)
    {
        if (
            providerOptions.ValueKind != JsonValueKind.Object
            || !providerOptions.TryGetProperty(HumeProvider.ProviderId, out var hume)
            || hume.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        if (hume.ValueKind != JsonValueKind.Object)
        {
            throw Invalid();
        }

        if (
            !hume.TryGetProperty("context", out var context)
            || context.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        if (context.ValueKind != JsonValueKind.Object)
        {
            throw Invalid();
        }

        if (
            context.TryGetProperty("generationId", out var generationId)
            && generationId.ValueKind == JsonValueKind.String
        )
        {
            return new JsonObject { ["generation_id"] = generationId.GetStringValue() };
        }

        if (
            !context.TryGetProperty("utterances", out var utterances)
            || utterances.ValueKind != JsonValueKind.Array
        )
        {
            throw Invalid();
        }

        return new JsonObject
        {
            ["utterances"] = ProviderOptionsJson.Array(utterances.EnumerateArray(), Utterance),
        };
    }

    private static JsonNode Utterance(JsonElement utterance)
    {
        if (
            utterance.ValueKind != JsonValueKind.Object
            || !utterance.TryGetProperty("text", out var text)
            || text.ValueKind != JsonValueKind.String
        )
        {
            throw Invalid();
        }

        var json = new JsonObject { ["text"] = text.GetStringValue() };
        Copy(json, "description", utterance, "description", JsonValueKind.String);
        Copy(json, "speed", utterance, "speed", JsonValueKind.Number);
        Copy(json, "trailing_silence", utterance, "trailingSilence", JsonValueKind.Number);
        if (utterance.TryGetProperty("voice", out var voice))
        {
            json["voice"] = Voice(voice);
        }

        return json;
    }

    private static JsonObject Voice(JsonElement voice)
    {
        if (voice.ValueKind != JsonValueKind.Object)
        {
            throw Invalid();
        }

        var json = new JsonObject();
        Copy(json, "id", voice, "id", JsonValueKind.String);
        if (json.Count == 0)
        {
            Copy(json, "name", voice, "name", JsonValueKind.String);
        }

        if (json.Count == 0)
        {
            throw Invalid();
        }

        if (voice.TryGetProperty("provider", out var provider))
        {
            if (
                provider.ValueKind != JsonValueKind.String
                || provider.GetStringValue() is not ("HUME_AI" or "CUSTOM_VOICE")
            )
            {
                throw Invalid();
            }

            json["provider"] = provider.GetStringValue();
        }

        return json;
    }

    private static void Copy(
        JsonObject json,
        string field,
        JsonElement source,
        string name,
        JsonValueKind kind
    )
    {
        if (!source.TryGetProperty(name, out var value))
        {
            return;
        }

        if (value.ValueKind != kind)
        {
            throw Invalid();
        }

        json[field] = value.ToNode();
    }

    private static InvalidArgumentException Invalid() =>
        new("providerOptions", null, "Invalid hume provider options: context.");
}
