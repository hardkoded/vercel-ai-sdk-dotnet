---
title: "GoogleSpeechTranslationModelOptions"
description: "Google speech translation options. Assign it to ProviderOptions as it is. Maps to GoogleSpeechTranslationModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleSpeechTranslationModelOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleSpeechTranslationModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Google speech translation options. Assign it to `ProviderOptions` as it is. Maps to `GoogleSpeechTranslationModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModelOptions.cs#L14)

## Properties

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelOptions_EchoTargetLanguage_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModelOptions_EchoTargetLanguage"></a>

### EchoTargetLanguage


```csharp
public bool? EchoTargetLanguage { get; set; }
```


Echoes input audio that is already in the target language instead of producing silence.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModelOptions.cs#L20)

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModelOptions.cs#L17)

## Methods

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModelOptions.cs#L23)
