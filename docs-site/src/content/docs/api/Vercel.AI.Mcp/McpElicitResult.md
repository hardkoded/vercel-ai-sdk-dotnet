---
title: "McpElicitResult"
description: "The answer to an elicitation/create request. Maps to ElicitResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpElicitResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpElicitResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpElicitResult
```


The answer to an `elicitation/create` request. Maps to `ElicitResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpElicitation.cs#L63)

## Constructors

<a id="Vercel_AI_Mcp_McpElicitResult__ctor_"></a>
<a id="Vercel_AI_Mcp_McpElicitResult__ctor_System_String_"></a>

### McpElicitResult(string)


```csharp
public McpElicitResult(string action)
```


Creates a result. &lt;code class="paramref"&gt;action&lt;/code&gt; is `accept`, `decline` or `cancel`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `action` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpElicitation.cs#L66)

## Properties

<a id="Vercel_AI_Mcp_McpElicitResult_Action_"></a>
<a id="Vercel_AI_Mcp_McpElicitResult_Action"></a>

### Action


```csharp
public string Action { get; }
```


What the user did: `accept`, `decline` or `cancel`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpElicitation.cs#L80)

<a id="Vercel_AI_Mcp_McpElicitResult_Content_"></a>
<a id="Vercel_AI_Mcp_McpElicitResult_Content"></a>

### Content


```csharp
public IReadOnlyDictionary<string, JsonElement>? Content { get; init; }
```


The submitted form values, when the action is `accept`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpElicitation.cs#L83)
