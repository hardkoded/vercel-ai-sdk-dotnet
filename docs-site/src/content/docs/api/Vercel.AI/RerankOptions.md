---
title: "RerankOptions"
description: "Rerank options."
editUrl: false
prev: false
next: false
sidebar:
  label: "RerankOptions"
  hidden: true
---

<a id="Vercel_AI_RerankOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RerankOptions
```


Rerank options.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L957)

## Properties

<a id="Vercel_AI_RerankOptions_Documents_"></a>
<a id="Vercel_AI_RerankOptions_Documents"></a>

### Documents


```csharp
public IReadOnlyList<string> Documents { get; set; }
```


Documents.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L969)

<a id="Vercel_AI_RerankOptions_Headers_"></a>
<a id="Vercel_AI_RerankOptions_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string?>? Headers { get; set; }
```


Headers for this call. They override the provider headers.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L978)

<a id="Vercel_AI_RerankOptions_MaxRetries_"></a>
<a id="Vercel_AI_RerankOptions_MaxRetries"></a>

### MaxRetries


```csharp
public int? MaxRetries { get; set; }
```


Maximum number of retries. Set to 0 to disable retries. The default is 2. Maps to `maxRetries`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L983)

<a id="Vercel_AI_RerankOptions_Model_"></a>
<a id="Vercel_AI_RerankOptions_Model"></a>

### Model


```csharp
public IRerankingModel? Model { get; set; }
```


Reranking model.

**Value:** [IRerankingModel](/api/Vercel.AI.Provider/IRerankingModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L960)

<a id="Vercel_AI_RerankOptions_ModelId_"></a>
<a id="Vercel_AI_RerankOptions_ModelId"></a>

### ModelId


```csharp
public string? ModelId { get; set; }
```


Gateway reranking model id. Used when [Model](#Vercel_AI_RerankOptions_Model) is not set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L963)

<a id="Vercel_AI_RerankOptions_ProviderOptions_"></a>
<a id="Vercel_AI_RerankOptions_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
```


Provider options, keyed by provider id (upstream `providerOptions`).

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L975)

<a id="Vercel_AI_RerankOptions_Query_"></a>
<a id="Vercel_AI_RerankOptions_Query"></a>

### Query


```csharp
public string Query { get; set; }
```


Query.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L966)

<a id="Vercel_AI_RerankOptions_TopN_"></a>
<a id="Vercel_AI_RerankOptions_TopN"></a>

### TopN


```csharp
public int? TopN { get; set; }
```


Maximum results.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L972)
