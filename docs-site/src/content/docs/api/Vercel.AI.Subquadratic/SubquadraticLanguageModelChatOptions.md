---
title: "SubquadraticLanguageModelChatOptions"
description: "The subquadratic provider options of a chat call: the OpenAI-compatible chat options. Other keys under providerOptions.subquadratic are forwarded to the requ..."
editUrl: false
prev: false
next: false
sidebar:
  label: "SubquadraticLanguageModelChatOptions"
  hidden: true
---

<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions"></a>

Namespace: [Vercel.AI.Subquadratic](/api/Vercel.AI.Subquadratic/)


```csharp
public sealed class SubquadraticLanguageModelChatOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `subquadratic` provider options of a chat call: the OpenAI-compatible chat options. Other keys under
`providerOptions.subquadratic` are forwarded to the request body unchanged. Maps to
`SubquadraticLanguageModelChatOptions` (an alias of `OpenAICompatibleLanguageModelChatOptions`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L26)

## Properties

<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_Entries_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L29)

<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public string? ReasoningEffort { get; set; }
```


Reasoning effort sent as `reasoning_effort`, unchanged. SubQ accepts `low`, `high` and `max`;
`minimal`, `medium` and `xhigh` run as `low`, `high` and `max`. Reasoning cannot be
disabled, so `none` and null are rejected. Defaults to `medium` upstream.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L39)

<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_StrictJsonSchema_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_StrictJsonSchema"></a>

### StrictJsonSchema


```csharp
public bool? StrictJsonSchema { get; set; }
```


Whether to use strict JSON schema validation. When true, the model uses constrained decoding to guarantee schema
compliance. Only used when a schema is provided. Defaults to true upstream.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L48)

<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_TextVerbosity_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_TextVerbosity"></a>

### TextVerbosity


```csharp
public string? TextVerbosity { get; set; }
```


Controls the verbosity of the generated text. Defaults to `medium`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L42)

<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_User_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


A unique identifier representing your end-user, which can help providers monitor and detect abuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L32)

## Methods

<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_ToProviderOptions_System_String_"></a>

### ToProviderOptions(string)


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(string providerOptionsName = "subquadratic")
```


Returns the options as call provider options under `providerOptionsName`
(`subquadratic` by default), ready for `LanguageModelCallOptions.ProviderOptions`. Options that are not
set are omitted.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptionsName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L55)
