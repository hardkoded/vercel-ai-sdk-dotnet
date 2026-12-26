---
title: "OpenAIWebSearchPreviewOutput"
description: "The output of the web_search_preview tool. Read it with GetOutput<OpenAIWebSearchPreviewOutput>() on a tool result that is not an error. Maps to webSearchPre..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIWebSearchPreviewOutput"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewOutput"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIWebSearchPreviewOutput
```


The output of the `web_search_preview` tool. Read it with `GetOutput<OpenAIWebSearchPreviewOutput>()`
on a tool result that is not an error. Maps to `webSearchPreviewOutputSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearchPreview.cs#L36)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewOutput_Action_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewOutput_Action"></a>

### Action


```csharp
[JsonPropertyName("action")]
public OpenAIWebSearchPreviewAction? Action { get; set; }
```


What the model did in this call.

**Value:** [OpenAIWebSearchPreviewAction](/api/Vercel.AI.OpenAI/OpenAIWebSearchPreviewAction/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearchPreview.cs#L39)
