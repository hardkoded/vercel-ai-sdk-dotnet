---
title: "TypeSafeAiModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream typeSafeAiModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "TypeSafeAiModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_TypeSafeAi_TypeSafeAiModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.TypeSafeAi](/api/Vercel.AI.TypeSafeAi/)


```csharp
public static class TypeSafeAiModelCapabilitiesLookup
```


Public model capability lookup. Upstream `typeSafeAiModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypeSafeAi/TypeSafeAiModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_TypeSafeAi_TypeSafeAiModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_TypeSafeAi_TypeSafeAiModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypeSafeAi/TypeSafeAiModelCapabilitiesLookup.cs#L14)
