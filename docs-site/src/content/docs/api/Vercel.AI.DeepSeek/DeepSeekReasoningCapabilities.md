---
title: "DeepSeekReasoningCapabilities"
description: "Reasoning support of a DeepSeek language model. Upstream LanguageCapabilities.reasoning."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepSeekReasoningCapabilities"
  hidden: true
---

<a id="Vercel_AI_DeepSeek_DeepSeekReasoningCapabilities"></a>

Namespace: [Vercel.AI.DeepSeek](/api/Vercel.AI.DeepSeek/)


```csharp
public sealed class DeepSeekReasoningCapabilities : LanguageReasoningCapabilities
```


Reasoning support of a DeepSeek language model. Upstream `LanguageCapabilities.reasoning`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageReasoningCapabilities](/api/Vercel.AI/LanguageReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L54)

## Properties

<a id="Vercel_AI_DeepSeek_DeepSeekReasoningCapabilities_AssistantHistory_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekReasoningCapabilities_AssistantHistory"></a>

### AssistantHistory


```csharp
public bool AssistantHistory { get; init; }
```


Upstream `assistantHistory`: whether assistant turns must carry `reasoning_content`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L63)

<a id="Vercel_AI_DeepSeek_DeepSeekReasoningCapabilities_Configurable_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekReasoningCapabilities_Configurable"></a>

### Configurable


```csharp
public bool Configurable { get; init; }
```


Upstream `configurable`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L57)

<a id="Vercel_AI_DeepSeek_DeepSeekReasoningCapabilities_EnabledByDefault_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekReasoningCapabilities_EnabledByDefault"></a>

### EnabledByDefault


```csharp
public bool EnabledByDefault { get; init; }
```


Upstream `enabledByDefault`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L60)
