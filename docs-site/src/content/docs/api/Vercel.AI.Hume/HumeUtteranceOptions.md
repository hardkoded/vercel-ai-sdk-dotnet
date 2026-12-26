---
title: "HumeUtteranceOptions"
description: "One utterance of the context."
editUrl: false
prev: false
next: false
sidebar:
  label: "HumeUtteranceOptions"
  hidden: true
---

<a id="Vercel_AI_Hume_HumeUtteranceOptions"></a>

Namespace: [Vercel.AI.Hume](/api/Vercel.AI.Hume/)


```csharp
public sealed class HumeUtteranceOptions
```


One utterance of the context.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L57)

## Properties

<a id="Vercel_AI_Hume_HumeUtteranceOptions_Description_"></a>
<a id="Vercel_AI_Hume_HumeUtteranceOptions_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


How the text is spoken.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L63)

<a id="Vercel_AI_Hume_HumeUtteranceOptions_Speed_"></a>
<a id="Vercel_AI_Hume_HumeUtteranceOptions_Speed"></a>

### Speed


```csharp
public double? Speed { get; set; }
```


Speech rate multiplier.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L66)

<a id="Vercel_AI_Hume_HumeUtteranceOptions_Text_"></a>
<a id="Vercel_AI_Hume_HumeUtteranceOptions_Text"></a>

### Text


```csharp
public string? Text { get; set; }
```


The text to speak. Required.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L60)

<a id="Vercel_AI_Hume_HumeUtteranceOptions_TrailingSilence_"></a>
<a id="Vercel_AI_Hume_HumeUtteranceOptions_TrailingSilence"></a>

### TrailingSilence


```csharp
public double? TrailingSilence { get; set; }
```


Silence added after the utterance, in seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L69)

<a id="Vercel_AI_Hume_HumeUtteranceOptions_Voice_"></a>
<a id="Vercel_AI_Hume_HumeUtteranceOptions_Voice"></a>

### Voice


```csharp
public HumeVoiceOptions? Voice { get; set; }
```


Voice of the utterance.

**Value:** [HumeVoiceOptions](/api/Vercel.AI.Hume/HumeVoiceOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L72)
