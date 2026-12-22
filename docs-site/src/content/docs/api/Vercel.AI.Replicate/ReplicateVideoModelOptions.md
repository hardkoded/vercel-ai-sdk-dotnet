---
title: "ReplicateVideoModelOptions"
description: "Replicate video provider options, read from providerOptions.replicate. Assign it to ProviderOptions as it is. A null property is the same as an omitted one...."
editUrl: false
prev: false
next: false
sidebar:
  label: "ReplicateVideoModelOptions"
  hidden: true
---

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions"></a>

Namespace: [Vercel.AI.Replicate](/api/Vercel.AI.Replicate/)


```csharp
public sealed class ReplicateVideoModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Replicate video provider options, read from `providerOptions.replicate`.
Assign it to `ProviderOptions` as it is. A null property is the same as an omitted one. Options this class does not model are sent as they are.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L16)

## Properties

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement> AdditionalProperties { get; set; }
```


Options this class does not model, in order. They are sent to the API as they are. Upstream passthrough.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L125)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_CondAug_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_CondAug"></a>

### CondAug


```csharp
public double? CondAug { get; set; }
```


Stable Video Diffusion. Sent as `cond_aug`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L107)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_DecodingT_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_DecodingT"></a>

### DecodingT


```csharp
public double? DecodingT { get; set; }
```


Stable Video Diffusion. Sent as `decoding_t`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L110)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_Entries_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L19)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_FramesPerSecond_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_FramesPerSecond"></a>

### FramesPerSecond


```csharp
public double? FramesPerSecond { get; set; }
```


Stable Video Diffusion. Sent as `frames_per_second`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L119)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_GuidanceScale_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_GuidanceScale"></a>

### GuidanceScale


```csharp
public double? GuidanceScale { get; set; }
```


Sent as `guidance_scale`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L98)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_MaxWaitTimeInSeconds_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_MaxWaitTimeInSeconds"></a>

### MaxWaitTimeInSeconds


```csharp
public double? MaxWaitTimeInSeconds { get; set; }
```


Maximum wait in seconds. Must be positive.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L95)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_MotionBucketId_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_MotionBucketId"></a>

### MotionBucketId


```csharp
public double? MotionBucketId { get; set; }
```


Stable Video Diffusion. Sent as `motion_bucket_id`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L104)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_NumInferenceSteps_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_NumInferenceSteps"></a>

### NumInferenceSteps


```csharp
public double? NumInferenceSteps { get; set; }
```


Sent as `num_inference_steps`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L101)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_PollIntervalMs_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_PollIntervalMs"></a>

### PollIntervalMs


```csharp
public double? PollIntervalMs { get; set; }
```


Poll interval in milliseconds. Must be positive.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L89)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_PollTimeoutMs_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_PollTimeoutMs"></a>

### PollTimeoutMs


```csharp
public double? PollTimeoutMs { get; set; }
```


Poll timeout in milliseconds. Must be positive.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L92)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_PromptOptimizer_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_PromptOptimizer"></a>

### PromptOptimizer


```csharp
public bool? PromptOptimizer { get; set; }
```


MiniMax. Sent as `prompt_optimizer`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L122)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_SizingStrategy_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_SizingStrategy"></a>

### SizingStrategy


```csharp
public string? SizingStrategy { get; set; }
```


Stable Video Diffusion. Sent as `sizing_strategy`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L116)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_VideoLength_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_VideoLength"></a>

### VideoLength


```csharp
public string? VideoLength { get; set; }
```


Stable Video Diffusion. Sent as `video_length`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L113)

## Methods

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_Parse_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_Parse_System_Text_Json_JsonElement_"></a>

### Parse(JsonElement)


```csharp
public static ReplicateVideoModelOptions? Parse(JsonElement providerOptions)
```


Reads `providerOptions.replicate`. Returns null when absent. An invalid value throws [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptions` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [ReplicateVideoModelOptions](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L131)

<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Replicate_ReplicateVideoModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `replicate`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateVideoModelOptions.cs#L22)
