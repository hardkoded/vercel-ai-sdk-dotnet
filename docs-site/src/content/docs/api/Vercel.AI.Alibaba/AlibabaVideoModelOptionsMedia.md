---
title: "AlibabaVideoModelOptionsMedia"
description: "One item of Media."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaVideoModelOptionsMedia"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaVideoModelOptionsMedia
```


One item of [Media](/api/Vercel.AI.Alibaba/AlibabaVideoModelOptions/#Vercel_AI_Alibaba_AlibabaVideoModelOptions_Media).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L14)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_ReferenceVoice_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_ReferenceVoice"></a>

### ReferenceVoice


```csharp
public string? ReferenceVoice { get; set; }
```


URL to an audio file used as voice reference for this media item.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L26)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_Type_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_Type"></a>

### Type


```csharp
public AlibabaVideoMediaType Type { get; set; }
```


The media type: reference image, video or audio, first or last frame, file, or link. Reference audio, file and
link are wan3-only.

**Value:** [AlibabaVideoMediaType](/api/Vercel.AI.Alibaba/AlibabaVideoMediaType/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L20)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_Url_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_Url"></a>

### Url


```csharp
public string Url { get; set; }
```


Public URL, or a `data:{mime};base64,{data}` URI for images.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L23)
