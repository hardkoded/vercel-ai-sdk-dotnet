---
title: "UploadFileModelResult"
description: "Provider upload result."
editUrl: false
prev: false
next: false
sidebar:
  label: "UploadFileModelResult"
  hidden: true
---

<a id="Vercel_AI_Operations_UploadFileModelResult"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class UploadFileModelResult
```


Provider upload result.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L89)

## Constructors

<a id="Vercel_AI_Operations_UploadFileModelResult__ctor_"></a>
<a id="Vercel_AI_Operations_UploadFileModelResult__ctor_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_String_System_String_System_Nullable_System_Double__System_Nullable_System_DateTime__System_Nullable_System_DateTime__System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_Vercel_AI_Operations_OperationWarning__"></a>

### `UploadFileModelResult(IReadOnlyDictionary<string, string>, string?, string?, double?, DateTime?, DateTime?, JsonElement?, IReadOnlyList<OperationWarning>?)`


```csharp
public UploadFileModelResult(IReadOnlyDictionary<string, string> providerReference, string? mediaType = null, string? filename = null, double? byteSize = null, DateTime? createdAt = null, DateTime? expiresAt = null, JsonElement? providerMetadata = null, IReadOnlyList<OperationWarning>? warnings = null)
```


Creates a provider result.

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L92)

## Properties

<a id="Vercel_AI_Operations_UploadFileModelResult_ByteSize_"></a>
<a id="Vercel_AI_Operations_UploadFileModelResult_ByteSize"></a>

### ByteSize


```csharp
public double? ByteSize { get; }
```


Byte size.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L123)

<a id="Vercel_AI_Operations_UploadFileModelResult_CreatedAt_"></a>
<a id="Vercel_AI_Operations_UploadFileModelResult_CreatedAt"></a>

### CreatedAt


```csharp
public DateTime? CreatedAt { get; }
```


Creation time.

**Value:** [DateTime?](https://learn.microsoft.com/dotnet/api/system.datetime)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L126)

<a id="Vercel_AI_Operations_UploadFileModelResult_ExpiresAt_"></a>
<a id="Vercel_AI_Operations_UploadFileModelResult_ExpiresAt"></a>

### ExpiresAt


```csharp
public DateTime? ExpiresAt { get; }
```


Expiry time.

**Value:** [DateTime?](https://learn.microsoft.com/dotnet/api/system.datetime)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L129)

<a id="Vercel_AI_Operations_UploadFileModelResult_Filename_"></a>
<a id="Vercel_AI_Operations_UploadFileModelResult_Filename"></a>

### Filename


```csharp
public string? Filename { get; }
```


Filename reported by the provider.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L120)

<a id="Vercel_AI_Operations_UploadFileModelResult_MediaType_"></a>
<a id="Vercel_AI_Operations_UploadFileModelResult_MediaType"></a>

### MediaType


```csharp
public string? MediaType { get; }
```


Media type reported by the provider.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L117)

<a id="Vercel_AI_Operations_UploadFileModelResult_ProviderMetadata_"></a>
<a id="Vercel_AI_Operations_UploadFileModelResult_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider metadata.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L132)

<a id="Vercel_AI_Operations_UploadFileModelResult_ProviderReference_"></a>
<a id="Vercel_AI_Operations_UploadFileModelResult_ProviderReference"></a>

### ProviderReference


```csharp
public IReadOnlyDictionary<string, string> ProviderReference { get; }
```


Maps a provider name, such as `openai`, to the file id at that provider.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L114)

<a id="Vercel_AI_Operations_UploadFileModelResult_Warnings_"></a>
<a id="Vercel_AI_Operations_UploadFileModelResult_Warnings"></a>

### Warnings


```csharp
public IReadOnlyList<OperationWarning> Warnings { get; }
```


Warnings.

**Value:** [IReadOnlyList&lt;OperationWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L135)
