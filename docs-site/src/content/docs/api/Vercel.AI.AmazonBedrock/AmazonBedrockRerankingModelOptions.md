---
title: "AmazonBedrockRerankingModelOptions"
description: "Amazon Bedrock reranking options. Assign it to ProviderOptions as it is. Maps to AmazonBedrockRerankingModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AmazonBedrockRerankingModelOptions"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockRerankingModelOptions"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public sealed class AmazonBedrockRerankingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Amazon Bedrock reranking options. Assign it to `ProviderOptions` as it is. Maps to
`AmazonBedrockRerankingModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockRerankingModelOptions.cs#L15)

## Properties

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockRerankingModelOptions_AdditionalModelRequestFields_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockRerankingModelOptions_AdditionalModelRequestFields"></a>

### AdditionalModelRequestFields


```csharp
public IReadOnlyDictionary<string, JsonNode?>? AdditionalModelRequestFields { get; set; }
```


Additional model request fields.

**Value:** [IReadOnlyDictionary&lt;string, JsonNode&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockRerankingModelOptions.cs#L37)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockRerankingModelOptions_Entries_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockRerankingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockRerankingModelOptions.cs#L18)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockRerankingModelOptions_NextToken_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockRerankingModelOptions_NextToken"></a>

### NextToken


```csharp
public string? NextToken { get; set; }
```


Token that returns the next batch of results.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockRerankingModelOptions.cs#L34)
