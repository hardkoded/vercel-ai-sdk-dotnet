---
title: "MetaVideoJobMetadata"
description: "Metadata of one Meta video job. Maps to MetaVideoJobMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaVideoJobMetadata"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaVideoJobMetadata"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public class MetaVideoJobMetadata
```


Metadata of one Meta video job. Maps to `MetaVideoJobMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [MetaVideoProviderMetadata](/api/Vercel.AI.Meta/MetaVideoProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L51)

## Properties

<a id="Vercel_AI_Meta_MetaVideoJobMetadata_CompletedAt_"></a>
<a id="Vercel_AI_Meta_MetaVideoJobMetadata_CompletedAt"></a>

### CompletedAt


```csharp
public double? CompletedAt { get; init; }
```


Completion time, in Unix seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L69)

<a id="Vercel_AI_Meta_MetaVideoJobMetadata_CreatedAt_"></a>
<a id="Vercel_AI_Meta_MetaVideoJobMetadata_CreatedAt"></a>

### CreatedAt


```csharp
public double? CreatedAt { get; init; }
```


Creation time, in Unix seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L66)

<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Error_"></a>
<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Error"></a>

### Error


```csharp
public MetaVideoErrorMetadata? Error { get; init; }
```


The job error, for a failed job.

**Value:** [MetaVideoErrorMetadata](/api/Vercel.AI.Meta/MetaVideoErrorMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L81)

<a id="Vercel_AI_Meta_MetaVideoJobMetadata_HasPreviousVideo_"></a>
<a id="Vercel_AI_Meta_MetaVideoJobMetadata_HasPreviousVideo"></a>

### HasPreviousVideo


```csharp
public bool HasPreviousVideo { get; init; }
```


Whether the request continued a previous video.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L75)

<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Id_"></a>
<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Id"></a>

### Id


```csharp
public string Id { get; init; }
```


Video id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L54)

<a id="Vercel_AI_Meta_MetaVideoJobMetadata_ReferenceVideoCount_"></a>
<a id="Vercel_AI_Meta_MetaVideoJobMetadata_ReferenceVideoCount"></a>

### ReferenceVideoCount


```csharp
public int ReferenceVideoCount { get; init; }
```


How many reference videos the request carried.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L72)

<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Seconds_"></a>
<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Seconds"></a>

### Seconds


```csharp
public long? Seconds { get; init; }
```


Length of the video in seconds.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L60)

<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Size_"></a>
<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Size"></a>

### Size


```csharp
public string? Size { get; init; }
```


Frame size, such as `1280x720`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L63)

<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Status_"></a>
<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Status"></a>

### Status


```csharp
public string? Status { get; init; }
```


Job status.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L57)

<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Usage_"></a>
<a id="Vercel_AI_Meta_MetaVideoJobMetadata_Usage"></a>

### Usage


```csharp
public MetaVideoUsageMetadata? Usage { get; init; }
```


Usage, when Meta reported a valid one.

**Value:** [MetaVideoUsageMetadata](/api/Vercel.AI.Meta/MetaVideoUsageMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L78)
