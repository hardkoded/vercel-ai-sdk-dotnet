---
title: "ProcessTextStream"
description: "Reads a UTF-8 text stream chunk by chunk. Maps to processTextStream."
editUrl: false
prev: false
next: false
sidebar:
  label: "ProcessTextStream"
  hidden: true
---

<a id="Vercel_AI_Ui_ProcessTextStream"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public static class ProcessTextStream
```


Reads a UTF-8 text stream chunk by chunk. Maps to `processTextStream`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/ProcessTextStream.cs#L11)

## Methods

<a id="Vercel_AI_Ui_ProcessTextStream_ProcessAsync_"></a>
<a id="Vercel_AI_Ui_ProcessTextStream_ProcessAsync_System_IO_Stream_System_Func_System_String_System_Threading_Tasks_Task__System_Threading_CancellationToken_"></a>

### `ProcessAsync(Stream, Func<string, Task>, CancellationToken)`


```csharp
public static Task ProcessAsync(Stream stream, Func<string, Task> onTextPart, CancellationToken cancellationToken = default)
```


Decodes &lt;code class="paramref"&gt;stream&lt;/code&gt; and calls &lt;code class="paramref"&gt;onTextPart&lt;/code&gt; for each decoded chunk.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `stream` | [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream) |  |
| `onTextPart` | [Func&lt;string, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/ProcessTextStream.cs#L14)
