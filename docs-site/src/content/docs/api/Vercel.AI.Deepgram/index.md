---
title: "Vercel.AI.Deepgram"
description: "Public types in the `Vercel.AI.Deepgram` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Deepgram"
---

[API reference](/api/)

Public types in the `Vercel.AI.Deepgram` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [DeepgramEntity](/api/Vercel.AI.Deepgram/DeepgramEntity/) | One entity Deepgram detected (detect_entities). StartWord and EndWord index the channel's words. RawValue is the entity as spoken, before formatting, when Deepgram returns it. Maps to DeepgramEntity. |
| [DeepgramError](/api/Vercel.AI.Deepgram/DeepgramError/) | Parses Deepgram error JSON. |
| [DeepgramErrorData](/api/Vercel.AI.Deepgram/DeepgramErrorData/) | Parsed Deepgram error body. |
| [DeepgramErrorParseResult](/api/Vercel.AI.Deepgram/DeepgramErrorParseResult/) | Result of parsing a Deepgram error body. |
| [DeepgramFeatureUsage](/api/Vercel.AI.Deepgram/DeepgramFeatureUsage/) | Usage that Deepgram reports for one audio intelligence feature (metadata.summary_info, topics_info, intents_info, sentiment_info). Counts are copied as Deepgram reports them; a count Deepgram does not report as a non-negative integer is left out. Maps to DeepgramFeatureUsage. |
| [DeepgramIntent](/api/Vercel.AI.Deepgram/DeepgramIntent/) | An intent of a segment. |
| [DeepgramIntents](/api/Vercel.AI.Deepgram/DeepgramIntents/) | Intents of a transcription (intents: true). |
| [DeepgramIntentSegment](/api/Vercel.AI.Deepgram/DeepgramIntentSegment/) | A segment with its intents. |
| [DeepgramModelCapabilitiesLookup](/api/Vercel.AI.Deepgram/DeepgramModelCapabilitiesLookup/) | Public model capability lookup. Upstream deepgramModelCapabilities. |
| [DeepgramModelCatalog](/api/Vercel.AI.Deepgram/DeepgramModelCatalog/) | Deepgram model catalog. Maps to deepgram-model-catalog.ts. |
| [DeepgramOptions](/api/Vercel.AI.Deepgram/DeepgramOptions/) | Deepgram settings. |
| [DeepgramProvider](/api/Vercel.AI.Deepgram/DeepgramProvider/) | Deepgram provider. |
| [DeepgramProvider.DeepgramSpeechModel](/api/Vercel.AI.Deepgram/DeepgramProvider.DeepgramSpeechModel/) | Deepgram Aura text-to-speech model. |
| [DeepgramProvider.DeepgramTranscriptionModel](/api/Vercel.AI.Deepgram/DeepgramProvider.DeepgramTranscriptionModel/) | Deepgram pre-recorded transcription model. |
| [DeepgramProviderOptions](/api/Vercel.AI.Deepgram/DeepgramProviderOptions/) | Known options accepted under providerOptions.deepgram. Maps to deepgramProviderOptions. |
| [DeepgramResponse](/api/Vercel.AI.Deepgram/DeepgramResponse/) | Response metadata for one Deepgram call. |
| [DeepgramSentimentAverage](/api/Vercel.AI.Deepgram/DeepgramSentimentAverage/) | The average sentiment. |
| [DeepgramSentiments](/api/Vercel.AI.Deepgram/DeepgramSentiments/) | Sentiments of a transcription (sentiment: true). Segments is empty both when Deepgram returned none and when none was readable but the average was. |
| [DeepgramSentimentSegment](/api/Vercel.AI.Deepgram/DeepgramSentimentSegment/) | A sentiment of a segment. |
| [DeepgramServiceCollectionExtensions](/api/Vercel.AI.Deepgram/DeepgramServiceCollectionExtensions/) | Registers Deepgram. |
| [DeepgramSpeakerLabel](/api/Vercel.AI.Deepgram/DeepgramSpeakerLabel/) | One word with the speaker Deepgram assigned to it (diarize). Maps to DeepgramSpeakerLabel. |
| [DeepgramSpeechCapabilities](/api/Vercel.AI.Deepgram/DeepgramSpeechCapabilities/) | Request configuration of a Deepgram speech model id. Maps to getDeepgramSpeechModelEntry's result. |
| [DeepgramSpeechModelOptions](/api/Vercel.AI.Deepgram/DeepgramSpeechModelOptions/) | Deepgram speech options. Assign it to ProviderOptions as it is. Maps to DeepgramSpeechModelOptions of deepgram-speech-model-options.ts. |
| [DeepgramSpeechRequest](/api/Vercel.AI.Deepgram/DeepgramSpeechRequest/) | One Deepgram text-to-speech call. |
| [DeepgramSpeechResult](/api/Vercel.AI.Deepgram/DeepgramSpeechResult/) | Synthesized Deepgram audio. |
| [DeepgramSpeechVoiceFamily](/api/Vercel.AI.Deepgram/DeepgramSpeechVoiceFamily/) | A Deepgram speech voice family. Maps to requestConfig.speech.voiceFamily. |
| [DeepgramStreamingOptions](/api/Vercel.AI.Deepgram/DeepgramStreamingOptions/) | Options for live transcription. Nova models use the /v1/listen WebSocket and Flux models the turn-based /v2/listen WebSocket; each option applies to one of the two and is ignored with a warning on the other. Maps to streaming of DeepgramTranscriptionModelOptions. |
| [DeepgramStreamingTranscriptionProviderMetadata](/api/Vercel.AI.Deepgram/DeepgramStreamingTranscriptionProviderMetadata/) | The providerMetadata.deepgram of a live Nova transcript-partial or transcript-final part. SpeechFinal is Deepgram's speech_final flag (an utterance boundary). Final parts also carry the SpeakerLabels and Entities of their Results message, when Deepgram returned them. Maps to DeepgramStreamingTranscriptionProviderMetadata['deepgram']. |
| [DeepgramSummary](/api/Vercel.AI.Deepgram/DeepgramSummary/) | The summary of a transcription (summarize: 'v2'). |
| [DeepgramTopic](/api/Vercel.AI.Deepgram/DeepgramTopic/) | A topic of a segment. |
| [DeepgramTopics](/api/Vercel.AI.Deepgram/DeepgramTopics/) | Topics of a transcription (topics: true). |
| [DeepgramTopicSegment](/api/Vercel.AI.Deepgram/DeepgramTopicSegment/) | A segment with its topics. |
| [DeepgramTranscriptionCapabilities](/api/Vercel.AI.Deepgram/DeepgramTranscriptionCapabilities/) | Capabilities of a Deepgram transcription model. Maps to getDeepgramTranscriptionModelEntry's result. |
| [DeepgramTranscriptionModelOptions](/api/Vercel.AI.Deepgram/DeepgramTranscriptionModelOptions/) | Deepgram transcription options. Assign it to ProviderOptions as it is. Maps to DeepgramTranscriptionModelOptions of deepgram-transcription-model-options.ts. |
| [DeepgramTranscriptionProviderMetadata](/api/Vercel.AI.Deepgram/DeepgramTranscriptionProviderMetadata/) | The providerMetadata.deepgram of a transcription result. Each member is set only when Deepgram returned the matching feature. Maps to DeepgramTranscriptionProviderMetadata['deepgram']. |
| [DeepgramTranscriptionRequest](/api/Vercel.AI.Deepgram/DeepgramTranscriptionRequest/) | Provider options and headers for one Deepgram transcription. |
| [DeepgramTranscriptionResult](/api/Vercel.AI.Deepgram/DeepgramTranscriptionResult/) | Deepgram transcription with word timings and response metadata. |
| [DeepgramUsage](/api/Vercel.AI.Deepgram/DeepgramUsage/) | Per-feature usage of the audio intelligence features. |
| [DeepgramUtterance](/api/Vercel.AI.Deepgram/DeepgramUtterance/) | An utterance (utterances: true). |

## Enums

| Type | Summary |
| --- | --- |
| [DeepgramCallbackMethod](/api/Vercel.AI.Deepgram/DeepgramCallbackMethod/) | HTTP method of the Deepgram speech callback. Maps to the callbackMethod enum. |
| [DeepgramSummarize](/api/Vercel.AI.Deepgram/DeepgramSummarize/) | Whether Deepgram summarizes the transcript. Maps to the summarize union 'v2' \| false. |
