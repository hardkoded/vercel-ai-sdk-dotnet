---
title: "EmbeddingResult"
description: "Embedding vector result."
editUrl: false
prev: false
next: false
sidebar:
  label: "EmbeddingResult"
  hidden: true
---

<a id="Vercel_AI_Provider_EmbeddingResult"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public sealed class EmbeddingResult
```


Embedding vector result.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L31)

## Constructors

<a id="Vercel_AI_Provider_EmbeddingResult__ctor_"></a>
<a id="Vercel_AI_Provider_EmbeddingResult__ctor_System_Collections_Generic_IReadOnlyList_System_Single____System_Nullable_System_Double__System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_CallWarning__Vercel_AI_Provider_EmbeddingResponseInfo_System_Nullable_System_Text_Json_JsonElement__"></a>

### `EmbeddingResult(IReadOnlyList<float[]>, double?, IReadOnlyList<CallWarning>?, EmbeddingResponseInfo?, JsonElement?)`


```csharp
public EmbeddingResult(IReadOnlyList<float[]> embeddings, double? tokens, IReadOnlyList<CallWarning>? warnings = null, EmbeddingResponseInfo? response = null, JsonElement? providerMetadata = null)
```


Creates an embedding result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `embeddings` | [IReadOnlyList&lt;float\[\]&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `tokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `warnings` | [IReadOnlyList&lt;CallWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `response` | [EmbeddingResponseInfo](/api/Vercel.AI.Provider/EmbeddingResponseInfo/) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L34)

## Properties

<a id="Vercel_AI_Provider_EmbeddingResult_Embeddings_"></a>
<a id="Vercel_AI_Provider_EmbeddingResult_Embeddings"></a>

### Embeddings


```csharp
public IReadOnlyList<float[]> Embeddings { get; }
```


One vector per input value.

**Value:** [IReadOnlyList&lt;float\[\]&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L59)

<a id="Vercel_AI_Provider_EmbeddingResult_ProviderMetadata_"></a>
<a id="Vercel_AI_Provider_EmbeddingResult_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider-specific metadata of this call, keyed by provider name. Maps to `providerMetadata`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L56)

<a id="Vercel_AI_Provider_EmbeddingResult_Response_"></a>
<a id="Vercel_AI_Provider_EmbeddingResult_Response"></a>

### Response


```csharp
public EmbeddingResponseInfo? Response { get; }
```


Raw HTTP response of this call, when the provider reports it.

**Value:** [EmbeddingResponseInfo](/api/Vercel.AI.Provider/EmbeddingResponseInfo/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L53)

<a id="Vercel_AI_Provider_EmbeddingResult_Tokens_"></a>
<a id="Vercel_AI_Provider_EmbeddingResult_Tokens"></a>

### Tokens


```csharp
public double? Tokens { get; }
```


Token usage, when the provider reports it.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L62)

<a id="Vercel_AI_Provider_EmbeddingResult_Warnings_"></a>
<a id="Vercel_AI_Provider_EmbeddingResult_Warnings"></a>

### Warnings


```csharp
public IReadOnlyList<CallWarning> Warnings { get; }
```


Warnings of this call.

**Value:** [IReadOnlyList&lt;CallWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L50)
