---
title: "AmazonBedrockFilePartProviderOptions"
description: "Options of a file part. Assign it to ProviderOptions of a file part as it is. Maps to AmazonBedrockFilePartProviderOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AmazonBedrockFilePartProviderOptions"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockFilePartProviderOptions"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public sealed class AmazonBedrockFilePartProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Options of a file part. Assign it to `ProviderOptions` of a file part as it is. Maps to
`AmazonBedrockFilePartProviderOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockPartProviderOptions.cs#L22)

## Properties

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockFilePartProviderOptions_Citations_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockFilePartProviderOptions_Citations"></a>

### Citations


```csharp
public AmazonBedrockCitationsOptions? Citations { get; set; }
```


Citation configuration of the document.

**Value:** [AmazonBedrockCitationsOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockCitationsOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockPartProviderOptions.cs#L40)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockFilePartProviderOptions_Entries_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockFilePartProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockPartProviderOptions.cs#L25)
