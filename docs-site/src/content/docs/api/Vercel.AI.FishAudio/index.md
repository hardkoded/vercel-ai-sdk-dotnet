---
title: "Vercel.AI.FishAudio"
description: "Public types in the `Vercel.AI.FishAudio` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.FishAudio"
---

[API reference](/api/)

Public types in the `Vercel.AI.FishAudio` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [FishAudioModelCapabilitiesLookup](/api/Vercel.AI.FishAudio/FishAudioModelCapabilitiesLookup/) | Public model capability lookup. Upstream fishAudioModelCapabilities. |
| [FishAudioProvider](/api/Vercel.AI.FishAudio/FishAudioProvider/) | FishAudio provider. |
| [FishAudioProvider.FishSpeechModel](/api/Vercel.AI.FishAudio/FishAudioProvider.FishSpeechModel/) | Fish Audio speech model. Posts to /v1/tts and selects the model with a model header. |
| [FishAudioProvider.FishTranscriptionModel](/api/Vercel.AI.FishAudio/FishAudioProvider.FishTranscriptionModel/) | Fish Audio transcription model. Posts multipart audio to /v1/asr and selects the model with a model header. |
| [FishAudioProviderCallResult](/api/Vercel.AI.FishAudio/FishAudioProviderCallResult/) | Result of Call(string), upstream { speech: FishAudioSpeechModel }. |
| [FishAudioServiceCollectionExtensions](/api/Vercel.AI.FishAudio/FishAudioServiceCollectionExtensions/) | Registers FishAudio. |
| [FishAudioSpeechCapabilities](/api/Vercel.AI.FishAudio/FishAudioSpeechCapabilities/) | Speech capabilities of a Fish Audio model. Maps to the speech section of getFishAudioSpeechModelEntry. |
| [FishAudioSpeechModelOptions](/api/Vercel.AI.FishAudio/FishAudioSpeechModelOptions/) | Fish Audio speech options. Assign it to ProviderOptions as it is. Maps to FishAudioSpeechModelOptions. |
| [FishAudioTranscriptionModelOptions](/api/Vercel.AI.FishAudio/FishAudioTranscriptionModelOptions/) | Fish Audio transcription options. Assign it to ProviderOptions as it is. Maps to FishAudioTranscriptionModelOptions. |

## Enums

| Type | Summary |
| --- | --- |
| [FishAudioLatency](/api/Vercel.AI.FishAudio/FishAudioLatency/) | Latency and quality tradeoff. |
