---
title: "AnthropicModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream anthropicModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public static class AnthropicModelCapabilitiesLookup
```


Public model capability lookup. Upstream `anthropicModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilitiesLookup.cs#L24)
