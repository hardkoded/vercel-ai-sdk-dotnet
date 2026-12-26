---
title: "GatewayPublicModelCapabilities"
description: "Public capability metadata projected by gatewayModelCapabilities(). Maps to GatewayPublicModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayPublicModelCapabilities"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayPublicModelCapabilities"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayPublicModelCapabilities
```


Public capability metadata projected by `gatewayModelCapabilities()`. Maps to
`GatewayPublicModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L254)

## Properties

<a id="Vercel_AI_Gateway_GatewayPublicModelCapabilities_Fast_"></a>
<a id="Vercel_AI_Gateway_GatewayPublicModelCapabilities_Fast"></a>

### Fast


```csharp
public bool? Fast { get; init; }
```


Whether the model supports fast-mode routing.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L266)

<a id="Vercel_AI_Gateway_GatewayPublicModelCapabilities_Providers_"></a>
<a id="Vercel_AI_Gateway_GatewayPublicModelCapabilities_Providers"></a>

### Providers


```csharp
public IReadOnlyList<string> Providers { get; init; }
```


Public upstream provider slugs serving this model in AI Gateway.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L257)

<a id="Vercel_AI_Gateway_GatewayPublicModelCapabilities_Reasoning_"></a>
<a id="Vercel_AI_Gateway_GatewayPublicModelCapabilities_Reasoning"></a>

### Reasoning


```csharp
public bool? Reasoning { get; init; }
```


Whether the model supports reasoning in AI Gateway.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L263)

<a id="Vercel_AI_Gateway_GatewayPublicModelCapabilities_Tiers_"></a>
<a id="Vercel_AI_Gateway_GatewayPublicModelCapabilities_Tiers"></a>

### Tiers


```csharp
public IReadOnlyDictionary<string, ServiceTierSupport>? Tiers { get; init; }
```


Configured priced service tiers by provider slug.

**Value:** [IReadOnlyDictionary&lt;string, ServiceTierSupport&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L269)

<a id="Vercel_AI_Gateway_GatewayPublicModelCapabilities_Variant_"></a>
<a id="Vercel_AI_Gateway_GatewayPublicModelCapabilities_Variant"></a>

### Variant


```csharp
public GatewayModelVariant? Variant { get; init; }
```


Synthesized variant suffix when applicable.

**Value:** `GatewayModelVariant?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L260)
