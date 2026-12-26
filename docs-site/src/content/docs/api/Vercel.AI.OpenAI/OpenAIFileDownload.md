---
title: "OpenAIFileDownload"
description: "Result of DownloadAsync(OpenAIFileReference, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIFileDownload"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIFileDownload"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIFileDownload
```


Result of [DownloadAsync(OpenAIFileReference, CancellationToken)](/api/Vercel.AI.OpenAI/OpenAIFileStore/#Vercel_AI_OpenAI_OpenAIFileStore_DownloadAsync_Vercel_AI_OpenAI_OpenAIFileReference_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L120)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIFileDownload_Content_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileDownload_Content"></a>

### Content


```csharp
public Stream Content { get; }
```


File contents. Dispose it to release the response.

**Value:** [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L129)

<a id="Vercel_AI_OpenAI_OpenAIFileDownload_MediaType_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileDownload_MediaType"></a>

### MediaType


```csharp
public string? MediaType { get; }
```


Content type with parameters removed. Null when the response has none.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L132)
