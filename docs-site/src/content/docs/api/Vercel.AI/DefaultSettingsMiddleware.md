---
title: "DefaultSettingsMiddleware"
description: "Fills call settings the caller left unset. Maps to defaultSettingsMiddleware."
editUrl: false
prev: false
next: false
sidebar:
  label: "DefaultSettingsMiddleware"
  hidden: true
---

<a id="Vercel_AI_DefaultSettingsMiddleware"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class DefaultSettingsMiddleware : LanguageModelMiddleware, ILanguageModelMiddleware
```


Fills call settings the caller left unset. Maps to `defaultSettingsMiddleware`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageModelMiddleware](/api/Vercel.AI/LanguageModelMiddleware/)

**Implements:** [ILanguageModelMiddleware](/api/Vercel.AI/ILanguageModelMiddleware/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L878)

## Constructors

<a id="Vercel_AI_DefaultSettingsMiddleware__ctor_"></a>
<a id="Vercel_AI_DefaultSettingsMiddleware__ctor_Vercel_AI_Provider_LanguageModelCallOptions_"></a>

### DefaultSettingsMiddleware(LanguageModelCallOptions)


```csharp
public DefaultSettingsMiddleware(LanguageModelCallOptions settings)
```


Creates middleware. Every setting of &lt;code class="paramref"&gt;settings&lt;/code&gt; other than the prompt is a default.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `settings` | [LanguageModelCallOptions](/api/Vercel.AI.Provider/LanguageModelCallOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L881)

## Properties

<a id="Vercel_AI_DefaultSettingsMiddleware_Settings_"></a>
<a id="Vercel_AI_DefaultSettingsMiddleware_Settings"></a>

### Settings


```csharp
public LanguageModelCallOptions Settings { get; }
```


The default settings.

**Value:** [LanguageModelCallOptions](/api/Vercel.AI.Provider/LanguageModelCallOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L887)

## Methods

<a id="Vercel_AI_DefaultSettingsMiddleware_TransformParamsAsync_"></a>
<a id="Vercel_AI_DefaultSettingsMiddleware_TransformParamsAsync_Vercel_AI_Provider_LanguageModelCallOptions_Vercel_AI_LanguageModelCallType_Vercel_AI_Provider_ILanguageModel_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L890)
