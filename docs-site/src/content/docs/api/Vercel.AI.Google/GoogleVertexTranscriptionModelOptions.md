---
title: "GoogleVertexTranscriptionModelOptions"
description: "Vertex Speech-to-Text (Chirp) transcription options, sent under googleVertex. Assign it to ProviderOptions as it is. Maps to GoogleVertexTranscriptionModelOp..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleVertexTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleVertexTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Vertex Speech-to-Text (Chirp) transcription options, sent under `googleVertex`. Assign it to `ProviderOptions` as it is. Maps to `GoogleVertexTranscriptionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexTranscriptionModelOptions.cs#L14)

## Properties

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_EnableAutomaticPunctuation_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_EnableAutomaticPunctuation"></a>

### EnableAutomaticPunctuation


```csharp
public bool? EnableAutomaticPunctuation { get; set; }
```


Adds punctuation. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexTranscriptionModelOptions.cs#L23)

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_EnableWordTimeOffsets_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_EnableWordTimeOffsets"></a>

### EnableWordTimeOffsets


```csharp
public bool? EnableWordTimeOffsets { get; set; }
```


Includes word-level timestamps. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexTranscriptionModelOptions.cs#L26)

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexTranscriptionModelOptions.cs#L17)

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_LanguageCodes_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_LanguageCodes"></a>

### LanguageCodes


```csharp
public IReadOnlyList<string>? LanguageCodes { get; set; }
```


BCP-47 codes to recognize, or `auto`. The default is `auto`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexTranscriptionModelOptions.cs#L20)

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_Region_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_Region"></a>

### Region


```csharp
public string? Region { get; set; }
```


The Speech-to-Text region. The default is the provider location.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexTranscriptionModelOptions.cs#L29)

## Methods

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexTranscriptionModelOptions.cs#L32)
