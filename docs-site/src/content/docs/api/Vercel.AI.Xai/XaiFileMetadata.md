---
title: "XaiFileMetadata"
description: "Metadata stored under providerMetadata.xai. A field is null when the response did not return it."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiFileMetadata"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiFileMetadata"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiFileMetadata
```


Metadata stored under `providerMetadata.xai`. A field is null when the response did not return it.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFiles.cs#L51)

## Constructors

<a id="Vercel_AI_Xai_XaiFileMetadata__ctor_"></a>
<a id="Vercel_AI_Xai_XaiFileMetadata__ctor_System_String_System_String_System_Nullable_System_Double__System_Nullable_System_Double__System_String_System_Nullable_System_Double__"></a>

### XaiFileMetadata(string?, string?, double?, double?, string?, double?)


```csharp
public XaiFileMetadata(string? fileName, string? purpose, double? bytes, double? createdAt, string? status, double? expiresAt)
```


Creates metadata from the fields the response returned.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `fileName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `purpose` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `bytes` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `createdAt` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `status` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `expiresAt` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFiles.cs#L54)

## Properties

<a id="Vercel_AI_Xai_XaiFileMetadata_Bytes_"></a>
<a id="Vercel_AI_Xai_XaiFileMetadata_Bytes"></a>

### Bytes


```csharp
public double? Bytes { get; }
```


`bytes` from the response.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFiles.cs#L78)

<a id="Vercel_AI_Xai_XaiFileMetadata_CreatedAt_"></a>
<a id="Vercel_AI_Xai_XaiFileMetadata_CreatedAt"></a>

### CreatedAt


```csharp
public double? CreatedAt { get; }
```


`created_at` from the response, in unix seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFiles.cs#L81)

<a id="Vercel_AI_Xai_XaiFileMetadata_ExpiresAt_"></a>
<a id="Vercel_AI_Xai_XaiFileMetadata_ExpiresAt"></a>

### ExpiresAt


```csharp
public double? ExpiresAt { get; }
```


`expires_at` from the response, in unix seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFiles.cs#L87)

<a id="Vercel_AI_Xai_XaiFileMetadata_FileName_"></a>
<a id="Vercel_AI_Xai_XaiFileMetadata_FileName"></a>

### FileName


```csharp
public string? FileName { get; }
```


`filename` from the response.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFiles.cs#L72)

<a id="Vercel_AI_Xai_XaiFileMetadata_Purpose_"></a>
<a id="Vercel_AI_Xai_XaiFileMetadata_Purpose"></a>

### Purpose


```csharp
public string? Purpose { get; }
```


`purpose` from the response.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFiles.cs#L75)

<a id="Vercel_AI_Xai_XaiFileMetadata_Status_"></a>
<a id="Vercel_AI_Xai_XaiFileMetadata_Status"></a>

### Status


```csharp
public string? Status { get; }
```


`status` from the response.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFiles.cs#L84)
