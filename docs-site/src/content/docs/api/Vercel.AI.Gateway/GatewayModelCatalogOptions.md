---
title: "GatewayModelCatalogOptions"
description: "Builds GatewayModelCatalogEntry values from compact per-model specs, combining Gateway-level options with every serving or reconciled upstream provider names..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayModelCatalogOptions"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayModelCatalogOptions"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public static class GatewayModelCatalogOptions
```


Builds [GatewayModelCatalogEntry](/api/Vercel.AI.Gateway/GatewayModelCatalogEntry/) values from compact per-model specs, combining Gateway-level options
with every serving or reconciled upstream provider namespace. Maps to `gateway-model-catalog-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogOptions.cs#L14)

## Methods

<a id="Vercel_AI_Gateway_GatewayModelCatalogOptions_BuildGatewayModelEntry_"></a>
<a id="Vercel_AI_Gateway_GatewayModelCatalogOptions_BuildGatewayModelEntry_System_String_Vercel_AI_Gateway_GatewayModelType_Vercel_AI_Gateway_GatewayModelRowSpec_"></a>

### BuildGatewayModelEntry(string, GatewayModelType, GatewayModelRowSpec)


```csharp
public static GatewayModelCatalogEntry BuildGatewayModelEntry(string modelId, GatewayModelType type, GatewayModelRowSpec rowSpec)
```


Builds a [GatewayModelCatalogEntry](/api/Vercel.AI.Gateway/GatewayModelCatalogEntry/) from a compact per-model spec, combining Gateway-level options
with every serving or reconciled upstream provider namespace and applying per-model overrides. Maps to
`buildGatewayModelEntry`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Gateway model id. |
| `type` | [GatewayModelType](/api/Vercel.AI.Gateway/GatewayModelType/) | Model type. |
| `rowSpec` | [GatewayModelRowSpec](/api/Vercel.AI.Gateway/GatewayModelRowSpec/) | Compact spec of the model. |

**Returns:** [GatewayModelCatalogEntry](/api/Vercel.AI.Gateway/GatewayModelCatalogEntry/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogOptions.cs#L1735)
