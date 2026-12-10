---
title: "MistralModelCapabilitiesResult"
description: "Result of Get(string): the shared metadata plus the model's availability."
editUrl: false
prev: false
next: false
sidebar:
  label: "MistralModelCapabilitiesResult"
  hidden: true
---

<a id="Vercel_AI_Mistral_MistralModelCapabilitiesResult"></a>

Namespace: [Vercel.AI.Mistral](/api/Vercel.AI.Mistral/)


```csharp
public sealed class MistralModelCapabilitiesResult : ModelCapabilitiesResult
```


Result of [Get(string)](/api/Vercel.AI.Mistral/MistralModelCapabilitiesLookup/#Vercel_AI_Mistral_MistralModelCapabilitiesLookup_Get_System_String_): the shared metadata plus the model's availability.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCapabilitiesLookup.cs#L12)

## Constructors

<a id="Vercel_AI_Mistral_MistralModelCapabilitiesResult__ctor_"></a>
<a id="Vercel_AI_Mistral_MistralModelCapabilitiesResult__ctor_Vercel_AI_ProviderUtils_ModelCapabilitiesResult_Vercel_AI_Mistral_MistralModelAvailability_"></a>

### MistralModelCapabilitiesResult(ModelCapabilitiesResult, MistralModelAvailability)


```csharp
public MistralModelCapabilitiesResult(ModelCapabilitiesResult metadata, MistralModelAvailability availability)
```


Creates the result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `metadata` | [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/) |  |
| `availability` | [MistralModelAvailability](/api/Vercel.AI.Mistral/MistralModelAvailability/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCapabilitiesLookup.cs#L15)

## Properties

<a id="Vercel_AI_Mistral_MistralModelCapabilitiesResult_Availability_"></a>
<a id="Vercel_AI_Mistral_MistralModelCapabilitiesResult_Availability"></a>

### Availability


```csharp
public MistralModelAvailability Availability { get; }
```


Upstream `availability`: whether the model is active or deprecated, and why.

**Value:** [MistralModelAvailability](/api/Vercel.AI.Mistral/MistralModelAvailability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCapabilitiesLookup.cs#L25)
