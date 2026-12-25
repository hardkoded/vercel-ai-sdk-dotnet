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
| [InworldLipsyncConfig](/api/Vercel.AI.Inworld/InworldLipsyncConfig/) | Lip-sync settings. An empty object enables lip-sync with the default OPENXR viseme set. Maps to lipsyncConfig. |
| [InworldModelCapabilitiesLookup](/api/Vercel.AI.Inworld/InworldModelCapabilitiesLookup/) | Public model capability lookup. Upstream inworldModelCapabilities. |
| [InworldPreviousRequest](/api/Vercel.AI.Inworld/InworldPreviousRequest/) | A request from earlier in the session. Maps to an entry of previousRequests. |
| [InworldPronunciationDictionary](/api/Vercel.AI.Inworld/InworldPronunciationDictionary/) | A saved pronunciation dictionary. Maps to an entry of dictionaries. |
| [InworldPronunciationDictionarySettings](/api/Vercel.AI.Inworld/InworldPronunciationDictionarySettings/) | Saved pronunciation dictionaries in priority order. Maps to pronunciationDictionarySettings. |
| [InworldProvider](/api/Vercel.AI.Inworld/InworldProvider/) | Inworld provider. Maps to createInworld in inworld-provider.ts. The API key is the Base64 credential copied from the Inworld Portal and is sent verbatim as Authorization: Basic. |
| [InworldProviderCallResult](/api/Vercel.AI.Inworld/InworldProviderCallResult/) | Result of Call(string), upstream { speech: InworldSpeechModel }. |
| [InworldServiceCollectionExtensions](/api/Vercel.AI.Inworld/InworldServiceCollectionExtensions/) | Registers Inworld. |
| [InworldSpeechCapabilities](/api/Vercel.AI.Inworld/InworldSpeechCapabilities/) | Speech capabilities of an Inworld model. Maps to the speech section of getInworldSpeechModelEntry. |
| [InworldSpeechModel](/api/Vercel.AI.Inworld/InworldSpeechModel/) | Inworld speech model. Maps to InworldSpeechModel in inworld-speech-model.ts. Posts to /tts/v1/voice. |
| [InworldSpeechModelOptions](/api/Vercel.AI.Inworld/InworldSpeechModelOptions/) | Inworld speech options. Assign it to ProviderOptions as it is. Maps to InworldSpeechModelOptions of inworld-speech-model-options.ts. |
| [InworldSynthesisContext](/api/Vercel.AI.Inworld/InworldSynthesisContext/) | Context from earlier requests in the session. Maps to synthesisContext. |
| [InworldTranscriptionModel](/api/Vercel.AI.Inworld/InworldTranscriptionModel/) | Inworld transcription model. Maps to InworldTranscriptionModel in inworld-transcription-model.ts. Posts JSON to /stt/v1/transcribe. |
| [InworldTranscriptionModelOptions](/api/Vercel.AI.Inworld/InworldTranscriptionModelOptions/) | Inworld transcription options. Assign it to ProviderOptions as it is. Maps to InworldTranscriptionModelOptions of inworld-transcription-model-options.ts. |
| [InworldVoiceProfileAllowedLabels](/api/Vercel.AI.Inworld/InworldVoiceProfileAllowedLabels/) | The voice profile labels to allow. Maps to allowedLabels. |
| [InworldVoiceProfileOptions](/api/Vercel.AI.Inworld/InworldVoiceProfileOptions/) | Voice profile detection. Mapped to transcribeConfig.voiceProfileConfig. Maps to voiceProfile. |

## Enums

| Type | Summary |
| --- | --- |
| [InworldAudioEncoding](/api/Vercel.AI.Inworld/InworldAudioEncoding/) | The audio encoding of the transcription request. Maps to the audioEncoding enum. |
| [InworldDeliveryMode](/api/Vercel.AI.Inworld/InworldDeliveryMode/) | How varied the speech is. Maps to the deliveryMode enum. |
| [InworldReasoning](/api/Vercel.AI.Inworld/InworldReasoning/) | Steering reasoning before synthesis. Maps to the reasoning enum. |
| [InworldTextNormalization](/api/Vercel.AI.Inworld/InworldTextNormalization/) | Automatic text normalization. Maps to the applyTextNormalization enum. |
| [InworldTimestampType](/api/Vercel.AI.Inworld/InworldTimestampType/) | The timestamp alignment returned with the audio. Maps to the timestampType enum. |
| [InworldVisemeSet](/api/Vercel.AI.Inworld/InworldVisemeSet/) | The viseme set of lip-sync. Maps to the visemeSet enum. |
