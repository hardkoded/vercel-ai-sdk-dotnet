---
title: "MistralModelAvailability"
description: "Availability of a catalog model. Maps to the entry's availability."
editUrl: false
prev: false
next: false
sidebar:
  label: "MistralModelAvailability"
  hidden: true
---

<a id="Vercel_AI_Mistral_MistralModelAvailability"></a>

Namespace: [Vercel.AI.Mistral](/api/Vercel.AI.Mistral/)


```csharp
public sealed class MistralModelAvailability
```


Availability of a catalog model. Maps to the entry's `availability`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L198)

## Constructors

<a id="Vercel_AI_Mistral_MistralModelAvailability__ctor_"></a>
<a id="Vercel_AI_Mistral_MistralModelAvailability__ctor_System_String_System_String_"></a>

### MistralModelAvailability(string, string)


```csharp
public MistralModelAvailability(string status, string reason)
```


Creates an availability.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `status` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `reason` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L201)

## Properties

<a id="Vercel_AI_Mistral_MistralModelAvailability_Reason_"></a>
<a id="Vercel_AI_Mistral_MistralModelAvailability_Reason"></a>

### Reason


```csharp
public string Reason { get; }
```


Why the model has this status.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L211)

<a id="Vercel_AI_Mistral_MistralModelAvailability_Status_"></a>
<a id="Vercel_AI_Mistral_MistralModelAvailability_Status"></a>

### Status


```csharp
public string Status { get; }
```


Upstream `status`: `active` or `deprecated`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L208)
