---
title: "GoogleFiles"
description: "Gemini Files API. Uploads a file with the resumable protocol and waits until it is ACTIVE. Maps to GoogleFiles in google-files.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleFiles"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleFiles"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleFiles : IFileStore, IFileStore
```


Gemini Files API. Uploads a file with the resumable protocol and waits until it is `ACTIVE`.
Maps to `GoogleFiles` in `google-files.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IFileStore](/api/Vercel.AI.Operations/IFileStore/), [IFileStore](/api/Vercel.AI.Provider/IFileStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFiles.cs#L21)

## Properties

<a id="Vercel_AI_Google_GoogleFiles_Provider_"></a>
<a id="Vercel_AI_Google_GoogleFiles_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFiles.cs#L36)

<a id="Vercel_AI_Google_GoogleFiles_SpecificationVersion_"></a>
<a id="Vercel_AI_Google_GoogleFiles_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFiles.cs#L33)

## Methods

<a id="Vercel_AI_Google_GoogleFiles_UploadFileAsync_"></a>
<a id="Vercel_AI_Google_GoogleFiles_UploadFileAsync_System_String_System_Byte___System_String_System_Threading_CancellationToken_"></a>

### UploadFileAsync(string, byte[], string, CancellationToken)


```csharp
public Task<UploadedFile> UploadFileAsync(string fileName, byte[] data, string mediaType, CancellationToken cancellationToken)
```


Uploads a file.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `fileName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `data` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;UploadedFile&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFiles.cs#L39)

<a id="Vercel_AI_Google_GoogleFiles_UploadFileAsync_Vercel_AI_Operations_UploadFileCall_System_Threading_CancellationToken_"></a>

### UploadFileAsync(UploadFileCall, CancellationToken)


```csharp
public Task<UploadFileModelResult> UploadFileAsync(UploadFileCall call, CancellationToken cancellationToken)
```


Uploads a file. Stream data is rejected with [UnsupportedFunctionalityException](/api/Vercel.AI.Operations/UnsupportedFunctionalityException/) and the stream is cancelled.
Maps to `uploadFile`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [UploadFileCall](/api/Vercel.AI.Operations/UploadFileCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;UploadFileModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFiles.cs#L65)
