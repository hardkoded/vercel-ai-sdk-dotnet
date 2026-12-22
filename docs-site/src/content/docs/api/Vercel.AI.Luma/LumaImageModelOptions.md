---
title: "LumaImageModelOptions"
description: "Luma image options. Assign it to ProviderOptions as it is. Maps to LumaImageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "LumaImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Luma_LumaImageModelOptions"></a>

Namespace: [Vercel.AI.Luma](/api/Vercel.AI.Luma/)


```csharp
public sealed class LumaImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Luma image options. Assign it to `ProviderOptions` as it is. Maps to `LumaImageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaImageModelOptions.cs#L40)

## Properties

<a id="Vercel_AI_Luma_LumaImageModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Luma_LumaImageModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Options this class does not model, sent as they are. A typed property wins over the same key.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaImageModelOptions.cs#L58)

<a id="Vercel_AI_Luma_LumaImageModelOptions_Entries_"></a>
<a id="Vercel_AI_Luma_LumaImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaImageModelOptions.cs#L43)

<a id="Vercel_AI_Luma_LumaImageModelOptions_Images_"></a>
<a id="Vercel_AI_Luma_LumaImageModelOptions_Images"></a>

### Images


```csharp
public IReadOnlyList<LumaImageConfig>? Images { get; set; }
```


Settings per input image, in order.

**Value:** [IReadOnlyList&lt;LumaImageConfig&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaImageModelOptions.cs#L49)

<a id="Vercel_AI_Luma_LumaImageModelOptions_MaxPollAttempts_"></a>
<a id="Vercel_AI_Luma_LumaImageModelOptions_MaxPollAttempts"></a>

### MaxPollAttempts


```csharp
public int? MaxPollAttempts { get; set; }
```


Maximum number of polling attempts. Defaults to 120.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaImageModelOptions.cs#L55)

<a id="Vercel_AI_Luma_LumaImageModelOptions_PollIntervalMillis_"></a>
<a id="Vercel_AI_Luma_LumaImageModelOptions_PollIntervalMillis"></a>

### PollIntervalMillis


```csharp
public int? PollIntervalMillis { get; set; }
```


Polling interval in milliseconds. Defaults to 500.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaImageModelOptions.cs#L52)

<a id="Vercel_AI_Luma_LumaImageModelOptions_ReferenceType_"></a>
<a id="Vercel_AI_Luma_LumaImageModelOptions_ReferenceType"></a>

### ReferenceType


```csharp
public LumaReferenceType? ReferenceType { get; set; }
```


How input images are used.

**Value:** `LumaReferenceType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaImageModelOptions.cs#L46)

## Methods

<a id="Vercel_AI_Luma_LumaImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Luma_LumaImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `luma`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaImageModelOptions.cs#L61)
