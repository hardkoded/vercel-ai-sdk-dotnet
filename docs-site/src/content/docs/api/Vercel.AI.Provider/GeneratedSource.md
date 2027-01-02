---
title: "GeneratedSource"
description: "A URL source cited by the model."
editUrl: false
prev: false
next: false
sidebar:
  label: "GeneratedSource"
  hidden: true
---

<a id="Vercel_AI_Provider_GeneratedSource"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public sealed class GeneratedSource : Source
```


A URL source cited by the model.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GeneratedContent](/api/Vercel.AI.Provider/GeneratedContent/) → [Source](/api/Vercel.AI.Provider/Source/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L447)

## Constructors

<a id="Vercel_AI_Provider_GeneratedSource__ctor_"></a>
<a id="Vercel_AI_Provider_GeneratedSource__ctor_System_String_System_String_System_String_System_Nullable_System_Text_Json_JsonElement__"></a>

### GeneratedSource(string, string, string?, JsonElement?)


```csharp
public GeneratedSource(string id, string url, string? title, JsonElement? providerMetadata = null)
```


Creates a source.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `id` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `title` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L450)

## Properties

<a id="Vercel_AI_Provider_GeneratedSource_Url_"></a>
<a id="Vercel_AI_Provider_GeneratedSource_Url"></a>

### Url


```csharp
public string Url { get; }
```


Source URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L462)
