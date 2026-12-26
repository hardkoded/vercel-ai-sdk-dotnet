---
title: "AlibabaCacheControlOptions"
description: "Alibaba provider options of a message or a content part: a cache breakpoint. Assign it to the ProviderOptions of the message or part as it is. A .NET-only ty..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaCacheControlOptions"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaCacheControlOptions"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaCacheControlOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Alibaba provider options of a message or a content part: a cache breakpoint. Assign it to the
`ProviderOptions` of the message or part as it is. A .NET-only type that types the `cacheControl` entry that
upstream reads from `providerOptions.alibaba` of a message (`get-cache-control.ts`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L142)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaCacheControlOptions_CacheControl_"></a>
<a id="Vercel_AI_Alibaba_AlibabaCacheControlOptions_CacheControl"></a>

### CacheControl


```csharp
public AlibabaCacheControl? CacheControl { get; set; }
```


The cache breakpoint of the message or part. Alibaba allows at most 4 breakpoints per request.

**Value:** [AlibabaCacheControl](/api/Vercel.AI.Alibaba/AlibabaCacheControl/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L148)

<a id="Vercel_AI_Alibaba_AlibabaCacheControlOptions_Entries_"></a>
<a id="Vercel_AI_Alibaba_AlibabaCacheControlOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L145)

## Methods

<a id="Vercel_AI_Alibaba_AlibabaCacheControlOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Alibaba_AlibabaCacheControlOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `alibaba`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L151)
