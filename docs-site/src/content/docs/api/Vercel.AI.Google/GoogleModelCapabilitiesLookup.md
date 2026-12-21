---
title: "GoogleModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream googleModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleModelCapabilitiesLookup
```


Public model capability lookup. Upstream `googleModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Google_GoogleModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Google_GoogleModelCapabilitiesLookup_Get_System_String_"></a>

### Get(string)


```csharp
public static ModelCapabilitiesResult? Get(string modelId)
```


Looks up all declared operations of a catalog model. Undeclared capability details stay unset. Returns null
for an unlisted id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCapabilitiesLookup.cs#L27)
