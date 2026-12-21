---
title: "MetaRealtimeModel"
description: "Muse Realtime Voice over a server-owned WebSocket. The API key travels in the session handshake, so connect from a trusted server and relay to clients. Maps..."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaRealtimeModel"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaRealtimeModel"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaRealtimeModel : IServerWebSocketRealtimeModel, IClientRealtimeModel, ICapableRealtimeModel, IRealtimeModel
```


Muse Realtime Voice over a server-owned WebSocket. The API key travels in the session handshake, so connect from a
trusted server and relay to clients. Maps to `MetaRealtimeModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IServerWebSocketRealtimeModel](/api/Vercel.AI.Provider/IServerWebSocketRealtimeModel/), [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/), [ICapableRealtimeModel](/api/Vercel.AI.Provider/ICapableRealtimeModel/), [IRealtimeModel](/api/Vercel.AI.Provider/IRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L56)

## Constructors

<a id="Vercel_AI_Meta_MetaRealtimeModel__ctor_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel__ctor_System_String_Vercel_AI_Meta_MetaRealtimeModelConfig_"></a>

### MetaRealtimeModel(string, MetaRealtimeModelConfig)


```csharp
public MetaRealtimeModel(string modelId, MetaRealtimeModelConfig config)
```


Creates a realtime model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `config` | [MetaRealtimeModelConfig](/api/Vercel.AI.Meta/MetaRealtimeModelConfig/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L64)

## Properties

<a id="Vercel_AI_Meta_MetaRealtimeModel_Capabilities_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_Capabilities"></a>

### Capabilities


```csharp
public RealtimeModelV4Capabilities Capabilities { get; }
```


The conversation mode and the connection kinds this model supports. Maps to `capabilities`.

**Value:** [RealtimeModelV4Capabilities](/api/Vercel.AI.Provider/RealtimeModelV4Capabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L80)

<a id="Vercel_AI_Meta_MetaRealtimeModel_ModelId_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L77)

<a id="Vercel_AI_Meta_MetaRealtimeModel_Provider_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L74)

<a id="Vercel_AI_Meta_MetaRealtimeModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


The realtime model specification version. Maps to `specificationVersion`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L71)

## Methods

<a id="Vercel_AI_Meta_MetaRealtimeModel_BuildSessionConfig_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_BuildSessionConfig_Vercel_AI_Provider_RealtimeModelV4SessionConfig_System_Nullable_Vercel_AI_Provider_RealtimeModelV4SessionIntent__"></a>

### BuildSessionConfig(RealtimeModelV4SessionConfig, RealtimeModelV4SessionIntent?)


```csharp
public JsonObject BuildSessionConfig(RealtimeModelV4SessionConfig config, RealtimeModelV4SessionIntent? intent = null)
```


Builds the `session` object of the handshake. Maps to `buildSessionConfig`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `config` | [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/) |  |
| `intent` | `RealtimeModelV4SessionIntent?` |  |

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L185)

<a id="Vercel_AI_Meta_MetaRealtimeModel_BuildUri_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_BuildUri"></a>

### BuildUri()


```csharp
public Uri BuildUri()
```


WebSocket URI for this model.

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L93)

<a id="Vercel_AI_Meta_MetaRealtimeModel_ConnectAsync_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_ConnectAsync_System_Threading_CancellationToken_"></a>

### ConnectAsync(CancellationToken)


```csharp
public Task<IRealtimeSession> ConnectAsync(CancellationToken cancellationToken)
```


Opens a realtime session.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IRealtimeSession&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L99)

<a id="Vercel_AI_Meta_MetaRealtimeModel_CreateServerEventParser_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_CreateServerEventParser"></a>

### CreateServerEventParser()


```csharp
public Func<JsonElement, IReadOnlyList<RealtimeModelV4ServerEvent>>? CreateServerEventParser()
```


Creates a raw-event parser per connection, to discard on disconnect. Returns null when the model has none.
Maps to `createServerEventParser`.

**Returns:** [Func&lt;JsonElement, IReadOnlyList&lt;RealtimeModelV4ServerEvent&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L140)

<a id="Vercel_AI_Meta_MetaRealtimeModel_GetHealthCheckResponse_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_GetHealthCheckResponse_System_Text_Json_JsonElement_"></a>

### GetHealthCheckResponse(JsonElement)


```csharp
public JsonNode? GetHealthCheckResponse(JsonElement raw)
```


The model has no health check, so no response is sent. Maps to the absent `getHealthCheckResponse`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `raw` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L179)

<a id="Vercel_AI_Meta_MetaRealtimeModel_GetServerWebSocketConfigAsync_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_GetServerWebSocketConfigAsync_System_Nullable_Vercel_AI_Provider_RealtimeModelV4SessionIntent__System_Threading_CancellationToken_"></a>

### GetServerWebSocketConfigAsync(RealtimeModelV4SessionIntent?, CancellationToken)


```csharp
public Task<RealtimeModelV4ServerConnection> GetServerWebSocketConfigAsync(RealtimeModelV4SessionIntent? intent, CancellationToken cancellationToken)
```


Returns the voice endpoint and the custom and user-agent headers, never the key. Maps to `getServerWebSocketConfig`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `intent` | `RealtimeModelV4SessionIntent?` |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;RealtimeModelV4ServerConnection&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L105)

<a id="Vercel_AI_Meta_MetaRealtimeModel_GetWebRTCConfig_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_GetWebRTCConfig"></a>

### GetWebRTCConfig()


```csharp
public RealtimeModelV4WebRTCConfig? GetWebRTCConfig()
```


The model has no WebRTC event channel. Maps to the absent `getWebRTCConfig`.

**Returns:** [RealtimeModelV4WebRTCConfig](/api/Vercel.AI.Provider/RealtimeModelV4WebRTCConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L182)

<a id="Vercel_AI_Meta_MetaRealtimeModel_ParseServerEvent_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_ParseServerEvent_System_Text_Json_JsonElement_"></a>

### ParseServerEvent(JsonElement)


```csharp
public RealtimeModelV4ServerEvent ParseServerEvent(JsonElement raw)
```


Maps one Meta server event. Maps to `parseServerEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `raw` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [RealtimeModelV4ServerEvent](/api/Vercel.AI.Provider/RealtimeModelV4ServerEvent/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L132)

<a id="Vercel_AI_Meta_MetaRealtimeModel_SerializeClientEventAsync_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModel_SerializeClientEventAsync_Vercel_AI_Provider_RealtimeModelV4ClientEvent_System_Nullable_Vercel_AI_Provider_RealtimeModelV4SessionIntent__"></a>

### SerializeClientEventAsync(RealtimeModelV4ClientEvent, RealtimeModelV4SessionIntent?)


```csharp
public Task<JsonNode?> SerializeClientEventAsync(RealtimeModelV4ClientEvent clientEvent, RealtimeModelV4SessionIntent? intent = null)
```


`session-update` becomes the session handshake, which carries the API key: send it only as the first
event, and only from the server. Maps to `serializeClientEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |
| `intent` | `RealtimeModelV4SessionIntent?` |  |

**Returns:** [Task&lt;JsonNode&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L149)
