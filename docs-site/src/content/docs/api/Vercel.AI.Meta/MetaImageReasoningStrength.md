---
title: "MetaImageReasoningStrength"
description: "How much the Meta image generator refines its output. Maps to the reasoningStrength enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaImageReasoningStrength"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaImageReasoningStrength"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public enum MetaImageReasoningStrength
```


How much the Meta image generator refines its output. Maps to the `reasoningStrength` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L27)

## Fields

<a id="Vercel_AI_Meta_MetaImageReasoningStrength_High"></a>

### High


```csharp
High = 1
```


`high`: refines over several passes. The default.

**Value:** [MetaImageReasoningStrength](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L33)

<a id="Vercel_AI_Meta_MetaImageReasoningStrength_Low"></a>

### Low


```csharp
Low = 0
```


`low`: returns after a single pass.

**Value:** [MetaImageReasoningStrength](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L30)
