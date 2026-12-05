---
title: "DefaultChatTransport"
description: "Chat transport for the UI message stream protocol (server-sent events). Maps to DefaultChatTransport."
editUrl: false
prev: false
next: false
sidebar:
  label: "DefaultChatTransport"
  hidden: true
---

<a id="Vercel_AI_Ui_DefaultChatTransport"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public class DefaultChatTransport : HttpChatTransport, IChatTransport
```


Chat transport for the UI message stream protocol (server-sent events). Maps to `DefaultChatTransport`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [HttpChatTransport](/api/Vercel.AI.Ui/HttpChatTransport/)

**Implements:** [IChatTransport](/api/Vercel.AI.Ui/IChatTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DefaultChatTransport.cs#L22)

## Constructors

<a id="Vercel_AI_Ui_DefaultChatTransport__ctor_"></a>
<a id="Vercel_AI_Ui_DefaultChatTransport__ctor_Vercel_AI_Ui_DefaultChatTransportInitOptions_"></a>

### DefaultChatTransport(DefaultChatTransportInitOptions?)


```csharp
public DefaultChatTransport(DefaultChatTransportInitOptions? options = null)
```


Creates a transport.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [DefaultChatTransportInitOptions](/api/Vercel.AI.Ui/DefaultChatTransportInitOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DefaultChatTransport.cs#L27)

## Properties

<a id="Vercel_AI_Ui_DefaultChatTransport_ResumeStreamIsReplay_"></a>
<a id="Vercel_AI_Ui_DefaultChatTransport_ResumeStreamIsReplay"></a>

### ResumeStreamIsReplay


```csharp
public override bool ResumeStreamIsReplay { get; }
```


Whether reconnecting returns the complete response from its beginning.
Complete replays must reset the streaming message state before processing the first start chunk.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DefaultChatTransport.cs#L34)

## Methods

<a id="Vercel_AI_Ui_DefaultChatTransport_ProcessResponseStream_"></a>
<a id="Vercel_AI_Ui_DefaultChatTransport_ProcessResponseStream_System_IO_Stream_"></a>

### ProcessResponseStream(Stream)


```csharp
protected override IAsyncEnumerable<JsonObject> ProcessResponseStream(Stream stream)
```


Turns the body of a successful response into UI message chunks.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `stream` | [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream) |  |

**Returns:** [IAsyncEnumerable&lt;JsonObject&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DefaultChatTransport.cs#L37)
