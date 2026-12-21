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
public sealed class OpenAIResponsesFilePartOptions
```


The `openai` options of a file part in Responses history. Maps to `OpenAIResponsesFilePartOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L35)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_AudioFormat_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_AudioFormat"></a>

### AudioFormat


```csharp
public OpenAIResponsesAudioFormat? AudioFormat { get; set; }
```


Audio format metadata for `audio/*` inputs. See [OpenAIResponsesAudioFormat](/api/Vercel.AI.OpenAI/OpenAIResponsesAudioFormat/).

**Value:** [OpenAIResponsesAudioFormat](/api/Vercel.AI.OpenAI/OpenAIResponsesAudioFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L38)

<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_PromptCacheBreakpoint_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesFilePartOptions_PromptCacheBreakpoint"></a>

### PromptCacheBreakpoint


```csharp
public OpenAIResponsesPromptCacheBreakpoint? PromptCacheBreakpoint { get; set; }
```


Marks the exact end of a reusable prompt prefix on this file part. Maps to `promptCacheBreakpoint`.

**Value:** [OpenAIResponsesPromptCacheBreakpoint](/api/Vercel.AI.OpenAI/OpenAIResponsesPromptCacheBreakpoint/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L43)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L49)
