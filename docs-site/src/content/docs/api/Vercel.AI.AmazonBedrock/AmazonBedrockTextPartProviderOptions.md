---
title: "AmazonBedrockTextPartProviderOptions"
description: "Options of a text part. Assign it to ProviderOptions of a text part as it is. Maps to AmazonBedrockTextPartProviderOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AmazonBedrockTextPartProviderOptions"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockTextPartProviderOptions"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public sealed class AmazonBedrockTextPartProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Options of a text part. Assign it to `ProviderOptions` of a text part as it is. Maps to
`AmazonBedrockTextPartProviderOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockPartProviderOptions.cs#L60)

## Properties

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockTextPartProviderOptions_Entries_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockTextPartProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockPartProviderOptions.cs#L63)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockTextPartProviderOptions_GuardContent_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockTextPartProviderOptions_GuardContent"></a>

### GuardContent


```csharp
public bool? GuardContent { get; set; }
```


Marks the text for the guardrail to check.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockPartProviderOptions.cs#L85)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockTextPartProviderOptions_GuardContentQualifiers_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockTextPartProviderOptions_GuardContentQualifiers"></a>

### GuardContentQualifiers


```csharp
public IReadOnlyList<AmazonBedrockGuardContentQualifier>? GuardContentQualifiers { get; set; }
```


How the guardrail treats the text.

**Value:** [IReadOnlyList&lt;AmazonBedrockGuardContentQualifier&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockPartProviderOptions.cs#L88)
