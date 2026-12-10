---
title: "GoogleModelCatalog"
description: "Model ids and what they support. Maps to google-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleModelCatalog"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleModelCatalog"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleModelCatalog
```


Model ids and what they support. Maps to `google-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L365)

## Methods

<a id="Vercel_AI_Google_GoogleModelCatalog_GetGoogleInteractionsModelCapabilities_"></a>
<a id="Vercel_AI_Google_GoogleModelCatalog_GetGoogleInteractionsModelCapabilities_System_String_"></a>

### GetGoogleInteractionsModelCapabilities(string)


```csharp
public static GoogleInteractionsModelCapabilities GetGoogleInteractionsModelCapabilities(string modelId)
```


Only the models documented to accept `system_input` enable this preview. Maps to `getGoogleInteractionsModelCapabilities`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [GoogleInteractionsModelCapabilities](/api/Vercel.AI.Google/GoogleInteractionsModelCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L2007)
