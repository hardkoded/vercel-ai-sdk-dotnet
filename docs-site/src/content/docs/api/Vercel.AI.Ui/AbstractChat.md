---
title: "AbstractChat"
description: "Abstract base of a chat. It holds the state machine of sending, streaming, stopping, resuming and queueing messages. Maps to AbstractChat."
editUrl: false
prev: false
next: false
sidebar:
  label: "AbstractChat"
  hidden: true
---

<a id="Vercel_AI_Ui_AbstractChat"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public abstract class AbstractChat
```


Abstract base of a chat. It holds the state machine of sending, streaming, stopping, resuming and queueing messages.
Maps to `AbstractChat`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L230)

## Constructors

<a id="Vercel_AI_Ui_AbstractChat__ctor_"></a>
<a id="Vercel_AI_Ui_AbstractChat__ctor_Vercel_AI_Ui_ChatInit_Vercel_AI_Ui_IChatState_"></a>

### AbstractChat(ChatInit, IChatState)


```csharp
protected AbstractChat(ChatInit init, IChatState state)
```


Creates a chat. Maps to the constructor of `AbstractChat`, which receives the state in its options.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `init` | [ChatInit](/api/Vercel.AI.Ui/ChatInit/) |  |
| `state` | [IChatState](/api/Vercel.AI.Ui/IChatState/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L264)

## Properties

<a id="Vercel_AI_Ui_AbstractChat_Error_"></a>
<a id="Vercel_AI_Ui_AbstractChat_Error"></a>

### Error


```csharp
public Exception? Error { get; }
```


The error of the last request, if any.

**Value:** [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L297)

<a id="Vercel_AI_Ui_AbstractChat_ExperimentalQueuedMessages_"></a>
<a id="Vercel_AI_Ui_AbstractChat_ExperimentalQueuedMessages"></a>

### ExperimentalQueuedMessages


```csharp
public IReadOnlyList<UIMessage> ExperimentalQueuedMessages { get; }
```


Experimental. Messages that wait to be sent when [ExperimentalQueue](/api/Vercel.AI.Ui/ChatInit/#Vercel_AI_Ui_ChatInit_ExperimentalQueue) is enabled, in the order they will be sent.

**Value:** [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L311)

<a id="Vercel_AI_Ui_AbstractChat_GenerateId_"></a>
<a id="Vercel_AI_Ui_AbstractChat_GenerateId"></a>

### GenerateId


```csharp
public Func<string> GenerateId { get; }
```


Generates the ids of messages and of the chat.

**Value:** [Func&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L287)

<a id="Vercel_AI_Ui_AbstractChat_Id_"></a>
<a id="Vercel_AI_Ui_AbstractChat_Id"></a>

### Id


```csharp
public string Id { get; }
```


A unique identifier for the chat. It is generated when first accessed.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L275)

<a id="Vercel_AI_Ui_AbstractChat_LastMessage_"></a>
<a id="Vercel_AI_Ui_AbstractChat_LastMessage"></a>

### LastMessage


```csharp
public UIMessage? LastMessage { get; }
```


The last message of the chat, if any.

**Value:** [UIMessage](/api/Vercel.AI.Ui/UIMessage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L307)

<a id="Vercel_AI_Ui_AbstractChat_Messages_"></a>
<a id="Vercel_AI_Ui_AbstractChat_Messages"></a>

### Messages


```csharp
public IReadOnlyList<UIMessage> Messages { get; set; }
```


The messages of the chat.

**Value:** [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L300)

<a id="Vercel_AI_Ui_AbstractChat_State_"></a>
<a id="Vercel_AI_Ui_AbstractChat_State"></a>

### State


```csharp
protected IChatState State { get; }
```


The state of the chat.

**Value:** [IChatState](/api/Vercel.AI.Ui/IChatState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L317)

<a id="Vercel_AI_Ui_AbstractChat_Status_"></a>
<a id="Vercel_AI_Ui_AbstractChat_Status"></a>

### Status


```csharp
public ChatStatus Status { get; }
```


The status of the chat: [Submitted](/api/Vercel.AI.Ui/ChatStatus/#Vercel_AI_Ui_ChatStatus_Submitted) while the message waits for the start of the response stream,
[Streaming](/api/Vercel.AI.Ui/ChatStatus/#Vercel_AI_Ui_ChatStatus_Streaming) while the response streams in, [Ready](/api/Vercel.AI.Ui/ChatStatus/#Vercel_AI_Ui_ChatStatus_Ready) when the full response
has been processed and [Error](/api/Vercel.AI.Ui/ChatStatus/#Vercel_AI_Ui_ChatStatus_Error) when the request failed.

**Value:** [ChatStatus](/api/Vercel.AI.Ui/ChatStatus/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L294)

## Methods

<a id="Vercel_AI_Ui_AbstractChat_AddToolApprovalResponseAsync_"></a>
<a id="Vercel_AI_Ui_AbstractChat_AddToolApprovalResponseAsync_Vercel_AI_Ui_ChatAddToolApprovalResponseOptions_"></a>

### AddToolApprovalResponseAsync(ChatAddToolApprovalResponseOptions)


```csharp
public Task AddToolApprovalResponseAsync(ChatAddToolApprovalResponseOptions response)
```


Adds a tool approval response to the chat. Maps to `addToolApprovalResponse`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [ChatAddToolApprovalResponseOptions](/api/Vercel.AI.Ui/ChatAddToolApprovalResponseOptions/) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L679)

<a id="Vercel_AI_Ui_AbstractChat_AddToolOutputAsync_"></a>
<a id="Vercel_AI_Ui_AbstractChat_AddToolOutputAsync_Vercel_AI_Ui_ChatAddToolOutputOptions_"></a>

### AddToolOutputAsync(ChatAddToolOutputOptions)


```csharp
public Task AddToolOutputAsync(ChatAddToolOutputOptions output)
```


Adds a tool output to the chat. Maps to `addToolOutput`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `output` | [ChatAddToolOutputOptions](/api/Vercel.AI.Ui/ChatAddToolOutputOptions/) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L746)

<a id="Vercel_AI_Ui_AbstractChat_AddToolResultAsync_"></a>
<a id="Vercel_AI_Ui_AbstractChat_AddToolResultAsync_Vercel_AI_Ui_ChatAddToolOutputOptions_"></a>

### AddToolResultAsync(ChatAddToolOutputOptions)


```csharp
[Obsolete("Use AddToolOutputAsync.")]
public Task AddToolResultAsync(ChatAddToolOutputOptions output)
```


Deprecated. Use [AddToolOutputAsync(ChatAddToolOutputOptions)](#Vercel_AI_Ui_AbstractChat_AddToolOutputAsync_Vercel_AI_Ui_ChatAddToolOutputOptions_). Maps to `addToolResult`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `output` | [ChatAddToolOutputOptions](/api/Vercel.AI.Ui/ChatAddToolOutputOptions/) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L820)

<a id="Vercel_AI_Ui_AbstractChat_ClearError_"></a>
<a id="Vercel_AI_Ui_AbstractChat_ClearError"></a>

### ClearError()


```csharp
public void ClearError()
```


Clears the error state and sets the status to ready if the chat is in an error state.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L669)

<a id="Vercel_AI_Ui_AbstractChat_DisposeAsync_"></a>
<a id="Vercel_AI_Ui_AbstractChat_DisposeAsync"></a>

### DisposeAsync()


```csharp
public Task DisposeAsync()
```


Stops active work and releases resources owned by the chat transport. Maps to `dispose`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L877)

<a id="Vercel_AI_Ui_AbstractChat_ExperimentalRemoveQueuedMessage_"></a>
<a id="Vercel_AI_Ui_AbstractChat_ExperimentalRemoveQueuedMessage_System_String_"></a>

### ExperimentalRemoveQueuedMessage(string)


```csharp
public void ExperimentalRemoveQueuedMessage(string id)
```


Experimental. Removes a queued message so it is not sent.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `id` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L337)

<a id="Vercel_AI_Ui_AbstractChat_ExperimentalSendQueuedMessageNowAsync_"></a>
<a id="Vercel_AI_Ui_AbstractChat_ExperimentalSendQueuedMessageNowAsync_System_String_"></a>

### ExperimentalSendQueuedMessageNowAsync(string)


```csharp
public Task ExperimentalSendQueuedMessageNowAsync(string id)
```


Experimental. Stops the response in progress and sends the queued message with the given id next.
The rest of the queue is sent after it.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `id` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L347)

<a id="Vercel_AI_Ui_AbstractChat_RegenerateAsync_"></a>
<a id="Vercel_AI_Ui_AbstractChat_RegenerateAsync_Vercel_AI_Ui_ChatRegenerateOptions_System_Threading_CancellationToken_"></a>

### RegenerateAsync(ChatRegenerateOptions?, CancellationToken)


```csharp
public Task RegenerateAsync(ChatRegenerateOptions? options = null, CancellationToken cancellationToken = default)
```


Regenerates the assistant message with the provided message id.
If no message id is provided, the last assistant message is regenerated.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ChatRegenerateOptions](/api/Vercel.AI.Ui/ChatRegenerateOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L594)

<a id="Vercel_AI_Ui_AbstractChat_ResumeStreamAsync_"></a>
<a id="Vercel_AI_Ui_AbstractChat_ResumeStreamAsync_Vercel_AI_Ui_ChatRequestOptions_System_Threading_CancellationToken_"></a>

### ResumeStreamAsync(ChatRequestOptions?, CancellationToken)


```csharp
public Task ResumeStreamAsync(ChatRequestOptions? options = null, CancellationToken cancellationToken = default)
```


Attempts to resume an ongoing streaming response.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ChatRequestOptions](/api/Vercel.AI.Ui/ChatRequestOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L631)

<a id="Vercel_AI_Ui_AbstractChat_ResumeStreamIfDisconnectedAsync_"></a>
<a id="Vercel_AI_Ui_AbstractChat_ResumeStreamIfDisconnectedAsync_System_Func_System_Boolean__System_Threading_CancellationToken_"></a>

### `ResumeStreamIfDisconnectedAsync(Func<bool>?, CancellationToken)`


```csharp
public Task ResumeStreamIfDisconnectedAsync(Func<bool>? shouldResume = null, CancellationToken cancellationToken = default)
```


Resumes the stream if the latest response ended with a resumable network disconnect. If a response is still active,
it waits for it to settle first so disconnects reported shortly after the caller's trigger are handled.
Maps to `~resumeStreamIfDisconnected`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `shouldResume` | [Func&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L645)

<a id="Vercel_AI_Ui_AbstractChat_SendMessageAsync_"></a>
<a id="Vercel_AI_Ui_AbstractChat_SendMessageAsync_Vercel_AI_Ui_SendMessageInput_Vercel_AI_Ui_ChatRequestOptions_System_Threading_CancellationToken_"></a>

### SendMessageAsync(SendMessageInput?, ChatRequestOptions?, CancellationToken)


```csharp
public Task SendMessageAsync(SendMessageInput? message = null, ChatRequestOptions? options = null, CancellationToken cancellationToken = default)
```


Sends a message, or the answered tool approvals when &lt;code class="paramref"&gt;message&lt;/code&gt; is null. This triggers the API call
to fetch the assistant's response. If [MessageId](/api/Vercel.AI.Ui/SendMessageInput/#Vercel_AI_Ui_SendMessageInput_MessageId) is provided, the message is replaced.
Maps to `sendMessage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [SendMessageInput](/api/Vercel.AI.Ui/SendMessageInput/) |  |
| `options` | [ChatRequestOptions](/api/Vercel.AI.Ui/ChatRequestOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L377)

<a id="Vercel_AI_Ui_AbstractChat_SetStatus_"></a>
<a id="Vercel_AI_Ui_AbstractChat_SetStatus_Vercel_AI_Ui_ChatStatus_System_Exception_"></a>

### SetStatus(ChatStatus, Exception?)


```csharp
protected void SetStatus(ChatStatus status, Exception? error = null)
```


Sets the status and the error. Maps to `setStatus`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `status` | [ChatStatus](/api/Vercel.AI.Ui/ChatStatus/) |  |
| `error` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L320)

<a id="Vercel_AI_Ui_AbstractChat_StopAsync_"></a>
<a id="Vercel_AI_Ui_AbstractChat_StopAsync"></a>

### StopAsync()


```csharp
public Task StopAsync()
```


Aborts the current request, keeps the generated tokens if any, and waits for the request pipeline to finish.
Maps to `stop`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L827)
