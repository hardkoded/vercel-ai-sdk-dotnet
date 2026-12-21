---
title: "OpenAIPromptCacheBreakpointOptions"
description: "Prompt cache breakpoint options of a message or a message part, such as a text part. Assign it to the ProviderOptions of the message or the part as it is. Ma..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIPromptCacheBreakpointOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheBreakpointOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIPromptCacheBreakpointOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Prompt cache breakpoint options of a message or a message part, such as a text part. Assign it to the
`ProviderOptions` of the message or the part as it is. Maps to the `promptCacheBreakpoint` option that
`getPromptCacheBreakpoint` of `convert-to-openai-chat-messages.ts` reads.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L226)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheBreakpointOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAIPromptCacheBreakpointOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L229)

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheBreakpointOptions_PromptCacheBreakpoint_"></a>
<a id="Vercel_AI_OpenAI_OpenAIPromptCacheBreakpointOptions_PromptCacheBreakpoint"></a>

### PromptCacheBreakpoint


```csharp
public OpenAIResponsesPromptCacheBreakpoint? PromptCacheBreakpoint { get; set; }
```


Marks the exact end of a reusable prompt prefix.

**Value:** [OpenAIResponsesPromptCacheBreakpoint](/api/Vercel.AI.OpenAI/OpenAIResponsesPromptCacheBreakpoint/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L232)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheBreakpointOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAIPromptCacheBreakpointOptions_ToProviderOptions_System_String_"></a>

### ToProviderOptions(string)


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(string providerOptionsName = "openai")
```


Returns the options as provider options under `providerOptionsName` (`openai` by
default).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptionsName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L238)
