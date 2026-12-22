---
title: "HumeVoiceOptions"
description: "Voice of an utterance, given by Id or by Name."
editUrl: false
prev: false
next: false
sidebar:
  label: "HumeVoiceOptions"
  hidden: true
---

<a id="Vercel_AI_Hume_HumeVoiceOptions"></a>

Namespace: [Vercel.AI.Hume](/api/Vercel.AI.Hume/)


```csharp
public sealed class HumeVoiceOptions
```


Voice of an utterance, given by [Id](#Vercel_AI_Hume_HumeVoiceOptions_Id) or by [Name](#Vercel_AI_Hume_HumeVoiceOptions_Name).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L23)

## Properties

<a id="Vercel_AI_Hume_HumeVoiceOptions_Id_"></a>
<a id="Vercel_AI_Hume_HumeVoiceOptions_Id"></a>

### Id


```csharp
public string? Id { get; set; }
```


Id of the voice. Wins over [Name](#Vercel_AI_Hume_HumeVoiceOptions_Name).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L26)

<a id="Vercel_AI_Hume_HumeVoiceOptions_Name_"></a>
<a id="Vercel_AI_Hume_HumeVoiceOptions_Name"></a>

### Name


```csharp
public string? Name { get; set; }
```


Name of the voice.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L29)

<a id="Vercel_AI_Hume_HumeVoiceOptions_Provider_"></a>
<a id="Vercel_AI_Hume_HumeVoiceOptions_Provider"></a>

### Provider


```csharp
public HumeVoiceProvider? Provider { get; set; }
```


Provider of the voice.

**Value:** `HumeVoiceProvider?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L32)
