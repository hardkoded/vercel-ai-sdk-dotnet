---
title: "WebMcpException"
description: "An error with a DOM-style Name, as a browser bridge reports it. The transport turns an OperationError into a tool result with isError. It covers upstream's e..."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebMcpException"
  hidden: true
---

<a id="Vercel_AI_Mcp_WebMcpException"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class WebMcpException : Exception, ISerializable
```


An error with a DOM-style [Name](#Vercel_AI_Mcp_WebMcpException_Name), as a browser bridge reports it. The transport turns an `OperationError` into a tool result
with `isError`. It covers upstream's `error.name` check, which has no equivalent on a .NET exception.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L114)

## Constructors

<a id="Vercel_AI_Mcp_WebMcpException__ctor_"></a>
<a id="Vercel_AI_Mcp_WebMcpException__ctor_System_String_System_String_"></a>

### WebMcpException(string, string)


```csharp
public WebMcpException(string name, string message)
```


Creates the error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L120)

## Fields

<a id="Vercel_AI_Mcp_WebMcpException_OperationError"></a>

### OperationError


```csharp
public const string OperationError = "OperationError"
```


The name of the error, such as `OperationError` or `NotAllowedError`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L117)

## Properties

<a id="Vercel_AI_Mcp_WebMcpException_Name_"></a>
<a id="Vercel_AI_Mcp_WebMcpException_Name"></a>

### Name


```csharp
public string Name { get; }
```


The name of the error.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L127)
