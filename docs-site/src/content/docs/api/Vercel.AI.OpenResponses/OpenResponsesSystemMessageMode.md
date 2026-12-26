---
title: "OpenResponsesSystemMessageMode"
description: "How system messages from the prompt are sent. Maps to systemMessageMode."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenResponsesSystemMessageMode"
  hidden: true
---

<a id="Vercel_AI_OpenResponses_OpenResponsesSystemMessageMode"></a>

Namespace: [Vercel.AI.OpenResponses](/api/Vercel.AI.OpenResponses/)


```csharp
public enum OpenResponsesSystemMessageMode
```


How system messages from the prompt are sent. Maps to `systemMessageMode`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L27)

## Fields

<a id="Vercel_AI_OpenResponses_OpenResponsesSystemMessageMode_Developer"></a>

### Developer


```csharp
Developer = 1
```


`developer`: `role: "developer"` message items in `input`.

**Value:** [OpenResponsesSystemMessageMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L33)

<a id="Vercel_AI_OpenResponses_OpenResponsesSystemMessageMode_Remove"></a>

### Remove


```csharp
Remove = 2
```


`remove`: omitted with a warning.

**Value:** [OpenResponsesSystemMessageMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L36)

<a id="Vercel_AI_OpenResponses_OpenResponsesSystemMessageMode_System"></a>

### System


```csharp
System = 0
```


`system`: `role: "system"` message items in `input`.

**Value:** [OpenResponsesSystemMessageMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L30)
