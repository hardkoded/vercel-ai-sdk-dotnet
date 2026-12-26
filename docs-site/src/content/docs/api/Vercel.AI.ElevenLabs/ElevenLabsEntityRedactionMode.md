---
title: "ElevenLabsEntityRedactionMode"
description: "How redacted entities are written. Maps to the entityRedactionMode enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsEntityRedactionMode"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsEntityRedactionMode"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public enum ElevenLabsEntityRedactionMode
```


How redacted entities are written. Maps to the `entityRedactionMode` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L60)

## Fields

<a id="Vercel_AI_ElevenLabs_ElevenLabsEntityRedactionMode_EntityType"></a>

### EntityType


```csharp
EntityType = 1
```


`entity_type`: `{EMAIL_ADDRESS}`.

**Value:** [ElevenLabsEntityRedactionMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L66)

<a id="Vercel_AI_ElevenLabs_ElevenLabsEntityRedactionMode_EnumeratedEntityType"></a>

### EnumeratedEntityType


```csharp
EnumeratedEntityType = 2
```


`enumerated_entity_type`: `{EMAIL_ADDRESS_0}`. The API default.

**Value:** [ElevenLabsEntityRedactionMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L69)

<a id="Vercel_AI_ElevenLabs_ElevenLabsEntityRedactionMode_Redacted"></a>

### Redacted


```csharp
Redacted = 0
```


`redacted`: `{REDACTED}`.

**Value:** [ElevenLabsEntityRedactionMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L63)
