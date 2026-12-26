---
title: "GoogleInteractionsRealtimeModel"
description: "Realtime model for the Gemini Live Interactions API (/interactions/live). Server-side WebSocket connections only. Holds per-connection serializer state (the..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsRealtimeModel"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsRealtimeModel : IServerWebSocketRealtimeModel, IClientRealtimeModel, ICapableRealtimeModel, IRealtimeModel
```


Realtime model for the Gemini Live Interactions API (`/interactions/live`). Server-side WebSocket
connections only. Holds per-connection serializer state (the first `session-update` creates the interaction,
and `session-close` completes it), so use one instance per connection. Maps to
`GoogleInteractionsRealtimeModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IServerWebSocketRealtimeModel](/api/Vercel.AI.Provider/IServerWebSocketRealtimeModel/), [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/), [ICapableRealtimeModel](/api/Vercel.AI.Provider/ICapableRealtimeModel/), [IRealtimeModel](/api/Vercel.AI.Provider/IRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L50)

## Constructors

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel__ctor_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel__ctor_System_String_Vercel_AI_Google_GoogleInteractionsRealtimeModelConfig_"></a>

### GoogleInteractionsRealtimeModel(string, GoogleInteractionsRealtimeModelConfig)


```csharp
public GoogleInteractionsRealtimeModel(string modelId, GoogleInteractionsRealtimeModelConfig config)
```


Creates a realtime model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `config` | [GoogleInteractionsRealtimeModelConfig](/api/Vercel.AI.Google/GoogleInteractionsRealtimeModelConfig/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L62)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel__ctor_Vercel_AI_Google_GoogleProvider_System_String_System_Nullable_Vercel_AI_Google_GoogleInteractionsRealtimeConversation__"></a>

### GoogleInteractionsRealtimeModel(GoogleProvider, string, GoogleInteractionsRealtimeConversation?)


```csharp
public GoogleInteractionsRealtimeModel(GoogleProvider provider, string modelId, GoogleInteractionsRealtimeConversation? conversation = null)
```


Creates a realtime model that takes its base URL and headers from `provider`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [GoogleProvider](/api/Vercel.AI.Google/GoogleProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `conversation` | `GoogleInteractionsRealtimeConversation?` |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L98)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_Capabilities_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_Capabilities"></a>

### Capabilities


```csharp
public RealtimeModelV4Capabilities Capabilities { get; }
```


Conversation mode and the supported transport, connection, startup and finalization. Maps to `capabilities`.

**Value:** [RealtimeModelV4Capabilities](/api/Vercel.AI.Provider/RealtimeModelV4Capabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L126)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_ModelId_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L121)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_Provider_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L118)

## Methods

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_BuildSessionConfig_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_BuildSessionConfig_Vercel_AI_Provider_RealtimeModelV4SessionConfig_System_Nullable_Vercel_AI_Provider_RealtimeModelV4SessionIntent__"></a>

### BuildSessionConfig(RealtimeModelV4SessionConfig, RealtimeModelV4SessionIntent?)


```csharp
public JsonObject BuildSessionConfig(RealtimeModelV4SessionConfig config, RealtimeModelV4SessionIntent? intent = null)
```


Builds the `interaction.create` payload for a normalized session config. Maps to `buildSessionConfig`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `config` | [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/) |  |
| `intent` | `RealtimeModelV4SessionIntent?` |  |

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L218)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_BuildUri_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_BuildUri"></a>

### BuildUri()


```csharp
public Uri BuildUri()
```


WebSocket URI for this model.

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L131)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_ConnectAsync_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_ConnectAsync_System_Threading_CancellationToken_"></a>

### ConnectAsync(CancellationToken)


```csharp
public Task<IRealtimeSession> ConnectAsync(CancellationToken cancellationToken)
```


