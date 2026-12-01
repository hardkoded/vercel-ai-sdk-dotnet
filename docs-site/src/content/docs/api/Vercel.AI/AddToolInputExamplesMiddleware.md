---
title: "AddToolInputExamplesMiddleware"
description: "Appends the input examples of function tools to their descriptions. It is for providers that do not support inputExamples natively. Maps to addToolInputExamp..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AddToolInputExamplesMiddleware"
  hidden: true
---

<a id="Vercel_AI_AddToolInputExamplesMiddleware"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class AddToolInputExamplesMiddleware : LanguageModelMiddleware, ILanguageModelMiddleware
```


Appends the input examples of function tools to their descriptions. It is for providers that do not support `inputExamples` natively.
Maps to `addToolInputExamplesMiddleware`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageModelMiddleware](/api/Vercel.AI/LanguageModelMiddleware/)

**Implements:** [ILanguageModelMiddleware](/api/Vercel.AI/ILanguageModelMiddleware/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AddToolInputExamplesMiddleware.cs#L14)

## Constructors

<a id="Vercel_AI_AddToolInputExamplesMiddleware__ctor_"></a>
<a id="Vercel_AI_AddToolInputExamplesMiddleware__ctor_System_String_System_Func_Vercel_AI_ToolInputExample_System_Int32_System_String__System_Boolean_"></a>

### `AddToolInputExamplesMiddleware(string, Func<ToolInputExample, int, string>?, bool)`


```csharp
public AddToolInputExamplesMiddleware(string prefix = "Input Examples:", Func<ToolInputExample, int, string>? format = null, bool remove = true)
```


Creates the middleware.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `prefix` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Prepended before the examples. Default `Input Examples:`. |
| `format` | [Func&lt;ToolInputExample, int, string&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) | Formats one example from the example and its index. Default: the compact JSON of the input. |
| `remove` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) | Whether to remove `InputExamples` from the tool after adding them to the description. Default true. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AddToolInputExamplesMiddleware.cs#L24)

## Methods

<a id="Vercel_AI_AddToolInputExamplesMiddleware_TransformParamsAsync_"></a>
<a id="Vercel_AI_AddToolInputExamplesMiddleware_TransformParamsAsync_Vercel_AI_Provider_LanguageModelCallOptions_Vercel_AI_LanguageModelCallType_Vercel_AI_Provider_ILanguageModel_System_Threading_CancellationToken_"></a>

### TransformParamsAsync(LanguageModelCallOptions, LanguageModelCallType, ILanguageModel, CancellationToken)


```csharp
public override Task<LanguageModelCallOptions> TransformParamsAsync(LanguageModelCallOptions options, LanguageModelCallType type, ILanguageModel model, CancellationToken cancellationToken)
```


Transforms the call options before the call. Maps to `transformParams`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [LanguageModelCallOptions](/api/Vercel.AI.Provider/LanguageModelCallOptions/) |  |
| `type` | [LanguageModelCallType](/api/Vercel.AI/LanguageModelCallType/) |  |
| `model` | [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelCallOptions&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AddToolInputExamplesMiddleware.cs#L36)
