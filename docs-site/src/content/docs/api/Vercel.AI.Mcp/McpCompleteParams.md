---
title: "McpCompleteParams"
description: "The parameters of completion/complete. Maps to CompleteRequestParams."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpCompleteParams"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpCompleteParams"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpCompleteParams
```


The parameters of `completion/complete`. Maps to `CompleteRequestParams`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L386)

## Constructors

<a id="Vercel_AI_Mcp_McpCompleteParams__ctor_"></a>
<a id="Vercel_AI_Mcp_McpCompleteParams__ctor_Vercel_AI_Mcp_McpCompletionReference_System_String_System_String_"></a>

### McpCompleteParams(McpCompletionReference, string, string)


```csharp
public McpCompleteParams(McpCompletionReference reference, string argumentName, string argumentValue)
```


Creates the parameters.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `reference` | [McpCompletionReference](/api/Vercel.AI.Mcp/McpCompletionReference/) |  |
| `argumentName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `argumentValue` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L389)

## Properties

<a id="Vercel_AI_Mcp_McpCompleteParams_ArgumentName_"></a>
<a id="Vercel_AI_Mcp_McpCompleteParams_ArgumentName"></a>

### ArgumentName


```csharp
public string ArgumentName { get; }
```


The name of the argument. Maps to `argument.name`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L404)

<a id="Vercel_AI_Mcp_McpCompleteParams_ArgumentValue_"></a>
<a id="Vercel_AI_Mcp_McpCompleteParams_ArgumentValue"></a>

### ArgumentValue


```csharp
public string ArgumentValue { get; }
```


The value typed so far. Maps to `argument.value`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L407)

<a id="Vercel_AI_Mcp_McpCompleteParams_ContextArguments_"></a>
<a id="Vercel_AI_Mcp_McpCompleteParams_ContextArguments"></a>

### ContextArguments


```csharp
public IReadOnlyDictionary<string, string>? ContextArguments { get; set; }
```


Already resolved arguments. Maps to `context.arguments`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L410)

<a id="Vercel_AI_Mcp_McpCompleteParams_Reference_"></a>
<a id="Vercel_AI_Mcp_McpCompleteParams_Reference"></a>

### Reference


```csharp
public McpCompletionReference Reference { get; }
```


The prompt or resource template. Maps to `ref`.

**Value:** [McpCompletionReference](/api/Vercel.AI.Mcp/McpCompletionReference/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L401)
