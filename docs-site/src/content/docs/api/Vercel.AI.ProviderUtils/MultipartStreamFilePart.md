---
title: "MultipartStreamFilePart"
description: "A file. Maps to { type: 'file' }. The content is a Stream or a byte array."
editUrl: false
prev: false
next: false
sidebar:
  label: "MultipartStreamFilePart"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class MultipartStreamFilePart : MultipartStreamPart
```


A file. Maps to `{ type: 'file' }`. The content is a [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream) or a byte array.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [MultipartStreamPart](/api/Vercel.AI.ProviderUtils/MultipartStreamPart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L43)

## Constructors

<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart__ctor_System_String_System_Byte___System_String_System_String_"></a>

### MultipartStreamFilePart(string, byte[], string?, string?)


```csharp
public MultipartStreamFilePart(string name, byte[] content, string? filename = null, string? mediaType = null)
```


Creates a file part from bytes.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `content` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |
| `filename` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L60)

<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart__ctor_System_String_System_IO_Stream_System_String_System_String_"></a>

### MultipartStreamFilePart(string, Stream, string?, string?)


```csharp
public MultipartStreamFilePart(string name, Stream content, string? filename = null, string? mediaType = null)
```


Creates a file part from a stream. The part takes ownership of it.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `content` | [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream) |  |
| `filename` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L46)

## Properties

<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart_Bytes_"></a>
<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart_Bytes"></a>

### Bytes


```csharp
public byte[]? Bytes { get; }
```


The content, when it is bytes.

**Value:** [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L83)

<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart_Filename_"></a>
<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart_Filename"></a>

### Filename


```csharp
public string? Filename { get; }
```


The file name. `blob` is sent when it is `null`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L74)

<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart_MediaType_"></a>
<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart_MediaType"></a>

### MediaType


```csharp
public string? MediaType { get; }
```


The media type. `application/octet-stream` is sent when it is `null`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L77)

<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart_Stream_"></a>
<a id="Vercel_AI_ProviderUtils_MultipartStreamFilePart_Stream"></a>

### Stream


```csharp
public Stream? Stream { get; }
```


The content, when it is a stream.

**Value:** [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L80)
