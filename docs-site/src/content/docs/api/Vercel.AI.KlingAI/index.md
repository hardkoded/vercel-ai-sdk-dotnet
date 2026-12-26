---
title: "Vercel.AI.KlingAI"
description: "Public types in the `Vercel.AI.KlingAI` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.KlingAI"
---

[API reference](/api/)

Public types in the `Vercel.AI.KlingAI` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [KlingAIAuth](/api/Vercel.AI.KlingAI/KlingAIAuth/) | Resolves the bearer token for KlingAI API requests. KlingAI accepts a single API key sent as a bearer token, or a legacy access key / secret key pair that signs a short-lived JWT. |
| [KlingAICameraControl](/api/Vercel.AI.KlingAI/KlingAICameraControl/) | Camera movement. Maps to cameraControl. |
| [KlingAICameraControlConfig](/api/Vercel.AI.KlingAI/KlingAICameraControlConfig/) | The movement of a Simple camera. Maps to cameraControl.config. |
| [KlingAIDynamicMask](/api/Vercel.AI.KlingAI/KlingAIDynamicMask/) | A dynamic brush mask. Maps to an item of dynamicMasks. |
| [KlingAIElement](/api/Vercel.AI.KlingAI/KlingAIElement/) | An element and the id that the prompt cites it by. Maps to an item of elements. |
| [KlingAIElementListItem](/api/Vercel.AI.KlingAI/KlingAIElementListItem/) | An element of the element list. Maps to an item of elementList, element_id on the wire. |
| [KlingAIImageModel](/api/Vercel.AI.KlingAI/KlingAIImageModel/) | KlingAI image model (Kling Image 4.0). It submits a task, polls GET /tasks and downloads the images. Maps to KlingAIImageModel. |
| [KlingAIImageModelOptions](/api/Vercel.AI.KlingAI/KlingAIImageModelOptions/) | The klingai provider options of an image call. Assign it to ProviderOptions as it is. Maps to KlingAIImageModelOptions and klingaiImageModelOptionsSchema in klingai-image-model-options.ts. |
| [KlingAIModelCapabilitiesLookup](/api/Vercel.AI.KlingAI/KlingAIModelCapabilitiesLookup/) | Public model capability lookup. Upstream klingaiModelCapabilities. |
| [KlingAIMultiPromptItem](/api/Vercel.AI.KlingAI/KlingAIMultiPromptItem/) | The prompt of one shot. Maps to an item of multiPrompt. |
| [KlingAIOptions](/api/Vercel.AI.KlingAI/KlingAIOptions/) | KlingAI provider settings. Adds the legacy access key and secret key to OpenAICompatibleOptions. |
| [KlingAIProvider](/api/Vercel.AI.KlingAI/KlingAIProvider/) | KlingAI provider. It supports video and image generation. |
| [KlingAISeriesAmount](/api/Vercel.AI.KlingAI/KlingAISeriesAmount/) | The size of an image series. Maps to seriesAmount: an integer from 2 to 10, or auto. |
| [KlingAIServiceCollectionExtensions](/api/Vercel.AI.KlingAI/KlingAIServiceCollectionExtensions/) | Registers KlingAI. |
| [KlingAITrajectoryPoint](/api/Vercel.AI.KlingAI/KlingAITrajectoryPoint/) | A point on the trajectory of a dynamic mask. |
| [KlingAIV4VideoContent](/api/Vercel.AI.KlingAI/KlingAIV4VideoContent/) | One content of a Kling 4.x request. Maps to KlingAIV4VideoContent. |
| [KlingAIVideoModel](/api/Vercel.AI.KlingAI/KlingAIVideoModel/) | KlingAI video model. DoStartAsync(VideoModelCall, CancellationToken) creates a task and DoStatusAsync(VideoModelCall, CancellationToken) reads it. The mode comes from the model id suffix: -t2v, -i2v or -motion-control. The operation is a JSON object with the taskId and the endpointPath. |
| [KlingAIVideoModelOptions](/api/Vercel.AI.KlingAI/KlingAIVideoModelOptions/) | The klingai provider options of a video call. A null value counts as not set. Maps to KlingAIVideoModelOptions and its schemas in klingai-video-model-options.ts. |
| [KlingAIVoiceListItem](/api/Vercel.AI.KlingAI/KlingAIVoiceListItem/) | A voice of the voice list. Maps to an item of voiceList, voice_id on the wire. |

## Enums

| Type | Summary |
| --- | --- |
| [KlingAICameraControlType](/api/Vercel.AI.KlingAI/KlingAICameraControlType/) | Type of a camera movement. Maps to the type enum of cameraControl. |
| [KlingAICharacterOrientation](/api/Vercel.AI.KlingAI/KlingAICharacterOrientation/) | Where the character orientation of a motion-control video comes from. Maps to the characterOrientation enum. |
| [KlingAIImageAspectRatio](/api/Vercel.AI.KlingAI/KlingAIImageAspectRatio/) | Aspect ratio of a Kling AI image. Maps to the aspectRatio enum. |
| [KlingAIImageResolution](/api/Vercel.AI.KlingAI/KlingAIImageResolution/) | Output image resolution tier of a Kling AI image. Maps to the resolution enum. |
| [KlingAIImageResultType](/api/Vercel.AI.KlingAI/KlingAIImageResultType/) | Output generation mode of a Kling AI image. Maps to the resultType enum. |
| [KlingAIKeepOriginalSound](/api/Vercel.AI.KlingAI/KlingAIKeepOriginalSound/) | Whether motion control keeps the original sound. Maps to the keepOriginalSound enum. |
| [KlingAIPromptMode](/api/Vercel.AI.KlingAI/KlingAIPromptMode/) | How a Kling 4.x prompt is read. Maps to the promptMode enum. |
| [KlingAIReferenceVideoType](/api/Vercel.AI.KlingAI/KlingAIReferenceVideoType/) | What a Kling 4.x reference video is for. Maps to the referenceVideoType enum. |
| [KlingAIShotType](/api/Vercel.AI.KlingAI/KlingAIShotType/) | How a multi-shot prompt is split into shots. Maps to the shotType enum. |
| [KlingAIV4VideoContentType](/api/Vercel.AI.KlingAI/KlingAIV4VideoContentType/) | The type of a KlingAIV4VideoContent. Maps to the type of KlingAIV4VideoContent. |
| [KlingAIVideoAspectRatio](/api/Vercel.AI.KlingAI/KlingAIVideoAspectRatio/) | The aspect ratio of a Kling 4.x video. Maps to the aspectRatio enum. |
| [KlingAIVideoAudio](/api/Vercel.AI.KlingAI/KlingAIVideoAudio/) | Where the audio of a Kling 4.x video comes from. Maps to the audio enum. |
| [KlingAIVideoEndpoint](/api/Vercel.AI.KlingAI/KlingAIVideoEndpoint/) | The endpoint of a Kling 4.x video call. Maps to the endpoint enum. |
| [KlingAIVideoMode](/api/Vercel.AI.KlingAI/KlingAIVideoMode/) | Generation mode of a Kling AI video. Maps to the mode enum. |
| [KlingAIVideoResolution](/api/Vercel.AI.KlingAI/KlingAIVideoResolution/) | The output resolution of a Kling 4.x video. Maps to the resolution enum. |
| [KlingAIVideoSound](/api/Vercel.AI.KlingAI/KlingAIVideoSound/) | Whether a Kling AI video has sound. Maps to the sound enum. |
