---
title: "OpenAIImageModelOptions"
description: "Provider options of the OpenAI image API, set under providerOptions.openai. Routers that also call the OpenAI image API (Azure) accept these options under th..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public class OpenAIImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of the OpenAI image API, set under `providerOptions.openai`. Routers that also call the OpenAI image
API (Azure) accept these options under their own provider options key. Maps to `OpenAIImageModelOptions` and to
`openaiImageModelGenerationOptionsShape` and `openaiImageModelEditOptionsShape` in `openai-image-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

**Derived:** [OpenAIImageModelEditOptions](/api/Vercel.AI.OpenAI/OpenAIImageModelEditOptions/), [OpenAIImageModelGenerationOptions](/api/Vercel.AI.OpenAI/OpenAIImageModelGenerationOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L34)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_Background_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_Background"></a>

### Background


```csharp
public string? Background { get; set; }
```


`transparent`, `opaque` or `auto`. `transparent` needs an output format that supports it (`png` or `webp`).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L73)

<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_Complexity_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_Complexity"></a>

### Complexity


```csharp
public string? Complexity { get; set; }
```


How much detail the model puts into the image: `low`, `medium` or `high`. The API defaults to `high`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L82)

<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L37)

<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_OutputCompression_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_OutputCompression"></a>

### OutputCompression


```csharp
public int? OutputCompression { get; set; }
```


Compression level, 0 to 100, for the `jpeg` and `webp` output formats.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L85)

<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public string? OutputFormat { get; set; }
```


`png`, `jpeg`, `webp` or `svg`. `svg` needs GPT Image 2.6 models. [OpenAIImageModelGenerationOptions](/api/Vercel.AI.OpenAI/OpenAIImageModelGenerationOptions/) also accepts `gif`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L76)

<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_Quality_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_Quality"></a>

### Quality


```csharp
public string? Quality { get; set; }
```


`standard`, `hd`, `low`, `medium`, `high`, `xhigh`, `max` or `auto`. `xhigh` and `max` need GPT Image 2.5 models.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L70)

<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_SafetyIdentifier_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_SafetyIdentifier"></a>

### SafetyIdentifier


```csharp
public string? SafetyIdentifier { get; set; }
```


A stable identifier, up to 128 characters, such as a hashed username or email address, that helps detect users who violate OpenAI's usage policies.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L91)

<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_Svg_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_Svg"></a>

### Svg


```csharp
public OpenAIImageSvgOptions? Svg { get; set; }
```


Selects the model and reasoning effort that author SVG output. Requires `outputFormat: "svg"`.

**Value:** [OpenAIImageSvgOptions](/api/Vercel.AI.OpenAI/OpenAIImageSvgOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L79)

<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_User_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


A unique identifier for your end-user, which helps OpenAI detect abuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L88)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `openai` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value the OpenAI image API does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L109)
