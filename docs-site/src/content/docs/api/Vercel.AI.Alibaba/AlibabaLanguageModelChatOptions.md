---
title: "AlibabaLanguageModelChatOptions"
description: "Alibaba chat options, sent under providerOptions.alibaba. Assign it to ProviderOptions as it is. Maps to AlibabaLanguageModelChatOptions of alibaba-chat-lang..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaLanguageModelChatOptions"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaLanguageModelChatOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Alibaba chat options, sent under `providerOptions.alibaba`. Assign it to `ProviderOptions` as it is. Maps
to `AlibabaLanguageModelChatOptions` of `alibaba-chat-language-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L29)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_EnableThinking_"></a>
<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_EnableThinking"></a>

### EnableThinking


```csharp
public bool? EnableThinking { get; set; }
```


Enables thinking/reasoning mode for supported models. When enabled, the model generates reasoning content before
the response. Defaults to false.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L38)

<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_Entries_"></a>
<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L32)

<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_ParallelToolCalls_"></a>
<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_ParallelToolCalls"></a>

### ParallelToolCalls


```csharp
public bool? ParallelToolCalls { get; set; }
```


Whether to enable parallel function calling during tool use. Defaults to true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L62)

<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_PreserveThinking_"></a>
<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_PreserveThinking"></a>

### PreserveThinking


```csharp
public bool? PreserveThinking { get; set; }
```


Whether to preserve reasoning from previous assistant messages. When enabled, historical reasoning is sent
separately as `reasoning_content` and Alibaba receives `preserve_thinking: true`. Defaults to true for
models that support preserved thinking; set to false to opt out.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L59)

<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_PromptCacheOptions_"></a>
<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_PromptCacheOptions"></a>

### PromptCacheOptions


```csharp
public AlibabaPromptCacheOptions? PromptCacheOptions { get; set; }
```


Request-level prompt cache settings, sent as `prompt_cache_options`.

**Value:** [AlibabaPromptCacheOptions](/api/Vercel.AI.Alibaba/AlibabaPromptCacheOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L52)

<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public AlibabaReasoningEffort? ReasoningEffort { get; set; }
```


Reasoning effort level, sent as `reasoning_effort` as given. Some models reject values they do not support
(for example, `glm-5.3` accepts only low, high, and max), and some reject `reasoning_effort` together
with [ThinkingBudget](#Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_ThinkingBudget). [None](/api/Vercel.AI.Alibaba/AlibabaReasoningEffort/#Vercel_AI_Alibaba_AlibabaReasoningEffort_None) disables thinking on models that can
turn it off.

**Value:** `AlibabaReasoningEffort?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L49)

<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_ThinkingBudget_"></a>
<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_ThinkingBudget"></a>

### ThinkingBudget


```csharp
public double? ThinkingBudget { get; set; }
```


Maximum number of reasoning tokens to generate. Must be positive.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L41)

## Methods

<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `alibaba`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | [ThinkingBudget](#Vercel_AI_Alibaba_AlibabaLanguageModelChatOptions_ThinkingBudget) is not positive. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L66)
