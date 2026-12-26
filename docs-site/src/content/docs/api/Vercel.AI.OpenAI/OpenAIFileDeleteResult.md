---
title: "OpenAIFileDeleteResult"
description: "Result of DeleteAsync(OpenAIFileReference, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIFileDeleteResult"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIFileDeleteResult"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIFileDeleteResult
```


Result of [DeleteAsync(OpenAIFileReference, CancellationToken)](/api/Vercel.AI.OpenAI/OpenAIFileStore/#Vercel_AI_OpenAI_OpenAIFileStore_DeleteAsync_Vercel_AI_OpenAI_OpenAIFileReference_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L136)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIFileDeleteResult_Deleted_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileDeleteResult_Deleted"></a>

### Deleted


```csharp
public bool Deleted { get; }
```


True when the file was deleted.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L151)

<a id="Vercel_AI_OpenAI_OpenAIFileDeleteResult_ProviderReference_"></a>
<a id="Vercel_AI_OpenAI_OpenAIFileDeleteResult_ProviderReference"></a>

### ProviderReference


```csharp
public IReadOnlyDictionary<string, string> ProviderReference { get; }
```


Provider reference, `{ openai: id }`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Files/OpenAIFileStore.cs#L148)
