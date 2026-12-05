---
title: "UnauthorizedError"
description: "The server demands authorization that the provider could not complete. Maps to UnauthorizedError."
editUrl: false
prev: false
next: false
sidebar:
  label: "UnauthorizedError"
  hidden: true
---

<a id="Vercel_AI_Mcp_UnauthorizedError"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class UnauthorizedError : Exception, ISerializable
```


The server demands authorization that the provider could not complete. Maps to `UnauthorizedError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L157)

## Constructors

<a id="Vercel_AI_Mcp_UnauthorizedError__ctor_"></a>
<a id="Vercel_AI_Mcp_UnauthorizedError__ctor_System_String_"></a>

### UnauthorizedError(string)


```csharp
public UnauthorizedError(string message = "Unauthorized")
```


Creates the error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L160)
