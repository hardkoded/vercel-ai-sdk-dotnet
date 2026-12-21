---
title: "Vercel.AI.Meta"
description: "Public types in the `Vercel.AI.Meta` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Meta"
---

[API reference](/api/)

Public types in the `Vercel.AI.Meta` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [MetaImageModel](/api/Vercel.AI.Meta/MetaImageModel/) | Meta image model, over /images/generations and /images/edits. Maps to MetaImageModel. |
| [MetaImageModelConfig](/api/Vercel.AI.Meta/MetaImageModelConfig/) | Settings of MetaImageModel. Maps to MetaImageModelConfig. |
| [MetaImageModelOptions](/api/Vercel.AI.Meta/MetaImageModelOptions/) | The meta provider options of an image call. Assign it to ProviderOptions as it is. Maps to MetaImageModelOptions of meta-image-model-options.ts. |
| [MetaImageToolEnablement](/api/Vercel.AI.Meta/MetaImageToolEnablement/) | The tools the Meta image generator may use before it renders. Maps to toolEnablement. |
| [MetaLanguageModelResponsesOptions](/api/Vercel.AI.Meta/MetaLanguageModelResponsesOptions/) | Options for Meta language models on the Responses API, set under providerOptions.meta. Meta's Responses API follows the OpenAI Responses API, so these are the OpenAI Responses options that the Meta Model API documents. Maps to MetaLanguageModelResponsesOptions. |
| [MetaModelCapabilitiesLookup](/api/Vercel.AI.Meta/MetaModelCapabilitiesLookup/) | Public model capability lookup. Maps to metaModelCapabilities in meta-model-capabilities.ts. |
| [MetaProvider](/api/Vercel.AI.Meta/MetaProvider/) | Meta Model API provider at https://api.meta.ai/v1. LanguageModel(string) returns the Responses API model and ImageModel(string) the image model. Maps to createMeta in meta-provider.ts. |
| [MetaRealtimeEventMapper](/api/Vercel.AI.Meta/MetaRealtimeEventMapper/) | Maps Muse Realtime Voice wire events to normalized events and back. Maps to the exported functions of meta-realtime-event-mapper.ts: parseMetaRealtimeServerEvent and serializeMetaRealtimeClientEvent. Every event, in both directions, wraps its fields in message. |
| [MetaRealtimeModel](/api/Vercel.AI.Meta/MetaRealtimeModel/) | Muse Realtime Voice over a server-owned WebSocket. The API key travels in the session handshake, so connect from a trusted server and relay to clients. Maps to MetaRealtimeModel. |
| [MetaRealtimeModelConfig](/api/Vercel.AI.Meta/MetaRealtimeModelConfig/) | Settings of MetaRealtimeModel. Maps to MetaRealtimeModelConfig. ApiKey and Headers map the upstream Resolvable: a value, a promise or a callback all fit a function that returns a task. |
| [MetaResponsesLanguageModel](/api/Vercel.AI.Meta/MetaResponsesLanguageModel/) | Meta's Responses API follows the OpenAI Responses API. This model adapts the call options to where Meta differs and leaves the request and response handling to the OpenAI Responses model, which reads and writes the meta provider options and metadata. Maps to MetaResponsesLanguageModel. |
| [MetaResponsesProviderMetadata](/api/Vercel.AI.Meta/MetaResponsesProviderMetadata/) | Maps to MetaResponsesProviderMetadata: { meta: ResponsesProviderMetadata }. |
| [MetaResponsesReasoningProviderMetadata](/api/Vercel.AI.Meta/MetaResponsesReasoningProviderMetadata/) | Maps to MetaResponsesReasoningProviderMetadata. |
| [MetaResponsesSourceDocumentProviderMetadata](/api/Vercel.AI.Meta/MetaResponsesSourceDocumentProviderMetadata/) | Maps to MetaResponsesSourceDocumentProviderMetadata. |
| [MetaResponsesTextProviderMetadata](/api/Vercel.AI.Meta/MetaResponsesTextProviderMetadata/) | Maps to MetaResponsesTextProviderMetadata. |
| [MetaServiceCollectionExtensions](/api/Vercel.AI.Meta/MetaServiceCollectionExtensions/) | Registers MetaProvider. |
| [MetaTools](/api/Vercel.AI.Meta/MetaTools/) | Tools that Meta runs for the model on the Responses API. Maps to metaTools. |
| [MetaVideoBlockReason](/api/Vercel.AI.Meta/MetaVideoBlockReason/) | A reason Meta blocked a video. Maps to MetaVideoBlockReason. |
| [MetaVideoContentDeliveryError](/api/Vercel.AI.Meta/MetaVideoContentDeliveryError/) | Thrown when a Meta video job finished (status: completed) but downloading the MP4 from /v1/videos/{videoid}/content failed. A retryable failure (429/5xx) is still retried as a status check without creating the job again, and the completed job's metadata stays available if delivery fails for good. Maps to MetaVideoContentDeliveryError. |
| [MetaVideoErrorMetadata](/api/Vercel.AI.Meta/MetaVideoErrorMetadata/) | The error of a failed Meta video job. Maps to MetaVideoErrorMetadata. |
| [MetaVideoJobMetadata](/api/Vercel.AI.Meta/MetaVideoJobMetadata/) | Metadata of one Meta video job. Maps to MetaVideoJobMetadata. |
| [MetaVideoModel](/api/Vercel.AI.Meta/MetaVideoModel/) | Meta Muse Video 2 model over /videos. CancellationToken) creates a job and CancellationToken) reads it and downloads the MP4 once it is completed. The operation is a JSON object with videoId, referenceVideoCount and hasPreviousVideo. Maps to MetaVideoModel. |
| [MetaVideoModelConfig](/api/Vercel.AI.Meta/MetaVideoModelConfig/) | Configuration of MetaVideoModel. Maps to MetaVideoModelConfig. |
| [MetaVideoModelOptions](/api/Vercel.AI.Meta/MetaVideoModelOptions/) | The meta provider options of a video call. Maps to metaVideoModelOptions. |
| [MetaVideoProviderMetadata](/api/Vercel.AI.Meta/MetaVideoProviderMetadata/) | The providerMetadata.meta of a Meta video result: the job metadata and the metadata of every job of the call. Maps to MetaVideoProviderMetadata. |
| [MetaVideoReference](/api/Vercel.AI.Meta/MetaVideoReference/) | A reference to an image, a video or an audio clip. Exactly one of the members is set. Maps to MetaVideoImageReference, MetaVideoVideoReference and MetaVideoAudioReference. |
| [MetaVideoUsageMetadata](/api/Vercel.AI.Meta/MetaVideoUsageMetadata/) | Usage reported for a completed job. Maps to MetaVideoUsageMetadata. |

## Enums

| Type | Summary |
| --- | --- |
| [MetaImageModeration](/api/Vercel.AI.Meta/MetaImageModeration/) | Moderation level of a Meta image. Maps to the moderation enum. |
| [MetaImageOutputFormat](/api/Vercel.AI.Meta/MetaImageOutputFormat/) | File type of a generated Meta image. Maps to the outputFormat enum. |
| [MetaImageReasoningStrength](/api/Vercel.AI.Meta/MetaImageReasoningStrength/) | How much the Meta image generator refines its output. Maps to the reasoningStrength enum. |
