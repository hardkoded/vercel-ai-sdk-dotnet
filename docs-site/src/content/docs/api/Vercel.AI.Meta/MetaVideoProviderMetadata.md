---
title: "MetaVideoProviderMetadata"
description: "The providerMetadata.meta of a Meta video result: the job metadata and the metadata of every job of the call. Maps to MetaVideoProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaVideoProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaVideoProviderMetadata"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaVideoProviderMetadata : MetaVideoJobMetadata
```


The `providerMetadata.meta` of a Meta video result: the job metadata and the metadata of every job of the call.
Maps to `MetaVideoProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [MetaVideoJobMetadata](/api/Vercel.AI.Meta/MetaVideoJobMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L161)

## Properties

<a id="Vercel_AI_Meta_MetaVideoProviderMetadata_Videos_"></a>
<a id="Vercel_AI_Meta_MetaVideoProviderMetadata_Videos"></a>

### Videos


```csharp
public IReadOnlyList<MetaVideoJobMetadata>? Videos { get; init; }
```


The metadata of each video. Core concatenates it across `n > 1` calls.

**Value:** [IReadOnlyList&lt;MetaVideoJobMetadata&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L164)
