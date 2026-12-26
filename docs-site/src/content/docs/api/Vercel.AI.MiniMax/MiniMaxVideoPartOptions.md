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
public sealed class MiniMaxVideoPartOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of a video file part for M3.1 and later models. Maps to `MiniMaxVideoPartOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L175)

## Properties

<a id="Vercel_AI_MiniMax_MiniMaxVideoPartOptions_Entries_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxVideoPartOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L178)

<a id="Vercel_AI_MiniMax_MiniMaxVideoPartOptions_Fps_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxVideoPartOptions_Fps"></a>

### Fps


```csharp
public double? Fps { get; set; }
```


Video frame sampling rate in frames per second, from 0.2 to 5.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L181)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L185)
