---
title: "LanguageInputCapabilities"
description: "Upstream ModelCapabilities.language.inputs."
editUrl: false
prev: false
next: false
sidebar:
  label: "LanguageInputCapabilities"
  hidden: true
---

<a id="Vercel_AI_LanguageInputCapabilities"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class LanguageInputCapabilities
```


Upstream `ModelCapabilities.language.inputs`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [GoogleInputCapabilities](/api/Vercel.AI.Google/GoogleInputCapabilities/), [MoonshotLanguageInputCapabilities](/api/Vercel.AI.Moonshot/MoonshotLanguageInputCapabilities/), [OpenAILanguageInputCapabilities](/api/Vercel.AI.OpenAI/OpenAILanguageInputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L120)

## Properties

<a id="Vercel_AI_LanguageInputCapabilities_Audio_"></a>
<a id="Vercel_AI_LanguageInputCapabilities_Audio"></a>

### Audio


```csharp
public ModelCapability Audio { get; init; }
```


Audio input.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L126)

<a id="Vercel_AI_LanguageInputCapabilities_Image_"></a>
<a id="Vercel_AI_LanguageInputCapabilities_Image"></a>

### Image


```csharp
public ModelCapability Image { get; init; }
```


Image input.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L123)
