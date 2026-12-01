---
title: "UIMessageParts"
description: "Type guards and name helpers for UI message parts. Maps to the part helpers of ui-messages.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "UIMessageParts"
  hidden: true
---

<a id="Vercel_AI_Ui_UIMessageParts"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public static class UIMessageParts
```


Type guards and name helpers for UI message parts. Maps to the part helpers of `ui-messages.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L8)

## Methods

<a id="Vercel_AI_Ui_UIMessageParts_GetStaticToolName_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_GetStaticToolName_Vercel_AI_Ui_ToolUIPart_"></a>

### GetStaticToolName(ToolUIPart)


```csharp
public static string GetStaticToolName(ToolUIPart part)
```


Returns the name of a static tool, the part type after `tool-`. Maps to `getStaticToolName`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [ToolUIPart](/api/Vercel.AI.Ui/ToolUIPart/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L44)

<a id="Vercel_AI_Ui_UIMessageParts_GetToolName_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_GetToolName_Vercel_AI_Ui_ToolUIPart_"></a>

### GetToolName(ToolUIPart)


```csharp
public static string GetToolName(ToolUIPart part)
```


Returns the name of a static or dynamic tool. Maps to `getToolName`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [ToolUIPart](/api/Vercel.AI.Ui/ToolUIPart/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L57)

<a id="Vercel_AI_Ui_UIMessageParts_IsCustomContentUIPart_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_IsCustomContentUIPart_Vercel_AI_Ui_UIMessagePart_"></a>

### IsCustomContentUIPart(UIMessagePart)


```csharp
public static bool IsCustomContentUIPart(UIMessagePart part)
```


Checks if a part is a custom part. Maps to `isCustomContentUIPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L17)

<a id="Vercel_AI_Ui_UIMessageParts_IsDataUIPart_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_IsDataUIPart_Vercel_AI_Ui_UIMessagePart_"></a>

### IsDataUIPart(UIMessagePart)


```csharp
public static bool IsDataUIPart(UIMessagePart part)
```


Checks if a part is a data part. Maps to `isDataUIPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L11)

<a id="Vercel_AI_Ui_UIMessageParts_IsDynamicToolUIPart_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_IsDynamicToolUIPart_Vercel_AI_Ui_UIMessagePart_"></a>

### IsDynamicToolUIPart(UIMessagePart)


```csharp
public static bool IsDynamicToolUIPart(UIMessagePart part)
```


Checks if a part is a dynamic tool part. Maps to `isDynamicToolUIPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L33)

<a id="Vercel_AI_Ui_UIMessageParts_IsFileUIPart_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_IsFileUIPart_Vercel_AI_Ui_UIMessagePart_"></a>

### IsFileUIPart(UIMessagePart)


```csharp
public static bool IsFileUIPart(UIMessagePart part)
```


Checks if a part is a file part. Maps to `isFileUIPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L20)

<a id="Vercel_AI_Ui_UIMessageParts_IsReasoningFileUIPart_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_IsReasoningFileUIPart_Vercel_AI_Ui_UIMessagePart_"></a>

### IsReasoningFileUIPart(UIMessagePart)


```csharp
public static bool IsReasoningFileUIPart(UIMessagePart part)
```


Checks if a part is a reasoning file part. Maps to `isReasoningFileUIPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L23)

<a id="Vercel_AI_Ui_UIMessageParts_IsReasoningUIPart_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_IsReasoningUIPart_Vercel_AI_Ui_UIMessagePart_"></a>

### IsReasoningUIPart(UIMessagePart)


```csharp
public static bool IsReasoningUIPart(UIMessagePart part)
```


Checks if a part is a reasoning part. Maps to `isReasoningUIPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L26)

<a id="Vercel_AI_Ui_UIMessageParts_IsStaticToolUIPart_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_IsStaticToolUIPart_Vercel_AI_Ui_UIMessagePart_"></a>

### IsStaticToolUIPart(UIMessagePart)


```csharp
public static bool IsStaticToolUIPart(UIMessagePart part)
```


Checks if a part is a static tool part. Maps to `isStaticToolUIPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L29)

<a id="Vercel_AI_Ui_UIMessageParts_IsTextUIPart_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_IsTextUIPart_Vercel_AI_Ui_UIMessagePart_"></a>

### IsTextUIPart(UIMessagePart)


```csharp
public static bool IsTextUIPart(UIMessagePart part)
```


Checks if a part is a text part. Maps to `isTextUIPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L14)

<a id="Vercel_AI_Ui_UIMessageParts_IsToolOutputErrorUIPart_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_IsToolOutputErrorUIPart_Vercel_AI_Ui_UIMessagePart_"></a>

### IsToolOutputErrorUIPart(UIMessagePart)


```csharp
public static bool IsToolOutputErrorUIPart(UIMessagePart part)
```


Checks if a part is a tool part in the `output-error` state. Maps to `isToolOutputErrorUIPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L40)

<a id="Vercel_AI_Ui_UIMessageParts_IsToolUIPart_"></a>
<a id="Vercel_AI_Ui_UIMessageParts_IsToolUIPart_Vercel_AI_Ui_UIMessagePart_"></a>

### IsToolUIPart(UIMessagePart)


```csharp
public static bool IsToolUIPart(UIMessagePart part)
```


Checks if a part is a static or dynamic tool part. Maps to `isToolUIPart`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `part` | [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessagePartGuards.cs#L37)
