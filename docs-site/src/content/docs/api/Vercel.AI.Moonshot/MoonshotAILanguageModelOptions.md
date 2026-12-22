---
title: "MoonshotAILanguageModelOptions"
description: "Moonshot AI language model options. Assign it to ProviderOptions as it is. Maps to MoonshotAILanguageModelOptions and the moonshotaiLanguageModelOptions sche..."
editUrl: false
prev: false
next: false
sidebar:
  label: "MoonshotAILanguageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions"></a>

Namespace: [Vercel.AI.Moonshot](/api/Vercel.AI.Moonshot/)


```csharp
public sealed class MoonshotAILanguageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Moonshot AI language model options. Assign it to `ProviderOptions` as it is. Maps to
`MoonshotAILanguageModelOptions` and the `moonshotaiLanguageModelOptions` schema in
`moonshotai-chat-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L207)

## Properties

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_Entries_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L210)

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_Logprobs_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_Logprobs"></a>

### Logprobs


```csharp
public bool? Logprobs { get; set; }
```


Whether to return log probabilities for generated tokens.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L217)

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_Prediction_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_Prediction"></a>

### Prediction


```csharp
public MoonshotAIPredictionOptions? Prediction { get; set; }
```


Static predicted content.

**Value:** [MoonshotAIPredictionOptions](/api/Vercel.AI.Moonshot/MoonshotAIPredictionOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L226)

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_PromptCacheKey_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_PromptCacheKey"></a>

### PromptCacheKey


```csharp
public string? PromptCacheKey { get; set; }
```


Key used to cache responses for similar requests.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L235)

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_PromptCacheOptions_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_PromptCacheOptions"></a>

### PromptCacheOptions


```csharp
public MoonshotAIPromptCacheOptions? PromptCacheOptions { get; set; }
```


Context caching options for Kimi K3 models.

**Value:** [MoonshotAIPromptCacheOptions](/api/Vercel.AI.Moonshot/MoonshotAIPromptCacheOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L238)

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public MoonshotAIReasoningEffort? ReasoningEffort { get; set; }
```


Reasoning effort for Kimi K3.

**Value:** `MoonshotAIReasoningEffort?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L223)

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_ReasoningHistory_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_ReasoningHistory"></a>

### ReasoningHistory


```csharp
public MoonshotAIReasoningHistory? ReasoningHistory { get; set; }
```


Preserved reasoning behavior.

**Value:** `MoonshotAIReasoningHistory?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L232)

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_SafetyIdentifier_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_SafetyIdentifier"></a>

### SafetyIdentifier


```csharp
public string? SafetyIdentifier { get; set; }
```


A stable identifier used to detect users violating usage policies.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L241)

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_StrictJsonSchema_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_StrictJsonSchema"></a>

### StrictJsonSchema


```csharp
public bool? StrictJsonSchema { get; set; }
```


Whether to use strict JSON schema validation for structured outputs.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L214)

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_Thinking_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_Thinking"></a>

### Thinking


```csharp
public MoonshotAIThinkingOptions? Thinking { get; set; }
```


Thinking configuration for Kimi K2.x models.

**Value:** [MoonshotAIThinkingOptions](/api/Vercel.AI.Moonshot/MoonshotAIThinkingOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L229)

<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_TopLogprobs_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAILanguageModelOptions_TopLogprobs"></a>

### TopLogprobs


```csharp
public int? TopLogprobs { get; set; }
```


Number of most likely tokens to return at each position, 0 to 20.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L220)
