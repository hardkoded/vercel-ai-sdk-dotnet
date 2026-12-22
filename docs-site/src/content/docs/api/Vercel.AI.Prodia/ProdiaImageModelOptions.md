---
title: "ProdiaImageModelOptions"
description: "Prodia image options. Assign it to ProviderOptions as it is. Maps to ProdiaImageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "ProdiaImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Prodia_ProdiaImageModelOptions"></a>

Namespace: [Vercel.AI.Prodia](/api/Vercel.AI.Prodia/)


```csharp
public sealed class ProdiaImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Prodia image options. Assign it to `ProviderOptions` as it is. Maps to `ProdiaImageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaImageModelOptions.cs#L69)

## Properties

<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Entries_"></a>
<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaImageModelOptions.cs#L72)

<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Height_"></a>
<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Height"></a>

### Height


```csharp
public int? Height { get; set; }
```


Height in pixels, 256 to 1920.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaImageModelOptions.cs#L81)

<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Loras_"></a>
<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Loras"></a>

### Loras


```csharp
public IReadOnlyList<string>? Loras { get; set; }
```


Up to 3 LoRa models.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaImageModelOptions.cs#L87)

<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Progressive_"></a>
<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Progressive"></a>

### Progressive


```csharp
public bool? Progressive { get; set; }
```


Returns a progressive JPEG.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaImageModelOptions.cs#L90)

<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Steps_"></a>
<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Steps"></a>

### Steps


```csharp
public int? Steps { get; set; }
```


Number of iterations, 1 to 4.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaImageModelOptions.cs#L75)

<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_StylePreset_"></a>
<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_StylePreset"></a>

### StylePreset


```csharp
public ProdiaStylePreset? StylePreset { get; set; }
```


Visual theme.

**Value:** `ProdiaStylePreset?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaImageModelOptions.cs#L84)

<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Width_"></a>
<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_Width"></a>

### Width


```csharp
public int? Width { get; set; }
```


Width in pixels, 256 to 1920.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaImageModelOptions.cs#L78)

## Methods

<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Prodia_ProdiaImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `prodia`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaImageModelOptions.cs#L93)
