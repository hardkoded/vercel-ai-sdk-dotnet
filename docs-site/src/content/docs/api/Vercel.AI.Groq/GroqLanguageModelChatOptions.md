---
title: "GroqLanguageModelChatOptions"
description: "Groq language model options. Assign it to ProviderOptions as it is. Maps to GroqLanguageModelChatOptions and the groqLanguageModelChatOptions schema in groq-..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GroqLanguageModelChatOptions"
  hidden: true
---

<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions"></a>

Namespace: [Vercel.AI.Groq](/api/Vercel.AI.Groq/)


```csharp
public sealed class GroqLanguageModelChatOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Groq language model options. Assign it to `ProviderOptions` as it is. Maps to `GroqLanguageModelChatOptions`
and the `groqLanguageModelChatOptions` schema in `groq-chat-language-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqChatLanguageModelOptions.cs#L16)

## Properties

<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_Entries_"></a>
<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqChatLanguageModelOptions.cs#L19)

<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_ParallelToolCalls_"></a>
<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_ParallelToolCalls"></a>

### ParallelToolCalls


```csharp
public bool? ParallelToolCalls { get; set; }
```


Whether to enable parallel function calling during tool use.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqChatLanguageModelOptions.cs#L29)

<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public string? ReasoningEffort { get; set; }
```


Reasoning effort level: `none`, `default`, `low`, `medium` or `high`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqChatLanguageModelOptions.cs#L26)

<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_ReasoningFormat_"></a>
<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_ReasoningFormat"></a>

### ReasoningFormat


```csharp
public string? ReasoningFormat { get; set; }
```


`parsed`, `raw` or `hidden`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqChatLanguageModelOptions.cs#L23)

<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_ServiceTier_"></a>
<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_ServiceTier"></a>

### ServiceTier


```csharp
public string? ServiceTier { get; set; }
```


Service tier: `on_demand`, `performance`, `flex` or `auto`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqChatLanguageModelOptions.cs#L41)

<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_StrictJsonSchema_"></a>
<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_StrictJsonSchema"></a>

### StrictJsonSchema


```csharp
public bool? StrictJsonSchema { get; set; }
```


Whether to use strict JSON schema validation.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqChatLanguageModelOptions.cs#L38)

<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_StructuredOutputs_"></a>
<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_StructuredOutputs"></a>

### StructuredOutputs


```csharp
public bool? StructuredOutputs { get; set; }
```


Whether to use structured outputs.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqChatLanguageModelOptions.cs#L35)

<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_User_"></a>
<a id="Vercel_AI_Groq_GroqLanguageModelChatOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


A unique identifier representing the end user.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqChatLanguageModelOptions.cs#L32)
