---
title: "ElevenLabsPronunciationDictionaryLocator"
description: "A pronunciation dictionary to apply. Maps to an entry of pronunciationDictionaryLocators."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsPronunciationDictionaryLocator"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsPronunciationDictionaryLocator"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsPronunciationDictionaryLocator
```


A pronunciation dictionary to apply. Maps to an entry of `pronunciationDictionaryLocators`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L43)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsPronunciationDictionaryLocator_PronunciationDictionaryId_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsPronunciationDictionaryLocator_PronunciationDictionaryId"></a>

### PronunciationDictionaryId


```csharp
public string PronunciationDictionaryId { get; set; }
```


The ID of the pronunciation dictionary.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L46)

<a id="Vercel_AI_ElevenLabs_ElevenLabsPronunciationDictionaryLocator_VersionId_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsPronunciationDictionaryLocator_VersionId"></a>

### VersionId


```csharp
public string? VersionId { get; set; }
```


The version of the dictionary. The latest version is used when it is not set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L49)
