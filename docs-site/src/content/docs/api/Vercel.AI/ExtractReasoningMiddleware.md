---
title: "ExtractReasoningMiddleware"
description: "Splits delimited reasoning, such as <think>...</think>, out of text. Maps to extractReasoningMiddleware."
editUrl: false
prev: false
next: false
sidebar:
  label: "ExtractReasoningMiddleware"
  hidden: true
---

<a id="Vercel_AI_ExtractReasoningMiddleware"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class ExtractReasoningMiddleware : LanguageModelMiddleware, ILanguageModelMiddleware
```


Splits delimited reasoning, such as `<think>...</think>`, out of text. Maps to `extractReasoningMiddleware`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageModelMiddleware](/api/Vercel.AI/LanguageModelMiddleware/)

**Implements:** [ILanguageModelMiddleware](/api/Vercel.AI/ILanguageModelMiddleware/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L166)

## Constructors

<a id="Vercel_AI_ExtractReasoningMiddleware__ctor_"></a>
<a id="Vercel_AI_ExtractReasoningMiddleware__ctor_System_String_System_String_System_Boolean_"></a>

### ExtractReasoningMiddleware(string, string, bool)


```csharp
public ExtractReasoningMiddleware(string tagName = "think", string separator = "\n", bool startWithReasoning = false)
```


Creates middleware for the XML tags `<tagName>` and `</tagName>`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tagName` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tag name without angle brackets. |
| `separator` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Joins reasoning blocks, and the text around them. |
| `startWithReasoning` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) | Prepends the opening tag when the model omits it. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L178)

<a id="Vercel_AI_ExtractReasoningMiddleware__ctor_System_ValueTuple_System_String_System_String__System_String_System_Boolean_"></a>

### ExtractReasoningMiddleware((string Opening, string Closing), string, bool)


```csharp
public ExtractReasoningMiddleware((string Opening, string Closing) tagName, string separator = "\n", bool startWithReasoning = false)
```


Creates middleware for literal delimiters, such as Gemma's thought channel.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tagName` | [(string Opening, string Closing)](https://learn.microsoft.com/dotnet/api/system.string) | Literal opening and closing delimiters. |
| `separator` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Joins reasoning blocks, and the text around them. |
| `startWithReasoning` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) | Prepends the opening delimiter when the model omits it. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L189)

## Methods

<a id="Vercel_AI_ExtractReasoningMiddleware_WrapGenerateAsync_"></a>
<a id="Vercel_AI_ExtractReasoningMiddleware_WrapGenerateAsync_Vercel_AI_LanguageModelWrapContext_System_Threading_CancellationToken_"></a>

### WrapGenerateAsync(LanguageModelWrapContext, CancellationToken)


```csharp
public override Task<LanguageModelGenerateResult> WrapGenerateAsync(LanguageModelWrapContext context, CancellationToken cancellationToken)
```


Wraps a generate call. Maps to `wrapGenerate`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `context` | [LanguageModelWrapContext](/api/Vercel.AI/LanguageModelWrapContext/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelGenerateResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L232)

<a id="Vercel_AI_ExtractReasoningMiddleware_WrapStreamAsync_"></a>
<a id="Vercel_AI_ExtractReasoningMiddleware_WrapStreamAsync_Vercel_AI_LanguageModelWrapContext_System_Threading_CancellationToken_"></a>

### WrapStreamAsync(LanguageModelWrapContext, CancellationToken)


```csharp
public override Task<LanguageModelStreamResult> WrapStreamAsync(LanguageModelWrapContext context, CancellationToken cancellationToken)
```


Wraps a stream call. Maps to `wrapStream`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `context` | [LanguageModelWrapContext](/api/Vercel.AI/LanguageModelWrapContext/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelStreamResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L292)
