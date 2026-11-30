---
title: "CartesiaRealtimeModel"
description: "Realtime Ink model using Cartesia's STT WebSocket APIs. Maps to CartesiaRealtimeModel."
editUrl: false
prev: false
next: false
sidebar:
  label: "CartesiaRealtimeModel"
  hidden: true
---

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel"></a>

Namespace: [Vercel.AI.Cartesia](/api/Vercel.AI.Cartesia/)


```csharp
public sealed class CartesiaRealtimeModel : IRealtimeModel
```


Realtime Ink model using Cartesia's STT WebSocket APIs. Maps to `CartesiaRealtimeModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IRealtimeModel](/api/Vercel.AI.Provider/IRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L72)

## Constructors

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel__ctor_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel__ctor_System_String_Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_"></a>

### CartesiaRealtimeModel(string, CartesiaRealtimeModelConfig)


```csharp
public CartesiaRealtimeModel(string modelId, CartesiaRealtimeModelConfig config)
```


Creates a realtime model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `config` | [CartesiaRealtimeModelConfig](/api/Vercel.AI.Cartesia/CartesiaRealtimeModelConfig/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L83)

## Properties

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_ModelId_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L96)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_Provider_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L93)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


The realtime model specification version. Maps to `specificationVersion`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L90)

## Methods

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_BuildSessionConfig_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_BuildSessionConfig_Vercel_AI_Provider_RealtimeModelV4SessionConfig_"></a>

### BuildSessionConfig(RealtimeModelV4SessionConfig)


```csharp
public JsonNode? BuildSessionConfig(RealtimeModelV4SessionConfig config)
```


Cartesia needs no provider session config. Maps to `buildSessionConfig`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `config` | [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/) |  |

**Returns:** [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L415)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_BuildUri_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_BuildUri"></a>

### BuildUri()


```csharp
public Uri BuildUri()
```


WebSocket URI for this model.

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L99)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_ConnectAsync_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_ConnectAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L107)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_CreateClientSecretAsync_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_CreateClientSecretAsync_Vercel_AI_Provider_RealtimeModelV4SessionConfig_System_Nullable_System_Int32__System_Threading_CancellationToken_"></a>

### CreateClientSecretAsync(RealtimeModelV4SessionConfig?, int?, CancellationToken)


```csharp
public Task<CartesiaRealtimeClientSecret> CreateClientSecretAsync(RealtimeModelV4SessionConfig? sessionConfig, int? expiresAfterSeconds, CancellationToken cancellationToken)
```


Posts to `/access-token` and returns the access token and the WebSocket URL of the matching Ink endpoint.
Maps to `doCreateClientSecret`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `sessionConfig` | [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/) |  |
| `expiresAfterSeconds` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;CartesiaRealtimeClientSecret&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L118)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_GetWebSocketConfig_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_GetWebSocketConfig_System_String_System_String_"></a>

### GetWebSocketConfig(string, string)


```csharp
public RealtimeModelV4WebSocketConfig GetWebSocketConfig(string token, string url)
```


Adds the access token to the WebSocket URL. Maps to `getWebSocketConfig`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `token` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [RealtimeModelV4WebSocketConfig](/api/Vercel.AI.Provider/RealtimeModelV4WebSocketConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L251)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_ParseServerEvent_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_ParseServerEvent_System_Text_Json_JsonElement_"></a>

### ParseServerEvent(JsonElement)


```csharp
public IReadOnlyList<RealtimeModelV4ServerEvent> ParseServerEvent(JsonElement raw)
```


Maps one Cartesia event to normalized events. Maps to `parseServerEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `raw` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [IReadOnlyList&lt;RealtimeModelV4ServerEvent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L287)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_SerializeClientEvent_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModel_SerializeClientEvent_Vercel_AI_Provider_RealtimeModelV4ClientEvent_"></a>

### SerializeClientEvent(RealtimeModelV4ClientEvent)


```csharp
public object? SerializeClientEvent(RealtimeModelV4ClientEvent clientEvent)
```


Serializes a client event: audio becomes a `byte[]` binary frame, `finalize` a text frame, and
events Cartesia ignores become null. Maps to `serializeClientEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L388)
