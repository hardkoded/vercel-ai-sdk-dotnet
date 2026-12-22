---
title: "GoogleImageTask"
description: "Image task of a request. Maps to the imageConfig.task enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleImageTask"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleImageTask"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public enum GoogleImageTask
```


Image task of a request. Maps to the `imageConfig.task` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L205)

## Fields

<a id="Vercel_AI_Google_GoogleImageTask_SvgLayering"></a>

### SvgLayering


```csharp
SvgLayering = 1
```


`SVG_LAYERING`: returns a layered SVG plus a flattened preview.

**Value:** [GoogleImageTask](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L211)

<a id="Vercel_AI_Google_GoogleImageTask_Upscale"></a>

### Upscale


```csharp
Upscale = 0
```


`UPSCALE`: enlarges the input images to `imageSize` without changing their content.

**Value:** [GoogleImageTask](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L208)
