---
title: "GoogleGeneratedFile"
description: "A generated file. Files the model marks as thoughts are GeneratedReasoningFile instead."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleGeneratedFile"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleGeneratedFile"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleGeneratedFile : GeneratedFile
```


A generated file. Files the model marks as thoughts are [GeneratedReasoningFile](/api/Vercel.AI.Provider/GeneratedReasoningFile/) instead.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GeneratedContent](/api/Vercel.AI.Provider/GeneratedContent/) → [GeneratedFile](/api/Vercel.AI.Provider/GeneratedFile/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleResponse.cs#L789)

## Constructors

<a id="Vercel_AI_Google_GoogleGeneratedFile__ctor_"></a>
<a id="Vercel_AI_Google_GoogleGeneratedFile__ctor_System_Byte___System_String_System_Nullable_System_Text_Json_JsonElement__"></a>

### GoogleGeneratedFile(byte[], string, JsonElement?)


```csharp
public GoogleGeneratedFile(byte[] data, string mediaType, JsonElement? providerMetadata)
```


Creates a file.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `data` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleResponse.cs#L792)

<a id="Vercel_AI_Google_GoogleGeneratedFile__ctor_System_Uri_System_String_System_Nullable_System_Text_Json_JsonElement__"></a>

### GoogleGeneratedFile(Uri, string, JsonElement?)


```csharp
public GoogleGeneratedFile(Uri url, string mediaType, JsonElement? providerMetadata)
```


Creates a file the provider returned as a URL. [Data](/api/Vercel.AI.Provider/GeneratedFile/#Vercel_AI_Provider_GeneratedFile_Data) is empty and [Url](#Vercel_AI_Google_GoogleGeneratedFile_Url) holds the location.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleResponse.cs#L799)

## Properties

<a id="Vercel_AI_Google_GoogleGeneratedFile_ProviderMetadata_"></a>
<a id="Vercel_AI_Google_GoogleGeneratedFile_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider metadata.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleResponse.cs#L809)

<a id="Vercel_AI_Google_GoogleGeneratedFile_Url_"></a>
<a id="Vercel_AI_Google_GoogleGeneratedFile_Url"></a>

### Url


```csharp
public Uri? Url { get; }
```


The file URL, or null when the file is inline.

**Value:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleResponse.cs#L806)
