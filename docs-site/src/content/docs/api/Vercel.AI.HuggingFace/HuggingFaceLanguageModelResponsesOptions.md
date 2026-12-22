---
title: "HuggingFaceLanguageModelResponsesOptions"
description: "Hugging Face Responses options. Assign it to ProviderOptions as it is. Maps to HuggingFaceLanguageModelResponsesOptions of huggingface-responses-language-mod..."
editUrl: false
prev: false
next: false
sidebar:
  label: "HuggingFaceLanguageModelResponsesOptions"
  hidden: true
---

<a id="Vercel_AI_HuggingFace_HuggingFaceLanguageModelResponsesOptions"></a>

Namespace: [Vercel.AI.HuggingFace](/api/Vercel.AI.HuggingFace/)


```csharp
public sealed class HuggingFaceLanguageModelResponsesOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Hugging Face Responses options. Assign it to `ProviderOptions` as it is. Maps to
`HuggingFaceLanguageModelResponsesOptions` of `huggingface-responses-language-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HuggingFace/HuggingFaceLanguageModelResponsesOptions.cs#L15)

## Properties

<a id="Vercel_AI_HuggingFace_HuggingFaceLanguageModelResponsesOptions_Entries_"></a>
<a id="Vercel_AI_HuggingFace_HuggingFaceLanguageModelResponsesOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HuggingFace/HuggingFaceLanguageModelResponsesOptions.cs#L18)

<a id="Vercel_AI_HuggingFace_HuggingFaceLanguageModelResponsesOptions_Instructions_"></a>
<a id="Vercel_AI_HuggingFace_HuggingFaceLanguageModelResponsesOptions_Instructions"></a>

### Instructions


```csharp
public string? Instructions { get; set; }
```


System instructions of the request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HuggingFace/HuggingFaceLanguageModelResponsesOptions.cs#L25)

<a id="Vercel_AI_HuggingFace_HuggingFaceLanguageModelResponsesOptions_Metadata_"></a>
<a id="Vercel_AI_HuggingFace_HuggingFaceLanguageModelResponsesOptions_Metadata"></a>

### Metadata


```csharp
public IReadOnlyDictionary<string, string>? Metadata { get; set; }
```


Metadata stored with the response.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HuggingFace/HuggingFaceLanguageModelResponsesOptions.cs#L22)

<a id="Vercel_AI_HuggingFace_HuggingFaceLanguageModelResponsesOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_HuggingFace_HuggingFaceLanguageModelResponsesOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public string? ReasoningEffort { get; set; }
```


Reasoning effort passed to the model.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HuggingFace/HuggingFaceLanguageModelResponsesOptions.cs#L31)

<a id="Vercel_AI_HuggingFace_HuggingFaceLanguageModelResponsesOptions_StrictJsonSchema_"></a>
<a id="Vercel_AI_HuggingFace_HuggingFaceLanguageModelResponsesOptions_StrictJsonSchema"></a>

### StrictJsonSchema


```csharp
public bool? StrictJsonSchema { get; set; }
```


Whether to use strict JSON schema validation.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HuggingFace/HuggingFaceLanguageModelResponsesOptions.cs#L28)
