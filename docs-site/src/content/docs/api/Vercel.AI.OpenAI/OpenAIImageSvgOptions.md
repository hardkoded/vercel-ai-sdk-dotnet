---
title: "OpenAIImageSvgOptions"
description: "Selects the model and reasoning effort that author SVG output. Requires outputFormat: \"svg\"."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIImageSvgOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIImageSvgOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIImageSvgOptions
```


Selects the model and reasoning effort that author SVG output. Requires `outputFormat: "svg"`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L19)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIImageSvgOptions_Model_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageSvgOptions_Model"></a>

### Model


```csharp
public string? Model { get; set; }
```


Model used to author the SVG. Required when SVG model selection is enabled.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L22)

<a id="Vercel_AI_OpenAI_OpenAIImageSvgOptions_Reasoning_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageSvgOptions_Reasoning"></a>

### Reasoning


```csharp
public OpenAIImageSvgReasoningOptions? Reasoning { get; set; }
```


Reasoning settings for the SVG author, independent of [Complexity](/api/Vercel.AI.OpenAI/OpenAIImageModelOptions/#Vercel_AI_OpenAI_OpenAIImageModelOptions_Complexity).

**Value:** [OpenAIImageSvgReasoningOptions](/api/Vercel.AI.OpenAI/OpenAIImageSvgReasoningOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L25)
