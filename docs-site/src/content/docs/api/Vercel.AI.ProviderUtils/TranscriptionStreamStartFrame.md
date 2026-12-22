---
title: "TranscriptionStreamStartFrame"
description: "The client's session start frame. Maps to TranscriptionStreamStartFrame. Optional keys are omitted when null."
editUrl: false
prev: false
next: false
sidebar:
  label: "TranscriptionStreamStartFrame"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class TranscriptionStreamStartFrame
```


The client's session start frame. Maps to `TranscriptionStreamStartFrame`. Optional keys are omitted when null.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TranscriptionStreamEnvelope.cs#L16)

## Constructors

<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame__ctor_Vercel_AI_Operations_AudioFormat_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__System_Nullable_System_Boolean__"></a>

### `TranscriptionStreamStartFrame(AudioFormat, IReadOnlyDictionary<string, JsonElement>?, bool?)`


```csharp
public TranscriptionStreamStartFrame(AudioFormat inputAudioFormat, IReadOnlyDictionary<string, JsonElement>? providerOptions = null, bool? includeRawChunks = null)
```


Creates a start frame.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `inputAudioFormat` | [AudioFormat](/api/Vercel.AI.Operations/AudioFormat/) |  |
| `providerOptions` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `includeRawChunks` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TranscriptionStreamEnvelope.cs#L19)

## Properties

<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame_IncludeRawChunks_"></a>
<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame_IncludeRawChunks"></a>

### IncludeRawChunks


```csharp
public bool? IncludeRawChunks { get; }
```


When true, the server should include `raw` parts in the stream.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TranscriptionStreamEnvelope.cs#L44)

<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame_InputAudioFormat_"></a>
<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame_InputAudioFormat"></a>

### InputAudioFormat


```csharp
public AudioFormat InputAudioFormat { get; }
```


Audio format of the binary audio frames, for example `audio/pcm` at 16000 Hz.

**Value:** [AudioFormat](/api/Vercel.AI.Operations/AudioFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TranscriptionStreamEnvelope.cs#L36)

<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame_ProviderOptions_"></a>
<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }
```


Provider-specific options, passed through verbatim.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TranscriptionStreamEnvelope.cs#L39)

<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame_Type_"></a>
<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame_Type"></a>

### Type


```csharp
public string Type { get; }
```


Always [TranscriptionStreamStartFrameType](/api/Vercel.AI.ProviderUtils/TranscriptionStreamEnvelope/#Vercel_AI_ProviderUtils_TranscriptionStreamEnvelope_TranscriptionStreamStartFrameType).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TranscriptionStreamEnvelope.cs#L33)

## Methods

<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame_ToJson_"></a>
<a id="Vercel_AI_ProviderUtils_TranscriptionStreamStartFrame_ToJson"></a>

### ToJson()


```csharp
public string ToJson()
```


Serializes the frame. Optional keys are omitted when null.

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TranscriptionStreamEnvelope.cs#L47)
