---
title: "Vercel.AI.Inworld"
description: "Public types in the `Vercel.AI.Inworld` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Inworld"
---

[API reference](/api/)

Public types in the `Vercel.AI.Inworld` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [InworldModelCapabilitiesLookup](/api/Vercel.AI.Inworld/InworldModelCapabilitiesLookup/) | Public model capability lookup. Upstream inworldModelCapabilities. |
| [InworldProvider](/api/Vercel.AI.Inworld/InworldProvider/) | Inworld provider. Maps to createInworld in inworld-provider.ts. The API key is the Base64 credential copied from the Inworld Portal and is sent verbatim as Authorization: Basic. |
| [InworldProviderCallResult](/api/Vercel.AI.Inworld/InworldProviderCallResult/) | Result of Call(string), upstream { speech: InworldSpeechModel }. |
| [InworldServiceCollectionExtensions](/api/Vercel.AI.Inworld/InworldServiceCollectionExtensions/) | Registers Inworld. |
| [InworldSpeechModel](/api/Vercel.AI.Inworld/InworldSpeechModel/) | Inworld speech model. Maps to InworldSpeechModel in inworld-speech-model.ts. Posts to /tts/v1/voice. |
| [InworldTranscriptionModel](/api/Vercel.AI.Inworld/InworldTranscriptionModel/) | Inworld transcription model. Maps to InworldTranscriptionModel in inworld-transcription-model.ts. Posts JSON to /stt/v1/transcribe. |
