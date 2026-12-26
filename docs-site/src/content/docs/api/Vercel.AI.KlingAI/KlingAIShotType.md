---
title: "KlingAIShotType"
description: "How a multi-shot prompt is split into shots. Maps to the shotType enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "KlingAIShotType"
  hidden: true
---

<a id="Vercel_AI_KlingAI_KlingAIShotType"></a>

Namespace: [Vercel.AI.KlingAI](/api/Vercel.AI.KlingAI/)


```csharp
public enum KlingAIShotType
```


How a multi-shot prompt is split into shots. Maps to the `shotType` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L35)

## Fields

<a id="Vercel_AI_KlingAI_KlingAIShotType_Customize"></a>

### Customize


```csharp
Customize = 0
```


`customize`: the shots come from `multiPrompt`.

**Value:** [KlingAIShotType](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L38)

<a id="Vercel_AI_KlingAI_KlingAIShotType_Intelligence"></a>

### Intelligence


```csharp
Intelligence = 1
```


`intelligence`: Kling splits the prompt.

**Value:** [KlingAIShotType](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L41)