Always throws [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/): this model does not open a session. Use
[GetServerWebSocketConfigAsync(RealtimeModelV4SessionIntent?, CancellationToken)](#Vercel_AI_Google_GoogleInteractionsRealtimeModel_GetServerWebSocketConfigAsync_System_Nullable_Vercel_AI_Provider_RealtimeModelV4SessionIntent__System_Threading_CancellationToken_) and the server-owned event mapping instead.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IRealtimeSession&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L140)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_CreateServerEventParser_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_CreateServerEventParser"></a>

### CreateServerEventParser()


```csharp
public Func<JsonElement, IReadOnlyList<RealtimeModelV4ServerEvent>> CreateServerEventParser()
```


Creates a parser with its own turn and usage state, sharing this model's call names. Maps to
`createServerEventParser`.

**Returns:** [Func&lt;JsonElement, IReadOnlyList&lt;RealtimeModelV4ServerEvent&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L180)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_GetHealthCheckResponse_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_GetHealthCheckResponse_System_Text_Json_JsonElement_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L206)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_GetServerWebSocketConfigAsync_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_GetServerWebSocketConfigAsync_System_Nullable_Vercel_AI_Provider_RealtimeModelV4SessionIntent__System_Threading_CancellationToken_"></a>

### GetServerWebSocketConfigAsync(RealtimeModelV4SessionIntent?, CancellationToken)


```csharp
public Task<RealtimeModelV4ServerConnection> GetServerWebSocketConfigAsync(RealtimeModelV4SessionIntent? intent, CancellationToken cancellationToken)
```


Returns the upstream WebSocket URL and auth headers for a server-initiated connection, using the
credential the model was constructed with. Unsupported intents throw before any connection is made.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `intent` | `RealtimeModelV4SessionIntent?` |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;RealtimeModelV4ServerConnection&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L148)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_GetWebRTCConfig_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_GetWebRTCConfig"></a>

### GetWebRTCConfig()


```csharp
public RealtimeModelV4WebRTCConfig? GetWebRTCConfig()
```


The model has no WebRTC event channel. Maps to the absent `getWebRTCConfig`.

**Returns:** [RealtimeModelV4WebRTCConfig](/api/Vercel.AI.Provider/RealtimeModelV4WebRTCConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L212)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_ParseServerEvent_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_ParseServerEvent_System_Text_Json_JsonElement_"></a>

### ParseServerEvent(JsonElement)


```csharp
public IReadOnlyList<RealtimeModelV4ServerEvent> ParseServerEvent(JsonElement raw)
```


Maps one server message with this model's shared parser. Maps to `parseServerEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `raw` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [IReadOnlyList&lt;RealtimeModelV4ServerEvent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L171)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_SerializeClientEvent_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_SerializeClientEvent_Vercel_AI_Provider_RealtimeModelV4ClientEvent_System_Nullable_Vercel_AI_Provider_RealtimeModelV4SessionIntent__"></a>

### SerializeClientEvent(RealtimeModelV4ClientEvent, RealtimeModelV4SessionIntent?)


```csharp
public JsonObject? SerializeClientEvent(RealtimeModelV4ClientEvent clientEvent, RealtimeModelV4SessionIntent? intent = null)
```


Serializes a client event with this model's serializer. Maps to `serializeClientEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |
| `intent` | `RealtimeModelV4SessionIntent?` |  |

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L187)

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_SerializeClientEventAsync_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeModel_SerializeClientEventAsync_Vercel_AI_Provider_RealtimeModelV4ClientEvent_System_Nullable_Vercel_AI_Provider_RealtimeModelV4SessionIntent__"></a>

### SerializeClientEventAsync(RealtimeModelV4ClientEvent, RealtimeModelV4SessionIntent?)


```csharp
public Task<JsonNode?> SerializeClientEventAsync(RealtimeModelV4ClientEvent clientEvent, RealtimeModelV4SessionIntent? intent = null)
```


Serializes a normalized client event into the provider wire format. Maps to `serializeClientEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |
| `intent` | `RealtimeModelV4SessionIntent?` |  |

**Returns:** [Task&lt;JsonNode&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeModel.cs#L197)
