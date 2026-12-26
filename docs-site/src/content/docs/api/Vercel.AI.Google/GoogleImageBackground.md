---
title: "GoogleImageBackground"
description: "Alpha handling of generated images. Maps to the imageConfig.background enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleImageBackground"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleImageBackground"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public enum GoogleImageBackground
```


Alpha handling of generated images. Maps to the `imageConfig.background` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L193)

## Fields

<a id="Vercel_AI_Google_GoogleImageBackground_Auto"></a>

### Auto


```csharp
Auto = 0
```


`AUTO`: the model decides from the prompt and the input images.

**Value:** [GoogleImageBackground](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L196)

<a id="Vercel_AI_Google_GoogleImageBackground_Opaque"></a>

### Opaque


```csharp
Opaque = 2
```


`OPAQUE`: forces an opaque background.

**Value:** [GoogleImageBackground](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L202)

<a id="Vercel_AI_Google_GoogleImageBackground_Transparent"></a>

### Transparent


```csharp
Transparent = 1
```


`TRANSPARENT`: forces an RGBA PNG.

**Value:** [GoogleImageBackground](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L199)
