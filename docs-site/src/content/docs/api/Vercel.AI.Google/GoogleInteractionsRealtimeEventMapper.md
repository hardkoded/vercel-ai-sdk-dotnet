---
title: "GoogleInteractionsRealtimeEventMapper"
description: "Builds the interaction.create payload and holds the helpers shared by the Gemini Live Interactions API serializer and parser. Maps to the free functions of g..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsRealtimeEventMapper"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeEventMapper"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleInteractionsRealtimeEventMapper
```


Builds the `interaction.create` payload and holds the helpers shared by the Gemini Live Interactions API
serializer and parser. Maps to the free functions of `google-interactions-realtime-event-mapper.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeEventMapper.cs#L18)

## Methods

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeEventMapper_BuildGoogleInteractionsRealtimeCreate_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeEventMapper_BuildGoogleInteractionsRealtimeCreate_Vercel_AI_Provider_RealtimeModelV4SessionConfig_System_String_Vercel_AI_Google_GoogleInteractionsRealtimeConversation_"></a>

### BuildGoogleInteractionsRealtimeCreate(RealtimeModelV4SessionConfig, string, GoogleInteractionsRealtimeConversation)


```csharp
public static JsonObject BuildGoogleInteractionsRealtimeCreate(RealtimeModelV4SessionConfig config, string modelId, GoogleInteractionsRealtimeConversation conversation)
```


Builds the `interaction.create` payload for a normalized session config. `store: false` is always sent
because live interactions require it. Maps to `buildGoogleInteractionsRealtimeCreate`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `config` | [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `conversation` | [GoogleInteractionsRealtimeConversation](/api/Vercel.AI.Google/GoogleInteractionsRealtimeConversation/) |  |

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeEventMapper.cs#L32)
