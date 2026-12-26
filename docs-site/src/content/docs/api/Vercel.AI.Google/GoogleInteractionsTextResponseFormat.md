---
title: "GoogleInteractionsTextResponseFormat"
description: "A text output format. Maps to the { type: 'text' } entry of responseFormat."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsTextResponseFormat"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsTextResponseFormat"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsTextResponseFormat : GoogleInteractionsResponseFormat
```


A text output format. Maps to the `{ type: 'text' }` entry of `responseFormat`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GoogleInteractionsResponseFormat](/api/Vercel.AI.Google/GoogleInteractionsResponseFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L126)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsTextResponseFormat_MimeType_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsTextResponseFormat_MimeType"></a>

### MimeType


```csharp
public string? MimeType { get; set; }
```


The media type of the text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L129)

<a id="Vercel_AI_Google_GoogleInteractionsTextResponseFormat_Schema_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsTextResponseFormat_Schema"></a>

### Schema


```csharp
public JsonElement? Schema { get; set; }
```


The JSON schema of the text. Upstream types it as `unknown`, so it is raw JSON.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L132)
