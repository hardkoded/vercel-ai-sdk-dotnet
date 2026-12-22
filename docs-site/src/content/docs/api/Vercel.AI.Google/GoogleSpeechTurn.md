---
title: "GoogleSpeechTurn"
description: "A turn of a structured transcript. Maps to an item of turns."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleSpeechTurn"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleSpeechTurn"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleSpeechTurn
```


A turn of a structured transcript. Maps to an item of `turns`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechModelOptions.cs#L40)

## Properties

<a id="Vercel_AI_Google_GoogleSpeechTurn_SpeechMetadata_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTurn_SpeechMetadata"></a>

### SpeechMetadata


```csharp
public GoogleSpeechMetadata? SpeechMetadata { get; set; }
```


The speaker and style of the turn.

**Value:** [GoogleSpeechMetadata](/api/Vercel.AI.Google/GoogleSpeechMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechModelOptions.cs#L46)

<a id="Vercel_AI_Google_GoogleSpeechTurn_Text_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTurn_Text"></a>

### Text


```csharp
public string Text { get; set; }
```


The text of the turn.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechModelOptions.cs#L43)
