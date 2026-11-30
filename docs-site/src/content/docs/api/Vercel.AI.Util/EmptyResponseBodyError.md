---
title: "EmptyResponseBodyError"
description: "A response had no body. Maps to EmptyResponseBodyError."
editUrl: false
prev: false
next: false
sidebar:
  label: "EmptyResponseBodyError"
  hidden: true
---

<a id="Vercel_AI_Util_EmptyResponseBodyError"></a>

Namespace: [Vercel.AI.Util](/api/Vercel.AI.Util/)


```csharp
public sealed class EmptyResponseBodyError : AiSdkError, ISerializable, IErrorMarkers
```


A response had no body. Maps to `EmptyResponseBodyError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkError](/api/Vercel.AI.Util/AiSdkError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable), [IErrorMarkers](/api/Vercel.AI.Util/IErrorMarkers/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/EmptyResponseBodyError.cs#L8)

## Constructors

<a id="Vercel_AI_Util_EmptyResponseBodyError__ctor_"></a>
<a id="Vercel_AI_Util_EmptyResponseBodyError__ctor_System_String_"></a>

### EmptyResponseBodyError(string)


```csharp
public EmptyResponseBodyError(string message = "Empty response body")
```


Creates the error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The error message. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/EmptyResponseBodyError.cs#L15)

## Fields

<a id="Vercel_AI_Util_EmptyResponseBodyError_ErrorMarker"></a>

### ErrorMarker


```csharp
public const string ErrorMarker = "vercel.ai.error.AI_EmptyResponseBodyError"
```


Marker for [IsInstance(object)](#Vercel_AI_Util_EmptyResponseBodyError_IsInstance_System_Object_).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/EmptyResponseBodyError.cs#L11)

## Methods

<a id="Vercel_AI_Util_EmptyResponseBodyError_IsInstance_"></a>
<a id="Vercel_AI_Util_EmptyResponseBodyError_IsInstance_System_Object_"></a>

### IsInstance(object?)


```csharp
public static bool IsInstance(object? error)
```


Returns whether &lt;code class="paramref"&gt;error&lt;/code&gt; carries this error's marker.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `error` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/EmptyResponseBodyError.cs#L22)
