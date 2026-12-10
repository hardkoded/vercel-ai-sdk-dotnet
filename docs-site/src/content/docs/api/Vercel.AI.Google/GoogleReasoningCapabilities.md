---
title: "GoogleReasoningCapabilities"
description: "Maps to the reasoning section of GoogleLanguageCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleReasoningCapabilities"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleReasoningCapabilities"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleReasoningCapabilities : LanguageReasoningCapabilities
```


Maps to the `reasoning` section of `GoogleLanguageCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageReasoningCapabilities](/api/Vercel.AI/LanguageReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L345)

## Properties

<a id="Vercel_AI_Google_GoogleReasoningCapabilities_MaxBudget_"></a>
<a id="Vercel_AI_Google_GoogleReasoningCapabilities_MaxBudget"></a>

### MaxBudget


```csharp
public int MaxBudget { get; init; }
```


Upstream `maxBudget`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L351)

<a id="Vercel_AI_Google_GoogleReasoningCapabilities_MinBudget_"></a>
<a id="Vercel_AI_Google_GoogleReasoningCapabilities_MinBudget"></a>

### MinBudget


```csharp
public int? MinBudget { get; init; }
```


Upstream `minBudget`. Null when the audit did not establish a minimum.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L348)
