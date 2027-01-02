---
title: "OperationUsage"
description: "Token counts for a decision, extraction, embedding, transcription or translation call."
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


Token counts for a decision, extraction, embedding, transcription or translation call.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L523)

## Constructors

<a id="Vercel_AI_Operations_OperationUsage__ctor_"></a>
<a id="Vercel_AI_Operations_OperationUsage__ctor_System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__"></a>

### OperationUsage(double?, double?, double?, double?, double?, double?, double?, double?, double?, double?)


```csharp
public OperationUsage(double? inputTokens = null, double? outputTokens = null, double? totalTokens = null, double? tokens = null, double? seconds = null, double? inputAudioSeconds = null, double? inputAudioTokens = null, double? outputAudioTokens = null, double? inputTextTokens = null, double? outputTextTokens = null)
```


Creates usage. Unset counts stay null.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `inputTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `outputTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `totalTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `tokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `seconds` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `inputAudioSeconds` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `inputAudioTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `outputAudioTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `inputTextTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `outputTextTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L526)

## Properties

<a id="Vercel_AI_Operations_OperationUsage_InputAudioSeconds_"></a>
<a id="Vercel_AI_Operations_OperationUsage_InputAudioSeconds"></a>

### InputAudioSeconds


```csharp
public double? InputAudioSeconds { get; }
```


Seconds of input audio processed by a speech translation model, if reported.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L567)

<a id="Vercel_AI_Operations_OperationUsage_InputAudioTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_InputAudioTokens"></a>

### InputAudioTokens


```csharp
public double? InputAudioTokens { get; }
```


Input audio tokens of a speech translation model, if reported.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L570)

<a id="Vercel_AI_Operations_OperationUsage_InputTextTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_InputTextTokens"></a>

### InputTextTokens


```csharp
public double? InputTextTokens { get; }
```


Input text tokens of a speech translation model, if reported.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L576)

<a id="Vercel_AI_Operations_OperationUsage_InputTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_InputTokens"></a>

### InputTokens


```csharp
public double? InputTokens { get; }
```


Prompt tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L552)

<a id="Vercel_AI_Operations_OperationUsage_OutputAudioTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_OutputAudioTokens"></a>

### OutputAudioTokens


```csharp
public double? OutputAudioTokens { get; }
```


Output audio tokens of a speech translation model, if reported.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L573)

<a id="Vercel_AI_Operations_OperationUsage_OutputTextTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_OutputTextTokens"></a>

### OutputTextTokens


```csharp
public double? OutputTextTokens { get; }
```


Output text tokens of a speech translation model, if reported.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L579)

<a id="Vercel_AI_Operations_OperationUsage_OutputTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_OutputTokens"></a>

### OutputTokens


```csharp
public double? OutputTokens { get; }
```


Generated tokens.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L555)

<a id="Vercel_AI_Operations_OperationUsage_Seconds_"></a>
<a id="Vercel_AI_Operations_OperationUsage_Seconds"></a>

### Seconds


```csharp
public double? Seconds { get; }
```


Seconds of audio processed. Reported by streaming transcription.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L564)

<a id="Vercel_AI_Operations_OperationUsage_Tokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_Tokens"></a>

### Tokens


```csharp
public double? Tokens { get; }
```


Embedding token count. [NaN](https://learn.microsoft.com/dotnet/api/system.double.nan) when the provider omitted usage.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L561)

<a id="Vercel_AI_Operations_OperationUsage_TotalTokens_"></a>
<a id="Vercel_AI_Operations_OperationUsage_TotalTokens"></a>

### TotalTokens


```csharp
public double? TotalTokens { get; }
```


Input plus output, when both are known.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L558)
