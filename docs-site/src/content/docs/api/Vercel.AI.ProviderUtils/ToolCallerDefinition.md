---
title: "ToolCallerDefinition"
description: "Describes how a tool calls other tools. Maps to ToolCallerDefinition."
editUrl: false
prev: false
next: false
sidebar:
  label: "ToolCallerDefinition"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class ToolCallerDefinition
```


Describes how a tool calls other tools. Maps to `ToolCallerDefinition`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L20)

## Properties

<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_Bind_"></a>
<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_Bind"></a>

### Bind


```csharp
public Func<IReadOnlyList<Tool>, Tool>? Bind { get; }
```


For a local caller: binds the tools routed through it and returns the tool to execute. Maps to `bind`.

**Value:** [Func&lt;IReadOnlyList&lt;Tool&gt;, Tool&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L28)

<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_PrepareModelMessage_"></a>
<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_PrepareModelMessage"></a>

### PrepareModelMessage


```csharp
public Func<IReadOnlyList<Tool>, string?>? PrepareModelMessage { get; }
```


For a local caller: creates a provider-agnostic user message that describes the tools available through this caller. When present,
the unbound caller tool remains model-visible so its definition stays stable, while the returned message is added to the
conversation when its content has not already been announced. Maps to `prepareModelMessage`.

**Value:** [Func&lt;IReadOnlyList&lt;Tool&gt;, string&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L35)

<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_PrepareProviderOptions_"></a>
<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_PrepareProviderOptions"></a>

### PrepareProviderOptions


```csharp
public Func<JsonElement?, JsonElement>? PrepareProviderOptions { get; }
```


For a provider caller: adds the caller to the provider options of a routed tool. Maps to `prepareProviderOptions`.

**Value:** [Func&lt;JsonElement?, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L38)

<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_Type_"></a>
<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_Type"></a>

### Type


```csharp
public ToolCallerType Type { get; }
```


Whether the caller is local or provider-owned. Maps to `type`.

**Value:** [ToolCallerType](/api/Vercel.AI.ProviderUtils/ToolCallerType/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L25)

## Methods

<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_CreateLocal_"></a>
<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_CreateLocal_System_Func_System_Collections_Generic_IReadOnlyList_Vercel_AI_Tool__Vercel_AI_Tool__System_Func_System_Collections_Generic_IReadOnlyList_Vercel_AI_Tool__System_String__"></a>

### `CreateLocal(Func<IReadOnlyList<Tool>, Tool>, Func<IReadOnlyList<Tool>, string?>?)`


```csharp
public static ToolCallerDefinition CreateLocal(Func<IReadOnlyList<Tool>, Tool> bind, Func<IReadOnlyList<Tool>, string?>? prepareModelMessage = null)
```


Creates a local caller definition.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `bind` | [Func&lt;IReadOnlyList&lt;Tool&gt;, Tool&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `prepareModelMessage` | [Func&lt;IReadOnlyList&lt;Tool&gt;, string&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

**Returns:** [ToolCallerDefinition](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L41)

<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_CreateProvider_"></a>
<a id="Vercel_AI_ProviderUtils_ToolCallerDefinition_CreateProvider_System_Func_System_Nullable_System_Text_Json_JsonElement__System_Text_Json_JsonElement__"></a>

### `CreateProvider(Func<JsonElement?, JsonElement>)`


```csharp
public static ToolCallerDefinition CreateProvider(Func<JsonElement?, JsonElement> prepareProviderOptions)
```


Creates a provider caller definition.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `prepareProviderOptions` | [Func&lt;JsonElement?, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

**Returns:** [ToolCallerDefinition](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L52)
