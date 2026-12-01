---
title: "McpOptional<T>"
description: "A value that is either set (possibly to <a href=\"https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null\">null</a>) or not set. Maps to a..."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpOptional<T>"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpOptional_1"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public readonly struct McpOptional<T> : IEquatable<McpOptional<T>>
```


A value that is either set (possibly to &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt;) or not set. Maps to a TypeScript optional property
where `undefined` and `null` differ, such as `ttlMs`.

**Type parameters**

| Name | Description |
| --- | --- |
| `T` |  |

**Implements:** [IEquatable&lt;McpOptional&lt;T&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L16)

## Constructors

<a id="Vercel_AI_Mcp_McpOptional_1__ctor_"></a>
<a id="Vercel_AI_Mcp_McpOptional_1__ctor__0_"></a>

### McpOptional(T)


```csharp
public McpOptional(T value)
```


Creates a set value.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | `T` |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L21)

## Properties

<a id="Vercel_AI_Mcp_McpOptional_1_IsSet_"></a>
<a id="Vercel_AI_Mcp_McpOptional_1_IsSet"></a>

### IsSet


```csharp
public bool IsSet { get; }
```


Whether a value was set.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L28)

<a id="Vercel_AI_Mcp_McpOptional_1_Value_"></a>
<a id="Vercel_AI_Mcp_McpOptional_1_Value"></a>

### Value


```csharp
public T Value { get; }
```


The value. Default of &lt;code class="typeparamref"&gt;T&lt;/code&gt; when it is not set.

**Value:** `T`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L31)

## Methods

<a id="Vercel_AI_Mcp_McpOptional_1_Equals_"></a>
<a id="Vercel_AI_Mcp_McpOptional_1_Equals_System_Object_"></a>

### Equals(object?)


```csharp
public override bool Equals(object? obj)
```


Indicates whether this instance and a specified object are equal.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `obj` | [object](https://learn.microsoft.com/dotnet/api/system.object) | The object to compare with the current instance. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean) — &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;true&lt;/a&gt; if &lt;code class="paramref"&gt;obj&lt;/code&gt; and this instance are the same type and represent the same value; otherwise, &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt;.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L48)

<a id="Vercel_AI_Mcp_McpOptional_1_Equals_Vercel_AI_Mcp_McpOptional__0__"></a>

### `Equals(McpOptional<T>)`


```csharp
public bool Equals(McpOptional<T> other)
```


Indicates whether the current object is equal to another object of the same type.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `other` | [McpOptional&lt;T&gt;](./) | An object to compare with this object. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean) — &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;true&lt;/a&gt; if the current object is equal to the &lt;code class="paramref"&gt;other&lt;/code&gt; parameter; otherwise, &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt;.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L44)

<a id="Vercel_AI_Mcp_McpOptional_1_GetHashCode_"></a>
<a id="Vercel_AI_Mcp_McpOptional_1_GetHashCode"></a>

### GetHashCode()


```csharp
public override int GetHashCode()
```


Returns the hash code for this instance.

**Returns:** [int](https://learn.microsoft.com/dotnet/api/system.int32) — A 32-bit signed integer that is the hash code for this instance.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L51)

## Operators

<a id="Vercel_AI_Mcp_McpOptional_1_op_Equality_"></a>
<a id="Vercel_AI_Mcp_McpOptional_1_op_Equality_Vercel_AI_Mcp_McpOptional__0__Vercel_AI_Mcp_McpOptional__0__"></a>

### `operator ==(McpOptional<T>, McpOptional<T>)`


```csharp
public static bool operator ==(McpOptional<T> left, McpOptional<T> right)
```


Compares two optional values.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `left` | [McpOptional&lt;T&gt;](./) |  |
| `right` | [McpOptional&lt;T&gt;](./) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L37)

<a id="Vercel_AI_Mcp_McpOptional_1_op_Implicit_"></a>
<a id="Vercel_AI_Mcp_McpOptional_1_op_Implicit__0__Vercel_AI_Mcp_McpOptional__0_"></a>

### `implicit operator McpOptional<T>(T)`


```csharp
public static implicit operator McpOptional<T>(T value)
```


Sets a value.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | `T` |  |

**Returns:** [McpOptional&lt;T&gt;](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L34)

<a id="Vercel_AI_Mcp_McpOptional_1_op_Inequality_"></a>
<a id="Vercel_AI_Mcp_McpOptional_1_op_Inequality_Vercel_AI_Mcp_McpOptional__0__Vercel_AI_Mcp_McpOptional__0__"></a>

### `operator !=(McpOptional<T>, McpOptional<T>)`


```csharp
public static bool operator !=(McpOptional<T> left, McpOptional<T> right)
```


Compares two optional values.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `left` | [McpOptional&lt;T&gt;](./) |  |
| `right` | [McpOptional&lt;T&gt;](./) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L40)
