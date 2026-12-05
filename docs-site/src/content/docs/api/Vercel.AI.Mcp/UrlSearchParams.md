---
title: "UrlSearchParams"
description: "An ordered list of form parameters. Maps to the JavaScript URLSearchParams that upstream uses to build token requests and authorization URLs."
editUrl: false
prev: false
next: false
sidebar:
  label: "UrlSearchParams"
  hidden: true
---

<a id="Vercel_AI_Mcp_UrlSearchParams"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class UrlSearchParams
```


An ordered list of form parameters. Maps to the JavaScript `URLSearchParams` that upstream uses to build token requests
and authorization URLs.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L178)

## Constructors

<a id="Vercel_AI_Mcp_UrlSearchParams__ctor_"></a>
<a id="Vercel_AI_Mcp_UrlSearchParams__ctor"></a>

### UrlSearchParams()


```csharp
public UrlSearchParams()
```


Creates an empty list.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L184)

<a id="Vercel_AI_Mcp_UrlSearchParams__ctor_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_String___"></a>

### `UrlSearchParams(IEnumerable<KeyValuePair<string, string>>)`


```csharp
public UrlSearchParams(IEnumerable<KeyValuePair<string, string>> values)
```


Creates a list from &lt;code class="paramref"&gt;values&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `values` | [IEnumerable&lt;KeyValuePair&lt;string, string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L187)

## Methods

<a id="Vercel_AI_Mcp_UrlSearchParams_Append_"></a>
<a id="Vercel_AI_Mcp_UrlSearchParams_Append_System_String_System_String_"></a>

### Append(string, string)


```csharp
public void Append(string name, string value)
```


Appends a parameter.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L240)

<a id="Vercel_AI_Mcp_UrlSearchParams_ApplyTo_"></a>
<a id="Vercel_AI_Mcp_UrlSearchParams_ApplyTo_System_Uri_"></a>

### ApplyTo(Uri)


```csharp
public Uri ApplyTo(Uri url)
```


Returns &lt;code class="paramref"&gt;url&lt;/code&gt; with its query replaced by these parameters.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L277)

<a id="Vercel_AI_Mcp_UrlSearchParams_Entries_"></a>
<a id="Vercel_AI_Mcp_UrlSearchParams_Entries"></a>

### Entries()


```csharp
public IReadOnlyList<KeyValuePair<string, string>> Entries()
```


Entries in order.

**Returns:** [IReadOnlyList&lt;KeyValuePair&lt;string, string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L268)

<a id="Vercel_AI_Mcp_UrlSearchParams_Get_"></a>
<a id="Vercel_AI_Mcp_UrlSearchParams_Get_System_String_"></a>

### Get(string)


```csharp
public string? Get(string name)
```


The first value of &lt;code class="paramref"&gt;name&lt;/code&gt;, or `null`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L214)

<a id="Vercel_AI_Mcp_UrlSearchParams_GetAll_"></a>
<a id="Vercel_AI_Mcp_UrlSearchParams_GetAll_System_String_"></a>

### GetAll(string)


```csharp
public IReadOnlyList<string> GetAll(string name)
```


Every value of &lt;code class="paramref"&gt;name&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L228)

<a id="Vercel_AI_Mcp_UrlSearchParams_Has_"></a>
<a id="Vercel_AI_Mcp_UrlSearchParams_Has_System_String_"></a>

### Has(string)


```csharp
public bool Has(string name)
```


Returns whether &lt;code class="paramref"&gt;name&lt;/code&gt; is present.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L237)

<a id="Vercel_AI_Mcp_UrlSearchParams_Parse_"></a>
<a id="Vercel_AI_Mcp_UrlSearchParams_Parse_System_String_"></a>

### Parse(string?)


```csharp
public static UrlSearchParams Parse(string? query)
```


Parses a query string, with or without the leading `?`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `query` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [UrlSearchParams](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L193)

<a id="Vercel_AI_Mcp_UrlSearchParams_Set_"></a>
<a id="Vercel_AI_Mcp_UrlSearchParams_Set_System_String_System_String_"></a>

### Set(string, string)


```csharp
public void Set(string name, string value)
```


Replaces the first parameter named &lt;code class="paramref"&gt;name&lt;/code&gt; and removes the others, or appends it.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L246)

<a id="Vercel_AI_Mcp_UrlSearchParams_ToString_"></a>
<a id="Vercel_AI_Mcp_UrlSearchParams_ToString"></a>

### ToString()


```csharp
public override string ToString()
```


Serializes as `application/x-www-form-urlencoded`.

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L271)
