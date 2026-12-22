---
title: "RevAITranscriptionRequest"
description: "Extra fields and headers for one Rev.ai transcription."
editUrl: false
prev: false
next: false
sidebar:
  label: "RevAITranscriptionRequest"
  hidden: true
---

<a id="Vercel_AI_RevAI_RevAITranscriptionRequest"></a>

Namespace: [Vercel.AI.RevAI](/api/Vercel.AI.RevAI/)


```csharp
public sealed class RevAITranscriptionRequest
```


Extra fields and headers for one Rev.ai transcription.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAIProvider.cs#L81)

## Properties

<a id="Vercel_AI_RevAI_RevAITranscriptionRequest_Config_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionRequest_Config"></a>

### Config


```csharp
public JsonObject? Config { get; set; }
```


Additional JSON merged into the multipart `config` object.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAIProvider.cs#L87)

<a id="Vercel_AI_RevAI_RevAITranscriptionRequest_Headers_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionRequest_Headers"></a>

### Headers


```csharp
public IDictionary<string, string>? Headers { get; set; }
```


Headers merged over the provider headers for this call.

**Value:** [IDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAIProvider.cs#L84)

<a id="Vercel_AI_RevAI_RevAITranscriptionRequest_PollTimeoutMs_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionRequest_PollTimeoutMs"></a>

### PollTimeoutMs


```csharp
public int? PollTimeoutMs { get; set; }
```


Polling timeout in milliseconds after submission. Must be a positive integer. Defaults to 60000.
The elapsed time is checked before each poll; an in-flight request can finish after the limit.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAIProvider.cs#L93)
