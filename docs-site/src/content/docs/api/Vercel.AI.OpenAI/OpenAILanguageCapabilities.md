---
title: "OpenAILanguageCapabilities"
description: "Language capabilities of an OpenAI endpoint. The shared LanguageCapabilities section does not carry everything OpenAI declares, so this class adds the servic..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAILanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAILanguageCapabilities : LanguageCapabilities
```


Language capabilities of an OpenAI endpoint. The shared [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/) section does not carry
everything OpenAI declares, so this class adds the service tiers, the prompt cache and the configuration updates,
and [Tools](#Vercel_AI_OpenAI_OpenAILanguageCapabilities_Tools) becomes an [OpenAIToolCapabilities](/api/Vercel.AI.OpenAI/OpenAIToolCapabilities/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L58)

## Constructors

<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities__ctor_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities__ctor"></a>

### OpenAILanguageCapabilities()


```csharp
public OpenAILanguageCapabilities()
```


Creates the capabilities with empty sections.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L61)

## Properties

<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities_ConfigurationUpdates_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities_ConfigurationUpdates"></a>

### ConfigurationUpdates


```csharp
public bool? ConfigurationUpdates { get; init; }
```


Upstream `configurationUpdates`. Declared on the Responses endpoint only.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L99)

<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities_Inputs_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities_Inputs"></a>

### Inputs


```csharp
public OpenAILanguageInputCapabilities Inputs { get; init; }
```


Upstream `inputs`, extended with `video`.

**Value:** [OpenAILanguageInputCapabilities](/api/Vercel.AI.OpenAI/OpenAILanguageInputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L67)

<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities_PromptCache_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities_PromptCache"></a>

### PromptCache


```csharp
public OpenAIPromptCacheCapabilities PromptCache { get; init; }
```


Upstream `promptCache`.

**Value:** [OpenAIPromptCacheCapabilities](/api/Vercel.AI.OpenAI/OpenAIPromptCacheCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L96)

<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities_ServiceTiers_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities_ServiceTiers"></a>

### ServiceTiers


```csharp
public OpenAIServiceTierCapabilities ServiceTiers { get; init; }
```


Upstream `serviceTiers`.

**Value:** [OpenAIServiceTierCapabilities](/api/Vercel.AI.OpenAI/OpenAIServiceTierCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L93)

<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities_Tools_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageCapabilities_Tools"></a>

### Tools


```csharp
public OpenAIToolCapabilities Tools { get; init; }
```


Upstream `tools`.

**Value:** [OpenAIToolCapabilities](/api/Vercel.AI.OpenAI/OpenAIToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L80)
