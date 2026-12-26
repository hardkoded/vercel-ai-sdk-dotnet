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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L140)

## Properties

<a id="Vercel_AI_Google_GoogleImageMetadata_ReferenceType_"></a>
<a id="Vercel_AI_Google_GoogleImageMetadata_ReferenceType"></a>

### ReferenceType


```csharp
[JsonPropertyName("referenceType")]
[JsonConverter(typeof(GoogleUpperSnakeConverter<GoogleImageReferenceType>))]
public GoogleImageReferenceType ReferenceType { get; set; }
```


The role of the image. Defaults to [BaseImage](/api/Vercel.AI.Google/GoogleImageReferenceType/#Vercel_AI_Google_GoogleImageReferenceType_BaseImage).

**Value:** [GoogleImageReferenceType](/api/Vercel.AI.Google/GoogleImageReferenceType/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L143)
