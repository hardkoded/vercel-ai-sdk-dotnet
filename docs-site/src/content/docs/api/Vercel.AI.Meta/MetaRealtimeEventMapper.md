---
title: "MetaRealtimeEventMapper"
description: "Maps Muse Realtime Voice wire events to normalized events and back. Maps to the exported functions of meta-realtime-event-mapper.ts: parseMetaRealtimeServerE..."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaRealtimeEventMapper"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaRealtimeEventMapper"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public static class MetaRealtimeEventMapper
```


Maps Muse Realtime Voice wire events to normalized events and back. Maps to the exported functions of
`meta-realtime-event-mapper.ts`: `parseMetaRealtimeServerEvent` and `serializeMetaRealtimeClientEvent`.
Every event, in both directions, wraps its fields in `message`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeEventMapper.cs#L17)

## Methods

<a id="Vercel_AI_Meta_MetaRealtimeEventMapper_ParseMetaRealtimeServerEvent_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeEventMapper_ParseMetaRealtimeServerEvent_System_Text_Json_JsonElement_"></a>

### ParseMetaRealtimeServerEvent(JsonElement)


```csharp
public static RealtimeModelV4ServerEvent ParseMetaRealtimeServerEvent(JsonElement raw)
```


Maps one Meta server event. Maps to `parseMetaRealtimeServerEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `raw` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [RealtimeModelV4ServerEvent](/api/Vercel.AI.Provider/RealtimeModelV4ServerEvent/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeEventMapper.cs#L20)

<a id="Vercel_AI_Meta_MetaRealtimeEventMapper_SerializeMetaRealtimeClientEvent_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeEventMapper_SerializeMetaRealtimeClientEvent_Vercel_AI_Provider_RealtimeModelV4ClientEvent_"></a>

### SerializeMetaRealtimeClientEvent(RealtimeModelV4ClientEvent)


```csharp
public static JsonObject SerializeMetaRealtimeClientEvent(RealtimeModelV4ClientEvent clientEvent)
```


Serializes a normalized client event into Meta's envelope. `session-update` is handled by the model,
because it becomes the session handshake. Maps to `serializeMetaRealtimeClientEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeEventMapper.cs#L173)
