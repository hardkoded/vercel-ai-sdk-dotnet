// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Deepgram;

/// <summary>HTTP method of the Deepgram speech callback. Maps to the <c>callbackMethod</c> enum.</summary>
public enum DeepgramCallbackMethod
{
    /// <summary><c>POST</c>.</summary>
    Post,

    /// <summary><c>PUT</c>.</summary>
    Put,
}

/// <summary>
/// Deepgram speech options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>DeepgramSpeechModelOptions</c> of
/// <c>deepgram-speech-model-options.ts</c>.
/// </summary>
public sealed class DeepgramSpeechModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Bit rate of the audio in bits per second, as a number or a predefined value such as <c>32000</c>.</summary>
    public string? BitRate { get; set; }

    /// <summary>Container format for the output audio, such as <c>wav</c>.</summary>
    public string? Container { get; set; }

    /// <summary>Encoding of the audio output, such as <c>linear16</c>, <c>mulaw</c> or <c>alaw</c>.</summary>
    public string? Encoding { get; set; }

    /// <summary>Sample rate of the output audio in Hz.</summary>
    public double? SampleRate { get; set; }

    /// <summary>
    /// URL to which Deepgram would deliver the audio asynchronously. Deprecated upstream: speech generation does not support it and rejects it.
    /// </summary>
    public string? Callback { get; set; }

    /// <summary>HTTP method of the callback request. Deprecated upstream: it is ignored with a warning.</summary>
    public DeepgramCallbackMethod? CallbackMethod { get; set; }

    /// <summary>Flux TTS only (beta): delivery register from -2 (calm) to 2 (animated). Defaults to 0.</summary>
    public int? Expressivity { get; set; }

    /// <summary>Opts out requests from the Deepgram Model Improvement Program.</summary>
    public bool? MipOptOut { get; set; }

    /// <summary>Labels the requests for identification during usage reporting.</summary>
    public IReadOnlyList<string>? Tag { get; set; }

    /// <summary>Validates the options and returns them under <c>deepgram</c>. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException">An option has a value Deepgram does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (Callback is not null && !Uri.TryCreate(Callback, UriKind.Absolute, out _))
        {
            throw AudioProviderOptionsJson.Invalid("callback", "callback must be a URL.");
        }

        if (Expressivity is < -2 or > 2)
        {
            throw AudioProviderOptionsJson.Invalid(
                "expressivity",
                "expressivity must be between -2 and 2."
            );
        }

        var json = new JsonObject();
        if (BitRate is not null)
        {
            json["bitRate"] = BitRate;
        }

        if (Container is not null)
        {
            json["container"] = Container;
        }

        if (Encoding is not null)
        {
            json["encoding"] = Encoding;
        }

        if (SampleRate is { } sampleRate)
        {
            json["sampleRate"] = sampleRate;
        }

        if (Callback is not null)
        {
            json["callback"] = Callback;
        }

        if (CallbackMethod is { } callbackMethod)
        {
            json["callbackMethod"] = callbackMethod.ToString().ToUpperInvariant();
        }

        if (Expressivity is { } expressivity)
        {
            json["expressivity"] = expressivity;
        }

        if (MipOptOut is { } mipOptOut)
        {
            json["mipOptOut"] = mipOptOut;
        }

        if (Tag is not null)
        {
            json["tag"] = AudioProviderOptionsJson.Strings(Tag);
        }

        return AudioProviderOptionsJson.Under("deepgram", json);
    }

    /// <summary>
    /// Maps to <c>parseProviderOptions</c> with <c>deepgramSpeechModelOptionsSchema</c>. Throws
    /// <see cref="InvalidArgumentException"/> when a known option has the wrong type.
    /// </summary>
    internal static void ValidateProviderOptions(JsonElement values)
    {
        foreach (var property in values.EnumerateObject())
        {
            var value = property.Value;
            var isNull = value.ValueKind == JsonValueKind.Null;
            var valid = property.Name switch
            {
                "bitRate" => isNull
                    || value.ValueKind is JsonValueKind.Number or JsonValueKind.String,
                "container" or "encoding" => isNull || value.ValueKind == JsonValueKind.String,
                "sampleRate" => isNull || value.ValueKind == JsonValueKind.Number,
                "callback" => isNull
                    || (
                        value.ValueKind == JsonValueKind.String
                        && Uri.TryCreate(value.GetStringValue(), UriKind.Absolute, out _)
                    ),
                "callbackMethod" => isNull
                    || (
                        value.ValueKind == JsonValueKind.String
                        && value.GetStringValue() is "POST" or "PUT"
                    ),
                "expressivity" => isNull
                    || (
                        value.ValueKind == JsonValueKind.Number
                        && value.TryGetInt32(out var expressivity)
                        && expressivity is >= -2 and <= 2
                    ),
                "mipOptOut" => value.ValueKind
                    is JsonValueKind.Null
                        or JsonValueKind.True
                        or JsonValueKind.False,
                "tag" => isNull
                    || value.ValueKind == JsonValueKind.String
                    || (
                        value.ValueKind == JsonValueKind.Array
                        && value
                            .EnumerateArray()
                            .All(entry => entry.ValueKind == JsonValueKind.String)
                    ),
                _ => true,
            };
            if (!valid)
            {
                throw new InvalidArgumentException(
                    "providerOptions",
                    values.GetRawText(),
                    "Invalid deepgram provider options: " + property.Name + "."
                );
            }
        }
    }
}
