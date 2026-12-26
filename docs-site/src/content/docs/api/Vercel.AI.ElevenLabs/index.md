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
| [ElevenLabsCommittedTranscriptEntities](/api/Vercel.AI.ElevenLabs/ElevenLabsCommittedTranscriptEntities/) | The entities of one committed transcript. An entry of committedTranscriptEntities. |
| [ElevenLabsCommittedTranscriptLanguage](/api/Vercel.AI.ElevenLabs/ElevenLabsCommittedTranscriptLanguage/) | The language of one committed transcript. An entry of committedTranscriptsWithTimestamps. |
| [ElevenLabsCompositionChunk](/api/Vercel.AI.ElevenLabs/ElevenLabsCompositionChunk/) | A chunk of a chunked composition plan. It is either an ElevenLabsGenerationChunk or an ElevenLabsAudioRefChunk. |
| [ElevenLabsCompositionPlan](/api/Vercel.AI.ElevenLabs/ElevenLabsCompositionPlan/) | A composition plan sent in place of the prompt: either a music_v1 plan (global styles and Sections) or a chunked plan (Chunks). Maps to compositionPlanSchema. |
| [ElevenLabsCompositionSection](/api/Vercel.AI.ElevenLabs/ElevenLabsCompositionSection/) | A section of a music_v1 composition plan. Maps to an entry of sections. |
| [ElevenLabsDialogueInput](/api/Vercel.AI.ElevenLabs/ElevenLabsDialogueInput/) | One line of a dialogue. Maps to an entry of inputs. |
| [ElevenLabsDialogueOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsDialogueOptions/) | Options for streaming a dialogue between several voices. Maps to dialogue. |
| [ElevenLabsDialogueVoiceSettings](/api/Vercel.AI.ElevenLabs/ElevenLabsDialogueVoiceSettings/) | Voice settings of a dialogue. Maps to dialogue.voiceSettings. |
| [ElevenLabsDiarizedTranscript](/api/Vercel.AI.ElevenLabs/ElevenLabsDiarizedTranscript/) | The speaker labels of one committed transcript. An entry of diarizedTranscripts. |
| [ElevenLabsEditedTranscript](/api/Vercel.AI.ElevenLabs/ElevenLabsEditedTranscript/) | The edit of one committed transcript. An entry of editedTranscripts. |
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
| [ElevenLabsRealtimeTranscriptionWord](/api/Vercel.AI.ElevenLabs/ElevenLabsRealtimeTranscriptionWord/) | A word of a realtime transcript, with ElevenLabs' field names (as in the batch words metadata). ElevenLabs sends no per-character timing on diarized words, so the field is not kept. Maps to ElevenLabsRealtimeTranscriptionWord. |
| [ElevenLabsRedactedTranscript](/api/Vercel.AI.ElevenLabs/ElevenLabsRedactedTranscript/) | The redaction of one committed transcript. An entry of redactedTranscripts. |
| [ElevenLabsResponse](/api/Vercel.AI.ElevenLabs/ElevenLabsResponse/) | Response metadata for one ElevenLabs call. |
| [ElevenLabsSectionSource](/api/Vercel.AI.ElevenLabs/ElevenLabsSectionSource/) | The part of a song a section is derived from. Maps to source_from. |
| [ElevenLabsServiceCollectionExtensions](/api/Vercel.AI.ElevenLabs/ElevenLabsServiceCollectionExtensions/) | Registers ElevenLabs. |
| [ElevenLabsSpeechModelOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechModelOptions/) | ElevenLabs speech options. Assign it to ProviderOptions as it is. Maps to ElevenLabsSpeechModelOptions of elevenlabs-speech-model-options.ts. Unknown keys of a raw dictionary are ignored when validating, like zod. |
| [ElevenLabsSpeechRequest](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechRequest/) | One ElevenLabs text-to-speech call. |
| [ElevenLabsSpeechResult](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechResult/) | Synthesized ElevenLabs audio. |
| [ElevenLabsSpeechRuntimeCapabilities](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechRuntimeCapabilities/) | Speech capabilities the ElevenLabs catalog declares beyond SpeechCapabilities. Upstream capabilities.speech.speech and capabilities.speech.streaming. |
| [ElevenLabsSpeechStreamingOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechStreamingOptions/) | Options for streaming speech over the WebSocket. Maps to streaming of ElevenLabsSpeechModelOptions. |
| [ElevenLabsStreamingTranscriptionProviderMetadata](/api/Vercel.AI.ElevenLabs/ElevenLabsStreamingTranscriptionProviderMetadata/) | The providerMetadata.elevenlabs object of the finish part of a realtime transcription stream. Each list is present only when its option was requested, and entries for commits without text are omitted. Maps to ElevenLabsStreamingTranscriptionProviderMetadata. |
| [ElevenLabsTimeRange](/api/Vercel.AI.ElevenLabs/ElevenLabsTimeRange/) | A range of a song in milliseconds. Maps to a time range of compositionPlan. |
| [ElevenLabsTranscriptEntity](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptEntity/) | One detected entity. |
| [ElevenLabsTranscriptionModelOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionModelOptions/) | ElevenLabs transcription options. Assign it to ProviderOptions as it is. Maps to ElevenLabsTranscriptionModelOptions of elevenlabs-transcription-model-options.ts. Explicit null values of a raw dictionary count as absent, like nullish(). Unknown keys are ignored, like zod. |
| [ElevenLabsTranscriptionRequest](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionRequest/) | Provider options and headers for one ElevenLabs transcription. |
| [ElevenLabsTranscriptionResult](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionResult/) | ElevenLabs transcription with word timings and response metadata. |
| [ElevenLabsTranscriptionRuntimeCapabilities](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionRuntimeCapabilities/) | Transcription capabilities the ElevenLabs catalog declares beyond TranscriptionCapabilities. Upstream capabilities.transcription.timestamps, capabilities.transcription.languageDetection and capabilities.transcription.turnPrediction. |
| [ElevenLabsTranscriptionStreamingOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionStreamingOptions/) | Options for realtime transcription. Maps to streaming of ElevenLabsTranscriptionModelOptions. |
| [ElevenLabsValidationIssue](/api/Vercel.AI.ElevenLabs/ElevenLabsValidationIssue/) | One FastAPI validation issue from an ElevenLabs detail array. |
| [ElevenLabsVoiceSettings](/api/Vercel.AI.ElevenLabs/ElevenLabsVoiceSettings/) | Voice settings of a speech request. Maps to voiceSettings. |

