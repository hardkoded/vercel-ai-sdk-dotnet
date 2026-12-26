---
title: "Vercel.AI.Cartesia"
description: "Public types in the `Vercel.AI.Cartesia` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Cartesia"
---

[API reference](/api/)

Public types in the `Vercel.AI.Cartesia` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [CartesiaModelCapabilitiesLookup](/api/Vercel.AI.Cartesia/CartesiaModelCapabilitiesLookup/) | Public model capability lookup. Upstream cartesiaModelCapabilities. |
| [CartesiaModelCatalog](/api/Vercel.AI.Cartesia/CartesiaModelCatalog/) | Cartesia model catalog. Maps to cartesia-model-catalog.ts. |
| [CartesiaOptions](/api/Vercel.AI.Cartesia/CartesiaOptions/) | Cartesia settings. |
| [CartesiaProvider](/api/Vercel.AI.Cartesia/CartesiaProvider/) | Cartesia provider. |
| [CartesiaRealtimeCapabilities](/api/Vercel.AI.Cartesia/CartesiaRealtimeCapabilities/) | Realtime capabilities of a Cartesia model. Maps to the realtime section of getCartesiaRealtimeModelEntry. |
| [CartesiaRealtimeClientSecret](/api/Vercel.AI.Cartesia/CartesiaRealtimeClientSecret/) | A realtime client secret. Maps to RealtimeModelV4ClientSecretResult. |
| [CartesiaRealtimeFactory](/api/Vercel.AI.Cartesia/CartesiaRealtimeFactory/) | Creates Cartesia realtime models and client secrets. Maps to experimental_realtime. |
| [CartesiaRealtimeModel](/api/Vercel.AI.Cartesia/CartesiaRealtimeModel/) | Realtime Ink model using Cartesia's STT WebSocket APIs. Maps to CartesiaRealtimeModel. |
| [CartesiaRealtimeModelConfig](/api/Vercel.AI.Cartesia/CartesiaRealtimeModelConfig/) | Settings of CartesiaRealtimeModel. Maps to CartesiaRealtimeModelConfig. |
| [CartesiaServiceCollectionExtensions](/api/Vercel.AI.Cartesia/CartesiaServiceCollectionExtensions/) | Registers Cartesia. |
| [CartesiaSpeechModel](/api/Vercel.AI.Cartesia/CartesiaSpeechModel/) | Cartesia text-to-speech model. Posts to /tts/bytes. |
| [CartesiaSpeechModelOptions](/api/Vercel.AI.Cartesia/CartesiaSpeechModelOptions/) | Cartesia speech options. Assign it to ProviderOptions as it is. Maps to CartesiaSpeechModelOptions of cartesia-speech-model-options.ts. |
| [CartesiaStreamingTranscriptionOptions](/api/Vercel.AI.Cartesia/CartesiaStreamingTranscriptionOptions/) | Options for realtime Ink 2 transcription over WebSocket. Maps to streaming of CartesiaTranscriptionModelOptions. |
| [CartesiaTranscriptionCapabilities](/api/Vercel.AI.Cartesia/CartesiaTranscriptionCapabilities/) | Capabilities of a Cartesia transcription model id. Maps to getCartesiaTranscriptionModelEntry. |
| [CartesiaTranscriptionModel](/api/Vercel.AI.Cartesia/CartesiaTranscriptionModel/) | Cartesia batch transcription model. Posts multipart audio to /stt. |
| [CartesiaTranscriptionModelOptions](/api/Vercel.AI.Cartesia/CartesiaTranscriptionModelOptions/) | Cartesia transcription options. Assign it to ProviderOptions as it is. Maps to CartesiaTranscriptionModelOptions of cartesia-transcription-model-options.ts. |

## Enums

| Type | Summary |
| --- | --- |
| [CartesiaSpeechContainer](/api/Vercel.AI.Cartesia/CartesiaSpeechContainer/) | Container format of the speech output. Maps to the container enum. |
| [CartesiaSpeechEmotion](/api/Vercel.AI.Cartesia/CartesiaSpeechEmotion/) | Emotion of the generated speech. Maps to cartesiaSpeechEmotions. |
| [CartesiaSpeechEncoding](/api/Vercel.AI.Cartesia/CartesiaSpeechEncoding/) | Encoding of the speech output. Maps to the encoding enum. |
| [CartesiaStreamingEncoding](/api/Vercel.AI.Cartesia/CartesiaStreamingEncoding/) | Raw audio encoding sent to Ink 2. Maps to cartesiaStreamingEncodingSchema. |
| [CartesiaTimestampGranularity](/api/Vercel.AI.Cartesia/CartesiaTimestampGranularity/) | Timestamp granularity of a transcript. Maps to the timestampGranularities enum. |
