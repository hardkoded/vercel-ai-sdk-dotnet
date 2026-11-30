---
title: "UIMessageStreams"
description: "Creates UI message streams. Maps to createUIMessageStream."
editUrl: false
prev: false
next: false
sidebar:
  label: "UIMessageStreams"
  hidden: true
---

<a id="Vercel_AI_AspNetCore_UIMessageStreams"></a>

Namespace: [Vercel.AI.AspNetCore](/api/Vercel.AI.AspNetCore/)


```csharp
public static class UIMessageStreams
```


Creates UI message streams. Maps to `createUIMessageStream`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateUIMessageStream.cs#L49)

## Methods

<a id="Vercel_AI_AspNetCore_UIMessageStreams_CreateUIMessageStream_"></a>
<a id="Vercel_AI_AspNetCore_UIMessageStreams_CreateUIMessageStream_Vercel_AI_AspNetCore_CreateUIMessageStreamOptions_"></a>

### CreateUIMessageStream(CreateUIMessageStreamOptions)


```csharp
public static ReadableStream<JsonObject> CreateUIMessageStream(CreateUIMessageStreamOptions options)
```


Creates a UI message stream that can be used to send messages to the client.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [CreateUIMessageStreamOptions](/api/Vercel.AI.AspNetCore/CreateUIMessageStreamOptions/) | The execute function, error handler, persistence and callback options. |

**Returns:** `ReadableStream&lt;JsonObject&gt;` — A stream of UI message chunks.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AspNetCore/CreateUIMessageStream.cs#L54)
