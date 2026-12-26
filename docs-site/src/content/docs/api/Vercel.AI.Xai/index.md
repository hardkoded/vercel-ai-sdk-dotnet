---
title: "Vercel.AI.Xai"
description: "xAI provider."
editUrl: false
sidebar:
  label: "Vercel.AI.Xai"
---

[API reference](/api/)

xAI provider.

## Classes

| Type | Summary |
| --- | --- |
| [XaiBatch](/api/Vercel.AI.Xai/XaiBatch/) | xAI Batch API. Uploads the requests as a JSONL file, creates a file-backed batch, and pages through its results. Maps to XaiBatch. |
| [XaiClientSecret](/api/Vercel.AI.Xai/XaiClientSecret/) | Client secret returned by /realtime/client_secrets. |
| [XaiFileDeleteResult](/api/Vercel.AI.Xai/XaiFileDeleteResult/) | Result of deleting an xAI file. |
| [XaiFileDownload](/api/Vercel.AI.Xai/XaiFileDownload/) | Downloaded xAI file bytes. |
| [XaiFileMetadata](/api/Vercel.AI.Xai/XaiFileMetadata/) | Metadata stored under providerMetadata.xai. A field is null when the response did not return it. |
| [XaiFilePartProviderOptions](/api/Vercel.AI.Xai/XaiFilePartProviderOptions/) | xAI options of an image file part. Assign it to ProviderOptions as it is. Maps to XaiFilePartProviderOptions of xai-file-part-options.ts. |
| [XaiFileResult](/api/Vercel.AI.Xai/XaiFileResult/) | Result of an xAI file upload or metadata read. |
| [XaiFiles](/api/Vercel.AI.Xai/XaiFiles/) | xAI Files API at {base}/files. |
| [XaiFileSearchOptions](/api/Vercel.AI.Xai/XaiFileSearchOptions/) | Arguments of FileSearch(XaiFileSearchOptions, string). Maps to fileSearchArgsSchema. |
| [XaiFilesOptions](/api/Vercel.AI.Xai/XaiFilesOptions/) | xAI file upload options. Assign it to ProviderOptions of an upload as it is. Maps to XaiFilesOptions of xai-files-options.ts. |
| [XaiFileUpload](/api/Vercel.AI.Xai/XaiFileUpload/) | Bytes, base64, or a stream uploaded to xAI. |
| [XaiImageCapabilities](/api/Vercel.AI.Xai/XaiImageCapabilities/) | Image capabilities of an xAI model. Maps to ImageCapabilities of xai-model-catalog.ts. |
| [XaiImageGenerationOptions](/api/Vercel.AI.Xai/XaiImageGenerationOptions/) | Arguments of ImageGeneration(XaiImageGenerationOptions, string). Maps to imageGenerationArgsSchema. |
| [XaiImageModel](/api/Vercel.AI.Xai/XaiImageModel/) | xAI image model, over /images/generations and /images/edits. Maps to XaiImageModel. |
| [XaiImageModelConfig](/api/Vercel.AI.Xai/XaiImageModelConfig/) | Settings of XaiImageModel. Maps to XaiImageModelConfig. |
| [XaiImageModelOptions](/api/Vercel.AI.Xai/XaiImageModelOptions/) | The xai provider options of an image call. Assign it to ProviderOptions as it is. Maps to XaiImageModelOptions of xai-image-model-options.ts. |
| [XaiImageStorageOptions](/api/Vercel.AI.Xai/XaiImageStorageOptions/) | The storageOptions of xaiImageModelOptions. |
| [XaiLanguageCapabilities](/api/Vercel.AI.Xai/XaiLanguageCapabilities/) | Language capabilities of an xAI model. Maps to LanguageCapabilities of xai-model-catalog.ts. |
| [XaiLanguageModelResponsesOptions](/api/Vercel.AI.Xai/XaiLanguageModelResponsesOptions/) | xAI Responses options. Assign it to ProviderOptions as it is. Maps to XaiLanguageModelResponsesOptions and the xaiLanguageModelResponsesOptions schema. |
| [XaiLanguageReasoningCapabilities](/api/Vercel.AI.Xai/XaiLanguageReasoningCapabilities/) | Reasoning capabilities of an xAI language model. Maps to LanguageCapabilities.reasoning of xai-model-catalog.ts. |
| [XaiMcpServerOptions](/api/Vercel.AI.Xai/XaiMcpServerOptions/) | Arguments of McpServer(XaiMcpServerOptions, string). Maps to mcpServerArgsSchema. |
| [XaiModelCapabilitiesLookup](/api/Vercel.AI.Xai/XaiModelCapabilitiesLookup/) | Public model capability lookup. Upstream xaiModelCapabilities. |
| [XaiOptions](/api/Vercel.AI.Xai/XaiOptions/) | xAI settings. Maps to XaiProviderSettings. |
| [XaiProvider](/api/Vercel.AI.Xai/XaiProvider/) | xAI provider at https://api.x.ai/v1. LanguageModel(string) returns the Responses API model, as upstream does. |
| [XaiRealtimeEventMapper](/api/Vercel.AI.Xai/XaiRealtimeEventMapper/) | Maps xAI realtime wire events to normalized events and back. Maps to the exported functions of xai-realtime-event-mapper.ts: parseXaiRealtimeServerEvent, serializeXaiRealtimeClientEvent and buildXaiSessionConfig. |
| [XaiRealtimeModel](/api/Vercel.AI.Xai/XaiRealtimeModel/) | xAI realtime voice model. Maps to XaiRealtimeModel. |
| [XaiRealtimeModelConfig](/api/Vercel.AI.Xai/XaiRealtimeModelConfig/) | Settings of XaiRealtimeModel. Maps to XaiRealtimeModelConfig. Headers maps the upstream Resolvable: an object, a promise, a callback or an async callback all fit a function that returns a task. |
| [XaiRealtimeModelOptions](/api/Vercel.AI.Xai/XaiRealtimeModelOptions/) | xAI realtime provider options, read from providerOptions.xai. Upstream types this as Record&lt;string, never&gt;: there are no options yet. Maps to XaiRealtimeModelOptions of xai-realtime-model-options.ts. |
| [XaiReasoning](/api/Vercel.AI.Xai/XaiReasoning/) | Reasoning text that carries the xAI Responses item id and encrypted content. |
| [XaiResponsesLanguageModel](/api/Vercel.AI.Xai/XaiResponsesLanguageModel/) | xAI Responses API language model. Generate and stream requests post to /responses. Pass xAI provider-defined tools with ProviderDefined(string, string, JsonElement, Func&lt;JsonElement, JsonElement&gt;) and the ids xai.web_search, xai.x_search, xai.code_execution, xai.view_image, xai.view_x_video, xai.image_generation, xai.file_search, and xai.mcp. |
| [XaiServiceCollectionExtensions](/api/Vercel.AI.Xai/XaiServiceCollectionExtensions/) | Registers XaiProvider. |
| [XaiSpeechCapabilities](/api/Vercel.AI.Xai/XaiSpeechCapabilities/) | Speech capabilities of an xAI model. Maps to SpeechCapabilities of xai-model-catalog.ts. |
| [XaiSpeechModel](/api/Vercel.AI.Xai/XaiSpeechModel/) | xAI text-to-speech model, over /tts. Maps to XaiSpeechModel. |
| [XaiSpeechModelOptions](/api/Vercel.AI.Xai/XaiSpeechModelOptions/) | Provider options for xAI speech generation, read from providerOptions.xai. Assign it to ProviderOptions as it is. Maps to XaiSpeechModelOptions. |
| [XaiTools](/api/Vercel.AI.Xai/XaiTools/) | Factories for the xAI provider-defined tools. Each returns a Tool that xAI runs. Maps to xai.tools. The name is the name the model and the results use. It defaults to the tool's wire name. |
| [XaiTranscriptionCapabilities](/api/Vercel.AI.Xai/XaiTranscriptionCapabilities/) | Transcription capabilities of an xAI model. Maps to TranscriptionCapabilities of xai-model-catalog.ts. |
| [XaiTranscriptionModel](/api/Vercel.AI.Xai/XaiTranscriptionModel/) | xAI speech-to-text model, over /stt and its WebSocket. Maps to XaiTranscriptionModel. |
| [XaiTranscriptionModelOptions](/api/Vercel.AI.Xai/XaiTranscriptionModelOptions/) | xAI transcription options, read from providerOptions.xai. Assign it to ProviderOptions as it is. Maps to XaiTranscriptionModelOptions of xai-transcription-model-options.ts. |
| [XaiTranscriptionStreamingOptions](/api/Vercel.AI.Xai/XaiTranscriptionStreamingOptions/) | Options of streaming for streaming speech-to-text over WebSocket. |
| [XaiVideoKeyframe](/api/Vercel.AI.Xai/XaiVideoKeyframe/) | A mid-video image anchor. Upstream XaiVideoKeyframe. |
| [XaiVideoModel](/api/Vercel.AI.Xai/XaiVideoModel/) | xAI video model. DoStartAsync(VideoModelCall, CancellationToken) creates a request and DoStatusAsync(VideoModelCall, CancellationToken) reads it. It supports generation, editing, extension, and reference-to-video, and can deliver the video to a signed upload URL. The operation is a JSON object with the requestId and, for upload delivery, hasUploadUrl. |
| [XaiVideoModelOptions](/api/Vercel.AI.Xai/XaiVideoModelOptions/) | Provider options for xAI video generation, read from providerOptions.xai. Upstream XaiVideoModelOptions and XaiParsedVideoModelOptions. |
| [XaiVideoStorageOptions](/api/Vercel.AI.Xai/XaiVideoStorageOptions/) | Store the generated video in the xAI Files API. Upstream XaiVideoStorageOptions. |
| [XaiWebSearchOptions](/api/Vercel.AI.Xai/XaiWebSearchOptions/) | Arguments of WebSearch(XaiWebSearchOptions, string). Maps to webSearchArgsSchema. |
| [XaiXSearchOptions](/api/Vercel.AI.Xai/XaiXSearchOptions/) | Arguments of XSearch(XaiXSearchOptions, string). Maps to xSearchArgsSchema. |

