---
title: "GeneratedFileContent"
description: "A file in the content of a generation result or step. It keeps the provider metadata apart from the file, so File has none. Maps to the file part of ContentP..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GeneratedFileContent"
  hidden: true
---

<a id="Vercel_AI_GenerateText_GeneratedFileContent"></a>

Namespace: [Vercel.AI.GenerateText](/api/Vercel.AI.GenerateText/)


```csharp
public sealed class GeneratedFileContent : GeneratedContent
```


A file in the content of a generation result or step. It keeps the provider metadata apart from the file, so [File](#Vercel_AI_GenerateText_GeneratedFileContent_File)
has none. Maps to the `file` part of `ContentPart`. A model returns a [GeneratedFile](/api/Vercel.AI.Provider/GeneratedFile/) instead.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GeneratedContent](/api/Vercel.AI.Provider/GeneratedContent/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GeneratedFileContent.cs#L14)

## Constructors

<a id="Vercel_AI_GenerateText_GeneratedFileContent__ctor_"></a>
<a id="Vercel_AI_GenerateText_GeneratedFileContent__ctor_Vercel_AI_Provider_GeneratedFile_System_Nullable_System_Text_Json_JsonElement__"></a>

### GeneratedFileContent(GeneratedFile, JsonElement?)


```csharp
public GeneratedFileContent(GeneratedFile file, JsonElement? providerMetadata = null)
```


Creates a file content part.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `file` | [GeneratedFile](/api/Vercel.AI.Provider/GeneratedFile/) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GeneratedFileContent.cs#L17)

## Properties

<a id="Vercel_AI_GenerateText_GeneratedFileContent_File_"></a>
<a id="Vercel_AI_GenerateText_GeneratedFileContent_File"></a>

### File


```csharp
public GeneratedFile File { get; }
```


The generated file.

**Value:** [GeneratedFile](/api/Vercel.AI.Provider/GeneratedFile/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GeneratedFileContent.cs#L25)

<a id="Vercel_AI_GenerateText_GeneratedFileContent_ProviderMetadata_"></a>
<a id="Vercel_AI_GenerateText_GeneratedFileContent_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider metadata for this part, keyed by provider name.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GeneratedFileContent.cs#L28)
