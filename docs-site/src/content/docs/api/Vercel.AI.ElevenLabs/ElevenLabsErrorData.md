---
title: "ElevenLabsErrorData"
description: "Parsed ElevenLabs error body."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsErrorData"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsErrorData"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsErrorData
```


Parsed ElevenLabs error body.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L157)

## Constructors

<a id="Vercel_AI_ElevenLabs_ElevenLabsErrorData__ctor_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsErrorData__ctor_System_String_System_Int32_"></a>

### ElevenLabsErrorData(string, int)


```csharp
public ElevenLabsErrorData(string message, int code)
```


Creates legacy parsed error data.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `code` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L160)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsErrorData_Detail_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsErrorData_Detail"></a>

### Detail


```csharp
public ElevenLabsErrorDetail? Detail { get; }
```


Object-valued `detail`, when present.

**Value:** [ElevenLabsErrorDetail](/api/Vercel.AI.ElevenLabs/ElevenLabsErrorDetail/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L177)

<a id="Vercel_AI_ElevenLabs_ElevenLabsErrorData_DetailMessage_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsErrorData_DetailMessage"></a>

### DetailMessage


```csharp
public string? DetailMessage { get; }
```


String-valued `detail`, when present.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L183)

<a id="Vercel_AI_ElevenLabs_ElevenLabsErrorData_Error_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsErrorData_Error"></a>

### Error


```csharp
public ElevenLabsLegacyError? Error { get; }
```


Legacy `error` object, when present.

**Value:** [ElevenLabsLegacyError](/api/Vercel.AI.ElevenLabs/ElevenLabsLegacyError/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L186)

<a id="Vercel_AI_ElevenLabs_ElevenLabsErrorData_Issues_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsErrorData_Issues"></a>

### Issues


```csharp
public IReadOnlyList<ElevenLabsValidationIssue>? Issues { get; }
```


Array-valued `detail`, when present.

**Value:** [IReadOnlyList&lt;ElevenLabsValidationIssue&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L180)
