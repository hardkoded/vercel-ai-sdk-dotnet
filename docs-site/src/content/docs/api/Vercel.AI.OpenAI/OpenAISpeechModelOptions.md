---
title: "OpenAISpeechModelOptions"
description: "OpenAI speech model options. Assign it to ProviderOptions as it is. Routers that also call the OpenAI speech API (Azure) accept the same options under their..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAISpeechModelOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAISpeechModelOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAISpeechModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


OpenAI speech model options. Assign it to `ProviderOptions` as it is. Routers that also call the OpenAI
speech API (Azure) accept the same options under their own key. Maps to `OpenAISpeechModelOptions` of
`openai-speech-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Speech/OpenAISpeechModelOptions.cs#L16)

## Properties

<a id="Vercel_AI_OpenAI_OpenAISpeechModelOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAISpeechModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Speech/OpenAISpeechModelOptions.cs#L21)

<a id="Vercel_AI_OpenAI_OpenAISpeechModelOptions_Instructions_"></a>
<a id="Vercel_AI_OpenAI_OpenAISpeechModelOptions_Instructions"></a>

### Instructions


```csharp
public string? Instructions { get; set; }
```


Control the voice of the generated audio, for example `Speak in a slow and steady tone`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Speech/OpenAISpeechModelOptions.cs#L24)

<a id="Vercel_AI_OpenAI_OpenAISpeechModelOptions_Speed_"></a>
<a id="Vercel_AI_OpenAI_OpenAISpeechModelOptions_Speed"></a>

### Speed


```csharp
public double? Speed { get; set; }
```


Speed of the generated audio, from 0.25 to 4.0.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Speech/OpenAISpeechModelOptions.cs#L27)

## Methods

<a id="Vercel_AI_OpenAI_OpenAISpeechModelOptions_Shape_"></a>
<a id="Vercel_AI_OpenAI_OpenAISpeechModelOptions_Shape"></a>

### Shape()


```csharp
public static IReadOnlyList<string> Shape()
```


The option keys. Maps to `openaiSpeechModelOptionsShape`.

**Returns:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Speech/OpenAISpeechModelOptions.cs#L30)

<a id="Vercel_AI_OpenAI_OpenAISpeechModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAISpeechModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `openai`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value OpenAI does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Speech/OpenAISpeechModelOptions.cs#L37)
