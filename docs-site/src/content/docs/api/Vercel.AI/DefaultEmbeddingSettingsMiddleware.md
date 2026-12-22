---
title: "DefaultEmbeddingSettingsMiddleware"
description: "Applies default settings for an embedding model. Maps to defaultEmbeddingSettingsMiddleware."
editUrl: false
prev: false
next: false
sidebar:
  label: "DefaultEmbeddingSettingsMiddleware"
  hidden: true
---

<a id="Vercel_AI_DefaultEmbeddingSettingsMiddleware"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class DefaultEmbeddingSettingsMiddleware : EmbeddingModelMiddleware, IEmbeddingModelMiddleware
```


Applies default settings for an embedding model. Maps to `defaultEmbeddingSettingsMiddleware`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [EmbeddingModelMiddleware](/api/Vercel.AI/EmbeddingModelMiddleware/)

**Implements:** [IEmbeddingModelMiddleware](/api/Vercel.AI/IEmbeddingModelMiddleware/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L97)

## Constructors

<a id="Vercel_AI_DefaultEmbeddingSettingsMiddleware__ctor_"></a>
<a id="Vercel_AI_DefaultEmbeddingSettingsMiddleware__ctor_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__"></a>

### `DefaultEmbeddingSettingsMiddleware(IReadOnlyDictionary<string, string>?, IReadOnlyDictionary<string, JsonElement>?)`


```csharp
public DefaultEmbeddingSettingsMiddleware(IReadOnlyDictionary<string, string>? headers = null, IReadOnlyDictionary<string, JsonElement>? providerOptions = null)
```


Creates middleware. `headers` and `providerOptions` are defaults the call overrides.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `providerOptions` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L100)

## Properties

<a id="Vercel_AI_DefaultEmbeddingSettingsMiddleware_Headers_"></a>
<a id="Vercel_AI_DefaultEmbeddingSettingsMiddleware_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; }
```


Default headers.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L111)

<a id="Vercel_AI_DefaultEmbeddingSettingsMiddleware_ProviderOptions_"></a>
<a id="Vercel_AI_DefaultEmbeddingSettingsMiddleware_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }
```


Default provider options.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L114)

## Methods

<a id="Vercel_AI_DefaultEmbeddingSettingsMiddleware_TransformParamsAsync_"></a>
<a id="Vercel_AI_DefaultEmbeddingSettingsMiddleware_TransformParamsAsync_Vercel_AI_Operations_EmbeddingModelCall_Vercel_AI_Operations_IEmbeddingCaller_System_Threading_CancellationToken_"></a>

### TransformParamsAsync(EmbeddingModelCall, IEmbeddingCaller, CancellationToken)


```csharp
public override Task<EmbeddingModelCall> TransformParamsAsync(EmbeddingModelCall call, IEmbeddingCaller model, CancellationToken cancellationToken)
```


Transforms the call before it runs. Maps to `transformParams`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [EmbeddingModelCall](/api/Vercel.AI.Operations/EmbeddingModelCall/) |  |
| `model` | [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;EmbeddingModelCall&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L119)
