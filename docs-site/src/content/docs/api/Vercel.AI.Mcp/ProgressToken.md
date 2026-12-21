---
title: "ProgressToken"
description: "A token that ties notifications/progress notifications to a request. A string or an integer. Maps to ProgressToken."
editUrl: false
prev: false
next: false
sidebar:
  label: "ProgressToken"
  hidden: true
---

<a id="Vercel_AI_Mcp_ProgressToken"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class ProgressToken : IEquatable<ProgressToken>
```


A token that ties `notifications/progress` notifications to a request. A string or an integer. Maps to `ProgressToken`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEquatable&lt;ProgressToken&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L107)

## Constructors

<a id="Vercel_AI_Mcp_ProgressToken__ctor_"></a>
<a id="Vercel_AI_Mcp_ProgressToken__ctor_System_Int64_"></a>

### ProgressToken(long)


```csharp
public ProgressToken(long value)
```


Creates an integer token.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [long](https://learn.microsoft.com/dotnet/api/system.int64) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L114)

<a id="Vercel_AI_Mcp_ProgressToken__ctor_System_String_"></a>

### ProgressToken(string)


```csharp
public ProgressToken(string value)
```


Creates a string token.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L110)

## Properties

<a id="Vercel_AI_Mcp_ProgressToken_NumberValue_"></a>
<a id="Vercel_AI_Mcp_ProgressToken_NumberValue"></a>

### NumberValue


```csharp
public long? NumberValue { get; }
```


The value of an integer token, otherwise null.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L120)

<a id="Vercel_AI_Mcp_ProgressToken_StringValue_"></a>
<a id="Vercel_AI_Mcp_ProgressToken_StringValue"></a>

### StringValue


```csharp
public string? StringValue { get; }
```


The value of a string token, otherwise null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L117)

## Methods

<a id="Vercel_AI_Mcp_ProgressToken_Equals_"></a>
<a id="Vercel_AI_Mcp_ProgressToken_Equals_System_Object_"></a>

### Equals(object?)


```csharp
public override bool Equals(object? obj)
```


Determines whether the specified object is equal to the current object.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `obj` | [object](https://learn.microsoft.com/dotnet/api/system.object) | The object to compare with the current object. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean) — &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;true&lt;/a&gt; if the specified object  is equal to the current object; otherwise, &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt;.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L129)

<a id="Vercel_AI_Mcp_ProgressToken_Equals_Vercel_AI_Mcp_ProgressToken_"></a>

### Equals(ProgressToken?)


```csharp
public bool Equals(ProgressToken? other)
```


Indicates whether the current object is equal to another object of the same type.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `other` | [ProgressToken](./) | An object to compare with this object. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean) — &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;true&lt;/a&gt; if the current object is equal to the `other` parameter; otherwise, &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt;.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L123)

<a id="Vercel_AI_Mcp_ProgressToken_GetHashCode_"></a>
<a id="Vercel_AI_Mcp_ProgressToken_GetHashCode"></a>

### GetHashCode()


```csharp
public override int GetHashCode()
```


Serves as the default hash function.

**Returns:** [int](https://learn.microsoft.com/dotnet/api/system.int32) — A hash code for the current object.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L132)

<a id="Vercel_AI_Mcp_ProgressToken_ToString_"></a>
<a id="Vercel_AI_Mcp_ProgressToken_ToString"></a>

### ToString()


```csharp
public override string ToString()
```


Returns a string that represents the current object.

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string) — A string that represents the current object.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L136)
