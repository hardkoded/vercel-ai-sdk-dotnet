---
title: "AlibabaReasoningCapabilities"
description: "Reasoning capabilities of an Alibaba model. Upstream capabilities.language.reasoning."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaReasoningCapabilities"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaReasoningCapabilities"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaReasoningCapabilities : LanguageReasoningCapabilities
```


Reasoning capabilities of an Alibaba model. Upstream `capabilities.language.reasoning`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageReasoningCapabilities](/api/Vercel.AI/LanguageReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L79)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaReasoningCapabilities_PortableEfforts_"></a>
<a id="Vercel_AI_Alibaba_AlibabaReasoningCapabilities_PortableEfforts"></a>

### PortableEfforts


```csharp
public IReadOnlyList<string>? PortableEfforts { get; init; }
```


Upstream `portableEfforts`: how the SDK sends the top-level `reasoning` option. Unlike
[Efforts](/api/Vercel.AI/LanguageReasoningCapabilities/#Vercel_AI_LanguageReasoningCapabilities_Efforts), an empty list is kept: it selects `enable_thinking`
and `thinking_budget`. Null: not documented.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L91)

<a id="Vercel_AI_Alibaba_AlibabaReasoningCapabilities_Preserved_"></a>
<a id="Vercel_AI_Alibaba_AlibabaReasoningCapabilities_Preserved"></a>

### Preserved


```csharp
public bool Preserved { get; init; }
```


Upstream `preserved`: the model replays the `reasoning_content` of previous assistant turns.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L84)
