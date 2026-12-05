---
title: "OperationUsage"
description: "Token counts for an image or evaluation call."
editUrl: false
prev: false
next: false
sidebar:
  label: "OperationUsage"
  hidden: true
---

<a id="Vercel_AI_Operations_OperationUsage"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class OperationUsage
```


Token counts for an image or evaluation call.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L522)

## Constructors

<a id="Vercel_AI_Operations_OperationUsage__ctor_"></a>
<a id="Vercel_AI_Operations_OperationUsage__ctor_System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__"></a>

### OperationUsage(int?, int?, int?, double?, double?, double?, int?, int?, int?, int?)


```csharp
public OperationUsage(int? inputTokens = null, int? outputTokens = null, int? totalTokens = null, double? tokens = null, double? seconds = null, double? inputAudioSeconds = null, int? inputAudioTokens = null, int? outputAudioTokens = null, int? inputTextTokens = null, int? outputTextTokens = null)
```


Creates usage. Unset counts stay null.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `inputTokens` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `outputTokens` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `totalTokens` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `tokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `seconds` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `inputAudioSeconds` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `inputAudioTokens` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `outputAudioTokens` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `inputTextTokens` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `outputTextTokens` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L525)

## Properties

<a id="Vercel_AI_Operations_OperationUsage_InputAudioSeconds_"></a>
<a id="Vercel_AI_Operations_OperationUsage_InputAudioSeconds"></a>

### InputAudioSeconds


```csharp
public double? InputAudioSeconds { get; }
```


Seconds of input audio processed by a speech translation model, if reported.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L566)

<a id="Vercel_AI_Operations_OperationUsage_InputAudioTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_InputAudioTokens"></a>

### InputAudioTokens


```csharp
public int? InputAudioTokens { get; }
```


Input audio tokens of a speech translation model, if reported.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L569)

<a id="Vercel_AI_Operations_OperationUsage_InputTextTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_InputTextTokens"></a>

### InputTextTokens


```csharp
public int? InputTextTokens { get; }
```


Input text tokens of a speech translation model, if reported.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L575)

<a id="Vercel_AI_Operations_OperationUsage_InputTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_InputTokens"></a>

### InputTokens


```csharp
public int? InputTokens { get; }
```


Prompt tokens.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L551)

<a id="Vercel_AI_Operations_OperationUsage_OutputAudioTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_OutputAudioTokens"></a>

### OutputAudioTokens


```csharp
public int? OutputAudioTokens { get; }
```


Output audio tokens of a speech translation model, if reported.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L572)

<a id="Vercel_AI_Operations_OperationUsage_OutputTextTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_OutputTextTokens"></a>

### OutputTextTokens


```csharp
public int? OutputTextTokens { get; }
```


Output text tokens of a speech translation model, if reported.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L578)

<a id="Vercel_AI_Operations_OperationUsage_OutputTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_OutputTokens"></a>

### OutputTokens


```csharp
public int? OutputTokens { get; }
```


Generated tokens.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L554)

<a id="Vercel_AI_Operations_OperationUsage_Seconds_"></a>
<a id="Vercel_AI_Operations_OperationUsage_Seconds"></a>

### Seconds


```csharp
public double? Seconds { get; }
```


Seconds of audio processed. Reported by streaming transcription.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L563)

<a id="Vercel_AI_Operations_OperationUsage_Tokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_Tokens"></a>

### Tokens


```csharp
public double? Tokens { get; }
```


Embedding token count. [NaN](https://learn.microsoft.com/dotnet/api/system.double.nan) when the provider omitted usage.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L560)

<a id="Vercel_AI_Operations_OperationUsage_TotalTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_TotalTokens"></a>

### TotalTokens


```csharp
public int? TotalTokens { get; }
```


Input plus output, when both are known.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L557)

## Methods

<a id="Vercel_AI_Operations_OperationUsage_AddImage_"></a>
<a id="Vercel_AI_Operations_OperationUsage_AddImage_Vercel_AI_Operations_OperationUsage_Vercel_AI_Operations_OperationUsage_"></a>

### AddImage(OperationUsage, OperationUsage)


```csharp
public static OperationUsage AddImage(OperationUsage left, OperationUsage right)
```


Adds two image usage values. A missing count stays missing until one side reports it.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `left` | [OperationUsage](./) |  |
| `right` | [OperationUsage](./) |  |

**Returns:** [OperationUsage](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L581)
