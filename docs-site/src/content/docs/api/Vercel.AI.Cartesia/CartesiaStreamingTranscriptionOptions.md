---
title: "CartesiaStreamingTranscriptionOptions"
description: "Options for realtime Ink 2 transcription over WebSocket. Maps to streaming of CartesiaTranscriptionModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "CartesiaStreamingTranscriptionOptions"
  hidden: true
---

<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions"></a>

Namespace: [Vercel.AI.Cartesia](/api/Vercel.AI.Cartesia/)


```csharp
public sealed class CartesiaStreamingTranscriptionOptions
```


Options for realtime Ink 2 transcription over WebSocket. Maps to `streaming` of `CartesiaTranscriptionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L41)

## Properties

<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_Encoding_"></a>
<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_Encoding"></a>

### Encoding


```csharp
public CartesiaStreamingEncoding? Encoding { get; set; }
```


Raw audio encoding sent to Ink 2. Defaults to the encoding inferred from the input audio format.

**Value:** `CartesiaStreamingEncoding?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L44)

<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_Keyterms_"></a>
<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_Keyterms"></a>

### Keyterms


```csharp
public IReadOnlyList<string>? Keyterms { get; set; }
```


Words or phrases the model should favor, such as product names or jargon. Up to 100 terms and 1200 characters
in total.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L56)

<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_TurnDetection_"></a>
<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_TurnDetection"></a>

### TurnDetection


```csharp
public bool? TurnDetection { get; set; }
```


Uses Cartesia's native turn detection endpoint. Defaults to true. Disable it to finalize the transcript only
when the audio stream ends.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L50)

<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_TurnEagerEndThreshold_"></a>
<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_TurnEagerEndThreshold"></a>

### TurnEagerEndThreshold


```csharp
public double? TurnEagerEndThreshold { get; set; }
```


Turn detection: an early end of turn is signaled when the likelihood that the user is speaking falls below this value.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L62)

<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_TurnEndThreshold_"></a>
<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_TurnEndThreshold"></a>

### TurnEndThreshold


```csharp
public double? TurnEndThreshold { get; set; }
```


Turn detection: the turn ends when the likelihood that the user is speaking falls below this value.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L65)

<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_TurnEndTimeoutMs_"></a>
<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_TurnEndTimeoutMs"></a>

### TurnEndTimeoutMs


```csharp
public int? TurnEndTimeoutMs { get; set; }
```


Turn detection: the longest time in milliseconds to wait after the user stops speaking before the turn ends.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L68)

<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_TurnStartThreshold_"></a>
<a id="Vercel_AI_Cartesia_CartesiaStreamingTranscriptionOptions_TurnStartThreshold"></a>

### TurnStartThreshold


```csharp
public double? TurnStartThreshold { get; set; }
```


Turn detection: the turn starts when the likelihood that the user is speaking rises above this value.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L59)
