---
title: "ChatInit"
description: "Options of AbstractChat. Maps to ChatInit."
editUrl: false
prev: false
next: false
sidebar:
  label: "ChatInit"
  hidden: true
---

<a id="Vercel_AI_Ui_ChatInit"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public class ChatInit
```


Options of [AbstractChat](/api/Vercel.AI.Ui/AbstractChat/). Maps to `ChatInit`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L105)

## Properties

<a id="Vercel_AI_Ui_ChatInit_DataPartSchemas_"></a>
<a id="Vercel_AI_Ui_ChatInit_DataPartSchemas"></a>

### DataPartSchemas


```csharp
public IReadOnlyDictionary<string, JsonNode>? DataPartSchemas { get; init; }
```


JSON Schemas of data parts, keyed by the part name without the `data-` prefix.

**Value:** [IReadOnlyDictionary&lt;string, JsonNode&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L114)

<a id="Vercel_AI_Ui_ChatInit_ExperimentalQueue_"></a>
<a id="Vercel_AI_Ui_ChatInit_ExperimentalQueue"></a>

### ExperimentalQueue


```csharp
public bool ExperimentalQueue { get; init; }
```


Experimental. Queue messages that are sent while a response is in progress or while the assistant waits for a tool
result or approval, and send them one at a time after each response finishes. Stopping, an error or an interrupted
response pauses the queue until the next message is sent. Editing a message or regenerating clears the queue.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L150)

<a id="Vercel_AI_Ui_ChatInit_GenerateId_"></a>
<a id="Vercel_AI_Ui_ChatInit_GenerateId"></a>

### GenerateId


```csharp
public Func<string>? GenerateId { get; init; }
```


Generates the ids of messages and of the chat. The default is the AI SDK id generator.

**Value:** [Func&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L120)

<a id="Vercel_AI_Ui_ChatInit_Id_"></a>
<a id="Vercel_AI_Ui_ChatInit_Id"></a>

### Id


```csharp
public string? Id { get; init; }
```


A unique identifier for the chat. If not provided, a random one is generated when first accessed.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L108)

<a id="Vercel_AI_Ui_ChatInit_MessageMetadataSchema_"></a>
<a id="Vercel_AI_Ui_ChatInit_MessageMetadataSchema"></a>

### MessageMetadataSchema


```csharp
public JsonNode? MessageMetadataSchema { get; init; }
```


A JSON Schema that the message metadata must match.

**Value:** [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L111)

<a id="Vercel_AI_Ui_ChatInit_Messages_"></a>
<a id="Vercel_AI_Ui_ChatInit_Messages"></a>

### Messages


```csharp
public IReadOnlyList<UIMessage>? Messages { get; init; }
```


The initial messages.

**Value:** [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L117)

<a id="Vercel_AI_Ui_ChatInit_OnData_"></a>
<a id="Vercel_AI_Ui_ChatInit_OnData"></a>

### OnData


```csharp
public Action<JsonObject>? OnData { get; init; }
```


Called when a data part is received.

**Value:** [Action&lt;JsonObject&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L138)

<a id="Vercel_AI_Ui_ChatInit_OnError_"></a>
<a id="Vercel_AI_Ui_ChatInit_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; init; }
```


Called when an error is encountered.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L126)

<a id="Vercel_AI_Ui_ChatInit_OnFinish_"></a>
<a id="Vercel_AI_Ui_ChatInit_OnFinish"></a>

### OnFinish


```csharp
public Action<ChatOnFinishOptions>? OnFinish { get; init; }
```


Called when the assistant response has finished streaming.

**Value:** [Action&lt;ChatOnFinishOptions&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L135)

<a id="Vercel_AI_Ui_ChatInit_OnToolCall_"></a>
<a id="Vercel_AI_Ui_ChatInit_OnToolCall"></a>

### OnToolCall


```csharp
public Func<JsonObject, Task>? OnToolCall { get; init; }
```


Called when a tool call is received, for automatic client-side tool execution. It receives the tool call chunk.
To add the tool output, call [AddToolOutputAsync(ChatAddToolOutputOptions)](/api/Vercel.AI.Ui/AbstractChat/#Vercel_AI_Ui_AbstractChat_AddToolOutputAsync_Vercel_AI_Ui_ChatAddToolOutputOptions_) without awaiting it inside this callback.

**Value:** [Func&lt;JsonObject, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L132)

<a id="Vercel_AI_Ui_ChatInit_SendAutomaticallyWhen_"></a>
<a id="Vercel_AI_Ui_ChatInit_SendAutomaticallyWhen"></a>

### SendAutomaticallyWhen


```csharp
public Func<IReadOnlyList<UIMessage>, Task<bool>>? SendAutomaticallyWhen { get; init; }
```


Called when the stream is finished or a tool call is added, to determine if the current messages should be resubmitted.

**Value:** [Func&lt;IReadOnlyList&lt;UIMessage&gt;, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L143)

<a id="Vercel_AI_Ui_ChatInit_Transport_"></a>
<a id="Vercel_AI_Ui_ChatInit_Transport"></a>

### Transport


```csharp
public IChatTransport? Transport { get; init; }
```


The transport of the chat. The default is [DefaultChatTransport](/api/Vercel.AI.Ui/DefaultChatTransport/).

**Value:** [IChatTransport](/api/Vercel.AI.Ui/IChatTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L123)
