---
title: "KlingAIImageModelOptions"
description: "The klingai provider options of an image call. Assign it to ProviderOptions as it is. Maps to KlingAIImageModelOptions and klingaiImageModelOptionsSchema in..."
editUrl: false
prev: false
next: false
sidebar:
  label: "KlingAIImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions"></a>

Namespace: [Vercel.AI.KlingAI](/api/Vercel.AI.KlingAI/)


```csharp
public sealed class KlingAIImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `klingai` provider options of an image call. Assign it to `ProviderOptions` as it is.
Maps to `KlingAIImageModelOptions` and `klingaiImageModelOptionsSchema` in `klingai-image-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L95)

## Properties

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_AspectRatio_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_AspectRatio"></a>

### AspectRatio


```csharp
public KlingAIImageAspectRatio? AspectRatio { get; set; }
```


Aspect ratio. Overrides the top-level aspect ratio and additionally supports `auto`.

**Value:** `KlingAIImageAspectRatio?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L121)

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_CallbackUrl_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_CallbackUrl"></a>

### CallbackUrl


```csharp
public string? CallbackUrl { get; set; }
```


Callback URL for asynchronous task status notifications.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L142)

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_Elements_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_Elements"></a>

### Elements


```csharp
public IReadOnlyList<KlingAIElement>? Elements { get; set; }
```


Multi-image reference elements. Reference images and elements together must not exceed 10.

**Value:** [IReadOnlyList&lt;KlingAIElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L130)

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_Entries_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L115)

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_ExternalTaskId_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_ExternalTaskId"></a>

### ExternalTaskId


```csharp
public string? ExternalTaskId { get; set; }
```


User-defined external task id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L139)

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_FileIds_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_FileIds"></a>

### FileIds


```csharp
public IReadOnlyList<string>? FileIds { get; set; }
```


Custom reference ids, by index of the input files, for citing images as `@id` in the prompt.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L133)

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_PollIntervalMs_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_PollIntervalMs"></a>

### PollIntervalMs


```csharp
public double? PollIntervalMs { get; set; }
```


Polling interval in milliseconds. Must be positive.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L145)

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_PollTimeoutMs_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_PollTimeoutMs"></a>

### PollTimeoutMs


```csharp
public double? PollTimeoutMs { get; set; }
```


Maximum time in milliseconds to wait for image generation. Must be positive.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L148)

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_Resolution_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_Resolution"></a>

### Resolution


```csharp
public KlingAIImageResolution? Resolution { get; set; }
```


Output image resolution tier.

**Value:** `KlingAIImageResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L118)

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_ResultType_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_ResultType"></a>

### ResultType


```csharp
public KlingAIImageResultType? ResultType { get; set; }
```


Single images or a coordinated series.

**Value:** `KlingAIImageResultType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L124)

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_SeriesAmount_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_SeriesAmount"></a>

### SeriesAmount


```csharp
public KlingAISeriesAmount? SeriesAmount { get; set; }
```


Series size, for [Series](/api/Vercel.AI.KlingAI/KlingAIImageResultType/#Vercel_AI_KlingAI_KlingAIImageResultType_Series).

**Value:** [KlingAISeriesAmount](/api/Vercel.AI.KlingAI/KlingAISeriesAmount/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L127)

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_WatermarkEnabled_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_WatermarkEnabled"></a>

### WatermarkEnabled


```csharp
public bool? WatermarkEnabled { get; set; }
```


Whether to generate watermarked results simultaneously.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L136)

## Methods

<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `klingai` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value that Kling AI does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModelOptions.cs#L161)
