---
title: "Vercel.AI.HeyGen"
description: "Public types in the `Vercel.AI.HeyGen` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.HeyGen"
---

[API reference](/api/)

Public types in the `Vercel.AI.HeyGen` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [DecisionHeyGenModel](/api/Vercel.AI.HeyGen/DecisionHeyGenModel/) | Answers questions through the HeyGen Decision API (POST {base}/v3/models/decisions). Boolean questions are sent as native noul questions. Image and video file parts are sent as HeyGen assets. Maps to DecisionHeyGenModel. |
| [HeyGenDecisionCapabilities](/api/Vercel.AI.HeyGen/HeyGenDecisionCapabilities/) | Decision capabilities of a HeyGen model: the shared ones and the adapter limits. Upstream heyGenDecisionModelLimits spread into capabilities.decision. |
| [HeyGenDecisionModelOptions](/api/Vercel.AI.HeyGen/HeyGenDecisionModelOptions/) | The heygen provider options of a decision call. HeyGen decision models do not support provider-specific options, so it has no properties. Maps to HeyGenDecisionModelOptions. |
| [HeyGenModelCapabilitiesLookup](/api/Vercel.AI.HeyGen/HeyGenModelCapabilitiesLookup/) | Public model capability lookup. Upstream heygenModelCapabilities. |
| [HeyGenModelCatalog](/api/Vercel.AI.HeyGen/HeyGenModelCatalog/) | Known HeyGen model ids, the adapter limits and the capability catalog. Upstream heygen-model-catalog.ts. |
| [HeyGenProvider](/api/Vercel.AI.HeyGen/HeyGenProvider/) | HeyGen provider. It supports video generation and experimental decision models. |
| [HeyGenProviderOptions](/api/Vercel.AI.HeyGen/HeyGenProviderOptions/) | Known options accepted under providerOptions.heygen. Upstream heyGenProviderOptions. |
| [HeyGenServiceCollectionExtensions](/api/Vercel.AI.HeyGen/HeyGenServiceCollectionExtensions/) | Registers HeyGen. |
| [HeyGenVideoAsset](/api/Vercel.AI.HeyGen/HeyGenVideoAsset/) | An image, video or audio input of a HeyGen video. Maps to HeyGenVideoAsset. |
| [HeyGenVideoModel](/api/Vercel.AI.HeyGen/HeyGenVideoModel/) | HeyGen video model. DoStartAsync(VideoModelCall, CancellationToken) submits a job and DoStatusAsync(VideoModelCall, CancellationToken) reads it. The operation is a JSON object with videoId, mode and resolution. The result is the signed video URL. The bytes are not downloaded. |
| [HeyGenVideoModelOptions](/api/Vercel.AI.HeyGen/HeyGenVideoModelOptions/) | The heygen provider options of a video call. Assign it to ProviderOptions as it is. Maps to HeyGenVideoModelOptions of heygen-video-model-options.ts. |

## Enums

| Type | Summary |
| --- | --- |
| [HeyGenPromptEnhancement](/api/Vercel.AI.HeyGen/HeyGenPromptEnhancement/) | How HeyGen enhances the prompt. Maps to the promptEnhancement enum. |
| [HeyGenVideoMode](/api/Vercel.AI.HeyGen/HeyGenVideoMode/) | How a HeyGen video is generated. Maps to the mode enum. When it is not set, it is inferred from the image and references. |
| [HeyGenVideoResolution](/api/Vercel.AI.HeyGen/HeyGenVideoResolution/) | Output size class of a HeyGen video. Maps to the resolution enum. |
