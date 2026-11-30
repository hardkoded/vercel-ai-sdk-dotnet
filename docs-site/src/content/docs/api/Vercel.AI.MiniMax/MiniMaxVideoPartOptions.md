---
title: "MiniMaxVideoPartOptions"
description: "Provider options of a video file part for M3.1 and later models. Maps to MiniMaxVideoPartOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "MiniMaxVideoPartOptions"
  hidden: true
---

<a id="Vercel_AI_MiniMax_MiniMaxVideoPartOptions"></a>

Namespace: [Vercel.AI.MiniMax](/api/Vercel.AI.MiniMax/)


```csharp
public sealed class MiniMaxVideoPartOptions
```


Provider options of a video file part for M3.1 and later models. Maps to `MiniMaxVideoPartOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L129)

## Properties

<a id="Vercel_AI_MiniMax_MiniMaxVideoPartOptions_Fps_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxVideoPartOptions_Fps"></a>

### Fps


```csharp
public double? Fps { get; set; }
```


Video frame sampling rate in frames per second, from 0.2 to 5.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L132)

## Methods

<a id="Vercel_AI_MiniMax_MiniMaxVideoPartOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxVideoPartOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them as provider options under `minimax`.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has the wrong value. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L136)
