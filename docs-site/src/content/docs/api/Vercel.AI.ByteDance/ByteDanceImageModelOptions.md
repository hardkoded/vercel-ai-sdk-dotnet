---
title: "ByteDanceImageModelOptions"
description: "ByteDance image options. Assign it to ProviderOptions as it is. Maps to ByteDanceImageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "ByteDanceImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions"></a>

Namespace: [Vercel.AI.ByteDance](/api/Vercel.AI.ByteDance/)


```csharp
public sealed class ByteDanceImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


ByteDance image options. Assign it to `ProviderOptions` as it is. Maps to `ByteDanceImageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceImageModelOptions.cs#L44)

## Properties

<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Options this class does not model, sent as they are. A typed property wins over the same key.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceImageModelOptions.cs#L68)

<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_Entries_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceImageModelOptions.cs#L47)

<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_MaxImages_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_MaxImages"></a>

### MaxImages


```csharp
public int? MaxImages { get; set; }
```


Maximum number of images of a sequential generation.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceImageModelOptions.cs#L62)

<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_OptimizePromptMode_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_OptimizePromptMode"></a>

### OptimizePromptMode


```csharp
public ByteDanceOptimizePromptMode? OptimizePromptMode { get; set; }
```


Prompt optimization mode.

**Value:** `ByteDanceOptimizePromptMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceImageModelOptions.cs#L65)

<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public ByteDanceImageOutputFormat? OutputFormat { get; set; }
```


Format of the generated image file.

**Value:** `ByteDanceImageOutputFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceImageModelOptions.cs#L53)

<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_SequentialImageGeneration_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_SequentialImageGeneration"></a>

### SequentialImageGeneration


```csharp
public ByteDanceSequentialImageGeneration? SequentialImageGeneration { get; set; }
```


Generates a batch of related images.

**Value:** `ByteDanceSequentialImageGeneration?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceImageModelOptions.cs#L59)

<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_Size_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_Size"></a>

### Size


```csharp
public string? Size { get; set; }
```


A resolution level such as `2K`. It overrides the top-level size.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceImageModelOptions.cs#L56)

<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_Watermark_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_Watermark"></a>

### Watermark


```csharp
public bool? Watermark { get; set; }
```


Adds an "AI generated" watermark.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceImageModelOptions.cs#L50)

## Methods

<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `bytedance`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceImageModelOptions.cs#L71)
