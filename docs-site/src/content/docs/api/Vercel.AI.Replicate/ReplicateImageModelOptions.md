---
title: "ReplicateImageModelOptions"
description: "Replicate image options. Assign it to ProviderOptions as it is. Maps to ReplicateImageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "ReplicateImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions"></a>

Namespace: [Vercel.AI.Replicate](/api/Vercel.AI.Replicate/)


```csharp
public sealed class ReplicateImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Replicate image options. Assign it to `ProviderOptions` as it is. Maps to `ReplicateImageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L27)

## Properties

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Options this class does not model, sent as they are. A typed property wins over the same key.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L60)

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_Entries_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L30)

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_GuidanceScale_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_GuidanceScale"></a>

### GuidanceScale


```csharp
public double? GuidanceScale { get; set; }
```


Classifier-free guidance scale.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L42)

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_MaxPollAttempts_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_MaxPollAttempts"></a>

### MaxPollAttempts


```csharp
public int? MaxPollAttempts { get; set; }
```


Maximum number of polling attempts. Defaults to 240.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L39)

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_MaxWaitTimeInSeconds_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_MaxWaitTimeInSeconds"></a>

### MaxWaitTimeInSeconds


```csharp
public int? MaxWaitTimeInSeconds { get; set; }
```


Maximum wait of the sync mode in seconds.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L33)

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_NegativePrompt_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_NegativePrompt"></a>

### NegativePrompt


```csharp
public string? NegativePrompt { get; set; }
```


What to avoid in the image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L48)

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_NumInferenceSteps_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_NumInferenceSteps"></a>

### NumInferenceSteps


```csharp
public double? NumInferenceSteps { get; set; }
```


Number of denoising steps.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L45)

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public ReplicateImageOutputFormat? OutputFormat { get; set; }
```


Output image format.

**Value:** `ReplicateImageOutputFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L51)

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_OutputQuality_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_OutputQuality"></a>

### OutputQuality


```csharp
public double? OutputQuality { get; set; }
```


Quality of `jpg` and `webp` output, 1 to 100.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L54)

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_PollIntervalMillis_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_PollIntervalMillis"></a>

### PollIntervalMillis


```csharp
public int? PollIntervalMillis { get; set; }
```


Polling interval in milliseconds. Defaults to 500.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L36)

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_Strength_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_Strength"></a>

### Strength


```csharp
public double? Strength { get; set; }
```


Strength of an image-to-image transformation, 0 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L57)

## Methods

<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Replicate_ReplicateImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `replicate`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateImageModelOptions.cs#L63)
