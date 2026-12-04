---
title: "GatewayTakoContents"
description: "The Gateway Tako Contents tool. It fetches the data behind one Tako result: a card's rows, or a web page's extracted text. It pairs with GatewayTakoSearch. M..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayTakoContents"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayTakoContents"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public static class GatewayTakoContents
```


The Gateway Tako Contents tool. It fetches the data behind one Tako result: a card's rows, or a web page's extracted
text. It pairs with [GatewayTakoSearch](/api/Vercel.AI.Gateway/GatewayTakoSearch/). Maps to `takoContents`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L15)

## Properties

<a id="Vercel_AI_Gateway_GatewayTakoContents_InputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayTakoContents_InputSchema"></a>

### InputSchema


```csharp
public static JsonElement InputSchema { get; }
```


Input schema. `premium`, `maxCostUsd` and `extraBody` are developer-only and not part of it.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L21)

<a id="Vercel_AI_Gateway_GatewayTakoContents_OutputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayTakoContents_OutputSchema"></a>

### OutputSchema


```csharp
public static JsonElement OutputSchema { get; }
```


Output schema: a [TakoContentsResponse](/api/Vercel.AI.Gateway/TakoContentsResponse/) or a [GatewayToolError](/api/Vercel.AI.Gateway/GatewayToolError/). Each content item is the
Tako Search content shape plus the export fields. Values Tako may extend are plain strings.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L27)

## Methods

<a id="Vercel_AI_Gateway_GatewayTakoContents_Create_"></a>
<a id="Vercel_AI_Gateway_GatewayTakoContents_Create_Vercel_AI_Gateway_GatewayTakoContentsConfig_"></a>

### Create(GatewayTakoContentsConfig?)


```csharp
public static Tool Create(GatewayTakoContentsConfig? config = null)
```


Creates the Tako Contents tool. The tool is executed by the AI Gateway, so it has no local execute function.
Maps to `gatewayTools.takoContents`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `config` | [GatewayTakoContentsConfig](/api/Vercel.AI.Gateway/GatewayTakoContentsConfig/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L33)
