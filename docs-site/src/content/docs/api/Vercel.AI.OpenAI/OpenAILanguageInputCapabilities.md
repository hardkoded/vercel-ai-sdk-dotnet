---
title: "OpenAILanguageInputCapabilities"
description: "Input support of an OpenAI language endpoint. Upstream inputs, which OpenAI extends with video."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAILanguageInputCapabilities"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAILanguageInputCapabilities"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAILanguageInputCapabilities : LanguageInputCapabilities
```


Input support of an OpenAI language endpoint. Upstream `inputs`, which OpenAI extends with `video`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageInputCapabilities](/api/Vercel.AI/LanguageInputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L24)

## Properties

<a id="Vercel_AI_OpenAI_OpenAILanguageInputCapabilities_Video_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageInputCapabilities_Video"></a>

### Video


```csharp
public ModelCapability Video { get; init; }
```


Upstream `video`. Video input is supported by the Responses API only.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L27)
