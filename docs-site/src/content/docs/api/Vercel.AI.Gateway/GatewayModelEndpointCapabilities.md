---
title: "GatewayModelEndpointCapabilities"
description: "Metadata of one endpoint of a Gateway model. Maps to the value type of gatewayModelCapabilities().endpoints."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayModelEndpointCapabilities"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayModelEndpointCapabilities"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayModelEndpointCapabilities
```


Metadata of one endpoint of a Gateway model. Maps to the value type of `gatewayModelCapabilities().endpoints`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4323)

## Constructors

<a id="Vercel_AI_Gateway_GatewayModelEndpointCapabilities__ctor_"></a>
<a id="Vercel_AI_Gateway_GatewayModelEndpointCapabilities__ctor_Vercel_AI_Gateway_GatewayModelType_Vercel_AI_Gateway_GatewayPublicModelCapabilities_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_ModelCapability___"></a>

### `GatewayModelEndpointCapabilities(GatewayModelType, GatewayPublicModelCapabilities, IReadOnlyDictionary<string, IReadOnlyDictionary<string, ModelCapability>>)`


```csharp
public GatewayModelEndpointCapabilities(GatewayModelType operation, GatewayPublicModelCapabilities capabilities, IReadOnlyDictionary<string, IReadOnlyDictionary<string, ModelCapability>> providerOptions)
```


Creates the endpoint metadata.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `operation` | [GatewayModelType](/api/Vercel.AI.Gateway/GatewayModelType/) |  |
| `capabilities` | [GatewayPublicModelCapabilities](/api/Vercel.AI.Gateway/GatewayPublicModelCapabilities/) |  |
| `providerOptions` | [IReadOnlyDictionary&lt;string, IReadOnlyDictionary&lt;string, ModelCapability&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4326)

## Properties

<a id="Vercel_AI_Gateway_GatewayModelEndpointCapabilities_Capabilities_"></a>
<a id="Vercel_AI_Gateway_GatewayModelEndpointCapabilities_Capabilities"></a>

### Capabilities


```csharp
public GatewayPublicModelCapabilities Capabilities { get; }
```


Serving providers, variant, reasoning, fast mode and service tiers of the model.

**Value:** [GatewayPublicModelCapabilities](/api/Vercel.AI.Gateway/GatewayPublicModelCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4341)

<a id="Vercel_AI_Gateway_GatewayModelEndpointCapabilities_Operation_"></a>
<a id="Vercel_AI_Gateway_GatewayModelEndpointCapabilities_Operation"></a>

### Operation


```csharp
public GatewayModelType Operation { get; }
```


The operation the endpoint serves.

**Value:** [GatewayModelType](/api/Vercel.AI.Gateway/GatewayModelType/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4338)

<a id="Vercel_AI_Gateway_GatewayModelEndpointCapabilities_ProviderOptions_"></a>
<a id="Vercel_AI_Gateway_GatewayModelEndpointCapabilities_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, IReadOnlyDictionary<string, ModelCapability>> ProviderOptions { get; }
```


Supported `providerOptions` grouped by top-level namespace.

**Value:** [IReadOnlyDictionary&lt;string, IReadOnlyDictionary&lt;string, ModelCapability&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalog.cs#L4344)
