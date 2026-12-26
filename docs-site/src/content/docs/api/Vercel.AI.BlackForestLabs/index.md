---
title: "Vercel.AI.BlackForestLabs"
description: "Public types in the `Vercel.AI.BlackForestLabs` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.BlackForestLabs"
---

[API reference](/api/)

Public types in the `Vercel.AI.BlackForestLabs` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [BlackForestLabsImageModel](/api/Vercel.AI.BlackForestLabs/BlackForestLabsImageModel/) | Black Forest Labs image model. It submits the request, polls polling_url until the task is Ready, then downloads the sample. Model ids pick the legacy, FLUX 3, Klein, or latest (FLUX 3.1 Image) image API. |
| [BlackForestLabsImageModelOptions](/api/Vercel.AI.BlackForestLabs/BlackForestLabsImageModelOptions/) | The blackForestLabs provider options of an image call. Assign it to ProviderOptions as it is. The model validates the values, because the accepted ranges differ per model. Maps to BlackForestLabsImageModelOptions of black-forest-labs-image-model-options.ts. |
| [BlackForestLabsModelCapabilitiesLookup](/api/Vercel.AI.BlackForestLabs/BlackForestLabsModelCapabilitiesLookup/) | Public model capability lookup. Upstream blackForestLabsModelCapabilities. |
| [BlackForestLabsProvider](/api/Vercel.AI.BlackForestLabs/BlackForestLabsProvider/) | BlackForestLabs provider. |
| [BlackForestLabsServiceCollectionExtensions](/api/Vercel.AI.BlackForestLabs/BlackForestLabsServiceCollectionExtensions/) | Registers BlackForestLabs. |
| [BlackForestLabsVideoKeyframe](/api/Vercel.AI.BlackForestLabs/BlackForestLabsVideoKeyframe/) | A keyframe of an image-to-video call. Maps to an item of keyframes: an image, or a [seconds, image] pair when Seconds is set. A call uses either only plain or only timed keyframes. |
| [BlackForestLabsVideoModel](/api/Vercel.AI.BlackForestLabs/BlackForestLabsVideoModel/) | Black Forest Labs FLUX 3 and FLUX 3.1 video model. DoStartAsync(VideoModelCall, CancellationToken) submits a job and DoStatusAsync(VideoModelCall, CancellationToken) reads it. The video is returned as a signed URL and is never downloaded. The operation is a JSON object with the requestId, the pollingUrl, and the estimates of the submit response. |
| [BlackForestLabsVideoModelOptions](/api/Vercel.AI.BlackForestLabs/BlackForestLabsVideoModelOptions/) | The blackForestLabs provider options of a video call. Assign it to ProviderOptions as it is. Maps to BlackForestLabsVideoModelOptions of black-forest-labs-video-model-options.ts. |

## Enums

| Type | Summary |
| --- | --- |
| [BlackForestLabsImageMode](/api/Vercel.AI.BlackForestLabs/BlackForestLabsImageMode/) | Speed and quality trade-off of a Black Forest Labs image. Maps to the mode enum. |
| [BlackForestLabsImageOutputFormat](/api/Vercel.AI.BlackForestLabs/BlackForestLabsImageOutputFormat/) | Format of a Black Forest Labs image. Maps to the outputFormat enum. |
| [BlackForestLabsImageResolution](/api/Vercel.AI.BlackForestLabs/BlackForestLabsImageResolution/) | Output resolution of a Black Forest Labs image. Maps to the resolution enum. |
| [BlackForestLabsImageVersion](/api/Vercel.AI.BlackForestLabs/BlackForestLabsImageVersion/) | The image model version to pin. Maps to the version literal. |
| [BlackForestLabsVideoAspectRatio](/api/Vercel.AI.BlackForestLabs/BlackForestLabsVideoAspectRatio/) | Aspect ratio of a Black Forest Labs video. Maps to blackForestLabsLatestVideoAspectRatios. Ratio9x21 needs FLUX 3.1 video. |
| [BlackForestLabsVideoMode](/api/Vercel.AI.BlackForestLabs/BlackForestLabsVideoMode/) | Speed and quality trade-off of FLUX 3.1 video. Maps to the mode enum. |
| [BlackForestLabsVideoResolution](/api/Vercel.AI.BlackForestLabs/BlackForestLabsVideoResolution/) | Output resolution tier of a Black Forest Labs video. Maps to blackForestLabsLatestVideoResolutions. Qhd and Uhd need FLUX 3.1 video. |
| [BlackForestLabsVideoVersion](/api/Vercel.AI.BlackForestLabs/BlackForestLabsVideoVersion/) | The model version to pin. Maps to the version literal. |
