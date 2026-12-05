// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace Vercel.AI.Deepgram;

/// <summary>Maps to <c>deepgram-speech-model-id.ts</c>.</summary>
internal static class DeepgramSpeechModelId
{
    /// <summary>
    /// Flux TTS voices (<c>flux-&lt;voice&gt;-&lt;language&gt;</c>) are served only by <c>/v2/speak</c>; Aura voices only by <c>/v1/speak</c>.
    /// Maps to <c>isDeepgramFluxSpeechModelId</c>.
    /// </summary>
    internal static bool IsDeepgramFluxSpeechModelId(string modelId) =>
        DeepgramModelCatalog.GetDeepgramSpeechModelEntry(modelId).Flux;

    /// <summary>
    /// Deepgram embeds voice and language in the model id (<c>&lt;family&gt;-&lt;voice&gt;-&lt;language&gt;</c>, e.g. <c>aura-2-thalia-en</c>).
    /// Bare family ids compose the upstream model id from the voice and language call options; full voice ids pass through.
    /// Maps to <c>composeDeepgramSpeechModelId</c>.
    /// </summary>
    internal static string ComposeDeepgramSpeechModelId(
        string modelId,
        string? voice,
        string? language,
        List<ModelWarning> warnings
    )
    {
        if (!DeepgramModelCatalog.GetDeepgramSpeechModelEntry(modelId).VoiceFamily)
        {
            return modelId;
        }

        var trimmedVoice = voice?.Trim();
        if (string.IsNullOrEmpty(trimmedVoice))
        {
            throw new AiSdkException(
                "Deepgram speech model \""
                    + modelId
                    + "\" requires a `voice` to be set (e.g. voice: '"
                    + (IsDeepgramFluxSpeechModelId(modelId) ? "haley" : "thalia")
                    + "')."
            );
        }

        if (language == "auto")
        {
            warnings.Add(
                new CompatibilityWarning(
                    "language",
                    "Deepgram TTS models do not support automatic language detection. Language \"en\" was used instead."
                )
            );
        }

        return modelId
            + "-"
            + trimmedVoice
            + "-"
            + (!string.IsNullOrEmpty(language) && language != "auto" ? language : "en");
    }

    /// <summary>Full voice model ids embed the voice in the model id, so a voice call option cannot compose. Maps to <c>getIgnoredVoiceWarning</c>.</summary>
    internal static ModelWarning? GetIgnoredVoiceWarning(
        string modelId,
        string upstreamModelId,
        string? voice
    ) =>
        upstreamModelId == modelId && !string.IsNullOrEmpty(voice) && voice != modelId
            ? new UnsupportedWarning(
                "voice",
                "Deepgram TTS models embed the voice in the model ID. The voice parameter \""
                    + DeepgramWarningText.SanitizeWarningText(voice!)
                    + "\" was ignored. Use the model ID to select a voice (e.g., \"aura-2-helena-en\")."
            )
            : null;

    /// <summary>
    /// Full voice model ids are already language-specific; the language was consumed when composing from a voice family id.
    /// Maps to <c>getIgnoredLanguageWarning</c>.
    /// </summary>
    internal static ModelWarning? GetIgnoredLanguageWarning(
        string modelId,
        string upstreamModelId,
        string? language
    ) =>
        upstreamModelId == modelId && !string.IsNullOrEmpty(language)
            ? new UnsupportedWarning(
                "language",
                "Deepgram TTS models are language-specific via the model ID. Language parameter \""
                    + DeepgramWarningText.SanitizeWarningText(language!)
                    + "\" was ignored. Select a model with the appropriate language suffix (e.g., \"-en\" for English)."
            )
            : null;
}
