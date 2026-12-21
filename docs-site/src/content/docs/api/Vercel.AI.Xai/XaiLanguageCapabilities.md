---
title: "XaiLanguageCapabilities"
description: "Language capabilities of an xAI model. Maps to LanguageCapabilities of xai-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiLanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiLanguageCapabilities"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiLanguageCapabilities : LanguageCapabilities
```


Language capabilities of an xAI model. Maps to `LanguageCapabilities` of `xai-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L87)

## Constructors

<a id="Vercel_AI_Xai_XaiLanguageCapabilities__ctor_"></a>
<a id="Vercel_AI_Xai_XaiLanguageCapabilities__ctor"></a>

### XaiLanguageCapabilities()


```csharp
public XaiLanguageCapabilities()
```


Creates the capabilities with empty sections.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L90)

## Properties

<a id="Vercel_AI_Xai_XaiLanguageCapabilities_Reasoning_"></a>
<a id="Vercel_AI_Xai_XaiLanguageCapabilities_Reasoning"></a>

### Reasoning


```csharp
public XaiLanguageReasoningCapabilities Reasoning { get; init; }
```


Maps to `reasoning`.

**Value:** [XaiLanguageReasoningCapabilities](/api/Vercel.AI.Xai/XaiLanguageReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L96)
