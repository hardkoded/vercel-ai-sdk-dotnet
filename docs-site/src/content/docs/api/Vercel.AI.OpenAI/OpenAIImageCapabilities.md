---
title: "OpenAIImageCapabilities"
description: "Image capabilities of an OpenAI model. Maps to OpenAIImageCapabilities of openai-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIImageCapabilities"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIImageCapabilities"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIImageCapabilities : ImageCapabilities
```


Image capabilities of an OpenAI model. Maps to `OpenAIImageCapabilities` of `openai-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ImageCapabilities](/api/Vercel.AI/ImageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L105)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIImageCapabilities_Complexity_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageCapabilities_Complexity"></a>

### Complexity


```csharp
public bool? Complexity { get; init; }
```


Maps to `complexity`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L111)

<a id="Vercel_AI_OpenAI_OpenAIImageCapabilities_OutputFormats_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageCapabilities_OutputFormats"></a>

### OutputFormats


```csharp
public IReadOnlyList<string>? OutputFormats { get; init; }
```


Maps to `outputFormats`: formats available for generation. Edits exclude `gif`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L108)
