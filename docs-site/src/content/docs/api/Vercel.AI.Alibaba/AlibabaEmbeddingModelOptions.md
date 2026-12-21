---
title: "AlibabaEmbeddingModelOptions"
description: "Alibaba embedding provider options, sent under providerOptions.alibaba. Assign it to ProviderOptions as it is. Maps to AlibabaEmbeddingModelOptions."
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
public sealed class AlibabaEmbeddingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Alibaba embedding provider options, sent under `providerOptions.alibaba`. Assign it to `ProviderOptions` as
it is. Maps to `AlibabaEmbeddingModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L17)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_Dimension_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_Dimension"></a>

### Dimension


```csharp
public int? Dimension { get; set; }
```


The dimension of the output embedding vectors. Defaults to 1024.
`text-embedding-v4` also supports 1536 and 2048 dimensions.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L32)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_Entries_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L20)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_OutputType_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_OutputType"></a>

### OutputType


```csharp
public AlibabaEmbeddingOutputType? OutputType { get; set; }
```


The output vector type. Defaults to [Dense](/api/Vercel.AI.Alibaba/AlibabaEmbeddingOutputType/#Vercel_AI_Alibaba_AlibabaEmbeddingOutputType_Dense). Sparse-only output is not
supported by the embedding interface, which requires dense number arrays.

**Value:** `AlibabaEmbeddingOutputType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L38)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_TextType_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_TextType"></a>

### TextType


```csharp
public AlibabaEmbeddingTextType? TextType { get; set; }
```


Differentiates query text from document text for asymmetric retrieval tasks. Defaults to
[Document](/api/Vercel.AI.Alibaba/AlibabaEmbeddingTextType/#Vercel_AI_Alibaba_AlibabaEmbeddingTextType_Document).

**Value:** `AlibabaEmbeddingTextType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L26)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L67)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `alibaba`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModelOptions.cs#L41)
