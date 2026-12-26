---
title: "OpenAIVideoReadOutput"
description: "The result of a video_read call. Maps to OpenAIVideoReadOutput."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIVideoReadOutput"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutput"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIVideoReadOutput
```


The result of a `video_read` call. Maps to `OpenAIVideoReadOutput`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L146)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutput_Execution_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutput_Execution"></a>

### Execution


```csharp
public string? Execution { get; set; }
```


`server` or `client`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L152)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutput_Output_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutput_Output"></a>

### Output


```csharp
public OpenAIVideoReadOutputValue? Output { get; set; }
```


The output.

**Value:** [OpenAIVideoReadOutputValue](/api/Vercel.AI.OpenAI/OpenAIVideoReadOutputValue/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L158)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutput_Status_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutput_Status"></a>

### Status


```csharp
public string? Status { get; set; }
```


Status of a `read` result. Always `completed`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L155)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutput_Type_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutput_Type"></a>

### Type


```csharp
public string Type { get; set; }
```


`metadata` or `read`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L149)
