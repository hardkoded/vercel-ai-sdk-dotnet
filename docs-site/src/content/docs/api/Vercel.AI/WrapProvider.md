---
title: "WrapProvider"
description: "Wraps the models of a provider with middleware. Maps to wrapProvider."
editUrl: false
prev: false
next: false
sidebar:
  label: "WrapProvider"
  hidden: true
---

<a id="Vercel_AI_WrapProvider"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public static class WrapProvider
```


Wraps the models of a provider with middleware. Maps to `wrapProvider`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WrapProvider.cs#L11)

## Methods

<a id="Vercel_AI_WrapProvider_Wrap_"></a>
<a id="Vercel_AI_WrapProvider_Wrap_Vercel_AI_Provider_ProviderBase_System_Collections_Generic_IEnumerable_Vercel_AI_ILanguageModelMiddleware__System_Collections_Generic_IEnumerable_Vercel_AI_IImageModelMiddleware__"></a>

### `Wrap(ProviderBase, IEnumerable<ILanguageModelMiddleware>, IEnumerable<IImageModelMiddleware>?)`


```csharp
public static ProviderBase Wrap(ProviderBase provider, IEnumerable<ILanguageModelMiddleware> languageModelMiddleware, IEnumerable<IImageModelMiddleware>? imageModelMiddleware = null)
```


Returns a provider whose language models are wrapped with &lt;code class="paramref"&gt;languageModelMiddleware&lt;/code&gt; and, when given,
whose image models are wrapped with &lt;code class="paramref"&gt;imageModelMiddleware&lt;/code&gt;. The first middleware transforms the input first.
Every other model and store comes from &lt;code class="paramref"&gt;provider&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/) |  |
| `languageModelMiddleware` | [IEnumerable&lt;ILanguageModelMiddleware&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) |  |
| `imageModelMiddleware` | [IEnumerable&lt;IImageModelMiddleware&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) |  |

**Returns:** [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WrapProvider.cs#L18)
