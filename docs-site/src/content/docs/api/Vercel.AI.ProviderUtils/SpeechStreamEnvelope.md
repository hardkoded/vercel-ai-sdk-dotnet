---
title: "SpeechStreamEnvelope"
description: "Experimental speech-stream WebSocket envelope (v1): the standard serialization of the streaming speech model doStream over a WebSocket. Maps to speech-stream..."
editUrl: false
prev: false
next: false
sidebar:
  label: "SpeechStreamEnvelope"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_SpeechStreamEnvelope"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class SpeechStreamEnvelope
```


Experimental speech-stream WebSocket envelope (v1): the standard serialization of the streaming speech model
`doStream` over a WebSocket. Maps to `speech-stream-envelope.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

Envelope rules:
1. The client sends exactly one `speech-stream.start` text frame first.
2. Input text rides `speech-stream.text-delta` text frames, in order. A frame may carry its text part's
`voice` and `providerOptions`. A long part may span several frames: `voice` is repeated on each, and
`providerOptions` appear on the first only, so they must describe an event at the start of the part (e.g. a turn
break), not a setting. An empty `delta` is valid and carries only part metadata; it does not end the input.
3. The client signals the end of the input text with the `speech-stream.text-done` text frame; a plain close
without it is an abort.
4. Every server-to-client text frame is one JSON-serialized speech stream part (flattened, no wrapper). `audio`
payloads are base64 strings. `Date` values (`response-metadata.timestamp`) serialize to ISO 8601 strings and
are revived by `parseSpeechStreamPart`. `Error` payloads in `error` parts serialize as
`{ name, message }`; servers may instead send `{ type, message }`, where `type` names an error class the
client can map to a typed error (e.g. `invalid_request_error`).
5. The server closes with code 1000 after the `finish` part. Over this envelope an `error` part is terminal:
the server sends it on failure and then closes non-1000. A close without a prior `finish` is an error.
6. Unknown frame and part types are ignored in both directions (forward compatibility).
7. Servers may enforce a maximum frame size (the AI Gateway rejects frames over 256 KiB); clients should keep
text-delta frames under 64 KiB.
8. Connection establishment (URL, auth) is transport-specific and out of scope.
The envelope validates frame shape only; server policy layers on top. Both parsers reject frames carrying
`__proto__` / `constructor.prototype` keys.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L177)

## Fields

<a id="Vercel_AI_ProviderUtils_SpeechStreamEnvelope_SpeechStreamStartFrameType"></a>

### SpeechStreamStartFrameType


```csharp
public const string SpeechStreamStartFrameType = "speech-stream.start"
```


Type of the first client text frame. Maps to `SPEECH_STREAM_START_FRAME_TYPE`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L180)

<a id="Vercel_AI_ProviderUtils_SpeechStreamEnvelope_SpeechStreamTextDeltaFrameType"></a>

### SpeechStreamTextDeltaFrameType


```csharp
public const string SpeechStreamTextDeltaFrameType = "speech-stream.text-delta"
```


Type of the client text frame that carries one input text delta. Maps to `SPEECH_STREAM_TEXT_DELTA_FRAME_TYPE`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L183)

<a id="Vercel_AI_ProviderUtils_SpeechStreamEnvelope_SpeechStreamTextDoneFrameType"></a>

### SpeechStreamTextDoneFrameType


```csharp
public const string SpeechStreamTextDoneFrameType = "speech-stream.text-done"
```


Type of the client text frame that signals the end of the input text. Maps to `SPEECH_STREAM_TEXT_DONE_FRAME_TYPE`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L186)

## Methods

<a id="Vercel_AI_ProviderUtils_SpeechStreamEnvelope_ParseSpeechStreamClientFrame_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamEnvelope_ParseSpeechStreamClientFrame_System_String_"></a>

### ParseSpeechStreamClientFrame(string)


```csharp
public static SpeechStreamClientFrame ParseSpeechStreamClientFrame(string text)
```


Server-side: parses a client text frame. Validates envelope shape only and rejects prototype-pollution
payloads. Never throws. Maps to `parseSpeechStreamClientFrame`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [SpeechStreamClientFrame](/api/Vercel.AI.ProviderUtils/SpeechStreamClientFrame/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L206)

<a id="Vercel_AI_ProviderUtils_SpeechStreamEnvelope_ParseSpeechStreamPart_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamEnvelope_ParseSpeechStreamPart_System_String_"></a>

### ParseSpeechStreamPart(string)


```csharp
public static SpeechModelStreamPart? ParseSpeechStreamPart(string text)
```


Client-side: parses a server text frame into a speech stream part. Returns null for malformed or unsafe
(prototype-polluting) JSON, unknown part types, and known part types whose fields are missing or mistyped.
Revives `response-metadata.timestamp` to a date. Maps to `parseSpeechStreamPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [SpeechModelStreamPart](/api/Vercel.AI.Operations/SpeechModelStreamPart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L445)

<a id="Vercel_AI_ProviderUtils_SpeechStreamEnvelope_SerializeSpeechStreamPart_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamEnvelope_SerializeSpeechStreamPart_Vercel_AI_Operations_SpeechModelStreamPart_"></a>

### SerializeSpeechStreamPart(SpeechModelStreamPart)


```csharp
public static string? SerializeSpeechStreamPart(SpeechModelStreamPart part)
```


Server-side: serializes a speech stream part as one text frame. Binary audio is base64-encoded and `Error`
payloads serialize as `{ name, message }`. Returns null for payloads that are not JSON-serializable and for
a part type the envelope does not carry; callers drop the frame. Maps to `serializeSpeechStreamPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [SpeechModelStreamPart](/api/Vercel.AI.Operations/SpeechModelStreamPart/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L344)
