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
| [ElevenLabsError](/api/Vercel.AI.ElevenLabs/ElevenLabsError/) | Parses ElevenLabs error JSON. |
| [ElevenLabsErrorData](/api/Vercel.AI.ElevenLabs/ElevenLabsErrorData/) | Parsed ElevenLabs error body. |
| [ElevenLabsErrorDetail](/api/Vercel.AI.ElevenLabs/ElevenLabsErrorDetail/) | ElevenLabs API error details. |
| [ElevenLabsErrorLocation](/api/Vercel.AI.ElevenLabs/ElevenLabsErrorLocation/) | One string or number in a FastAPI validation issue location. |
| [ElevenLabsErrorParseResult](/api/Vercel.AI.ElevenLabs/ElevenLabsErrorParseResult/) | Result of parsing an ElevenLabs error body. |
| [ElevenLabsFailedResponseHandler](/api/Vercel.AI.ElevenLabs/ElevenLabsFailedResponseHandler/) | Creates .NET API exceptions from ElevenLabs failed JSON responses. |
| [ElevenLabsLegacyError](/api/Vercel.AI.ElevenLabs/ElevenLabsLegacyError/) | Legacy ElevenLabs error object. |
| [ElevenLabsModelCapabilitiesLookup](/api/Vercel.AI.ElevenLabs/ElevenLabsModelCapabilitiesLookup/) | Public model capability lookup. Upstream elevenLabsModelCapabilities. |
| [ElevenLabsModelCapabilitiesResult](/api/Vercel.AI.ElevenLabs/ElevenLabsModelCapabilitiesResult/) | Result of Get(string): the shared metadata plus the capability keys ModelCapabilities does not declare. |
| [ElevenLabsMusicResponse](/api/Vercel.AI.ElevenLabs/ElevenLabsMusicResponse/) | Reads the multipart/mixed response of /v1/music/detailed. Maps to elevenlabs-music-response.ts. |
| [ElevenLabsMusicTimestampsResponse](/api/Vercel.AI.ElevenLabs/ElevenLabsMusicTimestampsResponse/) | Audio and optional lyric word timings from /v1/music/detailed. Maps to ElevenLabsMusicTimestampsResponse. |
| [ElevenLabsMusicWordTimestamp](/api/Vercel.AI.ElevenLabs/ElevenLabsMusicWordTimestamp/) | One lyric word with its start and end time in milliseconds. |
| [ElevenLabsOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsOptions/) | ElevenLabs settings. |
| [ElevenLabsProvider](/api/Vercel.AI.ElevenLabs/ElevenLabsProvider/) | ElevenLabs provider. |
| [ElevenLabsProvider.ElevenLabsSpeechModel](/api/Vercel.AI.ElevenLabs/ElevenLabsProvider.ElevenLabsSpeechModel/) | ElevenLabs text-to-speech model. |
| [ElevenLabsProvider.ElevenLabsTranscriptionModel](/api/Vercel.AI.ElevenLabs/ElevenLabsProvider.ElevenLabsTranscriptionModel/) | ElevenLabs batch speech-to-text model. |
| [ElevenLabsResponse](/api/Vercel.AI.ElevenLabs/ElevenLabsResponse/) | Response metadata for one ElevenLabs call. |
| [ElevenLabsServiceCollectionExtensions](/api/Vercel.AI.ElevenLabs/ElevenLabsServiceCollectionExtensions/) | Registers ElevenLabs. |
| [ElevenLabsSpeechRequest](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechRequest/) | One ElevenLabs text-to-speech call. |
| [ElevenLabsSpeechResult](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechResult/) | Synthesized ElevenLabs audio. |
| [ElevenLabsSpeechRuntimeCapabilities](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechRuntimeCapabilities/) | Speech capabilities the ElevenLabs catalog declares beyond SpeechCapabilities. Upstream capabilities.speech.speech and capabilities.speech.streaming. |
| [ElevenLabsTranscriptionRequest](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionRequest/) | Provider options and headers for one ElevenLabs transcription. |
| [ElevenLabsTranscriptionResult](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionResult/) | ElevenLabs transcription with word timings and response metadata. |
| [ElevenLabsTranscriptionRuntimeCapabilities](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionRuntimeCapabilities/) | Transcription capabilities the ElevenLabs catalog declares beyond TranscriptionCapabilities. Upstream capabilities.transcription.timestamps and capabilities.transcription.languageDetection. |
| [ElevenLabsValidationIssue](/api/Vercel.AI.ElevenLabs/ElevenLabsValidationIssue/) | One FastAPI validation issue from an ElevenLabs detail array. |
