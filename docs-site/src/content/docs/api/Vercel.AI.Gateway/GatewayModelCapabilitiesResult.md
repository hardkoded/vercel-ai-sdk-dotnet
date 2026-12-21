---
title: "GatewayModelCapabilitiesResult"
description: "Public metadata of a Gateway catalog model. Maps to the result of gatewayModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayModelCapabilitiesResult"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesResult"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayModelCapabilitiesResult
```


Public metadata of a Gateway catalog model. Maps to the result of `gatewayModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4311)

## Constructors

<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesResult__ctor_"></a>
<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesResult__ctor_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_Gateway_GatewayModelEndpointCapabilities__"></a>

### `GatewayModelCapabilitiesResult(string, IReadOnlyDictionary<string, GatewayModelEndpointCapabilities>)`


```csharp
public GatewayModelCapabilitiesResult(string modelId, IReadOnlyDictionary<string, GatewayModelEndpointCapabilities> endpoints)
```


Creates the result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `endpoints` | [IReadOnlyDictionary&lt;string, GatewayModelEndpointCapabilities&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4314)

## Properties

<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesResult_Endpoints_"></a>
<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesResult_Endpoints"></a>

### Endpoints


```csharp
public IReadOnlyDictionary<string, GatewayModelEndpointCapabilities> Endpoints { get; }
```


Endpoint metadata keyed by the operation name, such as `language`.

**Value:** [IReadOnlyDictionary&lt;string, GatewayModelEndpointCapabilities&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4330)

<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesResult_ModelId_"></a>
<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesResult_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


The model id that was looked up.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4327)

<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesResult_Provider_"></a>
<a id="Vercel_AI_Gateway_GatewayModelCapabilitiesResult_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Always `gateway`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4324)
