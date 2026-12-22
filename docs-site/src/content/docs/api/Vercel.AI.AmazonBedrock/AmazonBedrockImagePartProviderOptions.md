---
title: "AmazonBedrockImagePartProviderOptions"
description: "Options of an image part. Assign it to ProviderOptions of an image file part as it is. Maps to AmazonBedrockImagePartProviderOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AmazonBedrockImagePartProviderOptions"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImagePartProviderOptions"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public sealed class AmazonBedrockImagePartProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Options of an image part. Assign it to `ProviderOptions` of an image file part as it is. Maps to
`AmazonBedrockImagePartProviderOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockPartProviderOptions.cs#L95)

## Properties

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImagePartProviderOptions_Entries_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImagePartProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockPartProviderOptions.cs#L98)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImagePartProviderOptions_GuardContent_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImagePartProviderOptions_GuardContent"></a>

### GuardContent


```csharp
public bool? GuardContent { get; set; }
```


Marks the image for the guardrail to check.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockPartProviderOptions.cs#L113)
