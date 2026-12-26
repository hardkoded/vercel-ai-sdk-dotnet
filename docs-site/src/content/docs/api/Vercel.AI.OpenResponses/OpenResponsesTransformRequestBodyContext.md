---
title: "OpenResponsesTransformRequestBodyContext"
description: "Input of OpenResponsesTransformRequestBody besides the body."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenResponsesTransformRequestBodyContext"
  hidden: true
---

<a id="Vercel_AI_OpenResponses_OpenResponsesTransformRequestBodyContext"></a>

Namespace: [Vercel.AI.OpenResponses](/api/Vercel.AI.OpenResponses/)


```csharp
public sealed class OpenResponsesTransformRequestBodyContext
```


Input of [OpenResponsesTransformRequestBody](/api/Vercel.AI.OpenResponses/OpenResponsesTransformRequestBody/) besides the body.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesConfig.cs#L21)

## Constructors

<a id="Vercel_AI_OpenResponses_OpenResponsesTransformRequestBodyContext__ctor_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesTransformRequestBodyContext__ctor_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__System_Collections_Generic_IList_Vercel_AI_Provider_CallWarning__"></a>

### `OpenResponsesTransformRequestBodyContext(IReadOnlyDictionary<string, JsonElement>?, IList<CallWarning>)`


```csharp
public OpenResponsesTransformRequestBodyContext(IReadOnlyDictionary<string, JsonElement>? providerOptions, IList<CallWarning> warnings)
```


Creates the context.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptions` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `warnings` | [IList&lt;CallWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesConfig.cs#L24)

## Properties

<a id="Vercel_AI_OpenResponses_OpenResponsesTransformRequestBodyContext_ProviderOptions_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesTransformRequestBodyContext_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }
```


The provider options of the call.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesConfig.cs#L34)

<a id="Vercel_AI_OpenResponses_OpenResponsesTransformRequestBodyContext_Warnings_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesTransformRequestBodyContext_Warnings"></a>

### Warnings


```csharp
public IList<CallWarning> Warnings { get; }
```


The warnings of the call. The transform can add to them.

**Value:** [IList&lt;CallWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesConfig.cs#L37)
