---
title: "KlingAIImageResultType"
description: "Output generation mode of a Kling AI image. Maps to the resultType enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "KlingAIImageResultType"
  hidden: true
---

<a id="Vercel_AI_KlingAI_KlingAIImageResultType"></a>

Namespace: [Vercel.AI.KlingAI](/api/Vercel.AI.KlingAI/)


```csharp
public enum KlingAIImageResultType
```


Output generation mode of a Kling AI image. Maps to the `resultType` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L58)

## Fields

<a id="Vercel_AI_KlingAI_KlingAIImageResultType_Series"></a>

### Series


```csharp
Series = 1
```


`series`: a coordinated series, controlled by [SeriesAmount](/api/Vercel.AI.KlingAI/KlingAIImageModelOptions/#Vercel_AI_KlingAI_KlingAIImageModelOptions_SeriesAmount).

**Value:** [KlingAIImageResultType](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L64)

<a id="Vercel_AI_KlingAI_KlingAIImageResultType_Single"></a>

### Single


```csharp
Single = 0
```


`single`: independent images, controlled by `n` (1-9). The default.

**Value:** [KlingAIImageResultType](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L61)
