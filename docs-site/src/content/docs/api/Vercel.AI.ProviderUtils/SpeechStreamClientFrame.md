---
title: "SpeechStreamClientFrame"
description: "Server-side classification of a client text frame. Maps to SpeechStreamClientFrame."
editUrl: false
prev: false
next: false
sidebar:
  label: "SpeechStreamClientFrame"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class SpeechStreamClientFrame
```


Server-side classification of a client text frame. Maps to `SpeechStreamClientFrame`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L115)

## Properties

<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Delta_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Delta"></a>

### Delta


```csharp
public string? Delta { get; }
```


The text delta, when [Type](#Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Type) is `text-delta`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L142)

<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Frame_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Frame"></a>

### Frame


```csharp
public SpeechStreamStartFrame? Frame { get; }
```


The start frame, when [Type](#Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Type) is `start`.

**Value:** [SpeechStreamStartFrame](/api/Vercel.AI.ProviderUtils/SpeechStreamStartFrame/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L139)

<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Message_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Message"></a>

### Message


```csharp
public string? Message { get; }
```


Why the frame is invalid, when [Type](#Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Type) is `invalid`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L153)

<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_ProviderOptions_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }
```


Provider-specific options for the delta, when [Type](#Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Type) is `text-delta` and the frame carries any.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L148)

<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Type_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Type"></a>

### Type


```csharp
public string Type { get; }
```


`start`, `text-delta`, `text-done`, `invalid` (malformed JSON or a recognized frame with an invalid shape), or `unknown` (ignore for forward compatibility).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L136)

<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Voice_"></a>
<a id="Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Voice"></a>

### Voice


```csharp
public string? Voice { get; }
```


Voice that speaks the delta, when [Type](#Vercel_AI_ProviderUtils_SpeechStreamClientFrame_Type) is `text-delta` and the frame carries one.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SpeechStreamEnvelope.cs#L145)
