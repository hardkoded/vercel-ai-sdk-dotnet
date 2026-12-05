---
title: "OAuthClientInformationFull"
description: "Client credentials together with the client metadata they were registered with. Maps to OAuthClientInformationFullSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "OAuthClientInformationFull"
  hidden: true
---

<a id="Vercel_AI_Mcp_OAuthClientInformationFull"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class OAuthClientInformationFull : OAuthClientInformation
```


Client credentials together with the client metadata they were registered with. Maps to `OAuthClientInformationFullSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [OAuthClientInformation](/api/Vercel.AI.Mcp/OAuthClientInformation/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L671)

## Properties

<a id="Vercel_AI_Mcp_OAuthClientInformationFull_Metadata_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformationFull_Metadata"></a>

### Metadata


```csharp
public OAuthClientMetadata Metadata { get; set; }
```


The registered client metadata.

**Value:** [OAuthClientMetadata](/api/Vercel.AI.Mcp/OAuthClientMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L674)

## Methods

<a id="Vercel_AI_Mcp_OAuthClientInformationFull_FromJson_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformationFull_FromJson_System_Text_Json_JsonElement_"></a>

### FromJson(JsonElement)


```csharp
public static OAuthClientInformationFull FromJson(JsonElement element)
```


Reads a registration response. Unknown properties are dropped.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OAuthClientInformationFull](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L677)

<a id="Vercel_AI_Mcp_OAuthClientInformationFull_ToJson_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformationFull_ToJson"></a>

### ToJson()


```csharp
public override JsonObject ToJson()
```


Writes the credentials and the client metadata as one JSON object.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L687)
