---
title: "Vercel.AI.Tencent"
description: "Public types in the `Vercel.AI.Tencent` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Tencent"
---

[API reference](/api/)

Public types in the `Vercel.AI.Tencent` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [ParsedTencentVideoModelId](/api/Vercel.AI.Tencent/ParsedTencentVideoModelId/) | A parsed video model id. Upstream ParsedTencentVideoModelId. |
| [TencentChatLanguageModel](/api/Vercel.AI.Tencent/TencentChatLanguageModel/) | TokenHub chat completions over the OpenAI-compatible protocol. Serializes its own config because the URL is rebuilt from the base URL when the model is restored. |
| [TencentCloudApi](/api/Vercel.AI.Tencent/TencentCloudApi/) | Tencent Cloud API 3.0 client with TC3-HMAC-SHA256 signing. Upstream tencent-cloud-api.ts. |
| [TencentCloudCredentials](/api/Vercel.AI.Tencent/TencentCloudCredentials/) | Credentials for Tencent Cloud API 3.0. Upstream TencentCloudCredentials. |
| [TencentLanguageCapabilities](/api/Vercel.AI.Tencent/TencentLanguageCapabilities/) | Language capabilities of Tencent. Maps to the language section of getTencentLanguageModelEntry. |
| [TencentModelCapabilitiesLookup](/api/Vercel.AI.Tencent/TencentModelCapabilitiesLookup/) | Public model capability lookup. Upstream tencentModelCapabilities. |
| [TencentModelCatalog](/api/Vercel.AI.Tencent/TencentModelCatalog/) | Known Tencent model ids and the per-model policy. Upstream tencent-model-catalog.ts. |
| [TencentOptions](/api/Vercel.AI.Tencent/TencentOptions/) | Tencent provider settings. Adds the Tencent Cloud credentials for VOD video models to OpenAICompatibleOptions. ApiKey is the TokenHub API key, used by language models and TokenHub video models. It defaults to the TENCENT_TOKENHUB_API_KEY environment variable. BaseUrl is the TokenHub base URL and defaults to https://tokenhub-intl.tencentcloudmaas.com/v1. |
| [TencentProvider](/api/Vercel.AI.Tencent/TencentProvider/) | Tencent Cloud provider: TokenHub chat models (OpenAI-compatible) and Kling (TokenHub) and VOD AIGC video models. |
| [TencentProviderOptions](/api/Vercel.AI.Tencent/TencentProviderOptions/) | Provider option descriptions. Upstream tencentProviderOptions. |
| [TencentRequestConfig](/api/Vercel.AI.Tencent/TencentRequestConfig/) | The request configuration of a Tencent catalog entry. Upstream requestConfig of tencentModelCatalog. |
| [TencentServiceCollectionExtensions](/api/Vercel.AI.Tencent/TencentServiceCollectionExtensions/) | Registers Tencent. |
| [TencentVideoAsset](/api/Vercel.AI.Tencent/TencentVideoAsset/) | A VOD material registered with CreateAigcMaterial. Upstream assets entries. |
| [TencentVideoElement](/api/Vercel.AI.Tencent/TencentVideoElement/) | A custom TokenHub Kling element. Upstream elements entries. |
| [TencentVideoModel](/api/Vercel.AI.Tencent/TencentVideoModel/) | Tencent video model. DoStartAsync(VideoModelCall, CancellationToken) creates a task and DoStatusAsync(VideoModelCall, CancellationToken) reads it. TokenHub Kling models use their TokenHub id (for example kling-video-v3); VOD AIGC models use vod/&lt;ModelName&gt;/&lt;ModelVersion&gt;. The operation is a JSON object with the taskId. |
| [TencentVideoModelOptions](/api/Vercel.AI.Tencent/TencentVideoModelOptions/) | Provider-specific options for Tencent video generation, passed as providerOptions.tencent. Options apply to TokenHub Kling models (kling-video-\*), VOD AIGC models (vod/&lt;ModelName&gt;/&lt;ModelVersion&gt;), or both. An option that does not apply to the selected model is ignored with a warning. |
| [TencentVideoRequestConfig](/api/Vercel.AI.Tencent/TencentVideoRequestConfig/) | What a video model id implies for request building. |
| [TencentVideoVoice](/api/Vercel.AI.Tencent/TencentVideoVoice/) | A TokenHub Kling omni voice. Upstream voices entries. |
| [TencentVodCredentials](/api/Vercel.AI.Tencent/TencentVodCredentials/) | Credentials and application id for VOD. Upstream TencentVodCredentials. |

## Enums

| Type | Summary |
| --- | --- |
| [TencentKlingVideoKind](/api/Vercel.AI.Tencent/TencentKlingVideoKind/) | The kind of a TokenHub Kling video model. Upstream TencentKlingVideoKind. |
| [TencentVideoAssetCategory](/api/Vercel.AI.Tencent/TencentVideoAssetCategory/) | The kind of a VOD asset. Maps to the category enum of assets. |
| [TencentVideoAssetUsage](/api/Vercel.AI.Tencent/TencentVideoAssetUsage/) | What a VOD asset is used for. Maps to the usage enum of assets. |
| [TencentVideoAudio](/api/Vercel.AI.Tencent/TencentVideoAudio/) | Audio of a TokenHub Kling video. Maps to the audio enum. |
| [TencentVideoCharacterOrientation](/api/Vercel.AI.Tencent/TencentVideoCharacterOrientation/) | Where the character orientation of a motion-control video comes from. Maps to the characterOrientation enum. |
| [TencentVideoInputRegion](/api/Vercel.AI.Tencent/TencentVideoInputRegion/) | Where VOD input files are stored. Maps to the inputRegion enum. |
| [TencentVideoPersonGeneration](/api/Vercel.AI.Tencent/TencentVideoPersonGeneration/) | Whether VOD may generate people. Maps to the personGeneration enum. |
| [TencentVideoReferenceVideoType](/api/Vercel.AI.Tencent/TencentVideoReferenceVideoType/) | How reference videos are used. Maps to the referenceVideoType enum. |