## Enums

| Type | Summary |
| --- | --- |
| [ElevenLabsCommitStrategy](/api/Vercel.AI.ElevenLabs/ElevenLabsCommitStrategy/) | When the realtime transcript is committed. Maps to the commitStrategy enum. |
| [ElevenLabsConditionStrength](/api/Vercel.AI.ElevenLabs/ElevenLabsConditionStrength/) | How strongly a chunk follows its conditioning reference. Maps to the condition_strength enum. |
| [ElevenLabsContextAdherence](/api/Vercel.AI.ElevenLabs/ElevenLabsContextAdherence/) | How closely a chunk follows its context. Maps to the context_adherence enum. |
| [ElevenLabsEntityRedactionMode](/api/Vercel.AI.ElevenLabs/ElevenLabsEntityRedactionMode/) | How redacted entities are written. Maps to the entityRedactionMode enum. |
| [ElevenLabsFileFormat](/api/Vercel.AI.ElevenLabs/ElevenLabsFileFormat/) | The format of the audio file. Maps to the fileFormat enum. |
| [ElevenLabsNumbersFormat](/api/Vercel.AI.ElevenLabs/ElevenLabsNumbersFormat/) | How numbers are written in a batch transcript. Maps to the numbersFormat enum. |
| [ElevenLabsTextNormalization](/api/Vercel.AI.ElevenLabs/ElevenLabsTextNormalization/) | Whether the text is normalized before it is spoken. Maps to the applyTextNormalization enum. |
| [ElevenLabsTimestampsGranularity](/api/Vercel.AI.ElevenLabs/ElevenLabsTimestampsGranularity/) | The granularity of transcript timestamps. Maps to the timestampsGranularity enum. |
