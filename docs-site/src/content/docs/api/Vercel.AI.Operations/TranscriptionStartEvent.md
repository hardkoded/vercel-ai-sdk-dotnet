---
title: "TranscriptionStartEvent"
description: "Event passed to telemetry when TranscribeAsync(TranscribeRequest, CancellationToken) begins. Maps to TranscriptionStartEvent."
editUrl: false
prev: false
next: false
sidebar:
  label: "TranscriptionStartEvent"
  hidden: true
---

<a id="Vercel_AI_Operations_TranscriptionStartEvent"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class TranscriptionStartEvent : IOperationStartEvent
```


Event passed to telemetry when [TranscribeAsync(TranscribeRequest, CancellationToken)](/api/Vercel.AI.Operations/Transcribe/#Vercel_AI_Operations_Transcribe_TranscribeAsync_Vercel_AI_Operations_TranscribeRequest_System_Threading_CancellationToken_) begins. Maps to `TranscriptionStartEvent`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IOperationStartEvent](/api/Vercel.AI/IOperationStartEvent/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L399)

## Constructors

<a id="Vercel_AI_Operations_TranscriptionStartEvent__ctor_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent__ctor_System_String_System_String_System_String_Vercel_AI_Operations_TranscriptionAudioInfo_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_String__Vercel_AI_Operations_AudioFormat_System_Nullable_System_Boolean__System_Nullable_System_Boolean__System_String_"></a>

### `TranscriptionStartEvent(string, string, string, TranscriptionAudioInfo, int?, IReadOnlyDictionary<string, string>?, IReadOnlyDictionary<string, JsonElement>?, IReadOnlyList<string>?, AudioFormat?, bool?, bool?, string?)`


```csharp
public TranscriptionStartEvent(string callId, string provider, string modelId, TranscriptionAudioInfo audio, int? maxRetries, IReadOnlyDictionary<string, string>? headers, IReadOnlyDictionary<string, JsonElement>? providerOptions, IReadOnlyList<string>? timestampGranularities, AudioFormat? inputAudioFormat = null, bool? recordInputs = null, bool? recordOutputs = null, string? functionId = null)
```


Creates the event.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `callId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `audio` | [TranscriptionAudioInfo](/api/Vercel.AI.Operations/TranscriptionAudioInfo/) |  |
| `maxRetries` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `providerOptions` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `timestampGranularities` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `inputAudioFormat` | [AudioFormat](/api/Vercel.AI.Operations/AudioFormat/) |  |
| `recordInputs` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `recordOutputs` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `functionId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L402)

## Properties

<a id="Vercel_AI_Operations_TranscriptionStartEvent_AiVersion_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_AiVersion"></a>

### AiVersion


```csharp
public string? AiVersion { get; init; }
```


The version of the SDK that emitted the event. Set only on events sent to telemetry integrations. Maps to `aiVersion`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L474)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_Audio_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_Audio"></a>

### Audio


```csharp
public TranscriptionAudioInfo Audio { get; }
```


Input audio metadata.

**Value:** [TranscriptionAudioInfo](/api/Vercel.AI.Operations/TranscriptionAudioInfo/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L445)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_CallId_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_CallId"></a>

### CallId


```csharp
public string CallId { get; }
```


Unique identifier for this call.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L433)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_FunctionId_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_FunctionId"></a>

### FunctionId


```csharp
public string? FunctionId { get; }
```


Copied from [FunctionId](/api/Vercel.AI/TelemetryOptions/#Vercel_AI_TelemetryOptions_FunctionId).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L471)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_Headers_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; }
```


Caller headers, without the user-agent suffix.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L454)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_InputAudioFormat_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_InputAudioFormat"></a>

### InputAudioFormat


```csharp
public AudioFormat? InputAudioFormat { get; }
```


Raw input format. Always &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt; for non-streaming transcription.

**Value:** [AudioFormat](/api/Vercel.AI.Operations/AudioFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L448)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_MaxRetries_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_MaxRetries"></a>

### MaxRetries


```csharp
public int? MaxRetries { get; }
```


Resolved retry limit.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L451)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_ModelId_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L442)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_OperationId_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_OperationId"></a>

### OperationId


```csharp
public string OperationId { get; }
```


`ai.transcribe`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L436)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_Provider_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L439)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_ProviderOptions_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }
```


Provider options.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L457)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_RecordInputs_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_RecordInputs"></a>

### RecordInputs


```csharp
public bool? RecordInputs { get; }
```


Copied from [RecordInputs](/api/Vercel.AI/TelemetryOptions/#Vercel_AI_TelemetryOptions_RecordInputs).

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L465)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_RecordOutputs_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_RecordOutputs"></a>

### RecordOutputs


```csharp
public bool? RecordOutputs { get; }
```


Copied from [RecordOutputs](/api/Vercel.AI/TelemetryOptions/#Vercel_AI_TelemetryOptions_RecordOutputs).

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L468)

<a id="Vercel_AI_Operations_TranscriptionStartEvent_TimestampGranularities_"></a>
<a id="Vercel_AI_Operations_TranscriptionStartEvent_TimestampGranularities"></a>

### TimestampGranularities


```csharp
public IReadOnlyList<string>? TimestampGranularities { get; }
```


Requested shared timing granularities, when specified.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L462)
