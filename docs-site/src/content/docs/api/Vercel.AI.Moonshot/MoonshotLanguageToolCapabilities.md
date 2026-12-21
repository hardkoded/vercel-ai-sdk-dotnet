---
title: "MoonshotLanguageToolCapabilities"
description: "Tool capabilities of a Moonshot AI language model. Maps to the catalog's LanguageCapabilities['tools']."
editUrl: false
prev: false
next: false
sidebar:
  label: "MoonshotLanguageToolCapabilities"
  hidden: true
---

<a id="Vercel_AI_Moonshot_MoonshotLanguageToolCapabilities"></a>

Namespace: [Vercel.AI.Moonshot](/api/Vercel.AI.Moonshot/)


```csharp
public sealed class MoonshotLanguageToolCapabilities : LanguageToolCapabilities
```


Tool capabilities of a Moonshot AI language model. Maps to the catalog's `LanguageCapabilities['tools']`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageToolCapabilities](/api/Vercel.AI/LanguageToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotModelCatalog.cs#L51)

## Properties

<a id="Vercel_AI_Moonshot_MoonshotLanguageToolCapabilities_Required_"></a>
<a id="Vercel_AI_Moonshot_MoonshotLanguageToolCapabilities_Required"></a>

### Required


```csharp
public ModelCapability Required { get; init; }
```


Upstream `required`: whether the model accepts the tool choice `required`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotModelCatalog.cs#L54)
