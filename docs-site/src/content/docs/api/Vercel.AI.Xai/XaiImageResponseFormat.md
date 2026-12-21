---
title: "XaiImageResponseFormat"
description: "How an xAI image is returned. Maps to the responseFormat enum of xaiImageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiImageResponseFormat"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiImageResponseFormat"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public enum XaiImageResponseFormat
```


How an xAI image is returned. Maps to the `responseFormat` enum of `xaiImageModelOptions`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L43)

## Fields

<a id="Vercel_AI_Xai_XaiImageResponseFormat_B64Json"></a>

### B64Json


```csharp
B64Json = 1
```


`b64_json`.

**Value:** [XaiImageResponseFormat](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L49)

<a id="Vercel_AI_Xai_XaiImageResponseFormat_Url"></a>

### Url


```csharp
Url = 0
```


`url`: the image is stored in the xAI Files API and returned as a URL.

**Value:** [XaiImageResponseFormat](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L46)
