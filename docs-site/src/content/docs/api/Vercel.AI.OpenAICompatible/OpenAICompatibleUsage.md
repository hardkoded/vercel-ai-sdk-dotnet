---
title: "OpenAICompatibleUsage"
description: "Chat usage plus prediction-token counts stored as provider metadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAICompatibleUsage"
  hidden: true
---

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleUsage"></a>

Namespace: [Vercel.AI.OpenAICompatible](/api/Vercel.AI.OpenAICompatible/)


```csharp
public sealed class OpenAICompatibleUsage
```


Chat usage plus prediction-token counts stored as provider metadata.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleChat.cs#L420)

## Constructors

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleUsage__ctor_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleUsage__ctor_Vercel_AI_Provider_LanguageModelUsage_System_Nullable_System_Double__System_Nullable_System_Double__"></a>

### OpenAICompatibleUsage(LanguageModelUsage, double?, double?)


```csharp
public OpenAICompatibleUsage(LanguageModelUsage usage, double? acceptedPredictionTokens, double? rejectedPredictionTokens)
```


Creates converted usage.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `usage` | [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/) |  |
| `acceptedPredictionTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `rejectedPredictionTokens` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleChat.cs#L426)

## Properties

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleUsage_AcceptedPredictionTokens_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleUsage_AcceptedPredictionTokens"></a>

### AcceptedPredictionTokens


```csharp
public double? AcceptedPredictionTokens { get; }
```


Accepted prediction tokens, when reported.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleChat.cs#L441)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleUsage_Missing_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleUsage_Missing"></a>

### Missing


```csharp
public static OpenAICompatibleUsage Missing { get; }
```


Usage when the provider omitted the object.

**Value:** [OpenAICompatibleUsage](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleChat.cs#L423)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleUsage_RejectedPredictionTokens_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleUsage_RejectedPredictionTokens"></a>

### RejectedPredictionTokens


```csharp
public double? RejectedPredictionTokens { get; }
```


Rejected prediction tokens, when reported.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleChat.cs#L444)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleUsage_Usage_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleUsage_Usage"></a>

### Usage


```csharp
public LanguageModelUsage Usage { get; }
```


Token counts.

**Value:** [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleChat.cs#L438)
