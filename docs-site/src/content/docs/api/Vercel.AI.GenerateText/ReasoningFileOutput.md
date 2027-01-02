---
title: "ReasoningFileOutput"
description: "A reasoning file in the content of a generation result or step: a file generated as part of reasoning. It keeps the provider metadata apart from the file, so..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ReasoningFileOutput"
  hidden: true
---

<a id="Vercel_AI_GenerateText_ReasoningFileOutput"></a>

Namespace: [Vercel.AI.GenerateText](/api/Vercel.AI.GenerateText/)


```csharp
public sealed class ReasoningFileOutput : GeneratedContent
```


A reasoning file in the content of a generation result or step: a file generated as part of reasoning. It keeps the provider
metadata apart from the file, so [File](#Vercel_AI_GenerateText_ReasoningFileOutput_File) has none. Maps to `ReasoningFileOutput`. A model returns a
[GeneratedReasoningFile](/api/Vercel.AI.Provider/GeneratedReasoningFile/) instead.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GeneratedContent](/api/Vercel.AI.Provider/GeneratedContent/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ReasoningOutput.cs#L58)

## Constructors

<a id="Vercel_AI_GenerateText_ReasoningFileOutput__ctor_"></a>
<a id="Vercel_AI_GenerateText_ReasoningFileOutput__ctor_Vercel_AI_Provider_GeneratedFile_System_Nullable_System_Text_Json_JsonElement__"></a>

### ReasoningFileOutput(GeneratedFile, JsonElement?)


```csharp
public ReasoningFileOutput(GeneratedFile file, JsonElement? providerMetadata = null)
```


Creates a reasoning-file content part.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `file` | [GeneratedFile](/api/Vercel.AI.Provider/GeneratedFile/) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ReasoningOutput.cs#L61)

## Properties

<a id="Vercel_AI_GenerateText_ReasoningFileOutput_File_"></a>
<a id="Vercel_AI_GenerateText_ReasoningFileOutput_File"></a>

### File


```csharp
public GeneratedFile File { get; }
```


The generated file.

**Value:** [GeneratedFile](/api/Vercel.AI.Provider/GeneratedFile/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ReasoningOutput.cs#L69)

<a id="Vercel_AI_GenerateText_ReasoningFileOutput_ProviderMetadata_"></a>
<a id="Vercel_AI_GenerateText_ReasoningFileOutput_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider metadata for this part, keyed by provider name.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ReasoningOutput.cs#L72)
