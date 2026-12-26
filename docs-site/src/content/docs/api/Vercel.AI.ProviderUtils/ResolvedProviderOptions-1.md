---
title: "ResolvedProviderOptions<T>"
description: "Result of Resolve<T>(IReadOnlyDictionary<string, JsonElement>, IEnumerable<string>, ProviderOptionsResolution, Func<JsonElement, T>, Func<T, T, T>)."
editUrl: false
prev: false
next: false
sidebar:
  label: "ResolvedProviderOptions<T>"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_ResolvedProviderOptions_1"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed record ResolvedProviderOptions<T> : IEquatable<ResolvedProviderOptions<T>>
```


Result of [Resolve&lt;T&gt;(IReadOnlyDictionary&lt;string, JsonElement&gt;, IEnumerable&lt;string&gt;, ProviderOptionsResolution, Func&lt;JsonElement, T&gt;, Func&lt;T, T, T&gt;)](/api/Vercel.AI.ProviderUtils/ProviderOptionsResolver/#Vercel_AI_ProviderUtils_ProviderOptionsResolver_Resolve__1_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__System_Collections_Generic_IEnumerable_System_String__Vercel_AI_ProviderUtils_ProviderOptionsResolution_System_Func_System_Text_Json_JsonElement___0__System_Func___0___0___0__).

**Type parameters**

| Name | Description |
| --- | --- |
| `T` | Parsed options type. |

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEquatable&lt;ResolvedProviderOptions&lt;T&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ProviderOptionsResolver.cs#L31)

## Constructors

<a id="Vercel_AI_ProviderUtils_ResolvedProviderOptions_1__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_ResolvedProviderOptions_1__ctor__0_System_Collections_Generic_IReadOnlyList_System_String__"></a>

### `ResolvedProviderOptions(T?, IReadOnlyList<string>)`


```csharp
public ResolvedProviderOptions(T? Options, IReadOnlyList<string> Namespaces)
```


Result of [Resolve&lt;T&gt;(IReadOnlyDictionary&lt;string, JsonElement&gt;, IEnumerable&lt;string&gt;, ProviderOptionsResolution, Func&lt;JsonElement, T&gt;, Func&lt;T, T, T&gt;)](/api/Vercel.AI.ProviderUtils/ProviderOptionsResolver/#Vercel_AI_ProviderUtils_ProviderOptionsResolver_Resolve__1_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__System_Collections_Generic_IEnumerable_System_String__Vercel_AI_ProviderUtils_ProviderOptionsResolution_System_Func_System_Text_Json_JsonElement___0__System_Func___0___0___0__).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `Options` | `T` | The resolved options, or `default` when no namespace is present. |
| `Namespaces` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) | The namespaces that contributed to `Options`, in resolution order. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ProviderOptionsResolver.cs#L31)

## Properties

<a id="Vercel_AI_ProviderUtils_ResolvedProviderOptions_1_Namespaces_"></a>
<a id="Vercel_AI_ProviderUtils_ResolvedProviderOptions_1_Namespaces"></a>

### Namespaces


```csharp
public IReadOnlyList<string> Namespaces { get; init; }
```


The namespaces that contributed to `Options`, in resolution order.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ProviderOptionsResolver.cs#L31)

<a id="Vercel_AI_ProviderUtils_ResolvedProviderOptions_1_Options_"></a>
<a id="Vercel_AI_ProviderUtils_ResolvedProviderOptions_1_Options"></a>

### Options


```csharp
public T? Options { get; init; }
```


The resolved options, or `default` when no namespace is present.

**Value:** `T`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ProviderOptionsResolver.cs#L31)
