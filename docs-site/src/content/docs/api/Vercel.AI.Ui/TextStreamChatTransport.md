---
title: "TextStreamChatTransport"
description: "Chat transport for endpoints that stream plain text. Maps to TextStreamChatTransport."
editUrl: false
prev: false
next: false
sidebar:
  label: "TextStreamChatTransport"
  hidden: true
---

<a id="Vercel_AI_Ui_TextStreamChatTransport"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public class TextStreamChatTransport : HttpChatTransport, IChatTransport
```


Chat transport for endpoints that stream plain text. Maps to `TextStreamChatTransport`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [HttpChatTransport](/api/Vercel.AI.Ui/HttpChatTransport/)

**Implements:** [IChatTransport](/api/Vercel.AI.Ui/IChatTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/TextStreamChatTransport.cs#L14)

## Constructors

<a id="Vercel_AI_Ui_TextStreamChatTransport__ctor_"></a>
<a id="Vercel_AI_Ui_TextStreamChatTransport__ctor_Vercel_AI_Ui_HttpChatTransportInitOptions_"></a>

### TextStreamChatTransport(HttpChatTransportInitOptions?)


```csharp
public TextStreamChatTransport(HttpChatTransportInitOptions? options = null)
```


Creates a transport.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [HttpChatTransportInitOptions](/api/Vercel.AI.Ui/HttpChatTransportInitOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/TextStreamChatTransport.cs#L17)

## Methods

<a id="Vercel_AI_Ui_TextStreamChatTransport_ProcessResponseStream_"></a>
<a id="Vercel_AI_Ui_TextStreamChatTransport_ProcessResponseStream_System_IO_Stream_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/TextStreamChatTransport.cs#L21)
