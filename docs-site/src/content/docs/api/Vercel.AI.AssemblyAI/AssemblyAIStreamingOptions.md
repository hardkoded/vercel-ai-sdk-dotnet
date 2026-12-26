---
title: "AssemblyAIStreamingOptions"
description: "Streaming (realtime) session settings. Only used by streaming models such as assemblyai-stt-3-7-realtime. Maps to streaming of AssemblyAITranscriptionModelOp..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AssemblyAIStreamingOptions"
  hidden: true
---

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions"></a>

Namespace: [Vercel.AI.AssemblyAI](/api/Vercel.AI.AssemblyAI/)


```csharp
public sealed class AssemblyAIStreamingOptions
```


Streaming (realtime) session settings. Only used by streaming models such as `assemblyai-stt-3-7-realtime`.
Maps to `streaming` of `AssemblyAITranscriptionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L64)

## Properties

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_AgentContext_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_AgentContext"></a>

### AgentContext


```csharp
public string? AgentContext { get; init; }
```


The voice agent's spoken reply, used as context for the next user turn. Maximum 1750 characters. Maps to `agentContext`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L67)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_Domain_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_Domain"></a>

### Domain


```csharp
public string? Domain { get; init; }
```


Domain-specific model: `medical-v1` (Medical Mode) or `veterinary-v1` (Veterinary Mode). Maps to `domain`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L70)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_FilterProfanity_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_FilterProfanity"></a>

### FilterProfanity


```csharp
public bool? FilterProfanity { get; init; }
```


Whether to filter profanity from the transcript. Maps to `filterProfanity`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L73)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_InactivityTimeout_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_InactivityTimeout"></a>

### InactivityTimeout


```csharp
public int? InactivityTimeout { get; init; }
```


Seconds without audio or messages before AssemblyAI ends the session (5-3600). Maps to `inactivityTimeout`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L76)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_IncludePartialTurns_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_IncludePartialTurns"></a>

### IncludePartialTurns


```csharp
public bool? IncludePartialTurns { get; init; }
```


Whether to emit partial transcripts while a turn is in progress. Maps to `includePartialTurns`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L79)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_InterruptionDelay_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_InterruptionDelay"></a>

### InterruptionDelay


```csharp
public int? InterruptionDelay { get; init; }
```


Milliseconds (0-1000) before the first partial is emitted. Maps to `interruptionDelay`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L82)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_KeytermsPrompt_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_KeytermsPrompt"></a>

### KeytermsPrompt


```csharp
public IReadOnlyList<string>? KeytermsPrompt { get; init; }
```


Words and phrases to improve recognition for. Maximum 100 terms. Maps to `keytermsPrompt`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L85)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_LanguageCodes_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_LanguageCodes"></a>

### LanguageCodes


```csharp
public IReadOnlyList<string>? LanguageCodes { get; init; }
```


Language codes to steer transcription toward, for example `en` and `es`. Maps to `languageCodes`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L88)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_LanguageDetection_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_LanguageDetection"></a>

### LanguageDetection


```csharp
public bool? LanguageDetection { get; init; }
```


Whether to report the detected language on each turn. Maps to `languageDetection`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L91)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_MaxSpeakers_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_MaxSpeakers"></a>

### MaxSpeakers


```csharp
public int? MaxSpeakers { get; init; }
```


Maximum number of speaker labels (1-10). Requires [SpeakerLabels](#Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_SpeakerLabels). Maps to `maxSpeakers`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L94)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_MaxTurnSilence_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_MaxTurnSilence"></a>

### MaxTurnSilence


```csharp
public int? MaxTurnSilence { get; init; }
```


Maximum silence in milliseconds before a turn is forced to end. Maps to `maxTurnSilence`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L97)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_MinTurnSilence_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_MinTurnSilence"></a>

### MinTurnSilence


```csharp
public int? MinTurnSilence { get; init; }
```


Silence in milliseconds before a speculative end-of-turn check. Maps to `minTurnSilence`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L100)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_Mode_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_Mode"></a>

### Mode


```csharp
public string? Mode { get; init; }
```


Latency and accuracy preset: `balanced`, `manual`, `max_accuracy`, or `min_latency`. `manual` is supported only by `assemblyai-stt-3-7-realtime-agent`. Maps to `mode`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L103)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_PreviousContextNTurns_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_PreviousContextNTurns"></a>

### PreviousContextNTurns


```csharp
public int? PreviousContextNTurns { get; init; }
```


Maximum number of prior turns carried forward as context (0-100). Maps to `previousContextNTurns`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L106)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_Prompt_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_Prompt"></a>

### Prompt


```csharp
public string? Prompt { get; init; }
```


Context describing what the audio is about. Maximum 1750 characters. Maps to `prompt`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L109)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_RedactPii_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_RedactPii"></a>

### RedactPii


```csharp
public bool? RedactPii { get; init; }
```


Whether to redact PII from final turns. Maps to `redactPii`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L112)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_RedactPiiPolicies_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_RedactPiiPolicies"></a>

### RedactPiiPolicies


```csharp
public IReadOnlyList<string>? RedactPiiPolicies { get; init; }
```


PII policies to redact. Requires [RedactPii](#Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_RedactPii). Maps to `redactPiiPolicies`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L115)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_RedactPiiSub_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_RedactPiiSub"></a>

### RedactPiiSub


```csharp
public string? RedactPiiSub { get; init; }
```


Replacement for redacted PII: `entity_name` or `hash`. Requires [RedactPii](#Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_RedactPii). Maps to `redactPiiSub`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L118)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_SpeakerLabels_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_SpeakerLabels"></a>

### SpeakerLabels


```csharp
public bool? SpeakerLabels { get; init; }
```


Whether to label speakers on each turn. Maps to `speakerLabels`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L121)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_VadThreshold_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_VadThreshold"></a>

### VadThreshold


```csharp
public double? VadThreshold { get; init; }
```


Confidence threshold (0-1) for classifying audio frames as silence. Maps to `vadThreshold`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L124)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_VoiceFocus_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_VoiceFocus"></a>

### VoiceFocus


```csharp
public string? VoiceFocus { get; init; }
```


Isolate the primary voice: `near-field` for close microphones, `far-field` for distant ones. Not available on `assemblyai-stt-3-7-realtime`. Maps to `voiceFocus`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L127)

<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_VoiceFocusThreshold_"></a>
<a id="Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_VoiceFocusThreshold"></a>

### VoiceFocusThreshold


```csharp
public double? VoiceFocusThreshold { get; init; }
```


How aggressively Voice Focus suppresses background audio (0-1). Requires [VoiceFocus](#Vercel_AI_AssemblyAI_AssemblyAIStreamingOptions_VoiceFocus). Maps to `voiceFocusThreshold`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AssemblyAI/AssemblyAITranscriptionModelOptions.cs#L130)
