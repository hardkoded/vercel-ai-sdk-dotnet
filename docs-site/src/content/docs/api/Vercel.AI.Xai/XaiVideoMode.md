---
title: "XaiVideoMode"
description: "The operation of an xAI video call. Maps to the mode enum of xaiVideoModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiVideoMode"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiVideoMode"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public enum XaiVideoMode
```


The operation of an xAI video call. Maps to the `mode` enum of `xaiVideoModelOptions`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L13)

## Fields

<a id="Vercel_AI_Xai_XaiVideoMode_EditVideo"></a>

### EditVideo


```csharp
EditVideo = 0
```


`edit-video`: video editing (`POST /v1/videos/edits`).

**Value:** [XaiVideoMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L16)

<a id="Vercel_AI_Xai_XaiVideoMode_ExtendVideo"></a>

### ExtendVideo


```csharp
ExtendVideo = 1
```


`extend-video`: video extension (`POST /v1/videos/extensions`).

**Value:** [XaiVideoMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L19)

<a id="Vercel_AI_Xai_XaiVideoMode_ReferenceToVideo"></a>

### ReferenceToVideo


```csharp
ReferenceToVideo = 2
```


`reference-to-video`: R2V generation (`POST /v1/videos/generations`).

**Value:** [XaiVideoMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiVideoModelOptions.cs#L22)
