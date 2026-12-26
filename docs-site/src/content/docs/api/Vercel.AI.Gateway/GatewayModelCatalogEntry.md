---
title: "GatewayModelCatalogEntry"
description: "Catalog entry describing a valid AI Gateway model ID, the public upstream providers serving it, and the providerOptions accepted when called through AI Gatew..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayModelCatalogEntry"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayModelCatalogEntry"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayModelCatalogEntry
```


Catalog entry describing a valid AI Gateway model ID, the public upstream providers serving it, and the
`providerOptions` accepted when called through AI Gateway. Maps to `GatewayModelCatalogEntry`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L220)

## Constructors

<a id="Vercel_AI_Gateway_GatewayModelCatalogEntry__ctor_"></a>
<a id="Vercel_AI_Gateway_GatewayModelCatalogEntry__ctor_Vercel_AI_Gateway_GatewayModelType_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_ModelCapability___"></a>

### `GatewayModelCatalogEntry(GatewayModelType, IReadOnlyList<string>, IReadOnlyDictionary<string, IReadOnlyDictionary<string, ModelCapability>>)`


```csharp
public GatewayModelCatalogEntry(GatewayModelType type, IReadOnlyList<string> providers, IReadOnlyDictionary<string, IReadOnlyDictionary<string, ModelCapability>> providerOptions)
```


Creates the entry.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `type` | [GatewayModelType](/api/Vercel.AI.Gateway/GatewayModelType/) |  |
| `providers` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `providerOptions` | [IReadOnlyDictionary&lt;string, IReadOnlyDictionary&lt;string, ModelCapability&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L223)

## Properties

<a id="Vercel_AI_Gateway_GatewayModelCatalogEntry_ProviderOptions_"></a>
<a id="Vercel_AI_Gateway_GatewayModelCatalogEntry_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, IReadOnlyDictionary<string, ModelCapability>> ProviderOptions { get; }
```


Supported `providerOptions` grouped by top-level namespace (`gateway` plus every serving or
reconciled upstream provider namespace).

**Value:** [IReadOnlyDictionary&lt;string, IReadOnlyDictionary&lt;string, ModelCapability&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L244)

<a id="Vercel_AI_Gateway_GatewayModelCatalogEntry_Providers_"></a>
<a id="Vercel_AI_Gateway_GatewayModelCatalogEntry_Providers"></a>

### Providers


```csharp
public IReadOnlyList<string> Providers { get; }
```


Public upstream provider slugs serving this model in AI Gateway.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L238)

<a id="Vercel_AI_Gateway_GatewayModelCatalogEntry_Type_"></a>
<a id="Vercel_AI_Gateway_GatewayModelCatalogEntry_Type"></a>

### Type


```csharp
public GatewayModelType Type { get; }
```


The model type.

**Value:** [GatewayModelType](/api/Vercel.AI.Gateway/GatewayModelType/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L235)
