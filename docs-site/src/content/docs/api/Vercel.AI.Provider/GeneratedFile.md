---
title: "GeneratedFile"
description: "A generated file."
editUrl: false
prev: false
next: false
sidebar:
  label: "GeneratedFile"
  hidden: true
---

<a id="Vercel_AI_Provider_GeneratedFile"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public class GeneratedFile : GeneratedContent
```


A generated file.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GeneratedContent](/api/Vercel.AI.Provider/GeneratedContent/)

**Derived:** [GoogleGeneratedFile](/api/Vercel.AI.Google/GoogleGeneratedFile/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L638)

## Constructors

<a id="Vercel_AI_Provider_GeneratedFile__ctor_"></a>
<a id="Vercel_AI_Provider_GeneratedFile__ctor_System_Byte___System_String_"></a>

### GeneratedFile(byte[], string)


```csharp
public GeneratedFile(byte[] data, string mediaType)
```


Creates file content from bytes. Maps to `new DefaultGeneratedFile({ data: Uint8Array })`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `data` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L641)

<a id="Vercel_AI_Provider_GeneratedFile__ctor_System_String_System_String_"></a>

### GeneratedFile(string, string)


```csharp
public GeneratedFile(string base64, string mediaType)
```


Creates file content from a base64 string. Maps to `new DefaultGeneratedFile({ data: string })`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `base64` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L649)

## Properties

<a id="Vercel_AI_Provider_GeneratedFile_Base64_"></a>
<a id="Vercel_AI_Provider_GeneratedFile_Base64"></a>

### Base64


```csharp
public string Base64 { get; }
```


File as a base64 string. Encoded on first read and cached. Maps to `DefaultGeneratedFile.base64`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L663)

<a id="Vercel_AI_Provider_GeneratedFile_Data_"></a>
<a id="Vercel_AI_Provider_GeneratedFile_Data"></a>

### Data


```csharp
public byte[] Data { get; }
```


File bytes. Decoded from base64 on first read and cached. Maps to `DefaultGeneratedFile.uint8Array`.

**Value:** [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L660)

<a id="Vercel_AI_Provider_GeneratedFile_MediaType_"></a>
<a id="Vercel_AI_Provider_GeneratedFile_MediaType"></a>

### MediaType


```csharp
public string MediaType { get; }
```


IANA media type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L666)

<a id="Vercel_AI_Provider_GeneratedFile_ProviderMetadata_"></a>
<a id="Vercel_AI_Provider_GeneratedFile_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; init; }
```


Provider metadata for this file, keyed by provider name. A model sets it on the files it returns. In the content of a result,
it is on [GeneratedFileContent](/api/Vercel.AI.GenerateText/GeneratedFileContent/) instead, and the file has none.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L672)

<a id="Vercel_AI_Provider_GeneratedFile_Text_"></a>
<a id="Vercel_AI_Provider_GeneratedFile_Text"></a>

### Text


```csharp
public string Text { get; }
```


File decoded as a UTF-8 string. Useful for text-based files such as SVGs. Decoded on first read and cached.
Maps to `DefaultGeneratedFile.text`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L685)
