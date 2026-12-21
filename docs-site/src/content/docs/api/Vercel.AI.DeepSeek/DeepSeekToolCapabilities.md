---
title: "DeepSeekToolCapabilities"
description: "Tool support of a DeepSeek language model. Upstream LanguageCapabilities.tools."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepSeekToolCapabilities"
  hidden: true
---

<a id="Vercel_AI_DeepSeek_DeepSeekToolCapabilities"></a>

Namespace: [Vercel.AI.DeepSeek](/api/Vercel.AI.DeepSeek/)


```csharp
public sealed class DeepSeekToolCapabilities : LanguageToolCapabilities
```


Tool support of a DeepSeek language model. Upstream `LanguageCapabilities.tools`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageToolCapabilities](/api/Vercel.AI/LanguageToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L47)

## Properties

<a id="Vercel_AI_DeepSeek_DeepSeekToolCapabilities_Strict_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekToolCapabilities_Strict"></a>

### Strict


```csharp
public ModelCapability Strict { get; init; }
```


Upstream `strict`. `Unknown` unless the endpoint declares strict tool calls.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L50)
