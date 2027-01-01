---
title: "OpenAISkills"
description: "OpenAI Skills API."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAISkills"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAISkills"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAISkills : ISkillStore
```


OpenAI Skills API.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ISkillStore](/api/Vercel.AI.Operations/ISkillStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Skills/OpenAISkills.cs#L15)

## Constructors

<a id="Vercel_AI_OpenAI_OpenAISkills__ctor_"></a>
<a id="Vercel_AI_OpenAI_OpenAISkills__ctor_Vercel_AI_OpenAI_OpenAIProvider_"></a>

### OpenAISkills(OpenAIProvider)


```csharp
public OpenAISkills(OpenAIProvider provider)
```


Creates a skills client.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [OpenAIProvider](/api/Vercel.AI.OpenAI/OpenAIProvider/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Skills/OpenAISkills.cs#L20)

## Properties

<a id="Vercel_AI_OpenAI_OpenAISkills_Provider_"></a>
<a id="Vercel_AI_OpenAI_OpenAISkills_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Skills/OpenAISkills.cs#L29)

<a id="Vercel_AI_OpenAI_OpenAISkills_SpecificationVersion_"></a>
<a id="Vercel_AI_OpenAI_OpenAISkills_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Skills/OpenAISkills.cs#L26)

## Methods

<a id="Vercel_AI_OpenAI_OpenAISkills_UploadSkillAsync_"></a>
<a id="Vercel_AI_OpenAI_OpenAISkills_UploadSkillAsync_Vercel_AI_Operations_UploadSkillCall_System_Threading_CancellationToken_"></a>

### UploadSkillAsync(UploadSkillCall, CancellationToken)


```csharp
public Task<UploadSkillResult> UploadSkillAsync(UploadSkillCall call, CancellationToken cancellationToken)
```


Uploads skill files as `files[]`. A display title is warned and omitted.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [UploadSkillCall](/api/Vercel.AI.Operations/UploadSkillCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;UploadSkillResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Skills/OpenAISkills.cs#L32)
