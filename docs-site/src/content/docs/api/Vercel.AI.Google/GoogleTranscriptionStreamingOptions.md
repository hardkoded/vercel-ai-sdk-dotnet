---
title: "GoogleTranscriptionStreamingOptions"
description: "Options of live transcription. Maps to streaming."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleTranscriptionStreamingOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleTranscriptionStreamingOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleTranscriptionStreamingOptions
```


Options of live transcription. Maps to `streaming`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTranscriptionModelOptions.cs#L29)

## Properties

<a id="Vercel_AI_Google_GoogleTranscriptionStreamingOptions_AutomaticActivityDetection_"></a>
<a id="Vercel_AI_Google_GoogleTranscriptionStreamingOptions_AutomaticActivityDetection"></a>

### AutomaticActivityDetection


```csharp
public GoogleAutomaticActivityDetection? AutomaticActivityDetection { get; set; }
```


Voice activity detection, which splits the audio at pauses.

**Value:** [GoogleAutomaticActivityDetection](/api/Vercel.AI.Google/GoogleAutomaticActivityDetection/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTranscriptionModelOptions.cs#L32)
