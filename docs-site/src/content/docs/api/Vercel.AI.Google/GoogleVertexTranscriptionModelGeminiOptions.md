---
title: "GoogleVertexTranscriptionModelGeminiOptions"
description: "Options of Gemini transcription models on Vertex, sent under googleVertex. Assign it to ProviderOptions as it is. Maps to GoogleVertexTranscriptionModelGemin..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleVertexTranscriptionModelGeminiOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleVertexTranscriptionModelGeminiOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Options of Gemini transcription models on Vertex, sent under `googleVertex`. Assign it to `ProviderOptions` as it is. Maps to `GoogleVertexTranscriptionModelGeminiOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTranscriptionModelOptions.cs#L126)

## Properties

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_CustomVocabulary_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_CustomVocabulary"></a>

### CustomVocabulary


```csharp
public IReadOnlyList<string>? CustomVocabulary { get; set; }
```


Phrases that bias recognition toward specific terms.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTranscriptionModelOptions.cs#L135)

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_Diarization_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_Diarization"></a>

### Diarization


```csharp
public bool? Diarization { get; set; }
```


Enables speaker diarization.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTranscriptionModelOptions.cs#L141)

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTranscriptionModelOptions.cs#L129)

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_LanguageCodes_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_LanguageCodes"></a>

### LanguageCodes


```csharp
public IReadOnlyList<string>? LanguageCodes { get; set; }
```


BCP-47 hints about the languages in the audio. Detected when omitted.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTranscriptionModelOptions.cs#L132)

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_Mode_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_Mode"></a>

### Mode


```csharp
public GoogleTranscriptionMode? Mode { get; set; }
```


Output formatting. The default is [Verbatim](/api/Vercel.AI.Google/GoogleTranscriptionMode/#Vercel_AI_Google_GoogleTranscriptionMode_Verbatim).

**Value:** `GoogleTranscriptionMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTranscriptionModelOptions.cs#L144)

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_Streaming_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_Streaming"></a>

### Streaming


```csharp
public GoogleTranscriptionStreamingOptions? Streaming { get; set; }
```


Options of live transcription models.

**Value:** [GoogleTranscriptionStreamingOptions](/api/Vercel.AI.Google/GoogleTranscriptionStreamingOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTranscriptionModelOptions.cs#L147)

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_WordTimestamp_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_WordTimestamp"></a>

### WordTimestamp


```csharp
public bool? WordTimestamp { get; set; }
```


Enables word-level timestamps.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTranscriptionModelOptions.cs#L138)

## Methods

<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleVertexTranscriptionModelGeminiOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTranscriptionModelOptions.cs#L150)
