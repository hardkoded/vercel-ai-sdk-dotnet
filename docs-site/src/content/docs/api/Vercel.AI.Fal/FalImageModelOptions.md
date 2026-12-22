---
title: "FalImageModelOptions"
description: "fal image options. Assign it to ProviderOptions as it is. Maps to FalImageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "FalImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Fal_FalImageModelOptions"></a>

Namespace: [Vercel.AI.Fal](/api/Vercel.AI.Fal/)


```csharp
public sealed class FalImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


fal image options. Assign it to `ProviderOptions` as it is. Maps to `FalImageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L37)

## Properties

<a id="Vercel_AI_Fal_FalImageModelOptions_Acceleration_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_Acceleration"></a>

### Acceleration


```csharp
public FalAcceleration? Acceleration { get; set; }
```


Acceleration level.

**Value:** `FalAcceleration?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L67)

<a id="Vercel_AI_Fal_FalImageModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Options this class does not model, sent as they are. A typed property wins over the same key.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L76)

<a id="Vercel_AI_Fal_FalImageModelOptions_EnableSafetyChecker_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_EnableSafetyChecker"></a>

### EnableSafetyChecker


```csharp
public bool? EnableSafetyChecker { get; set; }
```


Turns the safety checker on.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L55)

<a id="Vercel_AI_Fal_FalImageModelOptions_Entries_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L40)

<a id="Vercel_AI_Fal_FalImageModelOptions_GuidanceScale_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_GuidanceScale"></a>

### GuidanceScale


```csharp
public double? GuidanceScale { get; set; }
```


Guidance scale, 1 to 20.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L49)

<a id="Vercel_AI_Fal_FalImageModelOptions_ImageUrl_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_ImageUrl"></a>

### ImageUrl


```csharp
public string? ImageUrl { get; set; }
```


Deprecated upstream: use the images of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L43)

<a id="Vercel_AI_Fal_FalImageModelOptions_MaskUrl_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_MaskUrl"></a>

### MaskUrl


```csharp
public string? MaskUrl { get; set; }
```


Deprecated upstream: use the mask of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L46)

<a id="Vercel_AI_Fal_FalImageModelOptions_NumInferenceSteps_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_NumInferenceSteps"></a>

### NumInferenceSteps


```csharp
public int? NumInferenceSteps { get; set; }
```


Number of inference steps, 1 to 50.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L52)

<a id="Vercel_AI_Fal_FalImageModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public FalImageOutputFormat? OutputFormat { get; set; }
```


Output image format.

**Value:** `FalImageOutputFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L58)

<a id="Vercel_AI_Fal_FalImageModelOptions_SafetyTolerance_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_SafetyTolerance"></a>

### SafetyTolerance


```csharp
public int? SafetyTolerance { get; set; }
```


Safety tolerance, 1 to 6.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L70)

<a id="Vercel_AI_Fal_FalImageModelOptions_Strength_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_Strength"></a>

### Strength


```csharp
public double? Strength { get; set; }
```


Strength of an image-to-image transformation.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L64)

<a id="Vercel_AI_Fal_FalImageModelOptions_SyncMode_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_SyncMode"></a>

### SyncMode


```csharp
public bool? SyncMode { get; set; }
```


Uses sync mode.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L61)

<a id="Vercel_AI_Fal_FalImageModelOptions_UseMultipleImages_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_UseMultipleImages"></a>

### UseMultipleImages


```csharp
public bool? UseMultipleImages { get; set; }
```


Sends all input images as `image_urls`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L73)

## Methods

<a id="Vercel_AI_Fal_FalImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Fal_FalImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `fal`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalImageModelOptions.cs#L79)
