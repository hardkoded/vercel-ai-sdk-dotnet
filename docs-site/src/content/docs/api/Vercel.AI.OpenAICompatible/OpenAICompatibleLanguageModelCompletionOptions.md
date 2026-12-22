---
title: "OpenAICompatibleLanguageModelCompletionOptions"
description: "OpenAI-compatible completion options, sent under the camel-case provider name. Assign it to ProviderOptions as it is. Maps to OpenAICompatibleLanguageModelCo..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAICompatibleLanguageModelCompletionOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions"></a>

Namespace: [Vercel.AI.OpenAICompatible](/api/Vercel.AI.OpenAICompatible/)


```csharp
public sealed class OpenAICompatibleLanguageModelCompletionOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


OpenAI-compatible completion options, sent under the camel-case provider name. Assign it to `ProviderOptions` as it is. Maps to `OpenAICompatibleLanguageModelCompletionOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelCompletionOptions.cs#L14)

## Constructors

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions__ctor_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions__ctor_System_String_"></a>

### OpenAICompatibleLanguageModelCompletionOptions(string)


```csharp
public OpenAICompatibleLanguageModelCompletionOptions(string providerName)
```


Creates the options of the provider named `providerName`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelCompletionOptions.cs#L19)

## Properties

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_Echo_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_Echo"></a>

### Echo


```csharp
public bool? Echo { get; set; }
```


Echoes back the prompt in addition to the completion.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelCompletionOptions.cs#L28)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_Entries_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelCompletionOptions.cs#L25)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_LogitBias_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_LogitBias"></a>

### LogitBias


```csharp
public IReadOnlyDictionary<string, double>? LogitBias { get; set; }
```


Bias from -100 to 100 by token id.

**Value:** [IReadOnlyDictionary&lt;string, double&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelCompletionOptions.cs#L31)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_Suffix_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_Suffix"></a>

### Suffix


```csharp
public string? Suffix { get; set; }
```


The text that comes after the completion.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelCompletionOptions.cs#L34)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_User_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


An identifier of your end user, which helps the provider to detect abuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelCompletionOptions.cs#L37)

## Methods

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleLanguageModelCompletionOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleLanguageModelCompletionOptions.cs#L40)
