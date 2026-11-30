---
title: "LanguageModelMiddleware"
description: "Passes every operation through. Override what the middleware changes."
editUrl: false
prev: false
next: false
sidebar:
  label: "LanguageModelMiddleware"
  hidden: true
---

<a id="Vercel_AI_LanguageModelMiddleware"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public abstract class LanguageModelMiddleware : ILanguageModelMiddleware
```


Passes every operation through. Override what the middleware changes.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ILanguageModelMiddleware](/api/Vercel.AI/ILanguageModelMiddleware/)

**Derived:** [AddToolInputExamplesMiddleware](/api/Vercel.AI/AddToolInputExamplesMiddleware/), [DefaultInstructionsMiddleware](/api/Vercel.AI/DefaultInstructionsMiddleware/), [DefaultSettingsMiddleware](/api/Vercel.AI/DefaultSettingsMiddleware/), [ExtractJsonMiddleware](/api/Vercel.AI/ExtractJsonMiddleware/), [ExtractReasoningMiddleware](/api/Vercel.AI/ExtractReasoningMiddleware/), [SimulateStreamingMiddleware](/api/Vercel.AI/SimulateStreamingMiddleware/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L93)

## Methods

<a id="Vercel_AI_LanguageModelMiddleware_OverrideModelId_"></a>
<a id="Vercel_AI_LanguageModelMiddleware_OverrideModelId_Vercel_AI_Provider_ILanguageModel_"></a>

### OverrideModelId(ILanguageModel)


```csharp
public virtual string? OverrideModelId(ILanguageModel model)
```


Overrides the model id. Null keeps the model's. Maps to `overrideModelId`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L119)

<a id="Vercel_AI_LanguageModelMiddleware_OverrideProvider_"></a>
<a id="Vercel_AI_LanguageModelMiddleware_OverrideProvider_Vercel_AI_Provider_ILanguageModel_"></a>

### OverrideProvider(ILanguageModel)


```csharp
public virtual string? OverrideProvider(ILanguageModel model)
```


Overrides the provider id. Null keeps the model's. Maps to `overrideProvider`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L116)

<a id="Vercel_AI_LanguageModelMiddleware_OverrideSupportedUrls_"></a>
<a id="Vercel_AI_LanguageModelMiddleware_OverrideSupportedUrls_Vercel_AI_Provider_ILanguageModel_"></a>

### OverrideSupportedUrls(ILanguageModel)


```csharp
public virtual IReadOnlyDictionary<string, string>? OverrideSupportedUrls(ILanguageModel model)
```


Overrides the supported URLs. Null keeps the model's. Maps to `overrideSupportedUrls`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/) |  |

**Returns:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L122)

<a id="Vercel_AI_LanguageModelMiddleware_TransformParamsAsync_"></a>
<a id="Vercel_AI_LanguageModelMiddleware_TransformParamsAsync_Vercel_AI_Provider_LanguageModelCallOptions_Vercel_AI_LanguageModelCallType_Vercel_AI_Provider_ILanguageModel_System_Threading_CancellationToken_"></a>

### TransformParamsAsync(LanguageModelCallOptions, LanguageModelCallType, ILanguageModel, CancellationToken)


```csharp
public virtual Task<LanguageModelCallOptions> TransformParamsAsync(LanguageModelCallOptions options, LanguageModelCallType type, ILanguageModel model, CancellationToken cancellationToken)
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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L96)

<a id="Vercel_AI_LanguageModelMiddleware_WrapGenerateAsync_"></a>
<a id="Vercel_AI_LanguageModelMiddleware_WrapGenerateAsync_Vercel_AI_LanguageModelWrapContext_System_Threading_CancellationToken_"></a>

### WrapGenerateAsync(LanguageModelWrapContext, CancellationToken)


```csharp
public virtual Task<LanguageModelGenerateResult> WrapGenerateAsync(LanguageModelWrapContext context, CancellationToken cancellationToken)
```


Wraps a generate call. Maps to `wrapGenerate`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `context` | [LanguageModelWrapContext](/api/Vercel.AI/LanguageModelWrapContext/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelGenerateResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L104)

<a id="Vercel_AI_LanguageModelMiddleware_WrapStreamAsync_"></a>
<a id="Vercel_AI_LanguageModelMiddleware_WrapStreamAsync_Vercel_AI_LanguageModelWrapContext_System_Threading_CancellationToken_"></a>

### WrapStreamAsync(LanguageModelWrapContext, CancellationToken)


```csharp
public virtual Task<LanguageModelStreamResult> WrapStreamAsync(LanguageModelWrapContext context, CancellationToken cancellationToken)
```


Wraps a stream call. Maps to `wrapStream`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `context` | [LanguageModelWrapContext](/api/Vercel.AI/LanguageModelWrapContext/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelStreamResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L110)
