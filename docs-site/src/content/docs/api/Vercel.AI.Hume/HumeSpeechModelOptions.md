---
title: "HumeSpeechModelOptions"
description: "Hume speech options. Assign it to ProviderOptions as it is. Maps to HumeSpeechModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "HumeSpeechModelOptions"
  hidden: true
---

<a id="Vercel_AI_Hume_HumeSpeechModelOptions"></a>

Namespace: [Vercel.AI.Hume](/api/Vercel.AI.Hume/)


```csharp
public sealed class HumeSpeechModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Hume speech options. Assign it to `ProviderOptions` as it is. Maps to `HumeSpeechModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L120)

## Properties

<a id="Vercel_AI_Hume_HumeSpeechModelOptions_Context_"></a>
<a id="Vercel_AI_Hume_HumeSpeechModelOptions_Context"></a>

### Context


```csharp
public HumeSpeechContextOptions? Context { get; set; }
```


Context of the synthesis.

**Value:** [HumeSpeechContextOptions](/api/Vercel.AI.Hume/HumeSpeechContextOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L126)

<a id="Vercel_AI_Hume_HumeSpeechModelOptions_Entries_"></a>
<a id="Vercel_AI_Hume_HumeSpeechModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L123)

## Methods

<a id="Vercel_AI_Hume_HumeSpeechModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Hume_HumeSpeechModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `hume`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L129)
