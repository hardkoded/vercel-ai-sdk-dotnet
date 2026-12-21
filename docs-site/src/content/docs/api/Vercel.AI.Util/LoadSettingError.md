---
title: "LoadSettingError"
description: "A setting could not be loaded. Maps to LoadSettingError."
editUrl: false
prev: false
next: false
sidebar:
  label: "LoadSettingError"
  hidden: true
---

<a id="Vercel_AI_Util_LoadSettingError"></a>

Namespace: [Vercel.AI.Util](/api/Vercel.AI.Util/)


```csharp
public sealed class LoadSettingError : AiSdkError, ISerializable, IErrorMarkers
```


A setting could not be loaded. Maps to `LoadSettingError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkError](/api/Vercel.AI.Util/AiSdkError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable), [IErrorMarkers](/api/Vercel.AI.Util/IErrorMarkers/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/LoadSettingError.cs#L8)

## Constructors

<a id="Vercel_AI_Util_LoadSettingError__ctor_"></a>
<a id="Vercel_AI_Util_LoadSettingError__ctor_System_String_"></a>

### LoadSettingError(string)


```csharp
public LoadSettingError(string message)
```


Creates the error with the given message.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/LoadSettingError.cs#L14)

## Fields

<a id="Vercel_AI_Util_LoadSettingError_ErrorMarker"></a>

### ErrorMarker


```csharp
public const string ErrorMarker = "vercel.ai.error.AI_LoadSettingError"
```


Marker for [IsInstance(object)](#Vercel_AI_Util_LoadSettingError_IsInstance_System_Object_).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/LoadSettingError.cs#L11)

## Methods

<a id="Vercel_AI_Util_LoadSettingError_IsInstance_"></a>
<a id="Vercel_AI_Util_LoadSettingError_IsInstance_System_Object_"></a>

### IsInstance(object?)


```csharp
public static bool IsInstance(object? error)
```


Returns whether `error` carries this error's marker.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `error` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/LoadSettingError.cs#L21)
