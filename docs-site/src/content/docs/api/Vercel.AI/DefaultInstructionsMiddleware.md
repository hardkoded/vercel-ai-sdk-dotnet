---
title: "DefaultInstructionsMiddleware"
description: "Prepends default instructions when the prompt has no system message. Maps to defaultInstructionsMiddleware."
editUrl: false
prev: false
next: false
sidebar:
  label: "DefaultInstructionsMiddleware"
  hidden: true
---

<a id="Vercel_AI_DefaultInstructionsMiddleware"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class DefaultInstructionsMiddleware : LanguageModelMiddleware, ILanguageModelMiddleware
```


Prepends default instructions when the prompt has no system message. Maps to `defaultInstructionsMiddleware`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageModelMiddleware](/api/Vercel.AI/LanguageModelMiddleware/)

**Implements:** [ILanguageModelMiddleware](/api/Vercel.AI/ILanguageModelMiddleware/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L1019)

## Constructors

<a id="Vercel_AI_DefaultInstructionsMiddleware__ctor_"></a>
<a id="Vercel_AI_DefaultInstructionsMiddleware__ctor_System_Collections_Generic_IEnumerable_Vercel_AI_Provider_SystemModelMessage__"></a>

### `DefaultInstructionsMiddleware(IEnumerable<SystemModelMessage>)`


```csharp
public DefaultInstructionsMiddleware(IEnumerable<SystemModelMessage> instructions)
```


Creates middleware with several system messages, kept in order.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `instructions` | [IEnumerable&lt;SystemModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L1028)

<a id="Vercel_AI_DefaultInstructionsMiddleware__ctor_System_String_"></a>

### DefaultInstructionsMiddleware(string)


```csharp
public DefaultInstructionsMiddleware(string instructions)
```


Creates middleware with one system message.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `instructions` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L1024)

## Properties

<a id="Vercel_AI_DefaultInstructionsMiddleware_Instructions_"></a>
<a id="Vercel_AI_DefaultInstructionsMiddleware_Instructions"></a>

### Instructions


```csharp
public IReadOnlyList<SystemModelMessage> Instructions { get; }
```


Instructions to prepend.

**Value:** [IReadOnlyList&lt;SystemModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L1036)

## Methods

<a id="Vercel_AI_DefaultInstructionsMiddleware_TransformParamsAsync_"></a>
<a id="Vercel_AI_DefaultInstructionsMiddleware_TransformParamsAsync_Vercel_AI_Provider_LanguageModelCallOptions_Vercel_AI_LanguageModelCallType_Vercel_AI_Provider_ILanguageModel_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L1039)
