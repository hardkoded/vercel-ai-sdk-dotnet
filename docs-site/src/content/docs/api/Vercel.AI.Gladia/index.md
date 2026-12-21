---
title: "Vercel.AI.Gladia"
description: "Public types in the `Vercel.AI.Gladia` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Gladia"
---

[API reference](/api/)

Public types in the `Vercel.AI.Gladia` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [GladiaAudioToLlmConfig](/api/Vercel.AI.Gladia/GladiaAudioToLlmConfig/) | Maps to the audioToLlmConfig option. |
| [GladiaCallbackConfig](/api/Vercel.AI.Gladia/GladiaCallbackConfig/) | Maps to the callbackConfig option. |
| [GladiaCodeSwitchingConfig](/api/Vercel.AI.Gladia/GladiaCodeSwitchingConfig/) | Maps to the deprecated codeSwitchingConfig option. |
| [GladiaCustomSpellingConfig](/api/Vercel.AI.Gladia/GladiaCustomSpellingConfig/) | Maps to the customSpellingConfig option. |
| [GladiaCustomVocabularyConfig](/api/Vercel.AI.Gladia/GladiaCustomVocabularyConfig/) | Maps to the customVocabularyConfig option. |
| [GladiaDiarizationConfig](/api/Vercel.AI.Gladia/GladiaDiarizationConfig/) | Maps to the diarizationConfig option. |
| [GladiaError](/api/Vercel.AI.Gladia/GladiaError/) | Parses Gladia error JSON. |
| [GladiaErrorData](/api/Vercel.AI.Gladia/GladiaErrorData/) | Parsed Gladia error payload. |
| [GladiaErrorParseResult](/api/Vercel.AI.Gladia/GladiaErrorParseResult/) | Result of parsing a Gladia error body. |
| [GladiaLanguageConfig](/api/Vercel.AI.Gladia/GladiaLanguageConfig/) | Maps to the languageConfig option. |
| [GladiaModelCapabilitiesLookup](/api/Vercel.AI.Gladia/GladiaModelCapabilitiesLookup/) | Public model capability lookup. Upstream gladiaModelCapabilities. |
| [GladiaOptions](/api/Vercel.AI.Gladia/GladiaOptions/) | Gladia settings. |
| [GladiaPiiRedactionConfig](/api/Vercel.AI.Gladia/GladiaPiiRedactionConfig/) | Maps to the piiRedactionConfig option. |
| [GladiaProvider](/api/Vercel.AI.Gladia/GladiaProvider/) | Gladia pre-recorded transcription provider. |
| [GladiaProvider.GladiaTranscriptionModel](/api/Vercel.AI.Gladia/GladiaProvider.GladiaTranscriptionModel/) | Uploads audio, starts a pre-recorded job, and reads the result. |
| [GladiaServiceCollectionExtensions](/api/Vercel.AI.Gladia/GladiaServiceCollectionExtensions/) | Registers Gladia. |
| [GladiaStructuredDataExtractionConfig](/api/Vercel.AI.Gladia/GladiaStructuredDataExtractionConfig/) | Maps to the structuredDataExtractionConfig option. |
| [GladiaSubtitlesConfig](/api/Vercel.AI.Gladia/GladiaSubtitlesConfig/) | Maps to the subtitlesConfig option. |
| [GladiaSummarizationConfig](/api/Vercel.AI.Gladia/GladiaSummarizationConfig/) | Maps to the summarizationConfig option. |
| [GladiaTranscriptionJobResultException](/api/Vercel.AI.Gladia/GladiaTranscriptionJobResultException/) | Cause of the TranscriptionJobFailed error. Carries the Gladia result that upstream passes as cause. .NET-only: a JavaScript cause can be any value, but an Exception cause must be an exception. |
| [GladiaTranscriptionModelOptions](/api/Vercel.AI.Gladia/GladiaTranscriptionModelOptions/) | Gladia transcription options, sent under providerOptions.gladia. Assign it to GladiaTranscriptionRequest.ProviderOptions as it is. Maps to GladiaTranscriptionModelOptions of gladia-transcription-model-options.ts. Source of truth: https://api.gladia.io/openapi.json, InitTranscriptionRequest. |
| [GladiaTranscriptionRequest](/api/Vercel.AI.Gladia/GladiaTranscriptionRequest/) | Headers and extra pre-recorded fields for one Gladia transcription. |
| [GladiaTranscriptionResponse](/api/Vercel.AI.Gladia/GladiaTranscriptionResponse/) | Gladia response metadata. |
| [GladiaTranscriptionResult](/api/Vercel.AI.Gladia/GladiaTranscriptionResult/) | Gladia transcription, including utterance metadata. |
| [GladiaTranscriptionSegment](/api/Vercel.AI.Gladia/GladiaTranscriptionSegment/) | One Gladia utterance mapped to a segment. |
| [GladiaTranslationConfig](/api/Vercel.AI.Gladia/GladiaTranslationConfig/) | Maps to the translationConfig option. |
| [GladiaVocabularyEntry](/api/Vercel.AI.Gladia/GladiaVocabularyEntry/) | A custom vocabulary entry: a plain word, or a word with an intensity, pronunciations and a language. |

## Enums

| Type | Summary |
| --- | --- |
| [GladiaCallbackMethod](/api/Vercel.AI.Gladia/GladiaCallbackMethod/) | HTTP method of a Gladia callback. Maps to the callbackConfig.method enum. |
| [GladiaPiiProcessedTextType](/api/Vercel.AI.Gladia/GladiaPiiProcessedTextType/) | How redacted text is represented. Maps to the piiRedactionConfig.processedTextType enum. |
| [GladiaSubtitleFormat](/api/Vercel.AI.Gladia/GladiaSubtitleFormat/) | Subtitle format. Maps to the subtitlesConfig.formats enum. |
| [GladiaSubtitleStyle](/api/Vercel.AI.Gladia/GladiaSubtitleStyle/) | Subtitle style. Maps to the subtitlesConfig.style enum. |
| [GladiaSummarizationType](/api/Vercel.AI.Gladia/GladiaSummarizationType/) | Summary type. Maps to the summarizationConfig.type enum. |
| [GladiaTranslationModel](/api/Vercel.AI.Gladia/GladiaTranslationModel/) | Translation model. Maps to the translationConfig.model enum. |
