---
title: "UploadFileResult"
description: "Result of UploadFileAsync(UploadFileRequest, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "UploadFileResult"
  hidden: true
---

<a id="Vercel_AI_Operations_UploadFileResult"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class UploadFileResult
```


Result of [UploadFileAsync(UploadFileRequest, CancellationToken)](/api/Vercel.AI.Operations/UploadFile/#Vercel_AI_Operations_UploadFile_UploadFileAsync_Vercel_AI_Operations_UploadFileRequest_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L162)

## Constructors

<a id="Vercel_AI_Operations_UploadFileResult__ctor_"></a>
<a id="Vercel_AI_Operations_UploadFileResult__ctor_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_String_System_String_System_Nullable_System_Double__System_Nullable_System_DateTime__System_Nullable_System_DateTime__System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_Vercel_AI_Operations_OperationWarning__"></a>

### `UploadFileResult(IReadOnlyDictionary<string, string>, string?, string?, double?, DateTime?, DateTime?, JsonElement?, IReadOnlyList<OperationWarning>)`


```csharp
public UploadFileResult(IReadOnlyDictionary<string, string> providerReference, string? mediaType, string? filename, double? byteSize, DateTime? createdAt, DateTime? expiresAt, JsonElement? providerMetadata, IReadOnlyList<OperationWarning> warnings)
```


Creates an upload result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerReference` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `filename` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `byteSize` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `createdAt` | [DateTime?](https://learn.microsoft.com/dotnet/api/system.datetime) |  |
| `expiresAt` | [DateTime?](https://learn.microsoft.com/dotnet/api/system.datetime) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `warnings` | [IReadOnlyList&lt;OperationWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L165)

## Properties

<a id="Vercel_AI_Operations_UploadFileResult_ByteSize_"></a>
<a id="Vercel_AI_Operations_UploadFileResult_ByteSize"></a>

### ByteSize


```csharp
public double? ByteSize { get; }
```


Byte size.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L196)

<a id="Vercel_AI_Operations_UploadFileResult_CreatedAt_"></a>
<a id="Vercel_AI_Operations_UploadFileResult_CreatedAt"></a>

### CreatedAt


```csharp
public DateTime? CreatedAt { get; }
```


Creation time.

**Value:** [DateTime?](https://learn.microsoft.com/dotnet/api/system.datetime)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L199)

<a id="Vercel_AI_Operations_UploadFileResult_ExpiresAt_"></a>
<a id="Vercel_AI_Operations_UploadFileResult_ExpiresAt"></a>

### ExpiresAt


```csharp
public DateTime? ExpiresAt { get; }
```


Expiry time.

**Value:** [DateTime?](https://learn.microsoft.com/dotnet/api/system.datetime)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L202)

<a id="Vercel_AI_Operations_UploadFileResult_Filename_"></a>
<a id="Vercel_AI_Operations_UploadFileResult_Filename"></a>

### Filename


```csharp
public string? Filename { get; }
```


Filename.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L193)

<a id="Vercel_AI_Operations_UploadFileResult_MediaType_"></a>
<a id="Vercel_AI_Operations_UploadFileResult_MediaType"></a>

### MediaType


```csharp
public string? MediaType { get; }
```


Media type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L190)

<a id="Vercel_AI_Operations_UploadFileResult_ProviderMetadata_"></a>
<a id="Vercel_AI_Operations_UploadFileResult_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider metadata.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L205)

<a id="Vercel_AI_Operations_UploadFileResult_ProviderReference_"></a>
<a id="Vercel_AI_Operations_UploadFileResult_ProviderReference"></a>

### ProviderReference


```csharp
public IReadOnlyDictionary<string, string> ProviderReference { get; }
```


Maps a provider name, such as `openai`, to the file id at that provider.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L187)

<a id="Vercel_AI_Operations_UploadFileResult_Warnings_"></a>
<a id="Vercel_AI_Operations_UploadFileResult_Warnings"></a>

### Warnings


```csharp
public IReadOnlyList<OperationWarning> Warnings { get; }
```


Warnings.

**Value:** [IReadOnlyList&lt;OperationWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L208)
