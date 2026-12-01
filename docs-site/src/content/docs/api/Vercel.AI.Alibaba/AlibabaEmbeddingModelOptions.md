---
title: "AlibabaEmbeddingModelOptions"
description: "Alibaba embedding provider options, read from providerOptions.alibaba. Maps to AlibabaEmbeddingModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaEmbeddingModelOptions"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaEmbeddingModelOptions
```


Alibaba embedding provider options, read from `providerOptions.alibaba`. Maps to `AlibabaEmbeddingModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L12)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_Dimension_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_Dimension"></a>

### Dimension


```csharp
public int? Dimension { get; init; }
```


The dimension of the output embedding vectors. Defaults to 1024.
`text-embedding-v4` also supports 1536 and 2048 dimensions.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L24)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_OutputType_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_OutputType"></a>

### OutputType


```csharp
public string? OutputType { get; init; }
```


The output vector type: `dense`, `sparse` or `dense&sparse`. Defaults to `dense`.
Sparse-only output is not supported by the embedding interface, which requires dense number arrays.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L30)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_TextType_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_TextType"></a>

### TextType


```csharp
public string? TextType { get; init; }
```


Differentiates query text from document text for asymmetric retrieval tasks: `query` or `document`.
Defaults to `document`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L18)

## Methods

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_Parse_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_Parse_System_Nullable_System_Text_Json_JsonElement__"></a>

### Parse(JsonElement?)


```csharp
public static AlibabaEmbeddingModelOptions? Parse(JsonElement? providerOptions)
```


Parses `providerOptions.alibaba`. Maps to `parseProviderOptions` with `alibabaEmbeddingModelOptions`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptions` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [AlibabaEmbeddingModelOptions](./)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has the wrong shape. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L34)
