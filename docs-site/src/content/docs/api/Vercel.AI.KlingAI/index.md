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
| [KlingAIImageModel](/api/Vercel.AI.KlingAI/KlingAIImageModel/) | KlingAI image model (Kling Image 4.0). It submits a task, polls GET /tasks and downloads the images. Maps to KlingAIImageModel. |
| [KlingAIModelCapabilitiesLookup](/api/Vercel.AI.KlingAI/KlingAIModelCapabilitiesLookup/) | Public model capability lookup. Upstream klingaiModelCapabilities. |
| [KlingAIOptions](/api/Vercel.AI.KlingAI/KlingAIOptions/) | KlingAI provider settings. Adds the legacy access key and secret key to OpenAICompatibleOptions. |
| [KlingAIProvider](/api/Vercel.AI.KlingAI/KlingAIProvider/) | KlingAI provider. It supports video and image generation. |
| [KlingAIServiceCollectionExtensions](/api/Vercel.AI.KlingAI/KlingAIServiceCollectionExtensions/) | Registers KlingAI. |
| [KlingAIVideoModel](/api/Vercel.AI.KlingAI/KlingAIVideoModel/) | KlingAI video model. CancellationToken) creates a task and CancellationToken) reads it. The mode comes from the model id suffix: -t2v, -i2v or -motion-control. The operation is a JSON object with the taskId and the endpointPath. |
