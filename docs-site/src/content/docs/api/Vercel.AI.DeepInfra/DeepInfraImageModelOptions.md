---
title: "DeepInfraImageModelOptions"
description: "DeepInfra image options. Assign it to ProviderOptions as it is. Maps to DeepInfraImageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepInfraImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions"></a>

Namespace: [Vercel.AI.DeepInfra](/api/Vercel.AI.DeepInfra/)


```csharp
public sealed class DeepInfraImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


DeepInfra image options. Assign it to `ProviderOptions` as it is. Maps to `DeepInfraImageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L23)

## Properties

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Options this class does not model, sent as they are. A typed property wins over the same key.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L53)

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_Entries_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L26)

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_Guidance_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_Guidance"></a>

### Guidance


```csharp
public double? Guidance { get; set; }
```


Guidance of the model.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L38)

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_GuidanceScale_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_GuidanceScale"></a>

### GuidanceScale


```csharp
public double? GuidanceScale { get; set; }
```


Classifier-free guidance scale.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L35)

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_NegativePrompt_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_NegativePrompt"></a>

### NegativePrompt


```csharp
public string? NegativePrompt { get; set; }
```


What to avoid in the image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L29)

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_NumInferenceSteps_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_NumInferenceSteps"></a>

### NumInferenceSteps


```csharp
public double? NumInferenceSteps { get; set; }
```


Number of denoising steps.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L32)

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_Quality_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_Quality"></a>

### Quality


```csharp
public string? Quality { get; set; }
```


Quality of the image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L44)

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_ResponseFormat_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_ResponseFormat"></a>

### ResponseFormat


```csharp
public DeepInfraImageResponseFormat? ResponseFormat { get; set; }
```


Response format.

**Value:** `DeepInfraImageResponseFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L41)

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_Style_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_Style"></a>

### Style


```csharp
public string? Style { get; set; }
```


Style of the image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L47)

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_User_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


End-user identifier.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L50)

## Methods

<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `deepinfra`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraImageModelOptions.cs#L103)
