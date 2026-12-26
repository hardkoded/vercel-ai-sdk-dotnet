---
title: "KlingAIV4VideoContent"
description: "One content of a Kling 4.x request. Maps to KlingAIV4VideoContent."
editUrl: false
prev: false
next: false
sidebar:
  label: "KlingAIV4VideoContent"
  hidden: true
---

<a id="Vercel_AI_KlingAI_KlingAIV4VideoContent"></a>

Namespace: [Vercel.AI.KlingAI](/api/Vercel.AI.KlingAI/)


```csharp
public sealed class KlingAIV4VideoContent
```


One content of a Kling 4.x request. Maps to `KlingAIV4VideoContent`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L288)

## Properties

<a id="Vercel_AI_KlingAI_KlingAIV4VideoContent_ElementId_"></a>
<a id="Vercel_AI_KlingAI_KlingAIV4VideoContent_ElementId"></a>

### ElementId


```csharp
public string? ElementId { get; set; }
```


The id of an element content. Optional for a frame, image or video content.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L300)

<a id="Vercel_AI_KlingAI_KlingAIV4VideoContent_Id_"></a>
<a id="Vercel_AI_KlingAI_KlingAIV4VideoContent_Id"></a>

### Id


```csharp
public string? Id { get; set; }
```


The id that the prompt cites the content by.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L303)

<a id="Vercel_AI_KlingAI_KlingAIV4VideoContent_Text_"></a>
<a id="Vercel_AI_KlingAI_KlingAIV4VideoContent_Text"></a>

### Text


```csharp
public string? Text { get; set; }
```


The prompt text of a [Prompt](/api/Vercel.AI.KlingAI/KlingAIV4VideoContentType/#Vercel_AI_KlingAI_KlingAIV4VideoContentType_Prompt) content.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L294)

<a id="Vercel_AI_KlingAI_KlingAIV4VideoContent_Type_"></a>
<a id="Vercel_AI_KlingAI_KlingAIV4VideoContent_Type"></a>

### Type


```csharp
public KlingAIV4VideoContentType Type { get; set; }
```


The type of the content. It decides which of the other members are used.

**Value:** [KlingAIV4VideoContentType](/api/Vercel.AI.KlingAI/KlingAIV4VideoContentType/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L291)

<a id="Vercel_AI_KlingAI_KlingAIV4VideoContent_Url_"></a>
<a id="Vercel_AI_KlingAI_KlingAIV4VideoContent_Url"></a>

### Url


```csharp
public string? Url { get; set; }
```


The URL of a frame, image or video content.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L297)
