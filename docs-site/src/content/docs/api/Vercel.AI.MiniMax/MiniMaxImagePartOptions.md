---
title: "MiniMaxImagePartOptions"
description: "Provider options of an image file part for M3.1 and later models. Maps to MiniMaxImagePartOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "MiniMaxImagePartOptions"
  hidden: true
---

<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions"></a>

Namespace: [Vercel.AI.MiniMax](/api/Vercel.AI.MiniMax/)


```csharp
public sealed class MiniMaxImagePartOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of an image file part for M3.1 and later models. Maps to `MiniMaxImagePartOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L150)

## Properties

<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_Detail_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_Detail"></a>

### Detail


```csharp
public MiniMaxImageDetail? Detail { get; set; }
```


Image processing detail: `low`, `default`, or `high`. Omit to use the server default.

**Value:** `MiniMaxImageDetail?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L156)

<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_Entries_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L153)

## Methods

<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxImagePartOptions_ToProviderOptions"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L160)
