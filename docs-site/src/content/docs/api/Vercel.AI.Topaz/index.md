---
title: "Vercel.AI.Topaz"
description: "Public types in the `Vercel.AI.Topaz` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Topaz"
---

[API reference](/api/)

Public types in the `Vercel.AI.Topaz` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [TopazImageModel](/api/Vercel.AI.Topaz/TopazImageModel/) | Topaz image model. It enhances an image the caller supplies, so files is required and exactly one image is processed per call. It submits multipart form data to /image/v1/enhance-gen/async, polls the process status, then downloads the resulting image. |
| [TopazImageModelId](/api/Vercel.AI.Topaz/TopazImageModelId/) | Known Topaz image model ids. Maps to upstream TopazImageModelId (TopazModelIds['image'] \| (string &amp; {})): any other string is accepted too, and a raw Topaz name such as Wonder 3.5 also works because unknown ids are forwarded to the API unchanged (see ResolveTopazImageApiModelId(string)). |
| [TopazImageModelOptions](/api/Vercel.AI.Topaz/TopazImageModelOptions/) | Provider options for Topaz generative image models (Wonder 3.5). The documented request schema fields are sent in snake_case (output_width, output_format, ...); model-specific settings are sent in camelCase, matching the Topaz model reference. Assign it to ProviderOptions as it is. |
| [TopazModelCapabilitiesLookup](/api/Vercel.AI.Topaz/TopazModelCapabilitiesLookup/) | Public model capability lookup. Upstream topazModelCapabilities. |
| [TopazProvider](/api/Vercel.AI.Topaz/TopazProvider/) | Topaz provider. |
| [TopazProviderSettings](/api/Vercel.AI.Topaz/TopazProviderSettings/) | Topaz provider settings. Maps to TopazProviderSettings: upstream apiKey is ApiKey, baseURL is BaseUrl, headers is Headers, and fetch is the handler passed to Create(TopazProviderSettings, HttpMessageHandler, int?, int?). |
| [TopazServiceCollectionExtensions](/api/Vercel.AI.Topaz/TopazServiceCollectionExtensions/) | Registers Topaz. |
| [TopazVideoModel](/api/Vercel.AI.Topaz/TopazVideoModel/) | Topaz video model. DoStartAsync(VideoModelCall, CancellationToken) creates an express request: Topaz fetches URL inputs itself, and file inputs are uploaded to the returned URL. DoStatusAsync(VideoModelCall, CancellationToken) polls the request and reports the download URL Topaz returns. The operation is a JSON object with the requestId and the outputContainer. |
| [TopazVideoModelId](/api/Vercel.AI.Topaz/TopazVideoModelId/) | Known Topaz video model ids. Maps to TopazVideoModelId (TopazModelIds['video'] \| (string &amp; {})); any other string is accepted too and forwarded to the Topaz API unchanged. |
| [TopazVideoModelOptions](/api/Vercel.AI.Topaz/TopazVideoModelOptions/) | Provider options for Topaz video models. Maps to topazVideoModelOptionsSchema. The video-specific filter settings are sent as fields of the model's filters[] entry. Assign it to ProviderOptions as it is. |
| [TopazVideoOutputOptions](/api/Vercel.AI.Topaz/TopazVideoOutputOptions/) | Output settings for the enhanced video. |
| [TopazVideoSourceOptions](/api/Vercel.AI.Topaz/TopazVideoSourceOptions/) | Metadata about the input video. Starlight models require width, height, duration and frameRate (Topaz prices them from these values), and for other models they let Topaz estimate the cost before it has the video. Setting any of them requires all four. |
