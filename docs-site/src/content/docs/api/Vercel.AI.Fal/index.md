---
title: "Vercel.AI.Fal"
description: "Public types in the `Vercel.AI.Fal` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Fal"
---

[API reference](/api/)

Public types in the `Vercel.AI.Fal` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [FalImageModel](/api/Vercel.AI.Fal/FalImageModel/) | Fal image model. Posts to {baseURL}/{modelId} and downloads each returned image. |
| [FalImageModelOptions](/api/Vercel.AI.Fal/FalImageModelOptions/) | fal image options. Assign it to ProviderOptions as it is. Maps to FalImageModelOptions. |
| [FalModelCapabilitiesLookup](/api/Vercel.AI.Fal/FalModelCapabilitiesLookup/) | Public model capability lookup. Upstream falModelCapabilities. |
| [FalProvider](/api/Vercel.AI.Fal/FalProvider/) | Fal provider. |
| [FalServiceCollectionExtensions](/api/Vercel.AI.Fal/FalServiceCollectionExtensions/) | Registers Fal. |
| [FalSpeechModel](/api/Vercel.AI.Fal/FalSpeechModel/) | Fal text-to-speech model. Posts to https://fal.run/{modelId} and downloads the returned audio. |
| [FalSpeechModelOptions](/api/Vercel.AI.Fal/FalSpeechModelOptions/) | fal speech options. Assign it to ProviderOptions as it is. Maps to FalSpeechModelOptions. |
| [FalTranscriptionModel](/api/Vercel.AI.Fal/FalTranscriptionModel/) | Fal transcription model. Submits the audio to the Fal queue and polls until the transcript is ready. |
| [FalTranscriptionModelOptions](/api/Vercel.AI.Fal/FalTranscriptionModelOptions/) | fal transcription options. Assign it to ProviderOptions as it is. Maps to FalTranscriptionModelOptions. |
| [FalVideoModel](/api/Vercel.AI.Fal/FalVideoModel/) | Fal video model. DoStartAsync(VideoModelCall, CancellationToken) submits a job to the Fal queue and DoStatusAsync(VideoModelCall, CancellationToken) reads it. The operation is a JSON object with the responseUrl and the submitUrl. |
| [FalVideoModelOptions](/api/Vercel.AI.Fal/FalVideoModelOptions/) | Provider options for Fal video generation, read from providerOptions.fal. Upstream FalVideoModelOptions. Assign it to ProviderOptions as it is. |
| [FalVoiceSettingOptions](/api/Vercel.AI.Fal/FalVoiceSettingOptions/) | Voice settings of a fal speech request. Maps to voice_setting. |

## Enums

| Type | Summary |
| --- | --- |
| [FalAcceleration](/api/Vercel.AI.Fal/FalAcceleration/) | Acceleration level. |
| [FalChunkLevel](/api/Vercel.AI.Fal/FalChunkLevel/) | Level of the returned chunks. |
| [FalEmotion](/api/Vercel.AI.Fal/FalEmotion/) | Emotion of the voice. |
| [FalImageOutputFormat](/api/Vercel.AI.Fal/FalImageOutputFormat/) | Output image format. |
| [FalLanguageBoost](/api/Vercel.AI.Fal/FalLanguageBoost/) | Language to boost. |
