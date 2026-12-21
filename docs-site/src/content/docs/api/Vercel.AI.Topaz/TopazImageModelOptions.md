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
public sealed class TopazImageModelOptions
```


Provider options for Topaz generative image models (Wonder 3.5). The documented request schema fields are sent in
snake_case (`output_width`, `output_format`, ...); model-specific settings are sent in camelCase, matching
the Topaz model reference.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L15)

## Properties

<a id="Vercel_AI_Topaz_TopazImageModelOptions_CropToFill_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_CropToFill"></a>

### CropToFill


```csharp
public bool? CropToFill { get; set; }
```


Whether to crop the output to fill the requested dimensions. Defaults to `false`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L51)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_EnhancementStrength_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_EnhancementStrength"></a>

### EnhancementStrength


```csharp
public string? EnhancementStrength { get; set; }
```


How aggressively the model enhances the image. Defaults to `high`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L18)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_Grain_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_Grain"></a>

### Grain


```csharp
public bool? Grain { get; set; }
```


Whether to add grain to the output. Defaults to `false`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L21)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainDensity_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainDensity"></a>

### GrainDensity


```csharp
public double? GrainDensity { get; set; }
```


Grain intensity, 0.0 to 1.0. Defaults to 0.5.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L24)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainModel_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainModel"></a>

### GrainModel


```csharp
public string? GrainModel { get; set; }
```


Grain model. Defaults to `silver`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L27)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainSize_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainSize"></a>

### GrainSize


```csharp
public double? GrainSize { get; set; }
```


Grain particle size, 1 to 5. Defaults to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L30)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainStrength_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_GrainStrength"></a>

### GrainStrength


```csharp
public double? GrainStrength { get; set; }
```


Grain effect strength, 0.0 to 1.0. Defaults to 0.5.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L33)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_InputHeight_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_InputHeight"></a>

### InputHeight


```csharp
public int? InputHeight { get; set; }
```


Height of the input image in pixels. Topaz infers this from the upload when omitted.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L39)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_InputWidth_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_InputWidth"></a>

### InputWidth


```csharp
public int? InputWidth { get; set; }
```


Width of the input image in pixels. Topaz infers this from the upload when omitted.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L36)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public string? OutputFormat { get; set; }
```


Output image format. Defaults to the Topaz API default.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L48)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputHeight_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputHeight"></a>

### OutputHeight


```csharp
public int? OutputHeight { get; set; }
```


Height of the output image in pixels, 1 to 32000. Takes precedence over the height derived from the `size` call option.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L45)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputWidth_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_OutputWidth"></a>

### OutputWidth


```csharp
public int? OutputWidth { get; set; }
```


Width of the output image in pixels, 1 to 32000. Takes precedence over the width derived from the `size` call option.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L42)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_PollIntervalMillis_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_PollIntervalMillis"></a>

### PollIntervalMillis


```csharp
public int? PollIntervalMillis { get; set; }
```


How often to poll the Topaz status endpoint, in milliseconds. Defaults to 2000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L57)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_PollTimeoutMillis_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_PollTimeoutMillis"></a>

### PollTimeoutMillis


```csharp
public int? PollTimeoutMillis { get; set; }
```


How long to wait for the job to finish before failing, in milliseconds. Defaults to 600000 (10 minutes).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L60)

<a id="Vercel_AI_Topaz_TopazImageModelOptions_WebhookUrl_"></a>
<a id="Vercel_AI_Topaz_TopazImageModelOptions_WebhookUrl"></a>

### WebhookUrl


```csharp
public string? WebhookUrl { get; set; }
```


URL to receive job-status webhooks.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelOptions.cs#L54)