## Enums

| Type | Summary |
| --- | --- |
| [XaiImageDetail](/api/Vercel.AI.Xai/XaiImageDetail/) | Resolution at which the model processes an image. |
| [XaiImageGenerationAction](/api/Vercel.AI.Xai/XaiImageGenerationAction/) | Restricts what the xai.image_generation tool can do. Maps to the action argument. |
| [XaiImageQuality](/api/Vercel.AI.Xai/XaiImageQuality/) | The quality of an xAI image. Maps to the quality enum of xaiImageModelOptions. |
| [XaiImageResolution](/api/Vercel.AI.Xai/XaiImageResolution/) | The output resolution of an xAI image. Maps to the resolution enum of xaiImageModelOptions. |
| [XaiImageResponseFormat](/api/Vercel.AI.Xai/XaiImageResponseFormat/) | How an xAI image is returned. Maps to the responseFormat enum of xaiImageModelOptions. |
| [XaiReasoningSummary](/api/Vercel.AI.Xai/XaiReasoningSummary/) | Requested reasoning summary level. |
| [XaiResponsesInclude](/api/Vercel.AI.Xai/XaiResponsesInclude/) | Additional output data of an xAI response. |
| [XaiResponsesReasoningEffort](/api/Vercel.AI.Xai/XaiResponsesReasoningEffort/) | How hard a reasoning model thinks before it responds. |
| [XaiResponsesServiceTier](/api/Vercel.AI.Xai/XaiResponsesServiceTier/) | Service tier of an xAI request. |
| [XaiVideoMode](/api/Vercel.AI.Xai/XaiVideoMode/) | The operation of an xAI video call. Maps to the mode enum of xaiVideoModelOptions. |
| [XaiVideoResolution](/api/Vercel.AI.Xai/XaiVideoResolution/) | The output resolution of an xAI video. Maps to the resolution enum of xaiVideoModelOptions. |
