---
title: "Vercel.AI.ElevenLabs"
description: "Public types in the `Vercel.AI.ElevenLabs` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.ElevenLabs"
---

[API reference](/api/)

Public types in the `Vercel.AI.ElevenLabs` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [ElevenLabsAudioRefChunk](/api/Vercel.AI.ElevenLabs/ElevenLabsAudioRefChunk/) | A chunk that reuses a range of an existing song. Maps to audioRefChunk. |
| [ElevenLabsCompositionChunk](/api/Vercel.AI.ElevenLabs/ElevenLabsCompositionChunk/) | A chunk of a chunked composition plan. It is either an ElevenLabsGenerationChunk or an ElevenLabsAudioRefChunk. |
| [ElevenLabsCompositionPlan](/api/Vercel.AI.ElevenLabs/ElevenLabsCompositionPlan/) | A composition plan sent in place of the prompt: either a musicv1 plan (global styles and Sections) or a chunked plan (Chunks). Maps to compositionPlanSchema. |
| [ElevenLabsCompositionSection](/api/Vercel.AI.ElevenLabs/ElevenLabsCompositionSection/) | A section of a musicv1 composition plan. Maps to an entry of sections. |
| [ElevenLabsDialogueInput](/api/Vercel.AI.ElevenLabs/ElevenLabsDialogueInput/) | One line of a dialogue. Maps to an entry of inputs. |
| [ElevenLabsDialogueOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsDialogueOptions/) | Options for streaming a dialogue between several voices. Maps to dialogue. |
| [ElevenLabsDialogueVoiceSettings](/api/Vercel.AI.ElevenLabs/ElevenLabsDialogueVoiceSettings/) | Voice settings of a dialogue. Maps to dialogue.voiceSettings. |
| [ElevenLabsError](/api/Vercel.AI.ElevenLabs/ElevenLabsError/) | Parses ElevenLabs error JSON. |
| [ElevenLabsErrorData](/api/Vercel.AI.ElevenLabs/ElevenLabsErrorData/) | Parsed ElevenLabs error body. |
| [ElevenLabsErrorDetail](/api/Vercel.AI.ElevenLabs/ElevenLabsErrorDetail/) | ElevenLabs API error details. |
| [ElevenLabsErrorLocation](/api/Vercel.AI.ElevenLabs/ElevenLabsErrorLocation/) | One string or number in a FastAPI validation issue location. |
| [ElevenLabsErrorParseResult](/api/Vercel.AI.ElevenLabs/ElevenLabsErrorParseResult/) | Result of parsing an ElevenLabs error body. |
| [ElevenLabsFailedResponseHandler](/api/Vercel.AI.ElevenLabs/ElevenLabsFailedResponseHandler/) | Creates .NET API exceptions from ElevenLabs failed JSON responses. |
| [ElevenLabsGenerationChunk](/api/Vercel.AI.ElevenLabs/ElevenLabsGenerationChunk/) | A chunk of generated music. Maps to generationChunk. |
| [ElevenLabsLegacyError](/api/Vercel.AI.ElevenLabs/ElevenLabsLegacyError/) | Legacy ElevenLabs error object. |
| [ElevenLabsModelCapabilitiesLookup](/api/Vercel.AI.ElevenLabs/ElevenLabsModelCapabilitiesLookup/) | Public model capability lookup. Upstream elevenLabsModelCapabilities. |
| [ElevenLabsModelCapabilitiesResult](/api/Vercel.AI.ElevenLabs/ElevenLabsModelCapabilitiesResult/) | Result of Get(string): the shared metadata plus the capability keys ModelCapabilities does not declare. |
| [ElevenLabsMusicResponse](/api/Vercel.AI.ElevenLabs/ElevenLabsMusicResponse/) | Reads the multipart/mixed response of /v1/music/detailed. Maps to elevenlabs-music-response.ts. |
| [ElevenLabsMusicTimestampsResponse](/api/Vercel.AI.ElevenLabs/ElevenLabsMusicTimestampsResponse/) | Audio and optional lyric word timings from /v1/music/detailed. Maps to ElevenLabsMusicTimestampsResponse. |
| [ElevenLabsMusicWordTimestamp](/api/Vercel.AI.ElevenLabs/ElevenLabsMusicWordTimestamp/) | One lyric word with its start and end time in milliseconds. |
| [ElevenLabsOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsOptions/) | ElevenLabs settings. |
| [ElevenLabsPronunciationDictionaryLocator](/api/Vercel.AI.ElevenLabs/ElevenLabsPronunciationDictionaryLocator/) | A pronunciation dictionary to apply. Maps to an entry of pronunciationDictionaryLocators. |
| [ElevenLabsProvider](/api/Vercel.AI.ElevenLabs/ElevenLabsProvider/) | ElevenLabs provider. |
| [ElevenLabsProvider.ElevenLabsSpeechModel](/api/Vercel.AI.ElevenLabs/ElevenLabsProvider.ElevenLabsSpeechModel/) | ElevenLabs text-to-speech model. |
| [ElevenLabsProvider.ElevenLabsTranscriptionModel](/api/Vercel.AI.ElevenLabs/ElevenLabsProvider.ElevenLabsTranscriptionModel/) | ElevenLabs batch speech-to-text model. |
| [ElevenLabsResponse](/api/Vercel.AI.ElevenLabs/ElevenLabsResponse/) | Response metadata for one ElevenLabs call. |
| [ElevenLabsSectionSource](/api/Vercel.AI.ElevenLabs/ElevenLabsSectionSource/) | The part of a song a section is derived from. Maps to sourcefrom. |
| [ElevenLabsServiceCollectionExtensions](/api/Vercel.AI.ElevenLabs/ElevenLabsServiceCollectionExtensions/) | Registers ElevenLabs. |
| [ElevenLabsSpeechModelOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechModelOptions/) | ElevenLabs speech options. Assign it to ProviderOptions as it is. Maps to ElevenLabsSpeechModelOptions of elevenlabs-speech-model-options.ts. Unknown keys of a raw dictionary are ignored when validating, like zod. |
| [ElevenLabsSpeechRequest](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechRequest/) | One ElevenLabs text-to-speech call. |
| [ElevenLabsSpeechResult](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechResult/) | Synthesized ElevenLabs audio. |
| [ElevenLabsSpeechRuntimeCapabilities](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechRuntimeCapabilities/) | Speech capabilities the ElevenLabs catalog declares beyond SpeechCapabilities. Upstream capabilities.speech.speech and capabilities.speech.streaming. |
| [ElevenLabsSpeechStreamingOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechStreamingOptions/) | Options for streaming speech over the WebSocket. Maps to streaming of ElevenLabsSpeechModelOptions. |
| [ElevenLabsTimeRange](/api/Vercel.AI.ElevenLabs/ElevenLabsTimeRange/) | A range of a song in milliseconds. Maps to a time range of compositionPlan. |
| [ElevenLabsTranscriptionModelOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionModelOptions/) | ElevenLabs transcription options. Assign it to ProviderOptions as it is. Maps to ElevenLabsTranscriptionModelOptions of elevenlabs-transcription-model-options.ts. Explicit null values of a raw dictionary count as absent, like nullish(). Unknown keys are ignored, like zod. |
| [ElevenLabsTranscriptionRequest](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionRequest/) | Provider options and headers for one ElevenLabs transcription. |
| [ElevenLabsTranscriptionResult](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionResult/) | ElevenLabs transcription with word timings and response metadata. |
| [ElevenLabsTranscriptionRuntimeCapabilities](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionRuntimeCapabilities/) | Transcription capabilities the ElevenLabs catalog declares beyond TranscriptionCapabilities. Upstream capabilities.transcription.timestamps and capabilities.transcription.languageDetection. |
| [ElevenLabsTranscriptionStreamingOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionStreamingOptions/) | Options for realtime transcription. Maps to streaming of ElevenLabsTranscriptionModelOptions. |
| [ElevenLabsValidationIssue](/api/Vercel.AI.ElevenLabs/ElevenLabsValidationIssue/) | One FastAPI validation issue from an ElevenLabs detail array. |
| [ElevenLabsVoiceSettings](/api/Vercel.AI.ElevenLabs/ElevenLabsVoiceSettings/) | Voice settings of a speech request. Maps to voiceSettings. |

## Enums

| Type | Summary |
| --- | --- |
| [ElevenLabsCommitStrategy](/api/Vercel.AI.ElevenLabs/ElevenLabsCommitStrategy/) | When the realtime transcript is committed. Maps to the commitStrategy enum. |
| [ElevenLabsConditionStrength](/api/Vercel.AI.ElevenLabs/ElevenLabsConditionStrength/) | How strongly a chunk follows its conditioning reference. Maps to the conditionstrength enum. |
| [ElevenLabsContextAdherence](/api/Vercel.AI.ElevenLabs/ElevenLabsContextAdherence/) | How closely a chunk follows its context. Maps to the contextadherence enum. |
| [ElevenLabsFileFormat](/api/Vercel.AI.ElevenLabs/ElevenLabsFileFormat/) | The format of the audio file. Maps to the fileFormat enum. |
| [ElevenLabsTextNormalization](/api/Vercel.AI.ElevenLabs/ElevenLabsTextNormalization/) | Whether the text is normalized before it is spoken. Maps to the applyTextNormalization enum. |
| [ElevenLabsTimestampsGranularity](/api/Vercel.AI.ElevenLabs/ElevenLabsTimestampsGranularity/) | The granularity of transcript timestamps. Maps to the timestampsGranularity enum. |
