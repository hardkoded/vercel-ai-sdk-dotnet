---
title: "OpenAILocalShellAction"
description: "The action of a OpenAILocalShellInput. Maps to the action of the upstream local shell input."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAILocalShellAction"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAILocalShellAction"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAILocalShellAction
```


The action of a [OpenAILocalShellInput](/api/Vercel.AI.OpenAI/OpenAILocalShellInput/). Maps to the `action` of the upstream local shell input.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L100)

## Properties

<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_Command_"></a>
<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_Command"></a>

### Command


```csharp
public IReadOnlyList<string> Command { get; set; }
```


The command to run.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L106)

<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_Env_"></a>
<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_Env"></a>

### Env


```csharp
public IReadOnlyDictionary<string, string>? Env { get; set; }
```


Environment variables to set for the command.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L118)

<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_TimeoutMs_"></a>
<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_TimeoutMs"></a>

### TimeoutMs


```csharp
public double? TimeoutMs { get; set; }
```


Optional timeout in milliseconds for the command.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L109)

<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_Type_"></a>
<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_Type"></a>

### Type


```csharp
public string Type { get; set; }
```


The action type: `exec`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L103)

<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_User_"></a>
<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_User"></a>

### User


```csharp
public string? User { get; set; }
```


Optional user to run the command as.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L112)

<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_WorkingDirectory_"></a>
<a id="Vercel_AI_OpenAI_OpenAILocalShellAction_WorkingDirectory"></a>

### WorkingDirectory


```csharp
public string? WorkingDirectory { get; set; }
```


Optional working directory to run the command in.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L115)
