---
title: "SpeechStreamStartFrame"
description: "The client's session start frame. Maps to SpeechStreamStartFrame. Optional keys are omitted when null."
editUrl: false
prev: false
next: false
sidebar:
  label: "SpeechStreamStartFrame"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class SpeechStreamStartFrame
```


The client's session start frame. Maps to `SpeechStreamStartFrame`. Optional keys are omitted when null.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L16)

## Constructors

<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame__ctor_System_String_Vercel_AI_Operations_SpeechAudioFormat_System_String_System_Nullable_System_Double__System_String_System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Boolean__"></a>

### SpeechStreamStartFrame(string?, SpeechAudioFormat?, string?, double?, string?, JsonElement?, bool?)


```csharp
public SpeechStreamStartFrame(string? voice = null, SpeechAudioFormat? outputFormat = null, string? instructions = null, double? speed = null, string? language = null, JsonElement? providerOptions = null, bool? includeRawChunks = null)
```


Creates a start frame.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `voice` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `outputFormat` | [SpeechAudioFormat](/api/Vercel.AI.Operations/SpeechAudioFormat/) |  |
| `instructions` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `speed` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `language` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerOptions` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `includeRawChunks` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L19)

## Properties

<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_IncludeRawChunks_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_IncludeRawChunks"></a>

### IncludeRawChunks


```csharp
public bool? IncludeRawChunks { get; }
```


When true, the server should include `raw` parts in the stream.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L60)

<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_Instructions_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_Instructions"></a>

### Instructions


```csharp
public string? Instructions { get; }
```


Speaking instructions.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L48)

<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_Language_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_Language"></a>

### Language


```csharp
public string? Language { get; }
```


ISO 639-1 language code or `auto`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L54)

<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_OutputFormat_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_OutputFormat"></a>

### OutputFormat


```csharp
public SpeechAudioFormat? OutputFormat { get; }
```


Desired format of the output audio chunks. The provider default applies when null.

**Value:** [SpeechAudioFormat](/api/Vercel.AI.Operations/SpeechAudioFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L45)

<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_ProviderOptions_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_ProviderOptions"></a>

### ProviderOptions


```csharp
public JsonElement? ProviderOptions { get; }
```


Provider-specific options, passed through verbatim.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L57)

<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_Speed_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_Speed"></a>

### Speed


```csharp
public double? Speed { get; }
```


Playback speed.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L51)

<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_Type_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_Type"></a>

### Type


```csharp
public string Type { get; }
```


Always [SpeechStreamStartFrameType](/api/Vercel.AI.ProviderUtils/SpeechStreamEnvelope/#Vercel_AI_ProviderUtils_SpeechStreamEnvelope_SpeechStreamStartFrameType).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L39)

<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_Voice_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_Voice"></a>

### Voice


```csharp
public string? Voice { get; }
```


Voice to use. Provider-specific.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L42)

## Methods

<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_ToJson_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamStartFrame_ToJson"></a>

### ToJson()


```csharp
public string ToJson()
```


Serializes the frame. Optional keys are omitted when null.

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L63)
