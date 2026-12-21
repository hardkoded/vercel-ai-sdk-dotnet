---
title: "GoogleInteractionsReferenceType"
description: "Role of an input image in a mask-constrained edit. Maps to the referenceType enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsReferenceType"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsReferenceType"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public enum GoogleInteractionsReferenceType
```


Role of an input image in a mask-constrained edit. Maps to the `referenceType` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L26)

## Fields

<a id="Vercel_AI_Google_GoogleInteractionsReferenceType_BaseImage"></a>

### BaseImage


```csharp
BaseImage = 0
```


`base_image`: the editable image.

**Value:** [GoogleInteractionsReferenceType](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L29)

<a id="Vercel_AI_Google_GoogleInteractionsReferenceType_Mask"></a>

### Mask


```csharp
Mask = 1
```


`mask`: the binary PNG whose white pixels may change.

**Value:** [GoogleInteractionsReferenceType](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L32)
