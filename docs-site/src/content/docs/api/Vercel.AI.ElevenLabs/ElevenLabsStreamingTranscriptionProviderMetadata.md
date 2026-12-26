---
title: "ElevenLabsStreamingTranscriptionProviderMetadata"
description: "The providerMetadata.elevenlabs object of the finish part of a realtime transcription stream. Each list is present only when its option was requested, and en..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsStreamingTranscriptionProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsStreamingTranscriptionProviderMetadata
```


The `providerMetadata.elevenlabs` object of the `finish` part of a realtime transcription stream. Each list is
present only when its option was requested, and entries for commits without text are omitted. Maps to
`ElevenLabsStreamingTranscriptionProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L131)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_CommittedTranscriptEntities_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_CommittedTranscriptEntities"></a>

### CommittedTranscriptEntities


```csharp
[JsonPropertyName("committedTranscriptEntities")]
public IReadOnlyList<ElevenLabsCommittedTranscriptEntities>? CommittedTranscriptEntities { get; set; }
```


With `entityDetection`.

**Value:** [IReadOnlyList&lt;ElevenLabsCommittedTranscriptEntities&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L150)

<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_CommittedTranscriptsWithTimestamps_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_CommittedTranscriptsWithTimestamps"></a>

### CommittedTranscriptsWithTimestamps


```csharp
[JsonPropertyName("committedTranscriptsWithTimestamps")]
public IReadOnlyList<ElevenLabsCommittedTranscriptLanguage>? CommittedTranscriptsWithTimestamps { get; set; }
```


With `includeLanguageDetection`: the language of each commit.

**Value:** [IReadOnlyList&lt;ElevenLabsCommittedTranscriptLanguage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L142)

<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_DiarizedTranscripts_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_DiarizedTranscripts"></a>

### DiarizedTranscripts


```csharp
[JsonPropertyName("diarizedTranscripts")]
public IReadOnlyList<ElevenLabsDiarizedTranscript>? DiarizedTranscripts { get; set; }
```


With `diarize`: the words of each commit.

**Value:** [IReadOnlyList&lt;ElevenLabsDiarizedTranscript&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L146)

<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_EditedTranscripts_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_EditedTranscripts"></a>

### EditedTranscripts


```csharp
[JsonPropertyName("editedTranscripts")]
public IReadOnlyList<ElevenLabsEditedTranscript>? EditedTranscripts { get; set; }
```


With `transcriptEdit`.

**Value:** [IReadOnlyList&lt;ElevenLabsEditedTranscript&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L158)

<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_RedactedTranscripts_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_RedactedTranscripts"></a>

### RedactedTranscripts


```csharp
[JsonPropertyName("redactedTranscripts")]
public IReadOnlyList<ElevenLabsRedactedTranscript>? RedactedTranscripts { get; set; }
```


With `entityRedaction`.

**Value:** [IReadOnlyList&lt;ElevenLabsRedactedTranscript&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L154)

<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_SessionId_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_SessionId"></a>

### SessionId


```csharp
[JsonPropertyName("sessionId")]
public string? SessionId { get; set; }
```


The ElevenLabs session id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L134)

<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_Warnings_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_Warnings"></a>

### Warnings


```csharp
[JsonPropertyName("warnings")]
public IReadOnlyList<string>? Warnings { get; set; }
```


The `warning` events ElevenLabs sent during the session.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L138)

## Methods

<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_From_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsStreamingTranscriptionProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static ElevenLabsStreamingTranscriptionProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the `elevenlabs` entry of a provider metadata value, or returns null when it has none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [ElevenLabsStreamingTranscriptionProviderMetadata](./)

**Exceptions**

| Type | Condition |
| --- | --- |
| [JsonException](https://learn.microsoft.com/dotnet/api/system.text.json.jsonexception) | The entry does not have the shape of this type. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L163)
