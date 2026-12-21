---
title: "KlingAIDynamicMask"
description: "A dynamic brush mask. Maps to an item of dynamicMasks."
editUrl: false
prev: false
next: false
sidebar:
  label: "KlingAIDynamicMask"
  hidden: true
---

<a id="Vercel_AI_KlingAI_KlingAIDynamicMask"></a>

Namespace: [Vercel.AI.KlingAI](/api/Vercel.AI.KlingAI/)


```csharp
public sealed class KlingAIDynamicMask
```


A dynamic brush mask. Maps to an item of `dynamicMasks`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L212)

## Properties

<a id="Vercel_AI_KlingAI_KlingAIDynamicMask_Mask_"></a>
<a id="Vercel_AI_KlingAI_KlingAIDynamicMask_Mask"></a>

### Mask


```csharp
public string Mask { get; set; }
```


The mask image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L215)

<a id="Vercel_AI_KlingAI_KlingAIDynamicMask_Trajectories_"></a>
<a id="Vercel_AI_KlingAI_KlingAIDynamicMask_Trajectories"></a>

### Trajectories


```csharp
public IReadOnlyList<KlingAITrajectoryPoint> Trajectories { get; set; }
```


The motion trajectory of the mask.

**Value:** [IReadOnlyList&lt;KlingAITrajectoryPoint&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L218)
