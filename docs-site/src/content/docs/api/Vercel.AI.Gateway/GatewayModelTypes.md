---
title: "GatewayModelTypes"
description: "Maps GatewayModelType to and from the upstream string literal."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayModelTypes"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayModelTypes"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public static class GatewayModelTypes
```


Maps [GatewayModelType](/api/Vercel.AI.Gateway/GatewayModelType/) to and from the upstream string literal.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L42)

## Methods

<a id="Vercel_AI_Gateway_GatewayModelTypes_ToWireString_"></a>
<a id="Vercel_AI_Gateway_GatewayModelTypes_ToWireString_Vercel_AI_Gateway_GatewayModelType_"></a>

### ToWireString(GatewayModelType)


```csharp
public static string ToWireString(this GatewayModelType type)
```


Returns the upstream string, such as `language`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `type` | [GatewayModelType](/api/Vercel.AI.Gateway/GatewayModelType/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L45)

<a id="Vercel_AI_Gateway_GatewayModelTypes_TryParse_"></a>
<a id="Vercel_AI_Gateway_GatewayModelTypes_TryParse_System_String_Vercel_AI_Gateway_GatewayModelType__"></a>

### TryParse(string, out GatewayModelType)


```csharp
public static bool TryParse(string value, out GatewayModelType type)
```


Parses the upstream string. Returns false for an unknown value.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `type` | [GatewayModelType](/api/Vercel.AI.Gateway/GatewayModelType/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L62)
