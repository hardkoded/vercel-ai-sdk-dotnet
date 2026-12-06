// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;

namespace Vercel.AI.Deepgram;

/// <summary>
/// Validation of <c>providerOptions.deepgram</c> for speech. Maps to <c>deepgram-speech-model-options.ts</c>.
/// </summary>
internal static class DeepgramSpeechModelOptions
{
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
                        && Uri.TryCreate(value.GetString(), UriKind.Absolute, out _)
                    ),
                "callbackMethod" => isNull
                    || (
                        value.ValueKind == JsonValueKind.String
                        && value.GetString() is "POST" or "PUT"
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
