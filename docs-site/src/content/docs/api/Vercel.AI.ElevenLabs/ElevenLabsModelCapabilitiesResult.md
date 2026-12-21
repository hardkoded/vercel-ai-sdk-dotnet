---
title: "ElevenLabsModelCapabilitiesResult"
description: "Result of Get(string): the shared metadata plus the capability keys ModelCapabilities does not declare."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsModelCapabilitiesResult"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsModelCapabilitiesResult"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsModelCapabilitiesResult : ModelCapabilitiesResult
```


Result of [Get(string)](/api/Vercel.AI.ElevenLabs/ElevenLabsModelCapabilitiesLookup/#Vercel_AI_ElevenLabs_ElevenLabsModelCapabilitiesLookup_Get_System_String_): the shared metadata plus the capability keys
[ModelCapabilities](/api/Vercel.AI/ModelCapabilities/) does not declare.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L40)

## Constructors

<a id="Vercel_AI_ElevenLabs_ElevenLabsModelCapabilitiesResult__ctor_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsModelCapabilitiesResult__ctor_Vercel_AI_ProviderUtils_ModelCapabilitiesResult_Vercel_AI_ElevenLabs_ElevenLabsSpeechRuntimeCapabilities_Vercel_AI_ElevenLabs_ElevenLabsTranscriptionRuntimeCapabilities_"></a>

### ElevenLabsModelCapabilitiesResult(ModelCapabilitiesResult, ElevenLabsSpeechRuntimeCapabilities?, ElevenLabsTranscriptionRuntimeCapabilities?)


```csharp
public ElevenLabsModelCapabilitiesResult(ModelCapabilitiesResult metadata, ElevenLabsSpeechRuntimeCapabilities? speech, ElevenLabsTranscriptionRuntimeCapabilities? transcription)
```


Creates the result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `metadata` | [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/) |  |
| `speech` | [ElevenLabsSpeechRuntimeCapabilities](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechRuntimeCapabilities/) |  |
| `transcription` | [ElevenLabsTranscriptionRuntimeCapabilities](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionRuntimeCapabilities/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L43)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsModelCapabilitiesResult_Speech_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsModelCapabilitiesResult_Speech"></a>

### Speech


```csharp
public ElevenLabsSpeechRuntimeCapabilities? Speech { get; }
```


Extra speech capabilities. Null when the model has no speech endpoint.

**Value:** [ElevenLabsSpeechRuntimeCapabilities](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechRuntimeCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L55)

<a id="Vercel_AI_ElevenLabs_ElevenLabsModelCapabilitiesResult_Transcription_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsModelCapabilitiesResult_Transcription"></a>

### Transcription


```csharp
public ElevenLabsTranscriptionRuntimeCapabilities? Transcription { get; }
```


Extra transcription capabilities. Null when the model has no transcription endpoint.

**Value:** [ElevenLabsTranscriptionRuntimeCapabilities](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionRuntimeCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L58)
