---
title: "AmazonBedrockEmbeddingModelOptions"
description: "Amazon Bedrock embedding options. Assign it to ProviderOptions as it is. Maps to AmazonBedrockEmbeddingModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AmazonBedrockEmbeddingModelOptions"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public sealed class AmazonBedrockEmbeddingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Amazon Bedrock embedding options. Assign it to `ProviderOptions` as it is. Maps to
`AmazonBedrockEmbeddingModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockEmbeddingModelOptions.cs#L75)

## Properties

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_Dimensions_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_Dimensions"></a>

### Dimensions


```csharp
public int? Dimensions { get; set; }
```


Titan v2 output dimensions: 1024, 512 or 256.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockEmbeddingModelOptions.cs#L123)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_EmbeddingDimension_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_EmbeddingDimension"></a>

### EmbeddingDimension


```csharp
public int? EmbeddingDimension { get; set; }
```


Nova output dimensions: 256, 384, 1024 or 3072.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockEmbeddingModelOptions.cs#L129)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_EmbeddingPurpose_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_EmbeddingPurpose"></a>

### EmbeddingPurpose


```csharp
public AmazonBedrockEmbeddingPurpose? EmbeddingPurpose { get; set; }
```


Purpose of a Nova embedding.

**Value:** `AmazonBedrockEmbeddingPurpose?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockEmbeddingModelOptions.cs#L132)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_Entries_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockEmbeddingModelOptions.cs#L78)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_InputType_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_InputType"></a>

### InputType


```csharp
public AmazonBedrockEmbeddingInputType? InputType { get; set; }
```


Input type of a Cohere embedding.

**Value:** `AmazonBedrockEmbeddingInputType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockEmbeddingModelOptions.cs#L135)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_Normalize_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_Normalize"></a>

### Normalize


```csharp
public bool? Normalize { get; set; }
```


Normalizes Titan v2 embeddings. Defaults to true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockEmbeddingModelOptions.cs#L126)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_OutputDimension_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_OutputDimension"></a>

### OutputDimension


```csharp
public int? OutputDimension { get; set; }
```


Cohere v4 output dimensions: 256, 512, 1024 or 1536.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockEmbeddingModelOptions.cs#L141)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_Truncate_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelOptions_Truncate"></a>

### Truncate


```csharp
public AmazonBedrockEmbeddingTruncate? Truncate { get; set; }
```


Truncation of Cohere and Nova embeddings.

**Value:** `AmazonBedrockEmbeddingTruncate?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockEmbeddingModelOptions.cs#L138)
