---
title: "OpenAILanguageModelCompletionOptions"
description: "OpenAI completion options. Assign it to ProviderOptions as it is. Maps to OpenAILanguageModelCompletionOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAILanguageModelCompletionOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAILanguageModelCompletionOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


OpenAI completion options. Assign it to `ProviderOptions` as it is. Maps to `OpenAILanguageModelCompletionOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Completion/OpenAILanguageModelCompletionOptions.cs#L14)

## Properties

<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_Echo_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_Echo"></a>

### Echo


```csharp
public bool? Echo { get; set; }
```


Echoes back the prompt in addition to the completion.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Completion/OpenAILanguageModelCompletionOptions.cs#L20)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Completion/OpenAILanguageModelCompletionOptions.cs#L17)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_LogitBias_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_LogitBias"></a>

### LogitBias


```csharp
public IReadOnlyDictionary<string, double>? LogitBias { get; set; }
```


Bias from -100 to 100 by token id.

**Value:** [IReadOnlyDictionary&lt;string, double&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Completion/OpenAILanguageModelCompletionOptions.cs#L23)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_Logprobs_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_Logprobs"></a>

### Logprobs


```csharp
public bool? Logprobs { get; set; }
```


Returns the log probabilities of the tokens. Use [TopLogprobs](#Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_TopLogprobs) for the top n tokens.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Completion/OpenAILanguageModelCompletionOptions.cs#L32)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_Suffix_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_Suffix"></a>

### Suffix


```csharp
public string? Suffix { get; set; }
```


The text that comes after the completion.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Completion/OpenAILanguageModelCompletionOptions.cs#L26)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_TopLogprobs_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_TopLogprobs"></a>

### TopLogprobs


```csharp
public int? TopLogprobs { get; set; }
```


Returns the log probabilities of the top n tokens. It takes precedence over [Logprobs](#Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_Logprobs).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Completion/OpenAILanguageModelCompletionOptions.cs#L35)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_User_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


An identifier of your end user, which helps the provider to detect abuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Completion/OpenAILanguageModelCompletionOptions.cs#L29)

## Methods

<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelCompletionOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Completion/OpenAILanguageModelCompletionOptions.cs#L38)
