---
title: "OpenAICompatibleImageModelOptions"
description: "OpenAI-compatible image options, sent under the camel-case provider name. Assign it to ProviderOptions as it is. Maps to OpenAICompatibleImageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAICompatibleImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions"></a>

Namespace: [Vercel.AI.OpenAICompatible](/api/Vercel.AI.OpenAICompatible/)


```csharp
public sealed class OpenAICompatibleImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


OpenAI-compatible image options, sent under the camel-case provider name. Assign it to `ProviderOptions` as it is. Maps to `OpenAICompatibleImageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleImageModelOptions.cs#L15)

## Constructors

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions__ctor_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions__ctor_System_String_"></a>

### OpenAICompatibleImageModelOptions(string)


```csharp
public OpenAICompatibleImageModelOptions(string providerName)
```


Creates the options of the provider named `providerName`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleImageModelOptions.cs#L20)

## Properties

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public Dictionary<string, JsonElement> AdditionalProperties { get; }
```


Other options, passed to the API as they are.

**Value:** [Dictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleImageModelOptions.cs#L44)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_Background_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_Background"></a>

### Background


```csharp
public string? Background { get; set; }
```


Background behavior of the image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleImageModelOptions.cs#L41)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_Entries_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleImageModelOptions.cs#L26)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_OutputCompression_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_OutputCompression"></a>

### OutputCompression


```csharp
public int? OutputCompression { get; set; }
```


Compression level for JPEG and WebP, from 0 to 100. Sent as `output_compression`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleImageModelOptions.cs#L38)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public string? OutputFormat { get; set; }
```


File format of the image. Sent as `output_format`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleImageModelOptions.cs#L35)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_Quality_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_Quality"></a>

### Quality


```csharp
public string? Quality { get; set; }
```


Quality of the generated image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleImageModelOptions.cs#L32)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_Size_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_Size"></a>

### Size


```csharp
public string? Size { get; set; }
```


Dimensions of the generated image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleImageModelOptions.cs#L29)

## Methods

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleImageModelOptions.cs#L48)
