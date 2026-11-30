---
title: "LanguageModelCallType"
description: "Whether a call is a generate or a stream call. Maps to the type argument of transformParams."
editUrl: false
prev: false
next: false
sidebar:
  label: "LanguageModelCallType"
  hidden: true
---

<a id="Vercel_AI_LanguageModelCallType"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public enum LanguageModelCallType
```


Whether a call is a generate or a stream call. Maps to the `type` argument of `transformParams`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L15)

## Fields

<a id="Vercel_AI_LanguageModelCallType_Generate"></a>

### Generate


```csharp
Generate = 0
```


A `doGenerate` call.

**Value:** [LanguageModelCallType](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L18)

<a id="Vercel_AI_LanguageModelCallType_Stream"></a>

### Stream


```csharp
Stream = 1
```


A `doStream` call.

**Value:** [LanguageModelCallType](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L21)
