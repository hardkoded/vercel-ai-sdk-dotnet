---
title: "GoogleImageMetadata"
description: "Role of an input image in a mask-constrained edit. Maps to imageMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleImageMetadata"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleImageMetadata"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleImageMetadata
```


Role of an input image in a mask-constrained edit. Maps to `imageMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L74)

## Properties

<a id="Vercel_AI_Google_GoogleImageMetadata_ReferenceType_"></a>
<a id="Vercel_AI_Google_GoogleImageMetadata_ReferenceType"></a>

### ReferenceType


```csharp
[JsonPropertyName("referenceType")]
public string ReferenceType { get; set; }
```


`BASE_IMAGE` or `MASK`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L77)
