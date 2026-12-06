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
public sealed class SubquadraticLanguageModelChatOptions
```


The `subquadratic` provider options of a chat call: the OpenAI-compatible chat options. Other keys under
`providerOptions.subquadratic` are forwarded to the request body unchanged. Maps to
`SubquadraticLanguageModelChatOptions` (an alias of `OpenAICompatibleLanguageModelChatOptions`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L25)

## Properties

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L35)

<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_StrictJsonSchema_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_StrictJsonSchema"></a>

### StrictJsonSchema


```csharp
public bool? StrictJsonSchema { get; set; }
```


Whether to use strict JSON schema validation. When true, the model uses constrained decoding to guarantee schema
compliance. Only used when a schema is provided. Defaults to true upstream.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L44)

<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_TextVerbosity_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_TextVerbosity"></a>

### TextVerbosity


```csharp
public string? TextVerbosity { get; set; }
```


Controls the verbosity of the generated text. Defaults to `medium`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L38)

<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_User_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticLanguageModelChatOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


A unique identifier representing your end-user, which can help providers monitor and detect abuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L28)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticLanguageModelChatOptions.cs#L51)
