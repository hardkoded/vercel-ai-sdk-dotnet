---
title: "OpenAISpeechTranslationModelOptions"
description: "OpenAI speech translation options. Upstream defines none, so it has no properties. Maps to OpenAISpeechTranslationModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAISpeechTranslationModelOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAISpeechTranslationModelOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAISpeechTranslationModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


OpenAI speech translation options. Upstream defines none, so it has no properties. Maps to `OpenAISpeechTranslationModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/SpeechTranslation/OpenAISpeechTranslationModelOptions.cs#L14)

## Properties

<a id="Vercel_AI_OpenAI_OpenAISpeechTranslationModelOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAISpeechTranslationModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/SpeechTranslation/OpenAISpeechTranslationModelOptions.cs#L17)

## Methods

<a id="Vercel_AI_OpenAI_OpenAISpeechTranslationModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAISpeechTranslationModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/SpeechTranslation/OpenAISpeechTranslationModelOptions.cs#L20)
