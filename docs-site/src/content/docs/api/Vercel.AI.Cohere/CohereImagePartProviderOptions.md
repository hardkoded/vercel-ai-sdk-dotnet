---
title: "CohereImagePartProviderOptions"
description: "Options of an image part. Assign it to ProviderOptions of an image file part as it is. Maps to CohereImagePartProviderOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereImagePartProviderOptions"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereImagePartProviderOptions"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereImagePartProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Options of an image part. Assign it to `ProviderOptions` of an image file part as it is. Maps to
`CohereImagePartProviderOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereImagePartProviderOptions.cs#L28)

## Properties

<a id="Vercel_AI_Cohere_CohereImagePartProviderOptions_Detail_"></a>
<a id="Vercel_AI_Cohere_CohereImagePartProviderOptions_Detail"></a>

### Detail


```csharp
public CohereImageDetail? Detail { get; set; }
```


Passed through as `image_url.detail`.

**Value:** `CohereImageDetail?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereImagePartProviderOptions.cs#L46)

<a id="Vercel_AI_Cohere_CohereImagePartProviderOptions_Entries_"></a>
<a id="Vercel_AI_Cohere_CohereImagePartProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereImagePartProviderOptions.cs#L31)
