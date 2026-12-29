---
title: "GeneratedReasoningFileUrl"
description: "A reasoning file that still points at a URL. Maps to a V4 reasoning-file part with URL data. Generation downloads it into a GeneratedReasoningFile."
editUrl: false
prev: false
next: false
sidebar:
  label: "GeneratedReasoningFileUrl"
  hidden: true
---

<a id="Vercel_AI_GenerateText_GeneratedReasoningFileUrl"></a>

Namespace: [Vercel.AI.GenerateText](/api/Vercel.AI.GenerateText/)


```csharp
public sealed class GeneratedReasoningFileUrl : GeneratedContent
```


A reasoning file that still points at a URL. Maps to a V4 `reasoning-file` part with URL data. Generation downloads it
into a [GeneratedReasoningFile](/api/Vercel.AI.Provider/GeneratedReasoningFile/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GeneratedContent](/api/Vercel.AI.Provider/GeneratedContent/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/DownloadUrl.cs#L36)

## Constructors

<a id="Vercel_AI_GenerateText_GeneratedReasoningFileUrl__ctor_"></a>
<a id="Vercel_AI_GenerateText_GeneratedReasoningFileUrl__ctor_System_Uri_System_String_System_Nullable_System_Text_Json_JsonElement__"></a>

### GeneratedReasoningFileUrl(Uri, string, JsonElement?)


```csharp
public GeneratedReasoningFileUrl(Uri url, string mediaType, JsonElement? providerMetadata = null)
```


Creates a URL-backed reasoning file.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/DownloadUrl.cs#L39)

## Properties

<a id="Vercel_AI_GenerateText_GeneratedReasoningFileUrl_MediaType_"></a>
<a id="Vercel_AI_GenerateText_GeneratedReasoningFileUrl_MediaType"></a>

### MediaType


```csharp
public string MediaType { get; }
```


IANA media type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/DownloadUrl.cs#L55)

<a id="Vercel_AI_GenerateText_GeneratedReasoningFileUrl_ProviderMetadata_"></a>
<a id="Vercel_AI_GenerateText_GeneratedReasoningFileUrl_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider metadata for this file, keyed by provider name.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/DownloadUrl.cs#L58)

<a id="Vercel_AI_GenerateText_GeneratedReasoningFileUrl_Url_"></a>
<a id="Vercel_AI_GenerateText_GeneratedReasoningFileUrl_Url"></a>

### Url


```csharp
public Uri Url { get; }
```


File URL.

**Value:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/DownloadUrl.cs#L52)
