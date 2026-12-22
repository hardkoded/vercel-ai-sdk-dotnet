---
title: "BlackForestLabsImageModelOptions"
description: "The blackForestLabs provider options of an image call. Assign it to ProviderOptions as it is. The model validates the values, because the accepted ranges dif..."
editUrl: false
prev: false
next: false
sidebar:
  label: "BlackForestLabsImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions"></a>

Namespace: [Vercel.AI.BlackForestLabs](/api/Vercel.AI.BlackForestLabs/)


```csharp
public sealed class BlackForestLabsImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `blackForestLabs` provider options of an image call. Assign it to `ProviderOptions` as it is. The model
validates the values, because the accepted ranges differ per model.
Maps to `BlackForestLabsImageModelOptions` of `black-forest-labs-image-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L98)

## Properties

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Entries_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L122)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Grounding_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Grounding"></a>

### Grounding


```csharp
public bool? Grounding { get; set; }
```


Grounds the generation in web search.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L128)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Guidance_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Guidance"></a>

### Guidance


```csharp
public double? Guidance { get; set; }
```


Guidance scale, at least 0.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L186)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Height_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Height"></a>

### Height


```csharp
public int? Height { get; set; }
```


Output height in pixels. The range depends on the model.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L192)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_ImagePrompt_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_ImagePrompt"></a>

### ImagePrompt


```csharp
public string? ImagePrompt { get; set; }
```


Base64 image used as a visual prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L137)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_ImagePromptStrength_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_ImagePromptStrength"></a>

### ImagePromptStrength


```csharp
public double? ImagePromptStrength { get; set; }
```


Strength of the image prompt, from 0 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L140)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage"></a>

### InputImage


```csharp
[Obsolete("Use the images of the prompt instead.")]
public string? InputImage { get; set; }
```


Reference image 1: a URL or base64 data. Deprecated: use the images of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L143)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage10_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage10"></a>

### InputImage10


```csharp
[Obsolete("Use the images of the prompt instead.")]
public string? InputImage10 { get; set; }
```


Reference image 10: a URL or base64 data. Deprecated: use the images of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L179)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage2_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage2"></a>

### InputImage2


```csharp
[Obsolete("Use the images of the prompt instead.")]
public string? InputImage2 { get; set; }
```


Reference image 2: a URL or base64 data. Deprecated: use the images of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L147)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage3_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage3"></a>

### InputImage3


```csharp
[Obsolete("Use the images of the prompt instead.")]
public string? InputImage3 { get; set; }
```


Reference image 3: a URL or base64 data. Deprecated: use the images of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L151)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage4_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage4"></a>

### InputImage4


```csharp
[Obsolete("Use the images of the prompt instead.")]
public string? InputImage4 { get; set; }
```


Reference image 4: a URL or base64 data. Deprecated: use the images of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L155)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage5_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage5"></a>

### InputImage5


```csharp
[Obsolete("Use the images of the prompt instead.")]
public string? InputImage5 { get; set; }
```


Reference image 5: a URL or base64 data. Deprecated: use the images of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L159)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage6_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage6"></a>

### InputImage6


```csharp
[Obsolete("Use the images of the prompt instead.")]
public string? InputImage6 { get; set; }
```


Reference image 6: a URL or base64 data. Deprecated: use the images of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L163)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage7_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage7"></a>

### InputImage7


```csharp
[Obsolete("Use the images of the prompt instead.")]
public string? InputImage7 { get; set; }
```


Reference image 7: a URL or base64 data. Deprecated: use the images of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L167)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage8_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage8"></a>

### InputImage8


```csharp
[Obsolete("Use the images of the prompt instead.")]
public string? InputImage8 { get; set; }
```


Reference image 8: a URL or base64 data. Deprecated: use the images of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L171)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage9_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_InputImage9"></a>

### InputImage9


```csharp
[Obsolete("Use the images of the prompt instead.")]
public string? InputImage9 { get; set; }
```


Reference image 9: a URL or base64 data. Deprecated: use the images of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L175)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Mode_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Mode"></a>

### Mode


```csharp
public BlackForestLabsImageMode? Mode { get; set; }
```


Speed and quality trade-off.

**Value:** `BlackForestLabsImageMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L134)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public BlackForestLabsImageOutputFormat? OutputFormat { get; set; }
```


Format of the output image.

**Value:** `BlackForestLabsImageOutputFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L195)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_PollIntervalMillis_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_PollIntervalMillis"></a>

### PollIntervalMillis


```csharp
public int? PollIntervalMillis { get; set; }
```


Milliseconds between two polls of the result.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L213)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_PollTimeoutMillis_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_PollTimeoutMillis"></a>

### PollTimeoutMillis


```csharp
public int? PollTimeoutMillis { get; set; }
```


Milliseconds to wait for the result.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L216)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_PromptUpsampling_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_PromptUpsampling"></a>

### PromptUpsampling


```csharp
public bool? PromptUpsampling { get; set; }
```


Lets the model rewrite the prompt.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L198)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Raw_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Raw"></a>

### Raw


```csharp
public bool? Raw { get; set; }
```


Less processed, more natural-looking output.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L201)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Resolution_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Resolution"></a>

### Resolution


```csharp
public BlackForestLabsImageResolution? Resolution { get; set; }
```


Output resolution. The values a call accepts depend on the model.

**Value:** `BlackForestLabsImageResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L125)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_SafetyTolerance_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_SafetyTolerance"></a>

### SafetyTolerance


```csharp
public int? SafetyTolerance { get; set; }
```


Moderation strictness from 0 (strictest). The maximum depends on the model.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L204)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Steps_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Steps"></a>

### Steps


```csharp
public int? Steps { get; set; }
```


Number of inference steps.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L183)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Version_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Version"></a>

### Version


```csharp
public BlackForestLabsImageVersion? Version { get; set; }
```


The model version to pin.

**Value:** `BlackForestLabsImageVersion?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L131)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_WebhookSecret_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_WebhookSecret"></a>

### WebhookSecret


```csharp
public string? WebhookSecret { get; set; }
```


Secret sent with the webhook.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L207)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_WebhookUrl_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_WebhookUrl"></a>

### WebhookUrl


```csharp
public string? WebhookUrl { get; set; }
```


URL called when the generation ends.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L210)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Width_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_Width"></a>

### Width


```csharp
public int? Width { get; set; }
```


Output width in pixels. The range depends on the model.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L189)

## Methods

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the `blackForestLabs` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsImageModelOptions.cs#L219)
