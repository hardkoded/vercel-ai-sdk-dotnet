---
title: "GoogleInteractionsRealtimeSerializer"
description: "Serializes normalized client events for one live interaction. The first session-update creates the interaction; later ones update it. Maps to GoogleInteracti..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsRealtimeSerializer"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeSerializer"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsRealtimeSerializer
```


Serializes normalized client events for one live interaction. The first `session-update` creates the
interaction; later ones update it. Maps to `GoogleInteractionsRealtimeSerializer`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeEventMapper.cs#L244)

## Constructors

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeSerializer__ctor_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeSerializer__ctor_System_String_Vercel_AI_Google_GoogleInteractionsRealtimeConversation_System_Collections_Concurrent_ConcurrentDictionary_System_String_System_String__"></a>

### `GoogleInteractionsRealtimeSerializer(string, GoogleInteractionsRealtimeConversation, ConcurrentDictionary<string, string>?)`


```csharp
public GoogleInteractionsRealtimeSerializer(string modelId, GoogleInteractionsRealtimeConversation conversation, ConcurrentDictionary<string, string>? callNames = null)
```


Creates a serializer. `callNames` holds the function names by call id, shared with the model's
parser so a `function_result` can carry the name when the normalized output omits it (maps to
`GoogleInteractionsCallNames`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `conversation` | [GoogleInteractionsRealtimeConversation](/api/Vercel.AI.Google/GoogleInteractionsRealtimeConversation/) |  |
| `callNames` | [ConcurrentDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentdictionary-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeEventMapper.cs#L256)

## Methods

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeSerializer_Serialize_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeSerializer_Serialize_Vercel_AI_Provider_RealtimeModelV4ClientEvent_"></a>

### Serialize(RealtimeModelV4ClientEvent)


```csharp
public JsonObject? Serialize(RealtimeModelV4ClientEvent clientEvent)
```


Serializes a client event. Returns null when the event has no wire equivalent. Maps to `serialize`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeEventMapper.cs#L271)
