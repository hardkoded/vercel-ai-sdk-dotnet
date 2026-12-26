---
title: "TopazVideoModelOptions"
description: "Provider options for Topaz video models. Maps to topazVideoModelOptionsSchema. The video-specific filter settings are sent as fields of the model's filters[]..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TopazVideoModelOptions"
  hidden: true
---

<a id="Vercel_AI_Topaz_TopazVideoModelOptions"></a>

Namespace: [Vercel.AI.Topaz](/api/Vercel.AI.Topaz/)


```csharp
public sealed class TopazVideoModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options for Topaz video models. Maps to `topazVideoModelOptionsSchema`.
The video-specific filter settings are sent as fields of the model's `filters[]` entry. Assign it to
`ProviderOptions` as it is.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L100)

## Properties

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_AdditionalFilters_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_AdditionalFilters"></a>

### AdditionalFilters


```csharp
public IReadOnlyList<JsonElement>? AdditionalFilters { get; set; }
```


Extra `filters[]` entries to send alongside the model's own filter, e.g. a frame-interpolation filter.
Each entry must include a `model` key.

**Value:** [IReadOnlyList&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L286)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Auto_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Auto"></a>

### Auto


```csharp
public string? Auto { get; set; }
```


Proteus: parameter estimation mode.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L298)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Blur_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Blur"></a>

### Blur


```csharp
public double? Blur { get; set; }
```


Proteus: sharpening, -1 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L325)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Compression_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Compression"></a>

### Compression


```csharp
public double? Compression { get; set; }
```


Proteus: compression artifact removal, -1 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L307)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Details_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Details"></a>

### Details


```csharp
public double? Details { get; set; }
```


Proteus: detail recovery, -1 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L310)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Entries_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L130)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_FieldOrder_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_FieldOrder"></a>

### FieldOrder


```csharp
public string? FieldOrder { get; set; }
```


Proteus: field order for interlaced input.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L301)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Filter_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Filter"></a>

### Filter


```csharp
public JsonElement? Filter { get; set; }
```


Escape hatch for filter settings this package does not model yet. Merged into the model's filter entry,
taking precedence over the typed options.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L292)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_FocusFixLevel_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_FocusFixLevel"></a>

### FocusFixLevel


```csharp
public string? FocusFixLevel { get; set; }
```


Proteus: focus-fix strength.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L304)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Grain_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Grain"></a>

### Grain


```csharp
public double? Grain { get; set; }
```


Proteus: grain amount, 0 to 0.1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L328)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_GrainSigma_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_GrainSigma"></a>

### GrainSigma


```csharp
public double? GrainSigma { get; set; }
```


Proteus: grain sigma, 0 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L331)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_GrainSize_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_GrainSize"></a>

### GrainSize


```csharp
public double? GrainSize { get; set; }
```


Proteus: grain size, 0 to 5.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L334)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_GrainType_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_GrainType"></a>

### GrainType


```csharp
public string? GrainType { get; set; }
```


Proteus: grain model.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L337)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Halo_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Halo"></a>

### Halo


```csharp
public double? Halo { get; set; }
```


Proteus: halo suppression, -1 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L319)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Noise_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Noise"></a>

### Noise


```csharp
public double? Noise { get; set; }
```


Proteus: noise reduction, -1 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L316)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Output_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Output"></a>

### Output


```csharp
public TopazVideoOutputOptions? Output { get; set; }
```


Output dimensions, encoding, container, frame rate, and audio transfer settings.

**Value:** [TopazVideoOutputOptions](/api/Vercel.AI.Topaz/TopazVideoOutputOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L280)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_PollIntervalMillis_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_PollIntervalMillis"></a>

### PollIntervalMillis


```csharp
public int? PollIntervalMillis { get; set; }
```


How often to poll the Topaz status endpoint, in milliseconds. Defaults to 2000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L358)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_PollTimeoutMillis_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_PollTimeoutMillis"></a>

### PollTimeoutMillis


```csharp
public int? PollTimeoutMillis { get; set; }
```


How long to wait for the job to finish before failing, in milliseconds. Defaults to 600000 (10 minutes).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L361)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Preblur_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Preblur"></a>

### Preblur


```csharp
public double? Preblur { get; set; }
```


Proteus: pre-processing blur, -1 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L322)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Prenoise_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Prenoise"></a>

### Prenoise


```csharp
public double? Prenoise { get; set; }
```


Proteus: pre-processing noise reduction, 0 to 0.1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L313)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_RecoverOriginalDetailValue_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_RecoverOriginalDetailValue"></a>

### RecoverOriginalDetailValue


```csharp
public double? RecoverOriginalDetailValue { get; set; }
```


Proteus: original detail recovery, 0 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L340)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Sharpness_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Sharpness"></a>

### Sharpness


```csharp
public double? Sharpness { get; set; }
```


Starlight: sharpening applied to the output, 1.0 to 5.0. Defaults to 5.0.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L343)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Source_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Source"></a>

### Source


```csharp
public TopazVideoSourceOptions? Source { get; set; }
```


Input video metadata and container settings.

**Value:** [TopazVideoSourceOptions](/api/Vercel.AI.Topaz/TopazVideoSourceOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L277)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_VideoBitDepth_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_VideoBitDepth"></a>

### VideoBitDepth


```csharp
public int? VideoBitDepth { get; set; }
```


Starlight: output bit depth.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L346)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_VideoCodec_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_VideoCodec"></a>

### VideoCodec


```csharp
public string? VideoCodec { get; set; }
```


Starlight: output video codec.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L349)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_VideoProfile_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_VideoProfile"></a>

### VideoProfile


```csharp
public string? VideoProfile { get; set; }
```


Starlight: output chroma subsampling profile.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L352)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_VideoType_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_VideoType"></a>

### VideoType


```csharp
public string? VideoType { get; set; }
```


Proteus: how the input frames are encoded.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L295)

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Watermark_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_Watermark"></a>

### Watermark


```csharp
public bool? Watermark { get; set; }
```


Starlight: whether to watermark the output. Defaults to `false`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L355)

## Methods

<a id="Vercel_AI_Topaz_TopazVideoModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `topaz`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L133)
