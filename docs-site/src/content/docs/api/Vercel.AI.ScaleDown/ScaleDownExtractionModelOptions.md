---
title: "ScaleDownExtractionModelOptions"
description: "Provider options of a ScaleDown extraction model, sent under providerOptions.scaledown. Assign it to ProviderOptions as it is. Maps to ScaleDownExtractionMod..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ScaleDownExtractionModelOptions"
  hidden: true
---

<a id="Vercel_AI_ScaleDown_ScaleDownExtractionModelOptions"></a>

Namespace: [Vercel.AI.ScaleDown](/api/Vercel.AI.ScaleDown/)


```csharp
public sealed class ScaleDownExtractionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of a ScaleDown extraction model, sent under `providerOptions.scaledown`. Assign it to
`ProviderOptions` as it is. Maps to `ScaleDownExtractionModelOptions` of
`scaledown-extraction-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ScaleDown/ScaleDownExtractionModelOptions.cs#L17)

## Properties

<a id="Vercel_AI_ScaleDown_ScaleDownExtractionModelOptions_Entries_"></a>
<a id="Vercel_AI_ScaleDown_ScaleDownExtractionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ScaleDown/ScaleDownExtractionModelOptions.cs#L20)

<a id="Vercel_AI_ScaleDown_ScaleDownExtractionModelOptions_Threshold_"></a>
<a id="Vercel_AI_ScaleDown_ScaleDownExtractionModelOptions_Threshold"></a>

### Threshold


```csharp
public double? Threshold { get; set; }
```


Minimum confidence for returned matches, from 0 to 1. Defaults to 0.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ScaleDown/ScaleDownExtractionModelOptions.cs#L23)

## Methods

<a id="Vercel_AI_ScaleDown_ScaleDownExtractionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_ScaleDown_ScaleDownExtractionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `scaledown`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | [Threshold](#Vercel_AI_ScaleDown_ScaleDownExtractionModelOptions_Threshold) is outside 0 to 1. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ScaleDown/ScaleDownExtractionModelOptions.cs#L27)
