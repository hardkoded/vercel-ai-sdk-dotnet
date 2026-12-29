---
title: "EventSourceParser"
description: "Incremental Server-Sent Events parser. A UTF-8 BOM is ignored at the start of the stream. A line that ends in a trailing carriage return, which can be half o..."
editUrl: false
prev: false
next: false
sidebar:
  label: "EventSourceParser"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_EventSourceParser"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class EventSourceParser
```


Incremental Server-Sent Events parser. A UTF-8 BOM is ignored at the start of the
stream. A line that ends in a trailing carriage return, which can be half of a
`\r\n` line ending, is held until a later chunk has a line break.
`[DONE]` is ordinary data.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/EventSourceParser.cs#L58)

## Constructors

<a id="Vercel_AI_ProviderUtils_EventSourceParser__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_EventSourceParser__ctor_System_Nullable_System_Int32__"></a>

### EventSourceParser(int?)


```csharp
public EventSourceParser(int? maxBufferSize = null)
```


Creates a parser.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `maxBufferSize` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) | Maximum number of characters buffered for one event (the `maxBufferSize` option of `eventsource-parser`). [Feed(string, Action&lt;EventSourceMessage&gt;, Action&lt;int&gt;, Action&lt;string&gt;, Action&lt;string&gt;)](#Vercel_AI_ProviderUtils_EventSourceParser_Feed_System_String_System_Action_Vercel_AI_ProviderUtils_EventSourceMessage__System_Action_System_Int32__System_Action_System_String__System_Action_System_String__) throws a [ParseError](/api/Vercel.AI.ProviderUtils/ParseError/) of type `max-buffer-size-exceeded` when it is exceeded, and every later call throws until [Reset(bool, Action&lt;int&gt;, Action&lt;string&gt;, Action&lt;string&gt;)](#Vercel_AI_ProviderUtils_EventSourceParser_Reset_System_Boolean_System_Action_System_Int32__System_Action_System_String__System_Action_System_String__). Null means no limit. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/EventSourceParser.cs#L78)

## Methods

<a id="Vercel_AI_ProviderUtils_EventSourceParser_Feed_"></a>
<a id="Vercel_AI_ProviderUtils_EventSourceParser_Feed_System_String_System_Action_Vercel_AI_ProviderUtils_EventSourceMessage__System_Action_System_Int32__System_Action_System_String__System_Action_System_String__"></a>

### `Feed(string?, Action<EventSourceMessage>, Action<int>?, Action<string>?, Action<string>?)`


```csharp
public void Feed(string? chunk, Action<EventSourceMessage> onEvent, Action<int>? onRetry = null, Action<string>? onComment = null, Action<string>? onError = null)
```


Feeds the next text chunk. Callbacks run for events completed by this chunk. The maximum
buffer size is checked after each line, so the callbacks of earlier events in the chunk
run before a [ParseError](/api/Vercel.AI.ProviderUtils/ParseError/) is thrown. As in `eventsource-parser`, a single
`data:` line that a blank line follows, in text without a carriage return, is not checked.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `chunk` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `onEvent` | [Action&lt;EventSourceMessage&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onRetry` | [Action&lt;int&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onComment` | [Action&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onError` | [Action&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception) | The parser exceeded its maximum buffer size and was not reset. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/EventSourceParser.cs#L92)

<a id="Vercel_AI_ProviderUtils_EventSourceParser_Reset_"></a>
<a id="Vercel_AI_ProviderUtils_EventSourceParser_Reset_System_Boolean_System_Action_System_Int32__System_Action_System_String__System_Action_System_String__"></a>

### `Reset(bool, Action<int>?, Action<string>?, Action<string>?)`


```csharp
public void Reset(bool consume = false, Action<int>? onRetry = null, Action<string>? onComment = null, Action<string>? onError = null)
```


Clears parser state. When `consume` is true, an incomplete
line is parsed first. That can report `retry`, comments, and errors.
It does not dispatch a data event.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `consume` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `onRetry` | [Action&lt;int&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onComment` | [Action&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onError` | [Action&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/EventSourceParser.cs#L195)
