---
title: "OpenAIComputerScreenshot"
description: "A screenshot of the computer tool. It needs ImageUrl or FileId."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIComputerScreenshot"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIComputerScreenshot"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIComputerScreenshot
```


A screenshot of the computer tool. It needs [ImageUrl](#Vercel_AI_OpenAI_OpenAIComputerScreenshot_ImageUrl) or [FileId](#Vercel_AI_OpenAI_OpenAIComputerScreenshot_FileId).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L207)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIComputerScreenshot_Detail_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerScreenshot_Detail"></a>

### Detail


```csharp
public string? Detail { get; set; }
```


Image detail: `auto`, `low`, `high`, or `original`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L219)

<a id="Vercel_AI_OpenAI_OpenAIComputerScreenshot_FileId_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerScreenshot_FileId"></a>

### FileId


```csharp
public string? FileId { get; set; }
```


Id of an uploaded screenshot file.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L216)

<a id="Vercel_AI_OpenAI_OpenAIComputerScreenshot_ImageUrl_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerScreenshot_ImageUrl"></a>

### ImageUrl


```csharp
public string? ImageUrl { get; set; }
```


URL of the screenshot, such as a data URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L213)

<a id="Vercel_AI_OpenAI_OpenAIComputerScreenshot_Type_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerScreenshot_Type"></a>

### Type


```csharp
public string Type { get; set; }
```


The output type: `computer_screenshot`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L210)
