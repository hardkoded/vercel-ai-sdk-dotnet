---
title: "CohereLanguageModelChatOptions"
description: "Cohere chat options. Assign it to ProviderOptions as it is. Maps to CohereLanguageModelChatOptions of cohere-chat-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereLanguageModelChatOptions"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereLanguageModelChatOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Cohere chat options. Assign it to `ProviderOptions` as it is. Maps to `CohereLanguageModelChatOptions` of
`cohere-chat-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereLanguageModelChatOptions.cs#L49)

## Properties

<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_CitationMode_"></a>
<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_CitationMode"></a>

### CitationMode


```csharp
public CohereCitationMode? CitationMode { get; set; }
```


The citation mode.

**Value:** `CohereCitationMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereLanguageModelChatOptions.cs#L58)

<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_Entries_"></a>
<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereLanguageModelChatOptions.cs#L52)

<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_Logprobs_"></a>
<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_Logprobs"></a>

### Logprobs


```csharp
public bool? Logprobs { get; set; }
```


Whether the response includes token log probabilities.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereLanguageModelChatOptions.cs#L64)

<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_Priority_"></a>
<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_Priority"></a>

### Priority


```csharp
public int? Priority { get; set; }
```


Request priority. Lower values are handled first.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereLanguageModelChatOptions.cs#L67)

<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_SafetyMode_"></a>
<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_SafetyMode"></a>

### SafetyMode


```csharp
public CohereSafetyMode? SafetyMode { get; set; }
```


Safety instruction that is inserted into the prompt.

**Value:** `CohereSafetyMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereLanguageModelChatOptions.cs#L55)

<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_StrictTools_"></a>
<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_StrictTools"></a>

### StrictTools


```csharp
public bool? StrictTools { get; set; }
```


Whether tool calls follow their schemas strictly.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereLanguageModelChatOptions.cs#L61)

## Methods

<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Cohere_CohereLanguageModelChatOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `cohere`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value Cohere does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereLanguageModelChatOptions.cs#L71)
