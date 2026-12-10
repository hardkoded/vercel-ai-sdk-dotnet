---
title: "XaiLanguageReasoningCapabilities"
description: "Reasoning capabilities of an xAI language model. Maps to LanguageCapabilities.reasoning of xai-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiLanguageReasoningCapabilities"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiLanguageReasoningCapabilities"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiLanguageReasoningCapabilities : LanguageReasoningCapabilities
```


Reasoning capabilities of an xAI language model. Maps to `LanguageCapabilities.reasoning` of `xai-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageReasoningCapabilities](/api/Vercel.AI/LanguageReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L77)

## Properties

<a id="Vercel_AI_Xai_XaiLanguageReasoningCapabilities_PortableEfforts_"></a>
<a id="Vercel_AI_Xai_XaiLanguageReasoningCapabilities_PortableEfforts"></a>

### PortableEfforts


```csharp
public IReadOnlyList<string> PortableEfforts { get; init; }
```


Maps to `portableEfforts`: the reasoning efforts the SDK sends for portable reasoning. Empty: portable
reasoning is not sent.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L83)
