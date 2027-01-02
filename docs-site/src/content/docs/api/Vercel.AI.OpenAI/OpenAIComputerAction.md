---
title: "OpenAIComputerAction"
description: "One UI action of the computer tool. Type says which members are set: click, double_click, drag, keypress, move, screenshot, scroll, type, or wait."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIComputerAction"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIComputerAction"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIComputerAction
```


One UI action of the computer tool. [Type](#Vercel_AI_OpenAI_OpenAIComputerAction_Type) says which members are set: `click`, `double_click`,
`drag`, `keypress`, `move`, `screenshot`, `scroll`, `type`, or `wait`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L150)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Button_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Button"></a>

### Button


```csharp
public string? Button { get; set; }
```


Button of a `click`: `left`, `right`, `wheel`, `back`, or `forward`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L156)

<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Keys_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Keys"></a>

### Keys


```csharp
public IReadOnlyList<string>? Keys { get; set; }
```


Keys of a `keypress`, or keys held during a pointer action.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L168)

<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Path_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Path"></a>

### Path


```csharp
public IReadOnlyList<OpenAIComputerPoint>? Path { get; set; }
```


Path of a `drag`.

**Value:** [IReadOnlyList&lt;OpenAIComputerPoint&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L165)

<a id="Vercel_AI_OpenAI_OpenAIComputerAction_ScrollX_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerAction_ScrollX"></a>

### ScrollX


```csharp
public double? ScrollX { get; set; }
```


Horizontal scroll distance of a `scroll`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L171)

<a id="Vercel_AI_OpenAI_OpenAIComputerAction_ScrollY_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerAction_ScrollY"></a>

### ScrollY


```csharp
public double? ScrollY { get; set; }
```


Vertical scroll distance of a `scroll`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L174)

<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Text_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Text"></a>

### Text


```csharp
public string? Text { get; set; }
```


Text of a `type` action.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L177)

<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Type_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Type"></a>

### Type


```csharp
public string Type { get; set; }
```


The action type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L153)

<a id="Vercel_AI_OpenAI_OpenAIComputerAction_X_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerAction_X"></a>

### X


```csharp
public double? X { get; set; }
```


Horizontal coordinate of a `click`, `double_click`, `move`, or `scroll`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L159)

<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Y_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerAction_Y"></a>

### Y


```csharp
public double? Y { get; set; }
```


Vertical coordinate of a `click`, `double_click`, `move`, or `scroll`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L162)
