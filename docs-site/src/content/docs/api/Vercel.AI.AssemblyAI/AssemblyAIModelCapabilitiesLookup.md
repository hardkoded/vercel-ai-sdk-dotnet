---
title: "AssemblyAIModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream assemblyaiModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "AssemblyAIModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_AssemblyAI_AssemblyAIModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.AssemblyAI](/api/Vercel.AI.AssemblyAI/)


```csharp
public static class AssemblyAIModelCapabilitiesLookup
```


Public model capability lookup. Upstream `assemblyaiModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAIModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_AssemblyAI_AssemblyAIModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAIModelCapabilitiesLookup.cs#L20)
