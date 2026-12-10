---
title: "GoogleLanguageCapabilities"
description: "Maps to GoogleLanguageCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleLanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleLanguageCapabilities"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleLanguageCapabilities : LanguageCapabilities
```


Maps to `GoogleLanguageCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L242)

## Constructors

<a id="Vercel_AI_Google_GoogleLanguageCapabilities__ctor_"></a>
<a id="Vercel_AI_Google_GoogleLanguageCapabilities__ctor"></a>

### GoogleLanguageCapabilities()


```csharp
public GoogleLanguageCapabilities()
```


Creates the capabilities with empty sections.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L245)

## Properties

<a id="Vercel_AI_Google_GoogleLanguageCapabilities_Inputs_"></a>
<a id="Vercel_AI_Google_GoogleLanguageCapabilities_Inputs"></a>

### Inputs


```csharp
public GoogleInputCapabilities Inputs { get; init; }
```


Upstream `inputs`.

**Value:** [GoogleInputCapabilities](/api/Vercel.AI.Google/GoogleInputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L254)

<a id="Vercel_AI_Google_GoogleLanguageCapabilities_Reasoning_"></a>
<a id="Vercel_AI_Google_GoogleLanguageCapabilities_Reasoning"></a>

### Reasoning


```csharp
public GoogleReasoningCapabilities Reasoning { get; init; }
```


Upstream `reasoning`.

**Value:** [GoogleReasoningCapabilities](/api/Vercel.AI.Google/GoogleReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L276)

<a id="Vercel_AI_Google_GoogleLanguageCapabilities_Sampling_"></a>
<a id="Vercel_AI_Google_GoogleLanguageCapabilities_Sampling"></a>

### Sampling


```csharp
public GoogleSamplingCapabilities Sampling { get; init; }
```


Upstream `sampling`.

**Value:** [GoogleSamplingCapabilities](/api/Vercel.AI.Google/GoogleSamplingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L289)

<a id="Vercel_AI_Google_GoogleLanguageCapabilities_StructuredOutputWithFunctionTools_"></a>
<a id="Vercel_AI_Google_GoogleLanguageCapabilities_StructuredOutputWithFunctionTools"></a>

### StructuredOutputWithFunctionTools


```csharp
public bool StructuredOutputWithFunctionTools { get; init; }
```


Upstream `structuredOutput.withFunctionTools`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L306)

<a id="Vercel_AI_Google_GoogleLanguageCapabilities_SystemInput_"></a>
<a id="Vercel_AI_Google_GoogleLanguageCapabilities_SystemInput"></a>

### SystemInput


```csharp
public bool SystemInput { get; init; }
```


Upstream `systemInput`. The generateContent endpoint does not accept system_input steps.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L303)

<a id="Vercel_AI_Google_GoogleLanguageCapabilities_Tools_"></a>
<a id="Vercel_AI_Google_GoogleLanguageCapabilities_Tools"></a>

### Tools


```csharp
public GoogleToolCapabilities Tools { get; init; }
```


Upstream `tools`.

**Value:** [GoogleToolCapabilities](/api/Vercel.AI.Google/GoogleToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L263)
