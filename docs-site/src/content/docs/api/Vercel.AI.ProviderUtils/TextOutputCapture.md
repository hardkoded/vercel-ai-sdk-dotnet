---
title: "TextOutputCapture"
description: "Keeps a prefix of a text stream while counting all UTF-16 code units, like String.Length. Appending more output does not retain the discarded text. Maps to c..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TextOutputCapture"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_TextOutputCapture"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class TextOutputCapture
```


Keeps a prefix of a text stream while counting all UTF-16 code units, like `String.Length`.
Appending more output does not retain the discarded text. Maps to `createTextOutputCapture`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TextOutputCapture.cs#L14)

## Constructors

<a id="Vercel_AI_ProviderUtils_TextOutputCapture__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_TextOutputCapture__ctor_System_Int64_"></a>

### TextOutputCapture(long)


```csharp
public TextOutputCapture(long maxLength)
```


Creates a capture that keeps at most &lt;code class="paramref"&gt;maxLength&lt;/code&gt; code units. Maps to `createTextOutputCapture({ maxLength })`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `maxLength` | [long](https://learn.microsoft.com/dotnet/api/system.int64) |  |

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentError](/api/Vercel.AI.Util/InvalidArgumentError/) | &lt;code class="paramref"&gt;maxLength&lt;/code&gt; is not a positive safe integer. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TextOutputCapture.cs#L24)

## Properties

<a id="Vercel_AI_ProviderUtils_TextOutputCapture_Length_"></a>
<a id="Vercel_AI_ProviderUtils_TextOutputCapture_Length"></a>

### Length


```csharp
public long Length { get; }
```


The count of all appended UTF-16 code units, including the discarded ones. Maps to `length`.

**Value:** [long](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TextOutputCapture.cs#L42)

<a id="Vercel_AI_ProviderUtils_TextOutputCapture_Text_"></a>
<a id="Vercel_AI_ProviderUtils_TextOutputCapture_Text"></a>

### Text


```csharp
public string Text { get; }
```


The retained prefix. Maps to `text`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TextOutputCapture.cs#L39)

## Methods

<a id="Vercel_AI_ProviderUtils_TextOutputCapture_Append_"></a>
<a id="Vercel_AI_ProviderUtils_TextOutputCapture_Append_System_String_"></a>

### Append(string)


```csharp
public void Append(string chunk)
```


Appends &lt;code class="paramref"&gt;chunk&lt;/code&gt;. Maps to `append`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `chunk` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/TextOutputCapture.cs#L45)
