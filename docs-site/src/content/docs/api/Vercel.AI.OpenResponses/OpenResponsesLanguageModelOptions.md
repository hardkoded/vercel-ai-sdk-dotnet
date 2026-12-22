---
title: "OpenResponsesLanguageModelOptions"
description: "Open Responses options. Assign it to ProviderOptions as it is. Maps to OpenResponsesLanguageModelOptions of open-responses-language-model-options.ts. The opt..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenResponsesLanguageModelOptions"
  hidden: true
---

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions"></a>

Namespace: [Vercel.AI.OpenResponses](/api/Vercel.AI.OpenResponses/)


```csharp
public sealed class OpenResponsesLanguageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Open Responses options. Assign it to `ProviderOptions` as it is. Maps to `OpenResponsesLanguageModelOptions` of
`open-responses-language-model-options.ts`. The options are sent under the name of the provider.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L28)

## Constructors

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions__ctor_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions__ctor_System_String_"></a>

### OpenResponsesLanguageModelOptions(string)


```csharp
public OpenResponsesLanguageModelOptions(string providerName = "open-responses")
```


Creates options for the provider named `providerName`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L33)

## Properties

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Entries_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L41)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public string? ReasoningEffort { get; set; }
```


Provider-native reasoning effort. It takes precedence over the call's `Reasoning` setting.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L47)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ReasoningSummary_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ReasoningSummary"></a>

### ReasoningSummary


```csharp
public OpenResponsesReasoningSummary? ReasoningSummary { get; set; }
```


Controls reasoning summary output.

**Value:** `OpenResponsesReasoningSummary?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L50)
