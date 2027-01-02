---
title: "DeepgramSpeechCapabilities"
description: "Request configuration of a Deepgram speech model id. Maps to getDeepgramSpeechModelEntry's result."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramSpeechCapabilities"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramSpeechCapabilities
```


Request configuration of a Deepgram speech model id. Maps to `getDeepgramSpeechModelEntry`'s result.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L136)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_Capabilities_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_Capabilities"></a>

### Capabilities


```csharp
public SpeechCapabilities Capabilities { get; }
```


Upstream `capabilities.speech`.

**Value:** [SpeechCapabilities](/api/Vercel.AI/SpeechCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L158)

<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_Flux_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_Flux"></a>

### Flux


```csharp
public bool Flux { get; }
```


True for Flux voices (`flux-<voice>-<language>`), served only by `/v2/speak`. Aura voices are served only by `/v1/speak`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L155)

<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_ProviderOptions_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; }
```


Upstream `providerOptions.speech`, keyed by the options of [Speech](/api/Vercel.AI.Deepgram/DeepgramProviderOptions/#Vercel_AI_Deepgram_DeepgramProviderOptions_Speech).

**Value:** [IReadOnlyDictionary&lt;string, ModelCapability&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L161)

<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_VoiceFamily_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_VoiceFamily"></a>

### VoiceFamily


```csharp
public DeepgramSpeechVoiceFamily? VoiceFamily { get; }
```


Set for a bare family id (`aura`, `aura-2`, `flux`) that composes the model id from the voice and language; otherwise null.

**Value:** [DeepgramSpeechVoiceFamily](/api/Vercel.AI.Deepgram/DeepgramSpeechVoiceFamily/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L152)
