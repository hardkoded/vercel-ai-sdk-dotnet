---
title: "UploadSkillRequest"
description: "Options for UploadSkillAsync(UploadSkillRequest, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "UploadSkillRequest"
  hidden: true
---

<a id="Vercel_AI_Operations_UploadSkillRequest"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class UploadSkillRequest
```


Options for [UploadSkillAsync(UploadSkillRequest, CancellationToken)](/api/Vercel.AI.Operations/UploadSkill/#Vercel_AI_Operations_UploadSkill_UploadSkillAsync_Vercel_AI_Operations_UploadSkillRequest_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L514)

## Properties

<a id="Vercel_AI_Operations_UploadSkillRequest_Api_"></a>
<a id="Vercel_AI_Operations_UploadSkillRequest_Api"></a>

### Api


```csharp
public ApiOrProvider<ISkillStore, ISkillStoreProvider>? Api { get; set; }
```


Skills API or a provider that exposes one.

**Value:** `ApiOrProvider&lt;ISkillStore, ISkillStoreProvider&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L517)

<a id="Vercel_AI_Operations_UploadSkillRequest_DisplayTitle_"></a>
<a id="Vercel_AI_Operations_UploadSkillRequest_DisplayTitle"></a>

### DisplayTitle


```csharp
public string? DisplayTitle { get; set; }
```


Display title.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L523)

<a id="Vercel_AI_Operations_UploadSkillRequest_Files_"></a>
<a id="Vercel_AI_Operations_UploadSkillRequest_Files"></a>

### Files


```csharp
public IReadOnlyList<SkillFile> Files { get; set; }
```


Skill files.

**Value:** [IReadOnlyList&lt;SkillFile&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L520)

<a id="Vercel_AI_Operations_UploadSkillRequest_ProviderOptions_"></a>
<a id="Vercel_AI_Operations_UploadSkillRequest_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
```


Provider options.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Upload.cs#L526)
