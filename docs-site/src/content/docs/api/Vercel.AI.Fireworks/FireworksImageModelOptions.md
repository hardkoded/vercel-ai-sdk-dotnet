---
title: "FireworksImageModelOptions"
description: "Fireworks image options. Assign it to ProviderOptions as it is. Maps to FireworksImageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "FireworksImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions"></a>

Namespace: [Vercel.AI.Fireworks](/api/Vercel.AI.Fireworks/)


```csharp
public sealed class FireworksImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Fireworks image options. Assign it to `ProviderOptions` as it is. Maps to `FireworksImageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L24)

## Properties

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Options this class does not model, sent as they are. A typed property wins over the same key.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L57)

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_CfgScale_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_CfgScale"></a>

### CfgScale


```csharp
public double? CfgScale { get; set; }
```


Guidance scale of legacy `image_generation` models.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L51)

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_Entries_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L27)

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_GuidanceScale_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_GuidanceScale"></a>

### GuidanceScale


```csharp
public double? GuidanceScale { get; set; }
```


Classifier-free guidance scale.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L30)

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_NumInferenceSteps_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_NumInferenceSteps"></a>

### NumInferenceSteps


```csharp
public int? NumInferenceSteps { get; set; }
```


Number of denoising steps.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L33)

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public FireworksImageOutputFormat? OutputFormat { get; set; }
```


Output image format.

**Value:** `FireworksImageOutputFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L36)

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_PromptUpsampling_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_PromptUpsampling"></a>

### PromptUpsampling


```csharp
public bool? PromptUpsampling { get; set; }
```


Lets Fireworks rewrite the prompt.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L45)

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_SafetyTolerance_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_SafetyTolerance"></a>

### SafetyTolerance


```csharp
public int? SafetyTolerance { get; set; }
```


Moderation tolerance, 0 to 6.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L48)

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_Steps_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_Steps"></a>

### Steps


```csharp
public int? Steps { get; set; }
```


Number of steps of legacy `image_generation` models.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L54)

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_WebhookSecret_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_WebhookSecret"></a>

### WebhookSecret


```csharp
public string? WebhookSecret { get; set; }
```


Secret that verifies the webhook signature.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L42)

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_WebhookUrl_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_WebhookUrl"></a>

### WebhookUrl


```csharp
public string? WebhookUrl { get; set; }
```


Webhook URL of an async Kontext request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L39)

## Methods

<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `fireworks`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksImageModelOptions.cs#L60)
