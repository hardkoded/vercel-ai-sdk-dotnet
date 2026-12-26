---
title: "GatewayModelCapabilitiesLookup"
description: "Public model capability lookup. Maps to gatewayModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public static class GatewayModelCapabilitiesLookup
```


Public model capability lookup. Maps to `gatewayModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4374)

## Methods

<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesLookup_Get_System_String_"></a>

### Get(string)


```csharp
public static GatewayModelCapabilitiesResult? Get(string modelId)
```


Returns the declared capabilities and resolved provider options for a Gateway model, or null for an id the
catalog does not list. The result is a copy: changing it does not change the catalog. Router models such as
`vercel/auto` choose the model per request, so they list no providers and no per-model options;
`gateway` options still apply.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [GatewayModelCapabilitiesResult](/api/Vercel.AI.Gateway/GatewayModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4382)
