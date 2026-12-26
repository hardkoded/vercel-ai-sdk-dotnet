---
title: "OpenAIResponsesFilePartOptions"
description: "The openai options of a file part in Responses history. Maps to OpenAIResponsesFilePartOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesFilePartOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesFilePartOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `openai` options of a file part in Responses history. Maps to `OpenAIResponsesFilePartOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L37)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_AudioFormat_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_AudioFormat"></a>

### AudioFormat


```csharp
public OpenAIResponsesAudioFormat? AudioFormat { get; set; }
```


Audio format metadata for `audio/*` inputs. See [OpenAIResponsesAudioFormat](/api/Vercel.AI.OpenAI/OpenAIResponsesAudioFormat/).

**Value:** [OpenAIResponsesAudioFormat](/api/Vercel.AI.OpenAI/OpenAIResponsesAudioFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L49)

<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L40)

<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_Execution_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_Execution"></a>

### Execution


```csharp
public string? Execution { get; set; }
```


Video read execution mode of a `video/*` file reference: `server` or `client`. It must match the
`Execution` of [VideoRead(OpenAIVideoReadToolOptions)](/api/Vercel.AI.OpenAI/OpenAITools/#Vercel_AI_OpenAI_OpenAITools_VideoRead_Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_). Defaults to the tool's mode, or `server`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L46)

<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_PromptCacheBreakpoint_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_PromptCacheBreakpoint"></a>

### PromptCacheBreakpoint


```csharp
public OpenAIResponsesPromptCacheBreakpoint? PromptCacheBreakpoint { get; set; }
```


Marks the exact end of a reusable prompt prefix on this file part. Maps to `promptCacheBreakpoint`.

**Value:** [OpenAIResponsesPromptCacheBreakpoint](/api/Vercel.AI.OpenAI/OpenAIResponsesPromptCacheBreakpoint/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L54)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_ToProviderOptions_System_String_"></a>

### ToProviderOptions(string)


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(string providerOptionsName = "openai")
```


Returns the options as provider options under `providerOptionsName` (`openai` by
default), ready for `FileContentPart.ProviderOptions`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptionsName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L60)
