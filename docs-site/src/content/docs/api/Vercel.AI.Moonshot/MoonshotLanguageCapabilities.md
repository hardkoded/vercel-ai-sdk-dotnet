---
title: "MoonshotLanguageCapabilities"
description: "Language capabilities of a Moonshot AI model. Maps to the catalog's LanguageCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "MoonshotLanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_Moonshot_MoonshotLanguageCapabilities"></a>

Namespace: [Vercel.AI.Moonshot](/api/Vercel.AI.Moonshot/)


```csharp
public sealed class MoonshotLanguageCapabilities : LanguageCapabilities
```


Language capabilities of a Moonshot AI model. Maps to the catalog's `LanguageCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotModelCatalog.cs#L58)

## Constructors

<a id="Vercel_AI_Moonshot_MoonshotLanguageCapabilities__ctor_"></a>
<a id="Vercel_AI_Moonshot_MoonshotLanguageCapabilities__ctor"></a>

### MoonshotLanguageCapabilities()


```csharp
public MoonshotLanguageCapabilities()
```


Creates the capabilities with empty sections.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotModelCatalog.cs#L61)

## Properties

<a id="Vercel_AI_Moonshot_MoonshotLanguageCapabilities_Inputs_"></a>
<a id="Vercel_AI_Moonshot_MoonshotLanguageCapabilities_Inputs"></a>

### Inputs


```csharp
public MoonshotLanguageInputCapabilities Inputs { get; init; }
```


Upstream `inputs`.

**Value:** [MoonshotLanguageInputCapabilities](/api/Vercel.AI.Moonshot/MoonshotLanguageInputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotModelCatalog.cs#L68)

<a id="Vercel_AI_Moonshot_MoonshotLanguageCapabilities_Tools_"></a>
<a id="Vercel_AI_Moonshot_MoonshotLanguageCapabilities_Tools"></a>

### Tools


```csharp
public MoonshotLanguageToolCapabilities Tools { get; init; }
```


Upstream `tools`.

**Value:** [MoonshotLanguageToolCapabilities](/api/Vercel.AI.Moonshot/MoonshotLanguageToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotModelCatalog.cs#L81)
