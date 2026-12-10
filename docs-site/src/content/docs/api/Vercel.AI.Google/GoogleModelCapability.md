---
title: "GoogleModelCapability"
description: "Looks up the tool capabilities of a Gemini model id. Maps to getGoogleModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleModelCapability"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleModelCapability"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleModelCapability
```


Looks up the tool capabilities of a Gemini model id. Maps to `getGoogleModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCapabilities.cs#L33)

## Methods

<a id="Vercel_AI_Google_GoogleModelCapability_Get_"></a>
<a id="Vercel_AI_Google_GoogleModelCapability_Get_System_String_"></a>

### Get(string)


```csharp
public static GoogleModelCapabilities Get(string modelId)
```


Returns the tool capabilities of `modelId` from the model catalog.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [GoogleModelCapabilities](/api/Vercel.AI.Google/GoogleModelCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCapabilities.cs#L36)
