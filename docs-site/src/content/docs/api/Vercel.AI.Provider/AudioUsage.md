---
title: "AudioUsage"
description: "Numeric usage from a speech or transcription call. A count stays unset when the provider does not report that unit."
editUrl: false
prev: false
next: false
sidebar:
  label: "AudioUsage"
  hidden: true
---

<a id="Vercel_AI_Provider_AudioUsage"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public sealed class AudioUsage
```


Numeric usage from a speech or transcription call.
A count stays unset when the provider does not report that unit.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L384)

## Constructors

<a id="Vercel_AI_Provider_AudioUsage__ctor_"></a>
<a id="Vercel_AI_Provider_AudioUsage__ctor_System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Double__"></a>

### AudioUsage(double?, double?, double?, double?, double?)


```csharp
public AudioUsage(double? characters = null, double? seconds = null, double? inputTokens = null, double? outputTokens = null, double? totalTokens = null)
```


Creates usage. Counts that the provider did not report stay null.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `characters` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `seconds` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `inputTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `outputTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `totalTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L387)

## Properties

<a id="Vercel_AI_Provider_AudioUsage_Characters_"></a>
<a id="Vercel_AI_Provider_AudioUsage_Characters"></a>

### Characters


```csharp
public double? Characters { get; }
```


Character count, when the provider reports one.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L403)

<a id="Vercel_AI_Provider_AudioUsage_InputTokens_"></a>
<a id="Vercel_AI_Provider_AudioUsage_InputTokens"></a>

### InputTokens


```csharp
public double? InputTokens { get; }
```


Prompt tokens, when the provider reports them.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L409)

<a id="Vercel_AI_Provider_AudioUsage_OutputTokens_"></a>
<a id="Vercel_AI_Provider_AudioUsage_OutputTokens"></a>

### OutputTokens


```csharp
public double? OutputTokens { get; }
```


Generated tokens, when the provider reports them.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L412)

<a id="Vercel_AI_Provider_AudioUsage_Seconds_"></a>
<a id="Vercel_AI_Provider_AudioUsage_Seconds"></a>

### Seconds


```csharp
public double? Seconds { get; }
```


Duration in seconds, when the provider reports one.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L406)

<a id="Vercel_AI_Provider_AudioUsage_TotalTokens_"></a>
<a id="Vercel_AI_Provider_AudioUsage_TotalTokens"></a>

### TotalTokens


```csharp
public double? TotalTokens { get; }
```


Input plus output tokens, when the provider reports them.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L415)
