---
title: "MapAnthropicUsageIteration"
description: "Maps a wire usage.iterations row onto the providerMetadata.anthropic.iterations shape."
editUrl: false
prev: false
next: false
sidebar:
  label: "MapAnthropicUsageIteration"
  hidden: true
---

<a id="Vercel_AI_Anthropic_MapAnthropicUsageIteration"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public static class MapAnthropicUsageIteration
```


Maps a wire `usage.iterations` row onto the `providerMetadata.anthropic.iterations` shape.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/MapAnthropicUsageIteration.cs#L11)

## Methods

<a id="Vercel_AI_Anthropic_MapAnthropicUsageIteration_Map_"></a>
<a id="Vercel_AI_Anthropic_MapAnthropicUsageIteration_Map_System_Text_Json_JsonElement_"></a>

### Map(JsonElement)


```csharp
public static JsonObject Map(JsonElement iteration)
```


Maps one wire iteration row. Maps to `mapAnthropicUsageIteration`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `iteration` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/MapAnthropicUsageIteration.cs#L14)
