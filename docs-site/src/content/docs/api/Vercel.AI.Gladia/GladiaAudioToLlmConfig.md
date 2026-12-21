---
title: "GladiaAudioToLlmConfig"
description: "Maps to the audioToLlmConfig option."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaAudioToLlmConfig"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaAudioToLlmConfig"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public sealed class GladiaAudioToLlmConfig
```


Maps to the `audioToLlmConfig` option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L435)

## Properties

<a id="Vercel_AI_Gladia_GladiaAudioToLlmConfig_Model_"></a>
<a id="Vercel_AI_Gladia_GladiaAudioToLlmConfig_Model"></a>

### Model


```csharp
public string? Model { get; set; }
```


The model that runs the prompts.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L441)

<a id="Vercel_AI_Gladia_GladiaAudioToLlmConfig_Prompts_"></a>
<a id="Vercel_AI_Gladia_GladiaAudioToLlmConfig_Prompts"></a>

### Prompts


```csharp
public IReadOnlyList<string> Prompts { get; set; }
```


Prompts to run on the audio.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L438)
