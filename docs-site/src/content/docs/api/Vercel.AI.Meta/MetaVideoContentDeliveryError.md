---
title: "MetaVideoContentDeliveryError"
description: "Thrown when a Meta video job finished (status: completed) but downloading the MP4 from /v1/videos/{video_id}/content failed. A retryable failure (429/5xx) is..."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaVideoContentDeliveryError"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaVideoContentDeliveryError : ApiException, ISerializable
```


Thrown when a Meta video job finished (`status: completed`) but downloading the MP4 from
`/v1/videos/{video_id}/content` failed. A retryable failure (`429`/`5xx`) is still retried as a status check
without creating the job again, and the completed job's metadata stays available if delivery fails for good.
Maps to `MetaVideoContentDeliveryError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/) → [ApiException](/api/Vercel.AI.Provider/ApiException/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L190)

## Constructors

<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError__ctor_"></a>
<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError__ctor_System_String_Vercel_AI_Meta_MetaVideoJobMetadata_System_String_System_String_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_String_System_Boolean_System_Object_System_Exception_"></a>

### `MetaVideoContentDeliveryError(string, MetaVideoJobMetadata, string, string, int?, IReadOnlyDictionary<string, string>?, string?, bool, object?, Exception?)`


```csharp
public MetaVideoContentDeliveryError(string videoId, MetaVideoJobMetadata videoMetadata, string message, string url, int? statusCode = null, IReadOnlyDictionary<string, string>? responseHeaders = null, string? responseBody = null, bool isRetryable = false, object? data = null, Exception? cause = null)
```


Creates the error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `videoId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `videoMetadata` | [MetaVideoJobMetadata](/api/Vercel.AI.Meta/MetaVideoJobMetadata/) |  |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `statusCode` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `responseHeaders` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `responseBody` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `isRetryable` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `data` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |
| `cause` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L193)

## Properties

<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError_Code_"></a>
<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError_Code"></a>

### Code


```csharp
public string Code { get; }
```


Always `content_unavailable`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L239)

<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError_ErrorName_"></a>
<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError_ErrorName"></a>

### ErrorName


```csharp
public string ErrorName { get; }
```


Upstream error name. Maps to `MetaVideoContentDeliveryError.name`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L236)

<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError_ProviderMetadata_"></a>
<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public MetaVideoProviderMetadata ProviderMetadata { get; }
```


The `providerMetadata.meta` the job would have returned.

**Value:** [MetaVideoProviderMetadata](/api/Vercel.AI.Meta/MetaVideoProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L248)

<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError_VideoId_"></a>
<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError_VideoId"></a>

### VideoId


```csharp
public string VideoId { get; }
```


Id of the completed video.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L242)

<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError_VideoMetadata_"></a>
<a id="Vercel_AI_Meta_MetaVideoContentDeliveryError_VideoMetadata"></a>

### VideoMetadata


```csharp
public MetaVideoJobMetadata VideoMetadata { get; }
```


Metadata of the completed job.

**Value:** [MetaVideoJobMetadata](/api/Vercel.AI.Meta/MetaVideoJobMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L245)
