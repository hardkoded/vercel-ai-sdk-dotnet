// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAI;

/// <summary>
/// OpenAI speech model options. Assign it to <c>ProviderOptions</c> as it is. Routers that also call the OpenAI
/// speech API (Azure) accept the same options under their own key. Maps to <c>OpenAISpeechModelOptions</c> of
/// <c>openai-speech-model-options.ts</c>.
/// </summary>
public sealed class OpenAISpeechModelOptions : SharedProviderOptions
{
    private static readonly string[] ShapeKeys = ["instructions", "speed"];

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Control the voice of the generated audio, for example <c>Speak in a slow and steady tone</c>.</summary>
    public string? Instructions { get; set; }

    /// <summary>Speed of the generated audio, from 0.25 to 4.0.</summary>
    public double? Speed { get; set; }

    /// <summary>The option keys. Maps to <c>openaiSpeechModelOptionsShape</c>.</summary>
    public static IReadOnlyList<string> Shape()
    {
        return ShapeKeys;
    }

    /// <summary>Validates the options and returns them under <c>openai</c>. Options that are not set are omitted.</summary>
    /// <exception cref="Vercel.AI.Operations.InvalidArgumentException">An option has a value OpenAI does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        AudioProviderOptionsJson.CheckRange("speed", Speed, 0.25, 4.0);
        var json = new JsonObject();
        json.Set("instructions", Instructions);
        json.Set("speed", Speed);
        return AudioProviderOptionsJson.Under("openai", json);
    }
}
