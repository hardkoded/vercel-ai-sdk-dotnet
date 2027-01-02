---
title: "OpenAIFileMetadata"
description: "Metadata returned by the OpenAI Files API."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIFileMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIFileMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIFileMetadata
```


Metadata returned by the OpenAI Files API.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L28)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_Bytes_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_Bytes"></a>

### Bytes


```csharp
public double? Bytes { get; }
```


Size in bytes.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L64)

<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_CreatedAt_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_CreatedAt"></a>

### CreatedAt


```csharp
public DateTimeOffset? CreatedAt { get; }
```


Creation time. Null when the response omits it or it is outside the [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset) range.

**Value:** [DateTimeOffset?](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L67)

<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_ExpiresAt_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_ExpiresAt"></a>

### ExpiresAt


```csharp
public DateTimeOffset? ExpiresAt { get; }
```


Expiry time. Null when the upload has none or it is outside the [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset) range.

**Value:** [DateTimeOffset?](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L73)

<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_Filename_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_Filename"></a>

### Filename


```csharp
public string? Filename { get; }
```


File name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L58)

<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_Id_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_Id"></a>

### Id


```csharp
public string Id { get; }
```


File id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L55)

<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_ProviderMetadata_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement ProviderMetadata { get; }
```


Upstream's `toFileMetadata` under the `openai` key. Absent fields are omitted.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L82)

<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_ProviderReference_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_ProviderReference"></a>

### ProviderReference


```csharp
public IReadOnlyDictionary<string, string> ProviderReference { get; }
```


Provider reference, `{ openai: id }`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L76)

<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_Purpose_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_Purpose"></a>

### Purpose


```csharp
public string? Purpose { get; }
```


Upload purpose.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L61)

<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_Status_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileMetadata_Status"></a>

### Status


```csharp
public string? Status { get; }
```


Provider status.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L70)
