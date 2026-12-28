---
title: "SseParser"
description: "Reads the data of Server-Sent Events with EventSourceParser."
editUrl: false
prev: false
next: false
sidebar:
  label: "SseParser"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_SseParser"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class SseParser
```


Reads the `data` of Server-Sent Events with [EventSourceParser](/api/Vercel.AI.ProviderUtils/EventSourceParser/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SseParser.cs#L8)

## Methods

<a id="Vercel_AI_ProviderUtils_SseParser_ReadDataAsync_"></a>
<a id="Vercel_AI_ProviderUtils_SseParser_ReadDataAsync_System_IO_Stream_System_Threading_CancellationToken_System_Int32_"></a>

### ReadDataAsync(Stream, CancellationToken, int)


```csharp
public static IAsyncEnumerable<string> ReadDataAsync(Stream stream, CancellationToken cancellationToken = default, int maxEventSize = 67108864)
```


Yields event data. An event whose data is `[DONE]` is ignored, as upstream's
`parseJsonEventStream` does.
Multi-line data fields are joined with newlines.
As upstream does, an event that no blank line ends before the stream does is dropped.
An event larger than `maxEventSize` characters fails the stream with a
[ParseError](/api/Vercel.AI.ProviderUtils/ParseError/) of type `max-buffer-size-exceeded`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `stream` | [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `maxEventSize` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |

**Returns:** [IAsyncEnumerable&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/SseParser.cs#L18)
