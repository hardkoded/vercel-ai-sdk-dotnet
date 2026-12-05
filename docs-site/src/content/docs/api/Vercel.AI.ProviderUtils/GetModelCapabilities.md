---
title: "GetModelCapabilities"
description: "Projects a provider's catalog into public metadata. Upstream getModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GetModelCapabilities"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_GetModelCapabilities"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class GetModelCapabilities
```


Projects a provider's catalog into public metadata. Upstream `getModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L85)

## Methods

<a id="Vercel_AI_ProviderUtils_GetModelCapabilities_Invoke_"></a>
<a id="Vercel_AI_ProviderUtils_GetModelCapabilities_Invoke__1_System_String_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_ModelEntry___0___Vercel_AI_ProviderOptionDefinitions_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Collections_Generic_IReadOnlyList_System_String___"></a>

### `Invoke<TRequestConfig>(string, string, IReadOnlyDictionary<string, ModelEntry<TRequestConfig>>, ProviderOptionDefinitions?, IReadOnlyDictionary<string, IReadOnlyList<string>>?)`


```csharp
public static ModelCapabilitiesResult? Invoke<TRequestConfig>(string provider, string modelId, IReadOnlyDictionary<string, ModelEntry<TRequestConfig>> catalog, ProviderOptionDefinitions? providerOptions = null, IReadOnlyDictionary<string, IReadOnlyList<string>>? endpoints = null) where TRequestConfig : class
```


Looks up a model by id. A catalog may hold a `*` entry that matches any other id. Returns null when
neither the id nor `*` is in the catalog.

**Type parameters**

| Name | Description |
| --- | --- |
| `TRequestConfig` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Provider id. |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Model id. |
| `catalog` | [IReadOnlyDictionary&lt;string, ModelEntry&lt;TRequestConfig&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | Catalog entries keyed by model id. |
| `providerOptions` | [ProviderOptionDefinitions](/api/Vercel.AI/ProviderOptionDefinitions/) | Provider option definitions of the provider. |
| `endpoints` | [IReadOnlyDictionary&lt;string, IReadOnlyList&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | Endpoint names of each operation. An operation not listed here uses its own name as the endpoint name. |

**Returns:** [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L112)
