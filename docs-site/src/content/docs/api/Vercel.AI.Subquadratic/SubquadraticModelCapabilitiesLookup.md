---
title: "SubquadraticModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream subquadraticModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "SubquadraticModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Subquadratic_SubquadraticModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Subquadratic](/api/Vercel.AI.Subquadratic/)


```csharp
public static class SubquadraticModelCapabilitiesLookup
```


Public model capability lookup. Upstream `subquadraticModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Subquadratic_SubquadraticModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticModelCapabilitiesLookup_Get_System_String_"></a>

### Get(string)


```csharp
public static ModelCapabilitiesResult? Get(string modelId)
```


Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCapabilitiesLookup.cs#L19)
