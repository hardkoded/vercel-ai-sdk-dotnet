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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L11)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_ReferenceVoice_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_ReferenceVoice"></a>

### ReferenceVoice


```csharp
public string? ReferenceVoice { get; set; }
```


URL to an audio file used as voice reference for this media item.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L23)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_Type_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_Type"></a>

### Type


```csharp
public string Type { get; set; }
```


`reference_image`, `reference_video`, `reference_audio`, `first_frame`,
`last_frame`, `file`, or `link`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L17)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_Url_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptionsMedia_Url"></a>

### Url


```csharp
public string Url { get; set; }
```


Public URL, or a `data:{mime};base64,{data}` URI for images.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L20)
