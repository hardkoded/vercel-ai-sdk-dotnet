---
title: "MetaVideoBlockReason"
description: "A reason Meta blocked a video. Maps to MetaVideoBlockReason."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaVideoBlockReason"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaVideoBlockReason"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaVideoBlockReason
```


A reason Meta blocked a video. Maps to `MetaVideoBlockReason`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L12)

## Properties

<a id="Vercel_AI_Meta_MetaVideoBlockReason_ContentType_"></a>
<a id="Vercel_AI_Meta_MetaVideoBlockReason_ContentType"></a>

### ContentType


```csharp
public string? ContentType { get; init; }
```


The type of content that matched the rule.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L18)

<a id="Vercel_AI_Meta_MetaVideoBlockReason_Rule_"></a>
<a id="Vercel_AI_Meta_MetaVideoBlockReason_Rule"></a>

### Rule


```csharp
public string? Rule { get; init; }
```


The rule that blocked the video.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L15)
