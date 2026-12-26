---
title: "GoogleImageConfig"
description: "Image generation settings. Maps to the imageConfig object of GoogleLanguageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleImageConfig"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleImageConfig"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleImageConfig
```


Image generation settings. Maps to the `imageConfig` object of `GoogleLanguageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L328)

## Properties

<a id="Vercel_AI_Google_GoogleImageConfig_AspectRatio_"></a>
<a id="Vercel_AI_Google_GoogleImageConfig_AspectRatio"></a>

### AspectRatio


```csharp
public GoogleImageAspectRatio? AspectRatio { get; set; }
```


The aspect ratio of generated images.

**Value:** `GoogleImageAspectRatio?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L331)

<a id="Vercel_AI_Google_GoogleImageConfig_Background_"></a>
<a id="Vercel_AI_Google_GoogleImageConfig_Background"></a>

### Background


```csharp
public GoogleImageBackground? Background { get; set; }
```


Alpha handling of generated images.

**Value:** `GoogleImageBackground?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L337)

<a id="Vercel_AI_Google_GoogleImageConfig_ImageOutputOptions_"></a>
<a id="Vercel_AI_Google_GoogleImageConfig_ImageOutputOptions"></a>

### ImageOutputOptions


```csharp
public GoogleImageOutputOptions? ImageOutputOptions { get; set; }
```


The image output format. Vertex AI only.

**Value:** [GoogleImageOutputOptions](/api/Vercel.AI.Google/GoogleImageOutputOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L349)

<a id="Vercel_AI_Google_GoogleImageConfig_ImageSize_"></a>
<a id="Vercel_AI_Google_GoogleImageConfig_ImageSize"></a>

### ImageSize


```csharp
public GoogleImageSize? ImageSize { get; set; }
```


The size of generated images.

**Value:** `GoogleImageSize?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L334)

<a id="Vercel_AI_Google_GoogleImageConfig_PersonGeneration_"></a>
<a id="Vercel_AI_Google_GoogleImageConfig_PersonGeneration"></a>

### PersonGeneration


```csharp
public GooglePersonGeneration? PersonGeneration { get; set; }
```


Whether people may be generated. Vertex AI only.

**Value:** `GooglePersonGeneration?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L343)

<a id="Vercel_AI_Google_GoogleImageConfig_ProminentPeople_"></a>
<a id="Vercel_AI_Google_GoogleImageConfig_ProminentPeople"></a>

### ProminentPeople


```csharp
public GoogleProminentPeople? ProminentPeople { get; set; }
```


Whether prominent people may be generated. [PersonGeneration](#Vercel_AI_Google_GoogleImageConfig_PersonGeneration) takes precedence. Vertex AI only.

**Value:** `GoogleProminentPeople?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L346)

<a id="Vercel_AI_Google_GoogleImageConfig_Task_"></a>
<a id="Vercel_AI_Google_GoogleImageConfig_Task"></a>

### Task


```csharp
public GoogleImageTask? Task { get; set; }
```


The image task.

**Value:** `GoogleImageTask?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L340)
