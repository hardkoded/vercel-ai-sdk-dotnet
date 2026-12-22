---
title: "TopazImageModelOptions"
description: "Provider options for Topaz generative image models (Wonder 3.5). The documented request schema fields are sent in snakecase (outputwidth, outputformat, ...);..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TopazImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Topaz_TopazImageModelOptions"></a>

Namespace: [Vercel.AI.Topaz](/api/Vercel.AI.Topaz/)


```csharp
public sealed class TopazImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options for Topaz generative image models (Wonder 3.5). The documented request schema fields are sent in
snake_case (`output_width`, `output_format`, ...); model-specific settings are sent in camelCase, matching
the Topaz model reference. Assign it to `ProviderOptions` as it is.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L17)

## Properties

<a id="Vercel_AI_Topaz_TopazImageModelOptions_CropToFill_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_CropToFill"></a>

### CropToFill


```csharp
public bool? CropToFill { get; set; }
```


Whether to crop the output to fill the requested dimensions. Defaults to `false`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L138)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_EnhancementStrength_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_EnhancementStrength"></a>

### EnhancementStrength


```csharp
public string? EnhancementStrength { get; set; }
```


How aggressively the model enhances the image. Defaults to `high`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L105)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_Entries_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L20)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_Grain_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_Grain"></a>

### Grain


```csharp
public bool? Grain { get; set; }
```


Whether to add grain to the output. Defaults to `false`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L108)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainDensity_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainDensity"></a>

### GrainDensity


```csharp
public double? GrainDensity { get; set; }
```


Grain intensity, 0.0 to 1.0. Defaults to 0.5.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L111)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainModel_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainModel"></a>

### GrainModel


```csharp
public string? GrainModel { get; set; }
```


Grain model. Defaults to `silver`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L114)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainSize_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainSize"></a>

### GrainSize


```csharp
public double? GrainSize { get; set; }
```


Grain particle size, 1 to 5. Defaults to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L117)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainStrength_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainStrength"></a>

### GrainStrength


```csharp
public double? GrainStrength { get; set; }
```


Grain effect strength, 0.0 to 1.0. Defaults to 0.5.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L120)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_InputHeight_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_InputHeight"></a>

### InputHeight


```csharp
public int? InputHeight { get; set; }
```


Height of the input image in pixels. Topaz infers this from the upload when omitted.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L126)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_InputWidth_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_InputWidth"></a>

### InputWidth


```csharp
public int? InputWidth { get; set; }
```


Width of the input image in pixels. Topaz infers this from the upload when omitted.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L123)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public string? OutputFormat { get; set; }
```


Output image format. Defaults to the Topaz API default.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L135)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputHeight_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputHeight"></a>

### OutputHeight


```csharp
public int? OutputHeight { get; set; }
```


Height of the output image in pixels, 1 to 32000. Takes precedence over the height derived from the `size` call option.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L132)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputWidth_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputWidth"></a>

### OutputWidth


```csharp
public int? OutputWidth { get; set; }
```


Width of the output image in pixels, 1 to 32000. Takes precedence over the width derived from the `size` call option.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L129)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_PollIntervalMillis_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_PollIntervalMillis"></a>

### PollIntervalMillis


```csharp
public int? PollIntervalMillis { get; set; }
```


How often to poll the Topaz status endpoint, in milliseconds. Defaults to 2000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L144)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_PollTimeoutMillis_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_PollTimeoutMillis"></a>

### PollTimeoutMillis


```csharp
public int? PollTimeoutMillis { get; set; }
```


How long to wait for the job to finish before failing, in milliseconds. Defaults to 600000 (10 minutes).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L147)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_WebhookUrl_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_WebhookUrl"></a>

### WebhookUrl


```csharp
public string? WebhookUrl { get; set; }
```


URL to receive job-status webhooks.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L141)

## Methods

<a id="Vercel_AI_Topaz_TopazImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `topaz`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L23)
