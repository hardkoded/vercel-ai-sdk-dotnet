---
title: "GroqToolCapabilities"
description: "Tool capabilities of a Groq language model. Maps to the catalog's LanguageCapabilities['tools']."
editUrl: false
prev: false
next: false
sidebar:
  label: "GroqToolCapabilities"
  hidden: true
---

<a id="Vercel_AI_Groq_GroqToolCapabilities"></a>

Namespace: [Vercel.AI.Groq](/api/Vercel.AI.Groq/)


```csharp
public sealed class GroqToolCapabilities : LanguageToolCapabilities
```


Tool capabilities of a Groq language model. Maps to the catalog's `LanguageCapabilities['tools']`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageToolCapabilities](/api/Vercel.AI/LanguageToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L38)

## Properties

<a id="Vercel_AI_Groq_GroqToolCapabilities_BrowserSearch_"></a>
<a id="Vercel_AI_Groq_GroqToolCapabilities_BrowserSearch"></a>

### BrowserSearch


```csharp
public ModelCapability BrowserSearch { get; init; }
```


Upstream `browserSearch`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L41)
