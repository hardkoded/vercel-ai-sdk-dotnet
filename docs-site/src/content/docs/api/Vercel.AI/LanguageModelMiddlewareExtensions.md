---
title: "LanguageModelMiddlewareExtensions"
description: "Wraps a language model with middleware. Maps to wrapLanguageModel."
editUrl: false
prev: false
next: false
sidebar:
  label: "LanguageModelMiddlewareExtensions"
  hidden: true
---

<a id="Vercel_AI_LanguageModelMiddlewareExtensions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public static class LanguageModelMiddlewareExtensions
```


Wraps a language model with middleware. Maps to `wrapLanguageModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L128)

## Methods

<a id="Vercel_AI_LanguageModelMiddlewareExtensions_WrapLanguageModel_"></a>
<a id="Vercel_AI_LanguageModelMiddlewareExtensions_WrapLanguageModel_Vercel_AI_Provider_ILanguageModel_System_Collections_Generic_IEnumerable_Vercel_AI_ILanguageModelMiddleware__System_String_System_String_"></a>

### `WrapLanguageModel(ILanguageModel, IEnumerable<ILanguageModelMiddleware>, string?, string?)`


```csharp
public static ILanguageModel WrapLanguageModel(this ILanguageModel model, IEnumerable<ILanguageModelMiddleware> middleware, string? modelId = null, string? providerId = null)
```


Wraps &lt;code class="paramref"&gt;model&lt;/code&gt; so middleware runs outside-in. The first middleware transforms the input first, and the last is wrapped directly around the model.
&lt;code class="paramref"&gt;modelId&lt;/code&gt; and &lt;code class="paramref"&gt;providerId&lt;/code&gt; override the ids of every wrapper.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/) |  |
| `middleware` | [IEnumerable&lt;ILanguageModelMiddleware&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L140)

<a id="Vercel_AI_LanguageModelMiddlewareExtensions_WrapLanguageModel_Vercel_AI_Provider_ILanguageModel_Vercel_AI_ILanguageModelMiddleware___"></a>

### WrapLanguageModel(ILanguageModel, params ILanguageModelMiddleware[])


```csharp
public static ILanguageModel WrapLanguageModel(this ILanguageModel model, params ILanguageModelMiddleware[] middleware)
```


Wraps &lt;code class="paramref"&gt;model&lt;/code&gt; so middleware runs outside-in.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/) |  |
| `middleware` | `ILanguageModelMiddleware\[\]` |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Middleware.cs#L131)
