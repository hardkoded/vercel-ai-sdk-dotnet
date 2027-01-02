// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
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

    // The voice family that a voice name starts with. `aura-2-` ids also start with `aura-`, so the longest family wins.
    // Maps to `getVoiceNameFamily`.
    private static string? GetVoiceNameFamily(string voice) =>
        DeepgramModelCatalog
            .DeepgramSpeechModelIds.Where(family =>
                voice == family || voice.StartsWith(family + "-", StringComparison.Ordinal)
            )
            .OrderByDescending(family => family.Length)
            .FirstOrDefault();

    /// <summary>
    /// Deepgram embeds voice and language in the model id (<c>&lt;family&gt;-&lt;voice&gt;-&lt;language&gt;</c>, e.g. <c>aura-2-thalia-en</c>).
    /// Bare family ids compose the upstream model id from the voice and language call options; full voice ids pass through.
    /// The voice can be a bare name (<c>thalia</c>) or Deepgram's full name for a voice of the same family
    /// (<c>aura-2-thalia-en</c>), which is used as is.
    /// Maps to <c>composeDeepgramSpeechModelId</c>.
    /// </summary>
    internal static string ComposeDeepgramSpeechModelId(
        string modelId,
        string? voice,
        string? language,
        List<ModelWarning> warnings
    )
    {
        var voiceFamily = DeepgramModelCatalog.GetDeepgramSpeechModelEntry(modelId).VoiceFamily;
        if (voiceFamily is null)
        {
            return modelId;
        }

        var family = voiceFamily.Name;
        var requestedLanguage = language == "auto" ? null : language;
        var voiceName = voice?.Trim();
        if (voiceName is null || voiceName.Length == 0)
        {
            voiceName = voiceFamily.DefaultVoice;
            if (requestedLanguage is { Length: > 0 } and not "en")
            {
                throw new AiSdkException(
                    "Deepgram speech model \""
                        + modelId
                        + "\" requires a `voice` to be set for language \""
                        + DeepgramWarningText.SanitizeWarningText(requestedLanguage)
                        + "\": the default voice \""
                        + voiceName
                        + "\" is English. Set `voice` to a voice that speaks this language."
                );
            }
        }

        // Voice names have no hyphens, so what follows the name is its language.
        string[] nameParts = voiceName.StartsWith(family + "-", StringComparison.Ordinal)
            ? voiceName.Substring(family.Length + 1).Split('-')
            : [voiceName];
        var voiceLanguage = string.Join("-", nameParts.Skip(1));
        var upstreamLanguage =
            voiceLanguage.Length > 0 ? voiceLanguage
            : requestedLanguage is { Length: > 0 } ? requestedLanguage
            : "en";
        var upstreamModelId = family + "-" + nameParts[0] + "-" + upstreamLanguage;

        // A full voice name must not change the model, such as `aura` with `aura-2-thalia-en`.
        var otherFamily = GetVoiceNameFamily(voiceName);
        if (otherFamily is not null && otherFamily != family)
        {
            throw new InvalidArgumentException(
                "voice",
                voiceName,
                "Deepgram voice \""
                    + DeepgramWarningText.SanitizeWarningText(voiceName)
                    + "\" belongs to \""
                    + otherFamily
                    + "\" and cannot be used with speech model \""
                    + modelId
                    + "\". Use a \""
                    + modelId
                    + "\" voice, or the speech model \""
                    + otherFamily
                    + "\"."
            );
        }

        if (language == "auto")
        {
            warnings.Add(
                new CompatibilityWarning(
                    "language",
                    "Deepgram TTS models do not support automatic language detection. Language \""
                        + DeepgramWarningText.SanitizeWarningText(upstreamLanguage)
                        + "\" was used instead."
                )
            );
        }
        else if (requestedLanguage is { Length: > 0 } && requestedLanguage != upstreamLanguage)
        {
            warnings.Add(
                new UnsupportedWarning(
                    "language",
                    "Deepgram voice \""
                        + DeepgramWarningText.SanitizeWarningText(voiceName)
                        + "\" includes its language. Language parameter \""
                        + DeepgramWarningText.SanitizeWarningText(requestedLanguage)
                        + "\" was ignored."
                )
            );
        }

        return upstreamModelId;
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
