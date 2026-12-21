---
title: "TopazImageModelId"
description: "Known Topaz image model ids. Maps to upstream TopazImageModelId (TopazModelIds['image'] | (string & {})): any other string is accepted too, and a raw Topaz n..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TopazImageModelId"
  hidden: true
---

<a id="Vercel_AI_Topaz_TopazImageModelId"></a>

Namespace: [Vercel.AI.Topaz](/api/Vercel.AI.Topaz/)


```csharp
public static class TopazImageModelId
```


Known Topaz image model ids. Maps to upstream `TopazImageModelId` (`TopazModelIds['image'] | (string & {})`):
any other string is accepted too, and a raw Topaz name such as `Wonder 3.5` also works because unknown ids are
forwarded to the API unchanged (see [ResolveTopazImageApiModelId(string)](/api/Vercel.AI.Topaz/TopazImageModel/#Vercel_AI_Topaz_TopazImageModel_ResolveTopazImageApiModelId_System_String_)).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelSettings.cs#L12)

## Fields

<a id="Vercel_AI_Topaz_TopazImageModelId_Wonder35"></a>

### Wonder35


```csharp
public const string Wonder35 = "wonder-3.5"
```


`wonder-3.5`. Sent to the API as `Wonder 3.5`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModelSettings.cs#L15)
