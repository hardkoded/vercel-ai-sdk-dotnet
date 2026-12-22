---
title: "AmazonBedrockImageModelOptions"
description: "The amazonBedrock provider options of an image call. Assign it to ProviderOptions as it is. Maps to amazonBedrockImageModelOptionsSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "AmazonBedrockImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public sealed class AmazonBedrockImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `amazonBedrock` provider options of an image call. Assign it to `ProviderOptions` as it is. Maps to
`amazonBedrockImageModelOptionsSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockImageModelOptions.cs#L17)

## Properties

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_CfgScale_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_CfgScale"></a>

### CfgScale


```csharp
public double? CfgScale { get; set; }
```


How closely the image follows the prompt.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockImageModelOptions.cs#L77)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_Entries_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockImageModelOptions.cs#L45)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_MaskPrompt_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_MaskPrompt"></a>

### MaskPrompt


```csharp
public string? MaskPrompt { get; set; }
```


Text that describes the area to mask.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockImageModelOptions.cs#L86)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_NegativeText_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_NegativeText"></a>

### NegativeText


```csharp
public string? NegativeText { get; set; }
```


What the image must not show.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockImageModelOptions.cs#L74)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_OutPaintingMode_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_OutPaintingMode"></a>

### OutPaintingMode


```csharp
public string? OutPaintingMode { get; set; }
```


`DEFAULT` or `PRECISE`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockImageModelOptions.cs#L89)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_Quality_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_Quality"></a>

### Quality


```csharp
public string? Quality { get; set; }
```


`standard` or `premium`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockImageModelOptions.cs#L71)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_SimilarityStrength_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_SimilarityStrength"></a>

### SimilarityStrength


```csharp
public double? SimilarityStrength { get; set; }
```


How similar a variation is to the input images.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockImageModelOptions.cs#L92)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_Style_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_Style"></a>

### Style


```csharp
public string? Style { get; set; }
```


Visual style, such as `PHOTOREALISM` or `DESIGN_SKETCH`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockImageModelOptions.cs#L80)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_TaskType_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockImageModelOptions_TaskType"></a>

### TaskType


```csharp
public string? TaskType { get; set; }
```


`TEXT_IMAGE`, `IMAGE_VARIATION`, `INPAINTING`, `OUTPAINTING` or `BACKGROUND_REMOVAL`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockImageModelOptions.cs#L83)
