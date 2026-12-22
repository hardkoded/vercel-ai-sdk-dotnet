---
title: "OpenAICompatibleLanguageModelChatOptions"
description: "OpenAI-compatible chat options, sent under openaiCompatible. Assign it to ProviderOptions as it is. Maps to OpenAICompatibleLanguageModelChatOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAICompatibleLanguageModelChatOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions"></a>

Namespace: [Vercel.AI.OpenAICompatible](/api/Vercel.AI.OpenAICompatible/)


```csharp
public sealed class OpenAICompatibleLanguageModelChatOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


OpenAI-compatible chat options, sent under `openaiCompatible`. Assign it to `ProviderOptions` as it is. Maps to `OpenAICompatibleLanguageModelChatOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelChatOptions.cs#L14)

## Properties

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_Entries_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelChatOptions.cs#L17)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public string? ReasoningEffort { get; set; }
```


Reasoning effort of reasoning models.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelChatOptions.cs#L23)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_SendNullReasoningEffort_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_SendNullReasoningEffort"></a>

### SendNullReasoningEffort


```csharp
public bool SendNullReasoningEffort { get; set; }
```


Sends `reasoningEffort: null`, which some providers treat differently from an omitted field.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelChatOptions.cs#L26)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_StrictJsonSchema_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_StrictJsonSchema"></a>

### StrictJsonSchema


```csharp
public bool? StrictJsonSchema { get; set; }
```


Whether to use strict JSON schema validation. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelChatOptions.cs#L32)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_TextVerbosity_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_TextVerbosity"></a>

### TextVerbosity


```csharp
public string? TextVerbosity { get; set; }
```


The verbosity of the generated text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelChatOptions.cs#L29)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_User_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


An identifier of your end user, which helps the provider to detect abuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelChatOptions.cs#L20)

## Methods

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelChatOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelChatOptions.cs#L35)
