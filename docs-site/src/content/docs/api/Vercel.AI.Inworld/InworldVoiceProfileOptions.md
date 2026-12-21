---
title: "InworldVoiceProfileOptions"
description: "Voice profile detection. Mapped to transcribeConfig.voiceProfileConfig. Maps to voiceProfile."
editUrl: false
prev: false
next: false
sidebar:
  label: "InworldVoiceProfileOptions"
  hidden: true
---

<a id="Vercel_AI_Inworld_InworldVoiceProfileOptions"></a>

Namespace: [Vercel.AI.Inworld](/api/Vercel.AI.Inworld/)


```csharp
public sealed class InworldVoiceProfileOptions
```


Voice profile detection. Mapped to `transcribeConfig.voiceProfileConfig`. Maps to `voiceProfile`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L60)

## Properties

<a id="Vercel_AI_Inworld_InworldVoiceProfileOptions_AllowedLabels_"></a>
<a id="Vercel_AI_Inworld_InworldVoiceProfileOptions_AllowedLabels"></a>

### AllowedLabels


```csharp
public InworldVoiceProfileAllowedLabels? AllowedLabels { get; set; }
```


The labels to allow.

**Value:** [InworldVoiceProfileAllowedLabels](/api/Vercel.AI.Inworld/InworldVoiceProfileAllowedLabels/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L69)

<a id="Vercel_AI_Inworld_InworldVoiceProfileOptions_EnableVoiceProfile_"></a>
<a id="Vercel_AI_Inworld_InworldVoiceProfileOptions_EnableVoiceProfile"></a>

### EnableVoiceProfile


```csharp
public bool? EnableVoiceProfile { get; set; }
```


Whether voice profile detection is on.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L63)

<a id="Vercel_AI_Inworld_InworldVoiceProfileOptions_TopN_"></a>
<a id="Vercel_AI_Inworld_InworldVoiceProfileOptions_TopN"></a>

### TopN


```csharp
public int? TopN { get; set; }
```


The number of top labels to return. Must be positive.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L66)
