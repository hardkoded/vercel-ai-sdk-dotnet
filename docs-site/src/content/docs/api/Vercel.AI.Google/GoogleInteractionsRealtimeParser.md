---
title: "GoogleInteractionsRealtimeParser"
description: "Stateful server event parser for one live interaction. Interactions events carry no response or item ids, so synthetic ids are derived from interaction.statu..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsRealtimeParser"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeParser"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsRealtimeParser
```


Stateful server event parser for one live interaction. Interactions events carry no response or item ids, so
synthetic ids are derived from `interaction.status_update` turns and transcript ids. Maps to
`GoogleInteractionsRealtimeParser`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeEventMapper.cs#L680)

## Constructors

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeParser__ctor_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeParser__ctor_Vercel_AI_Google_GoogleInteractionsRealtimeConversation_System_Collections_Concurrent_ConcurrentDictionary_System_String_System_String__"></a>

### `GoogleInteractionsRealtimeParser(GoogleInteractionsRealtimeConversation, ConcurrentDictionary<string, string>?)`


```csharp
public GoogleInteractionsRealtimeParser(GoogleInteractionsRealtimeConversation conversation, ConcurrentDictionary<string, string>? callNames = null)
```


Creates a parser. `callNames` holds the function names by call id, shared with the model's
serializer (maps to `GoogleInteractionsCallNames`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `conversation` | [GoogleInteractionsRealtimeConversation](/api/Vercel.AI.Google/GoogleInteractionsRealtimeConversation/) |  |
| `callNames` | [ConcurrentDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentdictionary-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeEventMapper.cs#L702)

## Methods

<a id="Vercel_AI_Google_GoogleInteractionsRealtimeParser_Parse_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsRealtimeParser_Parse_System_Text_Json_JsonElement_"></a>

### Parse(JsonElement)


```csharp
public IReadOnlyList<RealtimeModelV4ServerEvent> Parse(JsonElement raw)
```


Parses one server frame into normalized events. Maps to `parse`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `raw` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [IReadOnlyList&lt;RealtimeModelV4ServerEvent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsRealtimeEventMapper.cs#L719)
