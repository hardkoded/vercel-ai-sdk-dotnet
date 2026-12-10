---
title: "RerankResult"
description: "Rerank result."
editUrl: false
prev: false
next: false
sidebar:
  label: "RerankResult"
  hidden: true
---

<a id="Vercel_AI_Provider_RerankResult"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public sealed class RerankResult
```


Rerank result.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L601)

## Constructors

<a id="Vercel_AI_Provider_RerankResult__ctor_"></a>
<a id="Vercel_AI_Provider_RerankResult__ctor_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_RerankItem__System_Nullable_System_Text_Json_JsonElement__"></a>

### `RerankResult(IReadOnlyList<RerankItem>, JsonElement?)`


```csharp
public RerankResult(IReadOnlyList<RerankItem> items, JsonElement? providerMetadata = null)
```


Creates a rerank result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `items` | [IReadOnlyList&lt;RerankItem&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L604)

## Properties

<a id="Vercel_AI_Provider_RerankResult_Items_"></a>
<a id="Vercel_AI_Provider_RerankResult_Items"></a>

### Items


```csharp
public IReadOnlyList<RerankItem> Items { get; }
```


Documents ordered by relevance.

**Value:** [IReadOnlyList&lt;RerankItem&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L611)

<a id="Vercel_AI_Provider_RerankResult_ProviderMetadata_"></a>
<a id="Vercel_AI_Provider_RerankResult_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider-specific metadata keyed by provider id (upstream `providerMetadata`), or null.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L614)
